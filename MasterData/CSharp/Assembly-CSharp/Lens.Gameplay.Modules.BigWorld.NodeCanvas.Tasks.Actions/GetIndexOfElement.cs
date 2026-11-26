using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard/Lists")]
public class GetIndexOfElement<T> : ActionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<List<T>> targetList;

	public BBParameter<T> targetElement;

	[BlackboardOnly]
	public BBParameter<int> saveIndexAs;

	protected override void OnExecute()
	{
		saveIndexAs.value = targetList.value.IndexOf(targetElement.value);
		EndAction(success: true);
	}
}
