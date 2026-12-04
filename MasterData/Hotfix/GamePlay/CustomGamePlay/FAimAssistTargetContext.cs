using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public struct FAimAssistTargetContext(uint entityId, float angle, int indexInHitResults)
{
	public uint EntityId = entityId;

	public float Angle = angle;

	public int IndexInHitResults = indexInHitResults;

	public Entity GetEntity(World world)
	{
		return world?.GetEntity(EntityId);
	}
}
