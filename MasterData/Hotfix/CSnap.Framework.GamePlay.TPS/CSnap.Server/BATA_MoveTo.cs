using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot BATA_MoveTo", 0)]
[Category("行为树/Bot")]
public class BATA_MoveTo : BT_ActionTask
{
	public BBParameter<Vector3> moveGoal;

	private bool isFind;

	protected override void OnExecute()
	{
		isFind = false;
		if (Context.OwnerEntity != null)
		{
			Context.AICommand.ClearNavMeshPath();
			isFind = Context.AICommand.ComputePath(moveGoal.value.ToFloat3(), out var _);
			_ = isFind;
		}
		EndAction(isFind);
	}
}
