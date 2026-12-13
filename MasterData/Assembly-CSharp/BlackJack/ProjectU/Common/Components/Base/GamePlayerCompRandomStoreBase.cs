using BlackJack.ConfigData;
using ProjectU.LogicComp.DC.Base;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRandomStoreBase : GamePlayerCompBase, IGamePlayerCompRandomStoreBase, IGamePlayerComp, IGamePlayerRandomStoreBase
{
	protected IRandomStoresDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected GamePlayerCompRandomStoreBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "RandomStore";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024eqd();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			m_dcBase.ResetManualRefreshCountOfAllRandomStores();
		};
		return true;
	}

	public abstract bool _0024kzd(int _1, out RandomStore _1, out int _1);

	public bool _0024uXD(RandomStore _1, out int _1)
	{
		if (!m_compBasicCtxBase._0024PjD(_1._0024Skb(), _1._0024tkb()))
		{
			_1 = 2008;
			return false;
		}
		if (_1.ManualRefreshNums >= _0024vXD())
		{
			_1 = 5004;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024UXD(RandomStoreItem _1, out int _1)
	{
		if (_1.Bought)
		{
			_1 = 5003;
			return false;
		}
		if (!m_compBasicCtxBase._0024PjD(_1._0024xkb(), _1._0024Xkb()))
		{
			_1 = 5002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024vXD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RandomStoreManualRefreshNumMax);
	}

	public void _0024Xke()
	{
		m_dcBase.ResetManualRefreshCountOfAllRandomStores();
	}

	private void _0024Xec()
	{
		m_dcBase.ResetManualRefreshCountOfAllRandomStores();
	}
}
