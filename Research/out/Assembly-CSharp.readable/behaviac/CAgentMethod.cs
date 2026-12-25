namespace behaviac;

public class CAgentMethod<T> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent p1);

	private FunctionPointer _0024Rb;

	public CAgentMethod(FunctionPointer p1)
	{
		_0024Rb = p1;
	}

	public CAgentMethod(CAgentMethod<T> p1)
		: base((CAgentMethodBase<T>)p1)
	{
		_0024Rb = p1._0024Rb;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethod<T>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024Rb(p2);
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
	}

	public override T _0024ezc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		return _0024Rb(p2);
	}
}
public class CAgentMethod<T, P1> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent p1, P1 p2);

	private FunctionPointer _0024sb;

	private IInstanceMember _0024Sb;

	public CAgentMethod(FunctionPointer p1)
	{
		_0024sb = p1;
	}

	public CAgentMethod(CAgentMethod<T, P1> p1)
		: base((CAgentMethodBase<T>)p1)
	{
		_0024sb = p1._0024sb;
		_0024Sb = p1._0024Sb;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethod<T, P1>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024Sb = AgentMeta._0024UB<P1>(p2[0]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024sb(p2, ((CInstanceMember<P1>)_0024Sb)._0024Ozc(p1));
	}

	public override IValue _0024wzc(Agent p1, IInstanceMember p2)
	{
		Agent p3 = Utils._0024eC(p1, _instance);
		return new TValue<T>(_0024sb(p3, ((CInstanceMember<P1>)p2)._0024Ozc(p1)));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024Sb)._0024Ozc(p1));
	}

	public override T _0024ezc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		return _0024sb(p2, ((CInstanceMember<P1>)_0024Sb)._0024Ozc(p1));
	}
}
public class CAgentMethod<T, P1, P2> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent p1, P1 p2, P2 p3);

	private FunctionPointer _0024tb;

	private IInstanceMember _0024Tb;

	private IInstanceMember _0024ub;

	public CAgentMethod(FunctionPointer p1)
	{
		_0024tb = p1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2> p1)
		: base((CAgentMethodBase<T>)p1)
	{
		_0024tb = p1._0024tb;
		_0024Tb = p1._0024Tb;
		_0024ub = p1._0024ub;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethod<T, P1, P2>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024Tb = AgentMeta._0024UB<P1>(p2[0]);
		_0024ub = AgentMeta._0024UB<P2>(p2[1]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024tb(p2, ((CInstanceMember<P1>)_0024Tb)._0024Ozc(p1), ((CInstanceMember<P2>)_0024ub)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024Tb)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024ub)._0024Ozc(p1));
	}

	public override T _0024ezc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		return _0024tb(p2, ((CInstanceMember<P1>)_0024Tb)._0024Ozc(p1), ((CInstanceMember<P2>)_0024ub)._0024Ozc(p1));
	}
}
public class CAgentMethod<T, P1, P2, P3> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4);

	private FunctionPointer _0024Ub;

	private IInstanceMember _0024vb;

	private IInstanceMember _0024Vb;

	private IInstanceMember _0024wb;

	public CAgentMethod(FunctionPointer p1)
	{
		_0024Ub = p1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3> p1)
		: base((CAgentMethodBase<T>)p1)
	{
		_0024Ub = p1._0024Ub;
		_0024vb = p1._0024vb;
		_0024Vb = p1._0024Vb;
		_0024wb = p1._0024wb;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethod<T, P1, P2, P3>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024vb = AgentMeta._0024UB<P1>(p2[0]);
		_0024Vb = AgentMeta._0024UB<P2>(p2[1]);
		_0024wb = AgentMeta._0024UB<P3>(p2[2]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024Ub(p2, ((CInstanceMember<P1>)_0024vb)._0024Ozc(p1), ((CInstanceMember<P2>)_0024Vb)._0024Ozc(p1), ((CInstanceMember<P3>)_0024wb)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024vb)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024Vb)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024wb)._0024Ozc(p1));
	}

	public override T _0024ezc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		return _0024Ub(p2, ((CInstanceMember<P1>)_0024vb)._0024Ozc(p1), ((CInstanceMember<P2>)_0024Vb)._0024Ozc(p1), ((CInstanceMember<P3>)_0024wb)._0024Ozc(p1));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5);

	private FunctionPointer _0024Wb;

	private IInstanceMember _0024xb;

	private IInstanceMember _0024Xb;

	private IInstanceMember _0024yb;

	private IInstanceMember _0024Yb;

	public CAgentMethod(FunctionPointer p1)
	{
		_0024Wb = p1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4> p1)
		: base((CAgentMethodBase<T>)p1)
	{
		_0024Wb = p1._0024Wb;
		_0024xb = p1._0024xb;
		_0024Xb = p1._0024Xb;
		_0024yb = p1._0024yb;
		_0024Yb = p1._0024Yb;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethod<T, P1, P2, P3, P4>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024xb = AgentMeta._0024UB<P1>(p2[0]);
		_0024Xb = AgentMeta._0024UB<P2>(p2[1]);
		_0024yb = AgentMeta._0024UB<P3>(p2[2]);
		_0024Yb = AgentMeta._0024UB<P4>(p2[3]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024Wb(p2, ((CInstanceMember<P1>)_0024xb)._0024Ozc(p1), ((CInstanceMember<P2>)_0024Xb)._0024Ozc(p1), ((CInstanceMember<P3>)_0024yb)._0024Ozc(p1), ((CInstanceMember<P4>)_0024Yb)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024xb)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024Xb)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024yb)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024Yb)._0024Ozc(p1));
	}

	public override T _0024ezc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		return _0024Wb(p2, ((CInstanceMember<P1>)_0024xb)._0024Ozc(p1), ((CInstanceMember<P2>)_0024Xb)._0024Ozc(p1), ((CInstanceMember<P3>)_0024yb)._0024Ozc(p1), ((CInstanceMember<P4>)_0024Yb)._0024Ozc(p1));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6);

	private FunctionPointer _0024zb;

	private IInstanceMember _0024Zb;

	private IInstanceMember _0024aB;

	private IInstanceMember _0024AB;

	private IInstanceMember _0024bB;

	private new IInstanceMember _0024BB;

	public CAgentMethod(FunctionPointer p1)
	{
		_0024zb = p1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5> p1)
		: base((CAgentMethodBase<T>)p1)
	{
		_0024zb = p1._0024zb;
		_0024Zb = p1._0024Zb;
		_0024aB = p1._0024aB;
		_0024AB = p1._0024AB;
		_0024bB = p1._0024bB;
		_0024BB = p1._0024BB;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024Zb = AgentMeta._0024UB<P1>(p2[0]);
		_0024aB = AgentMeta._0024UB<P2>(p2[1]);
		_0024AB = AgentMeta._0024UB<P3>(p2[2]);
		_0024bB = AgentMeta._0024UB<P4>(p2[3]);
		_0024BB = AgentMeta._0024UB<P5>(p2[4]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024zb(p2, ((CInstanceMember<P1>)_0024Zb)._0024Ozc(p1), ((CInstanceMember<P2>)_0024aB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024AB)._0024Ozc(p1), ((CInstanceMember<P4>)_0024bB)._0024Ozc(p1), ((CInstanceMember<P5>)_0024BB)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024Zb)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024aB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024AB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024bB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024BB)._0024Ozc(p1));
	}

	public override T _0024ezc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		return _0024zb(p2, ((CInstanceMember<P1>)_0024Zb)._0024Ozc(p1), ((CInstanceMember<P2>)_0024aB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024AB)._0024Ozc(p1), ((CInstanceMember<P4>)_0024bB)._0024Ozc(p1), ((CInstanceMember<P5>)_0024BB)._0024Ozc(p1));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7);

	private FunctionPointer _0024cB;

	private IInstanceMember _0024CB;

	private IInstanceMember _0024dB;

	private IInstanceMember _0024DB;

	private IInstanceMember _0024eB;

	private IInstanceMember _0024EB;

	private IInstanceMember _0024fB;

	public CAgentMethod(FunctionPointer p1)
	{
		_0024cB = p1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6> p1)
		: base((CAgentMethodBase<T>)p1)
	{
		_0024cB = p1._0024cB;
		_0024CB = p1._0024CB;
		_0024dB = p1._0024dB;
		_0024DB = p1._0024DB;
		_0024eB = p1._0024eB;
		_0024EB = p1._0024EB;
		_0024fB = p1._0024fB;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024CB = AgentMeta._0024UB<P1>(p2[0]);
		_0024dB = AgentMeta._0024UB<P2>(p2[1]);
		_0024DB = AgentMeta._0024UB<P3>(p2[2]);
		_0024eB = AgentMeta._0024UB<P4>(p2[3]);
		_0024EB = AgentMeta._0024UB<P5>(p2[4]);
		_0024fB = AgentMeta._0024UB<P6>(p2[5]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024cB(p2, ((CInstanceMember<P1>)_0024CB)._0024Ozc(p1), ((CInstanceMember<P2>)_0024dB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024DB)._0024Ozc(p1), ((CInstanceMember<P4>)_0024eB)._0024Ozc(p1), ((CInstanceMember<P5>)_0024EB)._0024Ozc(p1), ((CInstanceMember<P6>)_0024fB)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024CB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024dB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024DB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024eB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024EB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024fB)._0024Ozc(p1));
	}

	public override T _0024ezc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		return _0024cB(p2, ((CInstanceMember<P1>)_0024CB)._0024Ozc(p1), ((CInstanceMember<P2>)_0024dB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024DB)._0024Ozc(p1), ((CInstanceMember<P4>)_0024eB)._0024Ozc(p1), ((CInstanceMember<P5>)_0024EB)._0024Ozc(p1), ((CInstanceMember<P6>)_0024fB)._0024Ozc(p1));
	}
}
public class CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7> : CAgentMethodBase<T>
{
	public delegate T FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7, P7 p8);

	private FunctionPointer _0024FB;

	private IInstanceMember _0024gB;

	private IInstanceMember _0024GB;

	private IInstanceMember _0024hB;

	private IInstanceMember _0024HB;

	private IInstanceMember _0024iB;

	private IInstanceMember _0024IB;

	private IInstanceMember _0024jB;

	public CAgentMethod(FunctionPointer p1)
	{
		_0024FB = p1;
	}

	public CAgentMethod(CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7> p1)
		: base((CAgentMethodBase<T>)p1)
	{
		_0024FB = p1._0024FB;
		_0024gB = p1._0024gB;
		_0024GB = p1._0024GB;
		_0024hB = p1._0024hB;
		_0024HB = p1._0024HB;
		_0024iB = p1._0024iB;
		_0024IB = p1._0024IB;
		_0024jB = p1._0024jB;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethod<T, P1, P2, P3, P4, P5, P6, P7>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024gB = AgentMeta._0024UB<P1>(p2[0]);
		_0024GB = AgentMeta._0024UB<P2>(p2[1]);
		_0024hB = AgentMeta._0024UB<P3>(p2[2]);
		_0024HB = AgentMeta._0024UB<P4>(p2[3]);
		_0024iB = AgentMeta._0024UB<P5>(p2[4]);
		_0024IB = AgentMeta._0024UB<P6>(p2[5]);
		_0024jB = AgentMeta._0024UB<P7>(p2[6]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024FB(p2, ((CInstanceMember<P1>)_0024gB)._0024Ozc(p1), ((CInstanceMember<P2>)_0024GB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024hB)._0024Ozc(p1), ((CInstanceMember<P4>)_0024HB)._0024Ozc(p1), ((CInstanceMember<P5>)_0024iB)._0024Ozc(p1), ((CInstanceMember<P6>)_0024IB)._0024Ozc(p1), ((CInstanceMember<P7>)_0024jB)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024gB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024GB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024hB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024HB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024iB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024IB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024jB)._0024Ozc(p1));
	}

	public override T _0024ezc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		return _0024FB(p2, ((CInstanceMember<P1>)_0024gB)._0024Ozc(p1), ((CInstanceMember<P2>)_0024GB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024hB)._0024Ozc(p1), ((CInstanceMember<P4>)_0024HB)._0024Ozc(p1), ((CInstanceMember<P5>)_0024iB)._0024Ozc(p1), ((CInstanceMember<P6>)_0024IB)._0024Ozc(p1), ((CInstanceMember<P7>)_0024jB)._0024Ozc(p1));
	}
}
