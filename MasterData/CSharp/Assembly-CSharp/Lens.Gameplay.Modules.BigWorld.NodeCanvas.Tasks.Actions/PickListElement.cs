using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard/Lists")]
public class PickListElement<T> : ActionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<List<T>> targetList;

	public BBParameter<int> index;

	[BlackboardOnly]
	public BBParameter<T> saveAs;

	protected override string info => $"{saveAs} = {targetList} [{index}]";

	protected override void OnExecute()
	{
		if (index.value < 0 || index.value >= targetList.value.Count)
		{
			EndAction(success: false);
			return;
		}
		saveAs.value = targetList.value.get_Item(index.value);
		EndAction(success: true);
	}
}
