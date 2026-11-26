using Azur.Gameplay.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;

public class CellMapCommonFrameTop : UIModule
{
	private const string TitleIcon = "title_icon";

	private const string TitleIconBg = "title_icon_bg";

	private const string GoTitleIcon = "go_title_icon_bg";

	private const string TitleName = "title_name";

	private const string TitleSite = "title_site";

	private LImageBinderWrap<string> m_titleIcon;

	private LImageBinderWrap<string> m_titleIconBg;

	private GameObjectBinderWrapBool m_goTitleIconBg;

	private LTextMeshProUGUIBinderWrap<string> m_titleName;

	private LTextMeshProUGUIBinderWrap<string> m_titleSite;

	public override void BindComponent()
	{
		base.BindComponent();
		m_titleIcon = new LImageBinderWrap<string>("title_icon", bind);
		m_titleIconBg = new LImageBinderWrap<string>("title_icon_bg", bind);
		m_goTitleIconBg = new GameObjectBinderWrapBool("go_title_icon_bg", bind);
		m_titleName = new LTextMeshProUGUIBinderWrap<string>("title_name", bind);
		m_titleSite = new LTextMeshProUGUIBinderWrap<string>("title_site", bind);
	}

	public override void Created()
	{
	}

	public void SetData(MapCommonFrameTopData data)
	{
		m_titleIcon.Value = data.IconPath;
		m_titleName.Value = data.Name;
		m_titleSite.Value = data.Site;
	}

	public void SetIconBg(string iconPath)
	{
		if (iconPath == string.Empty)
		{
			m_goTitleIconBg.Value = false;
			return;
		}
		m_goTitleIconBg.Value = true;
		m_titleIconBg.Value = iconPath;
	}
}
