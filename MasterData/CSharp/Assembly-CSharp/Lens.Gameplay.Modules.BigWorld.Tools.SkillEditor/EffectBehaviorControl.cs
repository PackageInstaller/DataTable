using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools.SkillEditor;

public class EffectBehaviorControl : MonoBehaviour
{
	private ParticleSystem[] m_particles;

	private Animation[] m_animations;

	private Animator[] m_animators;

	private IEffect[] m_effects;

	private float m_percent;

	private int m_frameCount = 301;

	private int m_currentFrame;

	private bool isPlaying;

	public GameObject owner;

	private List<uint> particleSeed = new List<uint>();

	private float frameDeltaTime = 1f / 60f;

	private uint randomSeed = 114514u;

	private float m_playSpeed = 1f;

	private int m_lastFrane = -1;

	public void SetRecordDuration(float seconds)
	{
		m_frameCount = Mathf.RoundToInt(seconds * 60f) + 1;
	}

	public void PlayEffect(float percent, int frame, bool trailing = false)
	{
		m_currentFrame = frame;
		m_percent = percent;
		FindComponets();
		PlayBackAnimation();
		PlayBackAnimator();
		PlayBackParticle(frame, trailing);
		PlayEffect(frame, trailing);
		isPlaying = true;
	}

	public void Init(Transform character)
	{
		FindComponets();
		if (m_effects != null)
		{
			IEffect[] effects = m_effects;
			for (int i = 0; i < effects.Length; i++)
			{
				effects[i].SetTarget(character);
			}
		}
	}

	public void Stop()
	{
		isPlaying = false;
		m_currentFrame = 0;
		StopParticle();
		StopAnimation();
		m_lastFrane = -1;
	}

	public void Start()
	{
		if (m_lastFrane == 0)
		{
			return;
		}
		m_lastFrane = 0;
		for (int i = 0; i < m_particles.Length; i++)
		{
			ParticleSystem particleSystem = m_particles[i];
			particleSystem.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
			if (particleSystem.useAutoRandomSeed)
			{
				particleSystem.randomSeed = randomSeed;
			}
			else if (i < particleSeed.Count)
			{
				particleSystem.randomSeed = particleSeed.get_Item(i);
			}
			particleSystem.time = 0f;
			particleSystem.Play(withChildren: false);
			particleSystem.Simulate(0f, withChildren: false, restart: true);
		}
	}

	private void PlayEffect(int frame, bool trailing = false)
	{
		if (m_effects != null)
		{
			IEffect[] effects = m_effects;
			for (int i = 0; i < effects.Length; i++)
			{
				effects[i].SetTime((float)frame * frameDeltaTime);
			}
		}
	}

	private void PlayBackParticle(int frame, bool trailing = false)
	{
		if (m_particles != null)
		{
			if (frame == m_lastFrane)
			{
				return;
			}
			bool flag = m_lastFrane >= 0 && frame > m_lastFrane;
			for (int i = 0; i < m_particles.Length; i++)
			{
				ParticleSystem particleSystem = m_particles[i];
				bool flag2 = particleSystem.trails.enabled || particleSystem.trails.mode == ParticleSystemTrailMode.Ribbon;
				if (flag | flag2)
				{
					float num = (float)(frame - m_lastFrane) * frameDeltaTime;
					particleSystem.Simulate(num * m_playSpeed, withChildren: false, restart: false, fixedTimeStep: false);
					continue;
				}
				particleSystem.Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
				if (particleSystem.useAutoRandomSeed)
				{
					particleSystem.randomSeed = randomSeed;
				}
				else if (i < particleSeed.Count)
				{
					particleSystem.randomSeed = particleSeed.get_Item(i);
				}
				particleSystem.time = 0f;
				particleSystem.Play(withChildren: false);
				particleSystem.Simulate(0f, withChildren: false, restart: true);
				particleSystem.Simulate(frameDeltaTime * (float)frame * m_playSpeed, withChildren: false, restart: false, fixedTimeStep: false);
				particleSystem.Play(withChildren: false);
			}
		}
		m_lastFrane = frame;
	}

	private void StopParticle()
	{
		if (m_particles != null)
		{
			ParticleSystem[] particles = m_particles;
			for (int i = 0; i < particles.Length; i++)
			{
				particles[i].Pause(withChildren: true);
			}
		}
	}

