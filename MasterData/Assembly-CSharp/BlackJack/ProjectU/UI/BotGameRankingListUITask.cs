using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameRankingListUITask(string p1) : UITask(typeof(BotGameRankingListUITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	public int m_entryId;

	private Dictionary<string, int> m_bettedPlayerInfos;

	private List<RankingListPlayerInfo> m_playerListInfo;

	private List<BotGameDisplayInfo> m_displayInfo;

	private BotGameRankingListUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameRankingListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuRecordDisplayUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameRankingListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameRankingListUIController"),
			m_ctrlName = "BotGameRankingListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, int p2, Action<bool> p3 = null, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(BotGameRankingListUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		UITask.SetNeedPrepareBeforeStart(uIIntentReturnable);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p3, p3: true, p4);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		UIIntentCustom customIntent = p1 as UIIntentCustom;
		if (customIntent != null)
		{
			m_entryId = customIntent.GetStructParam<int>(ParamKey_EntryId);
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameTotalScore, m_entryId, (bool p3) =>
			{
				OnBotGameTotalScoreRankNetAck(p3, p2, customIntent);
			}, p4: true, p5: true);
		}
	}

	private void ExtractIntentParam(UIIntentCustom p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractIntentParam(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ExtractIntentParam(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
		m_bettedPlayerInfos = BotGameUtility.GetMyBotUserInfos();
		m_bettedPlayerInfos = GameStaticVar.gamePlayer._0024YlD()?.BotUserInfos;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as BotGameRankingListUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_rewardButton", OnRewardClick);
			m_mainCtrl.SetButtonClickListener("m_championsListButton", OnShowChampionsListClick);
			m_mainCtrl.EventOnPlayerCharBtnClick += OnPlayerCharClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_playerListInfo, m_bettedPlayerInfos, m_displayInfo);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBotGameTotalScoreRankNetAck(bool p1, Action<bool> p2, UIIntent p3 = null)
	{
		if (!p1)
		{
			if (p2 != null)
			{
				p2(obj: false);
			}
			return;
		}
		string p4 = RankingListHelper._0024Elb(RankingListType.RankingListType_BotGameTotalScore, m_entryId);
		RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p4);
		if (rankingListInfo == null || rankingListInfo.PlayerList == null || rankingListInfo.PlayerList.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BotGameNotRankingListInfo);
			if (p2 != null)
			{
				p2(obj: false);
			}
			return;
		}
		m_playerListInfo = rankingListInfo.PlayerList;
		List<string> list = new List<string>();
		foreach (RankingListPlayerInfo item in m_playerListInfo)
		{
			list.Add(item.UserSummary.UserId);
		}
		BotGameGetPlayerInfoNetTask botGameGetPlayerInfoNetTask = new BotGameGetPlayerInfoNetTask(list);
		botGameGetPlayerInfoNetTask.EventOnStop += (Task task) =>
		{
			BotGameGetPlayerInfoNetTask botGameGetPlayerInfoNetTask2 = task as BotGameGetPlayerInfoNetTask;
			m_displayInfo = botGameGetPlayerInfoNetTask2.DisplayInfos;
			if (p2 != null)
			{
				p2(obj: true);
			}
		};
		botGameGetPlayerInfoNetTask.Start();
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Pause();
			}
		});
	}

	private void OnRewardClick(UIControllerBase p1)
	{
		BotGameRankRewardUITask.StartTask();
	}

	private void OnShowChampionsListClick(UIControllerBase p1)
	{
		BotGameChampionsListUITask.StartUITask(CurrentIntent);
		Pause();
	}

	private void OnPlayerCharClick(UserSummary p1)
	{
		BotGameRecordFormationUITask.StartUITask(CurrentIntent, p1);
		Pause();
	}
}
