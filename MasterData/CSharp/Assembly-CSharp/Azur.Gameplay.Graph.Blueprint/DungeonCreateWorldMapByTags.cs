using System.Collections.Generic;
using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通过tags创建worldMap", 0)]
[Category("世界/副本")]
[Description("通过tags筛选创建的worldMap")]
public class DungeonCreateWorldMapByTags : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		ValueInput<List<int>> tags = AddValueInput<List<int>>("筛选标签列表");
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			IDungeonManager dungeonMgr = AzurWorld.DungeonMgr;
			if (tags != null)
			{
				List<int> value = tags.value;
				if (value != null && value.Count > 0)
				{
					dungeonMgr.CreateWorldMapByTag(tags.value);
					status = Status.Success;
					o.Call(f);
					return;
				}
			}
			status = Status.Failure;
			o.Call(f);
		});
	}
}
