using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 Worldmap坐标覆写黑板", 0)]
[Category("世界/玩法")]
[Description("worldmap配置拿坐标")]
public class PlayableWorldmapPosOverwrite : WorldFlowNode
{
	[Name("列表名称", 0)]
	public BBParameter<string> m_ListName;

	[Name("坐标点数量", 0)]
	[ExposeField]
	[GatherPortsCallback]
	public int m_PointCount = 1;

	[Name("黑板Key列表", 0)]
	public List<BBParameter<string>> m_BlackboardKeys = new List<BBParameter<string>>();

	private FlowInput m_FlowInput;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_SuccessOutput = AddFlowOutput("Success");
		m_FailOutput = AddFlowOutput("Fail");
		while (m_BlackboardKeys.Count < m_PointCount)
		{
			m_BlackboardKeys.Add(new BBParameter<string>());
		}
		while (m_BlackboardKeys.Count > m_PointCount)
		{
			m_BlackboardKeys.RemoveAt(m_BlackboardKeys.Count - 1);
		}
	}

	private void OnFlowInput(Flow f)
	{
		if (entity == null || entity.entity == null)
		{
			m_FailOutput.Call(f);
			return;
		}
		if (!(entity.entity is WorldEntity worldEntity))
		{
			m_FailOutput.Call(f);
			return;
		}
		if (worldEntity.worldData.worldMapId <= 0)
		{
			m_FailOutput.Call(f);
			return;
		}
		ulong worldUnitId = worldEntity.worldData.worldUnitId;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit == null)
		{
			m_FailOutput.Call(f);
			return;
		}
		WorldUnitWorldPointListComponent component = worldUnit.GetComponent<WorldUnitWorldPointListComponent>();
		if (component == null)
		{
			m_FailOutput.Call(f);
			return;
		}
		string text = ((m_ListName != null) ? m_ListName.value : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			m_FailOutput.Call(f);
			return;
		}
		List<Vector3> pointList = component.GetPointList(text);
		if (pointList == null || pointList.Count == 0)
		{
			m_FailOutput.Call(f);
			return;
		}
		for (int i = 0; i < m_PointCount && i < m_BlackboardKeys.Count; i++)
		{
			string text2 = m_BlackboardKeys.get_Item(i)?.value;
			if (!string.IsNullOrEmpty(text2) && i < pointList.Count)
			{
				graph.blackboard.SetVariableValue(text2, pointList.get_Item(i));
			}
		}
		m_SuccessOutput.Call(f);
	}
}
