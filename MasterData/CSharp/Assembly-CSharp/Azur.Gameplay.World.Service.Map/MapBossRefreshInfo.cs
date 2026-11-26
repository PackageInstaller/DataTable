using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service.Map;

public sealed class MapBossRefreshInfo
{
	private struct CachedRefreshInfo
	{
		public uint refreshCount;

		public ulong lastRefreshTime;
	}

	private const string RespawnLimitConfigKey = "BOSS_RESPAWN_LIMIT";

	public const int RefreshLimitTypeEnabled = 1;

	private readonly Dictionary<long, CachedRefreshInfo> m_refreshInfos = new Dictionary<long, CachedRefreshInfo>();

	private static Dictionary<long, int> s_bossEnemyPackIds;

	public void Clear()
	{
		m_refreshInfos.Clear();
	}

	public void Sync(IList<BossRefreshInfo> infos, int mapId)
	{
		if (infos == null)
		{
			return;
		}
		foreach (BossRefreshInfo info in infos)
		{
			if (info != null && info.bossId != 0)
			{
				CachedRefreshInfo value = new CachedRefreshInfo
				{
					refreshCount = info.refreshCount,
					lastRefreshTime = info.lastRefreshTime
				};
				m_refreshInfos.set_Item(MakeKey(mapId, info.bossId), value);
			}
		}
	}

	public bool HasRefreshData(int mapId, uint bossId)
	{
		if (m_refreshInfos.TryGetValue(MakeKey(mapId, bossId), out var value))
		{
			return IsTodayRefresh(value);
		}
		return false;
	}

	public uint GetRefreshCount(int mapId, uint bossId)
	{
		if (!m_refreshInfos.TryGetValue(MakeKey(mapId, bossId), out var value) || !IsTodayRefresh(value))
		{
			return 0u;
		}
		return value.refreshCount;
	}

	public bool TryGetRefreshCount(int mapId, uint bossId, out uint refreshCount)
	{
		if (!m_refreshInfos.TryGetValue(MakeKey(mapId, bossId), out var value) || !IsTodayRefresh(value))
		{
			refreshCount = 0u;
			return false;
		}
		refreshCount = value.refreshCount;
		return true;
	}

	private static long MakeKey(int mapId, uint bossId)
	{
		return ((long)mapId << 32) | bossId;
	}

	private static bool IsTodayRefresh(CachedRefreshInfo info)
	{
		if (info.lastRefreshTime == 0L)
		{
			return false;
		}
		return TimeUtility.IsSameBusinessDay(TimeUtility.TimestampToDateTime(info.lastRefreshTime), TimeUtility.TimestampToDateTime(TimeUtility.NowServer));
	}

	public static int GetRespawnLimitCount()
	{
		return TDGameTable.GetData("BOSS_RESPAWN_LIMIT").intVal;
	}

	public static string FormatLimitText(uint refreshCount)
	{
		int respawnLimitCount = GetRespawnLimitCount();
		int num = respawnLimitCount - (int)refreshCount;
		return $"{num}/{respawnLimitCount}";
	}

	public static int GetEnemyIdByEnemyPackId(int enemyPackId)
	{
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyPackId);
		if (data.id == 0)
		{
			return 0;
		}
		return data.enemyId;
	}

	public static bool ShouldApplyRefreshLimit(int enemyPackId)
	{
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyPackId);
		if (data.id == 0)
		{
			return false;
		}
		return data.refreshLimitType == 1;
	}

	public static bool IsRefreshCountExhausted(int mapId, int enemyPackId)
	{
		if (!ShouldApplyRefreshLimit(enemyPackId))
		{
			return false;
		}
		int enemyIdByEnemyPackId = GetEnemyIdByEnemyPackId(enemyPackId);
		return AzurWorld.service.map.GetBossRefreshCount(mapId, (uint)enemyIdByEnemyPackId) >= GetRespawnLimitCount();
	}

	public static bool ShouldHoldInactiveForDailyRefresh(int mapId, int worldMapId)
	{
		if (TryGetBossEnemyPackId(mapId, worldMapId, out var enemyPackId))
		{
			return IsRefreshCountExhausted(mapId, enemyPackId);
		}
		return false;
	}

	private static bool TryGetBossEnemyPackId(int mapId, int worldMapId, out int enemyPackId)
	{
		enemyPackId = 0;
		if (mapId <= 0 || worldMapId <= 0)
		{
			return false;
		}
		EnsureBossEnemyPackCache();
		if (s_bossEnemyPackIds.TryGetValue(MakeKey(mapId, (uint)worldMapId), out enemyPackId))
		{
			return enemyPackId > 0;
		}
		return false;
	}

	private static void EnsureBossEnemyPackCache()
	{
		if (s_bossEnemyPackIds != null)
		{
			return;
		}
		s_bossEnemyPackIds = new Dictionary<long, int>();
		foreach (KeyValuePair<int, TDWorldFilterMark> item in TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance())
		{
			TDWorldFilterMark value = item.Value;
			if (value.worldId > 0 && value.worldmapId > 0 && value.param > 0 && (value.markType == 11 || value.markType == 96 || value.markType == 15))
			{
				s_bossEnemyPackIds.set_Item(MakeKey(value.worldId, (uint)value.worldmapId), value.param);
			}
		}
	}
}
