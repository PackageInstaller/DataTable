namespace behaviac;

public class CAgentMethod<T> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent _1);

	private FunctionPointer _0024Rb;

	public CAgentMethod(FunctionPointer _1)
	{
		_0024Rb = _1;
	}

	public CAgentMethod(CAgentMethod<T> _1)
		: base((CAgentMethodBase<T>)_1)
	{
		_0024Rb = _1._0024Rb;
	}

	public override IMethod _0024LTc()
	{
		return new CAgentMethod<T>(this);
	}

	public override void _0024mTc(string _1, string[] _1)
	{
		_instance = _1;
	}

	public override void _0024MTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024Rb(agent);
	}

	public override void _0024Fuc(Agent _1, BehaviorTreeTask _1)
	{
	}

	public override T _0024nTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		return _0024Rb(agent);
	}
}
public class CAgentMethod<T, P1> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent _1, P1 _1);

	private FunctionPointer _0024sb;

	private IInstanceMember _0024Sb;

	public CAgentMethod(FunctionPointer _1)
	{
		_0024sb = _1;
	}

	public CAgentMethod(CAgentMethod<T, P1> _1)
		: base((CAgentMethodBase<T>)_1)
	{
		_0024sb = _1._0024sb;
		_0024Sb = _1._0024Sb;
	}

	public override IMethod _0024LTc()
	{
		return new CAgentMethod<T, P1>(this);
	}

	public override void _0024mTc(string _1, string[] _1)
	{
		_instance = _1;
		_0024Sb = AgentMeta._0024UB<P1>(_1[0]);
	}

	public override void _0024MTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024sb(agent, ((CInstanceMember<P1>)_0024Sb)._0024XTc(_1));
	}

	public override IValue _0024fuc(Agent _1, IInstanceMember _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		return new TValue<T>(_0024sb(agent, ((CInstanceMember<P1>)_1)._0024XTc(_1)));
	}

	public override void _0024Fuc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024Sb)._0024XTc(_1));
	}

	public override T _0024nTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		return _0024sb(agent, ((CInstanceMember<P1>)_0024Sb)._0024XTc(_1));
	}
}
public class CAgentMethod<T, P1, P2> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent _1, P1 _1, P2 _1);

	private FunctionPointer _0024tb;

	private IInstanceMember _0024Tb;

	private IInstanceMember _0024ub;

	public CAgentMethod(FunctionPointer _1)
	{
		_0024tb = _1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2> _1)
		: base((CAgentMethodBase<T>)_1)
	{
		_0024tb = _1._0024tb;
		_0024Tb = _1._0024Tb;
		_0024ub = _1._0024ub;
	}

	public override IMethod _0024LTc()
	{
		return new CAgentMethod<T, P1, P2>(this);
	}

	public override void _0024mTc(string _1, string[] _1)
	{
		_instance = _1;
		_0024Tb = AgentMeta._0024UB<P1>(_1[0]);
		_0024ub = AgentMeta._0024UB<P2>(_1[1]);
	}

	public override void _0024MTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024tb(agent, ((CInstanceMember<P1>)_0024Tb)._0024XTc(_1), ((CInstanceMember<P2>)_0024ub)._0024XTc(_1));
	}

	public override void _0024Fuc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024Tb)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024ub)._0024XTc(_1));
	}

	public override T _0024nTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		return _0024tb(agent, ((CInstanceMember<P1>)_0024Tb)._0024XTc(_1), ((CInstanceMember<P2>)_0024ub)._0024XTc(_1));
	}
}
public class CAgentMethod<T, P1, P2, P3> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1);

	private FunctionPointer _0024Ub;

	private IInstanceMember _0024vb;

	private IInstanceMember _0024Vb;

	private IInstanceMember _0024wb;

	public CAgentMethod(FunctionPointer _1)
	{
		_0024Ub = _1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3> _1)
		: base((CAgentMethodBase<T>)_1)
	{
		_0024Ub = _1._0024Ub;
		_0024vb = _1._0024vb;
		_0024Vb = _1._0024Vb;
		_0024wb = _1._0024wb;
	}

	public override IMethod _0024LTc()
	{
		return new CAgentMethod<T, P1, P2, P3>(this);
	}

	public override void _0024mTc(string _1, string[] _1)
	{
		_instance = _1;
		_0024vb = AgentMeta._0024UB<P1>(_1[0]);
		_0024Vb = AgentMeta._0024UB<P2>(_1[1]);
		_0024wb = AgentMeta._0024UB<P3>(_1[2]);
	}

	public override void _0024MTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024Ub(agent, ((CInstanceMember<P1>)_0024vb)._0024XTc(_1), ((CInstanceMember<P2>)_0024Vb)._0024XTc(_1), ((CInstanceMember<P3>)_0024wb)._0024XTc(_1));
	}

	public override void _0024Fuc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024vb)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024Vb)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024wb)._0024XTc(_1));
	}

	public override T _0024nTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		return _0024Ub(agent, ((CInstanceMember<P1>)_0024vb)._0024XTc(_1), ((CInstanceMember<P2>)_0024Vb)._0024XTc(_1), ((CInstanceMember<P3>)_0024wb)._0024XTc(_1));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1);

	private FunctionPointer _0024Wb;

	private IInstanceMember _0024xb;

	private IInstanceMember _0024Xb;

	private IInstanceMember _0024yb;

	private IInstanceMember _0024Yb;

	public CAgentMethod(FunctionPointer _1)
	{
		_0024Wb = _1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4> _1)
		: base((CAgentMethodBase<T>)_1)
	{
		_0024Wb = _1._0024Wb;
		_0024xb = _1._0024xb;
		_0024Xb = _1._0024Xb;
		_0024yb = _1._0024yb;
		_0024Yb = _1._0024Yb;
	}

	public override IMethod _0024LTc()
	{
		return new CAgentMethod<T, P1, P2, P3, P4>(this);
	}

	public override void _0024mTc(string _1, string[] _1)
	{
		_instance = _1;
		_0024xb = AgentMeta._0024UB<P1>(_1[0]);
		_0024Xb = AgentMeta._0024UB<P2>(_1[1]);
		_0024yb = AgentMeta._0024UB<P3>(_1[2]);
		_0024Yb = AgentMeta._0024UB<P4>(_1[3]);
	}

	public override void _0024MTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024Wb(agent, ((CInstanceMember<P1>)_0024xb)._0024XTc(_1), ((CInstanceMember<P2>)_0024Xb)._0024XTc(_1), ((CInstanceMember<P3>)_0024yb)._0024XTc(_1), ((CInstanceMember<P4>)_0024Yb)._0024XTc(_1));
	}

	public override void _0024Fuc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024xb)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024Xb)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024yb)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024Yb)._0024XTc(_1));
	}

	public override T _0024nTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		return _0024Wb(agent, ((CInstanceMember<P1>)_0024xb)._0024XTc(_1), ((CInstanceMember<P2>)_0024Xb)._0024XTc(_1), ((CInstanceMember<P3>)_0024yb)._0024XTc(_1), ((CInstanceMember<P4>)_0024Yb)._0024XTc(_1));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1);

	private FunctionPointer _0024zb;

	private IInstanceMember _0024Zb;

	private IInstanceMember _0024aB;

	private IInstanceMember _0024AB;

	private IInstanceMember _0024bB;

	private new IInstanceMember _0024BB;

	public CAgentMethod(FunctionPointer _1)
	{
		_0024zb = _1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5> _1)
		: base((CAgentMethodBase<T>)_1)
	{
		_0024zb = _1._0024zb;
		_0024Zb = _1._0024Zb;
		_0024aB = _1._0024aB;
		_0024AB = _1._0024AB;
		_0024bB = _1._0024bB;
		_0024BB = _1._0024BB;
	}

	public override IMethod _0024LTc()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5>(this);
	}

	public override void _0024mTc(string _1, string[] _1)
	{
		_instance = _1;
		_0024Zb = AgentMeta._0024UB<P1>(_1[0]);
		_0024aB = AgentMeta._0024UB<P2>(_1[1]);
		_0024AB = AgentMeta._0024UB<P3>(_1[2]);
		_0024bB = AgentMeta._0024UB<P4>(_1[3]);
		_0024BB = AgentMeta._0024UB<P5>(_1[4]);
	}

	public override void _0024MTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024zb(agent, ((CInstanceMember<P1>)_0024Zb)._0024XTc(_1), ((CInstanceMember<P2>)_0024aB)._0024XTc(_1), ((CInstanceMember<P3>)_0024AB)._0024XTc(_1), ((CInstanceMember<P4>)_0024bB)._0024XTc(_1), ((CInstanceMember<P5>)_0024BB)._0024XTc(_1));
	}

	public override void _0024Fuc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024Zb)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024aB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024AB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024bB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024BB)._0024XTc(_1));
	}

	public override T _0024nTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		return _0024zb(agent, ((CInstanceMember<P1>)_0024Zb)._0024XTc(_1), ((CInstanceMember<P2>)_0024aB)._0024XTc(_1), ((CInstanceMember<P3>)_0024AB)._0024XTc(_1), ((CInstanceMember<P4>)_0024bB)._0024XTc(_1), ((CInstanceMember<P5>)_0024BB)._0024XTc(_1));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1);

	private FunctionPointer _0024cB;

	private IInstanceMember _0024CB;

	private IInstanceMember _0024dB;

	private IInstanceMember _0024DB;

	private IInstanceMember _0024eB;

	private IInstanceMember _0024EB;

	private IInstanceMember _0024fB;

	public CAgentMethod(FunctionPointer _1)
	{
		_0024cB = _1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6> _1)
		: base((CAgentMethodBase<T>)_1)
	{
		_0024cB = _1._0024cB;
		_0024CB = _1._0024CB;
		_0024dB = _1._0024dB;
		_0024DB = _1._0024DB;
		_0024eB = _1._0024eB;
		_0024EB = _1._0024EB;
		_0024fB = _1._0024fB;
	}

	public override IMethod _0024LTc()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6>(this);
	}

	public override void _0024mTc(string _1, string[] _1)
	{
		_instance = _1;
		_0024CB = AgentMeta._0024UB<P1>(_1[0]);
		_0024dB = AgentMeta._0024UB<P2>(_1[1]);
		_0024DB = AgentMeta._0024UB<P3>(_1[2]);
		_0024eB = AgentMeta._0024UB<P4>(_1[3]);
		_0024EB = AgentMeta._0024UB<P5>(_1[4]);
		_0024fB = AgentMeta._0024UB<P6>(_1[5]);
	}

	public override void _0024MTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024cB(agent, ((CInstanceMember<P1>)_0024CB)._0024XTc(_1), ((CInstanceMember<P2>)_0024dB)._0024XTc(_1), ((CInstanceMember<P3>)_0024DB)._0024XTc(_1), ((CInstanceMember<P4>)_0024eB)._0024XTc(_1), ((CInstanceMember<P5>)_0024EB)._0024XTc(_1), ((CInstanceMember<P6>)_0024fB)._0024XTc(_1));
	}

	public override void _0024Fuc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024CB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024dB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024DB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024eB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024EB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024fB)._0024XTc(_1));
	}

	public override T _0024nTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		return _0024cB(agent, ((CInstanceMember<P1>)_0024CB)._0024XTc(_1), ((CInstanceMember<P2>)_0024dB)._0024XTc(_1), ((CInstanceMember<P3>)_0024DB)._0024XTc(_1), ((CInstanceMember<P4>)_0024eB)._0024XTc(_1), ((CInstanceMember<P5>)_0024EB)._0024XTc(_1), ((CInstanceMember<P6>)_0024fB)._0024XTc(_1));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1);

	private FunctionPointer _0024FB;

	private IInstanceMember _0024gB;

	private IInstanceMember _0024GB;

	private IInstanceMember _0024hB;

	private IInstanceMember _0024HB;

	private IInstanceMember _0024iB;

	private IInstanceMember _0024IB;

	private IInstanceMember _0024jB;

	public CAgentMethod(FunctionPointer _1)
	{
		_0024FB = _1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7> _1)
		: base((CAgentMethodBase<T>)_1)
	{
		_0024FB = _1._0024FB;
		_0024gB = _1._0024gB;
		_0024GB = _1._0024GB;
		_0024hB = _1._0024hB;
		_0024HB = _1._0024HB;
		_0024iB = _1._0024iB;
		_0024IB = _1._0024IB;
		_0024jB = _1._0024jB;
	}

	public override IMethod _0024LTc()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7>(this);
	}

	public override void _0024mTc(string _1, string[] _1)
	{
		_instance = _1;
		_0024gB = AgentMeta._0024UB<P1>(_1[0]);
		_0024GB = AgentMeta._0024UB<P2>(_1[1]);
		_0024hB = AgentMeta._0024UB<P3>(_1[2]);
		_0024HB = AgentMeta._0024UB<P4>(_1[3]);
		_0024iB = AgentMeta._0024UB<P5>(_1[4]);
		_0024IB = AgentMeta._0024UB<P6>(_1[5]);
		_0024jB = AgentMeta._0024UB<P7>(_1[6]);
	}

	public override void _0024MTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024FB(agent, ((CInstanceMember<P1>)_0024gB)._0024XTc(_1), ((CInstanceMember<P2>)_0024GB)._0024XTc(_1), ((CInstanceMember<P3>)_0024hB)._0024XTc(_1), ((CInstanceMember<P4>)_0024HB)._0024XTc(_1), ((CInstanceMember<P5>)_0024iB)._0024XTc(_1), ((CInstanceMember<P6>)_0024IB)._0024XTc(_1), ((CInstanceMember<P7>)_0024jB)._0024XTc(_1));
	}

	public override void _0024Fuc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024gB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024GB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024hB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024HB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024iB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024IB)._0024XTc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024jB)._0024XTc(_1));
	}

	public override T _0024nTc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		return _0024FB(agent, ((CInstanceMember<P1>)_0024gB)._0024XTc(_1), ((CInstanceMember<P2>)_0024GB)._0024XTc(_1), ((CInstanceMember<P3>)_0024hB)._0024XTc(_1), ((CInstanceMember<P4>)_0024HB)._0024XTc(_1), ((CInstanceMember<P5>)_0024iB)._0024XTc(_1), ((CInstanceMember<P6>)_0024IB)._0024XTc(_1), ((CInstanceMember<P7>)_0024jB)._0024XTc(_1));
	}
}
