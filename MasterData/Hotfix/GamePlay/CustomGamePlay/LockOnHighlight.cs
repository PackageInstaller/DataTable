using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[LockOnExecute(ELockOnExecuteType.Highlight)]
public class LockOnHighlight : LockOnBase
{
	public override void OnExecute(World world, Entity entity, LockOnData lockOnData)
	{
		if (!world.IsRunningClient() || !entity.IsAutonomousEntity(world))
		{
			return;
		}
		LockOnConfig lockOnConfig = lockOnData.LockOnConfig;
		LockOnContext context = lockOnData.Context;
		if (!(context is LockOnHighlightContext lockOnHighlightContext))
		{
			return;
		}
		int byIndex = lockOnConfig.ParamA.GetByIndex(0);
		float x = (float)lockOnConfig.ParamA.GetByIndex(1) * 0.001f;
		float y = (float)lockOnConfig.ParamA.GetByIndex(2) * 0.001f;
		float z = (float)lockOnConfig.ParamA.GetByIndex(3) * 0.001f;
		string byIndex2 = lockOnConfig.ParamE.GetByIndex(0);
		DoTargetFilter(world, entity, lockOnConfig, lockOnHighlightContext);
		if (byIndex == 0)
		{
			return;
		}
		foreach (uint remove in context.RemoveList)
		{
			long num = 0L;
			for (int i = 0; i < lockOnHighlightContext.EntityVfxIndexList.Count; i++)
			{
				(uint, long) tuple = lockOnHighlightContext.EntityVfxIndexList[i];
				if (tuple.Item1 == remove)
				{
					num = tuple.Item2;
					lockOnHighlightContext.EntityVfxIndexList.RemoveAt(i);
					break;
				}
			}
			if (num != 0L)
			{
				VFXUtils.DeSpawnVFX(world, num);
			}
		}
		foreach (uint add in context.AddList)
		{
			Entity entity2 = world.GetEntity(add);
			if (entity2 != null)
			{
				long num2 = SpawnVfx(world, entity2, entity.ID, byIndex, byIndex2, new float3(x, y, z), lockOnConfig.Id);
				if (num2 != 0L)
				{
					lockOnHighlightContext.EntityVfxIndexList.Add((add, num2));
				}
			}
		}
	}

	public override void OnRemove(World world, Entity entity, LockOnData lockOnData)
	{
		if (!world.IsRunningClient() || !(lockOnData.Context is LockOnHighlightContext lockOnHighlightContext))
		{
			return;
		}
		foreach (var entityVfxIndex in lockOnHighlightContext.EntityVfxIndexList)
		{
			if (entityVfxIndex.Item2 > 0)
			{
				VFXUtils.DeSpawnVFX(world, entityVfxIndex.Item2);
			}
		}
	}

	public override void OnOwnerDead(World world, Entity entity, LockOnData lockOnData)
	{
		if (!world.IsRunningClient() || !(lockOnData.Context is LockOnHighlightContext lockOnHighlightContext) || lockOnHighlightContext.EntityVfxIndexList.Count <= 0)
		{
			return;
		}
		foreach (var entityVfxIndex in lockOnHighlightContext.EntityVfxIndexList)
		{
			if (entityVfxIndex.Item2 > 0)
			{
				VFXUtils.GetVFX(world, entityVfxIndex.Item2)?.StopVFX();
			}
		}
	}

	public override void OnOwnerRespawn(World world, Entity entity, LockOnData lockOnData)
	{
		if (!world.IsRunningClient() || !(lockOnData.Context is LockOnHighlightContext lockOnHighlightContext) || lockOnHighlightContext.EntityVfxIndexList.Count <= 0)
		{
			return;
		}
		foreach (var entityVfxIndex in lockOnHighlightContext.EntityVfxIndexList)
		{
			if (entityVfxIndex.Item2 > 0)
			{
				VFXUtils.GetVFX(world, entityVfxIndex.Item2)?.ReplayVFX();
			}
		}
	}

	public override LockOnContext GetLockOnContext()
	{
		return CommonObjectPool.Instance().GetOneObject<LockOnHighlightContext>();
	}
}
