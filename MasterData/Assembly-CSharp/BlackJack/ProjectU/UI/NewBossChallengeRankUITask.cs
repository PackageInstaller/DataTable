using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeRankUITask(string _1) : CommonActivityRankUITask(_1)
{
	private NewBossChallengeRankUIController m_rankCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BossChallengeRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BossChallengePrefab_ABS/BossChallengeRankUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BossChallengeRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewBossChallengeRankUIController"),
			m_ctrlName = "NewBossChallengeRankUIController"
		}
	};

	public new static string TaskName = "NewBossChallengeRankUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_RankingListType, new List<RankingListType> { RankingListType.RankingListType_BossChallengeExTotalScore });
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_RankingParam, new List<int> { GameStaticVar.gamePlayer._0024wTd() });
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public static void StartJianghuRankUITask(UIIntent _1, int _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		RankingListType rankingListType = JianghuPracticeUtil.SwitchCliqueChallengeTypeToRankType(_1);
		List<RankingListType> list = new List<RankingListType>();
		List<int> list2 = new List<int>();
		foreach (int curCliqueChallengeId in JianghuPracticeUtil.GetCurCliqueChallengeIdList())
		{
			if (JianghuPracticeUtil.IsRankShow(curCliqueChallengeId))
			{
				RankingListType rankingListType2 = JianghuPracticeUtil.SwitchCliqueChallengeTypeToRankType(curCliqueChallengeId);
				if (rankingListType2 != RankingListType.RankingListType_None)
				{
					list.Add(rankingListType2);
					list2.Add(0);
				}
			}
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_RankingListType, list);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_RankingParam, list2);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_SelectedRankingListType, (rankingListType != RankingListType.RankingListType_None) ? rankingListType : list.get_Item(0));
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_SelectedRankingListParam, 0);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public static void StartJianghuFuNengRankUITask(UIIntent _1, int _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		RankingListType rankingListType = RankingListType.RankingListType_CliqueChallengeEnergyAct;
		List<RankingListType> list = new List<RankingListType>();
		List<int> list2 = new List<int>();
		foreach (int curCliqueChallengeId in JianghuPracticeUtil.GetCurCliqueChallengeIdList())
		{
			if (JianghuPracticeUtil.IsRankShow(curCliqueChallengeId) && JianghuPracticeUtil.SwitchCliqueChallengeTypeToRankType(curCliqueChallengeId) != RankingListType.RankingListType_None)
			{
				list.Add(rankingListType);
				list2.Add(curCliqueChallengeId);
			}
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_RankingListType, list);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_RankingParam, list2);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_SelectedRankingListType, rankingListType);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_SelectedRankingListParam, _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (m_rankCtrl != null)
		{
			m_rankCtrl.EventOnSquadDetailButtonClick -= OnSquadDetailButtonClick;
			m_rankCtrl.SetButtonClickListener("m_rewardViewButton", null);
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_rankCtrl = m_uiCtrlArray[0] as NewBossChallengeRankUIController;
		}
		if (m_rankCtrl != null)
		{
			m_rankCtrl.EventOnSquadDetailButtonClick += OnSquadDetailButtonClick;
			m_rankCtrl.SetButtonClickListener("m_rewardViewButton", OnRewardViewButtonClick);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
	}

	protected override void UpdateView()
	{
		base.UpdateView();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_rankCtrl.UpdateButtonState(m_rankingListType);
		}
	}

	private void OnSquadDetailButtonClick(UserSummary _1)
	{
		Debug.Log("NewBossChallengeRankUITask.OnSquadDetailButtonClick");
		NewBossChallengePassTeamUITask.StartUITask(m_currIntent, m_rankingListType, _1, m_rankingParam);
	}

	private void OnRewardViewButtonClick(UIControllerBase _1)
	{
		Debug.Log("NewBossChallengeRankUITask.OnRewardViewButtonClick");
		NewBossChallengeRewardUITask.StartTask(m_currIntent);
	}
}
