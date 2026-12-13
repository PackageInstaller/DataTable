namespace behaviac;

public class CAgentMethodVoid : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1);

	private FunctionPointer _0024JB;

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024JB = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid _1)
		: base(_1)
	{
		_0024JB = _1._0024JB;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024JB(agent);
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
	}
}
public class CAgentMethodVoid<P1> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1);

	private FunctionPointer _0024kB;

	private IInstanceMember _0024KB;

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024kB = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1> _1)
		: base(_1)
	{
		_0024kB = _1._0024kB;
		_0024KB = _1._0024KB;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024KB = AgentMeta._0024UB<P1>(_1[0]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024kB(agent, ((CInstanceMember<P1>)_0024KB)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024KB)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1);

	private FunctionPointer _0024lB;

	private IInstanceMember _0024LB;

	private IInstanceMember _0024mB;

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024lB = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2> _1)
		: base(_1)
	{
		_0024lB = _1._0024lB;
		_0024LB = _1._0024LB;
		_0024mB = _1._0024mB;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024LB = AgentMeta._0024UB<P1>(_1[0]);
		_0024mB = AgentMeta._0024UB<P2>(_1[1]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024lB(agent, ((CInstanceMember<P1>)_0024LB)._0024Tyc(_1), ((CInstanceMember<P2>)_0024mB)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024LB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024mB)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1);

	private FunctionPointer _0024MB;

	private IInstanceMember _0024nB;

	private IInstanceMember _0024NB;

	private IInstanceMember _0024oB;

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024MB = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3> _1)
		: base(_1)
	{
		_0024MB = _1._0024MB;
		_0024nB = _1._0024nB;
		_0024NB = _1._0024NB;
		_0024oB = _1._0024oB;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024nB = AgentMeta._0024UB<P1>(_1[0]);
		_0024NB = AgentMeta._0024UB<P2>(_1[1]);
		_0024oB = AgentMeta._0024UB<P3>(_1[2]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024MB(agent, ((CInstanceMember<P1>)_0024nB)._0024Tyc(_1), ((CInstanceMember<P2>)_0024NB)._0024Tyc(_1), ((CInstanceMember<P3>)_0024oB)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024nB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024NB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024oB)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1);

	private FunctionPointer _0024OB;

	private IInstanceMember _0024pB;

	private IInstanceMember _0024PB;

	private IInstanceMember _0024qB;

	private IInstanceMember _0024QB;

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024OB = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4> _1)
		: base(_1)
	{
		_0024OB = _1._0024OB;
		_0024pB = _1._0024pB;
		_0024PB = _1._0024PB;
		_0024qB = _1._0024qB;
		_0024QB = _1._0024QB;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024pB = AgentMeta._0024UB<P1>(_1[0]);
		_0024PB = AgentMeta._0024UB<P2>(_1[1]);
		_0024qB = AgentMeta._0024UB<P3>(_1[2]);
		_0024QB = AgentMeta._0024UB<P4>(_1[3]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024OB(agent, ((CInstanceMember<P1>)_0024pB)._0024Tyc(_1), ((CInstanceMember<P2>)_0024PB)._0024Tyc(_1), ((CInstanceMember<P3>)_0024qB)._0024Tyc(_1), ((CInstanceMember<P4>)_0024QB)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024pB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024PB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024qB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024QB)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1);

	private FunctionPointer _0024rB;

	private IInstanceMember _0024RB;

	private IInstanceMember _0024sB;

	private IInstanceMember _0024SB;

	private IInstanceMember _0024tB;

	private IInstanceMember _0024TB;

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024rB = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5> _1)
		: base(_1)
	{
		_0024rB = _1._0024rB;
		_0024RB = _1._0024RB;
		_0024sB = _1._0024sB;
		_0024SB = _1._0024SB;
		_0024tB = _1._0024tB;
		_0024TB = _1._0024TB;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024RB = AgentMeta._0024UB<P1>(_1[0]);
		_0024sB = AgentMeta._0024UB<P2>(_1[1]);
		_0024SB = AgentMeta._0024UB<P3>(_1[2]);
		_0024tB = AgentMeta._0024UB<P4>(_1[3]);
		_0024TB = AgentMeta._0024UB<P5>(_1[4]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024rB(agent, ((CInstanceMember<P1>)_0024RB)._0024Tyc(_1), ((CInstanceMember<P2>)_0024sB)._0024Tyc(_1), ((CInstanceMember<P3>)_0024SB)._0024Tyc(_1), ((CInstanceMember<P4>)_0024tB)._0024Tyc(_1), ((CInstanceMember<P5>)_0024TB)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024RB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024sB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024SB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024tB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024TB)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1);

	private FunctionPointer _0024uB;

	private IInstanceMember _0024UB;

	private IInstanceMember _0024vB;

	private IInstanceMember _0024VB;

	private IInstanceMember _0024wB;

	private IInstanceMember _0024WB;

	private IInstanceMember _0024xB;

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024uB = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6> _1)
		: base(_1)
	{
		_0024uB = _1._0024uB;
		_0024UB = _1._0024UB;
		_0024vB = _1._0024vB;
		_0024VB = _1._0024VB;
		_0024wB = _1._0024wB;
		_0024WB = _1._0024WB;
		_0024xB = _1._0024xB;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024UB = AgentMeta._0024UB<P1>(_1[0]);
		_0024vB = AgentMeta._0024UB<P2>(_1[1]);
		_0024VB = AgentMeta._0024UB<P3>(_1[2]);
		_0024wB = AgentMeta._0024UB<P4>(_1[3]);
		_0024WB = AgentMeta._0024UB<P5>(_1[4]);
		_0024xB = AgentMeta._0024UB<P6>(_1[5]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024uB(agent, ((CInstanceMember<P1>)_0024UB)._0024Tyc(_1), ((CInstanceMember<P2>)_0024vB)._0024Tyc(_1), ((CInstanceMember<P3>)_0024VB)._0024Tyc(_1), ((CInstanceMember<P4>)_0024wB)._0024Tyc(_1), ((CInstanceMember<P5>)_0024WB)._0024Tyc(_1), ((CInstanceMember<P6>)_0024xB)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024UB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024vB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024VB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024wB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024WB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024xB)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1);

	private FunctionPointer _0024XB;

	private IInstanceMember _0024yB;

	private IInstanceMember _0024YB;

	private IInstanceMember _0024zB;

	private IInstanceMember _0024ZB;

	private IInstanceMember _0024ac;

	private IInstanceMember _0024Ac;

	private IInstanceMember _0024bc;

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024XB = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7> _1)
		: base(_1)
	{
		_0024XB = _1._0024XB;
		_0024yB = _1._0024yB;
		_0024YB = _1._0024YB;
		_0024zB = _1._0024zB;
		_0024ZB = _1._0024ZB;
		_0024ac = _1._0024ac;
		_0024Ac = _1._0024Ac;
		_0024bc = _1._0024bc;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024yB = AgentMeta._0024UB<P1>(_1[0]);
		_0024YB = AgentMeta._0024UB<P2>(_1[1]);
		_0024zB = AgentMeta._0024UB<P3>(_1[2]);
		_0024ZB = AgentMeta._0024UB<P4>(_1[3]);
		_0024ac = AgentMeta._0024UB<P5>(_1[4]);
		_0024Ac = AgentMeta._0024UB<P6>(_1[5]);
		_0024bc = AgentMeta._0024UB<P7>(_1[6]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024XB(agent, ((CInstanceMember<P1>)_0024yB)._0024Tyc(_1), ((CInstanceMember<P2>)_0024YB)._0024Tyc(_1), ((CInstanceMember<P3>)_0024zB)._0024Tyc(_1), ((CInstanceMember<P4>)_0024ZB)._0024Tyc(_1), ((CInstanceMember<P5>)_0024ac)._0024Tyc(_1), ((CInstanceMember<P6>)_0024Ac)._0024Tyc(_1), ((CInstanceMember<P7>)_0024bc)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024yB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024YB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024zB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024ZB)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024ac)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024Ac)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024bc)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1);

	private FunctionPointer _0024Bc;

	private IInstanceMember _0024cc;

	private IInstanceMember _0024Cc;

	private IInstanceMember _0024dc;

	private IInstanceMember _0024Dc;

	private IInstanceMember _0024ec;

	private IInstanceMember _0024Ec;

	private IInstanceMember _0024fc;

	private IInstanceMember _0024Fc;

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024Bc = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8> _1)
		: base(_1)
	{
		_0024Bc = _1._0024Bc;
		_0024cc = _1._0024cc;
		_0024Cc = _1._0024Cc;
		_0024dc = _1._0024dc;
		_0024Dc = _1._0024Dc;
		_0024ec = _1._0024ec;
		_0024Ec = _1._0024Ec;
		_0024fc = _1._0024fc;
		_0024Fc = _1._0024Fc;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024cc = AgentMeta._0024UB<P1>(_1[0]);
		_0024Cc = AgentMeta._0024UB<P2>(_1[1]);
		_0024dc = AgentMeta._0024UB<P3>(_1[2]);
		_0024Dc = AgentMeta._0024UB<P4>(_1[3]);
		_0024ec = AgentMeta._0024UB<P5>(_1[4]);
		_0024Ec = AgentMeta._0024UB<P6>(_1[5]);
		_0024fc = AgentMeta._0024UB<P7>(_1[6]);
		_0024Fc = AgentMeta._0024UB<P8>(_1[7]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024Bc(agent, ((CInstanceMember<P1>)_0024cc)._0024Tyc(_1), ((CInstanceMember<P2>)_0024Cc)._0024Tyc(_1), ((CInstanceMember<P3>)_0024dc)._0024Tyc(_1), ((CInstanceMember<P4>)_0024Dc)._0024Tyc(_1), ((CInstanceMember<P5>)_0024ec)._0024Tyc(_1), ((CInstanceMember<P6>)_0024Ec)._0024Tyc(_1), ((CInstanceMember<P7>)_0024fc)._0024Tyc(_1), ((CInstanceMember<P8>)_0024Fc)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024cc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024Cc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024dc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024Dc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024ec)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024Ec)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024fc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024Fc)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1);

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

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024gc = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9> _1)
		: base(_1)
	{
		_0024gc = _1._0024gc;
		_0024Gc = _1._0024Gc;
		_0024hc = _1._0024hc;
		_0024Hc = _1._0024Hc;
		_0024ic = _1._0024ic;
		_0024Ic = _1._0024Ic;
		_0024jc = _1._0024jc;
		_0024Jc = _1._0024Jc;
		_0024kc = _1._0024kc;
		_0024Kc = _1._0024Kc;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024Gc = AgentMeta._0024UB<P1>(_1[0]);
		_0024hc = AgentMeta._0024UB<P2>(_1[1]);
		_0024Hc = AgentMeta._0024UB<P3>(_1[2]);
		_0024ic = AgentMeta._0024UB<P4>(_1[3]);
		_0024Ic = AgentMeta._0024UB<P5>(_1[4]);
		_0024jc = AgentMeta._0024UB<P6>(_1[5]);
		_0024Jc = AgentMeta._0024UB<P7>(_1[6]);
		_0024kc = AgentMeta._0024UB<P8>(_1[7]);
		_0024Kc = AgentMeta._0024UB<P9>(_1[8]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024gc(agent, ((CInstanceMember<P1>)_0024Gc)._0024Tyc(_1), ((CInstanceMember<P2>)_0024hc)._0024Tyc(_1), ((CInstanceMember<P3>)_0024Hc)._0024Tyc(_1), ((CInstanceMember<P4>)_0024ic)._0024Tyc(_1), ((CInstanceMember<P5>)_0024Ic)._0024Tyc(_1), ((CInstanceMember<P6>)_0024jc)._0024Tyc(_1), ((CInstanceMember<P7>)_0024Jc)._0024Tyc(_1), ((CInstanceMember<P8>)_0024kc)._0024Tyc(_1), ((CInstanceMember<P9>)_0024Kc)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024Gc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024hc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024Hc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024ic)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024Ic)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024jc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024Jc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024kc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024Kc)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1, P10 _1);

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

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024lc = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> _1)
		: base(_1)
	{
		_0024lc = _1._0024lc;
		_0024Lc = _1._0024Lc;
		_0024mc = _1._0024mc;
		_0024Mc = _1._0024Mc;
		_0024nc = _1._0024nc;
		_0024Nc = _1._0024Nc;
		_0024oc = _1._0024oc;
		_0024Oc = _1._0024Oc;
		_0024pc = _1._0024pc;
		_0024Pc = _1._0024Pc;
		_0024qc = _1._0024qc;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024Lc = AgentMeta._0024UB<P1>(_1[0]);
		_0024mc = AgentMeta._0024UB<P2>(_1[1]);
		_0024Mc = AgentMeta._0024UB<P3>(_1[2]);
		_0024nc = AgentMeta._0024UB<P4>(_1[3]);
		_0024Nc = AgentMeta._0024UB<P5>(_1[4]);
		_0024oc = AgentMeta._0024UB<P6>(_1[5]);
		_0024Oc = AgentMeta._0024UB<P7>(_1[6]);
		_0024pc = AgentMeta._0024UB<P8>(_1[7]);
		_0024Pc = AgentMeta._0024UB<P9>(_1[8]);
		_0024qc = AgentMeta._0024UB<P10>(_1[9]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024lc(agent, ((CInstanceMember<P1>)_0024Lc)._0024Tyc(_1), ((CInstanceMember<P2>)_0024mc)._0024Tyc(_1), ((CInstanceMember<P3>)_0024Mc)._0024Tyc(_1), ((CInstanceMember<P4>)_0024nc)._0024Tyc(_1), ((CInstanceMember<P5>)_0024Nc)._0024Tyc(_1), ((CInstanceMember<P6>)_0024oc)._0024Tyc(_1), ((CInstanceMember<P7>)_0024Oc)._0024Tyc(_1), ((CInstanceMember<P8>)_0024pc)._0024Tyc(_1), ((CInstanceMember<P9>)_0024Pc)._0024Tyc(_1), ((CInstanceMember<P10>)_0024qc)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024Lc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024mc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024Mc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024nc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024Nc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024oc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024Oc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024pc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024Pc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		_1._0024ZD(text, ((CInstanceMember<P10>)_0024qc)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1, P10 _1, P11 _1);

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

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024Qc = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11> _1)
		: base(_1)
	{
		_0024Qc = _1._0024Qc;
		_0024rc = _1._0024rc;
		_0024Rc = _1._0024Rc;
		_0024sc = _1._0024sc;
		_0024Sc = _1._0024Sc;
		_0024tc = _1._0024tc;
		_0024Tc = _1._0024Tc;
		_0024uc = _1._0024uc;
		_0024Uc = _1._0024Uc;
		_0024vc = _1._0024vc;
		_0024Vc = _1._0024Vc;
		_0024wc = _1._0024wc;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024rc = AgentMeta._0024UB<P1>(_1[0]);
		_0024Rc = AgentMeta._0024UB<P2>(_1[1]);
		_0024sc = AgentMeta._0024UB<P3>(_1[2]);
		_0024Sc = AgentMeta._0024UB<P4>(_1[3]);
		_0024tc = AgentMeta._0024UB<P5>(_1[4]);
		_0024Tc = AgentMeta._0024UB<P6>(_1[5]);
		_0024uc = AgentMeta._0024UB<P7>(_1[6]);
		_0024Uc = AgentMeta._0024UB<P8>(_1[7]);
		_0024vc = AgentMeta._0024UB<P9>(_1[8]);
		_0024Vc = AgentMeta._0024UB<P10>(_1[9]);
		_0024wc = AgentMeta._0024UB<P11>(_1[10]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024Qc(agent, ((CInstanceMember<P1>)_0024rc)._0024Tyc(_1), ((CInstanceMember<P2>)_0024Rc)._0024Tyc(_1), ((CInstanceMember<P3>)_0024sc)._0024Tyc(_1), ((CInstanceMember<P4>)_0024Sc)._0024Tyc(_1), ((CInstanceMember<P5>)_0024tc)._0024Tyc(_1), ((CInstanceMember<P6>)_0024Tc)._0024Tyc(_1), ((CInstanceMember<P7>)_0024uc)._0024Tyc(_1), ((CInstanceMember<P8>)_0024Uc)._0024Tyc(_1), ((CInstanceMember<P9>)_0024vc)._0024Tyc(_1), ((CInstanceMember<P10>)_0024Vc)._0024Tyc(_1), ((CInstanceMember<P11>)_0024wc)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024rc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024Rc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024sc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024Sc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024tc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024Tc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024uc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024Uc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024vc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		_1._0024ZD(text, ((CInstanceMember<P10>)_0024Vc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		_1._0024ZD(text, ((CInstanceMember<P11>)_0024wc)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1, P10 _1, P11 _1, P12 _1);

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

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024Wc = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12> _1)
		: base(_1)
	{
		_0024Wc = _1._0024Wc;
		_0024xc = _1._0024xc;
		_0024Xc = _1._0024Xc;
		_0024yc = _1._0024yc;
		_0024Yc = _1._0024Yc;
		_0024zc = _1._0024zc;
		_0024Zc = _1._0024Zc;
		_0024aC = _1._0024aC;
		_0024AC = _1._0024AC;
		_0024bC = _1._0024bC;
		_0024BC = _1._0024BC;
		_0024cC = _1._0024cC;
		_0024CC = _1._0024CC;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024xc = AgentMeta._0024UB<P1>(_1[0]);
		_0024Xc = AgentMeta._0024UB<P2>(_1[1]);
		_0024yc = AgentMeta._0024UB<P3>(_1[2]);
		_0024Yc = AgentMeta._0024UB<P4>(_1[3]);
		_0024zc = AgentMeta._0024UB<P5>(_1[4]);
		_0024Zc = AgentMeta._0024UB<P6>(_1[5]);
		_0024aC = AgentMeta._0024UB<P7>(_1[6]);
		_0024AC = AgentMeta._0024UB<P8>(_1[7]);
		_0024bC = AgentMeta._0024UB<P9>(_1[8]);
		_0024BC = AgentMeta._0024UB<P10>(_1[9]);
		_0024cC = AgentMeta._0024UB<P11>(_1[10]);
		_0024CC = AgentMeta._0024UB<P12>(_1[11]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024Wc(agent, ((CInstanceMember<P1>)_0024xc)._0024Tyc(_1), ((CInstanceMember<P2>)_0024Xc)._0024Tyc(_1), ((CInstanceMember<P3>)_0024yc)._0024Tyc(_1), ((CInstanceMember<P4>)_0024Yc)._0024Tyc(_1), ((CInstanceMember<P5>)_0024zc)._0024Tyc(_1), ((CInstanceMember<P6>)_0024Zc)._0024Tyc(_1), ((CInstanceMember<P7>)_0024aC)._0024Tyc(_1), ((CInstanceMember<P8>)_0024AC)._0024Tyc(_1), ((CInstanceMember<P9>)_0024bC)._0024Tyc(_1), ((CInstanceMember<P10>)_0024BC)._0024Tyc(_1), ((CInstanceMember<P11>)_0024cC)._0024Tyc(_1), ((CInstanceMember<P12>)_0024CC)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024xc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024Xc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024yc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024Yc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024zc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024Zc)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024aC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024AC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024bC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		_1._0024ZD(text, ((CInstanceMember<P10>)_0024BC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		_1._0024ZD(text, ((CInstanceMember<P11>)_0024cC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		_1._0024ZD(text, ((CInstanceMember<P12>)_0024CC)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1, P10 _1, P11 _1, P12 _1, P13 _1);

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

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024dC = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13> _1)
		: base(_1)
	{
		_0024dC = _1._0024dC;
		_0024DC = _1._0024DC;
		_0024eC = _1._0024eC;
		_0024EC = _1._0024EC;
		_0024fC = _1._0024fC;
		_0024FC = _1._0024FC;
		_0024gC = _1._0024gC;
		_0024GC = _1._0024GC;
		_0024hC = _1._0024hC;
		_0024HC = _1._0024HC;
		_0024iC = _1._0024iC;
		_0024IC = _1._0024IC;
		_0024jC = _1._0024jC;
		_0024JC = _1._0024JC;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024DC = AgentMeta._0024UB<P1>(_1[0]);
		_0024eC = AgentMeta._0024UB<P2>(_1[1]);
		_0024EC = AgentMeta._0024UB<P3>(_1[2]);
		_0024fC = AgentMeta._0024UB<P4>(_1[3]);
		_0024FC = AgentMeta._0024UB<P5>(_1[4]);
		_0024gC = AgentMeta._0024UB<P6>(_1[5]);
		_0024GC = AgentMeta._0024UB<P7>(_1[6]);
		_0024hC = AgentMeta._0024UB<P8>(_1[7]);
		_0024HC = AgentMeta._0024UB<P9>(_1[8]);
		_0024iC = AgentMeta._0024UB<P10>(_1[9]);
		_0024IC = AgentMeta._0024UB<P11>(_1[10]);
		_0024jC = AgentMeta._0024UB<P12>(_1[11]);
		_0024JC = AgentMeta._0024UB<P13>(_1[12]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024dC(agent, ((CInstanceMember<P1>)_0024DC)._0024Tyc(_1), ((CInstanceMember<P2>)_0024eC)._0024Tyc(_1), ((CInstanceMember<P3>)_0024EC)._0024Tyc(_1), ((CInstanceMember<P4>)_0024fC)._0024Tyc(_1), ((CInstanceMember<P5>)_0024FC)._0024Tyc(_1), ((CInstanceMember<P6>)_0024gC)._0024Tyc(_1), ((CInstanceMember<P7>)_0024GC)._0024Tyc(_1), ((CInstanceMember<P8>)_0024hC)._0024Tyc(_1), ((CInstanceMember<P9>)_0024HC)._0024Tyc(_1), ((CInstanceMember<P10>)_0024iC)._0024Tyc(_1), ((CInstanceMember<P11>)_0024IC)._0024Tyc(_1), ((CInstanceMember<P12>)_0024jC)._0024Tyc(_1), ((CInstanceMember<P13>)_0024JC)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024DC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024eC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024EC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024fC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024FC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024gC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024GC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024hC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024HC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		_1._0024ZD(text, ((CInstanceMember<P10>)_0024iC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		_1._0024ZD(text, ((CInstanceMember<P11>)_0024IC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		_1._0024ZD(text, ((CInstanceMember<P12>)_0024jC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 12);
		_1._0024ZD(text, ((CInstanceMember<P13>)_0024JC)._0024Tyc(_1));
	}
}
public class CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14> : CAgentMethodVoidBase
{
	public delegate void FunctionPointer(Agent _1, P1 _1, P2 _1, P3 _1, P4 _1, P5 _1, P6 _1, P7 _1, P8 _1, P9 _1, P10 _1, P11 _1, P12 _1, P13 _1, P14 _1);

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

	public CAgentMethodVoid(FunctionPointer _1)
	{
		_0024kC = _1;
	}

	public CAgentMethodVoid(CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14> _1)
		: base(_1)
	{
		_0024kC = _1._0024kC;
		_0024KC = _1._0024KC;
		_0024lC = _1._0024lC;
		_0024LC = _1._0024LC;
		_0024mC = _1._0024mC;
		_0024MC = _1._0024MC;
		_0024nC = _1._0024nC;
		_0024NC = _1._0024NC;
		_0024oC = _1._0024oC;
		_0024OC = _1._0024OC;
		_0024pC = _1._0024pC;
		_0024PC = _1._0024PC;
		_0024qC = _1._0024qC;
		_0024QC = _1._0024QC;
		_0024rC = _1._0024rC;
	}

	public override IMethod _0024Hyc()
	{
		return new CAgentMethodVoid<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14>(this);
	}

	public override void _0024iyc(string _1, string[] _1)
	{
		_instance = _1;
		_0024KC = AgentMeta._0024UB<P1>(_1[0]);
		_0024lC = AgentMeta._0024UB<P2>(_1[1]);
		_0024LC = AgentMeta._0024UB<P3>(_1[2]);
		_0024mC = AgentMeta._0024UB<P4>(_1[3]);
		_0024MC = AgentMeta._0024UB<P5>(_1[4]);
		_0024nC = AgentMeta._0024UB<P6>(_1[5]);
		_0024NC = AgentMeta._0024UB<P7>(_1[6]);
		_0024oC = AgentMeta._0024UB<P8>(_1[7]);
		_0024OC = AgentMeta._0024UB<P9>(_1[8]);
		_0024pC = AgentMeta._0024UB<P10>(_1[9]);
		_0024PC = AgentMeta._0024UB<P11>(_1[10]);
		_0024qC = AgentMeta._0024UB<P12>(_1[11]);
		_0024QC = AgentMeta._0024UB<P13>(_1[12]);
		_0024rC = AgentMeta._0024UB<P14>(_1[13]);
	}

	public override void _0024Iyc(Agent _1)
	{
		Agent agent = Utils._0024eC(_1, _instance);
		_0024kC(agent, ((CInstanceMember<P1>)_0024KC)._0024Tyc(_1), ((CInstanceMember<P2>)_0024lC)._0024Tyc(_1), ((CInstanceMember<P3>)_0024LC)._0024Tyc(_1), ((CInstanceMember<P4>)_0024mC)._0024Tyc(_1), ((CInstanceMember<P5>)_0024MC)._0024Tyc(_1), ((CInstanceMember<P6>)_0024nC)._0024Tyc(_1), ((CInstanceMember<P7>)_0024NC)._0024Tyc(_1), ((CInstanceMember<P8>)_0024oC)._0024Tyc(_1), ((CInstanceMember<P9>)_0024OC)._0024Tyc(_1), ((CInstanceMember<P10>)_0024pC)._0024Tyc(_1), ((CInstanceMember<P11>)_0024PC)._0024Tyc(_1), ((CInstanceMember<P12>)_0024qC)._0024Tyc(_1), ((CInstanceMember<P13>)_0024QC)._0024Tyc(_1), ((CInstanceMember<P14>)_0024rC)._0024Tyc(_1));
	}

	public override void _0024BYc(Agent _1, BehaviorTreeTask _1)
	{
		string text = string.Format("{0}{1}", "_$local_task_param_$_", 0);
		_1._0024ZD(text, ((CInstanceMember<P1>)_0024KC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 1);
		_1._0024ZD(text, ((CInstanceMember<P2>)_0024lC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 2);
		_1._0024ZD(text, ((CInstanceMember<P3>)_0024LC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 3);
		_1._0024ZD(text, ((CInstanceMember<P4>)_0024mC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 4);
		_1._0024ZD(text, ((CInstanceMember<P5>)_0024MC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 5);
		_1._0024ZD(text, ((CInstanceMember<P6>)_0024nC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 6);
		_1._0024ZD(text, ((CInstanceMember<P7>)_0024NC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 7);
		_1._0024ZD(text, ((CInstanceMember<P8>)_0024oC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 8);
		_1._0024ZD(text, ((CInstanceMember<P9>)_0024OC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 9);
		_1._0024ZD(text, ((CInstanceMember<P10>)_0024pC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 10);
		_1._0024ZD(text, ((CInstanceMember<P11>)_0024PC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 11);
		_1._0024ZD(text, ((CInstanceMember<P12>)_0024qC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 12);
		_1._0024ZD(text, ((CInstanceMember<P13>)_0024QC)._0024Tyc(_1));
		text = string.Format("{0}{1}", "_$local_task_param_$_", 13);
		_1._0024ZD(text, ((CInstanceMember<P14>)_0024rC)._0024Tyc(_1));
	}
}
