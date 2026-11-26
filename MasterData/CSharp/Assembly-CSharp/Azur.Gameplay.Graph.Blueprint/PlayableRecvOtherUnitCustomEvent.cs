using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 接收其他玩法消息", 0)]
[Category("世界/玩法")]
[Description("通用玩法，接收其他玩法消息")]
public class PlayableRecvOtherUnitCustomEvent : WorldEventNode
{
	private FlowInput m_In;

	private FlowOutput m_Out;

	[Name("事件ID", 0)]
	private ValueInput<int> m_ValueEventId;

	private PlayableObjectData m_DataParam;

	protected override void RegisterPorts()
	{
		m_In = AddFlowInput("In", OnFlowInput);
		AddFlowInput("停止接收事件", OnStopReceiveFlowInput);
		m_ValueEventId = AddValueInput<int>("EventId");
		m_Out = AddFlowOutput("Out");
		AddValueOutput("FromId", () => m_DataParam?.fromId ?? 0);
		AddValueOutput("DataInt", () => m_DataParam?.dataInt ?? 0);
		AddValueOutput("DataFloat", () => m_DataParam?.dataFloat ?? 0f);
		AddValueOutput("DataStr", () => m_DataParam?.dataStr ?? "");
	}

	private void OnFlowInput(Flow flow)
	{
		if (graphTarget != null)
		{
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (playableUnit == null)
			{
				MJLog.LogError("PlayableUnit is null");
				return;
			}
			if (playableUnit.node == null)
			{
				MJLog.LogError("PlayableUnitNode is null");
				return;
			}
			playableUnit.node.RemoveOnOtherUnitCustomEvent(OnOtherUnitCustomEvent);
			playableUnit.node.AddOnOtherUnitCustomEvent(OnOtherUnitCustomEvent);
		}
	}

	private void OnStopReceiveFlowInput(Flow flow)
	{
		UnregisterCallbacks();
	}

	protected override void OnStart()
	{
		if (!m_In.isConnected)
		{
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (playableUnit != null && playableUnit.node != null)
			{
				playableUnit.node.RemoveOnOtherUnitCustomEvent(OnOtherUnitCustomEvent);
				playableUnit.node.AddOnOtherUnitCustomEvent(OnOtherUnitCustomEvent);
			}
		}
	}

	protected override void OnStop()
	{
		UnregisterCallbacks();
	}

	private void UnregisterCallbacks()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.RemoveOnOtherUnitCustomEvent(OnOtherUnitCustomEvent);
		}
	}

	private void OnOtherUnitCustomEvent(int eventId, PlayableObjectData objData)
	{
		if (m_ValueEventId.value == eventId)
		{
			m_DataParam = objData;
			m_Out.Call(Flow.New);
		}
	}
}
