using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard/Lists")]
public class ShuffleList : ActionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<IList> targetList;

	protected override void OnExecute()
	{
		IList value = targetList.value;
		for (int num = value.Count - 1; num > 0; num--)
		{
			int index = (int)Mathf.Floor(Random.value * (float)(num + 1));
			object value2 = value.get_Item(num);
			value.set_Item(num, value.get_Item(index));
			value.set_Item(index, value2);
		}
		EndAction();
	}
}
