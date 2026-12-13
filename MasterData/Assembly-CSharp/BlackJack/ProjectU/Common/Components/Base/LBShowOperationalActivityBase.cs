namespace BlackJack.ProjectU.Common.Components.Base;

public class LBShowOperationalActivityBase : LBOperationalActivityBase, ILBShowOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly ShowOperationalActivityInfo _0024elb;

	public LBShowOperationalActivityBase(ShowOperationalActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024elb = _1;
	}
}
