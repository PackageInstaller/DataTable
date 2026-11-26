using System;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas;

public class FlowOutput : Port
{
	private FlowInput TargetFlowInput;

	public override Type type => typeof(Flow);

	public event FlowHandler pointer;

	public FlowOutput(FlowNode parent, string name, string ID)
		: base(parent, name, ID)
	{
	}

	public void Call(Flow f)
	{
		if (pointer != null && parent.graph.isRunning)
		{
			f.ticks++;
			pointer(f);
		}
	}

	public void BindTo(FlowInput target)
	{
		pointer = target.pointer;
		TargetFlowInput = target;
	}

	public void Append(FlowHandler callback)
	{
		pointer += callback;
	}

	public void UnBind()
	{
		pointer = null;
	}
}
