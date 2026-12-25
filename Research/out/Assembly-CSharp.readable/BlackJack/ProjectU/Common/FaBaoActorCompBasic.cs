using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompBasic : FaBaoActorCompBase, IFaBaoActorCompBasic, ICommonActorComp, IFaBaoActorBasic
{
	private readonly IFaBaoActorBasicDataContainer _0024YZA;

	private ICommonActorCompFaBao _0024zZA;

	public FaBaoActorCompBasic(IFaBaoActorCompOwner p1, IFaBaoActorBasicDataContainer p2)
		: base(p1)
	{
		_0024YZA = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024zZA = m_owner._0024KgC();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		return true;
	}

	public ConfigDataFaBaoInfo _0024Fqd()
	{
		return _0024zZA._0024LOC();
	}

	public bool _0024gqd()
	{
		if (_0024YZA._0024DtC())
		{
			return false;
		}
		if (_0024zZA._0024QOC() == 0)
		{
			_0024Fsb();
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _0024YZA._0024CtC();
		if (configDataFaBaoInfo.UnlockNeedItems.Count > 0 || configDataFaBaoInfo.UnlockCondInfoList.Count > 0)
		{
			return false;
		}
		return _0024Gqd();
	}

	protected void _0024Fsb()
	{
		if (_0024YZA._0024vqd())
		{
			_0024zZA._0024mOC();
		}
	}

	public bool _0024Gqd()
	{
		if (!_0024YZA._0024Vqd())
		{
			return false;
		}
		return true;
	}

	public int _0024hqd()
	{
		return _0024YZA._0024wqd();
	}

	public int _0024Hqd(int p1)
	{
		return _0024YZA._0024Wqd(p1);
	}

	public int _0024iqd(int p1)
	{
		return _0024YZA._0024xqd(p1);
	}
}
