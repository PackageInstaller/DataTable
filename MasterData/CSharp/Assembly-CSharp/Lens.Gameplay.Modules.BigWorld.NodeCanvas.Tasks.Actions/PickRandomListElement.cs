using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard/Lists")]
public class PickRandomListElement<T> : ActionTask
{
	[RequiredField]
	public BBParameter<List<T>> targetList;

	public BBParameter<T> saveAs;

	protected override string info => $"{saveAs} = Random From {targetList}";

	protected override void OnExecute()
	{
		if (targetList.value.Count <= 0)
		{
			EndAction(success: false);
			return;
		}
		saveAs.value = targetList.value.get_Item(Random.Range(0, targetList.value.Count));
		EndAction(success: true);
	}
}
