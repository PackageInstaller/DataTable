using CSnap.Math;
using cfg.AI;

namespace CustomGamePlay;

public struct MonsterSpawnInfo(float3 spawnLocation, float3 spawnEuler, int monsterInstanceId, int monsterGroupId, float3 combatDestination, float3 combatDestinationEuler, string spawnEventName = "", ECamp factionTeam = ECamp.Monster, int tauntMultiplier = 0, int patrolSplineIndex = -1, int patrolTriggerGroup = 0, bool deriveCombat = false, bool startActionImmediately = true, bool standaloneMonster = false, bool bDynamicicSpawn = false, PerceptionSourceType sourceType = (PerceptionSourceType)14, LevelType levelType = LevelType.Normal)
{
	public bool isStandaloneMonster = standaloneMonster;

	public float3 SpawnPos = spawnLocation;

	public float3 SpawnRot = spawnEuler;

	public LevelType LevelType = levelType;

	public int MonsterInstanceId = monsterInstanceId;

	public int MonsterGroupId = monsterGroupId;

	public ECamp FactionTeam = factionTeam;

	public bool StartActionImmediately = startActionImmediately;

	public bool DeriveCombat = deriveCombat;

	public int PatrolSplineIndex = patrolSplineIndex;

	public int PatrolTriggerGroup = patrolTriggerGroup;

	public float3 CombatDestination = combatDestination;

	public float3 CombatDestinationEuler = combatDestinationEuler;

	public string SpawnEventName = spawnEventName;

	public int TauntMultiplier = tauntMultiplier;

	public bool bStaticSpawnPoint = false;

	public bool bSpecialConfig = false;

	public bool bDynamicicSpawn = false;

	public PerceptionSourceType PerceptionType = ((sourceType != PerceptionSourceType.kSenseNone) ? sourceType : ((PerceptionSourceType)14));

	public ETeam team = ETeam.NoTeam;

	public ECamp camp = ECamp.kNone;

	public uint MasterEntityId = 0u;

	public BDSource BDSource = default;

	public float Lifetime = 0f;
}
