using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Filter;

public abstract class BaseFilterTargetLogic : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	void IClass.OnReset()
	{
	}

	public virtual bool CheckTarget(EntityHandle entityHandle)
	{
		return false;
	}

	public static bool IsOccupied(AliveEntity aliveEntity)
	{
		if (!aliveEntity.isAlive || !aliveEntity.data.controlProperty.logicActive)
		{
			return true;
		}
		if (aliveEntity is MonsterEntity monsterEntity)
		{
			if (monsterEntity.GetMonsterScene() != EEntityScene.World)
			{
				return true;
			}
			EnemyUnit belongUnit = monsterEntity.data.BelongUnit;
			if (belongUnit == null || belongUnit.StateType != EEnemyUnitStateType.Loaded)
			{
				return true;
			}
			if (monsterEntity.data.BelongGroup.CurrentEnemyState == EWorldEnemyState.LosePatience)
			{
				return true;
			}
			if (aliveEntity.movementProvider == null)
			{
				return true;
			}
		}
		if (!aliveEntity.data.gameplayTagContainer.HasTagExcept("Ecology", "Ecology.SpecialReaction") && !aliveEntity.data.gameplayTagContainer.HasTag("Monster.LosePatience") && !aliveEntity.data.gameplayTagContainer.HasTag("Monster.BackHome") && !aliveEntity.data.gameplayTagContainer.HasTag("Monster.ForbidEcology"))
		{
			return aliveEntity.data.gameplayTagContainer.HasTag("Monster.BackHomeDissove");
		}
		return true;
	}
}
