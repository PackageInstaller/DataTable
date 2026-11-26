using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取养成试炼倒计时", 0)]
[Category("世界/养成试炼")]
[Description("获取养成试炼关卡的限制时间（秒），可作为输出传递给其他节点")]
public class CulTrialGetLimitTimeNode : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("LimitTime", GetLimitTime);
	}

	private int GetLimitTime()
	{
		return AzurWorld.culTrialMgr?.GetLimitTime() ?? 0;
	}
}
