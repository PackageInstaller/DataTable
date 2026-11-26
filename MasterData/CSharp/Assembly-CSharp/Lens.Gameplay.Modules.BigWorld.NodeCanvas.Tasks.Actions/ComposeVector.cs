using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
[Description("Create a new Vector out of 3 floats and save it to the blackboard")]
public class ComposeVector : ActionTask
{
	public BBParameter<float> x;

	public BBParameter<float> y;

	public BBParameter<float> z;

	[BlackboardOnly]
	public BBParameter<Vector3> saveAs;

	protected override string info => "New Vector as " + saveAs;

	protected override void OnExecute()
	{
		saveAs.value = new Vector3(x.value, y.value, z.value);
		EndAction();
	}
}
