namespace Lens.Gameplay.Modules.BigWorld;

public struct CollisionFilter
{
	public static CollisionFilter DEFAULT = new CollisionFilter
	{
		typeFilter = -1L,
		campMask = ECampTypeFilter.ALL
	};

	public long typeFilter;

	public ECampTypeFilter campMask;

	public EntityHandle filterEntity;
}
