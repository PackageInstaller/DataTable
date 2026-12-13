using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ExchangeStoreDataSectionBase : DataSection
{
	private readonly List<ExchangeStore> _0024mtb = new List<ExchangeStore>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_ExchangeStore;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024mtb.Clear();
	}

	protected IEnumerable<ExchangeStore> _0024ZUc()
	{
		return _0024mtb;
	}

	protected void _0024avc(ExchangeStore _1)
	{
		if (!_0024mtb.Contains(_1))
		{
			_0024mtb.Add(_1);
		}
	}

	public IEnumerable<ExchangeStore> _0024Avc()
	{
		return _0024mtb;
	}

	public ExchangeStore _0024bvc(int _1)
	{
		return _0024mtb.Find((ExchangeStore exchangeStore) => exchangeStore._0024Uhb() == _1);
	}

	public void _0024Bvc(int _1)
	{
		_0024mtb.Remove((ExchangeStore exchangeStore) => exchangeStore._0024Uhb() == _1);
		_0024uGd();
	}

	public void _0024cvc(int _1)
	{
		if (_0024bvc(_1) == null)
		{
			ExchangeStore exchangeStore = _0024dvc(_1);
			_0024avc(exchangeStore);
			_0024uGd();
		}
	}

	public void _0024Cvc(int _1, int _1, int _1)
	{
		ExchangeStore exchangeStore = _0024bvc(_1);
		if (exchangeStore != null)
		{
			ExchangeStoreItem exchangeStoreItem = exchangeStore._0024Vhb(_1);
			if (exchangeStoreItem != null)
			{
				exchangeStoreItem._0024Mhb(_1);
				_0024uGd();
			}
		}
	}

	protected static ExchangeStore _0024dvc(int _1)
	{
		ExchangeStore exchangeStore = new ExchangeStore(_1);
		foreach (ConfigDataExchangeStoreItemInfo configDataStoreItemInfo in ConfigDataExchangeStoreHelper.GetConfigDataStoreItemInfos(_1))
		{
			ExchangeStoreItem exchangeStoreItem = _0024Dvc(configDataStoreItemInfo.ID);
			exchangeStore._0024uhb(exchangeStoreItem);
		}
		return exchangeStore;
	}

	private static ExchangeStoreItem _0024Dvc(int _1)
	{
		return new ExchangeStoreItem(_1, 0);
	}
}
