using System.Collections.Generic;
using Darkov.Common;
using Darkov.Runtime;
using UnityEngine;

public class OFCLPLNCHCJ
{
	private List<uint> PENJFGCLAHO(List<uint> IMJEPJKHLDA)
	{
		List<uint> list = new List<uint>();
		if (IMJEPJKHLDA == null)
		{
			return list;
		}
		for (int i = 0; i < IMJEPJKHLDA.Count; i++)
		{
			list.Add(IMJEPJKHLDA.get_Item(i));
		}
		return list;
	}

	private Dictionary<uint, DarkovMonsterPatrolPathConfig> MBMNOEBKPIL(List<DarkovMonsterPatrolPathConfig> DPNDBEBCAGB)
	{
		Dictionary<uint, DarkovMonsterPatrolPathConfig> dictionary = new Dictionary<uint, DarkovMonsterPatrolPathConfig>();
		if (DPNDBEBCAGB == null)
		{
			return dictionary;
		}
		for (int i = 0; i < DPNDBEBCAGB.Count; i++)
		{
			DarkovMonsterPatrolPathConfig darkovMonsterPatrolPathConfig = DPNDBEBCAGB.get_Item(i);
			if (darkovMonsterPatrolPathConfig != null && darkovMonsterPatrolPathConfig.patrolPathId != 0)
			{
				if (dictionary.ContainsKey(darkovMonsterPatrolPathConfig.patrolPathId))
				{
					Debug.LogWarning($"[MonsterSpawn] Duplicate patrolPathId={darkovMonsterPatrolPathConfig.patrolPathId}. Later one ignored.");
				}
				else
				{
					dictionary.Add(darkovMonsterPatrolPathConfig.patrolPathId, darkovMonsterPatrolPathConfig);
				}
			}
		}
		return dictionary;
	}

