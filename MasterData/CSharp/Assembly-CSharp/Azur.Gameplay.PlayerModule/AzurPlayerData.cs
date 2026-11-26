using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public abstract class AzurPlayerData
{
	public readonly PlayerMapInfo mapData = new PlayerMapInfo();

	public uint playerId { get; internal set; }

	public uint globalZoneId { get; internal set; }

	public ulong displayPlayerId => PlayerHelper.EncodePlayerId(globalZoneId, playerId);

	public EPlayerModeType modeType { get; internal set; }

	public bool isMainPlayer
	{
		get
		{
			if (modeType != EPlayerModeType.MainPlayer)
			{
				return modeType == EPlayerModeType.Default;
			}
			return true;
		}
	}

	public int playerEntityId { get; internal set; }

	public EntityHandle playerEntity => EntityManager.GetEntity(playerEntityId);

	public FightSetInfo FightSetInfo => new FightSetInfo
	{
		BattleRelationSetType = EBattleRelationSetType.Player,
		UUID = playerId,
		CampType = ECampType.Player
	};

	public abstract void Clear();

	public abstract void ResetUnitData();
}
