using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World")]
[Name("检测大世界对象当前状态", 0)]
[Description("检测大世界对象当前状态")]
public class CheckWorldObjectStateStep : BaseConditionTask
{
	[Name("当前状态", 0)]
	public BBParameter<int> stateStep;

	protected override bool OnCondition()
	{
		return GetState() == stateStep.value;
	}

	private int GetState()
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.stateStep ?? GraphHelper.GetGraphContinerState(entity, graphTarget);
	}
}
