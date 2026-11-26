using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard/Lists")]
public class SetListElement<T> : ActionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<List<T>> targetList;

	public BBParameter<int> index;

	public BBParameter<T> newValue;

	protected override void OnExecute()
	{
		if (index.value < 0 || index.value >= targetList.value.Count)
		{
			EndAction(success: false);
			return;
		}
		targetList.value.set_Item(index.value, newValue.value);
		EndAction(success: true);
	}
}
