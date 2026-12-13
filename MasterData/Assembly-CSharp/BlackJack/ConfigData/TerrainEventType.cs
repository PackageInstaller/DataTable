using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TerrainEventType
{
	[OriginalName("TerrainEventType_OnBattleTurnStart")]
	TerrainEventType_OnBattleTurnStart,
	[OriginalName("TerrainEventType_OnBattleTurnEnd")]
	TerrainEventType_OnBattleTurnEnd,
	[OriginalName("TerrainEventType_OnActorStayOnGrid")]
	TerrainEventType_OnActorStayOnGrid,
	[OriginalName("TerrainEventType_OnAttackWithFire")]
	TerrainEventType_OnAttackWithFire,
	[OriginalName("TerrainEventType_OnAttackWithIce")]
	TerrainEventType_OnAttackWithIce,
	[OriginalName("TerrainEventType_OnTerrainBufSelfDead")]
	TerrainEventType_OnTerrainBufSelfDead
}
