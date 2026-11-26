using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Utility")]
public class DebugDrawLine : ActionTask
{
	public BBParameter<Vector3> from;

	public BBParameter<Vector3> to;

	public Color color = Color.white;

	public float timeToShow = 0.1f;

	protected override void OnExecute()
	{
		Debug.DrawLine(from.value, to.value, color, timeToShow);
		EndAction(success: true);
	}
}
