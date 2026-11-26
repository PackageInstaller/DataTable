using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通过tags显隐worldMap", 0)]
[Category("世界/副本")]
[Description("通过tags筛选显隐的worldMap")]
public class DungeonSetVisibleNode : WorldFlowNode
{
	private ValueInput<string> tags;

	private ValueInput<bool> visible;

	private FlowOutput m_Output;

	private Flow m_Flow;

	protected override void RegisterPorts()
	{
		m_Output = AddFlowOutput("Out");
		tags = AddValueInput<string>("标签列表");
		visible = AddValueInput<bool>("是否显示");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow flow)
	{
		status = Status.Running;
		IDungeonManager dungeonMgr = AzurWorld.DungeonMgr;
		List<int> list = new List<int>();
		if (tags.value == null || string.IsNullOrEmpty(tags.value))
		{
			m_Output.Call(flow);
			status = Status.Error;
			return;
		}
		tags.value.ToListInt(list);
		if (list.Count == 0)
		{
			m_Output.Call(flow);
			status = Status.Error;
		}
		else
		{
			dungeonMgr.SetWorldVisibleByTag(list, visible.value);
			status = Status.Success;
			m_Output.Call(flow);
		}
	}
}
