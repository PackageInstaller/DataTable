using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
[Description("Set a blackboard float variable")]
public class SetFloat : ActionTask
{
	[BlackboardOnly]
	public BBParameter<float> valueA;

	public OperationMethod Operation;

	public BBParameter<float> valueB;

	public bool perSecond;

	protected override string info => string.Format("{0} {1} {2}{3}", valueA, OperationTools.GetOperationString(Operation), valueB, perSecond ? " Per Second" : "");

	protected override void OnExecute()
	{
		valueA.value = OperationTools.Operate(valueA.value, valueB.value, Operation, perSecond ? Time.deltaTime : 1f);
		EndAction(success: true);
	}
}
