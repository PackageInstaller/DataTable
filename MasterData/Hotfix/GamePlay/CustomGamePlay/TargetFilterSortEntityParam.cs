using Entitas;

namespace CustomGamePlay;

internal struct TargetFilterSortEntityParam(Entity entity, bool isPassCondition, float priority)
{
	public Entity entity = entity;

	public bool isPassCondition = isPassCondition;

	public float priority = priority;
}
