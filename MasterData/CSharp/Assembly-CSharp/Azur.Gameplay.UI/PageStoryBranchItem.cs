using System;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class PageStoryBranchItem : UIModule
{
	protected class Const
	{
		public const string toggle_select = "toggle_select";

		public const string pos_buttonLine = "pos_buttonLine";

		public const string active_buttonBg = "active_buttonBg";

		public const string rect_line1 = "rect_line1";

		public const string rect_line2 = "rect_line2";

		public const string dialogButtonSelectText = "dialogButtonSelectText";

		public const string dialogButtonUnSelectText = "dialogButtonUnSelectText";

		public const string active_shortcut_key = "active_shortcut_key";

		public const string onClick = "onClick";

		public const string onPointEnter = "onPointEnter";
	}

	private const string TOGGLE_SELECT = "toggle_select";

	private const string POS_BUTTONLINE = "pos_buttonLine";

	private const string ACTIVE_BUTTON_BG = "active_buttonBg";

	private const string RECT_LINE1 = "rect_line1";

	private const string RECT_LINE2 = "rect_line2";

	private const string DIALOG_BUTTON_SELECT_TEXT = "dialogButtonSelectText";

	private const string DIALOG_BUTTON_UN_SELECT_TEXT = "dialogButtonUnSelectText";

	private const string ACTIVE_SHORTCUT_KEY = "active_shortcut_key";

	private const string ON_CLICK = "onClick";

	private const string ON_POINT_ENTER = "onPointEnter";

	private LToggleBinderWrapBool m_toggleSelect;

	private RectTransformBinderWrapVector3 m_posButtonLine;

	private GameObjectBinderWrapBool m_activeButtonBg;

	private RectTransformBinderWrapVector2 m_rectLine1;

	private RectTransformBinderWrapVector2 m_rectLine2;

	private LTextMeshProUGUIBinderWrap<string> m_dialogButtonSelectText;

	private LTextMeshProUGUIBinderWrap<string> m_dialogButtonUnSelectText;

	private GameObjectBinderWrapBool m_activeShortcutKey;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LButtonBinderWrap<UnityAction> m_onPointEnter;

	private PageStoryBranchItemData m_data;

	private bool m_isSelect;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleSelect = new LToggleBinderWrapBool("toggle_select", bind);
		m_posButtonLine = new RectTransformBinderWrapVector3("pos_buttonLine", bind);
		m_activeButtonBg = new GameObjectBinderWrapBool("active_buttonBg", bind);
		m_rectLine1 = new RectTransformBinderWrapVector2("rect_line1", bind);
		m_rectLine2 = new RectTransformBinderWrapVector2("rect_line2", bind);
		m_dialogButtonSelectText = new LTextMeshProUGUIBinderWrap<string>("dialogButtonSelectText", bind);
		m_dialogButtonUnSelectText = new LTextMeshProUGUIBinderWrap<string>("dialogButtonUnSelectText", bind);
		m_activeShortcutKey = new GameObjectBinderWrapBool("active_shortcut_key", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_onPointEnter = new LButtonBinderWrap<UnityAction>("onPointEnter", bind);
	}

	public override void Created()
	{
		m_toggleSelect.Value = false;
		m_posButtonLine.Value = new Vector2(-148.3f, -121.9f);
		m_activeButtonBg.Value = false;
		m_rectLine1.Value = new Vector2(100f, 33f);
		m_rectLine2.Value = new Vector2(100f, 33f);
		m_dialogButtonSelectText.Value = "";
		m_dialogButtonUnSelectText.Value = "";
		m_activeShortcutKey.Value = AppConfigManager.IsPcPlatformForUI;
		m_onClick.Add = OnClick;
		m_onPointEnter.Add = OnPointClick;
	}

	public void SetData(PageStoryBranchItemData data)
	{
		m_data = data;
	}

	private void OnClick()
	{
		m_data.clickCallback?.Invoke();
	}

	private void OnPointClick()
	{
		if (!m_isSelect)
		{
			m_data.onPointEnterCallback?.Invoke(m_data.index);
		}
	}

	public void RefreshState(int length, int selectedIndex)
	{
		m_isSelect = selectedIndex == m_data.index;
		m_toggleSelect.Value = m_isSelect;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_activeButtonBg.Value = m_isSelect;
		}
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("dialogButtonSelectText");
		lTextMeshProUGUI.text = m_data.dialogButtonSelectText;
		int lineCount = lTextMeshProUGUI.textInfo.lineCount;
		if (lineCount >= 3)
		{
			if (AppConfigManager.IsPcPlatformForUI)
			{
				lTextMeshProUGUI.fontSize = 20f;
			}
			else
			{
				lTextMeshProUGUI.fontSize = 24f;
			}
		}
		else if (AppConfigManager.IsPcPlatformForUI)
		{
			lTextMeshProUGUI.fontSize = 22f;
		}
		else
		{
			lTextMeshProUGUI.fontSize = 26f;
		}
		LTextMeshProUGUI lTextMeshProUGUI2 = bind.Get<LTextMeshProUGUI>("dialogButtonUnSelectText");
		lTextMeshProUGUI2.text = m_data.dialogButtonUnSelectText;
		if (lTextMeshProUGUI.textInfo.lineCount >= 3)
		{
			if (AppConfigManager.IsPcPlatformForUI)
			{
				lTextMeshProUGUI2.fontSize = 20f;
			}
			else
			{
				lTextMeshProUGUI2.fontSize = 24f;
			}
		}
		else if (AppConfigManager.IsPcPlatformForUI)
		{
			lTextMeshProUGUI2.fontSize = 22f;
		}
		else
		{
			lTextMeshProUGUI2.fontSize = 26f;
		}
		m_rectLine1.Value = new Vector2(100f, 33f + (float)m_data.index * 70f + (float)(Math.Max(lineCount - 1, 0) * 7));
		m_rectLine2.Value = new Vector2(100f, 33f + (float)(length - 1 - m_data.index) * 70f + (float)(Math.Max(lineCount - 1, 0) * 7));
	}

	public override void OnClose()
	{
		m_data = null;
		m_onClick.Remove = OnClick;
		m_onPointEnter.Remove = OnPointClick;
	}
}
