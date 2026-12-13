namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSelectWishJewelryOperationalActivityBase : LBOperationalActivityBase, ILBSelectWishJewelryOperationalActivityBase, ILBOperationalActivityBase
{
	protected readonly SelectWishJewelryActivityInfo m_readOnly;

	public LBSelectWishJewelryOperationalActivityBase(SelectWishJewelryActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		m_readOnly = _1;
	}

	public int _0024VCe()
	{
		return m_readOnly.UsedExtSelectTime;
	}

	public void _0024wCe(int _1)
	{
		m_env._0024zde(this, _1);
	}

	public bool _0024WCe()
	{
		return m_readOnly.GiftItemsClaimed;
	}

	public void _0024xCe()
	{
		m_env._0024Zde(this);
	}
}
