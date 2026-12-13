using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaReportTeamUICtrl : UIControllerBase
{
	private PARTeamUIHeroItemCtrl[] m_leftHeroItemCtrl;

	private PARTeamUIHeroItemCtrl[] m_rightHeroItemCtrl;

	private const int m_memberCnt = 5;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./TopAreaReportItem/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./TopAreaReportItem/SelfState01", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftState;

	[AutoBind("./TopAreaReportItem/EnemyState02", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightState;

	[AutoBind("./TopAreaReportItem/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameTagDummy;

	[AutoBind("./TopAreaReportItem/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TopAreaReportItem/NameTagDummy (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameTagDummy2;

	[AutoBind("./TopAreaReportItem/NameText01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText2;

	[AutoBind("./TopAreaReportItem/HeadGroup/HeadItem", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headItem;

	[AutoBind("./TopAreaReportItem/HeadGroup (1)/HeadItem", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headItem2;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBG;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_blackBG", OnCloseClick);
		SetButtonClickListener("m_closeButton", OnCloseClick);
		m_leftHeroItemCtrl = new PARTeamUIHeroItemCtrl[5];
		m_rightHeroItemCtrl = new PARTeamUIHeroItemCtrl[5];
		for (int i = 0; i < 5; i++)
		{
			Transform child = m_headItem.GetChild(i);
			if (child != null)
			{
				PARTeamUIHeroItemCtrl pARTeamUIHeroItemCtrl = child.gameObject.AddPrefabController<PARTeamUIHeroItemCtrl>();
				m_leftHeroItemCtrl[i] = pARTeamUIHeroItemCtrl;
			}
			child = m_headItem2.GetChild(i);
			if (child != null)
			{
				PARTeamUIHeroItemCtrl pARTeamUIHeroItemCtrl2 = child.gameObject.AddPrefabController<PARTeamUIHeroItemCtrl>();
				m_rightHeroItemCtrl[i] = pARTeamUIHeroItemCtrl2;
			}
		}
	}

	public void ShowOrHide(bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close");
	}

	public void UpdateView(PeakArenaBattleReport _1)
	{
		DateTime dateTime = new DateTime(_1.ReportInfo.CreateTime);
		string arg = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), dateTime.Month, dateTime.Day);
		m_timeText.SetTextSafely($"{arg} {dateTime.Hour:D2}:{dateTime.Minute:D2}");
		PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo = _1.ReportInfo.AttackerInfo;
		PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo2 = _1.ReportInfo.DefenderInfo;
		string winUserId = _1.ReportInfo.WinUserId;
		if (peakArenaPlayerSimpleInfo2.UserId == GameStaticVar.gamePlayer._0024ojD())
		{
			PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo3 = peakArenaPlayerSimpleInfo;
			peakArenaPlayerSimpleInfo = peakArenaPlayerSimpleInfo2;
			peakArenaPlayerSimpleInfo2 = peakArenaPlayerSimpleInfo3;
		}
		bool flag = peakArenaPlayerSimpleInfo.UserId == winUserId;
		string text = "Win";
		string text2 = "Lose";
		m_leftState.SetToUIStateExtra(flag ? text : text2);
		m_rightState.SetToUIStateExtra(flag ? text2 : text);
		UIUtility.SetPlayerNameplate(m_nameTagDummy, peakArenaPlayerSimpleInfo.EquipTitle);
		UIUtility.SetPlayerNameplate(m_nameTagDummy2, peakArenaPlayerSimpleInfo2.EquipTitle);
		m_nameText.SetTextSafely(peakArenaPlayerSimpleInfo.Name);
		m_nameText2.SetTextSafely(peakArenaPlayerSimpleInfo2.Name);
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = null;
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2 = null;
		foreach (PlayerTeamBattleFormationInfo playerFormation in _1.BattleRecord.m_playerFormationList)
		{
			if (playerFormation.m_playerInfo.UserId == peakArenaPlayerSimpleInfo.UserId)
			{
				playerTeamBattleFormationInfo = playerFormation;
			}
			else if (playerFormation.m_playerInfo.UserId == peakArenaPlayerSimpleInfo2.UserId)
			{
				playerTeamBattleFormationInfo2 = playerFormation;
			}
		}
		for (int i = 0; i < 5; i++)
		{
			if (playerTeamBattleFormationInfo != null)
			{
				int num = ((playerTeamBattleFormationInfo.m_members.Count > i) ? playerTeamBattleFormationInfo.m_members.get_Item(i).m_charIntanceInfo.GetCharacterId() : 0);
				m_leftHeroItemCtrl[i].UpdateView(num);
			}
			else
			{
				m_leftHeroItemCtrl[i].UpdateView(0);
			}
			if (playerTeamBattleFormationInfo2 != null)
			{
				int num2 = ((playerTeamBattleFormationInfo2.m_members.Count > i) ? playerTeamBattleFormationInfo2.m_members.get_Item(i).m_charIntanceInfo.GetCharacterId() : 0);
				m_rightHeroItemCtrl[i].UpdateView(num2);
			}
			else
			{
				m_rightHeroItemCtrl[i].UpdateView(0);
			}
		}
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		ShowOrHide(_1: false);
	}
}
