using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public abstract class ShopTabItemBase : UIModule
{
	protected Animator m_animTabSelectStateChange;

	protected LTabItem m_lTabItem;

	protected LButtonBinderWrap<UnityAction>? m_onclickLock;

	protected bool cacheSelectedState;

	protected void InitTabItemBase(LTabItem tabItem, Animator anim, LButtonBinderWrap<UnityAction>? onclickLock)
	{
		m_lTabItem = tabItem;
		m_animTabSelectStateChange = anim;
		m_onclickLock = onclickLock;
	}

	protected virtual string GetLockMessage()
	{
		return string.Empty;
	}

	protected virtual void OnClickLock()
	{
		string lockMessage = GetLockMessage();
		if (!string.IsNullOrEmpty(lockMessage))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(lockMessage);
		}
	}

	public override void Created()
	{
		if (m_onclickLock.HasValue)
		{
			LButtonBinderWrap<UnityAction> value = m_onclickLock.Value;
			value.Add = OnClickLock;
		}
		cacheSelectedState = m_lTabItem != null && m_lTabItem.isOn;
	}

	public override void OnClose()
	{
		if (m_onclickLock.HasValue)
		{
			LButtonBinderWrap<UnityAction> value = m_onclickLock.Value;
			value.Remove = OnClickLock;
		}
	}

	public void SetTabGroup(LTabGroup group)
	{
		if (m_lTabItem != null)
		{
			m_lTabItem.Group = group;
		}
	}

	public virtual void Click()
	{
		if (m_lTabItem != null)
		{
			m_lTabItem.isOn = true;
		}
	}

	public void RefreshSelectState(bool forceUpdate = false)
	{
		if (!(m_lTabItem == null) && !(m_animTabSelectStateChange == null))
		{
			bool isOn = m_lTabItem.isOn;
			if ((isOn != cacheSelectedState) | forceUpdate)
			{
				string text = (isOn ? "Pressed" : "Normal");
				m_animTabSelectStateChange.ResetTrigger(text);
				m_animTabSelectStateChange.SetTrigger(text);
			}
			cacheSelectedState = isOn;
		}
	}
}
