using Luban.Serialization;

namespace cfg.common;

public sealed class ScoreBasedSpawnConfig : BeanBase
{
	public readonly int Id;

	public readonly float DefaultScore;

	public readonly float SpawnPointRaidus;

	public readonly float MaxSafeDistance;

	public readonly float EnemyDistanceMaxBonus;

	public readonly float NearbyTeammateBonus;

	public readonly float LastUsedSpawnPointPenalty;

	public readonly float NearbyDeathPointPenalty;

	public readonly bool DistinguishCamp;

	public const int __ID__ = 671891385;

	public ScoreBasedSpawnConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		DefaultScore = _buf.ReadFloat();
		SpawnPointRaidus = _buf.ReadFloat();
		MaxSafeDistance = _buf.ReadFloat();
		EnemyDistanceMaxBonus = _buf.ReadFloat();
		NearbyTeammateBonus = _buf.ReadFloat();
		LastUsedSpawnPointPenalty = _buf.ReadFloat();
		NearbyDeathPointPenalty = _buf.ReadFloat();
		DistinguishCamp = _buf.ReadBool();
	}

	public static ScoreBasedSpawnConfig DeserializeScoreBasedSpawnConfig(ByteBuf _buf)
	{
		return new ScoreBasedSpawnConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 671891385;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",DefaultScore:" + DefaultScore + ",SpawnPointRaidus:" + SpawnPointRaidus + ",maxSafeDistance:" + MaxSafeDistance + ",enemyDistanceMaxBonus:" + EnemyDistanceMaxBonus + ",nearbyTeammateBonus:" + NearbyTeammateBonus + ",lastUsedSpawnPointPenalty:" + LastUsedSpawnPointPenalty + ",nearbyDeathPointPenalty:" + NearbyDeathPointPenalty + ",distinguishCamp:" + DistinguishCamp + ",}";
	}
}
