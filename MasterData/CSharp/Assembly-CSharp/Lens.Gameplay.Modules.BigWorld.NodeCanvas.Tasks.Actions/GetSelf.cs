using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
[Description("Stores the agent gameobject on the blackboard.")]
public class GetSelf : ActionTask
{
	[BlackboardOnly]
	public BBParameter<GameObject> saveAs;

	protected override void OnExecute()
	{
		saveAs.value = agent?.gameObject;
		EndAction(success: true);
	}
}
