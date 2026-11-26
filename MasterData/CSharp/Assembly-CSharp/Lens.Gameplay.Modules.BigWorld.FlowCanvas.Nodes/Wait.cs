using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Time")]
[Description("Wait for a certain amount of time before continueing")]
public class Wait : LatentActionNode<float>
{
	public float timeLeft { get; private set; }

	public float normalized { get; private set; }

	public override IEnumerator Invoke(float time = 1f)
	{
		timeLeft = time;
		while (timeLeft > 0f)
		{
			timeLeft = time - parentNode.elapsedTime;
			timeLeft = Mathf.Max(timeLeft, 0f);
			normalized = timeLeft / time;
			yield return null;
		}
	}
}
