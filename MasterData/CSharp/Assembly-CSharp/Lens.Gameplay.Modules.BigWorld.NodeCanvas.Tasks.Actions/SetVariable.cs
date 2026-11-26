using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
public class SetVariable<T> : ActionTask
{
	[BlackboardOnly]
	public BBParameter<T> valueA;

	public BBParameter<T> valueB;

	protected override string info => valueA?.ToString() + " = " + valueB;

	protected override void OnExecute()
	{
		valueA.value = valueB.value;
		EndAction();
	}
}
