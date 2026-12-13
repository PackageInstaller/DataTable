using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompBasic : FaBaoActorCompBase, IFaBaoActorCompBasic, ICommonActorComp, IFaBaoActorBasic
{
	private readonly IFaBaoActorBasicDataContainer _0024kXA;

	private ICommonActorCompFaBao _0024KXA;

	public FaBaoActorCompBasic(IFaBaoActorCompOwner _1, IFaBaoActorBasicDataContainer _1)
		: base(_1)
	{
		_0024kXA = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024KXA = m_owner._0024tAC();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		return true;
	}

	public ConfigDataFaBaoInfo _0024AKd()
	{
		return _0024KXA._0024QjC();
	}

	public bool _0024bKd()
	{
		if (_0024kXA._0024iNC())
		{
			return false;
		}
		if (_0024KXA._0024VjC() == 0)
		{
			_0024vrb();
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _0024kXA._0024hNC();
		if (configDataFaBaoInfo.UnlockNeedItems.Count > 0 || configDataFaBaoInfo.UnlockCondInfoList.Count > 0)
		{
			return false;
		}
		return _0024BKd();
	}

	protected void _0024vrb()
	{
		if (_0024kXA._0024qKd())
		{
			_0024KXA._0024rjC();
		}
	}

	public bool _0024BKd()
	{
		if (!_0024kXA._0024QKd())
		{
			return false;
		}
		return true;
	}

	public int _0024cKd()
	{
		return _0024kXA._0024rKd();
	}

	public int _0024CKd(int _1)
	{
		return _0024kXA._0024RKd(_1);
	}

	public int _0024dKd(int _1)
	{
		return _0024kXA._0024sKd(_1);
	}
}
