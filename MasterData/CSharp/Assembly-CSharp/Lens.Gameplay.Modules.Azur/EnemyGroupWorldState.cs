using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupWorldState : EnemyGroupBaseState
{
	protected override void OnEnter()
	{
		base.OnEnter();
		BelongGroup.Unlock(EEnemyGroupLockSource.Battle);
		if (BelongGroup != null && BelongGroup.IsObjectControled && BattleContext.LeaveBattleReason == ELeaveBattleReason.MonsterLosePatience)
		{
			BelongGroup.ChangeState(EWorldEnemyState.LosePatience);
		}
		CutAllEntityToWorld();
	}

	public override bool CanLeave()
	{
		return false;
	}

	private void CutAllEntityToWorld()
	{
		bool flag = false;
		for (int i = 0; i < BelongGroup.MaxEnemyCount; i++)
		{
			EnemyUnit enemyUnitByEnemyIndex = BelongGroup.GetEnemyUnitByEnemyIndex(i);
			if (enemyUnitByEnemyIndex == null)
			{
				continue;
			}
			enemyUnitByEnemyIndex.SetInBattle(isInBattle: false);
			EntityHandle entity = EntityManager.GetEntity(BelongGroup.GetEntityIDByEnemyIndex(i));
			if (entity != null && entity.entity != null && entity.entity is MonsterEntity monsterEntity)
			{
				monsterEntity.SetBattleBloodShow(show: false, VisibleConst.EBattleBloodShowReason.InBattlePerform);
				monsterEntity.SetBattleBloodShow(show: false, VisibleConst.EBattleBloodShowReason.InBattle);
				if (monsterEntity.GetMonsterScene() != EEntityScene.World)
				{
					monsterEntity.CutToWorld();
					flag = true;
				}
			}
		}
		if (flag && (BelongGroup.HasMonsterType(EMonsterType.BOSS) || BattleContext.LeaveBattleReason != ELeaveBattleReason.MonsterLosePatience))
		{
			for (int j = 0; j < BelongGroup.MaxEnemyCount; j++)
			{
				EntityHandle entity2 = EntityManager.GetEntity(BelongGroup.GetEntityIDByEnemyIndex(j));
				if (entity2 != null && entity2.entity != null && entity2.entity is MonsterEntity monsterEntity2)
				{
					monsterEntity2.ResetMonsterState();
				}
			}
			WorldHelper.WorldEnemyReset(BelongGroup);
		}
		List<string> bgmEvents = AzurCollectionPool<List<string>, string>.Get();
		BelongGroup.Config.GetBattleCutOutBgmEvents(ref bgmEvents);
		foreach (string item in bgmEvents)
		{
			AudioManager.Play(item);
		}
		AzurCollectionPool<List<string>, string>.Release(bgmEvents);
	}
}
