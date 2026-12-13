using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ConfigDataBattleSceneInfoExtensions
{
	public static int _0024jnA(this ConfigDataBattleSceneInfo _1, BattleTeamType _1)
	{
		return _1.AttackTeamFormationGrids.Count;
	}

	public static Dictionary<int, Grid2D> _0024JnA(this ConfigDataBattleSceneInfo _1, BattleTeamType _1)
	{
		Dictionary<int, Grid2D> dictionary = null;
		new List<int>();
		foreach (BattleSceneActorSetupInfo item in _1.CharActorSetups.FindAll((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)_1))
		{
			if (item.TeamType == (int)_1 && (item.SetupFlags & 1) == 0 && (item.SetupFlags & 4) != 0)
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<int, Grid2D>();
				}
				dictionary.Add(item.CharacterId, new Grid2D(item.X, item.Y));
			}
		}
		return dictionary;
	}

	public static IEnumerable<int> _0024knA(this ConfigDataBattleSceneInfo _1, BattleTeamType _1)
	{
		List<int> list = new List<int>();
		foreach (BattleSceneActorSetupInfo item in _1.CharActorSetups.FindAll((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)_1))
		{
			if (item.TeamType == (int)_1 && (item.SetupFlags & 1) == 0)
			{
				list.Add(item.CharacterId);
			}
		}
		return list;
	}

	public static bool _0024KnA(this ConfigDataBattleSceneInfo _1, int _1)
	{
		if (_1 == 0)
		{
			return false;
		}
		return _1.CharActorSetups.Exists((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.ActorId == _1 && (battleSceneActorSetupInfo.SetupFlags & 1) != 0);
	}

	public static int _0024lnA(this ConfigDataBattleSceneInfo _1, BattleTeamType _1, int _1)
	{
		return _1.CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)_1 && battleSceneActorSetupInfo.CharacterId == _1)?.ActorId ?? 0;
	}

	public static Grid2D _0024LnA(this ConfigDataBattleSceneInfo _1, Grid2D _1)
	{
		foreach (ConfActorPose attackTeamFormationGrid in _1.AttackTeamFormationGrids)
		{
			if (attackTeamFormationGrid.X == _1.m_x && attackTeamFormationGrid.Y == _1.m_y)
			{
				return new Grid2D(attackTeamFormationGrid.DirX, attackTeamFormationGrid.DirY);
			}
		}
		foreach (ConfActorPose defendTeamFormationGrid in _1.DefendTeamFormationGrids)
		{
			if (defendTeamFormationGrid.X == _1.m_x && defendTeamFormationGrid.Y == _1.m_y)
			{
				return new Grid2D(defendTeamFormationGrid.DirX, defendTeamFormationGrid.DirY);
			}
		}
		return default;
	}
}
