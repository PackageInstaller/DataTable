namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSelectWishJewelryOperationalActivityBase : LBOperationalActivityBase, ILBSelectWishJewelryOperationalActivityBase, ILBOperationalActivityBase
{
	protected readonly SelectWishJewelryActivityInfo m_readOnly;

	public LBSelectWishJewelryOperationalActivityBase(SelectWishJewelryActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		m_readOnly = _1;
	}

	public int _0024Hje()
	{
		return m_readOnly.UsedExtSelectTime;
	}

	public void _0024ije(int _1)
	{
		m_env._0024lJe(this, _1);
	}

	public bool _0024Ije()
	{
		return m_readOnly.GiftItemsClaimed;
	}

	public void _0024jje()
	{
		m_env._0024LJe(this);
	}
}