	private void BKBBLCCCIHB(DarkovMonsterSpawnConfig DLKEFPABDBG, Dictionary<uint, DarkovMonsterPatrolPathConfig> PBDDACFDCBE, List<DarkovMonsterSpawnResult> JNPKKNPHAOK)
	{
		if (DLKEFPABDBG.spawnGroups == null || DLKEFPABDBG.spawnGroups.Count == 0)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow))
			{
				Debug.Log("[MonsterSpawn] No spawn groups configured.");
			}
			return;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int i = 0; i < DLKEFPABDBG.spawnGroups.Count; i++)
		{
			DarkovMonsterSpawnGroupConfig darkovMonsterSpawnGroupConfig = DLKEFPABDBG.spawnGroups.get_Item(i);
			if (darkovMonsterSpawnGroupConfig == null)
			{
				continue;
			}
			if (darkovMonsterSpawnGroupConfig.spawnPoints == null || darkovMonsterSpawnGroupConfig.spawnPoints.Count == 0)
			{
				Debug.LogWarning($"[MonsterSpawn] SpawnGroup {darkovMonsterSpawnGroupConfig.spawnGroupId} has no spawn points.");
				continue;
			}
			for (int j = 0; j < darkovMonsterSpawnGroupConfig.spawnPoints.Count; j++)
			{
				DarkovMonsterSpawnPointConfig darkovMonsterSpawnPointConfig = darkovMonsterSpawnGroupConfig.spawnPoints.get_Item(j);
				if (darkovMonsterSpawnPointConfig == null)
				{
					continue;
				}
				if (darkovMonsterSpawnPointConfig.spawnPointId == 0)
				{
					Debug.LogWarning($"[MonsterSpawn] SpawnGroup {darkovMonsterSpawnGroupConfig.spawnGroupId} has spawn point with invalid id 0.");
					continue;
				}
				if (hashSet.Contains(darkovMonsterSpawnPointConfig.spawnPointId))
				{
					Debug.LogWarning($"[MonsterSpawn] Duplicate spawnPointId={darkovMonsterSpawnPointConfig.spawnPointId}. Later one ignored.");
					continue;
				}
				hashSet.Add(darkovMonsterSpawnPointConfig.spawnPointId);
				if (darkovMonsterSpawnPointConfig.monsterTemplateId != 0)
				{
					DarkovMonsterSpawnResult darkovMonsterSpawnResult = DCFJCDMLALM(darkovMonsterSpawnGroupConfig, darkovMonsterSpawnPointConfig, PBDDACFDCBE);
					if (darkovMonsterSpawnResult != null)
					{
						JNPKKNPHAOK.Add(darkovMonsterSpawnResult);
					}
				}
			}
		}
	}

	private string NEAGMDMJOAJ(DarkovLevelConfigPartSO BHKDNMIMMFI)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/<< 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ + /*Error near IL_000c: Stack underflow*/== 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0015: Stack underflow*/ <= (int)checked((sbyte)(long)/*Error near IL_0012: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0015: starg 147 (out-of-bounds)*/;
			if (/*Error near IL_0019: Stack underflow*/ <= /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0019: Invalid branch target*/;
		}
		if (/*Error near IL_0029: Stack underflow*/ < /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void FMHGOLNAEIJ(DarkovMonsterSpawnConfig DLKEFPABDBG, List<DarkovMonsterSpawnResult> JNPKKNPHAOK)
	{
		if (DLKEFPABDBG.spawnGroups == null || DLKEFPABDBG.spawnGroups.Count == 0)
		{
			return;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int i = 0; i < DLKEFPABDBG.spawnGroups.Count; i++)
		{
			DarkovMonsterSpawnGroupConfig darkovMonsterSpawnGroupConfig = DLKEFPABDBG.spawnGroups.get_Item(i);
			if (darkovMonsterSpawnGroupConfig == null)
			{
				continue;
			}
			if (darkovMonsterSpawnGroupConfig.spawnGroupId != 0)
			{
				if (hashSet.Contains(darkovMonsterSpawnGroupConfig.spawnGroupId))
				{
					Debug.LogWarning($"[MonsterSpawn] Duplicate spawnGroupId={darkovMonsterSpawnGroupConfig.spawnGroupId}. Later one ignored for rule checking.");
					continue;
				}
				hashSet.Add(darkovMonsterSpawnGroupConfig.spawnGroupId);
			}
			bool flag = FFOHAEANADB(darkovMonsterSpawnGroupConfig.enemyGroupIds);
			bool flag2 = FFOHAEANADB(darkovMonsterSpawnGroupConfig.difficultyTags) || FFOHAEANADB(darkovMonsterSpawnGroupConfig.factionTags) || FFOHAEANADB(darkovMonsterSpawnGroupConfig.typeTags);
			if (!flag && !flag2)
			{
				Debug.LogWarning($"[MonsterSpawn] SpawnGroup {darkovMonsterSpawnGroupConfig.spawnGroupId} has no tag rule and no enemy group rule.");
			}
		}
	}

	public OFCLPLNCHCJ()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private DarkovMonsterPatrolPathConfig PKLOJIFNOMP(uint DIGLACFGHBI, Dictionary<uint, DarkovMonsterPatrolPathConfig> PBDDACFDCBE)
	{
		if (DIGLACFGHBI == 0)
		{
			return null;
		}
		if (PBDDACFDCBE == null)
		{
			return null;
		}
		if (!PBDDACFDCBE.ContainsKey(DIGLACFGHBI))
		{
			Debug.LogWarning($"[MonsterSpawn] PatrolPath {DIGLACFGHBI} not found.");
			return null;
		}
		DarkovMonsterPatrolPathConfig darkovMonsterPatrolPathConfig = PBDDACFDCBE.get_Item(DIGLACFGHBI);
		if (darkovMonsterPatrolPathConfig == null)
		{
			return null;
		}
		if (darkovMonsterPatrolPathConfig.wayPoints == null || darkovMonsterPatrolPathConfig.wayPoints.Count == 0)
		{
			Debug.LogWarning($"[MonsterSpawn] PatrolPath {DIGLACFGHBI} has no way points.");
			return null;
		}
		return darkovMonsterPatrolPathConfig;
	}

	private DarkovMonsterSpawnResult DCFJCDMLALM(DarkovMonsterSpawnGroupConfig AJOBCLPJCIN, DarkovMonsterSpawnPointConfig BDMIAGNIOPG, Dictionary<uint, DarkovMonsterPatrolPathConfig> PBDDACFDCBE)
	{
		if (AJOBCLPJCIN == null || BDMIAGNIOPG == null)
		{
			return null;
		}
		if (BDMIAGNIOPG.monsterTemplateId == 0)
		{
			return null;
		}
		return new DarkovMonsterSpawnResult
		{
			monsterId = BDMIAGNIOPG.spawnPointId,
			monsterCfgId = BDMIAGNIOPG.monsterTemplateId,
			spawnGroupId = AJOBCLPJCIN.spawnGroupId,
			spawnGroupName = AJOBCLPJCIN.groupName,
			refreshWeight = ((AJOBCLPJCIN.refreshWeight == 0) ? 1u : AJOBCLPJCIN.refreshWeight),
			team = AJOBCLPJCIN.team,
			difficultyTags = PENJFGCLAHO(AJOBCLPJCIN.difficultyTags),
			factionTags = PENJFGCLAHO(AJOBCLPJCIN.factionTags),
			typeTags = PENJFGCLAHO(AJOBCLPJCIN.typeTags),
			enemyGroupIds = PENJFGCLAHO(AJOBCLPJCIN.enemyGroupIds),
			spawnPointId = BDMIAGNIOPG.spawnPointId,
			spawnPosition = BDMIAGNIOPG.position,
			rotationY = BDMIAGNIOPG.rotationY,
			fromFixedMonsterTemplate = true,
			leader = BDMIAGNIOPG.leader,
			enablePatrolPath = BDMIAGNIOPG.enablePatrolPath,
			patrolPathId = BDMIAGNIOPG.patrolPathId,
			patrolMode = BDMIAGNIOPG.patrolMode,
			patrol = FPMLEIEPCLL(BDMIAGNIOPG, PBDDACFDCBE)
		};
	}

	private DarkovMonsterPatrolRuntimeData FPMLEIEPCLL(DarkovMonsterSpawnPointConfig BDMIAGNIOPG, Dictionary<uint, DarkovMonsterPatrolPathConfig> PBDDACFDCBE)
	{
		if (BDMIAGNIOPG == null)
		{
			return null;
		}
		if (!BDMIAGNIOPG.enablePatrolPath)
		{
			return null;
		}
		if (BDMIAGNIOPG.patrolPathId == 0)
		{
			return null;
		}
		DarkovMonsterPatrolPathConfig darkovMonsterPatrolPathConfig = PKLOJIFNOMP(BDMIAGNIOPG.patrolPathId, PBDDACFDCBE);
		if (darkovMonsterPatrolPathConfig == null)
		{
			return null;
		}
		return JHNJKLKIEFP(BDMIAGNIOPG, darkovMonsterPatrolPathConfig);
	}

	private void ABGFLDOLJBO(DarkovMonsterSpawnConfig IEELGIJIDAL, DarkovLevelConfigPartSO BHKDNMIMMFI)
	{
		if (IEELGIJIDAL == null || BHKDNMIMMFI == null)
		{
			return;
		}
		DarkovMonsterSpawnConfig monsterSpawn = BHKDNMIMMFI.monsterSpawn;
		if (monsterSpawn == null)
		{
			return;
		}
		if (monsterSpawn.spawnGroups != null)
		{
			for (int i = 0; i < monsterSpawn.spawnGroups.Count; i++)
			{
				if (monsterSpawn.spawnGroups.get_Item(i) != null)
				{
					IEELGIJIDAL.spawnGroups.Add(monsterSpawn.spawnGroups.get_Item(i));
				}
			}
		}
		if (monsterSpawn.spawnGroupBatches != null)
		{
			for (int j = 0; j < monsterSpawn.spawnGroupBatches.Count; j++)
			{
				if (monsterSpawn.spawnGroupBatches.get_Item(j) != null)
				{
					IEELGIJIDAL.spawnGroupBatches.Add(monsterSpawn.spawnGroupBatches.get_Item(j));
				}
			}
		}
		if (monsterSpawn.patrolPaths == null)
		{
			return;
		}
		for (int k = 0; k < monsterSpawn.patrolPaths.Count; k++)
		{
			if (monsterSpawn.patrolPaths.get_Item(k) != null)
			{
				IEELGIJIDAL.patrolPaths.Add(monsterSpawn.patrolPaths.get_Item(k));
			}
		}
	}

	private List<DarkovLevelConfigPartSO> FPBGAAEPLEI(DarkovLevelConfigSO PKPGCBOJMMO)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	private List<DarkovMonsterSpawnResult> LDFKJDNCGOK(DarkovMonsterSpawnConfig DLKEFPABDBG)
	{
		List<DarkovMonsterSpawnResult> list = new List<DarkovMonsterSpawnResult>();
		if (DLKEFPABDBG == null)
		{
			Debug.LogWarning("[MonsterSpawn] MonsterSpawnConfig is null.");
			return list;
		}
		Dictionary<uint, DarkovMonsterPatrolPathConfig> pBDDACFDCBE = MBMNOEBKPIL(DLKEFPABDBG.patrolPaths);
		BKBBLCCCIHB(DLKEFPABDBG, pBDDACFDCBE, list);
		FMHGOLNAEIJ(DLKEFPABDBG, list);
		return list;
	}

	public List<DarkovMonsterSpawnResult> LDFKJDNCGOK(DarkovLevelConfigSO PKPGCBOJMMO)
	{
		List<DarkovMonsterSpawnResult> result = new List<DarkovMonsterSpawnResult>();
		if (PKPGCBOJMMO == null)
		{
			Debug.LogWarning("[MonsterSpawn] LevelConfig is null.");
			return result;
		}
		DarkovMonsterSpawnConfig dLKEFPABDBG = FDILEHLBNDO(PKPGCBOJMMO);
		return LDFKJDNCGOK(dLKEFPABDBG);
	}

	private bool FFOHAEANADB(List<uint> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ == null || JPFCMHEDDEJ.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			if (JPFCMHEDDEJ.get_Item(i) != 0)
			{
				return true;
			}
		}
		return false;
	}

	private DarkovMonsterPatrolRuntimeData JHNJKLKIEFP(DarkovMonsterSpawnPointConfig BDMIAGNIOPG, DarkovMonsterPatrolPathConfig LJOKKHADJFE)
	{
		if (BDMIAGNIOPG == null || LJOKKHADJFE == null || LJOKKHADJFE.wayPoints == null || LJOKKHADJFE.wayPoints.Count == 0)
		{
			return null;
		}
		DarkovMonsterPatrolRuntimeData darkovMonsterPatrolRuntimeData = new DarkovMonsterPatrolRuntimeData();
		darkovMonsterPatrolRuntimeData.enablePatrol = true;
		darkovMonsterPatrolRuntimeData.patrolPathId = LJOKKHADJFE.patrolPathId;
		darkovMonsterPatrolRuntimeData.patrolMode = BDMIAGNIOPG.patrolMode;
		for (int i = 0; i < LJOKKHADJFE.wayPoints.Count; i++)
		{
			darkovMonsterPatrolRuntimeData.wayPoints.Add(LJOKKHADJFE.wayPoints.get_Item(i));
		}
		return darkovMonsterPatrolRuntimeData;
	}

	private DarkovMonsterSpawnConfig FDILEHLBNDO(DarkovLevelConfigSO PKPGCBOJMMO)
	{
		if (PKPGCBOJMMO == null)
		{
			return null;
		}
		List<DarkovLevelConfigPartSO> list = FPBGAAEPLEI(PKPGCBOJMMO);
		DarkovMonsterSpawnConfig darkovMonsterSpawnConfig = new DarkovMonsterSpawnConfig();
		darkovMonsterSpawnConfig.spawnGroups = new List<DarkovMonsterSpawnGroupConfig>();
		darkovMonsterSpawnConfig.spawnGroupBatches = new List<DarkovMonsterSpawnGroupBatchConfig>();
		darkovMonsterSpawnConfig.patrolPaths = new List<DarkovMonsterPatrolPathConfig>();
		for (int i = 0; i < list.Count; i++)
		{
			ABGFLDOLJBO(darkovMonsterSpawnConfig, list.get_Item(i));
		}
		return darkovMonsterSpawnConfig;
	}
}
