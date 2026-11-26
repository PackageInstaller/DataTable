using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.Dungeon.Runtime.Datas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("副本状态改变事件", 0)]
[Category("世界/副本")]
[Description("监听副本状态变更事件")]
public class DungeonStatusChangeEvent : WorldEventNode
{
	public DungeonGraphData.EDungeonGraphStatus EDungeonStatus;

	private FlowOutput m_outFlow;

	private int m_WorldMapId;

	private int m_WorldId;

	private int m_stage;

	protected override void RegisterPorts()
	{
		m_outFlow = AddFlowOutput("out");
		AddValueOutput("阶段", () => m_stage);
		AddValueOutput("WorldMapId", () => m_WorldMapId);
		AddValueOutput("WorldId", () => m_WorldId);
	}

	protected override void OnStart()
	{
		graph.RegisterGraphInternalEvent(OnDungeonStatusChange);
	}

	protected override void OnStop()
	{
		graph.UnRegisterGraphInternalEvent(OnDungeonStatusChange);
	}

	private void OnDungeonStatusChange(IInternalEvent data)
	{
		if (data is DungeonGraphData.DungeonGraphInternalEventData dungeonGraphInternalEventData && EDungeonStatus == dungeonGraphInternalEventData.dungeonStatus)
		{
			m_stage = dungeonGraphInternalEventData.dungeonStage;
			m_WorldMapId = dungeonGraphInternalEventData.worldObjId;
			m_WorldId = dungeonGraphInternalEventData.worldId;
			m_outFlow.Call(default);
		}
	}
}
