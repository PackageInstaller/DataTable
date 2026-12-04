using System.Collections.Generic;
using System.Linq;
using System.Text;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class TrackingUtilsExtend
{
	public static string ProcessTrackingDataToString(this List<uint> datas)
	{
		string empty = string.Empty;
		if (datas == null || datas.Count == 0)
		{
			return empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		for (int i = 0; i < datas.Count; i++)
		{
			stringBuilder.Append(datas[i]);
			num++;
			if (num != datas.Count)
			{
				stringBuilder.Append(",");
			}
		}
		return stringBuilder.ToString();
	}

	public static float CalcAccurateOnlineSeconds(World world, PlayerPermanentStaticsDetail detail, uint playerEntityId)
	{
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		uint num = ((singletonComponent.RoundStartFrame != 0) ? singletonComponent.RoundStartFrame : ((uint)detail.JoinFrame));
		float num2 = (float)(world.CommandFrame - num) * world.CurrentFrameCommandFrameInterval;
		SingletonGameStatisticDataComponent singletonComponent2 = world.GetSingletonComponent<SingletonGameStatisticDataComponent>(createNew: false);
		if (singletonComponent2 != null && singletonComponent2.ServerEventDisconnects.TryGetValue(detail.PlayerId, out var value))
		{
			num2 -= (float)value.total_disconnect_duration_sec;
		}
		BotHostingComponent singletonComponent3 = world.GetSingletonComponent<BotHostingComponent>(createNew: false);
		if (singletonComponent3 != null)
		{
			Entity entity = world.GetEntity(playerEntityId);
			if (entity != null && singletonComponent3.GetTotalHostTime(entity, out var time))
			{
				num2 -= time;
			}
		}
		if (!(num2 < 0f))
		{
			return num2;
		}
		return 0f;
	}

	public static bool IsOnlineAtEnd(World world, uint playerEntityId)
	{
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		singletonComponent.GetConnectedPeerCompletedPeers();
		return world.GetSingletonComponent<GameStateComponent>().ConnectedPeerPlayerIDs?.Contains(playerEntityId) ?? false;
	}

	public static List<uint> GetEnemyGroupIds(World world, uint ownGroupId)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>(createNew: false);
		if (singletonComponent != null)
		{
			foreach (KeyValuePair<uint, PlayerPermanentStaticsDetail> item in singletonComponent.PlayerPermanentStaticsDetail)
			{
				uint groupId = item.Value.GroupId;
				if (groupId != 0 && groupId != ownGroupId)
				{
					hashSet.Add(groupId);
				}
			}
		}
		return hashSet.OrderBy((uint x) => x).ToList();
	}

	public static (int includeHost, int excludeHost) GetSettlementOnlineRealCounts(World world, uint groupId)
	{
		int num = 0;
		int num2 = 0;
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>(createNew: false);
		GameStaticsDetailComponent singletonComponent2 = world.GetSingletonComponent<GameStaticsDetailComponent>(createNew: false);
		SingletonPlayerStateComponent singletonComponent3 = world.GetSingletonComponent<SingletonPlayerStateComponent>(createNew: false);
		if (singletonComponent == null || singletonComponent2 == null || singletonComponent3 == null)
		{
			return (includeHost: 0, excludeHost: 0);
		}
		VersionList<uint> versionList = singletonComponent.ConnectedPeerPlayerIDs ?? new VersionList<uint>();
		VersionList<uint> versionList2 = singletonComponent.AllCacheConnectPeerPlayerIDs ?? new VersionList<uint>();
		for (int i = 0; i < versionList2.Count; i++)
		{
			uint playerEntityIdByPlayerId = PawnUtil.GetPlayerEntityIdByPlayerId(world, versionList.get_Item(i));
			PlayerPermanentStaticsDetail playerPermanentStaticsDetail = singletonComponent2.TryGetPlayerPermanentStaticsDetail(playerEntityIdByPlayerId);
			if (playerPermanentStaticsDetail != null && playerPermanentStaticsDetail.GroupId == groupId && versionList.Contains(versionList.get_Item(i)))
			{
				num++;
				num2++;
			}
		}
		foreach (uint connectedRealButAIPlayer in singletonComponent3._connectedRealButAIPlayers)
		{
			uint playerEntityIdByPlayerId2 = PawnUtil.GetPlayerEntityIdByPlayerId(world, connectedRealButAIPlayer);
			if (TeamUtils.GetTeamGroupId(world, playerEntityIdByPlayerId2) == groupId)
			{
				num2++;
			}
		}
		return (includeHost: num2, excludeHost: num);
	}

	public static (List<uint> connectedReal, List<uint> aiTakeover, List<uint> everDisconnected) GetCurrentStateSummary(World world)
	{
		SingletonPlayerStateComponent singletonComponent = world.GetSingletonComponent<SingletonPlayerStateComponent>(createNew: false);
		SingletonGameStatisticDataComponent singletonComponent2 = world.GetSingletonComponent<SingletonGameStatisticDataComponent>(createNew: false);
		List<uint> list = ((singletonComponent != null) ? singletonComponent._connectedRealPlayers.ToList() : new List<uint>());
		List<uint> item = ((singletonComponent != null) ? singletonComponent._connectedRealButAIPlayers.ToList() : new List<uint>());
		List<uint> list2 = new List<uint>();
		if (singletonComponent2 != null)
		{
			foreach (uint item2 in list)
			{
				if (singletonComponent2.ServerEventDisconnects.ContainsKey(item2))
				{
					list2.Add(item2);
				}
			}
		}
		return (connectedReal: list, aiTakeover: item, everDisconnected: list2);
	}
}
