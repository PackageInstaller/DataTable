using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public static class DataAnalysisExtensions
{
	public static void ClearCoinAndExpRecord(this GameStaticsDetailComponent comp)
	{
		comp.CoinScoreDataAnalysis?.Reset();
	}

	public static void AddCoinObtainRecord(this GameStaticsDetailComponent comp, World world, uint playId, EEnterBackPackWay channel, int coinNum)
	{
		if (coinNum > 0)
		{
			comp.CoinScoreDataAnalysis?.AddCoinObtainRecord(world, playId, channel, (uint)coinNum);
		}
	}

	public static string GetPlayerCoinObtainRecord(this GameStaticsDetailComponent comp, World world, uint playId)
	{
		return comp.CoinScoreDataAnalysis?.GetPlayerCoinObtainRecord(world, playId);
	}

	public static uint GetPlayerTotalCoinObtain(this GameStaticsDetailComponent comp, World world, uint playId)
	{
		if (comp.CoinScoreDataAnalysis == null)
		{
			return 0u;
		}
		return comp.CoinScoreDataAnalysis.GetPlayerTotalCoinObtain(world, playId);
	}

	public static string GetPlayerCoinObtainWayInfo(this GameStaticsDetailComponent comp, World world, uint playId)
	{
		return comp.CoinScoreDataAnalysis?.GetPlayerCoinObtainWayInfo(world, playId);
	}

	public static uint GetTeamCoinObtainTotal(this GameStaticsDetailComponent comp, World world, uint groupId)
	{
		if (comp.CoinScoreDataAnalysis == null)
		{
			return 0u;
		}
		return comp.CoinScoreDataAnalysis.GetTeamCoinObtainTotal(world, groupId);
	}

	public static void AddExpObtainRecord(this GameStaticsDetailComponent comp, World world, uint playId, EExpObtainChannel channel, int expNum)
	{
		if (expNum > 0)
		{
			comp.CoinScoreDataAnalysis?.AddExpObtainRecord(world, playId, channel, (uint)expNum);
		}
	}

	public static string GetTeamExpObtainRecord(this GameStaticsDetailComponent comp, World world, uint groupId)
	{
		return comp.CoinScoreDataAnalysis?.GetTeamExpObtainRecord(world, groupId);
	}

	public static string GetTeamExpObtainWayInfo(this GameStaticsDetailComponent comp, World world, uint groupId)
	{
		return comp.CoinScoreDataAnalysis?.GetTeamExpObtainWayInfo(world, groupId);
	}

	public static void ClearShotRecord(this GameStaticsDetailComponent comp)
	{
		if (comp == null || comp.RoleStatisDict == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, RoleStatisDetail> item in comp.RoleStatisDict)
		{
			if (item.Value != null && item.Value.StatisList != null)
			{
				if (item.Value.StatisList.Count > 45)
				{
					item.Value.StatisList[45] = 0;
				}
				if (item.Value.StatisList.Count > 46)
				{
					item.Value.StatisList[46] = 0;
				}
				if (item.Value.StatisList.Count > 48)
				{
					item.Value.StatisList[48] = 0;
				}
			}
		}
	}

	public static void ClearAmmoRecord(this GameStaticsDetailComponent comp)
	{
		if (comp == null || comp.RoleStatisDict == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, RoleStatisDetail> item in comp.RoleStatisDict)
		{
			if (item.Value != null && item.Value.RoleBulletDataCollection != null)
			{
				item.Value.RoleBulletDataCollection.Clear();
			}
		}
	}

	public static void ClearOccupyRecord(this GameStaticsDetailComponent comp)
	{
		comp.OccupyPlayerStaticsDetails.Clear();
		comp.OccupyTeamStaticsDetails.Clear();
		comp.occupyOverTotalTime = 0f;
		comp.occupyCompeteTotalTime = 0f;
		comp.occupyCompeteTotalCount = 0;
	}

	public static void ClearInteractRecord(this GameStaticsDetailComponent comp)
	{
		foreach (KeyValuePair<uint, PlayerPermanentStaticsDetail> item in comp.PlayerPermanentStaticsDetail)
		{
			foreach (uint roleEntityId in item.Value.RoleEntityIds)
			{
				comp.TryGetRoleStatisDetail(roleEntityId)?.InteractSuccessDic.Clear();
			}
		}
	}

	public static void ClearHurtCountRecord(this GameStaticsDetailComponent comp)
	{
		foreach (KeyValuePair<uint, AliveHurtCountInfo> item in comp.RoleHurtCountDict)
		{
			item.Deconstruct(out var _, out var value);
			value.OnReset();
		}
	}

	public static void ClearRoleStatisDetail_RoundSettle(this GameStaticsDetailComponent comp)
	{
		foreach (KeyValuePair<uint, RoleStatisDetail> item in comp.RoleStatisDict)
		{
			item.Deconstruct(out var _, out var value);
			value.RoundSettleReset();
		}
	}

	public static void ClearPlayerStatisDetail_RoundSettle(this GameStaticsDetailComponent comp, World world)
	{
		foreach (KeyValuePair<uint, PlayerStatisDetail> playerStatisDetail in comp.PlayerStatisDetails)
		{
			playerStatisDetail.Deconstruct(out var _, out var value);
			value.RoundSettleReset(world);
		}
	}
}
