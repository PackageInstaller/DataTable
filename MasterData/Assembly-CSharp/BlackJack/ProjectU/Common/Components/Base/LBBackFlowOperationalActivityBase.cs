namespace BlackJack.ProjectU.Common.Components.Base;

public class LBBackFlowOperationalActivityBase : LBOperationalActivityBase, ILBBackFlowOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly BackFlowOperationalActivityInfo _0024alb;

	public LBBackFlowOperationalActivityBase(BackFlowOperationalActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024alb = _1;
	}

	public BackFlowActivityInfo _0024tce()
	{
		return _0024alb.BackFlowInfo;
	}

	public override void _0024MCe()
	{
		m_env._0024rDe(this);
	}
}
