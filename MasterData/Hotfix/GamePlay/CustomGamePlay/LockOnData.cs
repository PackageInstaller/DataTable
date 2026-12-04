using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class LockOnData : IResetable
{
	public int LockOnId;

	public LockOnConfig LockOnConfig;

	public LockOnContext Context;

	public BDSource BDSource;

	public RankFactor RankFactor = RankFactor.Default;

	public bool IsValidAfterRebuild;

	public bool IsMarkRemove;

	public bool IsPaused;

	public void Reset()
	{
		LockOnId = 0;
		LockOnConfig = null;
		if (Context != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref Context);
			Context = null;
		}
		BDSource = default;
		RankFactor = RankFactor.Default;
		IsValidAfterRebuild = false;
		IsMarkRemove = false;
		IsPaused = false;
	}

	public FLockOnForceRepInfo GetLockOnForceRepInfo(uint OwnerEntityId)
	{
		return new FLockOnForceRepInfo
		{
			OwnerEntityId = OwnerEntityId,
			LockOnId = LockOnId,
			BDSource = BDSource,
			RankFactorThousand = RankFactor.RankFactorThousand
		};
	}

	public void RefreshDataByForceRepInfo(ref FLockOnForceRepInfo Info)
	{
		LockOnId = Info.LockOnId;
		BDSource = Info.BDSource;
		RankFactor = new RankFactor(Info.RankFactorThousand);
	}

	public void OnOwnerDead(World world, Entity entity)
	{
		if (LockOnConfig.BlockWhenOwnerDead == 1)
		{
			IsPaused = true;
			int lockOnType = LockOnConfig.LockOnType;
			if (world.GetSingletonComponent<LockOnPrototypeComponent>().LockOnPrototypeDict.TryGetValue((ELockOnExecuteType)lockOnType, out ILockOnBase value))
			{
				value.OnOwnerDead(world, entity, this);
			}
		}
	}

	public void OnOwnerRespawn(World world, Entity entity)
	{
		if (LockOnConfig.BlockWhenOwnerDead == 1)
		{
			IsPaused = false;
			int lockOnType = LockOnConfig.LockOnType;
			if (world.GetSingletonComponent<LockOnPrototypeComponent>().LockOnPrototypeDict.TryGetValue((ELockOnExecuteType)lockOnType, out ILockOnBase value))
			{
				value.OnOwnerRespawn(world, entity, this);
			}
		}
	}
}
