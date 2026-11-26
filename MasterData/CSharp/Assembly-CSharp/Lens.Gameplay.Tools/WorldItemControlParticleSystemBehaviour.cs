using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

public class WorldItemControlParticleSystemBehaviour : PlayableBehaviour
{
	private const float kUnsetTime = float.MaxValue;

	private GameObject m_ControllingRootGO;

	private List<ParticleSystem> m_ControllingParticleSystems;

	private bool m_HasTriedToFindParticleSystems;

	private bool m_MissingParticleSystemsLogged;

	private readonly Dictionary<int, float> m_LastParticleTimeById = new Dictionary<int, float>();

	private GameObject m_BoundObject;

	private GameObject m_TrackBindingObject;

	private float m_LastPlayableTime = float.MaxValue;

	private bool m_WasInClipLastFrame;

	private bool m_IsRootActivated;

	private bool m_IsTrackBindingActivated;

	private uint m_RandomSeed = 1u;

	private bool m_ParticleSystemsValid
	{
		get
		{
			if (m_ControllingParticleSystems != null)
			{
				return m_ControllingParticleSystems.Count > 0;
			}
			return false;
		}
	}

	public WorldItemControlParticleSystemClip clipAsset { get; set; }

	public GameObject owner { get; set; }

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		m_LastPlayableTime = float.MaxValue;
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		m_LastPlayableTime = float.MaxValue;
	}

	public override void OnGraphStop(Playable playable)
	{
		ApplyClipCompletedState(applyTrackBindingState: false);
		ResetState();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		GameObject gameObject = ResolveTrackBindingObject(playerData);
		if (m_TrackBindingObject != gameObject)
		{
			m_TrackBindingObject = gameObject;
			m_IsTrackBindingActivated = m_TrackBindingObject != null && m_TrackBindingObject.activeSelf;
		}
		GameObject gameObject2 = ResolveBoundObject(m_TrackBindingObject);
		if (m_BoundObject != gameObject2)
		{
			m_BoundObject = gameObject2;
			m_HasTriedToFindParticleSystems = false;
			m_ControllingParticleSystems = null;
			m_ControllingRootGO = null;
			m_MissingParticleSystemsLogged = false;
			m_LastPlayableTime = float.MaxValue;
			m_LastParticleTimeById.Clear();
		}
		if (Mathf.Approximately(info.weight, 0f))
		{
			if (m_WasInClipLastFrame)
			{
				ApplyClipCompletedState();
				m_LastPlayableTime = float.MaxValue;
				m_LastParticleTimeById.Clear();
			}
			m_WasInClipLastFrame = false;
			return;
		}
		SetTrackBindingObjectActive(active: true);
		SetControllingRootActive(active: true);
		if (m_BoundObject == null)
		{
			m_WasInClipLastFrame = true;
			return;
		}
		TryFindControllingParticleSystem();
		if (!m_ParticleSystemsValid)
		{
			m_WasInClipLastFrame = true;
			return;
		}
		SetControllingRootActive(active: true);
		float num = (float)playable.GetTime();
		for (int i = 0; i < m_ControllingParticleSystems.Count; i++)
		{
			ParticleSystem particleSystem = m_ControllingParticleSystems.get_Item(i);
			if (!(particleSystem == null) && particleSystem.gameObject.activeInHierarchy)
			{
				int instanceID = particleSystem.GetInstanceID();
				float time = particleSystem.time;
				m_LastParticleTimeById.TryGetValue(instanceID, out var value);
				if (m_LastPlayableTime > num || !Mathf.Approximately(time, value))
				{
					SimulateParticleSystem(particleSystem, num, restart: true);
				}
				else if (m_LastPlayableTime < num)
				{
					SimulateParticleSystem(particleSystem, num - m_LastPlayableTime, restart: false);
				}
				m_LastParticleTimeById.set_Item(instanceID, particleSystem.time);
			}
		}
		m_LastPlayableTime = num;
		m_WasInClipLastFrame = true;
	}

	public void CompensateToClipEnd(object playerData)
	{
		GameObject gameObject = ResolveTrackBindingObject(playerData);
		if (m_TrackBindingObject != gameObject)
		{
			m_TrackBindingObject = gameObject;
			m_IsTrackBindingActivated = m_TrackBindingObject != null && m_TrackBindingObject.activeSelf;
		}
		GameObject gameObject2 = ResolveBoundObject(m_TrackBindingObject);
		if (m_BoundObject != gameObject2)
		{
			m_BoundObject = gameObject2;
			m_HasTriedToFindParticleSystems = false;
			m_ControllingParticleSystems = null;
			m_ControllingRootGO = null;
			m_MissingParticleSystemsLogged = false;
			m_LastPlayableTime = float.MaxValue;
			m_LastParticleTimeById.Clear();
		}
		if (m_BoundObject != null)
		{
			TryFindControllingParticleSystem();
		}
		ApplyClipCompletedState();
		m_LastPlayableTime = float.MaxValue;
		m_LastParticleTimeById.Clear();
		m_WasInClipLastFrame = false;
	}

	private static GameObject ResolveTrackBindingObject(object playerData)
	{
		return playerData as GameObject;
	}

	private static GameObject ResolveBoundObject(GameObject trackBindingObject)
	{
		if (trackBindingObject != null)
		{
			ItemEffectControl component = trackBindingObject.GetComponent<ItemEffectControl>();
			if ((bool)component)
			{
				return component.EffectControl?.gameObject;
			}
			EffectControl component2 = trackBindingObject.GetComponent<EffectControl>();
			if ((bool)component2)
			{
				return component2.gameObject;
			}
		}
		return null;
	}

	private void TryFindControllingParticleSystem()
	{
		if (m_HasTriedToFindParticleSystems)
		{
			return;
		}
		m_HasTriedToFindParticleSystems = true;
		if (clipAsset == null || m_BoundObject == null)
		{
			return;
		}
		GameObject boundObject = m_BoundObject;
		string controllingParticleSystemPath = clipAsset.controllingParticleSystemPath;
		Transform transform = (string.IsNullOrEmpty(controllingParticleSystemPath) ? boundObject.transform : boundObject.transform.Find(controllingParticleSystemPath));
		if (transform != null)
		{
			m_ControllingRootGO = transform.gameObject;
		}
		if (m_ControllingRootGO == null)
		{
			if (!m_MissingParticleSystemsLogged)
			{
				MJLog.LogError("WorldItemControlParticleSystemBehaviour, 找不到需要控制的粒子系统根节点。Name: {0}, path: {1}", boundObject.name, controllingParticleSystemPath, ELogModule.WorldItem);
				m_MissingParticleSystemsLogged = true;
			}
			m_HasTriedToFindParticleSystems = false;
			return;
		}
		ParticleSystem[] componentsInChildren = m_ControllingRootGO.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			if (!m_MissingParticleSystemsLogged)
			{
				MJLog.LogError("WorldItemControlParticleSystemBehaviour, 找不到需要控制的粒子系统。Name: {0}, path: {1}", boundObject.name, controllingParticleSystemPath, ELogModule.WorldItem);
				m_MissingParticleSystemsLogged = true;
			}
			m_HasTriedToFindParticleSystems = false;
		}
		else
		{
			m_ControllingParticleSystems = new List<ParticleSystem>(componentsInChildren);
			m_MissingParticleSystemsLogged = false;
			for (int i = 0; i < m_ControllingParticleSystems.Count; i++)
			{
				SetRandomSeedRecursive(m_ControllingParticleSystems.get_Item(i), ++m_RandomSeed);
			}
		}
	}

	private void SimulateParticleSystem(ParticleSystem particleSystem, float time, bool restart)
	{
		float maximumDeltaTime = Time.maximumDeltaTime;
		float num = Mathf.Max(0f, time);
		if (restart)
		{
			particleSystem.Simulate(0f, withChildren: false, restart: true, fixedTimeStep: false);
		}
		while (num > maximumDeltaTime)
		{
			particleSystem.Simulate(maximumDeltaTime, withChildren: false, restart: false, fixedTimeStep: false);
			num -= maximumDeltaTime;
		}
		if (num > 0f)
		{
			particleSystem.Simulate(num, withChildren: false, restart: false, fixedTimeStep: false);
		}
	}

	private static void SetRandomSeedRecursive(ParticleSystem particleSystem, uint randomSeed)
	{
		if (!(particleSystem == null))
		{
			particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
			if (particleSystem.useAutoRandomSeed)
			{
				particleSystem.useAutoRandomSeed = false;
				particleSystem.randomSeed = randomSeed;
			}
			for (int i = 0; i < particleSystem.subEmitters.subEmittersCount; i++)
			{
				SetRandomSeedRecursive(particleSystem.subEmitters.GetSubEmitterSystem(i), randomSeed + (uint)(i + 1));
			}
		}
	}

	private void StopAndClearAllParticleSystems()
	{
		if (!m_ParticleSystemsValid)
		{
			return;
		}
		for (int i = 0; i < m_ControllingParticleSystems.Count; i++)
		{
			ParticleSystem particleSystem = m_ControllingParticleSystems.get_Item(i);
			if ((bool)particleSystem)
			{
				particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
		}
	}

	private void SetAllParticleSystemAutoSimulate(float time)
	{
		if (!m_ParticleSystemsValid)
		{
			return;
		}
		float t = Mathf.Max(0f, time);
		for (int i = 0; i < m_ControllingParticleSystems.Count; i++)
		{
			ParticleSystem particleSystem = m_ControllingParticleSystems.get_Item(i);
			if ((bool)particleSystem)
			{
				particleSystem.Simulate(t, withChildren: true, restart: true, fixedTimeStep: false);
				particleSystem.Play(withChildren: true);
			}
		}
	}

	private void SetControllingRootActive(bool active)
	{
		ItemEffectControl itemEffectControl = ((m_TrackBindingObject != null) ? m_TrackBindingObject.GetComponent<ItemEffectControl>() : null);
		if ((bool)itemEffectControl && (itemEffectControl.SetEffectChildActive(clipAsset?.controllingParticleSystemPath, active) || !itemEffectControl.EffectControl))
		{
			m_IsRootActivated = active;
		}
		else if (!(m_ControllingRootGO == null) && (m_IsRootActivated != active || m_ControllingRootGO.activeSelf != active))
		{
			m_ControllingRootGO.SetActive(active);
			m_IsRootActivated = active;
		}
	}

	private void SetTrackBindingObjectActive(bool active)
	{
		if (!(m_TrackBindingObject == null) && (m_IsTrackBindingActivated != active || m_TrackBindingObject.activeSelf != active))
		{
			m_TrackBindingObject.SetActive(active);
			m_IsTrackBindingActivated = active;
		}
	}

	private void ApplyClipCompletedState(bool applyTrackBindingState = true)
	{
		bool flag = clipAsset != null && clipAsset.stayActiveWhenComplete;
		if (applyTrackBindingState)
		{
			SetTrackBindingObjectActive(flag);
		}
		if (flag)
		{
			SetControllingRootActive(active: true);
			float allParticleSystemAutoSimulate = (Mathf.Approximately(m_LastPlayableTime, float.MaxValue) ? GetFirstValidParticleTime() : m_LastPlayableTime);
			SetAllParticleSystemAutoSimulate(allParticleSystemAutoSimulate);
		}
		else
		{
			StopAndClearAllParticleSystems();
			SetControllingRootActive(active: false);
		}
	}

	private float GetFirstValidParticleTime()
	{
		if (!m_ParticleSystemsValid)
		{
			return 0f;
		}
		for (int i = 0; i < m_ControllingParticleSystems.Count; i++)
		{
			ParticleSystem particleSystem = m_ControllingParticleSystems.get_Item(i);
			if ((bool)particleSystem)
			{
				return particleSystem.time;
			}
		}
		return 0f;
	}

	private void ResetState()
	{
		m_LastPlayableTime = float.MaxValue;
		m_WasInClipLastFrame = false;
		m_IsRootActivated = false;
		m_IsTrackBindingActivated = false;
		m_HasTriedToFindParticleSystems = false;
		m_BoundObject = null;
		m_TrackBindingObject = null;
		m_ControllingParticleSystems = null;
		m_LastParticleTimeById.Clear();
		m_ControllingRootGO = null;
		m_MissingParticleSystemsLogged = false;
	}
}
