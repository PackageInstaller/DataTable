namespace BlackJack.ProjectU.Common.Components.Base;

public class LBBackFlowOperationalActivityBase : LBOperationalActivityBase, ILBBackFlowOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly BackFlowOperationalActivityInfo _0024yNb;

	public LBBackFlowOperationalActivityBase(BackFlowOperationalActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024yNb = p1;
	}

	public BackFlowActivityInfo _0024uJe()
	{
		return _0024yNb.BackFlowInfo;
	}

	public override void _0024Nke()
	{
		m_env._0024sle(this);
	}
}
