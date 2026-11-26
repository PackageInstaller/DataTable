using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint.RotateRing;

[Color("007979")]
[Name("旋转石环机关 外部控制旋转节点", 0)]
[Category("世界/玩法")]
[Description("旋转石环机关 外部控制旋转")]
public class RotateRingCtrlNode : BasePlayableFlowNode
{
	private ValueInput<int> m_OtherRotateRingId;

	private ValueInput<int> m_OtherRotateCtrlId;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_OtherRotateRingId = AddValueInput<int>("控制旋转石环ID").SetDefaultAndSerializedValue(-1);
		m_OtherRotateCtrlId = AddValueInput<int>("控制旋转控制ID").SetDefaultAndSerializedValue(-1);
		m_Out = AddFlowOutput("Out");
		AddFlowInput("外部控制旋转开始", ExecRotate);
		AddValueOutput("控制旋转机关ID", () => m_OtherRotateCtrlId.value);
		AddValueOutput("控制旋转石环ID", () => m_OtherRotateRingId.value);
	}

	private void ExecRotate(Flow f)
	{
		if (m_OtherRotateCtrlId.value < 0 && m_OtherRotateRingId.value < 0)
		{
			MJLog.LogError("无法控制旋转，当前控制旋转机关ID和石环ID都未设置");
		}
		else
		{
			m_Out?.Call(f);
		}
	}
}
