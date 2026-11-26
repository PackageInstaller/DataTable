namespace Azur.Gameplay.Units.World;

public sealed class WorldUnitGroupNpcSubUnitComponent : WorldUnitGroupSubUnitComponent, IUnitComponentUpdate, IUnitBaseUpdate<IUnitComponentUpdate>, IWorldUnitUpdateOwner
{
	bool IUnitComponentUpdate.FollowOwnerUpdateLod => true;

	protected override void OnUpdate(float deltaTime)
	{
		UpdateFollowAOI();
	}

	private void UpdateFollowAOI()
	{
		if (!HasInstance)
		{
			TrySyncTargetPositionToAOI();
		}
		else
		{
			TrySyncScenePositionToAOI();
		}
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateRoundRobin(2, accumulateDeltaTimePerElement: false);
	}

	void IUnitBaseUpdate<IUnitComponentUpdate>.Update(in UpdateContext context)
	{
		UpdateFollowAOI();
	}
}
