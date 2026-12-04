using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot BATA_MoveToLittleTime", 0)]
[Category("行为树/Bot")]
public class BATA_MoveToLittleTime : BT_ActionTask
{
	public BBParameter<Vector3> moveGoal;

	private bool isFind;

	public BBParameter<float> waitTime = 1f;

	public CompactStatus finishStatus = CompactStatus.Success;

	protected override void OnExecute()
	{
		isFind = false;
		if (Context.OwnerEntity != null)
		{
			Context.AICommand.ClearNavMeshPath();
			isFind = Context.AICommand.ComputePath(moveGoal.value.ToFloat3(), out var _);
			_ = isFind;
		}
		if (!isFind)
		{
			EndAction(isFind);
		}
	}

	protected override void OnUpdate()
	{
		if (!Context.AICommand.HasPath())
		{
			EndAction(finishStatus == CompactStatus.Success);
		}
		if (elapsedTime >= waitTime.value)
		{
			EndAction(finishStatus == CompactStatus.Success);
		}
	}
}
