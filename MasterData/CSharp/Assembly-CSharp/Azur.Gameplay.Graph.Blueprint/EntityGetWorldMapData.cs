using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取entity的worldMapData", 0)]
[Category("世界/通用/entity")]
[Description("通过entity获取到worldMap的配置数据")]
public class EntityGetWorldMapData : WorldFlowNode
{
	private EntityInput<EntityHandle> m_Entity;

	private int m_WorldMapId;

	protected override void RegisterPorts()
	{
		m_Entity = AddEntityInput<EntityHandle>("InputEntity");
		AddValueOutput("WorldMapId", () => m_WorldMapId);
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			if (m_Entity == null || m_Entity.value == null || m_Entity.value.entity == null)
			{
				o.Call(f);
			}
			else if (!(m_Entity.value.entity is WorldEntity worldEntity))
			{
				o.Call(f);
			}
			else
			{
				m_WorldMapId = worldEntity.worldData.worldMapId;
				o.Call(f);
			}
		});
	}
}
