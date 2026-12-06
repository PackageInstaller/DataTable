namespace behaviac;

public class CAgentMethod<T> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a);

	private FunctionPointer _fp;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent);
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
	}
}
public class CAgentMethod<T, P1> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self));
	}

	public override IValue GetIValue(Agent self, IInstanceMember firstParam)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)firstParam).GetValue(self));
		return _returnValue;
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	private IInstanceMember _p5;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
		_p5 = rhs._p5;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
		_p5 = AgentMeta.ParseProperty<P5>(paramStrs[4]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self), ((CInstanceMember<P5>)_p5).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		treeTask.SetVariable(variableName, ((CInstanceMember<P5>)_p5).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	private IInstanceMember _p5;

	private IInstanceMember _p6;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
		_p5 = rhs._p5;
		_p6 = rhs._p6;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
		_p5 = AgentMeta.ParseProperty<P5>(paramStrs[4]);
		_p6 = AgentMeta.ParseProperty<P6>(paramStrs[5]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self), ((CInstanceMember<P5>)_p5).GetValue(self), ((CInstanceMember<P6>)_p6).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		treeTask.SetVariable(variableName, ((CInstanceMember<P5>)_p5).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		treeTask.SetVariable(variableName, ((CInstanceMember<P6>)_p6).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	private IInstanceMember _p5;

	private IInstanceMember _p6;

	private IInstanceMember _p7;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
		_p5 = rhs._p5;
		_p6 = rhs._p6;
		_p7 = rhs._p7;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
		_p5 = AgentMeta.ParseProperty<P5>(paramStrs[4]);
		_p6 = AgentMeta.ParseProperty<P6>(paramStrs[5]);
		_p7 = AgentMeta.ParseProperty<P7>(paramStrs[6]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self), ((CInstanceMember<P5>)_p5).GetValue(self), ((CInstanceMember<P6>)_p6).GetValue(self), ((CInstanceMember<P7>)_p7).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		treeTask.SetVariable(variableName, ((CInstanceMember<P5>)_p5).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		treeTask.SetVariable(variableName, ((CInstanceMember<P6>)_p6).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		treeTask.SetVariable(variableName, ((CInstanceMember<P7>)_p7).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	private IInstanceMember _p5;

	private IInstanceMember _p6;

	private IInstanceMember _p7;

	private IInstanceMember _p8;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
		_p5 = rhs._p5;
		_p6 = rhs._p6;
		_p7 = rhs._p7;
		_p8 = rhs._p8;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
		_p5 = AgentMeta.ParseProperty<P5>(paramStrs[4]);
		_p6 = AgentMeta.ParseProperty<P6>(paramStrs[5]);
		_p7 = AgentMeta.ParseProperty<P7>(paramStrs[6]);
		_p8 = AgentMeta.ParseProperty<P8>(paramStrs[7]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self), ((CInstanceMember<P5>)_p5).GetValue(self), ((CInstanceMember<P6>)_p6).GetValue(self), ((CInstanceMember<P7>)_p7).GetValue(self), ((CInstanceMember<P8>)_p8).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		treeTask.SetVariable(variableName, ((CInstanceMember<P5>)_p5).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		treeTask.SetVariable(variableName, ((CInstanceMember<P6>)_p6).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		treeTask.SetVariable(variableName, ((CInstanceMember<P7>)_p7).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		treeTask.SetVariable(variableName, ((CInstanceMember<P8>)_p8).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	private IInstanceMember _p5;

	private IInstanceMember _p6;

	private IInstanceMember _p7;

	private IInstanceMember _p8;

	private IInstanceMember _p9;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
		_p5 = rhs._p5;
		_p6 = rhs._p6;
		_p7 = rhs._p7;
		_p8 = rhs._p8;
		_p9 = rhs._p9;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
		_p5 = AgentMeta.ParseProperty<P5>(paramStrs[4]);
		_p6 = AgentMeta.ParseProperty<P6>(paramStrs[5]);
		_p7 = AgentMeta.ParseProperty<P7>(paramStrs[6]);
		_p8 = AgentMeta.ParseProperty<P8>(paramStrs[7]);
		_p9 = AgentMeta.ParseProperty<P9>(paramStrs[8]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self), ((CInstanceMember<P5>)_p5).GetValue(self), ((CInstanceMember<P6>)_p6).GetValue(self), ((CInstanceMember<P7>)_p7).GetValue(self), ((CInstanceMember<P8>)_p8).GetValue(self), ((CInstanceMember<P9>)_p9).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		treeTask.SetVariable(variableName, ((CInstanceMember<P5>)_p5).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		treeTask.SetVariable(variableName, ((CInstanceMember<P6>)_p6).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		treeTask.SetVariable(variableName, ((CInstanceMember<P7>)_p7).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		treeTask.SetVariable(variableName, ((CInstanceMember<P8>)_p8).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		treeTask.SetVariable(variableName, ((CInstanceMember<P9>)_p9).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9, P10 p10);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	private IInstanceMember _p5;

	private IInstanceMember _p6;

	private IInstanceMember _p7;

	private IInstanceMember _p8;

	private IInstanceMember _p9;

	private IInstanceMember _p10;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
		_p5 = rhs._p5;
		_p6 = rhs._p6;
		_p7 = rhs._p7;
		_p8 = rhs._p8;
		_p9 = rhs._p9;
		_p10 = rhs._p10;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
		_p5 = AgentMeta.ParseProperty<P5>(paramStrs[4]);
		_p6 = AgentMeta.ParseProperty<P6>(paramStrs[5]);
		_p7 = AgentMeta.ParseProperty<P7>(paramStrs[6]);
		_p8 = AgentMeta.ParseProperty<P8>(paramStrs[7]);
		_p9 = AgentMeta.ParseProperty<P9>(paramStrs[8]);
		_p10 = AgentMeta.ParseProperty<P10>(paramStrs[9]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self), ((CInstanceMember<P5>)_p5).GetValue(self), ((CInstanceMember<P6>)_p6).GetValue(self), ((CInstanceMember<P7>)_p7).GetValue(self), ((CInstanceMember<P8>)_p8).GetValue(self), ((CInstanceMember<P9>)_p9).GetValue(self), ((CInstanceMember<P10>)_p10).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		treeTask.SetVariable(variableName, ((CInstanceMember<P5>)_p5).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		treeTask.SetVariable(variableName, ((CInstanceMember<P6>)_p6).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		treeTask.SetVariable(variableName, ((CInstanceMember<P7>)_p7).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		treeTask.SetVariable(variableName, ((CInstanceMember<P8>)_p8).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		treeTask.SetVariable(variableName, ((CInstanceMember<P9>)_p9).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		treeTask.SetVariable(variableName, ((CInstanceMember<P10>)_p10).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9, P10 p10, P11 p11);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	private IInstanceMember _p5;

	private IInstanceMember _p6;

	private IInstanceMember _p7;

	private IInstanceMember _p8;

	private IInstanceMember _p9;

	private IInstanceMember _p10;

	private IInstanceMember _p11;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
		_p5 = rhs._p5;
		_p6 = rhs._p6;
		_p7 = rhs._p7;
		_p8 = rhs._p8;
		_p9 = rhs._p9;
		_p10 = rhs._p10;
		_p11 = rhs._p11;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
		_p5 = AgentMeta.ParseProperty<P5>(paramStrs[4]);
		_p6 = AgentMeta.ParseProperty<P6>(paramStrs[5]);
		_p7 = AgentMeta.ParseProperty<P7>(paramStrs[6]);
		_p8 = AgentMeta.ParseProperty<P8>(paramStrs[7]);
		_p9 = AgentMeta.ParseProperty<P9>(paramStrs[8]);
		_p10 = AgentMeta.ParseProperty<P10>(paramStrs[9]);
		_p11 = AgentMeta.ParseProperty<P11>(paramStrs[10]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self), ((CInstanceMember<P5>)_p5).GetValue(self), ((CInstanceMember<P6>)_p6).GetValue(self), ((CInstanceMember<P7>)_p7).GetValue(self), ((CInstanceMember<P8>)_p8).GetValue(self), ((CInstanceMember<P9>)_p9).GetValue(self), ((CInstanceMember<P10>)_p10).GetValue(self), ((CInstanceMember<P11>)_p11).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		treeTask.SetVariable(variableName, ((CInstanceMember<P5>)_p5).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		treeTask.SetVariable(variableName, ((CInstanceMember<P6>)_p6).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		treeTask.SetVariable(variableName, ((CInstanceMember<P7>)_p7).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		treeTask.SetVariable(variableName, ((CInstanceMember<P8>)_p8).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		treeTask.SetVariable(variableName, ((CInstanceMember<P9>)_p9).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		treeTask.SetVariable(variableName, ((CInstanceMember<P10>)_p10).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		treeTask.SetVariable(variableName, ((CInstanceMember<P11>)_p11).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9, P10 p10, P11 p11, P12 p12);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	private IInstanceMember _p5;

	private IInstanceMember _p6;

	private IInstanceMember _p7;

	private IInstanceMember _p8;

	private IInstanceMember _p9;

	private IInstanceMember _p10;

	private IInstanceMember _p11;

	private IInstanceMember _p12;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
		_p5 = rhs._p5;
		_p6 = rhs._p6;
		_p7 = rhs._p7;
		_p8 = rhs._p8;
		_p9 = rhs._p9;
		_p10 = rhs._p10;
		_p11 = rhs._p11;
		_p12 = rhs._p12;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
		_p5 = AgentMeta.ParseProperty<P5>(paramStrs[4]);
		_p6 = AgentMeta.ParseProperty<P6>(paramStrs[5]);
		_p7 = AgentMeta.ParseProperty<P7>(paramStrs[6]);
		_p8 = AgentMeta.ParseProperty<P8>(paramStrs[7]);
		_p9 = AgentMeta.ParseProperty<P9>(paramStrs[8]);
		_p10 = AgentMeta.ParseProperty<P10>(paramStrs[9]);
		_p11 = AgentMeta.ParseProperty<P11>(paramStrs[10]);
		_p12 = AgentMeta.ParseProperty<P12>(paramStrs[11]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self), ((CInstanceMember<P5>)_p5).GetValue(self), ((CInstanceMember<P6>)_p6).GetValue(self), ((CInstanceMember<P7>)_p7).GetValue(self), ((CInstanceMember<P8>)_p8).GetValue(self), ((CInstanceMember<P9>)_p9).GetValue(self), ((CInstanceMember<P10>)_p10).GetValue(self), ((CInstanceMember<P11>)_p11).GetValue(self), ((CInstanceMember<P12>)_p12).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		treeTask.SetVariable(variableName, ((CInstanceMember<P5>)_p5).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		treeTask.SetVariable(variableName, ((CInstanceMember<P6>)_p6).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		treeTask.SetVariable(variableName, ((CInstanceMember<P7>)_p7).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		treeTask.SetVariable(variableName, ((CInstanceMember<P8>)_p8).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		treeTask.SetVariable(variableName, ((CInstanceMember<P9>)_p9).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		treeTask.SetVariable(variableName, ((CInstanceMember<P10>)_p10).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		treeTask.SetVariable(variableName, ((CInstanceMember<P11>)_p11).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		treeTask.SetVariable(variableName, ((CInstanceMember<P12>)_p12).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9, P10 p10, P11 p11, P12 p12, P13 p13);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	private IInstanceMember _p5;

	private IInstanceMember _p6;

	private IInstanceMember _p7;

	private IInstanceMember _p8;

	private IInstanceMember _p9;

	private IInstanceMember _p10;

	private IInstanceMember _p11;

	private IInstanceMember _p12;

	private IInstanceMember _p13;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
		_p5 = rhs._p5;
		_p6 = rhs._p6;
		_p7 = rhs._p7;
		_p8 = rhs._p8;
		_p9 = rhs._p9;
		_p10 = rhs._p10;
		_p11 = rhs._p11;
		_p12 = rhs._p12;
		_p13 = rhs._p13;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
		_p5 = AgentMeta.ParseProperty<P5>(paramStrs[4]);
		_p6 = AgentMeta.ParseProperty<P6>(paramStrs[5]);
		_p7 = AgentMeta.ParseProperty<P7>(paramStrs[6]);
		_p8 = AgentMeta.ParseProperty<P8>(paramStrs[7]);
		_p9 = AgentMeta.ParseProperty<P9>(paramStrs[8]);
		_p10 = AgentMeta.ParseProperty<P10>(paramStrs[9]);
		_p11 = AgentMeta.ParseProperty<P11>(paramStrs[10]);
		_p12 = AgentMeta.ParseProperty<P12>(paramStrs[11]);
		_p13 = AgentMeta.ParseProperty<P13>(paramStrs[12]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self), ((CInstanceMember<P5>)_p5).GetValue(self), ((CInstanceMember<P6>)_p6).GetValue(self), ((CInstanceMember<P7>)_p7).GetValue(self), ((CInstanceMember<P8>)_p8).GetValue(self), ((CInstanceMember<P9>)_p9).GetValue(self), ((CInstanceMember<P10>)_p10).GetValue(self), ((CInstanceMember<P11>)_p11).GetValue(self), ((CInstanceMember<P12>)_p12).GetValue(self), ((CInstanceMember<P13>)_p13).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		treeTask.SetVariable(variableName, ((CInstanceMember<P5>)_p5).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		treeTask.SetVariable(variableName, ((CInstanceMember<P6>)_p6).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		treeTask.SetVariable(variableName, ((CInstanceMember<P7>)_p7).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		treeTask.SetVariable(variableName, ((CInstanceMember<P8>)_p8).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		treeTask.SetVariable(variableName, ((CInstanceMember<P9>)_p9).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		treeTask.SetVariable(variableName, ((CInstanceMember<P10>)_p10).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		treeTask.SetVariable(variableName, ((CInstanceMember<P11>)_p11).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		treeTask.SetVariable(variableName, ((CInstanceMember<P12>)_p12).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 12);
		treeTask.SetVariable(variableName, ((CInstanceMember<P13>)_p13).GetValue(self));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent a, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9, P10 p10, P11 p11, P12 p12, P13 p13, P14 p14);

	private FunctionPointer _fp;

	private IInstanceMember _p1;

	private IInstanceMember _p2;

	private IInstanceMember _p3;

	private IInstanceMember _p4;

	private IInstanceMember _p5;

	private IInstanceMember _p6;

	private IInstanceMember _p7;

	private IInstanceMember _p8;

	private IInstanceMember _p9;

	private IInstanceMember _p10;

	private IInstanceMember _p11;

	private IInstanceMember _p12;

	private IInstanceMember _p13;

	private IInstanceMember _p14;

	public CAgentMethod(FunctionPointer f)
	{
		_fp = f;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14> rhs)
		: base((CAgentMethodBase<T>)rhs)
	{
		_fp = rhs._fp;
		_p1 = rhs._p1;
		_p2 = rhs._p2;
		_p3 = rhs._p3;
		_p4 = rhs._p4;
		_p5 = rhs._p5;
		_p6 = rhs._p6;
		_p7 = rhs._p7;
		_p8 = rhs._p8;
		_p9 = rhs._p9;
		_p10 = rhs._p10;
		_p11 = rhs._p11;
		_p12 = rhs._p12;
		_p13 = rhs._p13;
		_p14 = rhs._p14;
	}

	public override IMethod Clone()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14>(this);
	}

	public override void Load(string instance, string[] paramStrs)
	{
		_instance = instance;
		_p1 = AgentMeta.ParseProperty<P1>(paramStrs[0]);
		_p2 = AgentMeta.ParseProperty<P2>(paramStrs[1]);
		_p3 = AgentMeta.ParseProperty<P3>(paramStrs[2]);
		_p4 = AgentMeta.ParseProperty<P4>(paramStrs[3]);
		_p5 = AgentMeta.ParseProperty<P5>(paramStrs[4]);
		_p6 = AgentMeta.ParseProperty<P6>(paramStrs[5]);
		_p7 = AgentMeta.ParseProperty<P7>(paramStrs[6]);
		_p8 = AgentMeta.ParseProperty<P8>(paramStrs[7]);
		_p9 = AgentMeta.ParseProperty<P9>(paramStrs[8]);
		_p10 = AgentMeta.ParseProperty<P10>(paramStrs[9]);
		_p11 = AgentMeta.ParseProperty<P11>(paramStrs[10]);
		_p12 = AgentMeta.ParseProperty<P12>(paramStrs[11]);
		_p13 = AgentMeta.ParseProperty<P13>(paramStrs[12]);
		_p14 = AgentMeta.ParseProperty<P14>(paramStrs[13]);
	}

	public override void Run(Agent self)
	{
		Agent parentAgent = Utils.GetParentAgent(self, _instance);
		_returnValue.value = _fp(parentAgent, ((CInstanceMember<P1>)_p1).GetValue(self), ((CInstanceMember<P2>)_p2).GetValue(self), ((CInstanceMember<P3>)_p3).GetValue(self), ((CInstanceMember<P4>)_p4).GetValue(self), ((CInstanceMember<P5>)_p5).GetValue(self), ((CInstanceMember<P6>)_p6).GetValue(self), ((CInstanceMember<P7>)_p7).GetValue(self), ((CInstanceMember<P8>)_p8).GetValue(self), ((CInstanceMember<P9>)_p9).GetValue(self), ((CInstanceMember<P10>)_p10).GetValue(self), ((CInstanceMember<P11>)_p11).GetValue(self), ((CInstanceMember<P12>)_p12).GetValue(self), ((CInstanceMember<P13>)_p13).GetValue(self), ((CInstanceMember<P14>)_p14).GetValue(self));
	}

	public override void SetTaskParams(Agent self, BehaviorTreeTask treeTask)
	{
		string variableName = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		treeTask.SetVariable(variableName, ((CInstanceMember<P1>)_p1).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		treeTask.SetVariable(variableName, ((CInstanceMember<P2>)_p2).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		treeTask.SetVariable(variableName, ((CInstanceMember<P3>)_p3).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		treeTask.SetVariable(variableName, ((CInstanceMember<P4>)_p4).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		treeTask.SetVariable(variableName, ((CInstanceMember<P5>)_p5).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		treeTask.SetVariable(variableName, ((CInstanceMember<P6>)_p6).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		treeTask.SetVariable(variableName, ((CInstanceMember<P7>)_p7).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		treeTask.SetVariable(variableName, ((CInstanceMember<P8>)_p8).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		treeTask.SetVariable(variableName, ((CInstanceMember<P9>)_p9).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		treeTask.SetVariable(variableName, ((CInstanceMember<P10>)_p10).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		treeTask.SetVariable(variableName, ((CInstanceMember<P11>)_p11).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		treeTask.SetVariable(variableName, ((CInstanceMember<P12>)_p12).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 12);
		treeTask.SetVariable(variableName, ((CInstanceMember<P13>)_p13).GetValue(self));
		variableName = string.Format("{0}{1}", "_$local_task_param_$_", 13);
		treeTask.SetVariable(variableName, ((CInstanceMember<P14>)_p14).GetValue(self));
	}
}
