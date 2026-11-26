using System.Collections.Generic;
using Azur.Gameplay.Dungeon;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通过tag创建worldMap", 0)]
[Category("世界/副本")]
[Description("通过tag筛选创建的worldMap")]
public class DungeonCreateWorldMapByTag : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		ValueInput<int> tag = AddValueInput<int>("筛选标签");
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			IDungeonManager dungeonMgr = AzurWorld.DungeonMgr;
			if (tag != null && tag.value > 0)
			{
				List<int> list = ListPool2<int>.Get();
				list.Add(tag.value);
				dungeonMgr.CreateWorldMapByTag(list);
				list.Clear();
				ListPool2<int>.Release(list);
				status = Status.Success;
				o.Call(f);
			}
			else
			{
				status = Status.Failure;
				o.Call(f);
			}
		});
	}
}
