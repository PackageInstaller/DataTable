using Azur.Gameplay.Core;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Category("世界/通用/事件")]
public class OnAzurGraphEvent : WorldEventNode
{
	[GatherPortsCallback]
	[Name("事件类型", 0)]
	public EGraphSendEventType eventType;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_FlowOutput = AddFlowOutput("Out");
		OnRegisterPorts();
	}

	protected virtual void OnRegisterPorts()
	{
	}

	protected override void OnStart()
	{
		graph.RegisterGraphSendEvent(eventType, SendCallback);
	}

	protected override void OnStop()
	{
		graph.UnRegisterGraphSendEvent(eventType, SendCallback);
	}

	private void SendCallback(EGraphSendEventType eventType, VarList varList)
	{
		if (this.eventType == eventType)
		{
			OnSendCallback(varList);
		}
		m_FlowOutput.Call(default);
	}

	protected virtual void OnSendCallback(VarList varList)
	{
	}
}
