using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ExchangeStoreDataSectionBase : DataSection
{
	private readonly List<ExchangeStore> _0024Pqb = new List<ExchangeStore>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_ExchangeStore;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024Pqb.Clear();
	}

	protected IEnumerable<ExchangeStore> _0024EQc()
	{
		return _0024Pqb;
	}

	protected void _0024fQc(ExchangeStore _1)
	{
		if (!_0024Pqb.Contains(_1))
		{
			_0024Pqb.Add(_1);
		}
	}

	public IEnumerable<ExchangeStore> _0024FQc()
	{
		return _0024Pqb;
	}

	public ExchangeStore _0024gQc(int _1)
	{
		return _0024Pqb.Find((ExchangeStore exchangeStore) => exchangeStore._0024shb() == _1);
	}

	public void _0024GQc(int _1)
	{
		_0024Pqb.Remove((ExchangeStore exchangeStore) => exchangeStore._0024shb() == _1);
		_0024scd();
	}

	public void _0024hQc(int _1)
	{
		if (_0024gQc(_1) == null)
		{
			ExchangeStore exchangeStore = _0024iQc(_1);
			_0024fQc(exchangeStore);
			_0024scd();
		}
	}

	public void _0024HQc(int _1, int _1, int _1)
	{
		ExchangeStore exchangeStore = _0024gQc(_1);
		if (exchangeStore != null)
		{
			ExchangeStoreItem exchangeStoreItem = exchangeStore._0024thb(_1);
			if (exchangeStoreItem != null)
			{
				exchangeStoreItem._0024khb(_1);
				_0024scd();
			}
		}
	}

	protected static ExchangeStore _0024iQc(int _1)
	{
		ExchangeStore exchangeStore = new ExchangeStore(_1);
		foreach (ConfigDataExchangeStoreItemInfo configDataStoreItemInfo in ConfigDataExchangeStoreHelper.GetConfigDataStoreItemInfos(_1))
		{
			ExchangeStoreItem exchangeStoreItem = _0024IQc(configDataStoreItemInfo.ID);
			exchangeStore._0024Rhb(exchangeStoreItem);
		}
		return exchangeStore;
	}

	private static ExchangeStoreItem _0024IQc(int _1)
	{
		return new ExchangeStoreItem(_1, 0);
	}
}
