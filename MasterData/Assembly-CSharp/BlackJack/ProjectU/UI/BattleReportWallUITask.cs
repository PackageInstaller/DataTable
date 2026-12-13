using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		StartUITaskByIntent(new UIIntentReturnable(_1, TaskName), _1, _1);
	}

	public static void StartUITaskByIntent(UIIntent _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		if (!BattleReportWallUtil.IsBattleReportOpen())
		{
			Debug.LogError("BattleReportWallUITask.StartUITask BattleReportWallUITask is not running");
		}
		UIManager.Instance.StartUITaskWithPrepare(_1, _1, _1: true, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom && _1 != null)
		{
			SendBattleReportWallReq(_1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
			m_dailyTabDateList.Sort((DateTime dateTime2, DateTime dateTime) => (int)(dateTime - dateTime2).TotalSeconds);
			m_curDailyTabDate = ((m_dailyTabDateList.Count > 0) ? m_dailyTabDateList.get_Item(0) : DateTime.Now);
		}
		if (m_currMode == "WeeklyReportMode")
		{
			m_peakArenaReportList = m_weeklyReportList;
			m_peakArenaReportList.Sort((BattleReportWallShowInfo battleReportWallShowInfo, BattleReportWallShowInfo battleReportWallShowInfo2) =>
			{
				long weeklyReportSortFactor = GetWeeklyReportSortFactor(battleReportWallShowInfo);
				long weeklyReportSortFactor2 = GetWeeklyReportSortFactor(battleReportWallShowInfo2);
				if (weeklyReportSortFactor2 != weeklyReportSortFactor)
				{
					return (int)(weeklyReportSortFactor2 - weeklyReportSortFactor);
				}
				DateTime dateTime = new DateTime(battleReportWallShowInfo.CreatedTime);
				return (int)(new DateTime(battleReportWallShowInfo2.CreatedTime) - dateTime).TotalSeconds;
			});
			int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallWeeklyMaxShowNumber);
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
			m_peakArenaReportList.Sort((BattleReportWallShowInfo battleReportWallShowInfo, BattleReportWallShowInfo battleReportWallShowInfo2) =>
			{
				DateTime dateTime = new DateTime(battleReportWallShowInfo.CreatedTime);
				return (int)(new DateTime(battleReportWallShowInfo2.CreatedTime) - dateTime).TotalSeconds;
			});
		}
	}

	protected override void UpdateView()
	{
		ulong num = 0uL;
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			UIIntentCustom obj = m_currIntent as UIIntentCustom;
			num = obj.GetStructParam<ulong>("reportinsid");
			obj.RemoveParam("reportinsid");
		}
		int num2 = ((m_currMode == "WeeklyReportMode") ? 1 : ((m_currMode == "DailyReportMode") ? 2 : 3));
		m_mainCtrl.UpdatePanel(m_peakArenaReportList, m_weeklyReportLastUpdateTime, num2, num);
		if (m_currMode == "DailyReportMode")
		{
			m_mainCtrl.UpdateDailyTabPanel(m_dailyTabDateList, m_curDailyTabDate);
		}
		BattleReportWallUtil.SetBattleReportView(m_weeklyReportLastUpdateTime);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true, m_peakArenaReportList.Count));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattleReportWallUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Singleton<EventManager>.Instance._0024vNb(EventID.WorldMap_OnRedPointChg);
				Pause();
			}
		});
	}

	private void OnPlayBackButtonClick(BattleReportWallShowInfo _1)
	{
		Debug.Log("BattleReportWallUITask.OnPlayBackButtonClick");
		MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildArenaBattleShared), () =>
		{
			BattleReportWallBattleInfoNetTask netTask = new BattleReportWallBattleInfoNetTask(_1.InstanceId);
			netTask.EventOnStop += (Task task) =>
			{
				BattleReportWallBattleInfoNetTask battleReportWallBattleInfoNetTask = task as BattleReportWallBattleInfoNetTask;
				if (battleReportWallBattleInfoNetTask.Result == 0)
				{
					PeakArenaBattleReport reportInfo = battleReportWallBattleInfoNetTask.ReportInfo;
					AmendReportInfo(reportInfo);
					m_playerContext.GamePlayer._0024svd(netTask.LevelDanmaku);
					PeakArenaUtils.PlayBackReport(reportInfo, PeakArenaBattleReportPlaybackSource.BattleReportWall, false);
				}
			};
			netTask.Start();
		}, null);
	}

	private void OnDateTimeItemButtonClick(DateTime _1)
	{
		Debug.Log("BattleReportWallUITask.OnDateTimeItemButtonClick");
		m_curDailyTabDate = _1;
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeDailyDate);
		StartUpdatePipeLine();
	}

	private void OnLikeButtonClick(BattleReportWallShowInfo _1)
	{
		Debug.Log("BattleReportWallUITask.OnLikeButtonClick");
		BattleReportWallLikeNetTask battleReportWallLikeNetTask = new BattleReportWallLikeNetTask(_1.InstanceId, !_1.IsLike);
		battleReportWallLikeNetTask.EventOnStop += (Task task) =>
		{
			if ((task as BattleReportWallLikeNetTask).Result == 0)
			{
				_1.IsLike = !_1.IsLike;
				if (_1.IsLike)
				{
					_1.LikeCount++;
				}
				else
				{
					_1.LikeCount--;
				}
				m_mainCtrl.RefreshScrollView();
			}
		};
		battleReportWallLikeNetTask.Start();
	}

	private void OnWeeklyButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattleReportWallUITask.OnWeeklyButtonClick");
		if (!(m_currMode == "WeeklyReportMode"))
		{
			m_currMode = "WeeklyReportMode";
			OnChangeTab();
		}
	}

	private void OnDailyButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattleReportWallUITask.OnDailyButtonClick");
		if (!(m_currMode == "DailyReportMode"))
		{
			m_currMode = "DailyReportMode";
			OnChangeTab();
		}
	}

	private void OnSearchButtonClick(UIControllerBase _1)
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

	private long GetWeeklyReportSortFactor(BattleReportWallShowInfo _1)
	{
		DateTime dateTime = new DateTime(_1.CreatedTime);
		return (_1.LikeCount * ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendThumbCoe) + _1.WatchCount * ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendWatchCoe)) * GetDateCoe(dateTime.DayOfWeek);
	}

	private int GetDateCoe(DayOfWeek _1)
	{
		return _1 switch
		{
			DayOfWeek.Monday => ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendMonCoe), 
			DayOfWeek.Tuesday => ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendTuesCoe), 
			DayOfWeek.Wednesday => ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendWedCoe), 
			DayOfWeek.Thursday => ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendThurCoe), 
			DayOfWeek.Friday => ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendFriCoe), 
			DayOfWeek.Saturday => ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendSatCoe), 
			DayOfWeek.Sunday => ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallRecommendSunCoe), 
			_ => 0, 
		};
	}

	private void AmendReportInfo(PeakArenaBattleReport _1)
	{
		PeakArenaPlayerSimpleInfo attackerInfo = _1.ReportInfo.AttackerInfo;
		PeakArenaPlayerSimpleInfo defenderInfo = _1.ReportInfo.DefenderInfo;
		bool flag = _1.BattleRecord._0024bEb(attackerInfo.UserId);
		long headIcon = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleReportWallCharacterId) << 16;
		string _2 = string.Empty;
		string _3 = string.Empty;
		BattleReportWallUtil.GetPlayerName(_1.ReportInfo.InstanceId, ref _2, ref _3);
		attackerInfo.Name = (flag ? _2 : _3);
		attackerInfo.HeadIcon = headIcon;
		defenderInfo.Name = (flag ? _3 : _2);
		defenderInfo.HeadIcon = headIcon;
		foreach (PlayerTeamBattleFormationInfo playerFormation in _1.BattleRecord.m_playerFormationList)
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

	private void SendBattleReportWallReq(Action<bool> _1 = null)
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
			if (_1 != null)
			{
				m_weeklyReportList = netTask.WeeklyReportList;
				m_weeklyReportLastUpdateTime = netTask.WeeklyReportUpdateTime;
				m_dailyReportList = netTask.DailyReportList;
				m_lastUpdateDataTime = Timer.m_currTime;
				_1(result);
			}
		};
		netTask.Start();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
