using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ExchangeStore
{
	private readonly int _0024JEA;

	private readonly List<ExchangeStoreItem> _0024kEA = new List<ExchangeStoreItem>();

	private readonly ConfigDataStoreInfo _0024KEA;

	public ConfigDataStoreInfo Conf => _0024KEA;

	public ExchangeStore(int _1)
	{
		_0024JEA = _1;
		_0024KEA = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
	}

	public void _0024Rhb(ExchangeStoreItem _1)
	{
		_0024kEA.Add(_1);
	}

	public ExchangeStore(int _1, IEnumerable<ExchangeStoreItem> _1, out bool _1)
	{
		_0024JEA = _1;
		_0024KEA = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		_1 = false;
		IEnumerable<ConfigDataExchangeStoreItemInfo> allExchangeStoreItemConfs = ConfigDataExchangeStoreHelper.GetConfigDataStoreItemInfos(_1);
		if (_1.All((ExchangeStoreItem exchangeStoreItem2) => allExchangeStoreItemConfs.Any((ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo) => configDataExchangeStoreItemInfo.ID == exchangeStoreItem2._0024Ehb())))
		{
			_1 = true;
		}
		foreach (ConfigDataExchangeStoreItemInfo exchangeStoreItemConf in allExchangeStoreItemConfs)
		{
			if (exchangeStoreItemConf.StoreInstanceID == _1)
			{
				ExchangeStoreItem exchangeStoreItem = _1.FirstOrDefault((ExchangeStoreItem exchangeStoreItem2) => exchangeStoreItem2._0024Ehb() == exchangeStoreItemConf.ID);
				if (exchangeStoreItem != null)
				{
					_0024kEA.Add(exchangeStoreItem);
					continue;
				}
				exchangeStoreItem = new ExchangeStoreItem(exchangeStoreItemConf.ID, 0);
				_0024kEA.Add(exchangeStoreItem);
				_1 = true;
			}
		}
	}

	public int _0024shb()
	{
		return _0024JEA;
	}

	public IEnumerable<ExchangeStoreItem> _0024Shb()
	{
		return _0024kEA;
	}

	public ExchangeStoreItem _0024thb(int _1)
	{
		return _0024kEA.Find((ExchangeStoreItem exchangeStoreItem) => exchangeStoreItem._0024Ehb() == _1);
	}
}
