namespace BlackJack.ProjectU.Common.Components.Base;

public class AbyssReappearDataContainerBase : IAbyssReappearDataContainerBase
{
	private AbyssReappearDataSectionBase _0024ARb;

	public virtual void _0024seD(AbyssReappearDataSectionBase _1)
	{
		_0024ARb = _1;
	}

	public AbyssReappearLevelInfo _0024jRe(int _1)
	{
		return _0024ARb._0024luc(_1);
	}

	public void _0024JRe(int _1)
	{
		_0024ARb._0024Luc(_1);
		_0024ARb._0024uGd();
	}

	public int _0024kRe(int _1)
	{
		return _0024ARb._0024luc(_1)?.TopDamage ?? 0;
	}

	public void _0024KRe(int _1, int _1)
	{
		_0024ARb._0024muc(_1, _1);
		_0024ARb._0024uGd();
	}

	public int _0024lRe(int _1)
	{
		return _0024ARb._0024luc(_1)?.RewardRelatedValue ?? 0;
	}

	public void _0024LRe(int _1, int _1)
	{
		_0024ARb._0024Muc(_1, _1);
		_0024ARb._0024uGd();
	}

	public int _0024mRe(int _1)
	{
		return _0024ARb._0024luc(_1)?.ClaimedTopRewardIndex ?? (-1);
	}

	public void _0024MRe(int _1, int _1)
	{
		_0024ARb._0024nuc(_1, _1);
		_0024ARb._0024uGd();
	}
}
