using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public abstract class LaserBehaviorBase
{
	public ELaserBehaviorType LaserBehaviorType;

	public int LaserBehaviorIndex;

	public Entity? OwnerEntity;

	public World? OwnerWorld;

	public void InitOwner(World ownerWorld, Entity ownerEntity)
	{
		OwnerWorld = ownerWorld;
		OwnerEntity = ownerEntity;
	}
}