	private void PlayBackAnimation()
	{
		if (m_animations == null)
		{
			return;
		}
		Animation[] animations = m_animations;
		foreach (Animation animation in animations)
		{
			if ((bool)animation.clip)
			{
				AnimationState animationState = animation.get_Item(animation.clip.name);
				if ((bool)animationState)
				{
					animation.Play(animationState.name);
					animationState.time = m_percent * m_playSpeed;
					animationState.speed = 0f;
				}
			}
		}
	}

	private void StopAnimation()
	{
		if (m_animations == null)
		{
			return;
		}
		Animation[] animations = m_animations;
		foreach (Animation animation in animations)
		{
			if ((bool)animation.clip)
			{
				animation.Stop();
			}
		}
	}

	private void PlayBackAnimator()
	{
		if (m_animators == null)
		{
			return;
		}
		Animator[] animators = m_animators;
		foreach (Animator animator in animators)
		{
			if (!(animator.runtimeAnimatorController == null) && animator.runtimeAnimatorController.animationClips.Length != 0)
			{
				float playbackTime = (float)m_currentFrame * (1f / 60f) * m_playSpeed;
				if (m_currentFrame < m_frameCount)
				{
					animator.playbackTime = playbackTime;
					animator.Update(0f);
				}
			}
		}
	}

	private void FindComponets()
	{
		if (m_animations == null)
		{
			m_animations = owner.GetComponentsInChildren<Animation>();
		}
		if (m_animators == null)
		{
			m_animators = owner.GetComponentsInChildren<Animator>();
			if (m_animators != null)
			{
				Animator[] animators = m_animators;
				foreach (Animator animator in animators)
				{
					animator.Rebind();
					animator.StopPlayback();
					animator.recorderStartTime = 0f;
					animator.StartRecording(m_frameCount);
					for (int j = 1; j <= m_frameCount; j++)
					{
						animator.Update(1f / 60f);
					}
					animator.StopRecording();
					animator.StartPlayback();
					animator.playbackTime = 0f;
					animator.Update(0f);
				}
			}
		}
		if (m_particles == null)
		{
			m_particles = owner.GetComponentsInChildren<ParticleSystem>();
			List<ParticleSystem> list = new List<ParticleSystem>(owner.GetComponentsInChildren<ParticleSystem>());
			for (int num = list.Count - 1; num >= 0; num--)
			{
				bool flag = false;
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					if ((bool)list.get_Item(num2) && list.get_Item(num2).subEmitters.enabled)
					{
						for (int k = 0; k < list.get_Item(num2).subEmitters.subEmittersCount; k++)
						{
							if ((bool)list.get_Item(num) && (bool)list.get_Item(num2).subEmitters.GetSubEmitterSystem(k) && list.get_Item(num).GetInstanceID() == list.get_Item(num2).subEmitters.GetSubEmitterSystem(k).GetInstanceID())
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						break;
					}
				}
				if (flag)
				{
					list.RemoveAt(num);
				}
			}
			m_particles = list.ToArray();
			particleSeed.Clear();
			ParticleSystem[] particles = m_particles;
			foreach (ParticleSystem particleSystem in particles)
			{
				particleSeed.Add(particleSystem.randomSeed);
			}
		}
		if (m_effects == null)
		{
			IEffect[] componentsInChildren = owner.GetComponentsInChildren<EffectControl>();
			m_effects = componentsInChildren;
		}
	}

	public void ResetComponent()
	{
		particleSeed.Clear();
		ParticleSystem[] particles = m_particles;
		foreach (ParticleSystem particleSystem in particles)
		{
			particleSeed.Add(particleSystem.randomSeed);
		}
		m_animations = null;
		m_animators = null;
		m_particles = null;
		m_playSpeed = 1f;
	}

	public void RePlay()
	{
		isPlaying = false;
		FindComponets();
		PlayBackAnimation();
		PlayBackAnimator();
		PlayBackParticle(m_currentFrame);
		isPlaying = true;
		particleSeed.Clear();
	}

	public void SetPlaySpeed(float playSpeed)
	{
		if (!(playSpeed <= 0f))
		{
			m_playSpeed = playSpeed;
		}
	}
}
