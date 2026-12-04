using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Server;

[Name("简单移动", 0)]
[Description("移动到目标点或者目标，如果目标为空则使用目标位置")]
[Category("行为树/移动")]
public class BTAT_MoveTo : BTAT_CharacterNavMeshMovement
{
	[Name("目标", 0)]
	public BBParameter<Transform> Target;

	[Name("目标位置", 0)]
	public BBParameter<Vector3> TargetPosition;

	public NavMeshPathStatus status;

	protected override void OnExecute()
	{
		base.OnExecute();
		if (Target != null && Target.value != null)
		{
			startSuccess = MoveToDestination(Target.value, status);
		}
		else
		{
			startSuccess = MoveToDestination(TargetPosition.value, status);
		}
	}

	public override Vector3 CacheEnterDestination()
	{
		if (Target != null && Target.value != null)
		{
			return Target.value.position;
		}
		return TargetPosition.value;
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (!startSuccess)
		{
			EndAction(success: false);
		}
		else if (HasArrived())
		{
			OnMoveFinish(success: true);
			EndAction(success: true);
		}
		else if (Target.value != null)
		{
			if (!MoveToDestination(Target.value, status))
			{
				OnMoveFinish(success: false);
				EndAction(success: false);
			}
		}
		else if (!MoveToDestination(TargetPosition.value, status))
		{
			OnMoveFinish(success: false);
			EndAction(success: false);
		}
	}
}
