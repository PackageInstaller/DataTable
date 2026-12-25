namespace BlackJack.ProjectU.Common.Components.Base;

public class AbyssReappearDataContainerBase : IAbyssReappearDataContainerBase
{
	private AbyssReappearDataSectionBase _0024xRb;

	public virtual void _0024ufD(AbyssReappearDataSectionBase p1)
	{
		_0024xRb = p1;
	}

	public AbyssReappearLevelInfo _0024ySe(int p1)
	{
		return _0024xRb._0024gvc(p1);
	}

	public void _0024YSe(int p1)
	{
		_0024xRb._0024Gvc(p1);
		_0024xRb._0024wHd();
	}

	public int _0024zSe(int p1)
	{
		return _0024xRb._0024gvc(p1)?.TopDamage ?? 0;
	}

	public void _0024ZSe(int p1, int p2)
	{
		_0024xRb._0024hvc(p1, p2);
		_0024xRb._0024wHd();
	}

	public int _0024ate(int p1)
	{
		return _0024xRb._0024gvc(p1)?.RewardRelatedValue ?? 0;
	}

	public void _0024Ate(int p1, int p2)
	{
		_0024xRb._0024Hvc(p1, p2);
		_0024xRb._0024wHd();
	}

	public int _0024bte(int p1)
	{
		return _0024xRb._0024gvc(p1)?.ClaimedTopRewardIndex ?? (-1);
	}

	public void _0024Bte(int p1, int p2)
	{
		_0024xRb._0024ivc(p1, p2);
		_0024xRb._0024wHd();
	}
}
