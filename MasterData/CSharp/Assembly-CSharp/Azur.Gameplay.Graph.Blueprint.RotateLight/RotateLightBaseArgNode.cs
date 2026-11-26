using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint.RotateLight;

[Color("007979")]
[Name("光线机关 底座参数", 0)]
[Category("世界/玩法")]
[Description("光线机关 主模块：初始化，状态获取，旋转操作")]
public class RotateLightBaseArgNode : BasePlayableFlowNode
{
	[Name("底座参数", 0)]
	public BBParameter<RotateLightBaseNodeArg> m_BaseArg;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddValueOutput("底座参数", () => m_BaseArg.value);
	}
}
