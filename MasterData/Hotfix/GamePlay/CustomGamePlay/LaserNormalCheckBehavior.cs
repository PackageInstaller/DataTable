using CSnap.Core;
using CSnap.Math;
using GamePlay;

namespace CustomGamePlay;

[GenerateTemplate]
[LaserBehaviorType(ELaserBehaviorType.CheckBehavior, 1)]
public class LaserNormalCheckBehavior : LaserCheckBehaviorBase
{
	public override bool DoCheck()
	{
		if (OwnerEntity == null || OwnerWorld == null)
		{
			return false;
		}
		LaserDataComponent component = OwnerEntity.GetComponent<LaserDataComponent, Game>();
		float3 halfExtents = new float3(component.Width.x / 2f, component.Width.y / 2f, component.Width.z / 2f);
		component.ImpactHelpList.Clear();
		float3 x = component.EndPosition - component.StartPosition;
		x = math.normalize(x);
		float maxDistance = math.distance(component.StartPosition, component.EndPosition);
		for (int num = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService).BoxCastNonAlloc(OwnerWorld, component.StartPosition, halfExtents, x, quaternion.identity, maxDistance, PhysicsLayerDefine.GetLaserCheckAllFlag(), ref component.ImpactHelpList, 15) - 1; num >= 0; num--)
		{
			if ((uint)component.ImpactHelpList[num].HitEntityId == component.OwnerId)
			{
				component.ImpactHelpList.RemoveAt(num);
			}
		}
		return component.ImpactHelpList.Count > 0;
	}
}
