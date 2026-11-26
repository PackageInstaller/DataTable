using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("获取Entity Id", 0)]
[Category("WorldNodes/Functions/Entity")]
[Description("获取Entity Id")]
public class GetEntityId : FlowNode
{
	[Name("Entity", 0)]
	public ValueInput<EntityHandle> m_Entity;

	protected override void RegisterPorts()
	{
		m_Entity = AddValueInput<EntityHandle>("Entity");
		AddValueOutput("Entity Id", GetEntityIdByEntity);
	}

	private int GetEntityIdByEntity()
	{
		return (m_Entity?.value?.entity?.data?.entityId).GetValueOrDefault();
	}
}
