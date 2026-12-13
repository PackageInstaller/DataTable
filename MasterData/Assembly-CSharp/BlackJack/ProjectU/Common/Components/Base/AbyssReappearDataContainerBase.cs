namespace BlackJack.ProjectU.Common.Components.Base;

public class AbyssReappearDataContainerBase : IAbyssReappearDataContainerBase
{
	private AbyssReappearDataSectionBase _0024eOb;

	public virtual void _0024Uzd(AbyssReappearDataSectionBase _1)
	{
		_0024eOb = _1;
	}

	public AbyssReappearLevelInfo _0024ple(int _1)
	{
		return _0024eOb._0024qPc(_1);
	}

	public void _0024Ple(int _1)
	{
		_0024eOb._0024QPc(_1);
		_0024eOb._0024scd();
	}

	public int _0024qle(int _1)
	{
		return _0024eOb._0024qPc(_1)?.TopDamage ?? 0;
	}

	public void _0024Qle(int _1, int _1)
	{
		_0024eOb._0024rPc(_1, _1);
		_0024eOb._0024scd();
	}

	public int _0024rle(int _1)
	{
		return _0024eOb._0024qPc(_1)?.RewardRelatedValue ?? 0;
	}

	public void _0024Rle(int _1, int _1)
	{
		_0024eOb._0024RPc(_1, _1);
		_0024eOb._0024scd();
	}

	public int _0024sle(int _1)
	{
		return _0024eOb._0024qPc(_1)?.ClaimedTopRewardIndex ?? (-1);
	}

	public void _0024Sle(int _1, int _1)
	{
		_0024eOb._0024sPc(_1, _1);
		_0024eOb._0024scd();
	}
}
