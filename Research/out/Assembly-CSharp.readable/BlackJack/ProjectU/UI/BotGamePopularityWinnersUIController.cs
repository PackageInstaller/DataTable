using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class BotGamePopularityWinnersUIController : UIControllerBase
{
	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./ArrowGroup/Left", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_previousButton;

	[AutoBind("./ArrowGroup/Right", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_nextButton;

	[AutoBind("./Root/LeftGroup/CoverGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_cover;

	[AutoBind("./Root/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftPageRoot;

	[AutoBind("./Root/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightPageRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelState;

	[AutoBind("./ChangeState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_turnState;

	private BotGamePopularityWinnerPageUIController m_leftPage;

	private BotGamePopularityWinnerPageUIController m_rightPage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftPage = GameObjectUtility.AddControllerToGameObject<BotGamePopularityWinnerPageUIController>(m_leftPageRoot);
		m_rightPage = GameObjectUtility.AddControllerToGameObject<BotGamePopularityWinnerPageUIController>(m_rightPageRoot);
	}

	public void ShowPages(BotGamePopularityWinnerInfo p1, BotGamePopularityWinnerInfo p2, int p3, bool p4, bool p5)
	{
		m_cover.SetActiveSafely(p1 == null);
		m_rightPageRoot.SetActiveSafely(p2 != null);
		m_previousButton.SetActiveSafely(p4);
		m_nextButton.SetActiveSafely(p5);
		m_leftPage.ShowPage(p1, p1 != null && p1.EntryId == p3);
		m_rightPage.ShowPage(p2, p2 != null && p2.EntryId == p3);
	}

	public UIProcess GetShowOrCloseProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public UIProcess GetTurnProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_turnState, "Show", p3: false, p4: true));
	}
}
