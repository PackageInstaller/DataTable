namespace Azur.Gameplay.Units.World;

public interface IUnitBaseUpdate<TChannel> : IWorldUnitUpdateOwner
{
	bool IsDirty => true;

	UnitUpdateBucketConfig GetUpdateBucketConfig();

	void Update(in UpdateContext context);
}
