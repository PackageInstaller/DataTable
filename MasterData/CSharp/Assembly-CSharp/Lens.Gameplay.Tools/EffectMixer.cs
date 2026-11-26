using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class EffectMixer : PlayableBehaviour, IStoryFragmentLifecycle
{
	public enum EEffectFragEnd
	{
		inactive,
		active,
		revert,
		leave
	}

	private struct ParticlePlayBackState
	{
		private ParticleSystem.PlaybackState playbackState;

		private ParticleSystem.Particle[] particles;

		private ParticleSystem.Trails trails;

		public void RecordPlayBackState(ParticleSystem particleSystem)
		{
			playbackState = particleSystem.GetPlaybackState();
			particles = new ParticleSystem.Particle[particleSystem.main.maxParticles];
			particleSystem.GetParticles(particles);
			trails = particleSystem.GetTrails();
		}

		public void RestorePlayBackState(ParticleSystem particleSystem)
		{
			particleSystem.SetPlaybackState(playbackState);
			particleSystem.SetParticles(particles);
			particleSystem.SetTrails(trails);
		}
	}

	private GameObject rootNode;

	public bool isActiveAllChildren = true;

	public EEffectFragEnd fragEndState;

	public bool isIntervalRestart;

	public bool isLastToFragmentEnd = true;

	public bool isExcludeInactiveParticle = true;

	private bool isMixerPlayRestart;

	private StoryFragment m_Fragment;

	private float switchParticlePlayTime;

	private ParticleSystem rootParticleSystem;

	private List<ParticleSystem> particleSystems;

	private List<int> activedParticleSystems;

	private List<ParticlePlayBackState> particlePlayBackStates;

	private bool invalidPlaybackState;

	private const float kUnsetTime = float.MaxValue;

	private float lastPlayableTime = float.MaxValue;

	private Dictionary<GameObject, bool> activeStateDic;

	private float totalWeight;

	private float speed;

	private bool lastActiveState;

	private bool lastInactiveState;

	private bool pausePhase1;

	private bool pausePhase2;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		m_Fragment = AzurWorld.StoryMgr?.Section?.CurrentFragment;
		m_Fragment?.RegisterLifecycle(this);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!(rootNode == null))
		{
			particleSystems = new List<ParticleSystem>();
			activedParticleSystems = new List<int>();
			if (invalidPlaybackState)
			{
				particlePlayBackStates = new List<ParticlePlayBackState>();
			}
			activeStateDic = new Dictionary<GameObject, bool>();
			isMixerPlayRestart = true;
			switchParticlePlayTime = 0f;
			pausePhase1 = false;
			pausePhase2 = false;
			rootParticleSystem = rootNode.GetComponent<ParticleSystem>();
			TraverseNode(rootNode, CollectActiveStateAndParticleSystem);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		PausePhase();
	}

	private void PausePhase()
	{
		if (!pausePhase1 && !pausePhase2)
		{
			Pause1();
		}
		else if (pausePhase1 && !pausePhase2)
		{
			Pause2();
		}
	}

	private void Pause1()
	{
		if (fragEndState == EEffectFragEnd.revert)
		{
			SwitchParticlePlay();
			SetActiveState(activeState: false, onlyRoot: false, revert: true);
		}
		if (fragEndState == EEffectFragEnd.active)
		{
			SwitchParticlePlay();
			SetActiveState(activeState: true, !isActiveAllChildren);
		}
		if (fragEndState == EEffectFragEnd.inactive)
		{
			if (isLastToFragmentEnd)
			{
				if (lastActiveState)
				{
					SwitchParticlePlay();
					SetActiveState(activeState: true, !isActiveAllChildren);
				}
			}
			else
			{
				SetActiveState(activeState: false, onlyRoot: true);
			}
		}
		if (fragEndState == EEffectFragEnd.leave && lastActiveState)
		{
			SwitchParticlePlay();
		}
		pausePhase1 = true;
	}

	private void Pause2()
	{
		if (fragEndState == EEffectFragEnd.inactive)
		{
			SetActiveState(activeState: false, onlyRoot: true);
		}
		pausePhase2 = true;
	}

	public override void PrepareFrame(Playable playable, FrameData info)
	{
		totalWeight = 0f;
		speed = 0f;
		if (!(rootNode == null) && particleSystems != null)
		{
			int inputCount = playable.GetInputCount();
			for (int i = 0; i < inputCount; i++)
			{
				float num = ((ScriptPlayable<EffectPlayable>)playable.GetInput(i)).GetBehaviour().speed;
				float inputWeight = playable.GetInputWeight(i);
				totalWeight += inputWeight;
				speed += inputWeight * num;
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (rootNode == null || particleSystems == null)
		{
			return;
		}
		if (totalWeight > 0f)
		{
			if (!lastActiveState || !rootNode.activeSelf)
			{
				lastActiveState = true;
				lastInactiveState = false;
				SetActiveState(activeState: true, !isActiveAllChildren);
			}
			float num = (float)playable.GetTime();
			if (lastPlayableTime > num)
			{
				if (isIntervalRestart || isMixerPlayRestart)
				{
					Simulate(0f, restart: true);
					isMixerPlayRestart = false;
				}
				else if (particlePlayBackStates != null && particleSystems.Count == particlePlayBackStates.Count)
				{
					Resimulate();
				}
				else
				{
					Simulate(num, restart: true);
				}
			}
			else if (lastPlayableTime < num)
			{
				float num2 = num - lastPlayableTime;
				Simulate(num2 * speed);
				switchParticlePlayTime += num2;
			}
			lastPlayableTime = num;
		}
		else if (!lastInactiveState)
		{
			lastInactiveState = true;
			lastActiveState = false;
			SetActiveState(activeState: false, onlyRoot: true);
			lastPlayableTime = float.MaxValue;
		}
	}

	public void SetRootNode(GameObject prefab)
	{
		rootNode = prefab;
	}

	public void InvalidPlaybackState(bool invalidPlaybackState)
	{
		this.invalidPlaybackState = invalidPlaybackState;
	}

	private void TraverseNode(GameObject gameObject, Func<GameObject, bool> action)
	{
		if (action(gameObject))
		{
			Transform transform = gameObject.transform;
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				TraverseNode(transform.GetChild(i).gameObject, action);
			}
		}
	}

	private void Resimulate()
	{
		int count = particleSystems.Count;
		for (int i = 0; i < count; i++)
		{
			particleSystems.get_Item(i).Play();
			particlePlayBackStates.get_Item(i).RestorePlayBackState(particleSystems.get_Item(i));
			particleSystems.get_Item(i).Simulate(0f, withChildren: false, restart: false);
		}
	}

	private void SetActiveState(bool activeState = false, bool onlyRoot = false, bool revert = false)
	{
		if (activeStateDic == null)
		{
			return;
		}
		if (revert)
		{
			foreach (KeyValuePair<GameObject, bool> item2 in activeStateDic)
			{
				item2.Key.SetActive(item2.Value);
			}
			return;
		}
		if (onlyRoot)
		{
			rootNode.SetActive(activeState);
			return;
		}
		if (!activeState && particlePlayBackStates != null)
		{
			particlePlayBackStates.Clear();
			int count = particleSystems.Count;
			for (int i = 0; i < count; i++)
			{
				ParticlePlayBackState item = default;
				item.RecordPlayBackState(particleSystems.get_Item(i));
				particlePlayBackStates.Add(item);
			}
		}
		foreach (KeyValuePair<GameObject, bool> item3 in activeStateDic)
		{
			item3.Key?.SetActive(activeState);
		}
	}

	private bool CollectActiveStateAndParticleSystem(GameObject gameObject)
	{
		ParticleSystem component = gameObject.GetComponent<ParticleSystem>();
		if (component != null)
		{
			if (component != rootParticleSystem && isExcludeInactiveParticle && !gameObject.activeSelf)
			{
				return false;
			}
			if (!particleSystems.Contains(component))
			{
				if (component.isPlaying)
				{
					activedParticleSystems.Add(particleSystems.Count);
				}
				particleSystems.Add(component);
			}
		}
		activeStateDic.set_Item(gameObject, gameObject.activeSelf);
		return true;
	}

	private void Simulate(float time, bool restart = false)
	{
		float maximumDeltaTime = Time.maximumDeltaTime;
		int count = particleSystems.Count;
		for (int i = 0; i < count; i++)
		{
			ParticleSystem particleSystem = particleSystems.get_Item(i);
			if (!particleSystem.gameObject.activeInHierarchy)
			{
				continue;
			}
			_ = particleSystem.time;
			float num = time;
			if (activedParticleSystems.Contains(i))
			{
				particleSystem.Pause();
				particleSystem.Simulate(0f, withChildren: false, restart: false, fixedTimeStep: false);
				activedParticleSystems.Remove(i);
				continue;
			}
			if (restart)
			{
				particleSystem.Simulate(0f, withChildren: false, restart: true, fixedTimeStep: false);
			}
			while (num > maximumDeltaTime)
			{
				particleSystem.Simulate(maximumDeltaTime, withChildren: false, restart: false, fixedTimeStep: false);
				num -= maximumDeltaTime;
			}
			particleSystem.Simulate(num, withChildren: false, restart: false, fixedTimeStep: false);
		}
	}

	private void SwitchParticlePlay()
	{
		if (particleSystems == null)
		{
			return;
		}
		foreach (ParticleSystem particleSystem in particleSystems)
		{
			particleSystem.Pause(withChildren: false);
			particleSystem.time = switchParticlePlayTime;
			particleSystem.Play(withChildren: false);
		}
	}

	void IStoryFragmentLifecycle.OnFragmentReadyEnd(StoryFragment fragment)
	{
	}

	void IStoryFragmentLifecycle.OnFragmentPreEnd(StoryFragment fragment)
	{
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		PausePhase();
	}

	void IStoryFragmentLifecycle.OnSetSpeed(float speed)
	{
	}

	void IStoryFragmentLifecycle.OnPause(bool isPause)
	{
	}
}
