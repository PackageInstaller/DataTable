using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Assembler;
using Azur.Gameplay.Units.World;

namespace Azur.Gameplay.Units;

public abstract class AzurUnitComponent : AssembledComponent, IWorldUnitUpdateOwner
{
	protected AzurUnit m_Target;

	private UnitBucketUpdateHandleSet m_BucketUpdateHandles;

	internal bool hasBucketUpdateHandle => m_BucketUpdateHandles.hasAnyValidHandle;

	internal bool TrySetBucketUpdateHandle(EUnitUpdateType updateType, in UpdateHandle handle)
	{
		return m_BucketUpdateHandles.TrySet(updateType, in handle);
	}

	internal UpdateHandle TakeBucketUpdateHandle(EUnitUpdateType updateType)
	{
		return m_BucketUpdateHandles.Take(updateType);
	}

	internal override void Create(VarList varList = null)
	{
		m_Target = varList.GetObject(0) as AzurUnit;
		OnCreate();
	}

	WorldUnit IWorldUnitUpdateOwner.GetUpdateOwner()
	{
		return m_Target as WorldUnit;
	}
}
