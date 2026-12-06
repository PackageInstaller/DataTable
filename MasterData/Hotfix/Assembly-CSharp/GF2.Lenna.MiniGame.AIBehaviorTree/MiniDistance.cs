using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class MiniDistance : MiniAction
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The first Vector3")]
	public SharedVector3 firstVector3;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The second Vector3")]
	public SharedVector3 secondVector3;

	[RequiredField]
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The distance")]
	public SharedFloat storeResult;

	public override TaskStatus OnUpdate()
	{
		storeResult.Value = Vector3.Distance(firstVector3.Value, secondVector3.Value);
		return TaskStatus.Success;
	}

	public override void OnReset()
	{
		firstVector3 = Vector3.zero;
		secondVector3 = Vector3.zero;
		storeResult = 0f;
	}
}
