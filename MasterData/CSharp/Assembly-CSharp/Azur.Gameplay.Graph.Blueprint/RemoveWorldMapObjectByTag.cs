using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据CommonTag删除地图对象", 0)]
[Category("世界/通用/大世界")]
[Description("根据地图对象CommonTag删除地图对象")]
public class RemoveWorldMapObjectByTag : WorldFlowNode
{
	public ValueInput<int> m_CommonTag;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_CommonTag = AddValueInput<int>("地图对象CommonTag");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow f)
	{
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(AzurWorld.Instance.CurWorldId);
		if (worldMapsByCityId == null)
		{
			m_FlowOutput.Call(f);
			return;
		}
		foreach (int item in worldMapsByCityId)
		{
			if (TDWorldmapTable.GetData(item, AzurWorld.Instance.CurWorldId).GetCommonTagList.Contains(m_CommonTag.value))
			{
				AzurWorld.service.map.MarkObjectActiveState(item, isActive: false);
			}
		}
		m_FlowOutput.Call(f);
	}
}
