using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuyChallengeTicketUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyTicketButton;

	[AutoBind("./Detail/Button/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_priceText;

	[AutoBind("./Detail/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./Detail/SurplusGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftBuyTicketCountText;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		ClosePanel(_1: true);
		SetButtonClickListener("m_closeButton", OnCloseButtonClick);
	}

	public void UpdateAndShowBuyInfo()
	{
		ConfigDataArenaTicketPriceInfo configDataArenaTicketPriceInfo = m_playerContext.GamePlayer._0024vBD();
		ArenaPlayerInfo arenaPlayerInfo = m_playerContext.GamePlayer._0024KBD();
		m_priceText.text = configDataArenaTicketPriceInfo.Price.ToString();
		m_countText.text = configDataArenaTicketPriceInfo.Count.ToString();
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_ArenaTicketBuyNums);
		m_leftBuyTicketCountText.text = $"{num - arenaPlayerInfo.BoughtTicketTimes}次";
		m_mainUIState.SetToUIStateExtra("Show");
	}

	public void ClosePanel(bool _1 = false)
	{
		m_mainUIState.SetToUIStateExtra("Close", _1);
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		ClosePanel(_1: true);
	}
}
