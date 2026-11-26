using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Category("✫ Utility")]
[Description("Logs the value of a variable in the console")]
[Obsolete("Use Debug Log Text")]
public class DebugLogVariable : ActionTask
{
	[BlackboardOnly]
	public BBParameter<object> log;

	public BBParameter<string> prefix;

	public float secondsToRun = 1f;

	public CompactStatus finishStatus = CompactStatus.Success;

	protected override string info => "Log '" + log?.ToString() + "'" + ((secondsToRun > 0f) ? (" for " + secondsToRun + " sec.") : "");

	protected override void OnExecute()
	{
	}

	protected override void OnUpdate()
	{
		if (elapsedTime >= secondsToRun)
		{
			EndAction(finishStatus == CompactStatus.Success);
		}
	}
}
