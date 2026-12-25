namespace BlackJack.ProjectU.Common.Components.Base;

public class LBShareOperationalActivityBase : LBOperationalActivityBase, ILBShareOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly ShareOperationalActivityInfo _0024Bob;

	public LBShareOperationalActivityBase(ShareOperationalActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024Bob = p1;
	}

	public bool _0024Oke()
	{
		return _0024Bob.IsAlreadyShared;
	}
}
