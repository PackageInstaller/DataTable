using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildBattleReportUITask(string p1) : UITask(typeof(GuildBattleReportUITask).Name)
{
	private GuildBattleReportUIController m_mainCtrl;

	private GuildBattleRemindUIController m_remindCtrl;

	private ENReportToggleType m_curToggle;

	private List<GuildBattleSeasonRecord> m_rankRecords;

	private List<GuildBattleStageRecordInfo> m_stageRecords;

	private int m_battleRankConfigId;

	private int m_battleStageConfigId;

	private GuildBattleStage m_battleStage;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildBattleReportUILayer",
			m_isUILayer = true,
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleReportUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrls = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleReportUIController"),
			m_attachPath = "./",
			m_attachLayerName = "GuildBattleReportUILayer",
			m_ctrlName = "GuildBattleReportUIController"
		},
		new UIControllerDesc
		{
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleRemindUIController"),
			m_attachPath = "./ReminderGroup",
			m_attachLayerName = "GuildBattleReportUILayer",
			m_ctrlName = "GuildBattleRemindUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrls;

	public static void StartTask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(GuildBattleReportUITask).Name);
		UIManager.Instance.StartUITask(p);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GuildBattleReportUIController;
		m_remindCtrl = m_uiCtrlArray[1] as GuildBattleRemindUIController;
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_remindBtn", OnRemindBtnClick);
		m_mainCtrl.EventOnReplayBtnClick += OnReplayInfo;
		m_mainCtrl.EventOnToggleBtnClick += OnToggleBtnClickCb;
		m_mainCtrl.EventOnPlayerItemBtnClick += OnEventOnPlayerItemClickCb;
		m_remindCtrl.SetButtonClickListener("m_remindAllBtn", OnRemindAllBtnClick);
		m_remindCtrl.EventOnPlayerItemBtnClick += OnEventOnPlayerItemClickCb;
		m_remindCtrl.EventOnRemindBtnClick += OnRemindItemClick;
	}

	protected override void UpdateView()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowUIProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			if (p2)
			{
				UpdateToggle(m_curToggle);
			}
		});
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		GuildNetworkUtil.UpdateGuildInfo(GuildDataSectionId.GuildBattleDS, p2);
	}

	private void UpdateReplayView()
	{
		List<GuildBattleReportInfo> p = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?.GetAllBattleReports();
		m_mainCtrl.UpdateReplayView(p);
	}

	private void UpdateRankView()
	{
		if (m_rankRecords == null || m_battleRankConfigId != GuildBattleMainUIUtil.GetSeverSeasonId())
		{
			m_battleRankConfigId = GuildBattleMainUIUtil.GetSeverSeasonId();
			GuildBattleSeasonRecordReqNetTask guildBattleSeasonRecordReqNetTask = new GuildBattleSeasonRecordReqNetTask();
			guildBattleSeasonRecordReqNetTask.EventOnStop += (Task p1) =>
			{
				GuildBattleSeasonRecordReqNetTask guildBattleSeasonRecordReqNetTask2 = p1 as GuildBattleSeasonRecordReqNetTask;
				if (guildBattleSeasonRecordReqNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(guildBattleSeasonRecordReqNetTask2.Result);
				}
				m_rankRecords = guildBattleSeasonRecordReqNetTask2.m_rankRecords;
				m_rankRecords.Sort(SeasonRecordSortFun);
				m_mainCtrl.UpdateRankView(m_rankRecords);
			};
			guildBattleSeasonRecordReqNetTask.Start();
		}
		else
		{
			m_mainCtrl.UpdateRankView(m_rankRecords);
		}
	}

	private void UpdateStageView()
	{
		if (m_stageRecords == null || m_battleStageConfigId != GuildBattleMainUIUtil.GetSeverSeasonId() || m_battleStage != GuildBattleMainUIUtil.GetStage())
		{
			m_battleStageConfigId = GuildBattleMainUIUtil.GetSeverSeasonId();
			m_battleStage = GuildBattleMainUIUtil.GetStage();
			GuildBattleSeasonStageReqNetTask guildBattleSeasonStageReqNetTask = new GuildBattleSeasonStageReqNetTask();
			guildBattleSeasonStageReqNetTask.EventOnStop += (Task p1) =>
			{
				GuildBattleSeasonStageReqNetTask guildBattleSeasonStageReqNetTask2 = p1 as GuildBattleSeasonStageReqNetTask;
				if (guildBattleSeasonStageReqNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(guildBattleSeasonStageReqNetTask2.Result);
				}
				m_stageRecords = guildBattleSeasonStageReqNetTask2.m_stageRecords;
				m_stageRecords.Sort(StageRecordSortFun);
				m_mainCtrl.UpdateStageView(m_stageRecords);
			};
			guildBattleSeasonStageReqNetTask.Start();
		}
		else
		{
			m_mainCtrl.UpdateStageView(m_stageRecords);
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		Pause();
	}

	private void OnToggleBtnClickCb(ENReportToggleType p1)
	{
		m_curToggle = p1;
		UpdateToggle(p1);
	}

	private void UpdateToggle(ENReportToggleType p1)
	{
		switch (m_curToggle)
		{
		case ENReportToggleType.Rank:
			UpdateRankView();
			break;
		case ENReportToggleType.Report:
			UpdateReplayView();
			break;
		case ENReportToggleType.Stage:
			UpdateStageView();
			break;
		}
	}

	private void OnReplayInfo(GuildBattleReportInfo p1)
	{
		GuildBattleUtil.ReplayGuildBattleReport(p1, (bool flag) =>
		{
			if (!flag)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private int SeasonRecordSortFun(GuildBattleSeasonRecord p1, GuildBattleSeasonRecord p2)
	{
		if (p1.SeasonStartDate != p2.SeasonStartDate)
		{
			if (p1.SeasonStartDate <= p2.SeasonStartDate)
			{
				return 1;
			}
			return -1;
		}
		return p1.SeasonId - p2.SeasonId;
	}

	private int StageRecordSortFun(GuildBattleStageRecordInfo p1, GuildBattleStageRecordInfo p2)
	{
		if (p1.Stage != p2.Stage)
		{
			if (p1.Stage <= p2.Stage)
			{
				return 1;
			}
			return -1;
		}
		return 0;
	}

	private void OnEventOnPlayerItemClickCb(string p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && !(p1 == projectUPlayerContext.GamePlayer._0024qkD()))
		{
			GuildBattleMainUIUtil.ShowPlayerSimpleInfoUITask(p1);
		}
	}

	private void OnRemindBtnClick(UIControllerBase p1)
	{
		m_remindCtrl.m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		IEnumerable<GuildMemberInfo> p2 = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?._0024WcC();
		m_remindCtrl.UpdateRemindView(p2);
	}

	private void OnRemindItemClick(GuildMemberInfo p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGuild guild = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024oyd() : null);
		if (guild == null || p1 == null)
		{
			return;
		}
		int p2 = 0;
		guild._0024PcC(projectUPlayerContext.GamePlayer._0024qkD(), p1.UserId, out p2);
		if (p2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		GuildBattleUrgentReqNetTask guildBattleUrgentReqNetTask = new GuildBattleUrgentReqNetTask(p1.UserId);
		guildBattleUrgentReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleUrgentReqNetTask guildBattleUrgentReqNetTask2 = task as GuildBattleUrgentReqNetTask;
			if (guildBattleUrgentReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBattleUrgentReqNetTask2.Result);
			}
			IEnumerable<GuildMemberInfo> p3 = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext2) ? projectUPlayerContext2.GamePlayer._0024oyd() : null)?._0024WcC();
			m_remindCtrl.UpdateRemindView(p3, p2: false);
		};
		guildBattleUrgentReqNetTask.Start();
	}

	private void OnRemindAllBtnClick(UIControllerBase p1)
	{
		if (!CanRemindAll())
		{
			return;
		}
		GuildBattleUrgentAllReqNetTask guildBattleUrgentAllReqNetTask = new GuildBattleUrgentAllReqNetTask();
		guildBattleUrgentAllReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleUrgentAllReqNetTask guildBattleUrgentAllReqNetTask2 = task as GuildBattleUrgentAllReqNetTask;
			if (guildBattleUrgentAllReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBattleUrgentAllReqNetTask2.Result);
			}
			IEnumerable<GuildMemberInfo> p2 = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?._0024WcC();
			m_remindCtrl.UpdateRemindView(p2, p2: false);
		};
		guildBattleUrgentAllReqNetTask.Start();
	}

	public static bool CanRemindAll()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGuild guild = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024oyd() : null);
		IEnumerable<GuildMemberInfo> enumerable = guild?._0024WcC();
		if (enumerable == null || enumerable.Count() < 1)
		{
			return false;
		}
		int p = 0;
		foreach (GuildMemberInfo item in enumerable)
		{
			if (guild._0024PcC(projectUPlayerContext.GamePlayer._0024qkD(), item.UserId, out p))
			{
				return true;
			}
		}
		return false;
	}
}
