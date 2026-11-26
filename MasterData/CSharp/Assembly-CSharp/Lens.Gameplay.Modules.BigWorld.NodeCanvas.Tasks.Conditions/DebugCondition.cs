using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Utility")]
[Description("Simply use to debug return true or false by inverting the condition if needed")]
public class DebugCondition : ConditionTask
{
	protected override bool OnCheck()
	{
		return false;
	}
}
