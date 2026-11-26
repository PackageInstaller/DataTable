using Azur.Gameplay.Core;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 发送内部事件", 0)]
[Category("世界/玩法")]
[Description("通用玩法，向其它模块发送内部事件")]
public class PlayableSendCustomEvent : WorldFlowNode
{
	private FlowOutput m_Out;

	private FlowInput m_OnTriggerEnter;

	[Name("接收模块", 0)]
	[GatherPortsCallback]
	public PlayableTargetType m_TargetType;

	[Name("新玩法结构事件名", 0)]
	[ShowIf("m_UsingNewTypePlayable", 1, false)]
	public BBParameter<EPlayableEvent> m_NewTypeEvent;

	[Name("事件ID", 0)]
	private ValueInput<int> m_ValueEventId;

	private ValueInput<int> m_DataInt;

	private ValueInput<float> m_DataFloat;

	private ValueInput<string> m_DataStr;

	private ValueInput<PlayableObject> m_ValuePlayableObject;

	private ValueInput<int> m_ValuePlayableObjectIndex;

	private ValueInput<string> m_ValuePlayableObjectTag;

	public override string name => "通用玩法 发送内部事件【" + m_TargetType.ToName() + "】";

	private bool m_UsingNewTypePlayable => m_OnTriggerEnter.isConnected;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_OnTriggerEnter = AddFlowInput("玩法新结构用", OnNewTypeFlowInput);
		if (m_TargetType == PlayableTargetType.PlayableObject)
		{
			m_ValuePlayableObject = AddValueInput<PlayableObject>("PlayableObject");
			m_ValuePlayableObjectIndex = AddValueInput<int>("Index").SetDefaultAndSerializedValue(-1);
			m_ValuePlayableObjectTag = AddValueInput<string>("Tag");
		}
		m_ValueEventId = AddValueInput<int>("EventId");
		m_DataInt = AddValueInput<int>("DataInt");
		m_DataFloat = AddValueInput<float>("DataFloat");
		m_DataStr = AddValueInput<string>("DataStr");
		m_Out = AddFlowOutput("Out");
	}

	private void OnNewTypeFlowInput(Flow flow)
	{
		DispatchEvent();
	}

	private bool DispatchEvent()
	{
		AzurWorld.PlayableUnitMgr.Dispatch(m_NewTypeEvent.value, VarList.Get() < m_DataInt.value < m_DataFloat.value < (m_DataStr.value ?? ""));
		return true;
	}

	private void OnFlowInput(Flow flow)
	{
		if (graphTarget != null && PlayableGraphHelper.TryGetPlayableUnit(graphTarget, out var _, out var _))
		{
			int index = 0;
			PlayableObject playableObj = null;
			string text = "";
			if (m_TargetType == PlayableTargetType.PlayableObject)
			{
				index = m_ValuePlayableObjectIndex.value;
				playableObj = m_ValuePlayableObject?.value;
				text = m_ValuePlayableObjectTag.value;
			}
			PlayableGraphHelper.PlayableTriggerEvent(graphTarget, m_TargetType, m_ValueEventId.value, index, m_DataInt.value, m_DataStr.value, m_DataFloat.value, playableObj, text);
			m_Out.Call(flow);
		}
	}
}
