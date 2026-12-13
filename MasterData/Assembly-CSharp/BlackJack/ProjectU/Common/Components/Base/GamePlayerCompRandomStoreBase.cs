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
		m_dcBase = _0024kPB()._0024bLd();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			m_dcBase.ResetManualRefreshCountOfAllRandomStores();
		};
		return true;
	}

	public abstract bool _0024aUd(int _1, out RandomStore _1, out int _1);

	public bool _0024CSD(RandomStore _1, out int _1)
	{
		if (!m_compBasicCtxBase._0024reD(_1._0024pkb(), _1._0024Pkb()))
		{
			_1 = 2008;
			return false;
		}
		if (_1.ManualRefreshNums >= _0024DSD())
		{
			_1 = 5004;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024dSD(RandomStoreItem _1, out int _1)
	{
		if (_1.Bought)
		{
			_1 = 5003;
			return false;
		}
		if (!m_compBasicCtxBase._0024reD(_1._0024Tkb(), _1._0024ukb()))
		{
			_1 = 5002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024DSD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RandomStoreManualRefreshNumMax);
	}

	public void _0024Lee()
	{
		m_dcBase.ResetManualRefreshCountOfAllRandomStores();
	}

	private void _0024yBc()
	{
		m_dcBase.ResetManualRefreshCountOfAllRandomStores();
	}
}
