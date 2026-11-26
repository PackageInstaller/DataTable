using System;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellWorldLevel : UIModule
{
	protected const string ON_CLICK = "onClick";

	protected const string TEXT_LEVEL = "text_level";

	protected const string GO_CONTENT = "go_content";

	protected const string GO_NORMAL = "go_normal";

	protected const string GO_TITLE_NORMAL = "go_titleNormal";

	protected const string GO_TITLE_CURLEVEL = "go_titleCurlevel";

	protected const string TEXT_TITLE = "text_title";

	protected const string SHOW_MASK_ACTIVE = "showMaskActive";

	protected const string BACK_BG = "backBg";

	protected const string FRONT_BG = "frontBg";

	protected const string TEXT_TITLE_ACTIVE = "textTitleActive";

	protected const string GO_NORMAL_LOCK = "go_NormalLock";

	protected const string GO_FOCUS_LOCK = "go_focusLock";

	protected const string GO_CURRENT_BG = "go_currentBg";

	protected const string COLOR_FOCUS_SIZE_BACK_BG = "colorFocusSizeBackBg";

	protected const string COLOR_FOCUS_SIZE_FRONT_BG = "colorFocusSizeFrontBg";

	protected const string LV_TITLE_RANGE = "lvTitleRange";

	protected const string M_LEVEL_SIGN = "m_levelSign";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LTextBinderWrap<string> m_textLevel;

	protected GameObjectBinderWrapBool m_goContent;

	protected GameObjectBinderWrapBool m_goNormal;

	protected GameObjectBinderWrapBool m_goTitleNormal;

	protected GameObjectBinderWrapBool m_goTitleCurlevel;

	protected LTextMeshProUGUIBinderWrap<string> m_textTitle;

	protected GameObjectBinderWrapBool m_showMaskActive;

	protected LImageBinderWrap<string> m_backBg;

	protected LImageBinderWrap<string> m_frontBg;

	protected GameObjectBinderWrapBool m_textTitleActive;

	protected GameObjectBinderWrapBool m_goNormalLock;

	protected GameObjectBinderWrapBool m_goFocusLock;

	protected GameObjectBinderWrapBool m_goCurrentBg;

	protected LImageBinderWrapColor m_colorFocusSizeBackBg;

	protected LImageBinderWrapColor m_colorFocusSizeFrontBg;

	protected LTextBinderWrap<string> m_lvTitleRange;

	protected GameObjectBinderWrapBool m_mLevelSign;

	private const string PathWorldDifficultyLevelBg = "UI/Atlas/WorldLevel/tex_difficultyswitch_word_{0:D2}.png";

	private const string PathWorldDifficultyPatternIcon = "UI/Atlas/WorldLevel/tex_world_difficulty_pattern_icon_{0:D2}.png";

	private static readonly Color ColorLocked = ParseColor("#A0A0A0FF");

	private static readonly Color ColorNormal = ParseColor("#FFFFFFFF");

	private int m_listIndex;

	private bool m_isCurrent;

	private Action<int> m_onCellClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_textLevel = new LTextBinderWrap<string>("text_level", bind);
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_goNormal = new GameObjectBinderWrapBool("go_normal", bind);
		m_goTitleNormal = new GameObjectBinderWrapBool("go_titleNormal", bind);
		m_goTitleCurlevel = new GameObjectBinderWrapBool("go_titleCurlevel", bind);
		m_textTitle = new LTextMeshProUGUIBinderWrap<string>("text_title", bind);
		m_showMaskActive = new GameObjectBinderWrapBool("showMaskActive", bind);
		m_backBg = new LImageBinderWrap<string>("backBg", bind);
		m_frontBg = new LImageBinderWrap<string>("frontBg", bind);
		m_textTitleActive = new GameObjectBinderWrapBool("textTitleActive", bind);
		m_goNormalLock = new GameObjectBinderWrapBool("go_NormalLock", bind);
		m_goFocusLock = new GameObjectBinderWrapBool("go_focusLock", bind);
		m_goCurrentBg = new GameObjectBinderWrapBool("go_currentBg", bind);
		m_colorFocusSizeBackBg = new LImageBinderWrapColor("colorFocusSizeBackBg", bind);
		m_colorFocusSizeFrontBg = new LImageBinderWrapColor("colorFocusSizeFrontBg", bind);
		m_lvTitleRange = new LTextBinderWrap<string>("lvTitleRange", bind);
		m_mLevelSign = new GameObjectBinderWrapBool("m_levelSign", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	public override void OnClose()
	{
		m_onClick.Remove = OnClick;
		m_onCellClick = null;
		base.OnClose();
	}

	public void SetData(MapLvTabData data, int listIndex, Action<int> onCellClick)
	{
		m_listIndex = listIndex;
		m_onCellClick = onCellClick;
		ApplyMapLvTabData(data);
	}

	private void OnClick()
	{
		m_onCellClick?.Invoke(m_listIndex);
	}

	public void SetSelected(bool selected)
	{
		m_mLevelSign.Value = selected && m_isCurrent;
	}

	private void ApplyMapLvTabData(MapLvTabData data)
	{
		if (data != null)
		{
			m_isCurrent = data.isCurrent;
			bool flag = !data.isUnlocked;
			bool isCurrent = data.isCurrent;
			m_textLevel.Value = data.romanNumeral;
			m_textTitle.Value = data.title;
			m_lvTitleRange.Value = data.desc ?? "";
			m_goContent.Value = true;
			m_goNormalLock.Value = flag;
			m_goFocusLock.Value = flag;
			m_colorFocusSizeBackBg.Value = (flag ? ColorLocked : ColorNormal);
			m_showMaskActive.Value = true;
			m_goNormal.Value = !flag && !isCurrent;
			m_goCurrentBg.Value = isCurrent && !flag;
			m_goTitleNormal.Value = !isCurrent && !flag;
			m_goTitleCurlevel.Value = isCurrent && !flag;
			m_textTitleActive.Value = !flag;
			ApplyWorldLevelPresentation(data);
		}
	}

	private void ApplyWorldLevelPresentation(MapLvTabData data)
	{
		int value = ((data.difficultLv > 0) ? data.difficultLv : (data.index + 1));
		value = Mathf.Clamp(value, 1, 7);
		m_backBg.Value = $"UI/Atlas/WorldLevel/tex_world_difficulty_pattern_icon_{value:D2}.png";
		m_frontBg.Value = $"UI/Atlas/WorldLevel/tex_difficultyswitch_word_{value:D2}.png";
	}

	private static Color ParseColor(string html)
	{
		if (!ColorUtility.TryParseHtmlString(html, out var color))
		{
			return Color.white;
		}
		return color;
	}
}
