using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World/Entity/Condition")]
[Name("检测是否有子树配置", 0)]
[Description("检测该Entity是否有指定节点Id的子树配置")]
public class CheckWorldAiSubTreeConfig : BaseConditionTask
{
	[Name("节点Id", 0)]
	public BBParameter<int> nodeId = 102;

	protected override bool OnCondition()
	{
		return (entity?.GetEntity<WorldEntity>()?.worldData).HasWorldAiSubTree(nodeId.value);
	}
}
