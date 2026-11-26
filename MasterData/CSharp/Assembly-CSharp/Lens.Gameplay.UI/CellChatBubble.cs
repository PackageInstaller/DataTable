using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellChatBubble : UIModule
{
	private const string IMG_BUBBLE_BG = "img_bubbleBg";

	private const string GO_USING = "go_using";

	private const string GO_SELECT = "go_select";

	private const string GO_LOCK = "go_lock";

	private const string GO_RED_DOT = "go_redDot";

	private const string BTN_CLICK = "btn_click";

	private const string GO_NORMAL = "go_normal";

	private const string COLOR_BUBBLE = "color_bubble";

	private const string TXT_BUBBLE = "txt_bubble";

	private const string GO_EMPTY = "go_empty";

	private const string GO_NORMAL_BG = "go_normal_bg";

	private LImageBinderWrap<string> m_imgBubbleBg;

	private GameObjectBinderWrapBool m_goUsing;

	private GameObjectBinderWrapBool m_goSelect;

	private GameObjectBinderWrapBool m_goLock;

	private GameObjectBinderWrapBool m_goRedDot;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private GameObjectBinderWrapBool m_goNormal;

	private LTextMeshProUGUIBinderWrapColor m_colorBubble;

	private LTextMeshProUGUIBinderWrap<string> m_txtBubble;

	private GameObjectBinderWrapBool m_goEmpty;

	private GameObjectBinderWrapBool m_goNormalBg;

	private const string REDDOT_NORMAL = "reddotNormal";

	private RectTransform m_reddotNormal;

	private int m_id;

	private string m_RedDotKey;

	private Action<int> m_callBack;

	private ChatBubbleBackgroundOptions m_options;

	private Color m_bubbleTxtColor = new Color(79f / 255f, 82f / 255f, 93f / 255f, 1f);

	private bool m_hasEmptyState;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_imgBubbleBg = new LImageBinderWrap<string>("img_bubbleBg", bind);
		m_goUsing = new GameObjectBinderWrapBool("go_using", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goRedDot = new GameObjectBinderWrapBool("go_redDot", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_goNormal = new GameObjectBinderWrapBool("go_normal", bind);
		m_colorBubble = new LTextMeshProUGUIBinderWrapColor("color_bubble", bind);
		m_txtBubble = new LTextMeshProUGUIBinderWrap<string>("txt_bubble", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_goNormalBg = new GameObjectBinderWrapBool("go_normal_bg", bind);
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
		else
		{
			if (options == null)
			{
				return;
			}
			m_goEmpty.Value = false;
			m_goNormal.Value = true;
			m_id = options.m_id;
			m_callBack = callback;
			m_options = options;
			TDChatBubble data = TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetData(m_id);
			if (data != null)
			{
				m_imgBubbleBg.Value = data.res[0];
				m_txtBubble.Value = TDWordsTable.GetValue("ui_chat_bubble_preview_text");
				if (ColorUtility.TryParseHtmlString(data.textColor, out var color))
				{
					m_colorBubble.Value = color;
				}
				else
				{
					m_colorBubble.Value = m_bubbleTxtColor;
				}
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
		m_goNormalBg.Value = m_options.m_status == BubbleBackGroundStatus.NotInUse && !isShow;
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
		m_goNormalBg.Value = false;
		switch (m_options.m_status)
		{
		case BubbleBackGroundStatus.Lock:
			m_goLock.Value = true;
			break;
		case BubbleBackGroundStatus.NotInUse:
			if (!m_goSelect.Value)
			{
				m_goNormalBg.Value = true;
			}
			break;
		case BubbleBackGroundStatus.InUse:
			m_goUsing.Value = true;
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
		m_RedDotKey = string.Format("{0}_{1}", "FriendChatTipBubble", m_id);
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_RedDotKey, m_reddotNormal.gameObject);
	}

	public void ClearNewRedDot()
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
