using BlackJack.ConfigData;
using ProjectU.LogicComp.DC.Base;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRandomStoreBase : GamePlayerCompBase, IGamePlayerCompRandomStoreBase, IGamePlayerComp, IGamePlayerRandomStoreBase
{
	protected IRandomStoresDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected GamePlayerCompRandomStoreBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024grd();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			m_dcBase.ResetManualRefreshCountOfAllRandomStores();
		};
		return true;
	}

	public abstract bool _0024maD(int p1, out RandomStore p2, out int p3);

	public bool _0024wYD(RandomStore p1, out int p2)
	{
		if (!m_compBasicCtxBase._0024RkD(p1._0024YKb(), p1._0024zKb()))
		{
			p2 = 2008;
			return false;
		}
		if (p1.ManualRefreshNums >= _0024xYD())
		{
			p2 = 5004;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024WYD(RandomStoreItem p1, out int p2)
	{
		if (p1.Bought)
		{
			p2 = 5003;
			return false;
		}
		if (!m_compBasicCtxBase._0024RkD(p1._0024dlb(), p1._0024Dlb()))
		{
			p2 = 5002;
			return false;
		}
		p2 = 0;
		return true;
	}

	public int _0024xYD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RandomStoreManualRefreshNumMax);
	}

	public void _0024MLe()
	{
		m_dcBase.ResetManualRefreshCountOfAllRandomStores();
	}

	private void _0024Lfc()
	{
		m_dcBase.ResetManualRefreshCountOfAllRandomStores();
	}
}
