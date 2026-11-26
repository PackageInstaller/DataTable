using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class IdUtility
{
	public static int GetUnitId(BaseData data)
	{
		BattleConfigManager.Get();
		int configId = data.configId;
		switch (data.entityType)
		{
		case EEntityType.Hero:
			return TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(((AliveData)data).UUID, configId)).unitId;
		case EEntityType.Monster:
			return TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(configId).unitId;
		case EEntityType.KiBoBoss:
			return TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(configId).unitId;
		case EEntityType.KiBoMonster:
			return TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(configId).unitId;
		case EEntityType.NPC:
			return configId;
		case EEntityType.Pet:
		case EEntityType.HomePet:
		case EEntityType.KiBo:
		case EEntityType.DefenseTower:
		case EEntityType.BaseTower:
			return TDBaseTable<TDPetTable, TDPet, int>.GetData(configId).unitId;
		case EEntityType.KiBoNpcEntity:
			return configId;
		default:
			return -1;
		}
	}

	public static int GetUnitId(EEntityType entityType, int configID, ECampType campType)
	{
		BattleConfigManager.Get();
		if (entityType == EEntityType.Hero)
		{
			return TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(configID).unitId;
		}
		return -1;
	}
}
