namespace BlackJack.ProjectU.Common.Components.Base;

public class LBShareOperationalActivityBase : LBOperationalActivityBase, ILBShareOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly ShareOperationalActivityInfo _0024eNb;

	public LBShareOperationalActivityBase(ShareOperationalActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024eNb = _1;
	}

	public bool _0024ZIe()
	{
		return _0024eNb.IsAlreadyShared;
	}
}
