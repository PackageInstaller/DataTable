namespace BlackJack.ProjectU.Common.Components.Base;

public class LBBackFlowOperationalActivityBase : LBOperationalActivityBase, ILBBackFlowOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly BackFlowOperationalActivityInfo _0024ANb;

	public LBBackFlowOperationalActivityBase(BackFlowOperationalActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024ANb = _1;
	}

	public BackFlowActivityInfo _0024fIe()
	{
		return _0024ANb.BackFlowInfo;
	}

	public override void _0024YIe()
	{
		m_env._0024dke(this);
	}
}
