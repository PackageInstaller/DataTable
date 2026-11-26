using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.TriggerCondition;

public class OnEnterPolygon : BaseTriggerCondition
{
	private List<MyVector3> edgePoints = new List<MyVector3>(1);

	private int pointCount;

	private int entityTypeMask;

	private int campTypeMask;

	private MyFloat radius;

	private List<EntityHandle> cacheList = new List<EntityHandle>(18);

	private Dictionary<int, EntityHandle> insideEntityList = new Dictionary<int, EntityHandle>(18);

	private List<int> deletingEntities = new List<int>(18);

	public override bool Validate()
	{
		deletingEntities.Clear();
		foreach (EntityHandle value in insideEntityList.Values)
		{
			if (!IsInPolygon(value.entity.data.transform.position))
			{
				deletingEntities.Add(value.entity.data.entityId);
			}
		}
		foreach (int deletingEntity in deletingEntities)
		{
			insideEntityList.Remove(deletingEntity);
		}
		cacheList.Clear();
		DebugDrawUtility.DrawCircle(owner.position.ToVector3(), radius);
		for (int i = 0; i < edgePoints.Count; i++)
		{
			_ = (i + 1) % edgePoints.Count;
			_ = Macro.log;
		}
		foreach (EntityHandle cache in cacheList)
		{
			if (!insideEntityList.ContainsKey(cache.entity.data.entityId) && IsInPolygon(cache.entity.data.transform.position))
			{
				insideEntityList.set_Item(cache.entity.data.entityId, cache);
				return true;
			}
		}
		return false;
	}

	public override void Parse(TriggerConditionParams triggerConditionParams)
	{
		int num = 0;
		pointCount = triggerConditionParams.customInt.get_Item(num++);
		entityTypeMask = triggerConditionParams.customInt.get_Item(num++);
		campTypeMask = triggerConditionParams.customInt.get_Item(num++);
		radius = triggerConditionParams.customFloat.get_Item(0);
		for (int i = 0; i < pointCount; i++)
		{
			edgePoints.Add(triggerConditionParams.customVector.get_Item(i));
		}
	}

	private bool IsInPolygon(MyVector3 checkPoint)
	{
		int num = 0;
		for (int i = 0; i < edgePoints.Count; i++)
		{
			MyVector3 myVector = edgePoints.get_Item(i);
			MyVector3 myVector2 = edgePoints.get_Item((i + 1) % edgePoints.Count);
			if (checkPoint.z > MyMath.Min(myVector.z, myVector2.z) && checkPoint.z <= MyMath.Max(myVector.z, myVector2.z) && checkPoint.x <= MyMath.Max(myVector.x, myVector2.x) && myVector.z != myVector2.z)
			{
				MyFloat myFloat = (checkPoint.z - myVector.z) * (myVector2.x - myVector.x) / (myVector2.z - myVector.z) + myVector.x;
				if (myVector.x == myVector2.x || checkPoint.x <= myFloat)
				{
					num++;
				}
			}
		}
		return num % 2 != 0;
	}

	public override void OnReset()
	{
		edgePoints.Clear();
	}
}
