using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupChestEnemyState : EnemyGroupBaseState
{
	protected override void OnEnter()
	{
		base.OnEnter();
		BelongGroup.Unlock(EEnemyGroupLockSource.Battle);
		CutAllEntityToWorld();
		StopAllEntityBehaviourTree();
		AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldChestEnemy>(BelongGroup.ObjID)?.OnEnterChestEnemyState();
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
			BelongGroup.GetEnemyUnitByEnemyIndex(i).SetInBattle(isInBattle: false);
			EntityHandle entity = EntityManager.GetEntity(BelongGroup.GetEntityIDByEnemyIndex(i));
			if (entity != null && entity.entity != null && entity.entity is MonsterEntity monsterEntity && monsterEntity.GetMonsterScene() != EEntityScene.World)
			{
				monsterEntity.CutToWorld();
				flag = true;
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

	private void StopAllEntityBehaviourTree()
	{
		for (int i = 0; i < BelongGroup.MaxEnemyCount; i++)
		{
			EntityHandle entity = EntityManager.GetEntity(BelongGroup.GetEntityIDByEnemyIndex(i));
			if (entity != null && entity.entity != null)
			{
				GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
				graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Stop;
				graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
				entity.entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
				ClassManager.Free(graphOwnerOperateData);
			}
		}
	}
}
