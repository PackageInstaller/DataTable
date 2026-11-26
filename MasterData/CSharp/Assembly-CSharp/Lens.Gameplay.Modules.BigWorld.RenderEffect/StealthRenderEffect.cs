using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.RenderEffect;

public class StealthRenderEffect : IClass
{
	public enum EStealthState
	{
		None,
		Stealth
	}

	private EStealthState m_stealthState;

	private bool m_inFading;

	private AvatarBehaviour m_avatarBev;

	private RenderBevAgent m_renderBev;

	private BattleConfigData.StealthEffect m_stealthEffectConfig;

	private StealthElementTempData m_stealthElementTempData;

	private float m_fadeVal = -1f;

	private float m_curTime;

	private float m_tarFade;

	private float m_startFade = 1f;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool inFading => m_inFading;

	public EStealthState stealthState => m_stealthState;

	public float fadeVal => m_fadeVal;

	public void Init(AvatarBehaviour avatarBehaviour)
	{
		m_avatarBev = avatarBehaviour;
		m_renderBev = avatarBehaviour.renderBev;
		m_stealthEffectConfig = BattleConfigManager.Data.stealthEffect;
	}

	public void EnterStealth(StealthElementTempData tempData = default(StealthElementTempData))
	{
		if (m_stealthState != EStealthState.Stealth)
		{
			m_stealthState = EStealthState.Stealth;
			m_stealthElementTempData = tempData;
			switch (m_stealthElementTempData.stealthType)
			{
			case EStealthType.Normal:
				m_renderBev.BitmapIceOn(val: true, ERenderLayer.Stealth);
				m_tarFade = m_stealthEffectConfig.fadeClip;
				break;
			case EStealthType.Hidden:
				m_renderBev.BitmapIceOn(val: false, ERenderLayer.Stealth);
				m_tarFade = tempData.percent;
				break;
			}
			m_startFade = m_renderBev.GetFadeVal(ERenderLayer.Stealth);
			m_curTime = 0f;
			StartFade(0f);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_inFading)
		{
			float num = ((m_stealthState == EStealthState.Stealth) ? m_stealthElementTempData.transitionTime : m_stealthElementTempData.exitTransitionTime);
			if (m_curTime < num)
			{
				m_curTime += deltaTime;
				StartFade(m_curTime);
			}
		}
	}

	private void StartFade(float time)
	{
		float num = ((m_stealthState == EStealthState.Stealth) ? m_stealthElementTempData.transitionTime : m_stealthElementTempData.exitTransitionTime);
		float rate = ((num == 0f) ? 1f : (time / num));
		StartFadeByRate(rate);
	}

	private void StartFadeByRate(float rate)
	{
		m_inFading = rate < 1f;
		float b = ((m_stealthState == EStealthState.Stealth) ? m_tarFade : 1f);
		m_fadeVal = Mathf.Lerp(m_startFade, b, rate);
		m_renderBev.ApplyFade(m_fadeVal, ERenderLayer.Stealth);
		if (rate >= 1f)
		{
			m_renderBev.BitmapIceOn(val: false, ERenderLayer.Stealth);
		}
		if (rate >= 1f && m_stealthState != EStealthState.Stealth)
		{
			m_renderBev.CancelFade(ERenderLayer.Stealth);
		}
		if (m_renderBev.GetFadeVal() == 0f)
		{
			m_avatarBev.shadowBev.EnableShadow(enable: false, ShadowBevAgent.ELayer.Skill);
		}
		else
		{
			m_avatarBev.shadowBev.CancelShadow(ShadowBevAgent.ELayer.Skill);
		}
	}

	public void ExitStealth()
	{
		if (m_stealthState == EStealthState.Stealth)
		{
			m_stealthState = EStealthState.None;
			m_startFade = m_renderBev.GetFadeVal(ERenderLayer.Stealth);
			m_curTime = 0f;
			StartFade(0f);
		}
	}

	public void OnReset()
	{
		m_renderBev.CancelFade(ERenderLayer.Stealth);
		m_renderBev.BitmapIceOn(val: false, ERenderLayer.Stealth);
		m_avatarBev.shadowBev.CancelShadow(ShadowBevAgent.ELayer.Skill);
		m_renderBev = null;
		m_avatarBev = null;
		m_stealthState = EStealthState.None;
		m_curTime = 0f;
		m_tarFade = 0f;
		m_startFade = 1f;
		m_fadeVal = -1f;
		m_stealthElementTempData = default;
		m_inFading = false;
	}
}
