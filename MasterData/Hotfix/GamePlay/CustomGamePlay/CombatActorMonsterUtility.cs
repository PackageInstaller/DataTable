using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class CombatActorMonsterUtility
{
	public static ICharacterControllerProxy GetCharacterControllerProxy(World world, Entity monsterEntity)
	{
		return world.GetEntityActor<IEntityActor>(monsterEntity) as ICharacterControllerProxy;
	}

	public static CombatActorMonster GetCombatActorMonster(World world, Entity monsterEntity)
	{
		return monsterEntity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorMonster;
	}
}
