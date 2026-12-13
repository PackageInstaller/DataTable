using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiHomeUIController : UIControllerBase
{
	[AutoBind("./CenterGroup/EntrancePanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_centerRootStateCtrl;

	[AutoBind("./BottomCenterPanel/EntrancePanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomRootStateCtrl;

	[AutoBind("./CenterGroup/EntrancePanel/BGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_centerBgStateCtrl;

	[AutoBind("./CenterGroup/EntrancePanel/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_centerTitleStateCtrl;

	[AutoBind("./CenterGroup/EntrancePanel/RuShiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ruShiBtn;

	[AutoBind("./CenterGroup/EntrancePanel/RuShiButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ruShiBtnStateCtrl;

	[AutoBind("./CenterGroup/EntrancePanel/DuoMoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_duoMoBtn;

	[AutoBind("./CenterGroup/EntrancePanel/DuoMoButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_duoMoBtnStateCtrl;

	[AutoBind("./BottomCenterPanel/EntrancePanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomStateCtrl;

	[AutoBind("./BottomCenterPanel/EntrancePanel/SummonButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_summonBtn;

	[AutoBind("./BottomCenterPanel/EntrancePanel/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeBtn;

	[AutoBind("./BottomCenterPanel/EntrancePanel/ScoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_scoreBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_centerRootStateCtrl, _1 ? "Show" : "Close", false, true);
		new UIPlayingEffectInfo(m_bottomRootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView()
	{
		RefreshCenter();
		RefreshBottom();
	}

	private void RefreshCenter()
	{
		if (!TianDiZhanJiUtils.IsChallengeModeUnlocked(_1: false))
		{
			m_centerBgStateCtrl.SetToUIStateExtra("BG_Morning", true, false);
			m_centerTitleStateCtrl.SetToUIStateExtra("Image1", true, false);
			m_ruShiBtnStateCtrl.SetToUIStateExtra("Selected", true, false);
			m_duoMoBtnStateCtrl.SetToUIStateExtra("Lock", true, false);
		}
		else
		{
			m_centerBgStateCtrl.SetToUIStateExtra("BG_Night", true, false);
			m_centerTitleStateCtrl.SetToUIStateExtra("Image2", true, false);
			m_ruShiBtnStateCtrl.SetToUIStateExtra("UnSelected", true, false);
			m_duoMoBtnStateCtrl.SetToUIStateExtra("Selected", true, false);
		}
	}

	private void RefreshBottom()
	{
	}
}
