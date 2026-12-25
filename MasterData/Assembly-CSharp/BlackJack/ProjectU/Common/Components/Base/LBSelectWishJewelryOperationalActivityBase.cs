namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSelectWishJewelryOperationalActivityBase : LBOperationalActivityBase, ILBSelectWishJewelryOperationalActivityBase, ILBOperationalActivityBase
{
	protected readonly SelectWishJewelryActivityInfo m_readOnly;

	public LBSelectWishJewelryOperationalActivityBase(SelectWishJewelryActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		m_readOnly = p1;
	}

	public int _0024Wke()
	{
		return m_readOnly.UsedExtSelectTime;
	}

	public void _0024xke(int p1)
	{
		m_env._0024ale(this, p1);
	}

	public bool _0024Xke()
	{
		return m_readOnly.GiftItemsClaimed;
	}

	public void _0024yke()
	{
		m_env._0024Ale(this);
	}
}
