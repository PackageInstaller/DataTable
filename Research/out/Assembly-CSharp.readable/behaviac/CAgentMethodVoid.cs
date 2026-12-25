namespace behaviac;

public class CAgentMethodVoid : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1);

	private FunctionPointer _0024JB;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024JB = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid p1)
		: base(p1)
	{
		_0024JB = p1._0024JB;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024JB(p2);
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
	}
}
public class CAgentMethodVoid<P1> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2);

	private FunctionPointer _0024kB;

	private IInstanceMember _0024KB;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024kB = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1> p1)
		: base(p1)
	{
		_0024kB = p1._0024kB;
		_0024KB = p1._0024KB;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024KB = AgentMeta._0024UB<P1>(p2[0]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024kB(p2, ((CInstanceMember<P1>)_0024KB)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024KB)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3);

	private FunctionPointer _0024lB;

	private IInstanceMember _0024LB;

	private IInstanceMember _0024mB;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024lB = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2> p1)
		: base(p1)
	{
		_0024lB = p1._0024lB;
		_0024LB = p1._0024LB;
		_0024mB = p1._0024mB;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024LB = AgentMeta._0024UB<P1>(p2[0]);
		_0024mB = AgentMeta._0024UB<P2>(p2[1]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024lB(p2, ((CInstanceMember<P1>)_0024LB)._0024Ozc(p1), ((CInstanceMember<P2>)_0024mB)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024LB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024mB)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4);

	private FunctionPointer _0024MB;

	private IInstanceMember _0024nB;

	private IInstanceMember _0024NB;

	private IInstanceMember _0024oB;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024MB = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3> p1)
		: base(p1)
	{
		_0024MB = p1._0024MB;
		_0024nB = p1._0024nB;
		_0024NB = p1._0024NB;
		_0024oB = p1._0024oB;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024nB = AgentMeta._0024UB<P1>(p2[0]);
		_0024NB = AgentMeta._0024UB<P2>(p2[1]);
		_0024oB = AgentMeta._0024UB<P3>(p2[2]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024MB(p2, ((CInstanceMember<P1>)_0024nB)._0024Ozc(p1), ((CInstanceMember<P2>)_0024NB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024oB)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024nB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024NB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024oB)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5);

	private FunctionPointer _0024OB;

	private IInstanceMember _0024pB;

	private IInstanceMember _0024PB;

	private IInstanceMember _0024qB;

	private IInstanceMember _0024QB;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024OB = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4> p1)
		: base(p1)
	{
		_0024OB = p1._0024OB;
		_0024pB = p1._0024pB;
		_0024PB = p1._0024PB;
		_0024qB = p1._0024qB;
		_0024QB = p1._0024QB;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024pB = AgentMeta._0024UB<P1>(p2[0]);
		_0024PB = AgentMeta._0024UB<P2>(p2[1]);
		_0024qB = AgentMeta._0024UB<P3>(p2[2]);
		_0024QB = AgentMeta._0024UB<P4>(p2[3]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024OB(p2, ((CInstanceMember<P1>)_0024pB)._0024Ozc(p1), ((CInstanceMember<P2>)_0024PB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024qB)._0024Ozc(p1), ((CInstanceMember<P4>)_0024QB)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024pB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024PB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024qB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024QB)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6);

	private FunctionPointer _0024rB;

	private IInstanceMember _0024RB;

	private IInstanceMember _0024sB;

	private IInstanceMember _0024SB;

	private IInstanceMember _0024tB;

	private IInstanceMember _0024TB;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024rB = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5> p1)
		: base(p1)
	{
		_0024rB = p1._0024rB;
		_0024RB = p1._0024RB;
		_0024sB = p1._0024sB;
		_0024SB = p1._0024SB;
		_0024tB = p1._0024tB;
		_0024TB = p1._0024TB;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024RB = AgentMeta._0024UB<P1>(p2[0]);
		_0024sB = AgentMeta._0024UB<P2>(p2[1]);
		_0024SB = AgentMeta._0024UB<P3>(p2[2]);
		_0024tB = AgentMeta._0024UB<P4>(p2[3]);
		_0024TB = AgentMeta._0024UB<P5>(p2[4]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024rB(p2, ((CInstanceMember<P1>)_0024RB)._0024Ozc(p1), ((CInstanceMember<P2>)_0024sB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024SB)._0024Ozc(p1), ((CInstanceMember<P4>)_0024tB)._0024Ozc(p1), ((CInstanceMember<P5>)_0024TB)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024RB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024sB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024SB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024tB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024TB)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7);

	private FunctionPointer _0024uB;

	private IInstanceMember _0024UB;

	private IInstanceMember _0024vB;

	private IInstanceMember _0024VB;

	private IInstanceMember _0024wB;

	private IInstanceMember _0024WB;

	private IInstanceMember _0024xB;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024uB = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6> p1)
		: base(p1)
	{
		_0024uB = p1._0024uB;
		_0024UB = p1._0024UB;
		_0024vB = p1._0024vB;
		_0024VB = p1._0024VB;
		_0024wB = p1._0024wB;
		_0024WB = p1._0024WB;
		_0024xB = p1._0024xB;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024UB = AgentMeta._0024UB<P1>(p2[0]);
		_0024vB = AgentMeta._0024UB<P2>(p2[1]);
		_0024VB = AgentMeta._0024UB<P3>(p2[2]);
		_0024wB = AgentMeta._0024UB<P4>(p2[3]);
		_0024WB = AgentMeta._0024UB<P5>(p2[4]);
		_0024xB = AgentMeta._0024UB<P6>(p2[5]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024uB(p2, ((CInstanceMember<P1>)_0024UB)._0024Ozc(p1), ((CInstanceMember<P2>)_0024vB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024VB)._0024Ozc(p1), ((CInstanceMember<P4>)_0024wB)._0024Ozc(p1), ((CInstanceMember<P5>)_0024WB)._0024Ozc(p1), ((CInstanceMember<P6>)_0024xB)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024UB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024vB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024VB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024wB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024WB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024xB)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7, P7 p8);

	private FunctionPointer _0024XB;

	private IInstanceMember _0024yB;

	private IInstanceMember _0024YB;

	private IInstanceMember _0024zB;

	private IInstanceMember _0024ZB;

	private IInstanceMember _0024ac;

	private IInstanceMember _0024Ac;

	private IInstanceMember _0024bc;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024XB = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7> p1)
		: base(p1)
	{
		_0024XB = p1._0024XB;
		_0024yB = p1._0024yB;
		_0024YB = p1._0024YB;
		_0024zB = p1._0024zB;
		_0024ZB = p1._0024ZB;
		_0024ac = p1._0024ac;
		_0024Ac = p1._0024Ac;
		_0024bc = p1._0024bc;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024yB = AgentMeta._0024UB<P1>(p2[0]);
		_0024YB = AgentMeta._0024UB<P2>(p2[1]);
		_0024zB = AgentMeta._0024UB<P3>(p2[2]);
		_0024ZB = AgentMeta._0024UB<P4>(p2[3]);
		_0024ac = AgentMeta._0024UB<P5>(p2[4]);
		_0024Ac = AgentMeta._0024UB<P6>(p2[5]);
		_0024bc = AgentMeta._0024UB<P7>(p2[6]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024XB(p2, ((CInstanceMember<P1>)_0024yB)._0024Ozc(p1), ((CInstanceMember<P2>)_0024YB)._0024Ozc(p1), ((CInstanceMember<P3>)_0024zB)._0024Ozc(p1), ((CInstanceMember<P4>)_0024ZB)._0024Ozc(p1), ((CInstanceMember<P5>)_0024ac)._0024Ozc(p1), ((CInstanceMember<P6>)_0024Ac)._0024Ozc(p1), ((CInstanceMember<P7>)_0024bc)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024yB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024YB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024zB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024ZB)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024ac)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024Ac)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024bc)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7, P7 p8, P8 p9);

	private FunctionPointer _0024Bc;

	private IInstanceMember _0024cc;

	private IInstanceMember _0024Cc;

	private IInstanceMember _0024dc;

	private IInstanceMember _0024Dc;

	private IInstanceMember _0024ec;

	private IInstanceMember _0024Ec;

	private IInstanceMember _0024fc;

	private IInstanceMember _0024Fc;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024Bc = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8> p1)
		: base(p1)
	{
		_0024Bc = p1._0024Bc;
		_0024cc = p1._0024cc;
		_0024Cc = p1._0024Cc;
		_0024dc = p1._0024dc;
		_0024Dc = p1._0024Dc;
		_0024ec = p1._0024ec;
		_0024Ec = p1._0024Ec;
		_0024fc = p1._0024fc;
		_0024Fc = p1._0024Fc;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024cc = AgentMeta._0024UB<P1>(p2[0]);
		_0024Cc = AgentMeta._0024UB<P2>(p2[1]);
		_0024dc = AgentMeta._0024UB<P3>(p2[2]);
		_0024Dc = AgentMeta._0024UB<P4>(p2[3]);
		_0024ec = AgentMeta._0024UB<P5>(p2[4]);
		_0024Ec = AgentMeta._0024UB<P6>(p2[5]);
		_0024fc = AgentMeta._0024UB<P7>(p2[6]);
		_0024Fc = AgentMeta._0024UB<P8>(p2[7]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024Bc(p2, ((CInstanceMember<P1>)_0024cc)._0024Ozc(p1), ((CInstanceMember<P2>)_0024Cc)._0024Ozc(p1), ((CInstanceMember<P3>)_0024dc)._0024Ozc(p1), ((CInstanceMember<P4>)_0024Dc)._0024Ozc(p1), ((CInstanceMember<P5>)_0024ec)._0024Ozc(p1), ((CInstanceMember<P6>)_0024Ec)._0024Ozc(p1), ((CInstanceMember<P7>)_0024fc)._0024Ozc(p1), ((CInstanceMember<P8>)_0024Fc)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024cc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024Cc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024dc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024Dc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024ec)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024Ec)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024fc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024Fc)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7, P7 p8, P8 p9, P9 p10);

	private FunctionPointer _0024gc;

	private IInstanceMember _0024Gc;

	private IInstanceMember _0024hc;

	private IInstanceMember _0024Hc;

	private IInstanceMember _0024ic;

	private IInstanceMember _0024Ic;

	private IInstanceMember _0024jc;

	private IInstanceMember _0024Jc;

	private IInstanceMember _0024kc;

	private IInstanceMember _0024Kc;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024gc = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9> p1)
		: base(p1)
	{
		_0024gc = p1._0024gc;
		_0024Gc = p1._0024Gc;
		_0024hc = p1._0024hc;
		_0024Hc = p1._0024Hc;
		_0024ic = p1._0024ic;
		_0024Ic = p1._0024Ic;
		_0024jc = p1._0024jc;
		_0024Jc = p1._0024Jc;
		_0024kc = p1._0024kc;
		_0024Kc = p1._0024Kc;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024Gc = AgentMeta._0024UB<P1>(p2[0]);
		_0024hc = AgentMeta._0024UB<P2>(p2[1]);
		_0024Hc = AgentMeta._0024UB<P3>(p2[2]);
		_0024ic = AgentMeta._0024UB<P4>(p2[3]);
		_0024Ic = AgentMeta._0024UB<P5>(p2[4]);
		_0024jc = AgentMeta._0024UB<P6>(p2[5]);
		_0024Jc = AgentMeta._0024UB<P7>(p2[6]);
		_0024kc = AgentMeta._0024UB<P8>(p2[7]);
		_0024Kc = AgentMeta._0024UB<P9>(p2[8]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024gc(p2, ((CInstanceMember<P1>)_0024Gc)._0024Ozc(p1), ((CInstanceMember<P2>)_0024hc)._0024Ozc(p1), ((CInstanceMember<P3>)_0024Hc)._0024Ozc(p1), ((CInstanceMember<P4>)_0024ic)._0024Ozc(p1), ((CInstanceMember<P5>)_0024Ic)._0024Ozc(p1), ((CInstanceMember<P6>)_0024jc)._0024Ozc(p1), ((CInstanceMember<P7>)_0024Jc)._0024Ozc(p1), ((CInstanceMember<P8>)_0024kc)._0024Ozc(p1), ((CInstanceMember<P9>)_0024Kc)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024Gc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024hc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024Hc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024ic)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024Ic)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024jc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024Jc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024kc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024Kc)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7, P7 p8, P8 p9, P9 p10, P10 p11);

	private FunctionPointer _0024lc;

	private IInstanceMember _0024Lc;

	private IInstanceMember _0024mc;

	private IInstanceMember _0024Mc;

	private IInstanceMember _0024nc;

	private IInstanceMember _0024Nc;

	private IInstanceMember _0024oc;

	private IInstanceMember _0024Oc;

	private IInstanceMember _0024pc;

	private IInstanceMember _0024Pc;

	private IInstanceMember _0024qc;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024lc = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> p1)
		: base(p1)
	{
		_0024lc = p1._0024lc;
		_0024Lc = p1._0024Lc;
		_0024mc = p1._0024mc;
		_0024Mc = p1._0024Mc;
		_0024nc = p1._0024nc;
		_0024Nc = p1._0024Nc;
		_0024oc = p1._0024oc;
		_0024Oc = p1._0024Oc;
		_0024pc = p1._0024pc;
		_0024Pc = p1._0024Pc;
		_0024qc = p1._0024qc;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024Lc = AgentMeta._0024UB<P1>(p2[0]);
		_0024mc = AgentMeta._0024UB<P2>(p2[1]);
		_0024Mc = AgentMeta._0024UB<P3>(p2[2]);
		_0024nc = AgentMeta._0024UB<P4>(p2[3]);
		_0024Nc = AgentMeta._0024UB<P5>(p2[4]);
		_0024oc = AgentMeta._0024UB<P6>(p2[5]);
		_0024Oc = AgentMeta._0024UB<P7>(p2[6]);
		_0024pc = AgentMeta._0024UB<P8>(p2[7]);
		_0024Pc = AgentMeta._0024UB<P9>(p2[8]);
		_0024qc = AgentMeta._0024UB<P10>(p2[9]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024lc(p2, ((CInstanceMember<P1>)_0024Lc)._0024Ozc(p1), ((CInstanceMember<P2>)_0024mc)._0024Ozc(p1), ((CInstanceMember<P3>)_0024Mc)._0024Ozc(p1), ((CInstanceMember<P4>)_0024nc)._0024Ozc(p1), ((CInstanceMember<P5>)_0024Nc)._0024Ozc(p1), ((CInstanceMember<P6>)_0024oc)._0024Ozc(p1), ((CInstanceMember<P7>)_0024Oc)._0024Ozc(p1), ((CInstanceMember<P8>)_0024pc)._0024Ozc(p1), ((CInstanceMember<P9>)_0024Pc)._0024Ozc(p1), ((CInstanceMember<P10>)_0024qc)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024Lc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024mc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024Mc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024nc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024Nc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024oc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024Oc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024pc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024Pc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		p2._0024ZD(p3, ((CInstanceMember<P10>)_0024qc)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7, P7 p8, P8 p9, P9 p10, P10 p11, P11 p12);

	private FunctionPointer _0024Qc;

	private IInstanceMember _0024rc;

	private IInstanceMember _0024Rc;

	private IInstanceMember _0024sc;

	private IInstanceMember _0024Sc;

	private IInstanceMember _0024tc;

	private IInstanceMember _0024Tc;

	private IInstanceMember _0024uc;

	private IInstanceMember _0024Uc;

	private IInstanceMember _0024vc;

	private IInstanceMember _0024Vc;

	private IInstanceMember _0024wc;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024Qc = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11> p1)
		: base(p1)
	{
		_0024Qc = p1._0024Qc;
		_0024rc = p1._0024rc;
		_0024Rc = p1._0024Rc;
		_0024sc = p1._0024sc;
		_0024Sc = p1._0024Sc;
		_0024tc = p1._0024tc;
		_0024Tc = p1._0024Tc;
		_0024uc = p1._0024uc;
		_0024Uc = p1._0024Uc;
		_0024vc = p1._0024vc;
		_0024Vc = p1._0024Vc;
		_0024wc = p1._0024wc;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024rc = AgentMeta._0024UB<P1>(p2[0]);
		_0024Rc = AgentMeta._0024UB<P2>(p2[1]);
		_0024sc = AgentMeta._0024UB<P3>(p2[2]);
		_0024Sc = AgentMeta._0024UB<P4>(p2[3]);
		_0024tc = AgentMeta._0024UB<P5>(p2[4]);
		_0024Tc = AgentMeta._0024UB<P6>(p2[5]);
		_0024uc = AgentMeta._0024UB<P7>(p2[6]);
		_0024Uc = AgentMeta._0024UB<P8>(p2[7]);
		_0024vc = AgentMeta._0024UB<P9>(p2[8]);
		_0024Vc = AgentMeta._0024UB<P10>(p2[9]);
		_0024wc = AgentMeta._0024UB<P11>(p2[10]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024Qc(p2, ((CInstanceMember<P1>)_0024rc)._0024Ozc(p1), ((CInstanceMember<P2>)_0024Rc)._0024Ozc(p1), ((CInstanceMember<P3>)_0024sc)._0024Ozc(p1), ((CInstanceMember<P4>)_0024Sc)._0024Ozc(p1), ((CInstanceMember<P5>)_0024tc)._0024Ozc(p1), ((CInstanceMember<P6>)_0024Tc)._0024Ozc(p1), ((CInstanceMember<P7>)_0024uc)._0024Ozc(p1), ((CInstanceMember<P8>)_0024Uc)._0024Ozc(p1), ((CInstanceMember<P9>)_0024vc)._0024Ozc(p1), ((CInstanceMember<P10>)_0024Vc)._0024Ozc(p1), ((CInstanceMember<P11>)_0024wc)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024rc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024Rc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024sc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024Sc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024tc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024Tc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024uc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024Uc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024vc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		p2._0024ZD(p3, ((CInstanceMember<P10>)_0024Vc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		p2._0024ZD(p3, ((CInstanceMember<P11>)_0024wc)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7, P7 p8, P8 p9, P9 p10, P10 p11, P11 p12, P12 p13);

	private FunctionPointer _0024Wc;

	private IInstanceMember _0024xc;

	private IInstanceMember _0024Xc;

	private IInstanceMember _0024yc;

	private IInstanceMember _0024Yc;

	private IInstanceMember _0024zc;

	private IInstanceMember _0024Zc;

	private IInstanceMember _0024aC;

	private IInstanceMember _0024AC;

	private IInstanceMember _0024bC;

	private IInstanceMember _0024BC;

	private IInstanceMember _0024cC;

	private IInstanceMember _0024CC;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024Wc = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12> p1)
		: base(p1)
	{
		_0024Wc = p1._0024Wc;
		_0024xc = p1._0024xc;
		_0024Xc = p1._0024Xc;
		_0024yc = p1._0024yc;
		_0024Yc = p1._0024Yc;
		_0024zc = p1._0024zc;
		_0024Zc = p1._0024Zc;
		_0024aC = p1._0024aC;
		_0024AC = p1._0024AC;
		_0024bC = p1._0024bC;
		_0024BC = p1._0024BC;
		_0024cC = p1._0024cC;
		_0024CC = p1._0024CC;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024xc = AgentMeta._0024UB<P1>(p2[0]);
		_0024Xc = AgentMeta._0024UB<P2>(p2[1]);
		_0024yc = AgentMeta._0024UB<P3>(p2[2]);
		_0024Yc = AgentMeta._0024UB<P4>(p2[3]);
		_0024zc = AgentMeta._0024UB<P5>(p2[4]);
		_0024Zc = AgentMeta._0024UB<P6>(p2[5]);
		_0024aC = AgentMeta._0024UB<P7>(p2[6]);
		_0024AC = AgentMeta._0024UB<P8>(p2[7]);
		_0024bC = AgentMeta._0024UB<P9>(p2[8]);
		_0024BC = AgentMeta._0024UB<P10>(p2[9]);
		_0024cC = AgentMeta._0024UB<P11>(p2[10]);
		_0024CC = AgentMeta._0024UB<P12>(p2[11]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024Wc(p2, ((CInstanceMember<P1>)_0024xc)._0024Ozc(p1), ((CInstanceMember<P2>)_0024Xc)._0024Ozc(p1), ((CInstanceMember<P3>)_0024yc)._0024Ozc(p1), ((CInstanceMember<P4>)_0024Yc)._0024Ozc(p1), ((CInstanceMember<P5>)_0024zc)._0024Ozc(p1), ((CInstanceMember<P6>)_0024Zc)._0024Ozc(p1), ((CInstanceMember<P7>)_0024aC)._0024Ozc(p1), ((CInstanceMember<P8>)_0024AC)._0024Ozc(p1), ((CInstanceMember<P9>)_0024bC)._0024Ozc(p1), ((CInstanceMember<P10>)_0024BC)._0024Ozc(p1), ((CInstanceMember<P11>)_0024cC)._0024Ozc(p1), ((CInstanceMember<P12>)_0024CC)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024xc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024Xc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024yc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024Yc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024zc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024Zc)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024aC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024AC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024bC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		p2._0024ZD(p3, ((CInstanceMember<P10>)_0024BC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		p2._0024ZD(p3, ((CInstanceMember<P11>)_0024cC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		p2._0024ZD(p3, ((CInstanceMember<P12>)_0024CC)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7, P7 p8, P8 p9, P9 p10, P10 p11, P11 p12, P12 p13, P13 p14);

	private FunctionPointer _0024dC;

	private IInstanceMember _0024DC;

	private IInstanceMember _0024eC;

	private IInstanceMember _0024EC;

	private IInstanceMember _0024fC;

	private IInstanceMember _0024FC;

	private IInstanceMember _0024gC;

	private IInstanceMember _0024GC;

	private IInstanceMember _0024hC;

	private IInstanceMember _0024HC;

	private IInstanceMember _0024iC;

	private IInstanceMember _0024IC;

	private IInstanceMember _0024jC;

	private IInstanceMember _0024JC;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024dC = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13> p1)
		: base(p1)
	{
		_0024dC = p1._0024dC;
		_0024DC = p1._0024DC;
		_0024eC = p1._0024eC;
		_0024EC = p1._0024EC;
		_0024fC = p1._0024fC;
		_0024FC = p1._0024FC;
		_0024gC = p1._0024gC;
		_0024GC = p1._0024GC;
		_0024hC = p1._0024hC;
		_0024HC = p1._0024HC;
		_0024iC = p1._0024iC;
		_0024IC = p1._0024IC;
		_0024jC = p1._0024jC;
		_0024JC = p1._0024JC;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024DC = AgentMeta._0024UB<P1>(p2[0]);
		_0024eC = AgentMeta._0024UB<P2>(p2[1]);
		_0024EC = AgentMeta._0024UB<P3>(p2[2]);
		_0024fC = AgentMeta._0024UB<P4>(p2[3]);
		_0024FC = AgentMeta._0024UB<P5>(p2[4]);
		_0024gC = AgentMeta._0024UB<P6>(p2[5]);
		_0024GC = AgentMeta._0024UB<P7>(p2[6]);
		_0024hC = AgentMeta._0024UB<P8>(p2[7]);
		_0024HC = AgentMeta._0024UB<P9>(p2[8]);
		_0024iC = AgentMeta._0024UB<P10>(p2[9]);
		_0024IC = AgentMeta._0024UB<P11>(p2[10]);
		_0024jC = AgentMeta._0024UB<P12>(p2[11]);
		_0024JC = AgentMeta._0024UB<P13>(p2[12]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024dC(p2, ((CInstanceMember<P1>)_0024DC)._0024Ozc(p1), ((CInstanceMember<P2>)_0024eC)._0024Ozc(p1), ((CInstanceMember<P3>)_0024EC)._0024Ozc(p1), ((CInstanceMember<P4>)_0024fC)._0024Ozc(p1), ((CInstanceMember<P5>)_0024FC)._0024Ozc(p1), ((CInstanceMember<P6>)_0024gC)._0024Ozc(p1), ((CInstanceMember<P7>)_0024GC)._0024Ozc(p1), ((CInstanceMember<P8>)_0024hC)._0024Ozc(p1), ((CInstanceMember<P9>)_0024HC)._0024Ozc(p1), ((CInstanceMember<P10>)_0024iC)._0024Ozc(p1), ((CInstanceMember<P11>)_0024IC)._0024Ozc(p1), ((CInstanceMember<P12>)_0024jC)._0024Ozc(p1), ((CInstanceMember<P13>)_0024JC)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024DC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024eC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024EC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024fC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024FC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024gC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024GC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024hC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024HC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		p2._0024ZD(p3, ((CInstanceMember<P10>)_0024iC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		p2._0024ZD(p3, ((CInstanceMember<P11>)_0024IC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		p2._0024ZD(p3, ((CInstanceMember<P12>)_0024jC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 12);
		p2._0024ZD(p3, ((CInstanceMember<P13>)_0024JC)._0024Ozc(p1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent p1, P1 p2, P2 p3, P3 p4, P4 p5, P5 p6, P6 p7, P7 p8, P8 p9, P9 p10, P10 p11, P11 p12, P12 p13, P13 p14, P14 p15);

	private FunctionPointer _0024kC;

	private IInstanceMember _0024KC;

	private IInstanceMember _0024lC;

	private IInstanceMember _0024LC;

	private IInstanceMember _0024mC;

	private IInstanceMember _0024MC;

	private IInstanceMember _0024nC;

	private IInstanceMember _0024NC;

	private IInstanceMember _0024oC;

	private IInstanceMember _0024OC;

	private IInstanceMember _0024pC;

	private IInstanceMember _0024PC;

	private IInstanceMember _0024qC;

	private IInstanceMember _0024QC;

	private IInstanceMember _0024rC;

	public CAgentMethodVoid(FunctionPointer p1)
	{
		_0024kC = p1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14> p1)
		: base(p1)
	{
		_0024kC = p1._0024kC;
		_0024KC = p1._0024KC;
		_0024lC = p1._0024lC;
		_0024LC = p1._0024LC;
		_0024mC = p1._0024mC;
		_0024MC = p1._0024MC;
		_0024nC = p1._0024nC;
		_0024NC = p1._0024NC;
		_0024oC = p1._0024oC;
		_0024OC = p1._0024OC;
		_0024pC = p1._0024pC;
		_0024PC = p1._0024PC;
		_0024qC = p1._0024qC;
		_0024QC = p1._0024QC;
		_0024rC = p1._0024rC;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024KC = AgentMeta._0024UB<P1>(p2[0]);
		_0024lC = AgentMeta._0024UB<P2>(p2[1]);
		_0024LC = AgentMeta._0024UB<P3>(p2[2]);
		_0024mC = AgentMeta._0024UB<P4>(p2[3]);
		_0024MC = AgentMeta._0024UB<P5>(p2[4]);
		_0024nC = AgentMeta._0024UB<P6>(p2[5]);
		_0024NC = AgentMeta._0024UB<P7>(p2[6]);
		_0024oC = AgentMeta._0024UB<P8>(p2[7]);
		_0024OC = AgentMeta._0024UB<P9>(p2[8]);
		_0024pC = AgentMeta._0024UB<P10>(p2[9]);
		_0024PC = AgentMeta._0024UB<P11>(p2[10]);
		_0024qC = AgentMeta._0024UB<P12>(p2[11]);
		_0024QC = AgentMeta._0024UB<P13>(p2[12]);
		_0024rC = AgentMeta._0024UB<P14>(p2[13]);
	}

	public override void _0024Dzc(Agent p1)
	{
		Agent p2 = Utils._0024eC(p1, _instance);
		_0024kC(p2, ((CInstanceMember<P1>)_0024KC)._0024Ozc(p1), ((CInstanceMember<P2>)_0024lC)._0024Ozc(p1), ((CInstanceMember<P3>)_0024LC)._0024Ozc(p1), ((CInstanceMember<P4>)_0024mC)._0024Ozc(p1), ((CInstanceMember<P5>)_0024MC)._0024Ozc(p1), ((CInstanceMember<P6>)_0024nC)._0024Ozc(p1), ((CInstanceMember<P7>)_0024NC)._0024Ozc(p1), ((CInstanceMember<P8>)_0024oC)._0024Ozc(p1), ((CInstanceMember<P9>)_0024OC)._0024Ozc(p1), ((CInstanceMember<P10>)_0024pC)._0024Ozc(p1), ((CInstanceMember<P11>)_0024PC)._0024Ozc(p1), ((CInstanceMember<P12>)_0024qC)._0024Ozc(p1), ((CInstanceMember<P13>)_0024QC)._0024Ozc(p1), ((CInstanceMember<P14>)_0024rC)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024KC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024lC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024LC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024mC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024MC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024nC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024NC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024oC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024OC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		p2._0024ZD(p3, ((CInstanceMember<P10>)_0024pC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		p2._0024ZD(p3, ((CInstanceMember<P11>)_0024PC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		p2._0024ZD(p3, ((CInstanceMember<P12>)_0024qC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 12);
		p2._0024ZD(p3, ((CInstanceMember<P13>)_0024QC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 13);
		p2._0024ZD(p3, ((CInstanceMember<P14>)_0024rC)._0024Ozc(p1));
	}
}
