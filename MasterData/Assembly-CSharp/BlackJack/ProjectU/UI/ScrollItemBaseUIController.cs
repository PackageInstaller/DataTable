using System;
using BlackJack.BJFramework.Runtime.UI;
using MarchingBytes;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ScrollItemBaseUIController : UIControllerBase
{
	public Action<UIControllerBase> EventOnUIItemNeedFill;

	public Action<UIControllerBase> EventOnUIItemClick;

	public Action<UIControllerBase> EventOnUIItemDoubleClick;

	public Action<UIControllerBase> EventOnUIItem3DTouch;

	public Action<UIControllerBase> EventOnUIItemLongClick;

	public Action<UIControllerBase> EventOnUIItemLongStartClick;

	public Action<UIControllerBase> EventOnUIItemLongEndClick;

	public int m_itemIndex;

	public UIControllerBase m_ownerCtrl;

	private ThreeDTouchEventListener m_3dTouchEventTrigger;

	private Button m_button;

	public int ItemIndex
	{
		get
		{
			return m_itemIndex;
		}
		set
		{
			m_itemIndex = value;
		}
	}

	public virtual void Init(UIControllerBase _1, bool _1 = true)
	{
		m_ownerCtrl = _1;
		PoolObject component = GetComponent<PoolObject>();
		if (component != null)
		{
			component.EventOnScrollCellIndex += ScrollCellIndex;
		}
		m_button = GetComponent<Button>();
		if ((m_button != null) & _1)
		{
			m_button.enabled = true;
			m_button.onClick.AddListener(OnScrollItemClick);
			if (m_button as ButtonEx != null)
			{
				(m_button as ButtonEx).onDoubleClick.AddListener(OnScrollItemDoubleClick);
				(m_button as ButtonEx).onLongPressing.AddListener(OnScrollItemLongPressClick);
				(m_button as ButtonEx).onLongPressStart.AddListener(OnScrollItemLongPressStart);
				(m_button as ButtonEx).onLongPressEnd.AddListener(OnScrollItemLongPressEnd);
			}
		}
		m_3dTouchEventTrigger = GetComponent<ThreeDTouchEventListener>();
		if ((m_3dTouchEventTrigger != null) & _1)
		{
			m_3dTouchEventTrigger.EventOnThreeDTouchTriggered += OnScrollItem3DTouch;
		}
	}

	public void ScrollCellIndex(int _1)
	{
		m_itemIndex = _1;
		if (EventOnUIItemNeedFill != null)
		{
			EventOnUIItemNeedFill(m_ownerCtrl);
		}
	}

	public void OnScrollItemClick()
	{
		if (UIControllerBase.CheckAndUpdateCurrFrameButtonClickStateInfo() && (!(m_3dTouchEventTrigger != null) || !m_3dTouchEventTrigger.IsThreeDTouchTriggered) && EventOnUIItemClick != null)
		{
			EventOnUIItemClick(m_ownerCtrl);
		}
	}

	public void OnScrollItemDoubleClick()
	{
		if ((!(m_3dTouchEventTrigger != null) || !m_3dTouchEventTrigger.IsThreeDTouchTriggered) && EventOnUIItemDoubleClick != null)
		{
			EventOnUIItemDoubleClick(m_ownerCtrl);
		}
	}

	public void OnScrollItemLongPressClick()
	{
		if ((!(m_3dTouchEventTrigger != null) || !m_3dTouchEventTrigger.IsThreeDTouchTriggered) && EventOnUIItemLongClick != null)
		{
			EventOnUIItemLongClick(m_ownerCtrl);
		}
	}

	public void OnScrollItemLongPressStart()
	{
		if ((!(m_3dTouchEventTrigger != null) || !m_3dTouchEventTrigger.IsThreeDTouchTriggered) && EventOnUIItemLongStartClick != null)
		{
			EventOnUIItemLongStartClick(m_ownerCtrl);
		}
	}

	public void OnScrollItemLongPressEnd()
	{
		if ((!(m_3dTouchEventTrigger != null) || !m_3dTouchEventTrigger.IsThreeDTouchTriggered) && EventOnUIItemLongEndClick != null)
		{
			EventOnUIItemLongEndClick(m_ownerCtrl);
		}
	}

	public void OnScrollItem3DTouch()
	{
		Debug.Log("ScrollItemBaseUIController -- OnScrollItem3DTouch");
		if (EventOnUIItem3DTouch != null)
		{
			EventOnUIItem3DTouch(m_ownerCtrl);
		}
	}

	public void EnableLongClick()
	{
		if (m_button as ButtonEx != null)
		{
			(m_button as ButtonEx).SetCanTriggerLongPress(_1: true);
		}
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		EventOnUIItemNeedFill = _1;
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		EventOnUIItemClick = _1;
	}
}
