using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Blackboard/Lists")]
[Description("Check if an element is contained in the target list")]
public class ListContainsElement<T> : ConditionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<List<T>> targetList;

	public BBParameter<T> checkElement;

	protected override string info => targetList?.ToString() + " contains " + checkElement;

	protected override bool OnCheck()
	{
		return targetList.value.Contains(checkElement.value);
	}
}
