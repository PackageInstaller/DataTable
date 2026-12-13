using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameRankingListUITask(string _1) : UITask(typeof(BotGameRankingListUITask).Name)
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

	public static void StartUITask(UIIntent _1, int _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BotGameRankingListUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		UITask.SetNeedPrepareBeforeStart(uIIntentReturnable);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		UIIntentCustom customIntent = _1 as UIIntentCustom;
		if (customIntent != null)
		{
			m_entryId = customIntent.GetStructParam<int>(ParamKey_EntryId);
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameTotalScore, m_entryId, (bool flag) =>
			{
				OnBotGameTotalScoreRankNetAck(flag, _1, customIntent);
			}, true, true);
		}
	}

	private void ExtractIntentParam(UIIntentCustom _1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractIntentParam(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractIntentParam(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
		m_bettedPlayerInfos = BotGameUtility.GetMyBotUserInfos();
		m_bettedPlayerInfos = GameStaticVar.gamePlayer._0024WkD()?.BotUserInfos;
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_playerListInfo, m_bettedPlayerInfos, m_displayInfo);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBotGameTotalScoreRankNetAck(bool _1, Action<bool> _1, UIIntent _1 = null)
	{
		if (!_1)
		{
			if (_1 != null)
			{
				_1(obj: false);
			}
			return;
		}
		string text = RankingListHelper._0024Ykb(RankingListType.RankingListType_BotGameTotalScore, m_entryId);
		RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
		if (rankingListInfo == null || rankingListInfo.PlayerList == null || rankingListInfo.PlayerList.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BotGameNotRankingListInfo);
			if (_1 != null)
			{
				_1(obj: false);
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
			if (_1 != null)
			{
				_1(obj: true);
			}
		};
		botGameGetPlayerInfoNetTask.Start();
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Pause();
			}
		});
	}

	private void OnRewardClick(UIControllerBase _1)
	{
		BotGameRankRewardUITask.StartTask();
	}

	private void OnShowChampionsListClick(UIControllerBase _1)
	{
		BotGameChampionsListUITask.StartUITask(CurrentIntent);
		Pause();
	}

	private void OnPlayerCharClick(UserSummary _1)
	{
		BotGameRecordFormationUITask.StartUITask(CurrentIntent, _1);
		Pause();
	}
}
