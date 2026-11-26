using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("和目标Entity的距离", 0)]
[Category("Entity/距离检测")]
public class CheckDistanceToEntity : ConditionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<EntityWrap> checkTarget;

	public EDistanceType distanceType;

	public CompareMethod checkType = CompareMethod.LessThan;

	public BBParameter<float> distance = 10f;

	[Name("额外距离", 0)]
	public float extraDistance;

	[SliderField(0f, 0.5f)]
	public float floatingPoint = 0.05f;

	[Name("启用时清除距离缓存", 0)]
	[Tooltip("重启后需要重新检测距离的行为树勾选此项；默认保留原有缓存行为。")]
	public bool resetCacheOnEnable;

	private float lastDistanceResult;

	private int lastCheckFrame = -1;

	private bool lastCheckResult;

	protected override string info => "和 " + checkTarget?.ToString() + "的" + distanceType.GetDescription() + OperationTools.GetCompareString(checkType) + distance?.ToString() + ((extraDistance != 0f) ? $"+{extraDistance}" : "") + "米";

	protected override void OnEnable()
	{
		if (resetCacheOnEnable)
		{
			lastCheckFrame = -1;
			lastCheckResult = false;
			lastDistanceResult = 0f;
		}
	}

	protected override bool OnCheck()
	{
		if (unitId != 0 || checkTarget.value.unitId != 0)
		{
			return OnCheckUnit();
		}
		bool flag = false;
		EntityHandle entityHandle = checkTarget.value.entity;
		if (entityHandle == null)
		{
			return false;
		}
		if (Time.frameCount != lastCheckFrame + 1)
		{
			switch (distanceType)
			{
			case EDistanceType.AbsDistance:
				lastDistanceResult = entity.GetEntity<AliveEntity>().AbsDistanceWith(entityHandle.GetEntity<AliveEntity>(), squared: true);
				break;
			case EDistanceType.CollisionDistance:
				lastDistanceResult = entity.CollisionDistanceWith(entityHandle, squared: true);
				break;
			case EDistanceType.HitDistance:
				lastDistanceResult = entity.HitDistanceWith(entityHandle, squared: true);
				break;
			}
			float num = Mathf.Max(0f, distance.value + extraDistance);
			num *= num;
			flag = OperationTools.Compare(lastDistanceResult, num, checkType, floatingPoint);
			lastCheckFrame = Time.frameCount;
			lastCheckResult = flag;
			return flag;
		}
		return lastCheckResult;
	}

	public override void OnDrawGizmosSelected()
	{
		if (entity != null)
		{
			Gizmos.DrawWireSphere(entity.GetEntity<MonsterEntity>().transform.position, distance.value);
		}
	}

	protected bool OnCheckUnit()
	{
		if (Time.frameCount != lastCheckFrame + 1)
		{
			Vector3 position = GetPosition(unitId, entity);
			Vector3 position2 = GetPosition(checkTarget.value.unitId, checkTarget.value.entity);
			lastDistanceResult = (position - position2).sqrMagnitude;
			float num = Mathf.Max(0f, distance.value + extraDistance);
			num *= num;
			lastCheckResult = OperationTools.Compare(lastDistanceResult, num, checkType, floatingPoint);
			lastCheckFrame = Time.frameCount;
		}
		return lastCheckResult;
	}

	protected Vector3 GetPosition(ulong worldUnitId, EntityHandle entityHandle)
	{
		if (worldUnitId != 0)
		{
			return AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId).GetCurrentPos();
		}
		if (entityHandle != null && entityHandle.IsValid())
		{
			return entityHandle.GetEntity<AliveEntity>().data.GetPosition();
		}
		return Vector3.zero;
	}
}
