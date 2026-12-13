using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class MoziRoadScoreHelper
{
	private static Dictionary<MoziRoadScoreType, MoziRoadScoreBase> m_scoreGetterDic;

	private static int[] m_params = new int[1];

	private static ProjectUPlayerContext playerCtx => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static int GetMaxScore(int _1, int _1, int _1)
	{
		int num = 0;
		ConfigDataMoziBossInfo configDataMoziBossInfo = null;
		if (_1 == 0)
		{
			if (_1 == 0)
			{
				return 0;
			}
			foreach (ConfigDataMoziBossInfo value in ConfigDataLoader.Instance.GetAllConfigDataMoziBossInfo().Values)
			{
				if (value.ContentId == _1 && value.Core == _1)
				{
					configDataMoziBossInfo = value;
					break;
				}
			}
		}
		else
		{
			configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
			if (configDataMoziBossInfo != null)
			{
				if (configDataMoziBossInfo.Unit1 > 0)
				{
					num++;
				}
				if (configDataMoziBossInfo.Unit2 > 0)
				{
					num++;
				}
				if (configDataMoziBossInfo.Unit3 > 0)
				{
					num++;
				}
			}
		}
		if (configDataMoziBossInfo == null)
		{
			return 0;
		}
		ConfigDataMoziBossScore configDataMoziBossScore = ConfigDataLoader.Instance.GetConfigDataMoziBossScore(configDataMoziBossInfo.ScoreGroupID);
		if (configDataMoziBossScore == null)
		{
			return 0;
		}
		int num2 = 0;
		num2 += configDataMoziBossScore.KillScore;
		if (configDataMoziBossScore.TurnScore.Count > 0)
		{
			num2 += configDataMoziBossScore.TurnScore.get_Item(0).Score;
		}
		if (configDataMoziBossScore.SurvivalCountScore.Count > 0)
		{
			num2 += configDataMoziBossScore.SurvivalCountScore.get_Item(configDataMoziBossScore.SurvivalCountScore.Count - 1).Score;
		}
		for (int num3 = configDataMoziBossScore.SkillCountScore.Count - 1; num3 >= 0; num3--)
		{
			if (num >= configDataMoziBossScore.SkillCountScore.get_Item(num3).SkillCount)
			{
				num2 += configDataMoziBossScore.SkillCountScore.get_Item(num3).Score;
				break;
			}
		}
		return num2;
	}

	public static int GetTotalScore(int _1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		if (configDataMoziBossInfo == null)
		{
			return 0;
		}
		ConfigDataMoziBossScore configDataMoziBossScore = ConfigDataLoader.Instance.GetConfigDataMoziBossScore(configDataMoziBossInfo.ScoreGroupID);
		if (configDataMoziBossScore == null)
		{
			return 0;
		}
		InitScoreGetterDic();
		int num = 0;
		foreach (MoziRoadScoreBase value in m_scoreGetterDic.Values)
		{
			num += value.GetScore(configDataMoziBossScore, GetParam(_1, value.scoreType));
		}
		return num;
	}

	public static int GetScore(int _1, MoziRoadScoreType _1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		if (configDataMoziBossInfo == null)
		{
			return 0;
		}
		ConfigDataMoziBossScore configDataMoziBossScore = ConfigDataLoader.Instance.GetConfigDataMoziBossScore(configDataMoziBossInfo.ScoreGroupID);
		if (configDataMoziBossScore == null)
		{
			return 0;
		}
		InitScoreGetterDic();
		if (m_scoreGetterDic.TryGetValue(_1, out var value))
		{
			return value.GetScore(configDataMoziBossScore, GetParam(_1, value.scoreType));
		}
		return 0;
	}

	private static int[] GetParam(int _1, MoziRoadScoreType _1)
	{
		for (int i = 0; i < m_params.Length; i++)
		{
			m_params[i] = 0;
		}
		switch (_1)
		{
		case MoziRoadScoreType.Kill:
			m_params[0] = 1;
			break;
		case MoziRoadScoreType.SkillCount:
		{
			ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
			if (configDataMoziBossInfo != null)
			{
				int num = 0;
				if (configDataMoziBossInfo.Unit1 > 0)
				{
					num++;
				}
				if (configDataMoziBossInfo.Unit2 > 0)
				{
					num++;
				}
				if (configDataMoziBossInfo.Unit3 > 0)
				{
					num++;
				}
				m_params[0] = num;
			}
			break;
		}
		case MoziRoadScoreType.Turn:
			if (Singleton<BattleManager>.HasInstance)
			{
				m_params[0] = Singleton<BattleManager>.Instance.mainBattle._0024gUC() + 1;
			}
			break;
		case MoziRoadScoreType.SurvivalCount:
			if (Singleton<BattleManager>.HasInstance)
			{
				BattleTeamBase hostTeam = TeamUtility.GetHostTeam();
				if (hostTeam != null)
				{
					m_params[0] = Singleton<BattleManager>.Instance.mainBattle._0024lqC(hostTeam._0024rHA());
				}
			}
			break;
		}
		return m_params;
	}

	private static void InitScoreGetterDic()
	{
		if (m_scoreGetterDic != null)
		{
			return;
		}
		List<MoziRoadScoreBase> list = new List<MoziRoadScoreBase>
		{
			new MoziRoadScoreSkill(),
			new MoziRoadScoreTurn(),
			new MoziRoadScoreSkillCount(),
			new MoziRoadScoreSurvivalCount()
		};
		m_scoreGetterDic = new Dictionary<MoziRoadScoreType, MoziRoadScoreBase>();
		foreach (MoziRoadScoreBase item in list)
		{
			m_scoreGetterDic.Add(item.scoreType, item);
		}
	}
}
