using CSnap.Core;
using FlowCanvas.Nodes;

namespace CSnap.Client.Flows;

public class CallableActionNode_Custom : CallableActionNode
{
	public World mWorld { get; set; }

	public override void Invoke()
	{
	}
}
public class CallableActionNode_Custom<T> : CallableActionNode<T>
{
	protected World mWorld;

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
	}

	public override void Invoke(T a)
	{
	}
}
public class CallableActionNode_Custom<T1, T2> : CallableActionNode<T1, T2>
{
	protected World mWorld;

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
	}

	public override void Invoke(T1 a, T2 b)
	{
	}
}
public class CallableActionNode_Custom<T1, T2, T3> : CallableActionNode<T1, T2, T3>
{
	protected World mWorld;

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
	}

	public override void Invoke(T1 a, T2 b, T3 c)
	{
	}
}
