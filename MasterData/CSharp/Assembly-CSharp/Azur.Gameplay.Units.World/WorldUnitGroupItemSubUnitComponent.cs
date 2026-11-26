namespace Azur.Gameplay.Units.World;

public sealed class WorldUnitGroupItemSubUnitComponent : WorldUnitGroupSubUnitComponent, IUnitComponentLateUpdate, IUnitLateUpdate, IUnitBaseUpdate<IUnitLateUpdate>, IWorldUnitUpdateOwner
{
	protected override void OnSubUnitComponentCreated()
	{
		RegisterLegacyLateUpdate();
	}

	protected override void OnSubUnitComponentDisposing()
	{
		DeregisterLegacyLateUpdate();
	}

	private void RegisterLegacyLateUpdate()
	{
		WorldUnit?.RegisterLateUpdateComponent(this);
	}

	private void DeregisterLegacyLateUpdate()
	{
		WorldUnit?.DeregisterLateUpdateComponent(this);
	}

	private void UpdateFollowState()
	{
		if (!HasInstance)
		{
			TrySyncTargetPositionToAOI();
		}
		else
		{
			TryApplyTargetPose(syncAOIPosition: true);
		}
	}

	public void OnLateUpdate(float deltaTime)
	{
		UpdateFollowState();
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitLateUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame();
	}

	void IUnitBaseUpdate<IUnitLateUpdate>.Update(in UpdateContext context)
	{
		UpdateFollowState();
	}
}
