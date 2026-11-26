using Azur.Gameplay.Core;
using Azur.Gameplay.CulTrial;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("养成试炼设置难度系数", 0)]
[Category("世界/养成试炼")]
[Description("传入难度系数字符串和总波数，发送事件让养成试炼模块保存该值")]
public class CulTrialSetDifficultyFactorNode : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		ValueInput<string> factor = AddValueInput<string>("难度系数");
		ValueInput<int> totalWave = AddValueInput<int>("总波数");
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			AzurWorld.culTrialMgr.DispatchEvent(ECulTrialEvent.CulTrialSetDifficultyFactor, VarList.Get() < (factor.value ?? string.Empty) < totalWave.value);
			status = Status.Success;
			o.Call(f);
		});
	}
}
