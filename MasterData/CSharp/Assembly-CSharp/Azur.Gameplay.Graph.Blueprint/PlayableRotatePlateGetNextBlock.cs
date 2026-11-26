using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("龙人转盘 查找下一块", 0)]
[Category("世界/玩法")]
[Description("查找下一块. 成功则继续流动, 失败则玩法失败, 或流到中心玩法成功")]
public class PlayableRotatePlateGetNextBlock : WorldFlowNode
{
	[Name("玩法状态", 0)]
	public BBParameter<RotatePlateData> rotatePlateData;

	protected override void RegisterPorts()
	{
		FlowOutput next = AddFlowOutput("下一块");
		FlowOutput fail = AddFlowOutput("玩法失败");
		FlowOutput success = AddFlowOutput("玩法成功");
		AddFlowInput("In", (Flow f) =>
		{
			if (rotatePlateData == null || rotatePlateData.GetValue() == null)
			{
				success.Call(f);
			}
			else
			{
				switch (rotatePlateData.value.TryGetNextBlock())
				{
				case 1:
					rotatePlateData.value.isFlowing = true;
					next.Call(f);
					break;
				case 2:
					WorldAdapter.ShowFlyMsg(TDWordsTable.Get("task_interimbattle_title"));
					fail.Call(f);
					break;
				case 3:
					success.Call(f);
					break;
				default:
					rotatePlateData.value.isFlowing = false;
					WorldAdapter.ShowFlyMsg(TDWordsTable.Get("task_interimbattle_title"));
					fail.Call(f);
					break;
				}
			}
		});
	}
}
