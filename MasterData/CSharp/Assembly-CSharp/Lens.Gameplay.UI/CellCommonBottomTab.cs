using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellCommonBottomTab : UIModule
{
	protected const string SELECT = "select";

	protected const string UNSELECT = "unselect";

	protected const string ON_CLICK = "onClick";

	protected const string IMG_DARK = "img_dark";

	protected const string IMG_WHITE = "img_white";

	protected const string COLOR_TXT = "color_txt";

	protected const string COLOR_ICON = "color_icon";

	protected const string COLOR_ICON_UNSELECT = "color_iconUnselect";

	protected const string COLOR_ICON_BGUN_SELECT = "color_iconBgunSelect";

	protected const string IMG_ICON_UNSELECT = "img_iconUnselect";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_DESC = "txt_desc";

	protected const string BG = "bg";

	protected const string ACTIVE_RED = "activeRed";

	protected const string ACTIVE_TRACE_ON = "activeTraceOn";

	protected const string ACTIVE_TRACE_OFF = "activeTraceOff";

	protected GameObjectBinderWrapBool m_select;

	protected GameObjectBinderWrapBool m_unselect;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_imgDark;

	protected GameObjectBinderWrapBool m_imgWhite;

	protected LTextMeshProUGUIBinderWrapColor m_colorTxt;

	protected LImageBinderWrapColor m_colorIcon;

	protected LImageBinderWrapColor m_colorIconUnselect;

	protected LImageBinderWrapColor m_colorIconBgunSelect;

	protected LImageBinderWrap<string> m_imgIconUnselect;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_bg;

	protected GameObjectBinderWrapBool m_activeRed;

	protected GameObjectBinderWrapBool m_activeTraceOn;

	protected GameObjectBinderWrapBool m_activeTraceOff;

	protected const string LAYOUT_ELEMENT = "layoutElement";

	protected const string CELL_COMMON_BOTTOM_TAB = "cellCommonBottomTab";

	protected const string REDDOT = "reddot";

	protected LayoutElement m_layoutElement;

	protected LButton m_button;

	protected RectTransform m_reddot;

	private CommonBottomTabItemData m_data;

	private int m_index;

	private bool m_selected;

	private Action<int> onClickCallback;

	public CommonBottomTabParam.Style style;

	public bool activeRed
	{
		get
		{
			return m_activeRed.Value;
		}
		set
		{
			m_activeRed.Value = value;
		}
	}

	public bool activeTraceOn
	{
		get
		{
			return m_activeTraceOn.Value;
		}
		set
		{
			m_activeTraceOn.Value = value;
		}
	}

	public bool activeTraceOff
	{
		get
		{
			return m_activeTraceOff.Value;
		}
		set
		{
			m_activeTraceOff.Value = value;
		}
	}

	public CommonBottomTabItemData Data => m_data;

	public int Index => m_index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_layoutElement = bind.GetComponent<LayoutElement>("layoutElement");
		m_button = bind.GetComponent<LButton>("cellCommonBottomTab");
		m_reddot = bind.GetComponent<RectTransform>("reddot");
		m_select = new GameObjectBinderWrapBool("select", bind);
		m_unselect = new GameObjectBinderWrapBool("unselect", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_imgDark = new GameObjectBinderWrapBool("img_dark", bind);
		m_imgWhite = new GameObjectBinderWrapBool("img_white", bind);
		m_colorTxt = new LTextMeshProUGUIBinderWrapColor("color_txt", bind);
		m_colorIcon = new LImageBinderWrapColor("color_icon", bind);
		m_colorIconUnselect = new LImageBinderWrapColor("color_iconUnselect", bind);
		m_colorIconBgunSelect = new LImageBinderWrapColor("color_iconBgunSelect", bind);
		m_imgIconUnselect = new LImageBinderWrap<string>("img_iconUnselect", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_bg = new GameObjectBinderWrapBool("bg", bind);
		m_activeRed = new GameObjectBinderWrapBool("activeRed", bind);
		m_activeTraceOn = new GameObjectBinderWrapBool("activeTraceOn", bind);
		m_activeTraceOff = new GameObjectBinderWrapBool("activeTraceOff", bind);
	}

	public override void Created()
	{
		m_onClick.Add = _OnClick;
	}

	public void SetData(CommonBottomTabItemData data, int index, CommonBottomTabParam.Style style, int selectIndex, Action<int> onClick)
	{
		if (data != null)
		{
			m_data = data;
			m_index = index;
			m_selected = m_index != selectIndex;
			onClickCallback = onClick;
			this.style = style;
			RefreshShow();
			RefreshStyle();
			RefreshView();
			if (string.IsNullOrEmpty(data.reddot) && string.IsNullOrEmpty(data.luaReddot))
			{
				m_reddot.gameObject?.SetActive(value: false);
				return;
			}
			if (AzurWorld.RedDotMgr?.GetRedDot(data.reddot) == null)
			{
				m_reddot.gameObject?.SetActive(value: false);
				return;
			}
			SetRedDot(data.reddot);
			SetLuaRedDot(data.luaReddot);
		}
	}

	private void RefreshShow()
	{
		m_imgIcon.Value = m_data.icon;
		m_imgIconUnselect.Value = m_data.icon;
		m_txtDesc.Value = m_data.title;
		activeTraceOn = m_data.activeTrace;
		activeTraceOff = m_data.activeTrace;
	}

	private void RefreshView()
	{
		m_select.Value = m_selected;
		m_unselect.Value = !m_selected;
		m_bg.Value = m_selected;
		if (m_selected)
		{
			if (m_data.pos_redotOn.HasValue)
			{
				m_reddot.anchoredPosition = m_data.pos_redotOn.Value;
			}
			else
			{
				m_reddot.anchoredPosition = new Vector2(-17.9f, -16.68f);
			}
		}
		else if (!m_selected)
		{
			if (m_data.pos_redotOff.HasValue)
			{
				m_reddot.anchoredPosition = (Application.isMobilePlatform ? (m_data.pos_redotOff.Value + new Vector2(15.85f, 0f)) : m_data.pos_redotOff.Value);
			}
			else
			{
				m_reddot.anchoredPosition = new Vector2(Application.isMobilePlatform ? (-99.060005f) : (-114.91f), -16.68f);
			}
		}
		m_layoutElement.preferredWidth = (m_selected ? 262 : 48);
	}

	private void RefreshStyle()
	{
		m_imgDark.Value = style == CommonBottomTabParam.Style.Dark;
		m_imgWhite.Value = style == CommonBottomTabParam.Style.White;
		switch (style)
		{
		case CommonBottomTabParam.Style.Dark:
			m_colorTxt.Value = Color.white;
			m_colorIcon.Value = Color.white;
			m_colorIconUnselect.Value = new Color(0f, 0f, 0f, 0.4f);
			m_colorIconBgunSelect.Value = new Color(1f, 1f, 1f, 0.6f);
			break;
		case CommonBottomTabParam.Style.White:
		{
			ColorUtility.TryParseHtmlString("#3D4865", out var color);
			m_colorTxt.Value = color;
			m_colorIcon.Value = color;
			m_colorIconUnselect.Value = new Color(1f, 1f, 1f, 0.4f);
			color.a = 0.4f;
			m_colorIconBgunSelect.Value = color;
			break;
		}
		}
	}

	public void SetSelected(bool selected)
	{
		m_selected = selected;
		if (m_data != null)
		{
			RefreshView();
		}
	}

	public void SetRedDot(string n)
	{
		if (!string.IsNullOrEmpty(n) && m_reddot != null && AzurWorld.Instance.inGame)
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer(n, m_reddot.gameObject);
		}
	}

	public void SetLuaRedDot(string n)
	{
		if (!string.IsNullOrEmpty(n) && m_reddot != null && AzurWorld.Instance.inGame)
		{
			LuaShitManager.L_ReddotManager.DoAction("registerReddot", m_reddot, n);
		}
	}

	private void _OnClick()
	{
		onClickCallback?.Invoke(m_index);
	}

	public override void OnClose()
	{
		m_data = null;
		onClickCallback = null;
		base.OnClose();
	}

	public void TryPerformClick()
	{
		m_button?.PerformClick();
	}
}
