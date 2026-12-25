using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

public abstract class GuideActionClickBase : GuideAction
{
	private const float m_protectTime = 0.1f;

	private bool m_isTouchProtecting;

	private bool m_isTouchProtected;

	private float m_leftProtectTime;

	private ButtonEx m_buttonEx;

	private bool m_canTriggerLongPress;

	protected void HandleCommonParamsFrom(int p1)
	{
		int param = GetParam<int>(p1);
		int param2 = GetParam<int>(p1 + 1);
		int param3 = GetParam<int>(p1 + 2);
		if (!m_isTouchProtected)
		{
			m_isTouchProtected = true;
			m_isTouchProtecting = true;
			m_leftProtectTime = 0.1f;
		}
		Singleton<EventManager>.Instance._0024BOb(EventID.GuideHintShowNextClick, param);
		Singleton<EventManager>.Instance._0024COb(EventID.GuideTipShowNextClick, param2, param3, 0);
	}

	protected void CheckAndHandleButtonEx(Transform p1)
	{
		if (m_buttonEx == null || m_buttonEx.transform != p1)
		{
			m_buttonEx = p1.GetComponent<ButtonEx>();
		}
		if (m_buttonEx != null && m_buttonEx.canTriggerLongPress)
		{
			m_canTriggerLongPress = m_buttonEx.canTriggerLongPress;
			m_buttonEx.SetCanTriggerLongPress(p1: false);
		}
	}

	protected sealed override void OnHandle()
	{
		RegisterListener();
		OnTickAction(0f);
	}

	protected override void OnEnd()
	{
		if (m_buttonEx != null && m_canTriggerLongPress)
		{
			m_buttonEx.SetCanTriggerLongPress(p1: true);
		}
		Singleton<GuideManager>.Instance.SetEnableInput(EGuideEnableInputType.UIEvent, p2: false);
		m_isTouchProtecting = false;
		m_isTouchProtected = false;
		UnRegisterListener();
		base.OnEnd();
	}

	public override void OnRelease()
	{
		base.OnRelease();
		m_isTouchProtecting = false;
		m_isTouchProtected = false;
		m_canTriggerLongPress = false;
		m_buttonEx = null;
		UnRegisterListener();
	}

	protected override void OnTick(float p1)
	{
		if (m_isTouchProtecting)
		{
			m_leftProtectTime -= p1;
			if (m_leftProtectTime < 0f)
			{
				m_isTouchProtecting = false;
				Singleton<GuideManager>.Instance.SetEnableInput(EGuideEnableInputType.UIEvent, p2: true);
			}
		}
		OnTickAction(p1);
	}

	protected virtual void RegisterListener()
	{
	}

	protected virtual void UnRegisterListener()
	{
	}

	protected virtual void OnTickAction(float p1)
	{
	}
}
