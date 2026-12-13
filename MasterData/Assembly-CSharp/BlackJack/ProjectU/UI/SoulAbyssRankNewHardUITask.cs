using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssRankNewHardUITask(string _1) : SoulAbyssRankUITask(_1)
{
	private Dictionary<int, int> m_rankKeyToSceneIdDic = new Dictionary<int, int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulAbyssRankNewHardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/HunHaiRankUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulAbyssRankNewHardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulAbyssRankNewHardUIController"),
			m_ctrlName = "SoulAbyssRankNewHardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartNewHardUITask(UIIntent _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024CgD();
		if (SoulAbyssNewHardUtil.IsFuncOpen(_1: true) && abyssChallengeRoundInfo != null)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulAbyssRankNewHardUITask).Name);
			uIIntentReturnable.SetParam(SoulAbyssRankUITask.ParamKey_RankingType, ConfigDataAbysslChallengeExtInfo.Default.NewHardRankType);
			uIIntentReturnable.SetParam(SoulAbyssRankUITask.ParamKey_RankingParam, abyssChallengeRoundInfo.RankTypeP1);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
		}
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_rankKeyList.Clear();
			m_rankInfoDic.Clear();
			m_rankKeyToSceneIdDic.Clear();
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024CgD();
			if (abyssChallengeRoundInfo != null && SoulAbyssNewHardUtil.IsFuncOpen() && abyssChallengeRoundInfo != null)
			{
				m_rankKeyList.Add(abyssChallengeRoundInfo.RankTypeP1);
				m_rankInfoDic.set_Item(abyssChallengeRoundInfo.RankTypeP1, new List<RankingListType> { RankingListType.RankingListType_AbysslChallengeNewHard });
				m_rankKeyToSceneIdDic.set_Item(abyssChallengeRoundInfo.RankTypeP1, abyssChallengeRoundInfo.SecondBattleSceneId);
			}
			Dictionary<int, int> dictionary = GameStaticVar.gamePlayer._0024PSd();
			if (dictionary != null)
			{
				foreach (ConfigDataAbysslChallengeBattleSceneInfo value in ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeBattleSceneInfo().Values)
				{
					if ((abyssChallengeRoundInfo == null || value.ID != abyssChallengeRoundInfo.SecondBattleSceneId) && dictionary.ContainsKey(value.ID))
					{
						m_rankKeyList.Add(dictionary.get_Item(value.ID));
						m_rankInfoDic.set_Item(dictionary.get_Item(value.ID), new List<RankingListType> { RankingListType.RankingListType_AbysslChallengeNewHard });
						m_rankKeyToSceneIdDic.set_Item(dictionary.get_Item(value.ID), value.ID);
					}
				}
			}
			m_index = 0;
			if (m_rankKeyList.Contains(m_levelId))
			{
				m_index = m_rankKeyList.IndexOf(m_levelId);
			}
			else
			{
				m_levelId = m_rankKeyList.get_Item(0);
				m_rankingListType = m_rankInfoDic.get_Item(m_levelId).get_Item(0);
			}
		}
		string text = RankingListHelper._0024Ykb(m_rankingListType, m_levelId);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			(m_mainCtrl as SoulAbyssRankNewHardUIController).InitSceneId(m_rankKeyToSceneIdDic);
		}
		base.UpdateView();
	}
}
