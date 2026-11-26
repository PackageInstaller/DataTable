using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Framework;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletModelEffectComponent : IClass
{
	private enum EBulletModelState
	{
		None,
		Normal,
		Dead
	}

	private EBulletModelState m_modelState;

	private IEffect m_bulletModelEffect;

	private int m_endHandle;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		if (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION && m_modelState == EBulletModelState.Normal && m_bulletModelEffect != null)
		{
			SetHeadState(show: false);
			if (m_bulletModelEffect.freeTime > 0)
			{
				m_bulletModelEffect.ToFree();
			}
			SetShowState(state: false);
		}
		m_modelState = EBulletModelState.None;
		TimerMgr.instance.Stop(m_endHandle);
		m_endHandle = 0;
		m_bulletModelEffect = null;
	}

	public void OnInit(IEffect _modelEffect, float catchUpTime = 0f)
	{
		m_modelState = EBulletModelState.Normal;
		m_bulletModelEffect = _modelEffect;
		m_endHandle = 0;
		SetHeadState(show: true);
		if (!(m_bulletModelEffect is EffectControl effectControl))
		{
			return;
		}
		foreach (MonoBehaviour item in effectControl.subEffectsMono)
		{
			(item as ISubEffect)?.Play();
		}
		if (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION)
		{
			List<Animator> animator = effectControl.animator;
			if (animator != null)
			{
				foreach (Animator item2 in animator)
				{
					if (!item2.IsNull())
					{
						item2.enabled = true;
					}
				}
			}
			int frame = 1 + Mathf.CeilToInt(catchUpTime / TimeManager.fixedDeltaTime);
			m_bulletModelEffect.Play(frame);
			m_bulletModelEffect.RefreshParticlePlaybackSpeed();
			return;
		}
		m_bulletModelEffect.Play(1);
		m_bulletModelEffect.RefreshParticlePlaybackSpeed();
		List<Animator> animator2 = effectControl.animator;
		string startTriggerName = effectControl.startTriggerName;
		if (animator2 == null)
		{
			return;
		}
		foreach (Animator item3 in animator2)
		{
			if (!item3.IsNull())
			{
				item3.enabled = true;
				if ((bool)item3.runtimeAnimatorController && item3.HasState(0, startTriggerName.GetHashCode()))
				{
					item3.Play(startTriggerName, 0);
				}
				item3.speed = 0f;
			}
		}
	}

	public void OnBulletEnd()
	{
		if (m_modelState != EBulletModelState.Dead)
		{
			m_modelState = EBulletModelState.Dead;
			SetHeadState(show: false);
			if (m_bulletModelEffect.freeTime <= 0)
			{
				SetShowState(state: false);
				return;
			}
			m_bulletModelEffect.ToFree();
			TimerMgr.instance.Stop(m_endHandle);
			m_endHandle = TimerMgr.instance.Once(OnModelEffectEndHandle, (float)m_bulletModelEffect.freeTime / 1000f);
		}
	}

	private void OnModelEffectEndHandle(float d)
	{
		TimerMgr.instance.Stop(m_endHandle);
		m_endHandle = 0;
		SetShowState(state: false);
	}

	private void SetShowState(bool state)
	{
		m_modelState = EBulletModelState.None;
		if (m_bulletModelEffect is EffectControl { gameObject: var gameObject } && gameObject.activeSelf != state)
		{
			gameObject.SetActive(state);
		}
	}

	public void OnFree()
	{
		m_bulletModelEffect?.OnFree();
	}

	public void Update(float deltaTime)
	{
		if (m_modelState != EBulletModelState.None && m_bulletModelEffect is EffectControl)
		{
			m_bulletModelEffect.Evaluate(deltaTime);
		}
	}

	private void SetHeadState(bool show)
	{
		if (!(m_bulletModelEffect is EffectControl effectControl))
		{
			return;
		}
		if (effectControl.bulletHeadNodes != null)
		{
			foreach (GameObject bulletHeadNode in effectControl.bulletHeadNodes)
			{
				if (!bulletHeadNode.IsNull())
				{
					bulletHeadNode.gameObject.layer = (show ? 6 : 13);
					Light component = bulletHeadNode.GetComponent<Light>();
					if ((bool)component)
					{
						component.enabled = show;
					}
				}
			}
		}
		if (effectControl.particleSystemArr == null)
		{
			return;
		}
		foreach (ParticleSystem item in effectControl.particleSystemArr)
		{
			if (!item.IsNull())
			{
				ParticleSystem.EmissionModule emission = item.emission;
				emission.enabled = show;
			}
		}
	}
}
