using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRuneUp : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_LEVEL = "txt_level";

	protected const string TXT_NEXT_LEVEL = "txt_nextLevel";

	protected const string IMG_ICON_BG = "img_iconBg";

	protected const string COLOR_ICON_BG = "color_iconBg";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextLevel;

	protected LImageBinderWrap<string> m_imgIconBg;

	protected LImageBinderWrapColor m_colorIconBg;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtNextLevel = new LTextMeshProUGUIBinderWrap<string>("txt_nextLevel", bind);
		m_imgIconBg = new LImageBinderWrap<string>("img_iconBg", bind);
		m_colorIconBg = new LImageBinderWrapColor("color_iconBg", bind);
	}

	public override void Created()
	{
	}

	public void OnInit(string path, string level, string nextLevel, string bgPath, Color bgColor)
	{
		m_imgIcon.Value = path;
		m_txtLevel.Value = level;
		m_txtNextLevel.Value = nextLevel;
		m_imgIconBg.Value = bgPath;
		m_colorIconBg.Value = bgColor;
	}
}
