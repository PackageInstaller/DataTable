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

public class GDTribulationBossChallengeMainType2UIController : UIControllerBase
{
	private Dictionary<string, GDTribulationBossChallengeMainType2LevelItemUIController> m_levelItemDic = new Dictionary<string, GDTribulationBossChallengeMainType2LevelItemUIController>();

	private List<GDTribulationMapFxItemUIController> m_fxItemCtrlList = new List<GDTribulationMapFxItemUIController>();

	private int m_fxCount;

	private Action m_fxStateEndAction;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/RankGouup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankButton;

	[AutoBind("./Root/BG/ScoreButton/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardButton;

	[AutoBind("./Root/RankGouup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankStateCtrl;

	[AutoBind("./Root/RankGouup/PercentageText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankPercentText;

	[AutoBind("./Root/BG/ScoreButton/DamageText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./Root/FXRootGroup/FXRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelRoot;

	public event Action<int> EventOnLeveItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(int _1)
	{
		int bossChallengeFxGroupId = ConfigDataGDTribulationEntryInfo.GetBossChallengeFxGroupId(_1);
		m_fxItemCtrlList.Clear();
		foreach (ConfigDataGDTribulationMapFxInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationMapFxInfo().Values)
		{
			if (value.GroupId != bossChallengeFxGroupId)
			{
				continue;
			}
			GameObject gameObject = null;
			Transform transform = m_levelRoot.transform.Find(value.RootName);
			if (transform != null)
			{
				gameObject = transform.gameObject;
			}
			if (gameObject != null)
			{
				GDTribulationMapFxItemUIController gDTribulationMapFxItemUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationMapFxItemUIController>(gameObject.gameObject);
				gDTribulationMapFxItemUIController.InitItem(value.ID);
				if (!m_fxItemCtrlList.Contains(gDTribulationMapFxItemUIController))
				{
					m_fxItemCtrlList.Add(gDTribulationMapFxItemUIController);
				}
			}
		}
		m_levelItemDic.Clear();
		foreach (GameObject child in m_levelRoot.GetChildren())
		{
			if (child.transform.name.Contains("Boss"))
			{
				GDTribulationBossChallengeMainType2LevelItemUIController gDTribulationBossChallengeMainType2LevelItemUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationBossChallengeMainType2LevelItemUIController>(child);
				gDTribulationBossChallengeMainType2LevelItemUIController.EventOnButtonClick += OnLevelItemClick;
				m_levelItemDic.set_Item(child.transform.name, gDTribulationBossChallengeMainType2LevelItemUIController);
			}
		}
	}

	public void UpdatePanel(int _1, List<int> _1, bool _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		if (_1)
		{
			foreach (GDTribulationBossChallengeMainType2LevelItemUIController value in m_levelItemDic.Values)
			{
				value.SetActiveSafely(_1: false);
			}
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
			m_rankStateCtrl.SetToUIStateExtra("None");
			return;
		}
		if (rankingListInfo.CurrRank <= 100)
		{
			m_rankStateCtrl.SetToUIStateExtra("Normal");
			m_rankPercentText.SetTextSafely(rankingListInfo.CurrRank);
			return;
		}
		int num = rankingListInfo.CurrRank * 100 / rankingListInfo.RankCount;
		if (rankingListInfo.CurrRank * 100 % rankingListInfo.RankCount > 0)
		{
			num++;
		}
		m_rankStateCtrl.SetToUIStateExtra("Normal");
		m_rankPercentText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GDTribulationBossChallengeRankPercentTip), num));
	}

	public void UpdateFxState(bool _1, Action _1)
	{
		m_fxStateEndAction = _1;
		foreach (GDTribulationMapFxItemUIController fxItemCtrl in m_fxItemCtrlList)
		{
			fxItemCtrl.UpdateItem(_1, OnFxStateEnd);
		}
	}

	private void OnFxStateEnd()
	{
		m_fxCount++;
		if (m_fxCount == m_fxItemCtrlList.Count)
		{
			if (m_fxStateEndAction != null)
			{
				Action fxStateEndAction = m_fxStateEndAction;
				m_fxStateEndAction = null;
				fxStateEndAction();
			}
			m_fxCount = 0;
		}
	}

	private void OnLevelItemClick(int _1)
	{
		if (EventOnLeveItemClick != null)
		{
			EventOnLeveItemClick(_1);
		}
	}
}
