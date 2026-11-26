using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Utility")]
[Icon("Wait", false, "")]
public class Wait : ActionTask
{
	public BBParameter<float> waitTime = 1f;

	public CompactStatus finishStatus = CompactStatus.Success;

	protected override string info => $"Wait {waitTime} sec.";

	protected override void OnUpdate()
	{
		if (elapsedTime >= waitTime.value)
		{
			EndAction(finishStatus == CompactStatus.Success);
		}
	}
}
