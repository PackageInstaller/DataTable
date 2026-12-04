using CSnap.Math;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Core;

[Name("MoveToPositionFormPath", 0)]
[Category("CustomMovement/Pathfinding")]
public class BATA_MoveToPositionFormPath : BT_ActionTask
{
	public NavMeshPathStatus navMeshPathStatus = NavMeshPathStatus.PathPartial;

	public BBParameter<Vector3> goalPosition;

	public BBParameter<float> keepDistance = 0.1f;

	private Vector3? lastRequest;

	protected int _pathId;

	protected override void OnExecute()
	{
		if (Context.OwnerEntity != null)
		{
			if (math.distance(Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition, goalPosition.value.ToFloat3()) < keepDistance.value)
			{
				EndAction(success: true);
			}
		}
		else
		{
			EndAction(success: false);
		}
	}

	protected override void OnUpdate()
	{
		if (lastRequest != goalPosition.value)
		{
			if (!Context.AICommand.ComputePath(goalPosition.value.ToFloat3(), out _pathId, (int)navMeshPathStatus))
			{
				float num = math.distance(PawnUtil.GetCombatActor(Context.OwnerEntity).GetLogicPos(), goalPosition.value.ToFloat3());
				EndAction(num <= keepDistance.value);
				return;
			}
		}
		else if (!Context.AICommand.HasPath())
		{
			Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>();
			CombatActor combatActor = PawnUtil.GetCombatActor(Context.OwnerEntity);
			if (combatActor != null)
			{
				float num2 = math.distance(combatActor.GetLogicPos(), goalPosition.value.ToFloat3());
				EndAction(num2 <= keepDistance.value);
			}
			else
			{
				EndAction(success: false);
			}
			return;
		}
		lastRequest = goalPosition.value;
		if (math.distance(Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition, goalPosition.value.ToFloat3()) < keepDistance.value)
		{
			Context.AICommand.ClearNavMeshPath(_pathId);
			EndAction(success: true);
		}
	}

	protected override void OnPause()
	{
		OnStop();
	}

	protected override void OnStop()
	{
		if (lastRequest.HasValue && Context.OwnerEntity != null)
		{
			Context.AICommand.ClearNavMeshPath(_pathId);
		}
		lastRequest = null;
	}
}
