using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaEntryUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./Root/LeaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leaveBtn;

	[AutoBind("./Root/LeaveButton/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leaveBtnClickObj;

	[AutoBind("./Root/TopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_topBtn;

	[AutoBind("./Root/TopButton/OpenTimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topOpenTimeObj;

	[AutoBind("./Root/TopButton/OpenTimeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topOpenTimeTxt;

	[AutoBind("./Root/TopButton/NameGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonNumTxt;

	[AutoBind("./Root/TopEffectGroup/Fx", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topEffectObj;

	[AutoBind("./Root/VSButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_vsBtn;

	[AutoBind("./Root/VSButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_vsBtnState;

	[AutoBind("./Root/VSEffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_vsEffectObj;

	[AutoBind("./Root/VSButton/OpenTimeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_vsOpenTimeText;

	[AutoBind("./Root/VSButton/OpenTimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_vsOpenTimeObj;

	[AutoBind("./Root/NormalButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_normalBtn;

	[AutoBind("./Root/ArenaEffectGroup/Fx", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_normalEffectObj;

	[AutoBind("./Root/TopButton/NameGroup/TimeImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countDownTag;

	private ProjectUPlayerContext playerCtx => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
	}

	public UIProcess GetUIProcess(bool _1)
	{
		m_leaveBtnClickObj.SetActiveSafely(_1: true);
		m_topEffectObj.SetActiveSafely(_1: true);
		m_normalEffectObj.SetActiveSafely(_1: true);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess GetTopArenaUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_selectStateCtrl, "SelectTop", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess GetVsBtnUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_selectStateCtrl, "SelectVS", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess GetNormalArenaUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_selectStateCtrl, "SelectNormal", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		ShowPVPLobbyEntry();
		PeakArenaUtils.RefreshCountDownTagState(m_countDownTag);
		int num = playerCtx.GamePlayer._0024OZD();
		if (m_topOpenTimeTxt != null && num > 0)
		{
			ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num);
			if (configDataPeakArenaSeasonInfo != null && configDataPeakArenaSeasonInfo.StartDate.Year > 1970 && playerCtx.GetCurrServerTime() < configDataPeakArenaSeasonInfo.FinishDate)
			{
				string text = string.Format(StringTableId.StringTableId_PeakArenaSeasonNumber.GetString(), UIUtility.GetChineseNumbers(configDataPeakArenaSeasonInfo.PlayOffSeasonNum));
				m_seasonNumTxt.SetTextSafely(text);
				string text2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
				m_topOpenTimeTxt.text = configDataPeakArenaSeasonInfo.StartDate.ToString(text2) + " - " + configDataPeakArenaSeasonInfo.FinishDate.ToString(text2);
				SetTopOpenTimeActive(_1: true);
				return;
			}
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo2 = PeakArenaUtils.NextSeasonCfg();
		if (m_topOpenTimeTxt != null && configDataPeakArenaSeasonInfo2 != null)
		{
			string text3 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
			m_topOpenTimeTxt.text = configDataPeakArenaSeasonInfo2.StartDate.ToString(text3) + " - " + configDataPeakArenaSeasonInfo2.FinishDate.ToString(text3);
			SetTopOpenTimeActive(_1: true);
		}
		else
		{
			SetTopOpenTimeActive(_1: false);
		}
	}

	private void SetTopOpenTimeActive(bool _1)
	{
		if ((bool)m_topOpenTimeObj)
		{
			for (int i = 0; i < m_topOpenTimeObj.transform.childCount; i++)
			{
				m_topOpenTimeObj.transform.GetChild(i).SetActiveSafely(_1);
			}
		}
	}

	private void SetVsBtnOpenTimeActive(bool _1)
	{
		if ((bool)m_vsOpenTimeObj)
		{
			for (int i = 0; i < m_vsOpenTimeObj.transform.childCount; i++)
			{
				m_vsOpenTimeObj.transform.GetChild(i).SetActiveSafely(_1);
			}
		}
	}

	private void ShowPVPLobbyEntry()
	{
		if (!GameStaticVar.gamePlayer._0024BUD(GameFunctionType.GameFunctionType_PVPLobby))
		{
			m_vsBtnState.SetToUIStateExtra("Lock");
			SetVsBtnOpenTimeActive(_1: false);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024LCe())
		{
			m_vsBtnState.SetToUIStateExtra("ActivityClosed");
			SetVsBtnOpenTimeActive(_1: false);
			return;
		}
		m_vsBtnState.SetToUIStateExtra("Normal");
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024uYD(OperationalActivityType.OperationalActivityType_PVPLobby, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
		m_vsEffectObj.SetActiveSafely(_1: true);
		SetVsBtnOpenTimeActive(_1: true);
		m_vsOpenTimeText.SetTextSafely(iLBOperationalActivityBase._0024RIe().ToString(text) + " - " + iLBOperationalActivityBase._0024sIe().ToString(text));
	}
}
