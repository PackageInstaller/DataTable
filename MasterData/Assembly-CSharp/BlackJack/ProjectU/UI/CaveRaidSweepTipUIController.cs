using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidSweepTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_detailState;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeBtn;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_sweepBtn;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_fightBtn;

	[AutoBind("./Detail/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_detailTxt;

	[AutoBind("./Detail/ConfirmButton/EnergyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_energyTxt;

	public void UpdateView(int _1, CaveRaidSweepTipUITask.Mode _1)
	{
		string text = "Reward";
		string empty = string.Empty;
		if (_1 == CaveRaidSweepTipUITask.Mode.Sweep)
		{
			text = "Sweep";
			m_energyTxt.SetTextSafely(CaveRaidSweepTipUITask.GetSweepEnergy(_1));
			ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(_1);
			empty = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SanTuChuanConfirm), configDataMountainInfo?.Level ?? 0);
		}
		else
		{
			ConfigDataOldWorldClassicWeeklyRewardInfo configDataOldWorldClassicWeeklyRewardInfo = ConfigDataLoader.Instance.GetConfigDataOldWorldClassicWeeklyRewardInfo(_1);
			m_energyTxt.SetTextSafely(configDataOldWorldClassicWeeklyRewardInfo?.TreasureBoxEnergyCost ?? 0);
			empty = StringTableId.StringTableId_OldWorldClassicMountainTip.GetString();
		}
		m_detailTxt.text = empty;
		m_detailState.SetToUIStateExtra(text);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}
}
