namespace BlackJack.ProjectU.Common.Components.Base;

public class LBShareOperationalActivityBase : LBOperationalActivityBase, ILBShareOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly ShareOperationalActivityInfo _0024Dlb;

	public LBShareOperationalActivityBase(ShareOperationalActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024Dlb = _1;
	}

	public bool _0024NCe()
	{
		return _0024Dlb.IsAlreadyShared;
	}
}
