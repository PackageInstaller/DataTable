using System.Collections;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

public abstract class LatentActionNode : LatentActionNodeBase
{
	public abstract IEnumerator Invoke();

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(), f);
		});
	}
}
public abstract class LatentActionNode<T1> : LatentActionNodeBase
{
	public abstract IEnumerator Invoke(T1 a);

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		ValueInput<T1> p1 = node.AddValueInput<T1>(parameters[0].Name);
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(p1.value), f);
		});
	}
}
public abstract class LatentActionNode<T1, T2> : LatentActionNodeBase
{
	public abstract IEnumerator Invoke(T1 a, T2 b);

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		ValueInput<T1> p1 = node.AddValueInput<T1>(parameters[0].Name);
		ValueInput<T2> p2 = node.AddValueInput<T2>(parameters[1].Name);
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(p1.value, p2.value), f);
		});
	}
}
public abstract class LatentActionNode<T1, T2, T3> : LatentActionNodeBase
{
	public abstract IEnumerator Invoke(T1 a, T2 b, T3 c);

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		ValueInput<T1> p1 = node.AddValueInput<T1>(parameters[0].Name);
		ValueInput<T2> p2 = node.AddValueInput<T2>(parameters[1].Name);
		ValueInput<T3> p3 = node.AddValueInput<T3>(parameters[2].Name);
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(p1.value, p2.value, p3.value), f);
		});
	}
}
public abstract class LatentActionNode<T1, T2, T3, T4> : LatentActionNodeBase
{
	public abstract IEnumerator Invoke(T1 a, T2 b, T3 c, T4 d);

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		ValueInput<T1> p1 = node.AddValueInput<T1>(parameters[0].Name);
		ValueInput<T2> p2 = node.AddValueInput<T2>(parameters[1].Name);
		ValueInput<T3> p3 = node.AddValueInput<T3>(parameters[2].Name);
		ValueInput<T4> p4 = node.AddValueInput<T4>(parameters[3].Name);
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(p1.value, p2.value, p3.value, p4.value), f);
		});
	}
}
public abstract class LatentActionNode<T1, T2, T3, T4, T5> : LatentActionNodeBase
{
	public abstract IEnumerator Invoke(T1 a, T2 b, T3 c, T4 d, T5 e);

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		ValueInput<T1> p1 = node.AddValueInput<T1>(parameters[0].Name);
		ValueInput<T2> p2 = node.AddValueInput<T2>(parameters[1].Name);
		ValueInput<T3> p3 = node.AddValueInput<T3>(parameters[2].Name);
		ValueInput<T4> p4 = node.AddValueInput<T4>(parameters[3].Name);
		ValueInput<T5> p5 = node.AddValueInput<T5>(parameters[4].Name);
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(p1.value, p2.value, p3.value, p4.value, p5.value), f);
		});
	}
}
public abstract class LatentActionNode<T1, T2, T3, T4, T5, T6> : LatentActionNodeBase
{
	public abstract IEnumerator Invoke(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f);

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		ValueInput<T1> p1 = node.AddValueInput<T1>(parameters[0].Name);
		ValueInput<T2> p2 = node.AddValueInput<T2>(parameters[1].Name);
		ValueInput<T3> p3 = node.AddValueInput<T3>(parameters[2].Name);
		ValueInput<T4> p4 = node.AddValueInput<T4>(parameters[3].Name);
		ValueInput<T5> p5 = node.AddValueInput<T5>(parameters[4].Name);
		ValueInput<T6> p6 = node.AddValueInput<T6>(parameters[5].Name);
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(p1.value, p2.value, p3.value, p4.value, p5.value, p6.value), f);
		});
	}
}
public abstract class LatentActionNode<T1, T2, T3, T4, T5, T6, T7> : LatentActionNodeBase
{
	public abstract IEnumerator Invoke(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g);

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		ValueInput<T1> p1 = node.AddValueInput<T1>(parameters[0].Name);
		ValueInput<T2> p2 = node.AddValueInput<T2>(parameters[1].Name);
		ValueInput<T3> p3 = node.AddValueInput<T3>(parameters[2].Name);
		ValueInput<T4> p4 = node.AddValueInput<T4>(parameters[3].Name);
		ValueInput<T5> p5 = node.AddValueInput<T5>(parameters[4].Name);
		ValueInput<T6> p6 = node.AddValueInput<T6>(parameters[5].Name);
		ValueInput<T7> p7 = node.AddValueInput<T7>(parameters[6].Name);
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(p1.value, p2.value, p3.value, p4.value, p5.value, p6.value, p7.value), f);
		});
	}
}
public abstract class LatentActionNode<T1, T2, T3, T4, T5, T6, T7, T8> : LatentActionNodeBase
{
	public abstract IEnumerator Invoke(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h);

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		ValueInput<T1> p1 = node.AddValueInput<T1>(parameters[0].Name);
		ValueInput<T2> p2 = node.AddValueInput<T2>(parameters[1].Name);
		ValueInput<T3> p3 = node.AddValueInput<T3>(parameters[2].Name);
		ValueInput<T4> p4 = node.AddValueInput<T4>(parameters[3].Name);
		ValueInput<T5> p5 = node.AddValueInput<T5>(parameters[4].Name);
		ValueInput<T6> p6 = node.AddValueInput<T6>(parameters[5].Name);
		ValueInput<T7> p7 = node.AddValueInput<T7>(parameters[6].Name);
		ValueInput<T8> p8 = node.AddValueInput<T8>(parameters[7].Name);
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(p1.value, p2.value, p3.value, p4.value, p5.value, p6.value, p7.value, p8.value), f);
		});
	}
}
public abstract class LatentActionNode<T1, T2, T3, T4, T5, T6, T7, T8, T9> : LatentActionNodeBase
{
	public abstract IEnumerator Invoke(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i);

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		ValueInput<T1> p1 = node.AddValueInput<T1>(parameters[0].Name);
		ValueInput<T2> p2 = node.AddValueInput<T2>(parameters[1].Name);
		ValueInput<T3> p3 = node.AddValueInput<T3>(parameters[2].Name);
		ValueInput<T4> p4 = node.AddValueInput<T4>(parameters[3].Name);
		ValueInput<T5> p5 = node.AddValueInput<T5>(parameters[4].Name);
		ValueInput<T6> p6 = node.AddValueInput<T6>(parameters[5].Name);
		ValueInput<T7> p7 = node.AddValueInput<T7>(parameters[6].Name);
		ValueInput<T8> p8 = node.AddValueInput<T8>(parameters[7].Name);
		ValueInput<T9> p9 = node.AddValueInput<T9>(parameters[8].Name);
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(p1.value, p2.value, p3.value, p4.value, p5.value, p6.value, p7.value, p8.value, p9.value), f);
		});
	}
}
public abstract class LatentActionNode<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> : LatentActionNodeBase
{
	public abstract IEnumerator Invoke(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i, T10 j);

	protected sealed override void OnRegisterDerivedPorts(FlowNode node)
	{
		ValueInput<T1> p1 = node.AddValueInput<T1>(parameters[0].Name);
		ValueInput<T2> p2 = node.AddValueInput<T2>(parameters[1].Name);
		ValueInput<T3> p3 = node.AddValueInput<T3>(parameters[2].Name);
		ValueInput<T4> p4 = node.AddValueInput<T4>(parameters[3].Name);
		ValueInput<T5> p5 = node.AddValueInput<T5>(parameters[4].Name);
		ValueInput<T6> p6 = node.AddValueInput<T6>(parameters[5].Name);
		ValueInput<T7> p7 = node.AddValueInput<T7>(parameters[6].Name);
		ValueInput<T8> p8 = node.AddValueInput<T8>(parameters[7].Name);
		ValueInput<T9> p9 = node.AddValueInput<T9>(parameters[8].Name);
		ValueInput<T10> p10 = node.AddValueInput<T10>(parameters[9].Name);
		node.AddFlowInput("In", (Flow f) =>
		{
			Begin(Invoke(p1.value, p2.value, p3.value, p4.value, p5.value, p6.value, p7.value, p8.value, p9.value, p10.value), f);
		});
	}
}
