using CSnap.Math;

namespace CustomGamePlay;

public struct SummonedSpawnInfo
{
	public float3 SpawnPos;

	public float3 SpawnEuler;

	public float3 SpawnDir;

	public int SummonedInstanceId;

	public ETeam FactionTeam;

	public bool StartActionImmediately;

	public int PatrolSplineIndex;

	public int EntityId;

	public uint SummonerEntityId;

	public uint CasterEntityId;

	public bool BindBullet;

	public bool DeriveCombat;

	public string EventName;

	public SummonedSpawnInfo()
	{
		BindBullet = false;
		SpawnPos = default;
		SpawnEuler = default;
		SpawnDir = default;
		SummonedInstanceId = 0;
		FactionTeam = ETeam.NoTeam;
		StartActionImmediately = false;
		DeriveCombat = false;
		PatrolSplineIndex = 0;
		EntityId = 0;
		SummonerEntityId = 0u;
		CasterEntityId = 0u;
		EventName = null;
	}

	public SummonedSpawnInfo(SummonedCreateReliableMsg _createReliableMsg)
	{
		FactionTeam = ETeam.NoTeam;
		PatrolSplineIndex = 0;
		EntityId = 0;
		DeriveCombat = false;
		EventName = null;
		BindBullet = false;
		SpawnPos = _createReliableMsg.SpawnPos;
		SpawnEuler = _createReliableMsg.SpawnEuler;
		SpawnDir = _createReliableMsg.SpawnEuler;
		CasterEntityId = _createReliableMsg.CasterEntityId;
		SummonerEntityId = _createReliableMsg.SummonerEntityId;
		SummonedInstanceId = _createReliableMsg.InstanceId;
		BindBullet = _createReliableMsg.BindBullet;
		StartActionImmediately = false;
	}
}
