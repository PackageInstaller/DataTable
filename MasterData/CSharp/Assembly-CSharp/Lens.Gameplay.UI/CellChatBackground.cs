using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellChatBackground : UIModule
{
	private const string GO_USING = "go_using";

	private const string GO_SELECT = "go_select";

	private const string GO_LOCK = "go_lock";

	private const string GO_RED_DOT = "go_redDot";

	private const string BTN_CLICK = "btn_click";

	private const string IMG_BACKGROUND_BG = "img_backgroundBg";

	private const string GO_EMPTY = "go_empty";

	private const string GO_NORMAL = "go_normal";

	private GameObjectBinderWrapBool m_goUsing;

	private GameObjectBinderWrapBool m_goSelect;

	private GameObjectBinderWrapBool m_goLock;

	private GameObjectBinderWrapBool m_goRedDot;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private LImageBinderWrap<string> m_imgBackgroundBg;

	private GameObjectBinderWrapBool m_goEmpty;

	private GameObjectBinderWrapBool m_goNormal;

	private const string REDDOT_NORMAL = "reddotNormal";

	private RectTransform m_reddotNormal;

	private int m_id;

	private string m_RedDotKey;

	private Action<int> m_callBack;

	private ChatBubbleBackgroundOptions m_options;

	private bool m_hasEmptyState;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_goUsing = new GameObjectBinderWrapBool("go_using", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goRedDot = new GameObjectBinderWrapBool("go_redDot", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_imgBackgroundBg = new LImageBinderWrap<string>("img_backgroundBg", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_goNormal = new GameObjectBinderWrapBool("go_normal", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_callBack = null;
		m_btnClick.Remove = OnBtnClick;
		RemoveRedDots();
	}

	public void OnSetData(ChatBubbleBackgroundOptions options, Action<int> callback, bool empty = false)
	{
		m_hasEmptyState = empty;
		if (m_hasEmptyState)
		{
			m_goLock.Value = false;
			m_goUsing.Value = false;
			m_goNormal.Value = false;
			m_goSelect.Value = false;
			m_goEmpty.Value = true;
		}
		else if (options != null)
		{
			m_goEmpty.Value = false;
			m_goNormal.Value = true;
			m_id = options.m_id;
			m_callBack = callback;
			m_options = options;
			TDChatBg data = TDBaseTable<TDChatBgTable, TDChatBg, int>.GetData(m_id);
			if (data != null)
			{
				m_imgBackgroundBg.Value = data.resSmall[0];
			}
			OnSetStatus();
			if (m_options.m_status != BubbleBackGroundStatus.Lock)
			{
				RefreshRedDot();
			}
			else
			{
				m_reddotNormal.gameObject.SetActive(value: false);
			}
		}
	}

	public void RefreshDataStatus(BubbleBackGroundStatus status)
	{
		m_options.m_status = status;
		OnSetStatus();
	}

	public int GetById()
	{
		return m_id;
	}

	public BubbleBackGroundStatus GetByStatus()
	{
		return m_options.m_status;
	}

	public void OnInitSelect(int id)
	{
		OnSetSelect(m_id.Equals(id));
	}

	public void OnSetSelect(bool isShow)
	{
		m_goSelect.Value = isShow;
		if (isShow)
		{
			ClearNewRedDot();
		}
	}

	public bool HasEmptyState()
	{
		return m_hasEmptyState;
	}

	private void OnSetStatus()
	{
		m_goLock.Value = false;
		m_goUsing.Value = false;
		switch (m_options.m_status)
		{
		case BubbleBackGroundStatus.Lock:
			m_goLock.Value = true;
			break;
		case BubbleBackGroundStatus.InUse:
			m_goUsing.Value = true;
			break;
		case BubbleBackGroundStatus.NotInUse:
			break;
		}
	}

	private void OnBtnClick()
	{
		if (!m_hasEmptyState)
		{
			m_callBack?.Invoke(m_id);
		}
	}

	private void RefreshRedDot()
	{
		m_RedDotKey = string.Format("{0}_{1}", "FriendChatTipBackground", m_id);
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_RedDotKey, m_reddotNormal.gameObject);
	}

	private void ClearNewRedDot()
	{
		if (m_RedDotKey != null && !AzurWorld.RedDotMgr.HaveNew(m_RedDotKey))
		{
			AzurWorld.RedDotMgr.MarkNew(m_RedDotKey);
			AzurWorld.RedDotMgr.RefreshRedDot(m_RedDotKey);
		}
	}

	private void RemoveRedDots()
	{
		if (m_RedDotKey != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_RedDotKey);
		}
		m_RedDotKey = null;
	}
}
