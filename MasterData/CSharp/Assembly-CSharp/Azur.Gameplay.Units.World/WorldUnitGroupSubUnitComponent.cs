using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public abstract class WorldUnitGroupSubUnitComponent : AzurUnitComponent, IWorldUnitInstanceLifeCycle, IWorldUnitAOIChange
{
	protected WorldUnit WorldUnit { get; private set; }

	protected SceneComponent SceneComponent { get; private set; }

	protected bool HasInstance { get; private set; }

	protected sealed override void OnCreate()
	{
		WorldUnit = m_Target as WorldUnit;
		SceneComponent = WorldUnit?.GetComponent<SceneComponent>();
		HasInstance = WorldUnit?.WorldInstance != null;
		OnSubUnitComponentCreated();
	}

	protected sealed override void OnDispose()
	{
		OnSubUnitComponentDisposing();
		HasInstance = false;
		SceneComponent = null;
		WorldUnit = null;
	}

	protected virtual void OnSubUnitComponentCreated()
	{
	}

	protected virtual void OnSubUnitComponentDisposing()
	{
	}

	public void OnAOIChange(int aoiId)
	{
		if (aoiId != 0 && WorldUnit != null && AzurWorld.AOI != null && AzurWorld.WorldUnitGroupManager.TryGetPlatformWorldUnit(WorldUnit.WorldMapId, out var platformWorldUnit))
		{
			int defaultAOIContainerId = platformWorldUnit.DefaultAOIContainerId;
			if (defaultAOIContainerId != 0 && !AzurWorld.AOI.SetParent(aoiId, defaultAOIContainerId))
			{
				MJLog.LogError("[WorldUnitGroup] Set AOI parent failed, child [{0}], parent [{1}]", aoiId, defaultAOIContainerId, ELogModule.WorldUnitGroup);
			}
		}
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		HasInstance = true;
		TryApplyTargetPose(syncAOIPosition: false);
		OnSubUnitInstanceCreated(instance);
	}

	public void OnInstanceDestroy()
	{
		HasInstance = false;
		OnSubUnitInstanceDestroy();
	}

	protected virtual void OnSubUnitInstanceCreated(IWorldInstance instance)
	{
	}

	protected virtual void OnSubUnitInstanceDestroy()
	{
	}

	protected void TrySyncTargetPositionToAOI()
	{
		if (WorldUnit != null)
		{
			int defaultAOIContainerId = WorldUnit.DefaultAOIContainerId;
			if (defaultAOIContainerId != 0 && AzurWorld.WorldUnitGroupManager.TryGetSubUnitTargetPose(WorldUnit.WorldMapId, out var targetPos, out var _))
			{
				AzurWorld.AOI?.SetPos(defaultAOIContainerId, targetPos, internalUpdate: true);
			}
		}
	}

	protected void TrySyncScenePositionToAOI()
	{
		if (WorldUnit != null && SceneComponent != null)
		{
			int defaultAOIContainerId = WorldUnit.DefaultAOIContainerId;
			if (defaultAOIContainerId != 0 && SceneComponent.TryGetCurrentPos(out var pos))
			{
				AzurWorld.AOI?.SetPos(defaultAOIContainerId, pos);
			}
		}
	}

	protected void TryApplyTargetPose(bool syncAOIPosition)
	{
		if (WorldUnit == null || !AzurWorld.WorldUnitGroupManager.TryGetSubUnitTargetPose(WorldUnit.WorldMapId, out var targetPos, out var targetRot))
		{
			return;
		}
		WorldUnit.SetCurrentPos(targetPos);
		WorldUnit.SetCurrentRot(targetRot);
		if (syncAOIPosition)
		{
			int defaultAOIContainerId = WorldUnit.DefaultAOIContainerId;
			if (defaultAOIContainerId != 0)
			{
				AzurWorld.AOI?.SetPos(defaultAOIContainerId, targetPos);
			}
		}
	}
}
