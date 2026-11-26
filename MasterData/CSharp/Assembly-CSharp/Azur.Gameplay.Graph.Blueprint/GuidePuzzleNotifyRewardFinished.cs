using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("领路玩法 通知领奖完成", 0)]
[Category("世界/玩法")]
[Description("领路玩法（元素小鸟） 通知领奖完成")]
public class GuidePuzzleNotifyRewardFinished : WorldFlowNode
{
	[Name("目标点对象Tag", 0)]
	public BBParameter<string> targetTag = "target";

	[Name("引路者对象Tag", 0)]
	public BBParameter<string> navigatorTag = "navigator";

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		DoWork();
		m_FlowOutput.Call(flow);
	}

	private void DoWork()
	{
		if (targetTag != null && navigatorTag != null)
		{
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (playableUnit != null && playableUnit.TryGetFirstPlayableObject(targetTag.value, out var _) && playableUnit.TryGetFirstPlayableObject(navigatorTag.value, out var target2) && target2 is PlayableObjectSpawner { sealedUnit: GuideNavigatorUnit sealedUnit })
			{
				sealedUnit.OnRewardFinished();
			}
		}
	}
}
