using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("获取Entity", 0)]
[Category("WorldNodes/Functions/Entity")]
[Description("获取Entity")]
public class GetEntity : FlowNode
{
	[Name("EntityId", 0)]
	public ValueInput<int> m_EntityId;

	protected override void RegisterPorts()
	{
		m_EntityId = AddValueInput<int>("EntityId");
		AddValueOutput("Entity", GetEntityById);
	}

	private EntityHandle GetEntityById()
	{
		return EntityManager.GetEntity(m_EntityId.value);
	}

	public override void OnGraphStoped()
	{
		base.OnGraphStoped();
	}
}
