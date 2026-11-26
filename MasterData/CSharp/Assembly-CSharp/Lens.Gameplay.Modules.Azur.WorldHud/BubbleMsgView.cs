using Azur.Gameplay.Core.Play;
using Lens.Gameplay.Managers.I18NManager;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class BubbleMsgView : HudSysView
{
	private BubbleMsgMono m_MsgMono;

	private int m_Timer;

	private Animator m_Animator;

	private float lastMonoScale = 1f;

	private BubbleMsgToken m_Token => (BubbleMsgToken)m_DataHandler.UserToken;

	public override void OnReset()
	{
		base.OnReset();
		m_MsgMono = null;
		TimerMgr.instance.Stop(m_Timer);
		m_Timer = 0;
		lastMonoScale = 1f;
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
	}

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		base.OnGameObjectLoadDone(gameObject);
		m_MsgMono = gameObject.GetComponent<BubbleMsgMono>();
		m_MsgMono.OnReset();
		if (!string.IsNullOrEmpty(m_Token.backgroundPath))
		{
			m_MsgMono.SetBackGround(m_Token.backgroundPath);
		}
		if (!string.IsNullOrEmpty(m_Token.iconPath))
		{
			m_MsgMono.SetIcon(m_Token.iconPath);
		}
		m_Animator = gameObject.GetComponent<Animator>();
		m_Animator?.SetBool("show", value: true);
		I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
	}

	public override void RefreshView()
	{
		base.RefreshView();
		if (!m_Token.forceReplace && TimerMgr.instance.Find(m_Timer))
		{
			return;
		}
		if (m_Token.text != null)
		{
			m_MsgMono?.SetText(m_Token.text.Value);
		}
		TimerMgr.instance.Stop(m_Timer);
		m_DataHandler.SetVisible(visble: true, WorldHudDefine.EHudHideReason.BubbleMsgDuration);
		if (m_Token.duration > 0f)
		{
			m_Timer = TimerMgr.instance.Once((float d) =>
			{
				m_DataHandler.SetVisible(visble: false, WorldHudDefine.EHudHideReason.BubbleMsgDuration);
				TimerMgr.instance.Stop(m_Timer);
				m_Timer = 0;
			}, m_Token.duration);
		}
	}

	private void OnLanguageChanged(EI18NEvent evt, object param)
	{
	}

	public override void CaculateTransform()
	{
		bool flag = false;
		if (m_Animator.runtimeAnimatorController != null)
		{
			AnimatorStateInfo currentAnimatorStateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.normalizedTime < 0.99f && currentAnimatorStateInfo.normalizedTime > 0f)
			{
				flag = true;
			}
		}
		if (parent.ScaleDirty || flag)
		{
			base.CaculateTransform();
			if (m_RectTransform != null && m_NativeSize != Vector2.zero)
			{
				m_RectTransform.sizeDelta = m_NativeSize * m_Scale * m_MsgMono.Scale;
				parent.RecalculateLayout();
			}
		}
	}

	protected override void SetActive(bool active)
	{
		if (m_Animator == null)
		{
			m_gameObject.SetActive(active);
		}
		else
		{
			m_Animator.SetBool("show", active);
		}
	}
}
