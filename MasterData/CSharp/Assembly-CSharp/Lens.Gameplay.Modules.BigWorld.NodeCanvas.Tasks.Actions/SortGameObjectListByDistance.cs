using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard/Lists")]
[Description("Will sort the gameobjects in the target list by their distance to the agent (closer first) and save that list to the blackboard")]
public class SortGameObjectListByDistance : ActionTask<Transform>
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<List<GameObject>> targetList;

	[BlackboardOnly]
	public BBParameter<List<GameObject>> saveAs;

	public bool reverse;

	protected override string info => "Sort " + targetList?.ToString() + " by distance as " + saveAs;

	protected override void OnExecute()
	{
		saveAs.value = targetList.value.OrderBy((GameObject go) => Vector3.Distance(go.transform.position, agent.position)).ToList();
		if (reverse)
		{
			saveAs.value.Reverse();
		}
		EndAction();
	}
}
