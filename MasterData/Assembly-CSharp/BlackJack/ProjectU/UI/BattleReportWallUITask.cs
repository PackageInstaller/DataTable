using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallUITask(string p1) : UITask(p1)
{
	protected enum PipeLineStateMaskType
	{
		ChangeTab,
		ChangeDailyDate
	}

	private DateTime m_lastUpdateDataTime;

	private DateTime m_curDailyTabDate;

	private DateTime m_weeklyReportLastUpdateTime = DateTime.MinValue;

	private List<BattleReportWallShowInfo> m_peakArenaReportList = new List<BattleReportWallShowInfo>();

	private List<BattleReportWallShowInfo> m_weeklyReportList = new List<BattleReportWallShowInfo>();

	private List<BattleReportWallDailyOneDayShowInfo> m_dailyReportList = new List<BattleReportWallDailyOneDayShowInfo>();

	private List<DateTime> m_dailyTabDateList = new List<DateTime>();

	private BattleReportWallUIController m_mainCtrl;

	private const string m_weeklyReportMode = "WeeklyReportMode";

	private const string m_dailyReportMode = "DailyReportMode";

	private const string m_searchReportMode = "srMode";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleReportWallUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/BattleReportBoardUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleReportWallUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleReportWallUIController"),
			m_ctrlName = "BattleReportWallUIController"
		}
	};

	public static string TaskName = "BattleReportWallUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null, Action<bool> p3 = null)
	{
		StartUITaskByIntent(new UIIntentReturnable(p1, TaskName), p2, p3);
	}

	public static void StartUITaskByIntent(UIIntent p1, Action<bool> p2 = null, Action<bool> p3 = null)
	{
		if (!BattleReportWallUtil.IsBattleReportOpen())
		{
			Debug.LogError("BattleReportWallUITask.StartUITask BattleReportWallUITask is not running");
		}
		UIManager.Instance.StartUITaskWithPrepare(p1, p2, p3: true, p3);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom && p2 != null)
		{
			SendBattleReportWallReq(p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_weeklyTabButton", null);
			m_mainCtrl.SetButtonClickListener("m_dailyTabButton", null);
			m_mainCtrl.SetButtonClickListener("m_searchTabButton", null);
			m_mainCtrl.EventOnDateItemClick -= OnDateTimeItemButtonClick;
			m_mainCtrl.EventOnPlayBackButtonClick -= OnPlayBackButtonClick;
			m_mainCtrl.EventOnLikeButtonClick -= OnLikeButtonClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BattleReportWallUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_weeklyTabButton", OnWeeklyButtonClick);
			m_mainCtrl.SetButtonClickListener("m_searchTabButton", OnSearchButtonClick);
			m_mainCtrl.SetButtonClickListener("m_dailyTabButton", OnDailyButtonClick);
			m_mainCtrl.EventOnDateItemClick += OnDateTimeItemButtonClick;
			m_mainCtrl.EventOnPlayBackButtonClick += OnPlayBackButtonClick;
			m_mainCtrl.EventOnLikeButtonClick += OnLikeButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeTab))
		{
			return IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeDailyDate);
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			ulong structParam = (m_currIntent as UIIntentCustom).GetStructParam<ulong>("reportinsid");
			m_currMode = ((structParam != 0) ? "srMode" : "WeeklyReportMode");
			m_dailyTabDateList.Clear();
			foreach (BattleReportWallDailyOneDayShowInfo dailyReport in m_dailyReportList)
			{
				m_dailyTabDateList.Add(dailyReport.DayTime);
			}
			m_dailyTabDateList.Sort((DateTime p1, DateTime p2) => (int)(p2 - p1).TotalSeconds);
			m_curDailyTabDate = ((m_dailyTabDateList.Count > 0) ? m_dailyTabDateList.get_Item(0) : DateTime.Now);
		}
		if (m_currMode == "WeeklyReportMode")
		{
			m_peakArenaReportList = m_weeklyReportList;
			m_peakArenaReportList.Sort((BattleReportWallShowInfo p1, BattleReportWallShowInfo p2) =>
			{
				long weeklyReportSortFactor = GetWeeklyReportSortFactor(p1);
				long weeklyReportSortFactor2 = GetWeeklyReportSortFactor(p2);
				if (weeklyReportSortFactor2 != weeklyReportSortFactor)
				{
					return (int)(weeklyReportSortFactor2 - weeklyReportSortFactor);
				}
				DateTime dateTime = new DateTime(p1.CreatedTime);
				return (int)(new DateTime(p2.CreatedTime) - dateTime).TotalSeconds;
			});
			int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallWeeklyMaxShowNumber);
			if (m_peakArenaReportList.Count > num)
			{
				m_peakArenaReportList.RemoveRange(num - 1, m_peakArenaReportList.Count - num);
			}
		}
		else
		{
			if (!(m_currMode == "DailyReportMode"))
			{
				return;
			}
			bool flag = false;
			foreach (BattleReportWallDailyOneDayShowInfo dailyReport2 in m_dailyReportList)
			{
				if (dailyReport2.DayTime == m_curDailyTabDate)
				{
					flag = true;
					m_peakArenaReportList = dailyReport2.Infos;
				}
			}
			if (!flag)
			{
				m_peakArenaReportList.Clear();
			}
			m_peakArenaReportList.Sort((BattleReportWallShowInfo p1, BattleReportWallShowInfo p2) =>
			{
				DateTime dateTime = new DateTime(p1.CreatedTime);
				return (int)(new DateTime(p2.CreatedTime) - dateTime).TotalSeconds;
			});
		}
	}

	protected override void UpdateView()
	{
		ulong p = 0uL;
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			UIIntentCustom obj = m_currIntent as UIIntentCustom;
			p = obj.GetStructParam<ulong>("reportinsid");
			obj.RemoveParam("reportinsid");
		}
		int p2 = ((m_currMode == "WeeklyReportMode") ? 1 : ((m_currMode == "DailyReportMode") ? 2 : 3));
		m_mainCtrl.UpdatePanel(m_peakArenaReportList, m_weeklyReportLastUpdateTime, p2, p);
		if (m_currMode == "DailyReportMode")
		{
			m_mainCtrl.UpdateDailyTabPanel(m_dailyTabDateList, m_curDailyTabDate);
		}
		BattleReportWallUtil.SetBattleReportView(m_weeklyReportLastUpdateTime);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true, m_peakArenaReportList.Count));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("BattleReportWallUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnRedPointChg);
				Pause();
			}
		});
	}

	private void OnPlayBackButtonClick(BattleReportWallShowInfo p1)
	{
		Debug.Log("BattleReportWallUITask.OnPlayBackButtonClick");
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildArenaBattleShared), () =>
		{
			BattleReportWallBattleInfoNetTask netTask = new BattleReportWallBattleInfoNetTask(p1.InstanceId);
			netTask.EventOnStop += (Task task) =>
			{
				BattleReportWallBattleInfoNetTask battleReportWallBattleInfoNetTask = task as BattleReportWallBattleInfoNetTask;
				if (battleReportWallBattleInfoNetTask.Result == 0)
				{
					PeakArenaBattleReport reportInfo = battleReportWallBattleInfoNetTask.ReportInfo;
					AmendReportInfo(reportInfo);
					m_playerContext.GamePlayer._0024uwd(netTask.LevelDanmaku);
					PeakArenaUtils.PlayBackReport(reportInfo, PeakArenaBattleReportPlaybackSource.BattleReportWall, p3: false);
				}
			};
			netTask.Start();
		}, null);
	}

	private void OnDateTimeItemButtonClick(DateTime p1)
	{
		Debug.Log("BattleReportWallUITask.OnDateTimeItemButtonClick");
		m_curDailyTabDate = p1;
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeDailyDate);
		StartUpdatePipeLine();
	}

	private void OnLikeButtonClick(BattleReportWallShowInfo p1)
	{
		Debug.Log("BattleReportWallUITask.OnLikeButtonClick");
		BattleReportWallLikeNetTask battleReportWallLikeNetTask = new BattleReportWallLikeNetTask(p1.InstanceId, !p1.IsLike);
		battleReportWallLikeNetTask.EventOnStop += (Task task) =>
		{
			if ((task as BattleReportWallLikeNetTask).Result == 0)
			{
				p1.IsLike = !p1.IsLike;
				if (p1.IsLike)
				{
					p1.LikeCount++;
				}
				else
				{
					p1.LikeCount--;
				}
				m_mainCtrl.RefreshScrollView();
			}
		};
		battleReportWallLikeNetTask.Start();
	}

	private void OnWeeklyButtonClick(UIControllerBase p1)
	{
		Debug.Log("BattleReportWallUITask.OnWeeklyButtonClick");
		if (!(m_currMode == "WeeklyReportMode"))
		{
			m_currMode = "WeeklyReportMode";
			OnChangeTab();
		}
	}

	private void OnDailyButtonClick(UIControllerBase p1)
	{
		Debug.Log("BattleReportWallUITask.OnDailyButtonClick");
		if (!(m_currMode == "DailyReportMode"))
		{
			m_currMode = "DailyReportMode";
			OnChangeTab();
		}
	}

	private void OnSearchButtonClick(UIControllerBase p1)
	{
		Debug.Log("BattleReportWallUITask.OnSearchButtonClick");
		if (!(m_currMode == "srMode"))
		{
			m_currMode = "srMode";
			OnChangeTab();
		}
	}

	private void OnChangeTab()
	{
		Debug.Log("BattleReportWallUITask.OnChangeTab");
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeTab);
		StartUpdatePipeLine();
	}

	private long GetWeeklyReportSortFactor(BattleReportWallShowInfo p1)
	{
		DateTime dateTime = new DateTime(p1.CreatedTime);
		return (p1.LikeCount * ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendThumbCoe) + p1.WatchCount * ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendWatchCoe)) * GetDateCoe(dateTime.DayOfWeek);
	}

	private int GetDateCoe(DayOfWeek p1)
	{
		return p1 switch
		{
			DayOfWeek.Monday => ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendMonCoe), 
			DayOfWeek.Tuesday => ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendTuesCoe), 
			DayOfWeek.Wednesday => ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendWedCoe), 
			DayOfWeek.Thursday => ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendThurCoe), 
			DayOfWeek.Friday => ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendFriCoe), 
			DayOfWeek.Saturday => ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendSatCoe), 
			DayOfWeek.Sunday => ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendSunCoe), 
			_ => 0, 
		};
	}

	private void AmendReportInfo(PeakArenaBattleReport p1)
	{
		PeakArenaPlayerSimpleInfo attackerInfo = p1.ReportInfo.AttackerInfo;
		PeakArenaPlayerSimpleInfo defenderInfo = p1.ReportInfo.DefenderInfo;
		bool flag = p1.BattleRecord._0024hfb(attackerInfo.UserId);
		long headIcon = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallCharacterId) << 16;
		string p2 = string.Empty;
		string p3 = string.Empty;
		BattleReportWallUtil.GetPlayerName(p1.ReportInfo.InstanceId, ref p2, ref p3);
		attackerInfo.Name = (flag ? p2 : p3);
		attackerInfo.HeadIcon = headIcon;
		defenderInfo.Name = (flag ? p3 : p2);
		defenderInfo.HeadIcon = headIcon;
		foreach (PlayerTeamBattleFormationInfo playerFormation in p1.BattleRecord.m_playerFormationList)
		{
			if (playerFormation.m_playerInfo.UserId == attackerInfo.UserId)
			{
				playerFormation.m_playerInfo.Name = attackerInfo.Name;
				playerFormation.m_playerInfo.HeadIcon = attackerInfo.HeadIcon;
				playerFormation.m_playerInfo.BattleShowIcon = attackerInfo.BattleShowIcon;
			}
			else if (playerFormation.m_playerInfo.UserId == defenderInfo.UserId)
			{
				playerFormation.m_playerInfo.Name = defenderInfo.Name;
				playerFormation.m_playerInfo.HeadIcon = defenderInfo.HeadIcon;
				playerFormation.m_playerInfo.BattleShowIcon = defenderInfo.BattleShowIcon;
			}
		}
	}

	private void SendBattleReportWallReq(Action<bool> p1 = null)
	{
		bool result = true;
		BattleReportWallNetTask netTask = new BattleReportWallNetTask();
		netTask.EventOnStop += (Task task) =>
		{
			if ((task as BattleReportWallNetTask).Result != 0)
			{
				result = false;
				Debug.LogError("BattleReportWallUITask.SendBattleReportWallReq fail");
			}
			if (p1 != null)
			{
				m_weeklyReportList = netTask.WeeklyReportList;
				m_weeklyReportLastUpdateTime = netTask.WeeklyReportUpdateTime;
				m_dailyReportList = netTask.DailyReportList;
				m_lastUpdateDataTime = Timer.m_currTime;
				p1(result);
			}
		};
		netTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
