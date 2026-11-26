using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 接收内部事件", 0)]
[Category("世界/玩法")]
[Description("通用玩法，接收其它模块发送的内部事件")]
public class PlayableRecvCustomEvent : WorldEventNode
{
	private FlowOutput m_Out;

	[Name("接收模块", 0)]
	[GatherPortsCallback]
	public PlayableTargetType m_TargetType;

	[Name("事件ID", 0)]
	private ValueInput<int> m_ValueEventId;

	private PlayableObjectData m_DataParam;

	private ValueInput<int> m_ValuePlayableObjectIndex;

	public override string name => "通用玩法 接收内部事件【" + m_TargetType.ToName() + "】";

	protected override void RegisterPorts()
	{
		if (m_TargetType == PlayableTargetType.PlayableObject)
		{
			m_ValuePlayableObjectIndex = AddValueInput<int>("Index");
		}
		m_ValueEventId = AddValueInput<int>("EventId");
		m_Out = AddFlowOutput("Out");
		AddValueOutput("FromIndex", () => m_DataParam?.fromId ?? (-2));
		AddValueOutput("DataInt", () => m_DataParam?.dataInt ?? 0);
		AddValueOutput("DataFloat", () => m_DataParam?.dataFloat ?? 0f);
		AddValueOutput("DataStr", () => m_DataParam?.dataStr ?? "");
	}

	protected override void OnStart()
	{
		PlayableGraphHelper.TryGetPlayableUnit(graphTarget, out var playableUnit, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.RemoveOnCustomEvent(OnCustomEvent);
			playableUnit.node.AddOnCustomEvent(OnCustomEvent);
		}
	}

	protected override void OnStop()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.RemoveOnCustomEvent(OnCustomEvent);
		}
	}

	private void OnCustomEvent(int toIndex, int eventId, PlayableObjectData objData)
	{
		if (m_ValueEventId.value == eventId && PlayableGraphHelper.GetTargetIndex(m_TargetType, graphTarget, (m_ValuePlayableObjectIndex != null) ? m_ValuePlayableObjectIndex.value : (-1), out var index) && index == toIndex)
		{
			m_DataParam = objData;
			m_Out.Call(Flow.New);
		}
	}
}
