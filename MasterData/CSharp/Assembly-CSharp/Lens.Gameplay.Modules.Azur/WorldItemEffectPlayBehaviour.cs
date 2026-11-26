using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemEffectPlayBehaviour : WorldItemBehaviourBaseV2<WorldItemEffectPlayPerformance>
{
	private bool m_IsFreeing;

	protected override void OnPlay(WorldItemEffectPlayPerformance perform)
	{
		ClearFreeing();
	}

	protected override void OnTick(float deltaTime)
	{
		if (!TryGetPerform(m_CurrentPerformName, out var perform))
		{
			m_IsPlaying = false;
			return;
		}
		if (perform.isPlay)
		{
			PlayEffect();
			return;
		}
		if (m_IsFreeing)
		{
			m_PassTime += deltaTime;
			if (m_PassTime >= m_Duration)
			{
				Deactivate();
			}
			return;
		}
		EffectControl effectControl = GetEffectControl();
		if (!effectControl || !effectControl.gameObject.activeInHierarchy)
		{
			Deactivate();
			return;
		}
		IEffect effect = effectControl;
		m_Duration = Mathf.Max(0f, (float)effect.freeTime * 0.001f);
		if ((effectControl.endFreeMode & EffectControl.EEndMode.AutoFade) != 0)
		{
			m_Duration = Mathf.Max(m_Duration, Mathf.Max(effectControl.fadeDuration, 1f / 60f));
		}
		m_PassTime = 0f;
		m_IsFreeing = true;
		effect.ToFree();
		if (m_Duration <= 0f)
		{
			Deactivate();
		}
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (!(normalizedTime < 1f) && TryGetPerform(performName, out var perform))
		{
			m_CurrentPerformName = perform.performanceName;
			m_DelayTimer = 0f;
			ClearFreeing();
			if (!perform.isPlay)
			{
				Deactivate();
				return;
			}
			m_IsPlaying = true;
			PlayEffect();
		}
	}

	private void PlayEffect()
	{
		m_IsPlaying = false;
		gameObject.SetActive(value: true);
		EffectControl effectControl = GetEffectControl();
		if ((bool)effectControl)
		{
			effectControl.ResetFadeState();
			((IEffect)effectControl).Play();
		}
	}

	private EffectControl GetEffectControl()
	{
		EffectControl component = gameObject.GetComponent<EffectControl>();
		if ((bool)component)
		{
			return component;
		}
		ItemEffectControl component2 = gameObject.GetComponent<ItemEffectControl>();
		if ((bool)component2)
		{
			return component2.EffectControl;
		}
		return gameObject.GetComponentInChildren<EffectControl>(includeInactive: true);
	}

	private void Deactivate()
	{
		m_IsPlaying = false;
		ClearFreeing();
		gameObject.SetActive(value: false);
	}

	private void ClearFreeing()
	{
		m_IsFreeing = false;
		m_PassTime = 0f;
		m_Duration = 0f;
	}

	protected override void OnStop(string performName)
	{
		ClearFreeing();
	}

	public override void StopAll()
	{
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
		m_DelayTimer = 0f;
		ClearFreeing();
	}

	protected override void ResetRuntime()
	{
		base.ResetRuntime();
		ClearFreeing();
	}
}
