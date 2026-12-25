using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGradeSettleUITask(string p1) : UITask(p1)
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

	public static void StartUITaskWithPrepare(UIIntent p1, Action p2 = null)
	{
		if (GuildBattleUtil.CanOpenGradeSettle())
		{
			GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = GameStaticVar.gamePlayer._0024oyd().GetGuildBattleEntityStaticInfo();
			int lastSeasonGradeScore = guildBattleEntityStaticInfo.BalanceInfo.LastSeasonGradeScore;
			int gradeScore = guildBattleEntityStaticInfo.BasicInfo.GradeScore;
			int num = guildBattleEntityStaticInfo.BalanceInfo.LastSeasonRank - 1;
			lastSeasonGradeScore = AdjustGradeScore(lastSeasonGradeScore);
			gradeScore = AdjustGradeScore(gradeScore);
			if (num < 0)
			{
				num = 0;
			}
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
			uIIntentReturnable.SetParam(ParamKey_EventOnClose, p2);
			uIIntentReturnable.SetParam(ParamKey_PreScore, lastSeasonGradeScore);
			uIIntentReturnable.SetParam(ParamKey_CurScore, gradeScore);
			uIIntentReturnable.SetParam(ParamKey_RankIndex, num);
			uIIntentReturnable.SetParam(ParamKey_GetRewardState, guildBattleEntityStaticInfo.BalanceInfo.GetRewardState);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, null, p3: true);
		}
	}

	public static void StartUITask(UIIntent p1, Action p2 = null)
	{
		if (GuildBattleUtil.CanOpenGradeSettle())
		{
			GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = GameStaticVar.gamePlayer._0024oyd().GetGuildBattleEntityStaticInfo();
			int lastSeasonGradeScore = guildBattleEntityStaticInfo.BalanceInfo.LastSeasonGradeScore;
			int gradeScore = guildBattleEntityStaticInfo.BasicInfo.GradeScore;
			int p3 = guildBattleEntityStaticInfo.BalanceInfo.LastSeasonRank - 1;
			StartUITask(p1, p3, lastSeasonGradeScore, gradeScore, p2);
		}
	}

	public static void StartUITask(UIIntent p1, int p2, int p3, int p4, Action p5 = null)
	{
		p3 = AdjustGradeScore(p3);
		p4 = AdjustGradeScore(p4);
		if (p2 < 0)
		{
			p2 = 0;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_EventOnClose, p5);
		uIIntentReturnable.SetParam(ParamKey_PreScore, p3);
		uIIntentReturnable.SetParam(ParamKey_CurScore, p4);
		uIIntentReturnable.SetParam(ParamKey_RankIndex, p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is GuildBattleGradeSettleUITask))
		{
			Debug.LogError("GuildBattleGradeSettleUITask.StartUITask start fail");
		}
	}

	private static int AdjustGradeScore(int p1)
	{
		GuildBattleGrade p2 = GuildBattleGrade.GuildBattleGrade_Unknow;
		int p3 = 0;
		if (!GuildBattleHelper._0024zjb(p1, out p2, out p3))
		{
			return 100;
		}
		return p1;
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		UIIntentCustom customIntent = p1 as UIIntentCustom;
		if (customIntent == null || p2 == null)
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
					p2(obj: true);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(guildBattleGetSeasonRewardNetTask2.Result, TipWindowUITask.TipType.Normal);
					p2(obj: false);
				}
			}
			else
			{
				customIntent.SetParam(ParamKey_RewardList, guildBattleGetSeasonRewardNetTask2.RewardList);
				p2(obj: true);
			}
		};
		guildBattleGetSeasonRewardNetTask.Start();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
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

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
		GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = m_playerContext.GamePlayer._0024oyd().GetGuildBattleEntityStaticInfo();
		GuildBattleUtil.ParseGradeScore(m_preGradeScore, out var p, out var _);
		List<int> gradeRankRewardDropGroupIdList = GuildBattleUtil.GetGradeRankRewardDropGroupIdList(p);
		m_rewardList = GuildBattleUtil.GetRewardItemList((gradeRankRewardDropGroupIdList != null && gradeRankRewardDropGroupIdList.Count > m_rankIndex) ? gradeRankRewardDropGroupIdList.get_Item(m_rankIndex) : 0);
		ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)p);
		m_protectLeftTime = configDataGuildBattleGradeInfo.GradeProtectTimes - guildBattleEntityStaticInfo.BalanceInfo.GradeProtectUseTimes;
	}

	protected override void UpdateView()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		UpdateRedPoint();
		m_mainCtrl.SetShowEndButtonShowOrHide(p1: true);
		m_mainCtrl.UpdatePanel(m_rankIndex, m_preGradeScore, m_curGradeScore, m_getState, m_protectLeftTime);
		m_mainCtrl.SetMainState(p1: true, () =>
		{
			if (!m_isSkipShow)
			{
				m_mainCtrl.StartGradeChangeAni(() =>
				{
					m_mainCtrl.SetShowEndButtonShowOrHide(p1: false);
				});
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
		m_playerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_GuildBattle, 100);
		m_playerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_GuildBattle, 100, m_playerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo().SeasonInfo.ConfigId);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleGradeSettleUITask.OnBackButtonClick");
		Action action = () =>
		{
			PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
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
			ShowRewardUITask.StartUITask(m_bagRewardList, p2: false, action);
		}
		else
		{
			action();
		}
	}

	private void OnShowEndButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleGradeSettleUITask.OnShowEndButtonClick");
		m_isSkipShow = true;
		m_mainCtrl.StopAni();
		m_mainCtrl.SetShowEndState(() =>
		{
			m_mainCtrl.SetShowEndButtonShowOrHide(p1: false);
		});
	}
}
