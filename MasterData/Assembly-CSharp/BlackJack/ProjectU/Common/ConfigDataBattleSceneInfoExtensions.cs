using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ConfigDataBattleSceneInfoExtensions
{
	public static int _0024znA(this ConfigDataBattleSceneInfo p1, BattleTeamType p2)
	{
		return p1.AttackTeamFormationGrids.Count;
	}

	public static Dictionary<int, Grid2D> _0024ZnA(this ConfigDataBattleSceneInfo p1, BattleTeamType p2)
	{
		Dictionary<int, Grid2D> dictionary = null;
		new List<int>();
		foreach (BattleSceneActorSetupInfo item in p1.CharActorSetups.FindAll((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)p2))
		{
			if (item.TeamType == (int)p2 && (item.SetupFlags & 1) == 0 && (item.SetupFlags & 4) != 0)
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

	public static IEnumerable<int> _0024aNA(this ConfigDataBattleSceneInfo p1, BattleTeamType p2)
	{
		List<int> list = new List<int>();
		foreach (BattleSceneActorSetupInfo item in p1.CharActorSetups.FindAll((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)p2))
		{
			if (item.TeamType == (int)p2 && (item.SetupFlags & 1) == 0)
			{
				list.Add(item.CharacterId);
			}
		}
		return list;
	}

	public static bool _0024ANA(this ConfigDataBattleSceneInfo p1, int p2)
	{
		if (p2 == 0)
		{
			return false;
		}
		return p1.CharActorSetups.Exists((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.ActorId == p2 && (battleSceneActorSetupInfo.SetupFlags & 1) != 0);
	}

	public static int _0024bNA(this ConfigDataBattleSceneInfo p1, BattleTeamType p2, int p3)
	{
		return p1.CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.TeamType == (int)p2 && battleSceneActorSetupInfo.CharacterId == p3)?.ActorId ?? 0;
	}

	public static Grid2D _0024BNA(this ConfigDataBattleSceneInfo p1, Grid2D p2)
	{
		foreach (ConfActorPose attackTeamFormationGrid in p1.AttackTeamFormationGrids)
		{
			if (attackTeamFormationGrid.X == p2.m_x && attackTeamFormationGrid.Y == p2.m_y)
			{
				return new Grid2D(attackTeamFormationGrid.DirX, attackTeamFormationGrid.DirY);
			}
		}
		foreach (ConfActorPose defendTeamFormationGrid in p1.DefendTeamFormationGrids)
		{
			if (defendTeamFormationGrid.X == p2.m_x && defendTeamFormationGrid.Y == p2.m_y)
			{
				return new Grid2D(defendTeamFormationGrid.DirX, defendTeamFormationGrid.DirY);
			}
		}
		return default;
	}
}
