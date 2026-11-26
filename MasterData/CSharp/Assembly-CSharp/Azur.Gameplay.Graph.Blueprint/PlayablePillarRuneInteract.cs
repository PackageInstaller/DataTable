using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("符文石柱 符文交互", 0)]
[Category("世界/玩法")]
[Description("符文石柱 符文交互")]
public class PlayablePillarRuneInteract : WorldEventNode
{
	[Name("玩法状态", 0)]
	public BBParameter<PillarRuneData> dataCenter;

	[Name("交互Entity", 0)]
	public BBParameter<int> interactEntityId;

	private bool m_IsAllSuccess;

	private int m_TargetId;

	private FlowOutput o_Success;

	private FlowOutput o_Invalid;

	private FlowOutput o_Fail;

	protected override void RegisterPorts()
	{
		AddFlowInput("交互", OnInteract);
		AddFlowOutput("交互成功");
		AddFlowOutput("无效操作");
		AddFlowOutput("失败重置");
		AddValueOutput("全部交互成功", () => m_IsAllSuccess);
		AddValueOutput("交互对象Index", () => m_TargetId);
	}

	private void OnInteract(Flow flow)
	{
		(PillarRuneInteractResult, bool, int) tuple = dataCenter.value.OnRuneInteract(interactEntityId.value);
		m_IsAllSuccess = tuple.Item2;
		m_TargetId = tuple.Item3;
		switch (tuple.Item1)
		{
		case PillarRuneInteractResult.Success:
			o_Success.Call(flow);
			break;
		case PillarRuneInteractResult.InValid:
			o_Invalid.Call(flow);
			break;
		case PillarRuneInteractResult.Fail:
			o_Fail.Call(flow);
			break;
		}
	}
}
