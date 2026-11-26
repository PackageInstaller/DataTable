using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("随机事件注册Entity", 0)]
[Category("世界/随机事件")]
[Description("随机事件注册Entity，如果Entity被删除了，随机事件销毁")]
public class RegisterRandomEventEntityFlowNode : WorldFlowNode
{
	[Name("目标EntityId列表", 0)]
	public ValueInput<List<int>> m_EntityIdList;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_EntityIdList = AddValueInput<List<int>>("entity id列表");
		AddFlowInput("注册", OnRegisterInput);
		AddFlowInput("取消", OnUnregisterInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnRegisterInput(Flow flow)
	{
		int blackBoardValue = GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "eventId");
		AzurWorld.RandomEvtMgr.RegisterEventEntityIDs(blackBoardValue, m_EntityIdList.value);
		m_FlowOutput.Call(flow);
	}

	private void OnUnregisterInput(Flow flow)
	{
		int blackBoardValue = GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "eventId");
		AzurWorld.RandomEvtMgr.UnregisterEventEntityIDs(blackBoardValue, m_EntityIdList.value);
		m_FlowOutput.Call(flow);
	}
}
