using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Blackboard")]
public class DotVector : ActionTask
{
	public BBParameter<Vector3> vector1;

	public BBParameter<Vector3> vector2;

	public BBParameter<float> result;

	protected override void OnExecute()
	{
		result.value = Vector3.Dot(vector1.value, vector2.value);
		EndAction(success: true);
	}
}
