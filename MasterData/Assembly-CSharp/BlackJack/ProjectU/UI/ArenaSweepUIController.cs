using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaSweepUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_blackBGButton;

	[AutoBind("./Detail/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_explainButton;

	[AutoBind("./Detail/BottomGroup/TimeText/TimeNumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_timeNumText;

	[AutoBind("./Detail/BottomGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_sweepConfirmButton;

	[AutoBind("./Detail/BottomGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_sweepConfirmButtonUIState;

	[AutoBind("./Detail/InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_infoGroupUIState;

	[AutoBind("./Detail/InfoGroup/HeadGroup/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rarityImage;

	[AutoBind("./Detail/InfoGroup/HeadGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_charImage;

	[AutoBind("./Detail/InfoGroup/HeadGroup/HeadFrameDUMMY", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_headFrameDummy;

	[AutoBind("./Detail/InfoGroup/HeadGroup/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./Detail/InfoGroup/HeadGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameText;

	[AutoBind("./Detail/InfoGroup/IntegralValue", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_integralValue;

	[AutoBind("./Detail/InfoGroup/WinPointValue", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_winPointValue;

	public bool CanSweep { get; private set; }

	public ulong ReportInstanceId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_blackBGButton", OnCloseButtonClickCallBack);
		m_mainUIState.SetActiveSafely(p2: false);
	}

	public void UpdateInfo(ArenaPlayerInfo p1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = ArenaHelper._0024veb();
		if (arenaBattleReportInfo != null)
		{
			m_nameText.text = arenaBattleReportInfo.DefenderInfo.Name;
			m_levelText.text = arenaBattleReportInfo.DefenderInfo.Level.ToString();
			int num = ArenaHelper._0024Jeb(p1: true, arenaBattleReportInfo.Difficulty);
			m_integralValue.text = $"+{num}";
			int num2 = ArenaHelper._0024jeb(arenaBattleReportInfo.IsAutoBattle, arenaBattleReportInfo.Difficulty);
			m_winPointValue.text = $"+{num2}";
			UIUtility.SetPlayerHeadIcon(arenaBattleReportInfo.DefenderInfo.HeadIcon, m_charImage, m_rarityImage, m_headFrameDummy);
			m_infoGroupUIState.SetToUIStateExtra("Normal");
			CanSweep = true;
			ReportInstanceId = arenaBattleReportInfo.InstanceId;
			m_sweepConfirmButtonUIState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_infoGroupUIState.SetToUIStateExtra("None");
			CanSweep = false;
			ReportInstanceId = 0uL;
			m_sweepConfirmButtonUIState.SetToUIStateExtra("Grey");
		}
		int num3 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ArenaSweepDailyMaxCount);
		int num4 = GameStaticVar.gamePlayer._0024pHD();
		m_timeNumText.text = (num3 - num4).ToString();
		m_mainUIState.SetActiveSafely(p2: true);
		m_mainUIState.SetToUIStateExtra("Show");
	}

	public void CloseUI()
	{
		InternalCloseUI();
	}

	private void OnCloseButtonClickCallBack(UIControllerBase p1)
	{
		InternalCloseUI();
	}

	private void InternalCloseUI()
	{
		m_mainUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			m_mainUIState.SetActiveSafely(p2: false);
		});
	}
}
