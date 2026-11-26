using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取worldMap属性", 0)]
[Category("世界/通用/entity")]
[Description("通过worldMapId获取到worldMap的属性")]
public class GetEntityDataByEntityId : WorldFlowNode
{
	private IReadOnlyList<int> m_tagList = new List<int>();

	private int m_WorldMapId;

	protected override void RegisterPorts()
	{
		ValueInput<int> worldMapId = AddValueInput<int>("WorldMapId");
		ValueInput<int> worldId = AddValueInput<int>("WorldId");
		FlowOutput o = AddFlowOutput("Out");
		AddValueOutput("WorldMapId", () => m_WorldMapId);
		AddValueOutput("CommonTag", () => m_tagList);
		AddFlowInput("In", (Flow f) =>
		{
			TDWorldmap data = TDWorldmapTable.GetData(worldMapId.value, worldId.value);
			if (data == null)
			{
				o.Call(f);
			}
			else if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId) == null)
			{
				o.Call(f);
			}
			else
			{
				m_WorldMapId = worldMapId.value;
				m_tagList = data.GetCommonTagList;
				o.Call(f);
			}
		});
	}
}
