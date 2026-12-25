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

	public UIProcess GetUIProcess(bool p1)
	{
		m_leaveBtnClickObj.SetActiveSafely(p2: true);
		m_topEffectObj.SetActiveSafely(p2: true);
		m_normalEffectObj.SetActiveSafely(p2: true);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess GetTopArenaUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_selectStateCtrl, "SelectTop", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess GetVsBtnUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_selectStateCtrl, "SelectVS", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess GetNormalArenaUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_selectStateCtrl, "SelectNormal", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		ShowPVPLobbyEntry();
		PeakArenaUtils.RefreshCountDownTagState(m_countDownTag);
		int num = playerCtx.GamePlayer._0024QAe();
		if (m_topOpenTimeTxt != null && num > 0)
		{
			ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num);
			if (configDataPeakArenaSeasonInfo != null && configDataPeakArenaSeasonInfo.StartDate.Year > 1970 && playerCtx.GetCurrServerTime() < configDataPeakArenaSeasonInfo.FinishDate)
			{
				string p = string.Format(StringTableId.StringTableId_PeakArenaSeasonNumber.GetString(), UIUtility.GetChineseNumbers(configDataPeakArenaSeasonInfo.PlayOffSeasonNum));
				m_seasonNumTxt.SetTextSafely(p);
				string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
				m_topOpenTimeTxt.text = configDataPeakArenaSeasonInfo.StartDate.ToString(text) + " - " + configDataPeakArenaSeasonInfo.FinishDate.ToString(text);
				SetTopOpenTimeActive(p1: true);
				return;
			}
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo2 = PeakArenaUtils.NextSeasonCfg();
		if (m_topOpenTimeTxt != null && configDataPeakArenaSeasonInfo2 != null)
		{
			string text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
			m_topOpenTimeTxt.text = configDataPeakArenaSeasonInfo2.StartDate.ToString(text2) + " - " + configDataPeakArenaSeasonInfo2.FinishDate.ToString(text2);
			SetTopOpenTimeActive(p1: true);
		}
		else
		{
			SetTopOpenTimeActive(p1: false);
		}
	}

	private void SetTopOpenTimeActive(bool p1)
	{
		if ((bool)m_topOpenTimeObj)
		{
			for (int i = 0; i < m_topOpenTimeObj.transform.childCount; i++)
			{
				m_topOpenTimeObj.transform.GetChild(i).SetActiveSafely(p1);
			}
		}
	}

	private void SetVsBtnOpenTimeActive(bool p1)
	{
		if ((bool)m_vsOpenTimeObj)
		{
			for (int i = 0; i < m_vsOpenTimeObj.transform.childCount; i++)
			{
				m_vsOpenTimeObj.transform.GetChild(i).SetActiveSafely(p1);
			}
		}
	}

	private void ShowPVPLobbyEntry()
	{
		if (!GameStaticVar.gamePlayer._0024DVD(GameFunctionType.GameFunctionType_PVPLobby))
		{
			m_vsBtnState.SetToUIStateExtra("Lock");
			SetVsBtnOpenTimeActive(p1: false);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024uDe())
		{
			m_vsBtnState.SetToUIStateExtra("ActivityClosed");
			SetVsBtnOpenTimeActive(p1: false);
			return;
		}
		m_vsBtnState.SetToUIStateExtra("Normal");
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024wZD(OperationalActivityType.OperationalActivityType_PVPLobby, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
		m_vsEffectObj.SetActiveSafely(p2: true);
		SetVsBtnOpenTimeActive(p1: true);
		m_vsOpenTimeText.SetTextSafely(iLBOperationalActivityBase._0024Gke().ToString(text) + " - " + iLBOperationalActivityBase._0024hke().ToString(text));
	}
}
