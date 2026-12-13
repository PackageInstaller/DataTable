using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameContext
{
	public TearlessGateGameInfo m_gateGameInfo;

	public TearlessGateLevelInfo m_levelInfo;

	public TearlessGateGridInfo[,] m_gridInfo = EnumerableEmptyRefs.EmptyTearlessGateGridInfos;

	public FlopGameState m_flopGameState;

	public bool m_flopGameSkip;

	public ConfigDataTearlessGateLevelInfo ConfTearlessGateLevelInfo
	{
		get
		{
			if (m_levelInfo == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelInfo(m_levelInfo.LevelConfId);
		}
	}

	public ConfigDataTearlessGateGameInfo ConfTearlessGateGameInfo
	{
		get
		{
			if (m_gateGameInfo == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(m_gateGameInfo.GameConfId);
		}
	}

	public ConfigDataTearlessGateLevelGenInfo ConfTearlessGateLevelGenInfo => ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelGenInfo(m_levelInfo.GenConfId);

	public FlopGameContext()
	{
		m_flopGameState = FlopGameState.Start;
		UpdateData();
	}

	public void Clear()
	{
		m_gateGameInfo = null;
		m_levelInfo = null;
		m_levelInfo = null;
	}

	public void UpdateData()
	{
		m_gateGameInfo = GameStaticVar.gamePlayer._0024pCD();
		m_levelInfo = GameStaticVar.gamePlayer._0024PCD();
		m_gridInfo = GameStaticVar.gamePlayer._0024qCD();
		m_flopGameSkip = LocalUserConfig.Instance.Data.m_flopSkipDialgue;
	}

	public bool IsNor()
	{
		return m_gateGameInfo.GameConfId == 1;
	}

	public TearlessGateGridInfo GetBossGridInfo()
	{
		TearlessGateGridInfo[,] gridInfo = m_gridInfo;
		foreach (TearlessGateGridInfo tearlessGateGridInfo in gridInfo)
		{
			if (tearlessGateGridInfo is TearlessGateBattleGridInfo)
			{
				ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(tearlessGateGridInfo.EventId);
				if (ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(configDataTearlessGateEventInfo.Param1).MonsterType == TearlessGateMonsterType.TearlessGateMonsterType_Boss)
				{
					return tearlessGateGridInfo;
				}
			}
		}
		return null;
	}

	public TearlessGateGridInfo GetGridInfo(Grid2D _1)
	{
		TearlessGateGridInfo[,] gridInfo = m_gridInfo;
		foreach (TearlessGateGridInfo tearlessGateGridInfo in gridInfo)
		{
			if (Grid2D._0024bfb(tearlessGateGridInfo.Pos, _1))
			{
				return tearlessGateGridInfo;
			}
		}
		return null;
	}

	public TearlessGateMonsterType GetMonsterType(Grid2D _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = null;
		TearlessGateGridInfo[,] gridInfo = m_gridInfo;
		int upperBound = gridInfo.GetUpperBound(0);
		int upperBound2 = gridInfo.GetUpperBound(1);
		for (int i = gridInfo.GetLowerBound(0); i <= upperBound; i++)
		{
			int num = gridInfo.GetLowerBound(1);
			TearlessGateGridInfo tearlessGateGridInfo2;
			while (num <= upperBound2)
			{
				tearlessGateGridInfo2 = gridInfo[i, num];
				if (!Grid2D._0024bfb(tearlessGateGridInfo2.Pos, _1))
				{
					num++;
					continue;
				}
				goto IL_004b;
			}
			continue;
			IL_004b:
			tearlessGateGridInfo = tearlessGateGridInfo2;
			break;
		}
		if (tearlessGateGridInfo == null)
		{
			return TearlessGateMonsterType.TearlessGateMonsterType_Invalid;
		}
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(tearlessGateGridInfo.EventId);
		if (configDataTearlessGateEventInfo == null)
		{
			return TearlessGateMonsterType.TearlessGateMonsterType_Invalid;
		}
		if (tearlessGateGridInfo is TearlessGateBattleGridInfo)
		{
			return ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(configDataTearlessGateEventInfo.Param1).MonsterType;
		}
		return TearlessGateMonsterType.TearlessGateMonsterType_Invalid;
	}

	public TearlessGateGridInfo GetDoorGrid()
	{
		TearlessGateGridInfo[,] gridInfo = m_gridInfo;
		foreach (TearlessGateGridInfo tearlessGateGridInfo in gridInfo)
		{
			if (tearlessGateGridInfo.GridType == TearlessGateGridType.Destination)
			{
				return tearlessGateGridInfo;
			}
		}
		return null;
	}

	public bool HasDropEvent()
	{
		TearlessGateGridInfo[,] gridInfo = m_gridInfo;
		foreach (TearlessGateGridInfo tearlessGateGridInfo in gridInfo)
		{
			if (tearlessGateGridInfo.GridType == TearlessGateGridType.Drop && tearlessGateGridInfo.GridState == TearlessGateGridState.Reveal && tearlessGateGridInfo.EventId > 0)
			{
				return true;
			}
		}
		return false;
	}
}
