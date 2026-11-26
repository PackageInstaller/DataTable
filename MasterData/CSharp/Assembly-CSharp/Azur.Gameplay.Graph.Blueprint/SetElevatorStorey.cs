using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置电梯的层", 0)]
[Category("世界/世界物体")]
[Description("设置电梯的层")]
public class SetElevatorStorey : WorldFlowNode
{
	private FlowOutput m_Out;

	private ValueInput<int> m_ValueInt;

	private int m_Step;

	private Flow m_Flow;

	protected override void RegisterPorts()
	{
		m_ValueInt = AddValueInput<int>("电梯层");
		m_Out = AddFlowOutput("Out");
		AddValueOutput("步骤", () => m_Step);
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow flow)
	{
		if (entity.entity is WorldEntity worldEntity)
		{
			m_Flow = flow;
			CSWorldMapTakeElevator cSWorldMapTakeElevator = ProtoFactory.Get<CSWorldMapTakeElevator>();
			cSWorldMapTakeElevator.floor = (uint)m_ValueInt.value;
			cSWorldMapTakeElevator.objId = (uint)worldEntity.worldData.worldMapId;
			NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapTakeElevator, cSWorldMapTakeElevator, SendCallback);
		}
	}

	private void SendCallback(int errorCode, object msgData)
	{
		if (errorCode == 0)
		{
			if (msgData is SCWorldMapTakeElevator sCWorldMapTakeElevator)
			{
				m_Step = (int)sCWorldMapTakeElevator.obj.state_data.step;
			}
			m_Out.Call(m_Flow);
		}
	}
}
