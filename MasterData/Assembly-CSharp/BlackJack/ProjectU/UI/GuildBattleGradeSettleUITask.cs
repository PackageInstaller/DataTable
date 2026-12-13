using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGradeSettleUITask(string _1) : UITask(_1)
{
	private UIProcess m_gradeScoreChangeUIProcess;

	private GuildBattleGradeSettleUIController m_mainCtrl;

	private bool m_isSkipShow;

	private int m_protectLeftTime;

	private int m_rankIndex;

	private int m_preGradeScore;

	private int m_curGradeScore;

	private bool m_isSkipGradeChange;

	private GuildBattleGetRewardState m_getState;

	private List<ItemInfo> m_rewardList = new List<ItemInfo>();

	private List<BagItem> m_bagRewardList = new List<BagItem>();

	private static string ParamKey_EventOnClose = "EventOnClose";

	private static string ParamKey_PreScore = "PreScore";

	private static string ParamKey_CurScore = "CurScore";

	private static string ParamKey_RankIndex = "RankIndex";

	private static string ParamKey_RewardList = "RewardList";

	private static string ParamKey_GetRewardState = "GetRewardState";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildBattleGradeSettleUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleContestChampionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleGradeSettleUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleGradeSettleUIController"),
			m_ctrlName = "GuildBattleGradeSettleUIController"
		}
	};

	public static string TaskName = "GuildBattleGradeSettleUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnClose;

	public static void StartUITaskWithPrepare(UIIntent _1, Action _1 = null)
	{
		if (GuildBattleUtil.CanOpenGradeSettle())
		{
			GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = GameStaticVar.gamePlayer._0024mxd().GetGuildBattleEntityStaticInfo();
			int lastSeasonGradeScore = guildBattleEntityStaticInfo.BalanceInfo.LastSeasonGradeScore;
			int gradeScore = guildBattleEntityStaticInfo.BasicInfo.GradeScore;
			int num = guildBattleEntityStaticInfo.BalanceInfo.LastSeasonRank - 1;
			lastSeasonGradeScore = AdjustGradeScore(lastSeasonGradeScore);
			gradeScore = AdjustGradeScore(gradeScore);
			if (num < 0)
			{
				num = 0;
			}
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
			uIIntentReturnable.SetParam(ParamKey_EventOnClose, _1);
			uIIntentReturnable.SetParam(ParamKey_PreScore, lastSeasonGradeScore);
			uIIntentReturnable.SetParam(ParamKey_CurScore, gradeScore);
			uIIntentReturnable.SetParam(ParamKey_RankIndex, num);
			uIIntentReturnable.SetParam(ParamKey_GetRewardState, guildBattleEntityStaticInfo.BalanceInfo.GetRewardState);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, null, true);
		}
	}

	public static void StartUITask(UIIntent _1, Action _1 = null)
	{
		if (GuildBattleUtil.CanOpenGradeSettle())
		{
			GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = GameStaticVar.gamePlayer._0024mxd().GetGuildBattleEntityStaticInfo();
			int lastSeasonGradeScore = guildBattleEntityStaticInfo.BalanceInfo.LastSeasonGradeScore;
			int gradeScore = guildBattleEntityStaticInfo.BasicInfo.GradeScore;
			int num = guildBattleEntityStaticInfo.BalanceInfo.LastSeasonRank - 1;
			StartUITask(_1, num, lastSeasonGradeScore, gradeScore, _1);
		}
	}

	public static void StartUITask(UIIntent _1, int _1, int _1, int _1, Action _1 = null)
	{
		_1 = AdjustGradeScore(_1);
		_1 = AdjustGradeScore(_1);
		if (_1 < 0)
		{
			_1 = 0;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_EventOnClose, _1);
		uIIntentReturnable.SetParam(ParamKey_PreScore, _1);
		uIIntentReturnable.SetParam(ParamKey_CurScore, _1);
		uIIntentReturnable.SetParam(ParamKey_RankIndex, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is GuildBattleGradeSettleUITask))
		{
			Debug.LogError("GuildBattleGradeSettleUITask.StartUITask start fail");
		}
	}

	private static int AdjustGradeScore(int _1)
	{
		GuildBattleGrade _2 = GuildBattleGrade.GuildBattleGrade_Unknow;
		int _3 = 0;
		if (!GuildBattleHelper._0024tIb(_1, out _2, out _3))
		{
			return 100;
		}
		return _1;
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		UIIntentCustom customIntent = _1 as UIIntentCustom;
		if (customIntent == null || _1 == null)
		{
			return;
		}
		GuildBattleGetRewardState getState = customIntent.GetStructParam<GuildBattleGetRewardState>(ParamKey_GetRewardState);
		GuildBattleGetSeasonRewardNetTask guildBattleGetSeasonRewardNetTask = new GuildBattleGetSeasonRewardNetTask();
		guildBattleGetSeasonRewardNetTask.EventOnStop += (Task task) =>
		{
			GuildBattleGetSeasonRewardNetTask guildBattleGetSeasonRewardNetTask2 = task as GuildBattleGetSeasonRewardNetTask;
			if (guildBattleGetSeasonRewardNetTask2.Result != 0)
			{
				Debug.Log($"GuildBattleGradeSettleUITask.OnBackButtonClick GuildBattleGetSeasonRewardNetTask fail ErrorCode {guildBattleGetSeasonRewardNetTask2.Result}");
				if (getState != GuildBattleGetRewardState.CanGet)
				{
					customIntent.SetParam(ParamKey_RewardList, null);
					_1(obj: true);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(guildBattleGetSeasonRewardNetTask2.Result, TipWindowUITask.TipType.Normal);
					_1(obj: false);
				}
			}
			else
			{
				customIntent.SetParam(ParamKey_RewardList, guildBattleGetSeasonRewardNetTask2.RewardList);
				_1(obj: true);
			}
		};
		guildBattleGetSeasonRewardNetTask.Start();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_showEndButton", null);
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GuildBattleGradeSettleUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_showEndButton", OnShowEndButtonClick);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_isSkipShow = false;
		GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = m_playerContext.GamePlayer._0024mxd().GetGuildBattleEntityStaticInfo();
		GuildBattleUtil.ParseGradeScore(m_preGradeScore, out var , out var _);
		List<int> gradeRankRewardDropGroupIdList = GuildBattleUtil.GetGradeRankRewardDropGroupIdList();
		m_rewardList = GuildBattleUtil.GetRewardItemList((gradeRankRewardDropGroupIdList != null && gradeRankRewardDropGroupIdList.Count > m_rankIndex) ? gradeRankRewardDropGroupIdList.get_Item(m_rankIndex) : 0);
		ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int));
		m_protectLeftTime = configDataGuildBattleGradeInfo.GradeProtectTimes - guildBattleEntityStaticInfo.BalanceInfo.GradeProtectUseTimes;
	}

	protected override void UpdateView()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		UpdateRedPoint();
		m_mainCtrl.SetShowEndButtonShowOrHide(_1: true);
		m_mainCtrl.UpdatePanel(m_rankIndex, m_preGradeScore, m_curGradeScore, m_getState, m_protectLeftTime);
		m_mainCtrl.SetMainState(_1: true, () =>
		{
			if (!m_isSkipShow)
			{
				m_mainCtrl.StartGradeChangeAni(() =>
				{
					m_mainCtrl.SetShowEndButtonShowOrHide(_1: false);
				});
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			EventOnClose = null;
			Action classParam = uIIntentCustom.GetClassParam<Action>(ParamKey_EventOnClose);
			m_preGradeScore = uIIntentCustom.GetStructParam<int>(ParamKey_PreScore);
			m_curGradeScore = uIIntentCustom.GetStructParam<int>(ParamKey_CurScore);
			m_rankIndex = uIIntentCustom.GetStructParam<int>(ParamKey_RankIndex);
			m_getState = uIIntentCustom.GetStructParam<GuildBattleGetRewardState>(ParamKey_GetRewardState);
			m_bagRewardList = uIIntentCustom.GetClassParam<List<BagItem>>(ParamKey_RewardList);
			if (classParam != null)
			{
				EventOnClose += classParam;
			}
		}
	}

	private void UpdateRedPoint()
	{
		m_playerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_GuildBattle, 100);
		m_playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GuildBattle, 100, m_playerContext.GamePlayer._0024mxd().GetGuildBattleEntityDynamicInfo().SeasonInfo.ConfigId);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("GuildBattleGradeSettleUITask.OnBackButtonClick");
		Action action = () =>
		{
			PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
			{
				if (flag)
				{
					Pause();
					ReturnPrevUITask();
					if (EventOnClose != null)
					{
						EventOnClose();
					}
				}
			});
		};
		if (m_getState == GuildBattleGetRewardState.CanGet && m_bagRewardList != null && m_bagRewardList.Count > 0)
		{
			ShowRewardUITask.StartUITask(m_bagRewardList, _1: false, action);
		}
		else
		{
			action();
		}
	}

	private void OnShowEndButtonClick(UIControllerBase _1)
	{
		Debug.Log("GuildBattleGradeSettleUITask.OnShowEndButtonClick");
		m_isSkipShow = true;
		m_mainCtrl.StopAni();
		m_mainCtrl.SetShowEndState(() =>
		{
			m_mainCtrl.SetShowEndButtonShowOrHide(_1: false);
		});
	}
}
