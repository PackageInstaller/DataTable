using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBuildSideToggleButtonUIController : UIControllerBase
{
	private int m_index;

	private bool m_isCold;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectedUIStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectedButtonEx;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemUIStateController;

	[AutoBind("./Detail/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityBgImage;

	[AutoBind("./Detail/HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIconImage;

	public int Index => m_index;

	public void UpdateView(int _1, bool _1 = false)
	{
		m_index = _1;
		GuildExpeditionTeamInfo guildExpeditionTeamInfo = ((GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>()?.GamePlayer)?._0024mxd())?.GetExpeditionTeam(m_index);
		m_isCold = guildExpeditionTeamInfo?.ColdState ?? false;
		if (_1)
		{
			m_itemUIStateController.SetToUIStateExtra("Lock");
		}
		else if (guildExpeditionTeamInfo != null && guildExpeditionTeamInfo.ColdState)
		{
			m_itemUIStateController.SetToUIStateExtra("CoolDown");
			if (guildExpeditionTeamInfo.CharIds.Count <= 0)
			{
				m_headIconImage.SetActiveSafely(_1: false);
				m_qualityBgImage.SetActiveSafely(_1: false);
			}
			else
			{
				UIUtility.SetSmallHeadIcon(m_headIconImage, m_qualityBgImage, guildExpeditionTeamInfo.CharIds.get_Item(0));
			}
		}
		else if (guildExpeditionTeamInfo == null || guildExpeditionTeamInfo.CharIds.Count <= 0)
		{
			m_itemUIStateController.SetToUIStateExtra("Empty");
		}
		else
		{
			UIUtility.SetSmallHeadIcon(m_headIconImage, m_qualityBgImage, guildExpeditionTeamInfo.CharIds.get_Item(0));
			m_itemUIStateController.SetToUIStateExtra("Normal");
		}
	}

	public void UpdateSelectedView(bool _1)
	{
		if (!m_isCold)
		{
			m_selectedUIStateController.SetToUIStateExtra(_1 ? "Select" : "Unselect");
		}
		else
		{
			m_selectedUIStateController.SetToUIStateExtra("Unselect");
		}
	}
}
