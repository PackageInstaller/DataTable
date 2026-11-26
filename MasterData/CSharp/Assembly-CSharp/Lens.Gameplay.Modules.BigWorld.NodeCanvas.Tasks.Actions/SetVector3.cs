using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
[Description("Set a blackboard Vector3 variable")]
public class SetVector3 : ActionTask
{
	[BlackboardOnly]
	public BBParameter<Vector3> valueA;

	public OperationMethod operation;

	public BBParameter<Vector3> valueB;

	public bool perSecond;

	protected override string info => string.Format("{0} {1} {2}{3}", valueA, OperationTools.GetOperationString(operation), valueB, perSecond ? " Per Second" : "");

	protected override void OnExecute()
	{
		valueA.value = OperationTools.Operate(valueA.value, valueB.value, operation, perSecond ? Time.deltaTime : 1f);
		EndAction();
	}
}
