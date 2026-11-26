using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World")]
[Name("检测大世界对象是否完成", 0)]
[Description("检测大世界对象是否完成")]
public class CheckWorldObjectComplete : BaseConditionTask
{
	protected override bool OnCondition()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			return StoreManager.GetStore<PlayableStore>().CheckIsCompleted((uint)playableUnit.id);
		}
		return GraphHelper.GetGraphContinerComplate(entity, graphTarget);
	}
}
