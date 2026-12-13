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

	public void UpdateView(ArenaBattleReportInfoWrap _1, int _1)
	{
		m_arenaBattleReport = _1;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		if (m_arenaBattleReport.ReportInfo.AttackerInfo.UserId == projectUPlayerContext.GamePlayer._0024ojD())
		{
			int gotArenaPoints = m_arenaBattleReport.ReportInfo.AttackerInfo.GotArenaPoints;
			ShowInfo(m_arenaBattleReport.ReportInfo.DefenderInfo.Name, m_arenaBattleReport.ReportInfo.DefenderInfo.Level, gotArenaPoints);
			m_resultUIState.SetToUIStateExtra((gotArenaPoints > 0) ? "AttackWin" : "AttackLose");
			m_revengeButton.SetActiveSafely(_1: false);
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
					m_revengeButton.SetActiveSafely(_1: true);
					m_revengeButtonUIState.SetToUIStateExtra("Normal");
					m_revengeButton.enabled = true;
				}
				else
				{
					m_revengeButton.SetActiveSafely(_1: false);
				}
				break;
			case ArenaBattleReportStatus.Revenged:
				m_revengeButton.SetActiveSafely(_1: true);
				m_revengeButtonUIState.SetToUIStateExtra("Grey");
				m_revengeButton.enabled = false;
				break;
			case ArenaBattleReportStatus.Attack:
			case ArenaBattleReportStatus.RevengeDefend:
				m_revengeButton.SetActiveSafely(_1: false);
				break;
			}
			UIUtility.SetPlayerHeadIcon(m_arenaBattleReport.ReportInfo.AttackerInfo.HeadIcon, m_headIcon, m_rarityImage, m_heroFrameDummy);
			UIUtility.SetPlayerNameplate(m_nameTagDummy, m_arenaBattleReport.ReportInfo.AttackerInfo.EquipTitle);
		}
		ShowTime(m_arenaBattleReport.ReportInfo.CreateTime);
		m_bgUIState.SetToUIStateExtra((_1 % 2 == 0) ? "One" : "Two");
		m_shareButton.SetActiveSafely(m_arenaBattleReport.ReportInfo.BattleReportVersion == ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value);
		m_openUIState.SetToUIStateExtra(m_arenaBattleReport.OpenBoxFlag ? "Down" : "Up");
		m_buttonGroup.SetActiveSafely(m_arenaBattleReport.OpenBoxFlag);
	}

	private void ShowInfo(string _1, int _1, int _1)
	{
		m_nameValue.text = _1;
		m_levelValue.text = _1.ToString();
		m_raputationChangeValue.text = string.Format("{0}{1}", (_1 >= 0) ? "+" : "", _1);
	}

	private void ShowTime(long _1)
	{
		DateTime dateTime = DateTime.Now;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			dateTime = projectUPlayerContext.GamePlayer._0024NTd();
		}
		m_timeValue.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ArenaReportTimeFormatText), UIUtility.TimeSpanToString(dateTime - new DateTime(_1)));
	}

	public void Init()
	{
		ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		if (ScrollItemCtrl == null)
		{
			ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		}
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void RegisterRevengeOnClickEvent(Action<ulong> _1)
	{
		m_revengeButton.onClick.RemoveListener(OnRevengeButtonClick);
		m_revengeButton.onClick.AddListener(OnRevengeButtonClick);
		EventOnRevengeButtonClick = _1;
	}

	public void RegisterReviewOnClickEvent(Action<ArenaBattleReportInfo> _1)
	{
		m_reviewButton.onClick.RemoveListener(OnReviewButtonClick);
		m_reviewButton.onClick.AddListener(OnReviewButtonClick);
		EventOnReviewButtonClick = _1;
	}

	public void RegisterShareOnClickEvent(Action<ulong> _1)
	{
		m_shareButton.onClick.RemoveListener(OnShareButtonClick);
		m_shareButton.onClick.AddListener(OnShareButtonClick);
		EventOnShareButtonClick = _1;
	}

	private void OnOpenButtonClick(UIControllerBase _1)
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
