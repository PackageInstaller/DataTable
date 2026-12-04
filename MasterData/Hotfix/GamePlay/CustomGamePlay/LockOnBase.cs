using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public abstract class LockOnBase : ILockOnBase
{
	public abstract void OnExecute(World world, Entity entity, LockOnData lockOnData);

	public abstract void OnRemove(World world, Entity entity, LockOnData lockOnData);

	public abstract void OnOwnerDead(World world, Entity entity, LockOnData lockOnData);

	public abstract void OnOwnerRespawn(World world, Entity entity, LockOnData lockOnData);

	public abstract LockOnContext GetLockOnContext();

	protected void DoTargetFilter(World world, Entity entity, LockOnConfig lockOnConfig, LockOnContext context)
	{
		int targetFilterId = lockOnConfig.TargetFilterId;
		if (targetFilterId == 0)
		{
			return;
		}
		float num = (float)lockOnConfig.Radius * 0.001f;
		float num2 = (float)lockOnConfig.KeepDistance * 0.001f;
		TargetFilterContext targetFilterContext = new TargetFilterContext(world, entity.ID, entity.ID);
		if (num > 0.01f)
		{
			targetFilterContext.CustomRadius(num);
		}
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		TargetFilterUtils.GetEntityWithFilterPrefab(world, targetFilterId, targetFilterContext, list);
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			if (list[num3].HasTag(17))
			{
				list.RemoveAt(num3);
			}
		}
		if (list.Count > lockOnConfig.MaxNum)
		{
			list.RemoveRange(lockOnConfig.MaxNum, list.Count - lockOnConfig.MaxNum);
		}
		if (list.Count == 0 && num2 > 0.01f && context.InRangeList.Count > 0)
		{
			foreach (uint inRange in context.InRangeList)
			{
				Entity entity2 = world.GetEntity(inRange);
				if (entity2 != null)
				{
					CombatActor combatActor = ((entity2 == null) ? null : entity2.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor);
					CombatActor combatActor2 = entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
					if (combatActor != null && !entity2.HasTag(17) && combatActor2 != null && math.distance(combatActor.GetLogicPos(), combatActor2.GetLogicPos()) <= num2)
					{
						list.Add(entity2);
					}
				}
			}
		}
		context.AddList.Clear();
		context.RemoveList.Clear();
		List<uint> list2 = CollectionPool<List<uint>, uint>.Get();
		foreach (Entity item in list)
		{
			list2.Add(item.ID);
			if (!context.InRangeList.Contains(item.ID))
			{
				context.AddList.Add(item.ID);
			}
		}
		foreach (uint inRange2 in context.InRangeList)
		{
			if (!list2.Contains(inRange2))
			{
				context.RemoveList.Add(inRange2);
			}
		}
		context.InRangeList.Clear();
		context.InRangeList.AddRange(list2);
		CollectionPool<List<Entity>, Entity>.Release(list);
		CollectionPool<List<uint>, uint>.Release(list2);
		if (lockOnConfig.IsSetAbilityTarget > 0)
		{
			SetAbilityTarget(world, entity, context);
		}
	}

	private void SetAbilityTarget(World world, Entity entity, LockOnContext context)
	{
		PlayerAimViewComponent playerAimViewComponent = entity.Get<PlayerAimViewComponent>();
		if (playerAimViewComponent != null)
		{
			if (context.InRangeList.Count > 0)
			{
				playerAimViewComponent.AbilityTargetEntityId = context.InRangeList[0];
			}
			else
			{
				playerAimViewComponent.AbilityTargetEntityId = 0u;
			}
			playerAimViewComponent.AbilityReportCommandFrame = world.CommandFrame;
		}
	}

	protected long SpawnVfx(World world, Entity targetEntity, uint mEntityFrom, int vfxIndex, string socket, float3 bias, int configId)
	{
		VFXSkillEffectSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXSkillEffectSpawnParam>();
		oneObject.VFXTypeId = 9u;
		oneObject.VFXIndexId = vfxIndex;
		oneObject.ReceiverEntityId = targetEntity.ID;
		oneObject.SpawnerEntityId = mEntityFrom;
		oneObject.Scale = new float3(1f, 1f, 1f);
		oneObject.Position = float3.zero;
		oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
		{
			Source = EVFXSpawnSource.LockOn,
			HintID = configId
		};
		oneObject.SocketName = socket;
		oneObject.BiasPosition = bias;
		return world.GetEntityActor<IBasePawnActor>(targetEntity).AttachEffectTo(oneObject);
	}
}
