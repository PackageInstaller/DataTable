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

public class GuildBattleReportUITask(string _1) : UITask(typeof(GuildBattleReportUITask).Name)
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
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuildBattleReportUITask).Name);
		UIManager.Instance.StartUITask(uIIntentCustom);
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
		PlayUIProcess(m_mainCtrl.GetShowUIProcess(), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				UpdateToggle(m_curToggle);
			}
		});
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		GuildNetworkUtil.UpdateGuildInfo(GuildDataSectionId.GuildBattleDS, _1);
	}

	private void UpdateReplayView()
	{
		List<GuildBattleReportInfo> list = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024HSd() : null)?.GetAllBattleReports();
		m_mainCtrl.UpdateReplayView(list);
	}

	private void UpdateRankView()
	{
		if (m_rankRecords == null || m_battleRankConfigId != GuildBattleMainUIUtil.GetSeverSeasonId())
		{
			m_battleRankConfigId = GuildBattleMainUIUtil.GetSeverSeasonId();
			GuildBattleSeasonRecordReqNetTask guildBattleSeasonRecordReqNetTask = new GuildBattleSeasonRecordReqNetTask();
			guildBattleSeasonRecordReqNetTask.EventOnStop += (Task task) =>
			{
				GuildBattleSeasonRecordReqNetTask guildBattleSeasonRecordReqNetTask2 = task as GuildBattleSeasonRecordReqNetTask;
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
			guildBattleSeasonStageReqNetTask.EventOnStop += (Task task) =>
			{
				GuildBattleSeasonStageReqNetTask guildBattleSeasonStageReqNetTask2 = task as GuildBattleSeasonStageReqNetTask;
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

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Pause();
	}

	private void OnToggleBtnClickCb(ENReportToggleType _1)
	{
		m_curToggle = _1;
		UpdateToggle(_1);
	}

	private void UpdateToggle(ENReportToggleType _1)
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

	private void OnReplayInfo(GuildBattleReportInfo _1)
	{
		GuildBattleUtil.ReplayGuildBattleReport(_1, (bool flag) =>
		{
			if (!flag)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private int SeasonRecordSortFun(GuildBattleSeasonRecord _1, GuildBattleSeasonRecord _1)
	{
		if (_1.SeasonStartDate != _1.SeasonStartDate)
		{
			if (_1.SeasonStartDate <= _1.SeasonStartDate)
			{
				return 1;
			}
			return -1;
		}
		return _1.SeasonId - _1.SeasonId;
	}

	private int StageRecordSortFun(GuildBattleStageRecordInfo _1, GuildBattleStageRecordInfo _1)
	{
		if (_1.Stage != _1.Stage)
		{
			if (_1.Stage <= _1.Stage)
			{
				return 1;
			}
			return -1;
		}
		return 0;
	}

	private void OnEventOnPlayerItemClickCb(string _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && !(_1 == projectUPlayerContext.GamePlayer._0024PeD()))
		{
			GuildBattleMainUIUtil.ShowPlayerSimpleInfoUITask(_1);
		}
	}

	private void OnRemindBtnClick(UIControllerBase _1)
	{
		m_remindCtrl.m_stateCtrl.SetToUIStateExtra("Show", false, false);
		IEnumerable<GuildMemberInfo> enumerable = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024HSd() : null)?._0024Fxc();
		m_remindCtrl.UpdateRemindView(enumerable);
	}

	private void OnRemindItemClick(GuildMemberInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGuild guild = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024HSd() : null);
		if (guild == null || _1 == null)
		{
			return;
		}
		int _2 = 0;
		guild._0024YWc(projectUPlayerContext.GamePlayer._0024PeD(), _1.UserId, out _2);
		if (_2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		GuildBattleUrgentReqNetTask guildBattleUrgentReqNetTask = new GuildBattleUrgentReqNetTask(_1.UserId);
		guildBattleUrgentReqNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleUrgentReqNetTask guildBattleUrgentReqNetTask2 = task as GuildBattleUrgentReqNetTask;
			if (guildBattleUrgentReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBattleUrgentReqNetTask2.Result);
			}
			IEnumerable<GuildMemberInfo> enumerable = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext2) ? projectUPlayerContext2.GamePlayer._0024HSd() : null)?._0024Fxc();
			m_remindCtrl.UpdateRemindView(enumerable, _1: false);
		};
		guildBattleUrgentReqNetTask.Start();
	}

	private void OnRemindAllBtnClick(UIControllerBase _1)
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
			IEnumerable<GuildMemberInfo> enumerable = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024HSd() : null)?._0024Fxc();
			m_remindCtrl.UpdateRemindView(enumerable, _1: false);
		};
		guildBattleUrgentAllReqNetTask.Start();
	}

	public static bool CanRemindAll()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGuild guild = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024HSd() : null);
		IEnumerable<GuildMemberInfo> enumerable = guild?._0024Fxc();
		if (enumerable == null || enumerable.Count() < 1)
		{
			return false;
		}
		int  = 0;
		foreach (GuildMemberInfo item in enumerable)
		{
			if (guild._0024YWc(projectUPlayerContext.GamePlayer._0024PeD(), item.UserId, out ))
			{
				return true;
			}
		}
		return false;
	}
}
