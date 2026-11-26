using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("接收玩法子物件完成玩法消息", 0)]
[Category("世界/玩法")]
[Description("接收到子物件完成玩法消息，子物件玩法消息结束后接受自身事件消息")]
public class OnEntityChildPuzzleEndTrigger : WorldEventNode
{
	private FlowOutput m_outFlow;

	private FlowOutput m_allFlow;

	private FlowOutput m_otherFlow;

	private AliveEntity compEntity;

	public BBParameter<int> m_blankParam = 0;

	[Name("判定EventId", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public BBParameter<int> m_blankCheckId = 0;

	protected override void RegisterPorts()
	{
		m_outFlow = AddFlowOutput("OnceEvent");
		m_allFlow = AddFlowOutput("AllComplete");
		m_otherFlow = AddFlowOutput("OtherEvent");
		AddValueOutput("Complete Entity", () => compEntity);
	}

	protected override void OnStop()
	{
		PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
	}

	protected override void OnStart()
	{
		PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
	}
}
