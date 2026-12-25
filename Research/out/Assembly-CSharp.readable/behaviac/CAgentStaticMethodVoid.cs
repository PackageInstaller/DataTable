namespace behaviac;

public class CAgentStaticMethodVoid : CAgentMethodVoidBase
{
	public delegate void FunctionPointer();

	private FunctionPointer _0024RC;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024RC = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid p1)
		: base(p1)
	{
		_0024RC = p1._0024RC;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024RC();
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
	}
}
public class CAgentStaticMethodVoid<P1> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1);

	private FunctionPointer _0024sC;

	private IInstanceMember _0024SC;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024sC = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1> p1)
		: base(p1)
	{
		_0024sC = p1._0024sC;
		_0024SC = p1._0024SC;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024SC = AgentMeta._0024UB<P1>(p2[0]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024sC(((CInstanceMember<P1>)_0024SC)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024SC)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2);

	private FunctionPointer _0024tC;

	private IInstanceMember _0024TC;

	private IInstanceMember _0024uC;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024tC = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2> p1)
		: base(p1)
	{
		_0024tC = p1._0024tC;
		_0024TC = p1._0024TC;
		_0024uC = p1._0024uC;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024TC = AgentMeta._0024UB<P1>(p2[0]);
		_0024uC = AgentMeta._0024UB<P2>(p2[1]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024tC(((CInstanceMember<P1>)_0024TC)._0024Ozc(p1), ((CInstanceMember<P2>)_0024uC)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024TC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024uC)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3);

	private FunctionPointer _0024UC;

	private IInstanceMember _0024vC;

	private IInstanceMember _0024VC;

	private IInstanceMember _0024wC;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024UC = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3> p1)
		: base(p1)
	{
		_0024UC = p1._0024UC;
		_0024vC = p1._0024vC;
		_0024VC = p1._0024VC;
		_0024wC = p1._0024wC;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024vC = AgentMeta._0024UB<P1>(p2[0]);
		_0024VC = AgentMeta._0024UB<P2>(p2[1]);
		_0024wC = AgentMeta._0024UB<P3>(p2[2]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024UC(((CInstanceMember<P1>)_0024vC)._0024Ozc(p1), ((CInstanceMember<P2>)_0024VC)._0024Ozc(p1), ((CInstanceMember<P3>)_0024wC)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024vC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024VC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024wC)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4);

	private FunctionPointer _0024WC;

	private IInstanceMember _0024xC;

	private IInstanceMember _0024XC;

	private IInstanceMember _0024yC;

	private IInstanceMember _0024YC;

	public CAgentStaticMethodVoid(FunctionPointer p1, IInstanceMember p2, IInstanceMember p3, IInstanceMember p4, IInstanceMember p5)
	{
		_0024WC = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4> p1)
		: base(p1)
	{
		_0024WC = p1._0024WC;
		_0024xC = p1._0024xC;
		_0024XC = p1._0024XC;
		_0024yC = p1._0024yC;
		_0024YC = p1._0024YC;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024xC = AgentMeta._0024UB<P1>(p2[0]);
		_0024XC = AgentMeta._0024UB<P2>(p2[1]);
		_0024yC = AgentMeta._0024UB<P3>(p2[2]);
		_0024YC = AgentMeta._0024UB<P4>(p2[3]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024WC(((CInstanceMember<P1>)_0024xC)._0024Ozc(p1), ((CInstanceMember<P2>)_0024XC)._0024Ozc(p1), ((CInstanceMember<P3>)_0024yC)._0024Ozc(p1), ((CInstanceMember<P4>)_0024YC)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024xC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024XC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024yC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024YC)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5);

	private FunctionPointer _0024zC;

	private IInstanceMember _0024ZC;

	private IInstanceMember _0024ad;

	private IInstanceMember _0024Ad;

	private IInstanceMember _0024bd;

	private IInstanceMember _0024Bd;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024zC = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5> p1)
		: base(p1)
	{
		_0024zC = p1._0024zC;
		_0024ZC = p1._0024ZC;
		_0024ad = p1._0024ad;
		_0024Ad = p1._0024Ad;
		_0024bd = p1._0024bd;
		_0024Bd = p1._0024Bd;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024ZC = AgentMeta._0024UB<P1>(p2[0]);
		_0024ad = AgentMeta._0024UB<P2>(p2[1]);
		_0024Ad = AgentMeta._0024UB<P3>(p2[2]);
		_0024bd = AgentMeta._0024UB<P4>(p2[3]);
		_0024Bd = AgentMeta._0024UB<P5>(p2[4]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024zC(((CInstanceMember<P1>)_0024ZC)._0024Ozc(p1), ((CInstanceMember<P2>)_0024ad)._0024Ozc(p1), ((CInstanceMember<P3>)_0024Ad)._0024Ozc(p1), ((CInstanceMember<P4>)_0024bd)._0024Ozc(p1), ((CInstanceMember<P5>)_0024Bd)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024ZC)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024ad)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024Ad)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024bd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024Bd)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6);

	private FunctionPointer _0024cd;

	private IInstanceMember _0024Cd;

	private IInstanceMember _0024dd;

	private IInstanceMember _0024Dd;

	private IInstanceMember _0024ed;

	private IInstanceMember _0024Ed;

	private IInstanceMember _0024fd;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024cd = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6> p1)
		: base(p1)
	{
		_0024cd = p1._0024cd;
		_0024Cd = p1._0024Cd;
		_0024dd = p1._0024dd;
		_0024Dd = p1._0024Dd;
		_0024ed = p1._0024ed;
		_0024Ed = p1._0024Ed;
		_0024fd = p1._0024fd;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024Cd = AgentMeta._0024UB<P1>(p2[0]);
		_0024dd = AgentMeta._0024UB<P2>(p2[1]);
		_0024Dd = AgentMeta._0024UB<P3>(p2[2]);
		_0024ed = AgentMeta._0024UB<P4>(p2[3]);
		_0024Ed = AgentMeta._0024UB<P5>(p2[4]);
		_0024fd = AgentMeta._0024UB<P6>(p2[5]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024cd(((CInstanceMember<P1>)_0024Cd)._0024Ozc(p1), ((CInstanceMember<P2>)_0024dd)._0024Ozc(p1), ((CInstanceMember<P3>)_0024Dd)._0024Ozc(p1), ((CInstanceMember<P4>)_0024ed)._0024Ozc(p1), ((CInstanceMember<P5>)_0024Ed)._0024Ozc(p1), ((CInstanceMember<P6>)_0024fd)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024Cd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024dd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024Dd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024ed)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024Ed)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024fd)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7);

	private FunctionPointer _0024Fd;

	private IInstanceMember _0024gd;

	private IInstanceMember _0024Gd;

	private IInstanceMember _0024hd;

	private IInstanceMember _0024Hd;

	private IInstanceMember _0024id;

	private IInstanceMember _0024Id;

	private IInstanceMember _0024jd;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024Fd = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7> p1)
		: base(p1)
	{
		_0024Fd = p1._0024Fd;
		_0024gd = p1._0024gd;
		_0024Gd = p1._0024Gd;
		_0024hd = p1._0024hd;
		_0024Hd = p1._0024Hd;
		_0024id = p1._0024id;
		_0024Id = p1._0024Id;
		_0024jd = p1._0024jd;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024gd = AgentMeta._0024UB<P1>(p2[0]);
		_0024Gd = AgentMeta._0024UB<P2>(p2[1]);
		_0024hd = AgentMeta._0024UB<P3>(p2[2]);
		_0024Hd = AgentMeta._0024UB<P4>(p2[3]);
		_0024id = AgentMeta._0024UB<P5>(p2[4]);
		_0024Id = AgentMeta._0024UB<P6>(p2[5]);
		_0024jd = AgentMeta._0024UB<P7>(p2[6]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024Fd(((CInstanceMember<P1>)_0024gd)._0024Ozc(p1), ((CInstanceMember<P2>)_0024Gd)._0024Ozc(p1), ((CInstanceMember<P3>)_0024hd)._0024Ozc(p1), ((CInstanceMember<P4>)_0024Hd)._0024Ozc(p1), ((CInstanceMember<P5>)_0024id)._0024Ozc(p1), ((CInstanceMember<P6>)_0024Id)._0024Ozc(p1), ((CInstanceMember<P7>)_0024jd)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024gd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024Gd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024hd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024Hd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024id)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024Id)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024jd)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8);

	private FunctionPointer _0024Jd;

	private IInstanceMember _0024kd;

	private IInstanceMember _0024Kd;

	private IInstanceMember _0024ld;

	private IInstanceMember _0024Ld;

	private IInstanceMember _0024md;

	private IInstanceMember _0024Md;

	private IInstanceMember _0024nd;

	private IInstanceMember _0024Nd;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024Jd = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8> p1)
		: base(p1)
	{
		_0024Jd = p1._0024Jd;
		_0024kd = p1._0024kd;
		_0024Kd = p1._0024Kd;
		_0024ld = p1._0024ld;
		_0024Ld = p1._0024Ld;
		_0024md = p1._0024md;
		_0024Md = p1._0024Md;
		_0024nd = p1._0024nd;
		_0024Nd = p1._0024Nd;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024kd = AgentMeta._0024UB<P1>(p2[0]);
		_0024Kd = AgentMeta._0024UB<P2>(p2[1]);
		_0024ld = AgentMeta._0024UB<P3>(p2[2]);
		_0024Ld = AgentMeta._0024UB<P4>(p2[3]);
		_0024md = AgentMeta._0024UB<P5>(p2[4]);
		_0024Md = AgentMeta._0024UB<P6>(p2[5]);
		_0024nd = AgentMeta._0024UB<P7>(p2[6]);
		_0024Nd = AgentMeta._0024UB<P8>(p2[7]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024Jd(((CInstanceMember<P1>)_0024kd)._0024Ozc(p1), ((CInstanceMember<P2>)_0024Kd)._0024Ozc(p1), ((CInstanceMember<P3>)_0024ld)._0024Ozc(p1), ((CInstanceMember<P4>)_0024Ld)._0024Ozc(p1), ((CInstanceMember<P5>)_0024md)._0024Ozc(p1), ((CInstanceMember<P6>)_0024Md)._0024Ozc(p1), ((CInstanceMember<P7>)_0024nd)._0024Ozc(p1), ((CInstanceMember<P8>)_0024Nd)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024kd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024Kd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024ld)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024Ld)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024md)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024Md)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024nd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024Nd)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9);

	private FunctionPointer _0024od;

	private IInstanceMember _0024Od;

	private IInstanceMember _0024pd;

	private IInstanceMember _0024Pd;

	private IInstanceMember _0024qd;

	private IInstanceMember _0024Qd;

	private IInstanceMember _0024rd;

	private IInstanceMember _0024Rd;

	private IInstanceMember _0024sd;

	private IInstanceMember _0024Sd;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024od = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9> p1)
		: base(p1)
	{
		_0024od = p1._0024od;
		_0024Od = p1._0024Od;
		_0024pd = p1._0024pd;
		_0024Pd = p1._0024Pd;
		_0024qd = p1._0024qd;
		_0024Qd = p1._0024Qd;
		_0024rd = p1._0024rd;
		_0024Rd = p1._0024Rd;
		_0024sd = p1._0024sd;
		_0024Sd = p1._0024Sd;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024Od = AgentMeta._0024UB<P1>(p2[0]);
		_0024pd = AgentMeta._0024UB<P2>(p2[1]);
		_0024Pd = AgentMeta._0024UB<P3>(p2[2]);
		_0024qd = AgentMeta._0024UB<P4>(p2[3]);
		_0024Qd = AgentMeta._0024UB<P5>(p2[4]);
		_0024rd = AgentMeta._0024UB<P6>(p2[5]);
		_0024Rd = AgentMeta._0024UB<P7>(p2[6]);
		_0024sd = AgentMeta._0024UB<P8>(p2[7]);
		_0024Sd = AgentMeta._0024UB<P9>(p2[8]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024od(((CInstanceMember<P1>)_0024Od)._0024Ozc(p1), ((CInstanceMember<P2>)_0024pd)._0024Ozc(p1), ((CInstanceMember<P3>)_0024Pd)._0024Ozc(p1), ((CInstanceMember<P4>)_0024qd)._0024Ozc(p1), ((CInstanceMember<P5>)_0024Qd)._0024Ozc(p1), ((CInstanceMember<P6>)_0024rd)._0024Ozc(p1), ((CInstanceMember<P7>)_0024Rd)._0024Ozc(p1), ((CInstanceMember<P8>)_0024sd)._0024Ozc(p1), ((CInstanceMember<P9>)_0024Sd)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024Od)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024pd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024Pd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024qd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024Qd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024rd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024Rd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024sd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024Sd)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9, P10 p10);

	private FunctionPointer _0024td;

	private IInstanceMember _0024Td;

	private IInstanceMember _0024ud;

	private IInstanceMember _0024Ud;

	private IInstanceMember _0024vd;

	private IInstanceMember _0024Vd;

	private IInstanceMember _0024wd;

	private IInstanceMember _0024Wd;

	private IInstanceMember _0024xd;

	private IInstanceMember _0024Xd;

	private IInstanceMember _0024yd;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024td = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> p1)
		: base(p1)
	{
		_0024td = p1._0024td;
		_0024Td = p1._0024Td;
		_0024ud = p1._0024ud;
		_0024Ud = p1._0024Ud;
		_0024vd = p1._0024vd;
		_0024Vd = p1._0024Vd;
		_0024wd = p1._0024wd;
		_0024Wd = p1._0024Wd;
		_0024xd = p1._0024xd;
		_0024Xd = p1._0024Xd;
		_0024yd = p1._0024yd;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024Td = AgentMeta._0024UB<P1>(p2[0]);
		_0024ud = AgentMeta._0024UB<P2>(p2[1]);
		_0024Ud = AgentMeta._0024UB<P3>(p2[2]);
		_0024vd = AgentMeta._0024UB<P4>(p2[3]);
		_0024Vd = AgentMeta._0024UB<P5>(p2[4]);
		_0024wd = AgentMeta._0024UB<P6>(p2[5]);
		_0024Wd = AgentMeta._0024UB<P7>(p2[6]);
		_0024xd = AgentMeta._0024UB<P8>(p2[7]);
		_0024Xd = AgentMeta._0024UB<P9>(p2[8]);
		_0024yd = AgentMeta._0024UB<P10>(p2[9]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024td(((CInstanceMember<P1>)_0024Td)._0024Ozc(p1), ((CInstanceMember<P2>)_0024ud)._0024Ozc(p1), ((CInstanceMember<P3>)_0024Ud)._0024Ozc(p1), ((CInstanceMember<P4>)_0024vd)._0024Ozc(p1), ((CInstanceMember<P5>)_0024Vd)._0024Ozc(p1), ((CInstanceMember<P6>)_0024wd)._0024Ozc(p1), ((CInstanceMember<P7>)_0024Wd)._0024Ozc(p1), ((CInstanceMember<P8>)_0024xd)._0024Ozc(p1), ((CInstanceMember<P9>)_0024Xd)._0024Ozc(p1), ((CInstanceMember<P10>)_0024yd)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024Td)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024ud)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024Ud)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024vd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024Vd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024wd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024Wd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024xd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024Xd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		p2._0024ZD(p3, ((CInstanceMember<P10>)_0024yd)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9, P10 p10, P11 p11);

	private FunctionPointer _0024Yd;

	private IInstanceMember _0024zd;

	private IInstanceMember _0024Zd;

	private IInstanceMember _0024aD;

	private IInstanceMember _0024AD;

	private IInstanceMember _0024bD;

	private IInstanceMember _0024BD;

	private IInstanceMember _0024cD;

	private IInstanceMember _0024CD;

	private IInstanceMember _0024dD;

	private IInstanceMember _0024DD;

	private IInstanceMember _0024eD;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024Yd = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11> p1)
		: base(p1)
	{
		_0024Yd = p1._0024Yd;
		_0024zd = p1._0024zd;
		_0024Zd = p1._0024Zd;
		_0024aD = p1._0024aD;
		_0024AD = p1._0024AD;
		_0024bD = p1._0024bD;
		_0024BD = p1._0024BD;
		_0024cD = p1._0024cD;
		_0024CD = p1._0024CD;
		_0024dD = p1._0024dD;
		_0024DD = p1._0024DD;
		_0024eD = p1._0024eD;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024zd = AgentMeta._0024UB<P1>(p2[0]);
		_0024Zd = AgentMeta._0024UB<P2>(p2[1]);
		_0024aD = AgentMeta._0024UB<P3>(p2[2]);
		_0024AD = AgentMeta._0024UB<P4>(p2[3]);
		_0024bD = AgentMeta._0024UB<P5>(p2[4]);
		_0024BD = AgentMeta._0024UB<P6>(p2[5]);
		_0024cD = AgentMeta._0024UB<P7>(p2[6]);
		_0024CD = AgentMeta._0024UB<P8>(p2[7]);
		_0024dD = AgentMeta._0024UB<P9>(p2[8]);
		_0024DD = AgentMeta._0024UB<P10>(p2[9]);
		_0024eD = AgentMeta._0024UB<P11>(p2[10]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024Yd(((CInstanceMember<P1>)_0024zd)._0024Ozc(p1), ((CInstanceMember<P2>)_0024Zd)._0024Ozc(p1), ((CInstanceMember<P3>)_0024aD)._0024Ozc(p1), ((CInstanceMember<P4>)_0024AD)._0024Ozc(p1), ((CInstanceMember<P5>)_0024bD)._0024Ozc(p1), ((CInstanceMember<P6>)_0024BD)._0024Ozc(p1), ((CInstanceMember<P7>)_0024cD)._0024Ozc(p1), ((CInstanceMember<P8>)_0024CD)._0024Ozc(p1), ((CInstanceMember<P9>)_0024dD)._0024Ozc(p1), ((CInstanceMember<P10>)_0024DD)._0024Ozc(p1), ((CInstanceMember<P11>)_0024eD)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024zd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024Zd)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024aD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024AD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024bD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024BD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024cD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024CD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024dD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		p2._0024ZD(p3, ((CInstanceMember<P10>)_0024DD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		p2._0024ZD(p3, ((CInstanceMember<P11>)_0024eD)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9, P10 p10, P11 p11, P12 p12);

	private FunctionPointer _0024ED;

	private IInstanceMember _0024fD;

	private IInstanceMember _0024FD;

	private IInstanceMember _0024gD;

	private IInstanceMember _0024GD;

	private IInstanceMember _0024hD;

	private IInstanceMember _0024HD;

	private IInstanceMember _0024iD;

	private IInstanceMember _0024ID;

	private IInstanceMember _0024jD;

	private IInstanceMember _0024JD;

	private IInstanceMember _0024kD;

	private IInstanceMember _0024KD;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024ED = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12> p1)
		: base(p1)
	{
		_0024ED = p1._0024ED;
		_0024fD = p1._0024fD;
		_0024FD = p1._0024FD;
		_0024gD = p1._0024gD;
		_0024GD = p1._0024GD;
		_0024hD = p1._0024hD;
		_0024HD = p1._0024HD;
		_0024iD = p1._0024iD;
		_0024ID = p1._0024ID;
		_0024jD = p1._0024jD;
		_0024JD = p1._0024JD;
		_0024kD = p1._0024kD;
		_0024KD = p1._0024KD;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024fD = AgentMeta._0024UB<P1>(p2[0]);
		_0024FD = AgentMeta._0024UB<P2>(p2[1]);
		_0024gD = AgentMeta._0024UB<P3>(p2[2]);
		_0024GD = AgentMeta._0024UB<P4>(p2[3]);
		_0024hD = AgentMeta._0024UB<P5>(p2[4]);
		_0024HD = AgentMeta._0024UB<P6>(p2[5]);
		_0024iD = AgentMeta._0024UB<P7>(p2[6]);
		_0024ID = AgentMeta._0024UB<P8>(p2[7]);
		_0024jD = AgentMeta._0024UB<P9>(p2[8]);
		_0024JD = AgentMeta._0024UB<P10>(p2[9]);
		_0024kD = AgentMeta._0024UB<P11>(p2[10]);
		_0024KD = AgentMeta._0024UB<P12>(p2[11]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024ED(((CInstanceMember<P1>)_0024fD)._0024Ozc(p1), ((CInstanceMember<P2>)_0024FD)._0024Ozc(p1), ((CInstanceMember<P3>)_0024gD)._0024Ozc(p1), ((CInstanceMember<P4>)_0024GD)._0024Ozc(p1), ((CInstanceMember<P5>)_0024hD)._0024Ozc(p1), ((CInstanceMember<P6>)_0024HD)._0024Ozc(p1), ((CInstanceMember<P7>)_0024iD)._0024Ozc(p1), ((CInstanceMember<P8>)_0024ID)._0024Ozc(p1), ((CInstanceMember<P9>)_0024jD)._0024Ozc(p1), ((CInstanceMember<P10>)_0024JD)._0024Ozc(p1), ((CInstanceMember<P11>)_0024kD)._0024Ozc(p1), ((CInstanceMember<P12>)_0024KD)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024fD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024FD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024gD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024GD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024hD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024HD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024iD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024ID)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024jD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		p2._0024ZD(p3, ((CInstanceMember<P10>)_0024JD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		p2._0024ZD(p3, ((CInstanceMember<P11>)_0024kD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		p2._0024ZD(p3, ((CInstanceMember<P12>)_0024KD)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9, P10 p10, P11 p11, P12 p12, P13 p13);

	private FunctionPointer _0024lD;

	private IInstanceMember _0024LD;

	private IInstanceMember _0024mD;

	private IInstanceMember _0024MD;

	private IInstanceMember _0024nD;

	private IInstanceMember _0024ND;

	private IInstanceMember _0024oD;

	private IInstanceMember _0024OD;

	private IInstanceMember _0024pD;

	private IInstanceMember _0024PD;

	private IInstanceMember _0024qD;

	private IInstanceMember _0024QD;

	private IInstanceMember _0024rD;

	private IInstanceMember _0024RD;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024lD = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13> p1)
		: base(p1)
	{
		_0024lD = p1._0024lD;
		_0024LD = p1._0024LD;
		_0024mD = p1._0024mD;
		_0024MD = p1._0024MD;
		_0024nD = p1._0024nD;
		_0024ND = p1._0024ND;
		_0024oD = p1._0024oD;
		_0024OD = p1._0024OD;
		_0024pD = p1._0024pD;
		_0024PD = p1._0024PD;
		_0024qD = p1._0024qD;
		_0024QD = p1._0024QD;
		_0024rD = p1._0024rD;
		_0024RD = p1._0024RD;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024LD = AgentMeta._0024UB<P1>(p2[0]);
		_0024mD = AgentMeta._0024UB<P2>(p2[1]);
		_0024MD = AgentMeta._0024UB<P3>(p2[2]);
		_0024nD = AgentMeta._0024UB<P4>(p2[3]);
		_0024ND = AgentMeta._0024UB<P5>(p2[4]);
		_0024oD = AgentMeta._0024UB<P6>(p2[5]);
		_0024OD = AgentMeta._0024UB<P7>(p2[6]);
		_0024pD = AgentMeta._0024UB<P8>(p2[7]);
		_0024PD = AgentMeta._0024UB<P9>(p2[8]);
		_0024qD = AgentMeta._0024UB<P10>(p2[9]);
		_0024QD = AgentMeta._0024UB<P11>(p2[10]);
		_0024rD = AgentMeta._0024UB<P12>(p2[11]);
		_0024RD = AgentMeta._0024UB<P13>(p2[12]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024lD(((CInstanceMember<P1>)_0024LD)._0024Ozc(p1), ((CInstanceMember<P2>)_0024mD)._0024Ozc(p1), ((CInstanceMember<P3>)_0024MD)._0024Ozc(p1), ((CInstanceMember<P4>)_0024nD)._0024Ozc(p1), ((CInstanceMember<P5>)_0024ND)._0024Ozc(p1), ((CInstanceMember<P6>)_0024oD)._0024Ozc(p1), ((CInstanceMember<P7>)_0024OD)._0024Ozc(p1), ((CInstanceMember<P8>)_0024pD)._0024Ozc(p1), ((CInstanceMember<P9>)_0024PD)._0024Ozc(p1), ((CInstanceMember<P10>)_0024qD)._0024Ozc(p1), ((CInstanceMember<P11>)_0024QD)._0024Ozc(p1), ((CInstanceMember<P12>)_0024rD)._0024Ozc(p1), ((CInstanceMember<P13>)_0024RD)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024LD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024mD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024MD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024nD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024ND)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024oD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024OD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024pD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024PD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		p2._0024ZD(p3, ((CInstanceMember<P10>)_0024qD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		p2._0024ZD(p3, ((CInstanceMember<P11>)_0024QD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		p2._0024ZD(p3, ((CInstanceMember<P12>)_0024rD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 12);
		p2._0024ZD(p3, ((CInstanceMember<P13>)_0024RD)._0024Ozc(p1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, P6 p6, P7 p7, P8 p8, P9 p9, P10 p10, P11 p11, P12 p12, P13 p13, P14 p14);

	private FunctionPointer _0024sD;

	private IInstanceMember _0024SD;

	private IInstanceMember _0024tD;

	private IInstanceMember _0024TD;

	private IInstanceMember _0024uD;

	private IInstanceMember _0024UD;

	private IInstanceMember _0024vD;

	private IInstanceMember _0024VD;

	private IInstanceMember _0024wD;

	private IInstanceMember _0024WD;

	private IInstanceMember _0024xD;

	private IInstanceMember _0024XD;

	private IInstanceMember _0024yD;

	private IInstanceMember _0024YD;

	private IInstanceMember _0024zD;

	public CAgentStaticMethodVoid(FunctionPointer p1)
	{
		_0024sD = p1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14> p1)
		: base(p1)
	{
		_0024sD = p1._0024sD;
		_0024SD = p1._0024SD;
		_0024tD = p1._0024tD;
		_0024TD = p1._0024TD;
		_0024uD = p1._0024uD;
		_0024UD = p1._0024UD;
		_0024vD = p1._0024vD;
		_0024VD = p1._0024VD;
		_0024wD = p1._0024wD;
		_0024WD = p1._0024WD;
		_0024xD = p1._0024xD;
		_0024XD = p1._0024XD;
		_0024yD = p1._0024yD;
		_0024YD = p1._0024YD;
		_0024zD = p1._0024zD;
	}

	public override IMethod _0024Czc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14>(this);
	}

	public override void _0024dzc(string p1, string[] p2)
	{
		_instance = p1;
		_0024SD = AgentMeta._0024UB<P1>(p2[0]);
		_0024tD = AgentMeta._0024UB<P2>(p2[1]);
		_0024TD = AgentMeta._0024UB<P3>(p2[2]);
		_0024uD = AgentMeta._0024UB<P4>(p2[3]);
		_0024UD = AgentMeta._0024UB<P5>(p2[4]);
		_0024vD = AgentMeta._0024UB<P6>(p2[5]);
		_0024VD = AgentMeta._0024UB<P7>(p2[6]);
		_0024wD = AgentMeta._0024UB<P8>(p2[7]);
		_0024WD = AgentMeta._0024UB<P9>(p2[8]);
		_0024xD = AgentMeta._0024UB<P10>(p2[9]);
		_0024XD = AgentMeta._0024UB<P11>(p2[10]);
		_0024yD = AgentMeta._0024UB<P12>(p2[11]);
		_0024YD = AgentMeta._0024UB<P13>(p2[12]);
		_0024zD = AgentMeta._0024UB<P14>(p2[13]);
	}

	public override void _0024Dzc(Agent p1)
	{
		_0024sD(((CInstanceMember<P1>)_0024SD)._0024Ozc(p1), ((CInstanceMember<P2>)_0024tD)._0024Ozc(p1), ((CInstanceMember<P3>)_0024TD)._0024Ozc(p1), ((CInstanceMember<P4>)_0024uD)._0024Ozc(p1), ((CInstanceMember<P5>)_0024UD)._0024Ozc(p1), ((CInstanceMember<P6>)_0024vD)._0024Ozc(p1), ((CInstanceMember<P7>)_0024VD)._0024Ozc(p1), ((CInstanceMember<P8>)_0024wD)._0024Ozc(p1), ((CInstanceMember<P9>)_0024WD)._0024Ozc(p1), ((CInstanceMember<P10>)_0024xD)._0024Ozc(p1), ((CInstanceMember<P11>)_0024XD)._0024Ozc(p1), ((CInstanceMember<P12>)_0024yD)._0024Ozc(p1), ((CInstanceMember<P13>)_0024YD)._0024Ozc(p1), ((CInstanceMember<P14>)_0024zD)._0024Ozc(p1));
	}

	public override void _0024Wzc(Agent p1, BehaviorTreeTask p2)
	{
		string p3 = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		p2._0024ZD(p3, ((CInstanceMember<P1>)_0024SD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		p2._0024ZD(p3, ((CInstanceMember<P2>)_0024tD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		p2._0024ZD(p3, ((CInstanceMember<P3>)_0024TD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		p2._0024ZD(p3, ((CInstanceMember<P4>)_0024uD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		p2._0024ZD(p3, ((CInstanceMember<P5>)_0024UD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		p2._0024ZD(p3, ((CInstanceMember<P6>)_0024vD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		p2._0024ZD(p3, ((CInstanceMember<P7>)_0024VD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		p2._0024ZD(p3, ((CInstanceMember<P8>)_0024wD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		p2._0024ZD(p3, ((CInstanceMember<P9>)_0024WD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		p2._0024ZD(p3, ((CInstanceMember<P10>)_0024xD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		p2._0024ZD(p3, ((CInstanceMember<P11>)_0024XD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		p2._0024ZD(p3, ((CInstanceMember<P12>)_0024yD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 12);
		p2._0024ZD(p3, ((CInstanceMember<P13>)_0024YD)._0024Ozc(p1));
		p3 = string.Format("{0}{1}", "_$local_task_param_$_", 13);
		p2._0024ZD(p3, ((CInstanceMember<P14>)_0024zD)._0024Ozc(p1));
	}
}
