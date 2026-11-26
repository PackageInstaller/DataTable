using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Entity")]
[Name("Entity配置名称", 0)]
[Description("根据Entity的Config获取单位的配置名称")]
public class GetEntityConfigName : PureFunctionNode<string, EntityHandle>
{
	public override string Invoke(EntityHandle entity)
	{
		if (entity == null)
		{
			entity = parentNode.graph.entity;
		}
		return entity.GetEntity<AliveEntity>().data.configName;
	}
}
