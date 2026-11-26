using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("龙人转盘 当前块流动", 0)]
[Category("世界/玩法")]
[Description("当前块流动. 成功则播放特效, 失败则玩法终止")]
public class PlayableRotatePlateBlockFlow : WorldFlowNode
{
	[Name("玩法状态", 0)]
	public BBParameter<RotatePlateData> rotatePlateData;

	[Name("奖励数量", 0)]
	public BBParameter<int> rewardCount;

	private bool isReverse;

	private float flowTime;

	protected override void RegisterPorts()
	{
		FlowOutput success = AddFlowOutput("Success");
		FlowOutput fail = AddFlowOutput("Fail");
		AddValueOutput("IsReverse", () => isReverse);
		AddValueOutput("流动时间", () => flowTime);
		AddFlowInput("In", (Flow f) =>
		{
			if (rotatePlateData == null || rotatePlateData.GetValue() == null)
			{
				fail.Call(f);
			}
			else
			{
				bool flag = rotatePlateData.value.StartFlow(out var rewards, out isReverse, out flowTime);
				rewardCount.value = rewards;
				if (flag)
				{
					success.Call(f);
				}
				else
				{
					fail.Call(f);
				}
			}
		});
	}
}
