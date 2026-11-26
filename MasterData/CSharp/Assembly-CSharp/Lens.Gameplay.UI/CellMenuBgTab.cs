using Azur.Gameplay.UI;
using Lens.Gameplay.UI.MainCity;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMenuBgTab : UIModule
{
	protected const string ACTIVE_ON = "active_on";

	protected const string ACTIVE_OFF = "active_off";

	protected const string IMG_OFF_ICON = "img_offIcon";

	protected const string IMG_ON_ICON = "img_onIcon";

	protected const string TXT_OFF_NAME = "txt_offName";

	protected const string TXT_OFF_NAME_E = "txt_offNameE";

	protected const string TXT_ON_NAME = "txt_onName";

	protected const string TXT_ON_NAME_E = "txt_onNameE";

	protected const string ON_SELECT_CLICK = "on_selectClick";

	protected GameObjectBinderWrapBool m_activeOn;

	protected GameObjectBinderWrapBool m_activeOff;

	protected LImageBinderWrap<string> m_imgOffIcon;

	protected LImageBinderWrap<string> m_imgOnIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtOffName;

	protected LStaticDecorateTxtBinderWrap<string> m_txtOffNameE;

	protected LTextMeshProUGUIBinderWrap<string> m_txtOnName;

	protected LStaticDecorateTxtBinderWrap<string> m_txtOnNameE;

	protected LButtonBinderWrap<UnityAction> m_onSelectClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeOn = new GameObjectBinderWrapBool("active_on", bind);
		m_activeOff = new GameObjectBinderWrapBool("active_off", bind);
		m_imgOffIcon = new LImageBinderWrap<string>("img_offIcon", bind);
		m_imgOnIcon = new LImageBinderWrap<string>("img_onIcon", bind);
		m_txtOffName = new LTextMeshProUGUIBinderWrap<string>("txt_offName", bind);
		m_txtOffNameE = new LStaticDecorateTxtBinderWrap<string>("txt_offNameE", bind);
		m_txtOnName = new LTextMeshProUGUIBinderWrap<string>("txt_onName", bind);
		m_txtOnNameE = new LStaticDecorateTxtBinderWrap<string>("txt_onNameE", bind);
		m_onSelectClick = new LButtonBinderWrap<UnityAction>("on_selectClick", bind);
	}

	public override void Created()
	{
	}

	public void SetTabVisualSelected(bool selected)
	{
		m_activeOn.Value = selected;
		m_activeOff.Value = !selected;
	}

	public void ApplyTabLabels(EMainMenuBgTabType bgTab, EMenuBgChangeCommonSubTab whichTab)
	{
		string value = BuildMenuBgTabIconPath(bgTab, whichTab);
		m_imgOffIcon.Value = value;
		m_imgOnIcon.Value = value;
		string value2 = BuildMenuBgTabDecorateTextKey(bgTab, whichTab);
		m_txtOffNameE.Value = value2;
		m_txtOnNameE.Value = value2;
	}

	public static string BuildMenuBgTabIconPath(EMainMenuBgTabType bgTab, EMenuBgChangeCommonSubTab whichTab)
	{
		if (bgTab == EMainMenuBgTabType.StoryCg)
		{
			if (whichTab != EMenuBgChangeCommonSubTab.First)
			{
				return "UI/Atlas/MainCity/tex_esc_ui_icon_08.png";
			}
			return "UI/Atlas/MainCity/tex_esc_ui_icon_06.png";
		}
		if (whichTab != EMenuBgChangeCommonSubTab.First)
		{
			return "UI/Atlas/MainCity/tex_esc_ui_icon_07.png";
		}
		return "UI/Atlas/MainCity/tex_esc_ui_icon_06.png";
	}

	public static string BuildMenuBgTabDecorateTextKey(EMainMenuBgTabType bgTab, EMenuBgChangeCommonSubTab whichTab)
	{
		if (bgTab == EMainMenuBgTabType.StoryCg)
		{
			if (whichTab != EMenuBgChangeCommonSubTab.First)
			{
				return "esc_setting_5";
			}
			return "esc_setting_4";
		}
		if (whichTab != EMenuBgChangeCommonSubTab.First)
		{
			return "esc_setting_1";
		}
		return "esc_setting_4";
	}
}
