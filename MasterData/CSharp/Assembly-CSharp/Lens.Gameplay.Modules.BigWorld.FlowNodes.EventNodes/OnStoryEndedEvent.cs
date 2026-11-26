using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

public class OnStoryEndedEvent : EventNode
{
	private FlowOutput o;

	protected override void RegisterPorts()
	{
		o = AddFlowOutput(" ");
	}

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryEnd, OnStoryEnd);
	}

	public override void OnGraphStoped()
	{
		base.OnGraphStoped();
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryEnd, OnStoryEnd);
	}

	private void OnStoryEnd(EStoryEvent id, VarList args)
	{
		o.Call(default);
	}
}
