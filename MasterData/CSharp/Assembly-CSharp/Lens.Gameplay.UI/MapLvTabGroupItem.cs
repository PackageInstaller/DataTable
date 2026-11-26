using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapLvTabGroupItem : UIModule
{
	protected const string TXT_TITLE = "txt_Title";

	protected const string GO_SMALL_CURRENT = "go_small_Current";

	protected const string IMG_LEV2 = "img_lev2";

	protected const string IMG_NEXT_LV_ICON = "img_next_lvIcon";

	protected const string GO_SMALL = "go_small";

	protected const string GO_SELECT = "go_select";

	protected const string SMALL_LEVEL = "small_level";

	protected const string GO_SMALL_LOCK = "go_smallLock";

	protected const string GO_SELECT_LOCK = "go_selectLock";

	protected const string GO_SELECT_CURRENT = "go_select_Current";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected GameObjectBinderWrapBool m_goSmallCurrent;

	protected LImageBinderWrap<string> m_imgLev2;

	protected LImageBinderWrap<string> m_imgNextLvIcon;

	protected GameObjectBinderWrapBool m_goSmall;

	protected GameObjectBinderWrapBool m_goSelect;

	protected LImageBinderWrap<string> m_smallLevel;

	protected GameObjectBinderWrapBool m_goSmallLock;

	protected GameObjectBinderWrapBool m_goSelectLock;

	protected GameObjectBinderWrapBool m_goSelectCurrent;

	protected const string RECT_TRANSFORM = "rectTransform";

	protected const string L_TAB_ITEM = "lTabItem";

	protected RectTransform m_rectTransform;

	protected LTabItem m_lTabItem;

	private const string PathWorldDifficultyLevelBg = "UI/Atlas/WorldLevel/tex_difficultyswitch_word_{0:D2}.png";

	private const string PathWorldDifficultyPatternIcon = "UI/Atlas/WorldLevel/tex_world_difficulty_pattern_icon_{0:D2}.png";

	private bool? m_forceSelected;

	public MapLvTabData TabData { get; private set; }

	public RectTransform RectTrans => m_rectTransform;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectTransform = bind.GetComponent<RectTransform>("rectTransform");
		m_lTabItem = bind.GetComponent<LTabItem>("lTabItem");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_Title", bind);
		m_goSmallCurrent = new GameObjectBinderWrapBool("go_small_Current", bind);
		m_imgLev2 = new LImageBinderWrap<string>("img_lev2", bind);
		m_imgNextLvIcon = new LImageBinderWrap<string>("img_next_lvIcon", bind);
		m_goSmall = new GameObjectBinderWrapBool("go_small", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_smallLevel = new LImageBinderWrap<string>("small_level", bind);
		m_goSmallLock = new GameObjectBinderWrapBool("go_smallLock", bind);
		m_goSelectLock = new GameObjectBinderWrapBool("go_selectLock", bind);
		m_goSelectCurrent = new GameObjectBinderWrapBool("go_select_Current", bind);
	}

	public override void Created()
	{
	}

	public void SetTabGroup(LTabGroup group)
	{
		if (m_lTabItem != null)
		{
			m_lTabItem.Group = group;
		}
		m_forceSelected = null;
		RefreshSelectState();
	}

	public void SetForceSelected(bool selected)
	{
		m_forceSelected = selected;
		RefreshSelectState();
	}

	public void RefreshSelectState()
	{
		bool flag = m_forceSelected ?? (m_lTabItem != null && m_lTabItem.isOn);
		bool flag2 = TabData != null && !TabData.isUnlocked;
		bool flag3 = TabData != null && TabData.isCurrent;
		m_goSmall.Value = !flag;
		m_goSelect.Value = flag;
		m_goSmallLock.Value = !flag & flag2;
		m_goSelectLock.Value = flag & flag2;
		m_goSmallCurrent.Value = !flag & flag3;
		m_goSelectCurrent.Value = flag & flag3;
	}

	public void InitData(MapLvTabData data)
	{
		TabData = data;
		if (m_lTabItem != null)
		{
			m_lTabItem.id = data.index;
		}
		m_txtTitle.Value = data.title;
		ApplyWorldLevelPresentation(data);
		RefreshSelectState();
	}

	public void RefreshData(MapLvTabData data)
	{
		TabData = data;
		m_txtTitle.Value = data.title;
		ApplyWorldLevelPresentation(data);
		RefreshSelectState();
	}

	private void ApplyWorldLevelPresentation(MapLvTabData data)
	{
		int value = ((data.difficultLv > 0) ? data.difficultLv : (data.index + 1));
		value = Mathf.Clamp(value, 1, 7);
		m_imgLev2.Value = $"UI/Atlas/WorldLevel/tex_difficultyswitch_word_{value:D2}.png";
		m_imgNextLvIcon.Value = $"UI/Atlas/WorldLevel/tex_world_difficulty_pattern_icon_{value:D2}.png";
		m_smallLevel.Value = $"UI/Atlas/WorldLevel/tex_difficultyswitch_word_{value:D2}.png";
	}
}
