using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("(通用)删除地图对象", 0)]
[Category("世界/通用/副本")]
[Description("(通用)删除副本内地图对象，仅在副本内生效；worldMapId、spawnerId、CommonTag配了值即参与删除，取合集")]
public class CommonRemoveWorldMapObjectNode : WorldFlowNode
{
	private ValueInput<int> m_WorldMapId;

	private ValueInput<int> m_SpawnerId;

	private ValueInput<int> m_CommonTag;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_WorldMapId = AddValueInput<int>("worldMapId");
		m_SpawnerId = AddValueInput<int>("spawnerId");
		m_CommonTag = AddValueInput<int>("CommonTag");
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		status = Status.Running;
		if (!AzurWorld.proxyCenter.TryGetDungeonId(out var _))
		{
			status = Status.Failure;
			m_Out.Call(flow);
			return;
		}
		List<int> list = new List<int>();
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(AzurWorld.Instance.CurWorldId);
		if (worldMapsByCityId != null)
		{
			foreach (int item in worldMapsByCityId)
			{
				TDWorldmap data = TDWorldmapTable.GetData(item, AzurWorld.Instance.CurWorldId);
				if (!(data == null))
				{
					if (m_WorldMapId.value != 0 && item == m_WorldMapId.value)
					{
						list.Add(item);
					}
					else if (m_SpawnerId.value != 0 && data.spawnerId == m_SpawnerId.value)
					{
						list.Add(item);
					}
					else if (m_CommonTag.value != 0 && data.GetCommonTagList.Contains(m_CommonTag.value))
					{
						list.Add(item);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			status = Status.Failure;
			m_Out.Call(flow);
			return;
		}
		foreach (int item2 in list)
		{
			AzurWorld.service.map.MarkObjectActiveState(item2, isActive: false);
		}
		status = Status.Success;
		m_Out.Call(flow);
	}
}
