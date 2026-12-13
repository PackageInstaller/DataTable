using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeMainUIController : UIControllerBase
{
	private Dictionary<string, GDTribulationBossChallengeMainLevelItemUIController> m_levelItemDic = new Dictionary<string, GDTribulationBossChallengeMainLevelItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./LeftGroup/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankButton;

	[AutoBind("./LeftGroup/ScoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardButton;

	[AutoBind("./LeftGroup/ScoreButton/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardButton2;

	[AutoBind("./LeftGroup/RankButton/RankText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankPercentText;

	[AutoBind("./LeftGroup/ScoreButton/DamageText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./MapGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelRoot;

	public event Action<int> EventOnLeveItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelItemDic.Clear();
		foreach (GameObject child in m_levelRoot.GetChildren())
		{
			if (child.transform.name.Contains("Boss"))
			{
				GDTribulationBossChallengeMainLevelItemUIController gDTribulationBossChallengeMainLevelItemUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationBossChallengeMainLevelItemUIController>(child);
				gDTribulationBossChallengeMainLevelItemUIController.EventOnButtonClick += OnLevelItemClick;
				m_levelItemDic.set_Item(child.transform.name, gDTribulationBossChallengeMainLevelItemUIController);
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, List<int> _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		foreach (GDTribulationBossChallengeMainLevelItemUIController value in m_levelItemDic.Values)
		{
			value.SetActiveSafely(_1: false);
		}
		foreach (int item in _1)
		{
			ConfigDataGDTribulationBossBattleInfo configDataGDTribulationBossBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(item);
			if (configDataGDTribulationBossBattleInfo != null && m_levelItemDic.ContainsKey(configDataGDTribulationBossBattleInfo.DummyName))
			{
				m_levelItemDic.get_Item(configDataGDTribulationBossBattleInfo.DummyName).UpdateItem(_1, item);
			}
		}
		m_scoreText.SetTextSafely(gDTribulationEntryInfo.BossBattleTotalScoreMax);
		m_rewardButton2.SetActiveSafely(_1: true);
	}

	public void ResetRankInfo(int _1)
	{
		if (!ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1).IsResident)
		{
			m_rankButton.SetActiveSafely(_1: true);
			m_rankPercentText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotInRank));
		}
		else
		{
			m_rankButton.SetActiveSafely(_1: false);
		}
	}

	public void UpdateRankInfo(int _1)
	{
		RankingListInfo rankingListInfo = null;
		string text = RankingListHelper._0024Ykb(RankingListType.RankingListType_GDTribulationLS, _1);
		rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
		if (rankingListInfo == null || rankingListInfo.CurrRank == int.MaxValue || rankingListInfo.RankCount == 0)
		{
			m_rankPercentText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotInRank));
			return;
		}
		if (rankingListInfo.CurrRank <= 100)
		{
			m_rankPercentText.SetTextSafely(rankingListInfo.CurrRank);
			return;
		}
		int num = rankingListInfo.CurrRank * 100 / rankingListInfo.RankCount;
		if (rankingListInfo.CurrRank * 100 % rankingListInfo.RankCount > 0)
		{
			num++;
		}
		m_rankPercentText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GDTribulationBossChallengeRankPercentTip), num));
	}

	private void OnLevelItemClick(int _1)
	{
		if (EventOnLeveItemClick != null)
		{
			EventOnLeveItemClick(_1);
		}
	}
}
