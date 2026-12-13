using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BuddhaParameterComp : MonoBehaviour
{
	[Header("总分数")]
	[Range(0f, 100f)]
	public int m_levelMaxScore;

	[Header("滚动到哪个分数")]
	[Range(1f, 100f)]
	public int m_scrollToScore;

	[Header("塔滚动最长时间")]
	public float m_scrollTime = 1f;

	[Header("塔滚动最低速度（像素）")]
	public float m_scrollMinSpeed = 1000f;

	[Header("背景移动到顶端对应的最小塔分数")]
	public float m_bgTopMinScore = 40f;

	private Dictionary<int, ConfigDataBuddhaScoreRewardInfo> m_scoreRewardConfig = new Dictionary<int, ConfigDataBuddhaScoreRewardInfo>();

	private List<int> m_selectAffixs = new List<int>(0);

	private BuddhaLevelAffixSelector m_affixSelector;

	private BuddhaUIController m_controller;

	private int m_selectScore;

	private ENBuddhaType m_curBuddhaType;

	private bool m_isInitLevelUpdateScore;

	public List<int> selectAffixIds
	{
		get
		{
			m_selectAffixs.Clear();
			m_selectAffixs.AddRange(m_affixSelector._0024VnB());
			m_selectAffixs.AddRange(m_affixSelector._0024wnB());
			return m_selectAffixs;
		}
	}

	public List<int> SelectEnemyAffixIds => m_affixSelector._0024wnB();

	public string TowerUICommonCtrlState
	{
		get
		{
			if (m_curBuddhaType == ENBuddhaType.Activity)
			{
				if (m_curLevelInfo.LevelType != BuddhaLevelType.BuddhaLevelType_Challenge)
				{
					return "Daliy";
				}
				return "Challenge";
			}
			if (!BuddhaUIUtil.isDangerous(m_selectScore, m_curLevelInfo.BuddhaId))
			{
				return "Daliy";
			}
			return "Challenge";
		}
	}

	public int selectScore => m_selectScore;

	public int lastSelectScore { get; private set; }

	public bool initLevelUpdateScore => m_isInitLevelUpdateScore;

	public int highestDifficultyScore => BuddhaUIUtil.GetLevelHighestDifficultyScore(m_curLevelInfo.ID);

	public ConfigDataBuddhaAffixLevelInfo m_curLevelInfo { get; private set; }

	public Dictionary<int, ConfigDataBuddhaScoreRewardInfo> scoreRewardConfig => m_scoreRewardConfig;

	public void TestSetTotalCore()
	{
		Debug.Log($"total={m_levelMaxScore},start={m_scrollToScore},sspeed={m_scrollTime},bspeed={m_bgTopMinScore}");
		if (null == m_controller)
		{
			m_controller = transform.GetComponent<BuddhaUIController>();
		}
		m_controller.TestSetTotalCore();
	}

	public void TestScrollToEndPoint()
	{
		if (null == m_controller)
		{
			m_controller = transform.GetComponent<BuddhaUIController>();
		}
		m_controller.TestScrollToEndPoint();
	}

	public void ShowLevel(int _1, ENBuddhaType _1 = ENBuddhaType.Activity)
	{
		if (m_curLevelInfo != null)
		{
			List<int> list = new List<int>(selectAffixIds);
			SetLevelAffixList(m_curLevelInfo.LevelType, m_curLevelInfo.ID, list);
		}
		m_curBuddhaType = _1;
		m_curLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		m_affixSelector = new BuddhaLevelAffixSelector(_1, BuddhaUIUtil.GetBuddhaInfo(_1));
		m_levelMaxScore = m_curLevelInfo.ScoreMax;
		if (m_levelMaxScore < 5)
		{
			Debug.Log($"buddha maxscore={m_levelMaxScore}, levelId={m_curLevelInfo.ID}, levelgroupId={m_curLevelInfo.Group}, levelType={m_curLevelInfo.LevelType}, buddId={m_curLevelInfo.BuddhaId}");
		}
		m_bgTopMinScore = GetBuddhaMaxScore();
		m_scrollMinSpeed = 4000f;
		m_scrollTime = 0.2f;
		int num = (lastSelectScore = int.MinValue);
		m_selectScore = num;
		GetLevelAffixList();
		m_scoreRewardConfig.Clear();
		foreach (int scoreRewardId in m_curLevelInfo.ScoreRewardIds)
		{
			ConfigDataBuddhaScoreRewardInfo configDataBuddhaScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaScoreRewardInfo(scoreRewardId);
			if (configDataBuddhaScoreRewardInfo != null)
			{
				m_scoreRewardConfig.set_Item(configDataBuddhaScoreRewardInfo.Score, configDataBuddhaScoreRewardInfo);
			}
		}
	}

	public void SetLevelAffixList(BuddhaLevelType _1, int _1, List<int> _1 = null)
	{
		GameFunctionType gameFunctionType = ((_1 == BuddhaLevelType.BuddhaLevelType_Daily) ? GameFunctionType.GameFunctionType_BuddhaDailyBattle : GameFunctionType.GameFunctionType_BuddhaChallengeBattle);
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024bZd(gameFunctionType, _1);
			if (_1 != null)
			{
				projectUPlayerContext.GamePlayer._0024AZd(gameFunctionType, _1, _1);
			}
		}
	}

	public void UpdateSelectAffix(int _1)
	{
		bool flag = m_affixSelector._0024VnB().Contains(_1);
		bool flag2 = m_affixSelector._0024wnB().Contains(_1);
		bool flag3 = m_curLevelInfo.OurAffixIds.Contains(_1);
		bool flag4 = m_curLevelInfo.EnemyAffixIds.Contains(_1);
		if (flag | flag2)
		{
			if (flag)
			{
				m_affixSelector._0024unB(_1);
			}
			if (flag2)
			{
				m_affixSelector._0024UnB(_1);
			}
			ResetSuffixSelectAffix(_1);
		}
		else
		{
			int _2 = 0;
			if (flag3)
			{
				m_affixSelector._0024tnB(_1, out _2);
			}
			if (flag4)
			{
				m_affixSelector._0024TnB(_1, out _2);
			}
		}
	}

	public void ResetSelectAffixs()
	{
		List<int> list = m_affixSelector._0024VnB();
		List<int> list2 = m_affixSelector._0024wnB();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			m_affixSelector._0024unB(list.get_Item(num));
		}
		for (int num2 = list2.Count - 1; num2 >= 0; num2--)
		{
			m_affixSelector._0024UnB(list2.get_Item(num2));
		}
	}

	public List<int> GetSelectOurAffixs()
	{
		return m_affixSelector._0024VnB();
	}

	public List<int> GetSelectEnemyAffixs()
	{
		return m_affixSelector._0024wnB();
	}

	public bool IsAffixCanSelect(int _1, out int _1)
	{
		bool flag = m_curLevelInfo.OurAffixIds.Contains(_1);
		return m_affixSelector._0024WnB(_1, flag, out _1);
	}

	public bool ExistMutexAffix(int _1)
	{
		return m_affixSelector._0024XnB(_1);
	}

	public bool IsAffixUnlockDepend(int _1)
	{
		return m_affixSelector._0024ynB(_1);
	}

	public void ResetMutexSelectAffix(int _1)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixMutexGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixMutexGroupInfo())
		{
			if (item.Value.MutexAffixIds.Contains(_1))
			{
				list.AddRange(item.Value.MutexAffixIds);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			bool flag = m_curLevelInfo.OurAffixIds.Contains(num);
			bool flag2 = m_curLevelInfo.EnemyAffixIds.Contains(num);
			if (flag)
			{
				m_affixSelector._0024unB(num);
			}
			else if (flag2)
			{
				m_affixSelector._0024UnB(num);
			}
		}
	}

	private void ResetSuffixSelectAffix(int _1)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixUnlockDependGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixUnlockDependGroupInfo())
		{
			if (item.Value.OwnedAffixIds.Contains(_1))
			{
				list.Add(item.Value.UnlockAffixId);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			bool flag = m_curLevelInfo.OurAffixIds.Contains(num);
			bool flag2 = m_curLevelInfo.EnemyAffixIds.Contains(num);
			if (flag)
			{
				m_affixSelector._0024unB(num);
			}
			else if (flag2)
			{
				m_affixSelector._0024UnB(num);
			}
		}
	}

	private void GetLevelAffixList()
	{
		GameFunctionType gameFunctionType = ((m_curLevelInfo.LevelType == BuddhaLevelType.BuddhaLevelType_Daily) ? GameFunctionType.GameFunctionType_BuddhaDailyBattle : GameFunctionType.GameFunctionType_BuddhaChallengeBattle);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int  = 0;
		projectUPlayerContext.GamePlayer._0024BZd(gameFunctionType, m_curLevelInfo.ID, out var _2);
		if (_2 == null)
		{
			return;
		}
		for (int i = 0; i < _2.Count; i++)
		{
			int num = _2.get_Item(i);
			if (m_curLevelInfo.OurAffixIds.Contains(num))
			{
				m_affixSelector._0024tnB(num, out );
			}
			else
			{
				m_affixSelector._0024TnB(num, out );
			}
		}
	}

	public int GetBuddhaMaxScore()
	{
		List<ConfigDataBuddhaAffixLevelInfo> groupLevels = BuddhaUIUtil.GetGroupLevels(BuddhaUIUtil.GetChallengeGroupId(m_curLevelInfo.BuddhaId));
		return Mathf.Max(((groupLevels != null && groupLevels.Count > 0) ? groupLevels.get_Item(groupLevels.Count - 1) : null)?.ScoreMax ?? 0, m_curLevelInfo.ScoreMax);
	}

	public void UpdateSelectAffixScore(int _1, bool _1)
	{
		lastSelectScore = m_selectScore;
		m_selectScore = _1;
		m_isInitLevelUpdateScore = _1;
	}
}
