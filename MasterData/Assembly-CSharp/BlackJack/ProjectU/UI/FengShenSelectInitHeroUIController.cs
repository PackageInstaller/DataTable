using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenSelectInitHeroUIController : UIControllerBase
{
	private const string ChiefState_Unlock = "Normal";

	private const string ChiefState_Lock = "Gray";

	private const string RoundState_Unfinished = "UnFinished";

	private const string RoundState_Now = "Now";

	private const string RoundState_Finished = "Finished";

	private const string RoundState_FinishedNow = "FinishedNow";

	private const string UnlockDescTextPath = "TipGroup/DescText";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./TaskButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_taskButton;

	[AutoBind("./TaskButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_taskRedMark;

	[AutoBind("./LeftPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftStateCtrl;

	[AutoBind("./LeftPanel/SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftSelectBtn;

	[AutoBind("./LeftPanel/CharNameGroup1/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftHeroDetailBtn;

	[AutoBind("./LeftPanel/ZhouMuGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftZhoumu;

	[AutoBind("./LeftPanel/ZhouMuGroup/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftDetailBtn;

	[AutoBind("./LeftPanel/ZhouMuGroup/ZhouMu1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftZhoumu1;

	[AutoBind("./LeftPanel/ZhouMuGroup/ZhouMu2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftZhoumu2;

	[AutoBind("./LeftPanel/ZhouMuGroup/ZhouMu3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftZhoumu3;

	[AutoBind("./RightPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightStateCtrl;

	[AutoBind("./RightPanel/SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightSelectBtn;

	[AutoBind("./RightPanel/CharNameGroup2/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightHeroDetailBtn;

	[AutoBind("./RightPanel/ZhouMuGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightZhoumu;

	[AutoBind("./RightPanel/ZhouMuGroup/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightDetailBtn;

	[AutoBind("./RightPanel/ZhouMuGroup/ZhouMu1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightZhoumu1;

	[AutoBind("./RightPanel/ZhouMuGroup/ZhouMu2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightZhoumu2;

	[AutoBind("./RightPanel/ZhouMuGroup/ZhouMu3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightZhoumu3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int _1, int _1, bool _1, int _1, bool _1)
	{
		int chiefCompleteRound = FengShenGameUtil.GetChiefCompleteRound(_1);
		int chiefCompleteRound2 = FengShenGameUtil.GetChiefCompleteRound(_1);
		int chiefNextRoundId = FengShenGameUtil.GetChiefNextRoundId(_1);
		int chiefNextRoundId2 = FengShenGameUtil.GetChiefNextRoundId(_1);
		int roundIndex = GetRoundIndex(_1, chiefCompleteRound);
		int roundIndex2 = GetRoundIndex(_1, chiefCompleteRound2);
		UpdateRoundUI(roundIndex, roundIndex2);
		UpdateLockUI(chiefNextRoundId, _1, chiefNextRoundId2, _1);
		UpdateRedMark();
	}

	public void UpdateRedMark()
	{
		m_taskRedMark.SetActiveSafely(FengShenGameUtil.HaveMissionRedMark());
	}

	private void UpdateRoundUI(int _1, int _1)
	{
		m_leftZhoumu.SetActiveSafely(_1 >= 0);
		m_rightZhoumu.SetActiveSafely(_1 >= 0);
		m_leftZhoumu1.SetToUIStateExtra("UnFinished");
		m_leftZhoumu2.SetToUIStateExtra("UnFinished");
		m_leftZhoumu3.SetToUIStateExtra("UnFinished");
		m_rightZhoumu1.SetToUIStateExtra("UnFinished");
		m_rightZhoumu2.SetToUIStateExtra("UnFinished");
		m_rightZhoumu3.SetToUIStateExtra("UnFinished");
		switch (_1)
		{
		case -1:
			m_leftZhoumu1.SetToUIStateExtra("Now");
			break;
		case 0:
			m_leftZhoumu1.SetToUIStateExtra("Finished");
			m_leftZhoumu2.SetToUIStateExtra("Now");
			break;
		case 1:
			m_leftZhoumu1.SetToUIStateExtra("Finished");
			m_leftZhoumu2.SetToUIStateExtra("Finished");
			m_leftZhoumu3.SetToUIStateExtra("Now");
			break;
		case 2:
			m_leftZhoumu1.SetToUIStateExtra("Finished");
			m_leftZhoumu2.SetToUIStateExtra("Finished");
			m_leftZhoumu3.SetToUIStateExtra("FinishedNow");
			break;
		}
		switch (_1)
		{
		case -1:
			m_rightZhoumu1.SetToUIStateExtra("Now");
			break;
		case 0:
			m_rightZhoumu1.SetToUIStateExtra("Finished");
			m_rightZhoumu2.SetToUIStateExtra("Now");
			break;
		case 1:
			m_rightZhoumu1.SetToUIStateExtra("Finished");
			m_rightZhoumu2.SetToUIStateExtra("Finished");
			m_rightZhoumu3.SetToUIStateExtra("Now");
			break;
		case 2:
			m_rightZhoumu1.SetToUIStateExtra("Finished");
			m_rightZhoumu2.SetToUIStateExtra("Finished");
			m_rightZhoumu3.SetToUIStateExtra("FinishedNow");
			break;
		}
	}

	private void UpdateLockUI(int _1, bool _1, int _1, bool _1)
	{
		if (_1)
		{
			string text = ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(_1).UnlockDescStrKey);
			m_leftStateCtrl.SetToUIStateExtra("Gray", true);
			m_leftStateCtrl.gameObject.FindChild("TipGroup/DescText").GetComponent<Text>().text = text;
		}
		else
		{
			m_leftStateCtrl.SetToUIStateExtra("Normal", true);
		}
		if (_1)
		{
			string text2 = ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(_1).UnlockDescStrKey);
			m_rightStateCtrl.SetToUIStateExtra("Gray", true);
			m_rightStateCtrl.gameObject.FindChild("TipGroup/DescText").GetComponent<Text>().text = text2;
		}
		else
		{
			m_rightStateCtrl.SetToUIStateExtra("Normal", true);
		}
	}

	private int GetRoundIndex(int _1, int _1)
	{
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(_1);
		if (configDataFengShenRoundInfo == null || _1 == 0)
		{
			return -1;
		}
		if (_1 == _1)
		{
			return 0;
		}
		int roundIndex = GetRoundIndex(configDataFengShenRoundInfo.NextRoundId, _1);
		if (roundIndex == -1)
		{
			return -1;
		}
		return roundIndex + 1;
	}
}
