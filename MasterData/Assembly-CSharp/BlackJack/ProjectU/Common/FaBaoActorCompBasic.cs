using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompBasic : FaBaoActorCompBase, IFaBaoActorCompBasic, ICommonActorComp, IFaBaoActorBasic
{
	private readonly IFaBaoActorBasicDataContainer _0024bZA;

	private ICommonActorCompFaBao _0024BZA;

	public FaBaoActorCompBasic(IFaBaoActorCompOwner _1, IFaBaoActorBasicDataContainer _1)
		: base(_1)
	{
		_0024bZA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024BZA = m_owner._0024pfC();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		return true;
	}

	public ConfigDataFaBaoInfo _0024Dpd()
	{
		return _0024BZA._0024nNC();
	}

	public bool _0024epd()
	{
		if (_0024bZA._0024fsC())
		{
			return false;
		}
		if (_0024BZA._0024sNC() == 0)
		{
			_0024yrb();
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _0024bZA._0024esC();
		if (configDataFaBaoInfo.UnlockNeedItems.Count > 0 || configDataFaBaoInfo.UnlockCondInfoList.Count > 0)
		{
			return false;
		}
		return _0024Epd();
	}

	protected void _0024yrb()
	{
		if (_0024bZA._0024tpd())
		{
			_0024BZA._0024NNC();
		}
	}

	public bool _0024Epd()
	{
		if (!_0024bZA._0024Tpd())
		{
			return false;
		}
		return true;
	}

	public int _0024fpd()
	{
		return _0024bZA._0024upd();
	}

	public int _0024Fpd(int _1)
	{
		return _0024bZA._0024Upd(_1);
	}

	public int _0024gpd(int _1)
	{
		return _0024bZA._0024vpd(_1);
	}
}
