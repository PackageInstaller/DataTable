namespace behaviac;

public class CAgentStaticMethodVoid : CAgentMethodVoidBase
{
	public delegate void FunctionPointer();

	private FunctionPointer _0024RC;

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024RC = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid _1)
		: base(_1)
	{
		_0024RC = _1._0024RC;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024RC();
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
	}
}
public class CAgentStaticMethodVoid<P1> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1);

	private FunctionPointer _0024sC;

	private IInstanceMember _0024SC;

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024sC = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1> _1)
		: base(_1)
	{
		_0024sC = _1._0024sC;
		_0024SC = _1._0024SC;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024SC = AgentMeta._0024UB<P1>(_1[0]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024sC(((CInstanceMember<P1>)_0024SC)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024SC)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1);

	private FunctionPointer _0024tC;

	private IInstanceMember _0024TC;

	private IInstanceMember _0024uC;

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024tC = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2> _1)
		: base(_1)
	{
		_0024tC = _1._0024tC;
		_0024TC = _1._0024TC;
		_0024uC = _1._0024uC;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024TC = AgentMeta._0024UB<P1>(_1[0]);
		_0024uC = AgentMeta._0024UB<P2>(_1[1]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024tC(((CInstanceMember<P1>)_0024TC)._0024Tyc(_1), ((CInstanceMember<P2>)_0024uC)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024TC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024uC)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1);

	private FunctionPointer _0024UC;

	private IInstanceMember _0024vC;

	private IInstanceMember _0024VC;

	private IInstanceMember _0024wC;

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024UC = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3> _1)
		: base(_1)
	{
		_0024UC = _1._0024UC;
		_0024vC = _1._0024vC;
		_0024VC = _1._0024VC;
		_0024wC = _1._0024wC;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024vC = AgentMeta._0024UB<P1>(_1[0]);
		_0024VC = AgentMeta._0024UB<P2>(_1[1]);
		_0024wC = AgentMeta._0024UB<P3>(_1[2]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024UC(((CInstanceMember<P1>)_0024vC)._0024Tyc(_1), ((CInstanceMember<P2>)_0024VC)._0024Tyc(_1), ((CInstanceMember<P3>)_0024wC)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024vC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024VC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024wC)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1);

	private FunctionPointer _0024WC;

	private IInstanceMember _0024xC;

	private IInstanceMember _0024XC;

	private IInstanceMember _0024yC;

	private IInstanceMember _0024YC;

	public CAgentStaticMethodVoid(FunctionPointer _1, IInstanceMember _1, IInstanceMember _1, IInstanceMember _1, IInstanceMember _1)
	{
		_0024WC = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4> _1)
		: base(_1)
	{
		_0024WC = _1._0024WC;
		_0024xC = _1._0024xC;
		_0024XC = _1._0024XC;
		_0024yC = _1._0024yC;
		_0024YC = _1._0024YC;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024xC = AgentMeta._0024UB<P1>(_1[0]);
		_0024XC = AgentMeta._0024UB<P2>(_1[1]);
		_0024yC = AgentMeta._0024UB<P3>(_1[2]);
		_0024YC = AgentMeta._0024UB<P4>(_1[3]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024WC(((CInstanceMember<P1>)_0024xC)._0024Tyc(_1), ((CInstanceMember<P2>)_0024XC)._0024Tyc(_1), ((CInstanceMember<P3>)_0024yC)._0024Tyc(_1), ((CInstanceMember<P4>)_0024YC)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024xC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024XC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024yC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024YC)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1, P5 _1);

	private FunctionPointer _0024zC;

	private IInstanceMember _0024ZC;

	private IInstanceMember _0024ad;

	private IInstanceMember _0024Ad;

	private IInstanceMember _0024bd;

	private IInstanceMember _0024Bd;

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024zC = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5> _1)
		: base(_1)
	{
		_0024zC = _1._0024zC;
		_0024ZC = _1._0024ZC;
		_0024ad = _1._0024ad;
		_0024Ad = _1._0024Ad;
		_0024bd = _1._0024bd;
		_0024Bd = _1._0024Bd;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024ZC = AgentMeta._0024UB<P1>(_1[0]);
		_0024ad = AgentMeta._0024UB<P2>(_1[1]);
		_0024Ad = AgentMeta._0024UB<P3>(_1[2]);
		_0024bd = AgentMeta._0024UB<P4>(_1[3]);
		_0024Bd = AgentMeta._0024UB<P5>(_1[4]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024zC(((CInstanceMember<P1>)_0024ZC)._0024Tyc(_1), ((CInstanceMember<P2>)_0024ad)._0024Tyc(_1), ((CInstanceMember<P3>)_0024Ad)._0024Tyc(_1), ((CInstanceMember<P4>)_0024bd)._0024Tyc(_1), ((CInstanceMember<P5>)_0024Bd)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024ZC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024ad)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024Ad)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024bd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024Bd)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1);

	private FunctionPointer _0024cd;

	private IInstanceMember _0024Cd;

	private IInstanceMember _0024dd;

	private IInstanceMember _0024Dd;

	private IInstanceMember _0024ed;

	private IInstanceMember _0024Ed;

	private IInstanceMember _0024fd;

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024cd = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6> _1)
		: base(_1)
	{
		_0024cd = _1._0024cd;
		_0024Cd = _1._0024Cd;
		_0024dd = _1._0024dd;
		_0024Dd = _1._0024Dd;
		_0024ed = _1._0024ed;
		_0024Ed = _1._0024Ed;
		_0024fd = _1._0024fd;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024Cd = AgentMeta._0024UB<P1>(_1[0]);
		_0024dd = AgentMeta._0024UB<P2>(_1[1]);
		_0024Dd = AgentMeta._0024UB<P3>(_1[2]);
		_0024ed = AgentMeta._0024UB<P4>(_1[3]);
		_0024Ed = AgentMeta._0024UB<P5>(_1[4]);
		_0024fd = AgentMeta._0024UB<P6>(_1[5]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024cd(((CInstanceMember<P1>)_0024Cd)._0024Tyc(_1), ((CInstanceMember<P2>)_0024dd)._0024Tyc(_1), ((CInstanceMember<P3>)_0024Dd)._0024Tyc(_1), ((CInstanceMember<P4>)_0024ed)._0024Tyc(_1), ((CInstanceMember<P5>)_0024Ed)._0024Tyc(_1), ((CInstanceMember<P6>)_0024fd)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024Cd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024dd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024Dd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024ed)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024Ed)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024fd)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1);

	private FunctionPointer _0024Fd;

	private IInstanceMember _0024gd;

	private IInstanceMember _0024Gd;

	private IInstanceMember _0024hd;

	private IInstanceMember _0024Hd;

	private IInstanceMember _0024id;

	private IInstanceMember _0024Id;

	private IInstanceMember _0024jd;

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024Fd = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7> _1)
		: base(_1)
	{
		_0024Fd = _1._0024Fd;
		_0024gd = _1._0024gd;
		_0024Gd = _1._0024Gd;
		_0024hd = _1._0024hd;
		_0024Hd = _1._0024Hd;
		_0024id = _1._0024id;
		_0024Id = _1._0024Id;
		_0024jd = _1._0024jd;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024gd = AgentMeta._0024UB<P1>(_1[0]);
		_0024Gd = AgentMeta._0024UB<P2>(_1[1]);
		_0024hd = AgentMeta._0024UB<P3>(_1[2]);
		_0024Hd = AgentMeta._0024UB<P4>(_1[3]);
		_0024id = AgentMeta._0024UB<P5>(_1[4]);
		_0024Id = AgentMeta._0024UB<P6>(_1[5]);
		_0024jd = AgentMeta._0024UB<P7>(_1[6]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024Fd(((CInstanceMember<P1>)_0024gd)._0024Tyc(_1), ((CInstanceMember<P2>)_0024Gd)._0024Tyc(_1), ((CInstanceMember<P3>)_0024hd)._0024Tyc(_1), ((CInstanceMember<P4>)_0024Hd)._0024Tyc(_1), ((CInstanceMember<P5>)_0024id)._0024Tyc(_1), ((CInstanceMember<P6>)_0024Id)._0024Tyc(_1), ((CInstanceMember<P7>)_0024jd)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024gd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024Gd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024hd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024Hd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024id)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024Id)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024jd)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1);

	private FunctionPointer _0024Jd;

	private IInstanceMember _0024kd;

	private IInstanceMember _0024Kd;

	private IInstanceMember _0024ld;

	private IInstanceMember _0024Ld;

	private IInstanceMember _0024md;

	private IInstanceMember _0024Md;

	private IInstanceMember _0024nd;

	private IInstanceMember _0024Nd;

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024Jd = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8> _1)
		: base(_1)
	{
		_0024Jd = _1._0024Jd;
		_0024kd = _1._0024kd;
		_0024Kd = _1._0024Kd;
		_0024ld = _1._0024ld;
		_0024Ld = _1._0024Ld;
		_0024md = _1._0024md;
		_0024Md = _1._0024Md;
		_0024nd = _1._0024nd;
		_0024Nd = _1._0024Nd;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024kd = AgentMeta._0024UB<P1>(_1[0]);
		_0024Kd = AgentMeta._0024UB<P2>(_1[1]);
		_0024ld = AgentMeta._0024UB<P3>(_1[2]);
		_0024Ld = AgentMeta._0024UB<P4>(_1[3]);
		_0024md = AgentMeta._0024UB<P5>(_1[4]);
		_0024Md = AgentMeta._0024UB<P6>(_1[5]);
		_0024nd = AgentMeta._0024UB<P7>(_1[6]);
		_0024Nd = AgentMeta._0024UB<P8>(_1[7]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024Jd(((CInstanceMember<P1>)_0024kd)._0024Tyc(_1), ((CInstanceMember<P2>)_0024Kd)._0024Tyc(_1), ((CInstanceMember<P3>)_0024ld)._0024Tyc(_1), ((CInstanceMember<P4>)_0024Ld)._0024Tyc(_1), ((CInstanceMember<P5>)_0024md)._0024Tyc(_1), ((CInstanceMember<P6>)_0024Md)._0024Tyc(_1), ((CInstanceMember<P7>)_0024nd)._0024Tyc(_1), ((CInstanceMember<P8>)_0024Nd)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024kd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024Kd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024ld)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024Ld)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024md)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024Md)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024nd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024Nd)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1);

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

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024od = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9> _1)
		: base(_1)
	{
		_0024od = _1._0024od;
		_0024Od = _1._0024Od;
		_0024pd = _1._0024pd;
		_0024Pd = _1._0024Pd;
		_0024qd = _1._0024qd;
		_0024Qd = _1._0024Qd;
		_0024rd = _1._0024rd;
		_0024Rd = _1._0024Rd;
		_0024sd = _1._0024sd;
		_0024Sd = _1._0024Sd;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024Od = AgentMeta._0024UB<P1>(_1[0]);
		_0024pd = AgentMeta._0024UB<P2>(_1[1]);
		_0024Pd = AgentMeta._0024UB<P3>(_1[2]);
		_0024qd = AgentMeta._0024UB<P4>(_1[3]);
		_0024Qd = AgentMeta._0024UB<P5>(_1[4]);
		_0024rd = AgentMeta._0024UB<P6>(_1[5]);
		_0024Rd = AgentMeta._0024UB<P7>(_1[6]);
		_0024sd = AgentMeta._0024UB<P8>(_1[7]);
		_0024Sd = AgentMeta._0024UB<P9>(_1[8]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024od(((CInstanceMember<P1>)_0024Od)._0024Tyc(_1), ((CInstanceMember<P2>)_0024pd)._0024Tyc(_1), ((CInstanceMember<P3>)_0024Pd)._0024Tyc(_1), ((CInstanceMember<P4>)_0024qd)._0024Tyc(_1), ((CInstanceMember<P5>)_0024Qd)._0024Tyc(_1), ((CInstanceMember<P6>)_0024rd)._0024Tyc(_1), ((CInstanceMember<P7>)_0024Rd)._0024Tyc(_1), ((CInstanceMember<P8>)_0024sd)._0024Tyc(_1), ((CInstanceMember<P9>)_0024Sd)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024Od)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024pd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024Pd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024qd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024Qd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024rd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024Rd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024sd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024Sd)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1, P10 _1);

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

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024td = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> _1)
		: base(_1)
	{
		_0024td = _1._0024td;
		_0024Td = _1._0024Td;
		_0024ud = _1._0024ud;
		_0024Ud = _1._0024Ud;
		_0024vd = _1._0024vd;
		_0024Vd = _1._0024Vd;
		_0024wd = _1._0024wd;
		_0024Wd = _1._0024Wd;
		_0024xd = _1._0024xd;
		_0024Xd = _1._0024Xd;
		_0024yd = _1._0024yd;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024Td = AgentMeta._0024UB<P1>(_1[0]);
		_0024ud = AgentMeta._0024UB<P2>(_1[1]);
		_0024Ud = AgentMeta._0024UB<P3>(_1[2]);
		_0024vd = AgentMeta._0024UB<P4>(_1[3]);
		_0024Vd = AgentMeta._0024UB<P5>(_1[4]);
		_0024wd = AgentMeta._0024UB<P6>(_1[5]);
		_0024Wd = AgentMeta._0024UB<P7>(_1[6]);
		_0024xd = AgentMeta._0024UB<P8>(_1[7]);
		_0024Xd = AgentMeta._0024UB<P9>(_1[8]);
		_0024yd = AgentMeta._0024UB<P10>(_1[9]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024td(((CInstanceMember<P1>)_0024Td)._0024Tyc(_1), ((CInstanceMember<P2>)_0024ud)._0024Tyc(_1), ((CInstanceMember<P3>)_0024Ud)._0024Tyc(_1), ((CInstanceMember<P4>)_0024vd)._0024Tyc(_1), ((CInstanceMember<P5>)_0024Vd)._0024Tyc(_1), ((CInstanceMember<P6>)_0024wd)._0024Tyc(_1), ((CInstanceMember<P7>)_0024Wd)._0024Tyc(_1), ((CInstanceMember<P8>)_0024xd)._0024Tyc(_1), ((CInstanceMember<P9>)_0024Xd)._0024Tyc(_1), ((CInstanceMember<P10>)_0024yd)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024Td)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024ud)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024Ud)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024vd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024Vd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024wd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024Wd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024xd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024Xd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		_1._0024ZD(text, ((CInstanceMember<P10>)_0024yd)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1, P10 _1, P11 _1);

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

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024Yd = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11> _1)
		: base(_1)
	{
		_0024Yd = _1._0024Yd;
		_0024zd = _1._0024zd;
		_0024Zd = _1._0024Zd;
		_0024aD = _1._0024aD;
		_0024AD = _1._0024AD;
		_0024bD = _1._0024bD;
		_0024BD = _1._0024BD;
		_0024cD = _1._0024cD;
		_0024CD = _1._0024CD;
		_0024dD = _1._0024dD;
		_0024DD = _1._0024DD;
		_0024eD = _1._0024eD;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024zd = AgentMeta._0024UB<P1>(_1[0]);
		_0024Zd = AgentMeta._0024UB<P2>(_1[1]);
		_0024aD = AgentMeta._0024UB<P3>(_1[2]);
		_0024AD = AgentMeta._0024UB<P4>(_1[3]);
		_0024bD = AgentMeta._0024UB<P5>(_1[4]);
		_0024BD = AgentMeta._0024UB<P6>(_1[5]);
		_0024cD = AgentMeta._0024UB<P7>(_1[6]);
		_0024CD = AgentMeta._0024UB<P8>(_1[7]);
		_0024dD = AgentMeta._0024UB<P9>(_1[8]);
		_0024DD = AgentMeta._0024UB<P10>(_1[9]);
		_0024eD = AgentMeta._0024UB<P11>(_1[10]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024Yd(((CInstanceMember<P1>)_0024zd)._0024Tyc(_1), ((CInstanceMember<P2>)_0024Zd)._0024Tyc(_1), ((CInstanceMember<P3>)_0024aD)._0024Tyc(_1), ((CInstanceMember<P4>)_0024AD)._0024Tyc(_1), ((CInstanceMember<P5>)_0024bD)._0024Tyc(_1), ((CInstanceMember<P6>)_0024BD)._0024Tyc(_1), ((CInstanceMember<P7>)_0024cD)._0024Tyc(_1), ((CInstanceMember<P8>)_0024CD)._0024Tyc(_1), ((CInstanceMember<P9>)_0024dD)._0024Tyc(_1), ((CInstanceMember<P10>)_0024DD)._0024Tyc(_1), ((CInstanceMember<P11>)_0024eD)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024zd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024Zd)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024aD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024AD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024bD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024BD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024cD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024CD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024dD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		_1._0024ZD(text, ((CInstanceMember<P10>)_0024DD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		_1._0024ZD(text, ((CInstanceMember<P11>)_0024eD)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1, P10 _1, P11 _1, P12 _1);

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

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024ED = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12> _1)
		: base(_1)
	{
		_0024ED = _1._0024ED;
		_0024fD = _1._0024fD;
		_0024FD = _1._0024FD;
		_0024gD = _1._0024gD;
		_0024GD = _1._0024GD;
		_0024hD = _1._0024hD;
		_0024HD = _1._0024HD;
		_0024iD = _1._0024iD;
		_0024ID = _1._0024ID;
		_0024jD = _1._0024jD;
		_0024JD = _1._0024JD;
		_0024kD = _1._0024kD;
		_0024KD = _1._0024KD;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024fD = AgentMeta._0024UB<P1>(_1[0]);
		_0024FD = AgentMeta._0024UB<P2>(_1[1]);
		_0024gD = AgentMeta._0024UB<P3>(_1[2]);
		_0024GD = AgentMeta._0024UB<P4>(_1[3]);
		_0024hD = AgentMeta._0024UB<P5>(_1[4]);
		_0024HD = AgentMeta._0024UB<P6>(_1[5]);
		_0024iD = AgentMeta._0024UB<P7>(_1[6]);
		_0024ID = AgentMeta._0024UB<P8>(_1[7]);
		_0024jD = AgentMeta._0024UB<P9>(_1[8]);
		_0024JD = AgentMeta._0024UB<P10>(_1[9]);
		_0024kD = AgentMeta._0024UB<P11>(_1[10]);
		_0024KD = AgentMeta._0024UB<P12>(_1[11]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024ED(((CInstanceMember<P1>)_0024fD)._0024Tyc(_1), ((CInstanceMember<P2>)_0024FD)._0024Tyc(_1), ((CInstanceMember<P3>)_0024gD)._0024Tyc(_1), ((CInstanceMember<P4>)_0024GD)._0024Tyc(_1), ((CInstanceMember<P5>)_0024hD)._0024Tyc(_1), ((CInstanceMember<P6>)_0024HD)._0024Tyc(_1), ((CInstanceMember<P7>)_0024iD)._0024Tyc(_1), ((CInstanceMember<P8>)_0024ID)._0024Tyc(_1), ((CInstanceMember<P9>)_0024jD)._0024Tyc(_1), ((CInstanceMember<P10>)_0024JD)._0024Tyc(_1), ((CInstanceMember<P11>)_0024kD)._0024Tyc(_1), ((CInstanceMember<P12>)_0024KD)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024fD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024FD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024gD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024GD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024hD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024HD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024iD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024ID)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024jD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		_1._0024ZD(text, ((CInstanceMember<P10>)_0024JD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		_1._0024ZD(text, ((CInstanceMember<P11>)_0024kD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		_1._0024ZD(text, ((CInstanceMember<P12>)_0024KD)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1, P10 _1, P11 _1, P12 _1, P13 _1);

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

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024lD = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13> _1)
		: base(_1)
	{
		_0024lD = _1._0024lD;
		_0024LD = _1._0024LD;
		_0024mD = _1._0024mD;
		_0024MD = _1._0024MD;
		_0024nD = _1._0024nD;
		_0024ND = _1._0024ND;
		_0024oD = _1._0024oD;
		_0024OD = _1._0024OD;
		_0024pD = _1._0024pD;
		_0024PD = _1._0024PD;
		_0024qD = _1._0024qD;
		_0024QD = _1._0024QD;
		_0024rD = _1._0024rD;
		_0024RD = _1._0024RD;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024LD = AgentMeta._0024UB<P1>(_1[0]);
		_0024mD = AgentMeta._0024UB<P2>(_1[1]);
		_0024MD = AgentMeta._0024UB<P3>(_1[2]);
		_0024nD = AgentMeta._0024UB<P4>(_1[3]);
		_0024ND = AgentMeta._0024UB<P5>(_1[4]);
		_0024oD = AgentMeta._0024UB<P6>(_1[5]);
		_0024OD = AgentMeta._0024UB<P7>(_1[6]);
		_0024pD = AgentMeta._0024UB<P8>(_1[7]);
		_0024PD = AgentMeta._0024UB<P9>(_1[8]);
		_0024qD = AgentMeta._0024UB<P10>(_1[9]);
		_0024QD = AgentMeta._0024UB<P11>(_1[10]);
		_0024rD = AgentMeta._0024UB<P12>(_1[11]);
		_0024RD = AgentMeta._0024UB<P13>(_1[12]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024lD(((CInstanceMember<P1>)_0024LD)._0024Tyc(_1), ((CInstanceMember<P2>)_0024mD)._0024Tyc(_1), ((CInstanceMember<P3>)_0024MD)._0024Tyc(_1), ((CInstanceMember<P4>)_0024nD)._0024Tyc(_1), ((CInstanceMember<P5>)_0024ND)._0024Tyc(_1), ((CInstanceMember<P6>)_0024oD)._0024Tyc(_1), ((CInstanceMember<P7>)_0024OD)._0024Tyc(_1), ((CInstanceMember<P8>)_0024pD)._0024Tyc(_1), ((CInstanceMember<P9>)_0024PD)._0024Tyc(_1), ((CInstanceMember<P10>)_0024qD)._0024Tyc(_1), ((CInstanceMember<P11>)_0024QD)._0024Tyc(_1), ((CInstanceMember<P12>)_0024rD)._0024Tyc(_1), ((CInstanceMember<P13>)_0024RD)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024LD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024mD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024MD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024nD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024ND)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024oD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024OD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024pD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024PD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		_1._0024ZD(text, ((CInstanceMember<P10>)_0024qD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		_1._0024ZD(text, ((CInstanceMember<P11>)_0024QD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		_1._0024ZD(text, ((CInstanceMember<P12>)_0024rD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 12);
		_1._0024ZD(text, ((CInstanceMember<P13>)_0024RD)._0024Tyc(_1));
	}
}
public class CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1, P10 _1, P11 _1, P12 _1, P13 _1, P14 _1);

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

	public CAgentStaticMethodVoid(FunctionPointer _1)
	{
		_0024sD = _1;
	}

	public CAgentStaticMethodVoid(CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14> _1)
		: base(_1)
	{
		_0024sD = _1._0024sD;
		_0024SD = _1._0024SD;
		_0024tD = _1._0024tD;
		_0024TD = _1._0024TD;
		_0024uD = _1._0024uD;
		_0024UD = _1._0024UD;
		_0024vD = _1._0024vD;
		_0024VD = _1._0024VD;
		_0024wD = _1._0024wD;
		_0024WD = _1._0024WD;
		_0024xD = _1._0024xD;
		_0024XD = _1._0024XD;
		_0024yD = _1._0024yD;
		_0024YD = _1._0024YD;
		_0024zD = _1._0024zD;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentStaticMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024SD = AgentMeta._0024UB<P1>(_1[0]);
		_0024tD = AgentMeta._0024UB<P2>(_1[1]);
		_0024TD = AgentMeta._0024UB<P3>(_1[2]);
		_0024uD = AgentMeta._0024UB<P4>(_1[3]);
		_0024UD = AgentMeta._0024UB<P5>(_1[4]);
		_0024vD = AgentMeta._0024UB<P6>(_1[5]);
		_0024VD = AgentMeta._0024UB<P7>(_1[6]);
		_0024wD = AgentMeta._0024UB<P8>(_1[7]);
		_0024WD = AgentMeta._0024UB<P9>(_1[8]);
		_0024xD = AgentMeta._0024UB<P10>(_1[9]);
		_0024XD = AgentMeta._0024UB<P11>(_1[10]);
		_0024yD = AgentMeta._0024UB<P12>(_1[11]);
		_0024YD = AgentMeta._0024UB<P13>(_1[12]);
		_0024zD = AgentMeta._0024UB<P14>(_1[13]);
	}

	public override void _0024Iyc(Agent _1)
	{
		_0024sD(((CInstanceMember<P1>)_0024SD)._0024Tyc(_1), ((CInstanceMember<P2>)_0024tD)._0024Tyc(_1), ((CInstanceMember<P3>)_0024TD)._0024Tyc(_1), ((CInstanceMember<P4>)_0024uD)._0024Tyc(_1), ((CInstanceMember<P5>)_0024UD)._0024Tyc(_1), ((CInstanceMember<P6>)_0024vD)._0024Tyc(_1), ((CInstanceMember<P7>)_0024VD)._0024Tyc(_1), ((CInstanceMember<P8>)_0024wD)._0024Tyc(_1), ((CInstanceMember<P9>)_0024WD)._0024Tyc(_1), ((CInstanceMember<P10>)_0024xD)._0024Tyc(_1), ((CInstanceMember<P11>)_0024XD)._0024Tyc(_1), ((CInstanceMember<P12>)_0024yD)._0024Tyc(_1), ((CInstanceMember<P13>)_0024YD)._0024Tyc(_1), ((CInstanceMember<P14>)_0024zD)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024SD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024tD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024TD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024uD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024UD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024vD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024VD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024wD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024WD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		_1._0024ZD(text, ((CInstanceMember<P10>)_0024xD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		_1._0024ZD(text, ((CInstanceMember<P11>)_0024XD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		_1._0024ZD(text, ((CInstanceMember<P12>)_0024yD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 12);
		_1._0024ZD(text, ((CInstanceMember<P13>)_0024YD)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 13);
		_1._0024ZD(text, ((CInstanceMember<P14>)_0024zD)._0024Tyc(_1));
	}
}
