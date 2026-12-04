using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public struct TargetFilterContext
{
	public static bool isDebugTargetFilter;

	public uint StartEntityID { get; private set; }

	public uint ConditionEntityID { get; private set; }

	public float3 StartEntityPos { get; private set; }

	public ColliderBindFilterParamsExtend ColliderBindParamsExtend { get; private set; }

	public bool IsOverrideRadius { get; private set; }

	public float OverrideRadius { get; private set; }

	public TargetFilterContext(World world, uint startEntityID, uint conditionEntityID, float3 startEntityPos, float3 forward)
	{
		IsOverrideRadius = false;
		OverrideRadius = 0f;
		StartEntityID = startEntityID;
		ConditionEntityID = conditionEntityID;
		StartEntityPos = startEntityPos;
		ColliderBindParamsExtend = new ColliderBindFilterParamsExtend
		{
			StartCheckPosition = startEntityPos,
			StartCheckDirNormal = math.normalize(forward)
		};
	}

	public TargetFilterContext(World world, uint startEntityID, uint conditionEntityID)
	{
		IsOverrideRadius = false;
		OverrideRadius = 0f;
		StartEntityID = startEntityID;
		ConditionEntityID = conditionEntityID;
		StartEntityPos = float3.zero;
		ColliderBindParamsExtend = new ColliderBindFilterParamsExtend
		{
			StartCheckPosition = StartEntityPos,
			StartCheckDirNormal = float3.forward
		};
		Entity entity = world.GetEntity(StartEntityID);
		if (entity == null)
		{
			return;
		}
		float3 forward = float3.forward;
		if (entity.HasTag(1005))
		{
			AoeDataInfo aoeDataInfoWithEntity = world.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(entity.ID);
			if (aoeDataInfoWithEntity == null)
			{
				return;
			}
			StartEntityPos = aoeDataInfoWithEntity.Position;
			forward = aoeDataInfoWithEntity.ForwardVector;
		}
		else
		{
			CombatActor baseCombatActor = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor;
			if (baseCombatActor == null)
			{
				return;
			}
			StartEntityPos = baseCombatActor.GetLogicPos();
			forward = baseCombatActor.GetLogicForwardVector();
		}
		ColliderBindParamsExtend = new ColliderBindFilterParamsExtend
		{
			StartCheckPosition = StartEntityPos,
			StartCheckDirNormal = math.normalize(forward)
		};
	}

	public void CustomRadius(float overrideRadius)
	{
		IsOverrideRadius = true;
		OverrideRadius = overrideRadius;
	}

	public override string ToString()
	{
		return $"[TargetFilterContext]:IsOverrideRaiuds:{IsOverrideRadius},OverrideRaiuds{OverrideRadius},StartEntityID:{StartEntityID},ConditionEntityID:{ConditionEntityID},{ColliderBindParamsExtend.ToString()} ";
	}
}
