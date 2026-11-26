using Azur.Gameplay.World;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("获取指定WorldMapID的完成状态")]
[Name("获取指定WorldMapID的完成状态", 0)]
public class CheckWorldMapIdComplete : BaseConditionTask
{
	public BBParameter<int> worldMapId;

	protected override bool OnCondition()
	{
		return WorldMapHelper.GetWorldMapStateComplete(worldMapId.value);
	}
}
