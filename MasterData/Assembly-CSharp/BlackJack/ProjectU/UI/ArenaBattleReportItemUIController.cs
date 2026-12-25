using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaBattleReportItemUIController : UIControllerBase
{
	public Action<ArenaBattleReportInfo> EventOnReviewButtonClick;

	public Action<ulong> EventOnRevengeButtonClick;

	public Action<ulong> EventOnShareButtonClick;

	private ArenaBattleReportInfoWrap m_arenaBattleReport;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_resultUIState;

	[AutoBind("./BGImages", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_bgUIState;

	[AutoBind("./OpenButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_openUIState;

	[AutoBind("./OpenButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_openButton;

	[AutoBind("./HeroGroup/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rarityImage;

	[AutoBind("./HeroGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_headIcon;

	[AutoBind("./HeroGroup/HeroFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_heroFrameDummy;

	[AutoBind("./HeroGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelValue;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameValue;

	[AutoBind("./BGImages/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_nameTagDummy;

	[AutoBind("./PointValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_raputationChangeValue;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_timeValue;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_buttonGroup;

	[AutoBind("./ButtonGroup/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_shareButton;

	[AutoBind("./ButtonGroup/ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_reviewButton;

	[AutoBind("./ButtonGroup/RevengeButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_revengeButton;

	[AutoBind("./ButtonGroup/RevengeButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_revengeButtonUIState;

	public ScrollItemBaseUIController ScrollItemCtrl { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_openButton", OnOpenButtonClick);
	}

	public void UpdateView(ArenaBattleReportInfoWrap p1, int p2)
	{
		m_arenaBattleReport = p1;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		if (m_arenaBattleReport.ReportInfo.AttackerInfo.UserId == projectUPlayerContext.GamePlayer._0024qkD())
		{
			int gotArenaPoints = m_arenaBattleReport.ReportInfo.AttackerInfo.GotArenaPoints;
			ShowInfo(m_arenaBattleReport.ReportInfo.DefenderInfo.Name, m_arenaBattleReport.ReportInfo.DefenderInfo.Level, gotArenaPoints);
			m_resultUIState.SetToUIStateExtra((gotArenaPoints > 0) ? "AttackWin" : "AttackLose");
			m_revengeButton.SetActiveSafely(p2: false);
			UIUtility.SetPlayerHeadIcon(m_arenaBattleReport.ReportInfo.DefenderInfo.HeadIcon, m_headIcon, m_rarityImage, m_heroFrameDummy);
			UIUtility.SetPlayerNameplate(m_nameTagDummy, m_arenaBattleReport.ReportInfo.DefenderInfo.EquipTitle);
		}
		else
		{
			int gotArenaPoints2 = m_arenaBattleReport.ReportInfo.DefenderInfo.GotArenaPoints;
			m_resultUIState.SetToUIStateExtra((gotArenaPoints2 > 0) ? "DefenseWin" : "DefenseLose");
			ShowInfo(m_arenaBattleReport.ReportInfo.AttackerInfo.Name, m_arenaBattleReport.ReportInfo.AttackerInfo.Level, gotArenaPoints2);
			switch (m_arenaBattleReport.ReportInfo.Status)
			{
			case ArenaBattleReportStatus.Defend:
				if (gotArenaPoints2 < 0)
				{
					m_revengeButton.SetActiveSafely(p2: true);
					m_revengeButtonUIState.SetToUIStateExtra("Normal");
					m_revengeButton.enabled = true;
				}
				else
				{
					m_revengeButton.SetActiveSafely(p2: false);
				}
				break;
			case ArenaBattleReportStatus.Revenged:
				m_revengeButton.SetActiveSafely(p2: true);
				m_revengeButtonUIState.SetToUIStateExtra("Grey");
				m_revengeButton.enabled = false;
				break;
			case ArenaBattleReportStatus.Attack:
			case ArenaBattleReportStatus.RevengeDefend:
				m_revengeButton.SetActiveSafely(p2: false);
				break;
			}
			UIUtility.SetPlayerHeadIcon(m_arenaBattleReport.ReportInfo.AttackerInfo.HeadIcon, m_headIcon, m_rarityImage, m_heroFrameDummy);
			UIUtility.SetPlayerNameplate(m_nameTagDummy, m_arenaBattleReport.ReportInfo.AttackerInfo.EquipTitle);
		}
		ShowTime(m_arenaBattleReport.ReportInfo.CreateTime);
		m_bgUIState.SetToUIStateExtra((p2 % 2 == 0) ? "One" : "Two");
		m_shareButton.SetActiveSafely(m_arenaBattleReport.ReportInfo.BattleReportVersion == ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value);
		m_openUIState.SetToUIStateExtra(m_arenaBattleReport.OpenBoxFlag ? "Down" : "Up");
		m_buttonGroup.SetActiveSafely(m_arenaBattleReport.OpenBoxFlag);
	}

	private void ShowInfo(string p1, int p2, int p3)
	{
		m_nameValue.text = p1;
		m_levelValue.text = p2.ToString();
		m_raputationChangeValue.text = string.Format("{0}{1}", (p3 >= 0) ? "+" : "", p3);
	}

	private void ShowTime(long p1)
	{
		DateTime dateTime = DateTime.Now;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			dateTime = projectUPlayerContext.GamePlayer._0024PUd();
		}
		m_timeValue.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaReportTimeFormatText), UIUtility.TimeSpanToString(dateTime - new DateTime(p1)));
	}

	public void Init()
	{
		ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		if (ScrollItemCtrl == null)
		{
			ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		}
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void RegisterRevengeOnClickEvent(Action<ulong> p1)
	{
		m_revengeButton.onClick.RemoveListener(OnRevengeButtonClick);
		m_revengeButton.onClick.AddListener(OnRevengeButtonClick);
		EventOnRevengeButtonClick = p1;
	}

	public void RegisterReviewOnClickEvent(Action<ArenaBattleReportInfo> p1)
	{
		m_reviewButton.onClick.RemoveListener(OnReviewButtonClick);
		m_reviewButton.onClick.AddListener(OnReviewButtonClick);
		EventOnReviewButtonClick = p1;
	}

	public void RegisterShareOnClickEvent(Action<ulong> p1)
	{
		m_shareButton.onClick.RemoveListener(OnShareButtonClick);
		m_shareButton.onClick.AddListener(OnShareButtonClick);
		EventOnShareButtonClick = p1;
	}

	private void OnOpenButtonClick(UIControllerBase p1)
	{
		m_arenaBattleReport.OpenBoxFlag = !m_arenaBattleReport.OpenBoxFlag;
		m_openUIState.SetToUIStateExtra(m_arenaBattleReport.OpenBoxFlag ? "Down" : "Up");
		m_buttonGroup.SetActiveSafely(m_arenaBattleReport.OpenBoxFlag);
	}

	private void OnReviewButtonClick()
	{
		if (EventOnReviewButtonClick != null)
		{
			EventOnReviewButtonClick(m_arenaBattleReport.ReportInfo);
		}
	}

	private void OnRevengeButtonClick()
	{
		if (EventOnRevengeButtonClick != null)
		{
			EventOnRevengeButtonClick(m_arenaBattleReport.ReportInfo.InstanceId);
		}
	}

	private void OnShareButtonClick()
	{
		if (EventOnShareButtonClick != null)
		{
			EventOnShareButtonClick(m_arenaBattleReport.ReportInfo.InstanceId);
		}
	}
}
