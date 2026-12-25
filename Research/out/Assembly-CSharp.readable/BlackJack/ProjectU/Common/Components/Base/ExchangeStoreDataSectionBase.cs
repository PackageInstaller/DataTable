using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ExchangeStoreDataSectionBase : DataSection
{
	private readonly List<ExchangeStore> _0024ITb = new List<ExchangeStore>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_ExchangeStore;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024ITb.Clear();
	}

	protected IEnumerable<ExchangeStore> _0024UVc()
	{
		return _0024ITb;
	}

	protected void _0024vVc(ExchangeStore p1)
	{
		if (!_0024ITb.Contains(p1))
		{
			_0024ITb.Add(p1);
		}
	}

	public IEnumerable<ExchangeStore> _0024VVc()
	{
		return _0024ITb;
	}

	public ExchangeStore _0024wVc(int p1)
	{
		return _0024ITb.Find((ExchangeStore exchangeStore) => exchangeStore._0024Aib() == p1);
	}

	public void _0024WVc(int p1)
	{
		_0024ITb.Remove((ExchangeStore exchangeStore) => exchangeStore._0024Aib() == p1);
		_0024wHd();
	}

	public void _0024xVc(int p1)
	{
		if (_0024wVc(p1) == null)
		{
			ExchangeStore p2 = _0024yVc(p1);
			_0024vVc(p2);
			_0024wHd();
		}
	}

	public void _0024XVc(int p1, int p2, int p3)
	{
		ExchangeStore exchangeStore = _0024wVc(p1);
		if (exchangeStore != null)
		{
			ExchangeStoreItem exchangeStoreItem = exchangeStore._0024Bib(p2);
			if (exchangeStoreItem != null)
			{
				exchangeStoreItem._0024SHb(p3);
				_0024wHd();
			}
		}
	}

	protected static ExchangeStore _0024yVc(int p1)
	{
		ExchangeStore exchangeStore = new ExchangeStore(p1);
		foreach (ConfigDataExchangeStoreItemInfo configDataStoreItemInfo in ConfigDataExchangeStoreHelper.GetConfigDataStoreItemInfos(p1))
		{
			ExchangeStoreItem p2 = _0024YVc(configDataStoreItemInfo.ID);
			exchangeStore._0024aib(p2);
		}
		return exchangeStore;
	}

	private static ExchangeStoreItem _0024YVc(int p1)
	{
		return new ExchangeStoreItem(p1, 0);
	}
}
