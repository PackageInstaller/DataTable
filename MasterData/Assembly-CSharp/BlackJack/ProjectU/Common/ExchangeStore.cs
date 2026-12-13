using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ExchangeStore
{
	private readonly int _0024MEA;

	private readonly List<ExchangeStoreItem> _0024nEA = new List<ExchangeStoreItem>();

	private readonly ConfigDataStoreInfo _0024NEA;

	public ConfigDataStoreInfo Conf => _0024NEA;

	public ExchangeStore(int _1)
	{
		_0024MEA = _1;
		_0024NEA = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
	}

	public void _0024uhb(ExchangeStoreItem _1)
	{
		_0024nEA.Add(_1);
	}

	public ExchangeStore(int _1, IEnumerable<ExchangeStoreItem> _1, out bool _1)
	{
		_0024MEA = _1;
		_0024NEA = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		_1 = false;
		IEnumerable<ConfigDataExchangeStoreItemInfo> allExchangeStoreItemConfs = ConfigDataExchangeStoreHelper.GetConfigDataStoreItemInfos(_1);
		if (_1.All((ExchangeStoreItem exchangeStoreItem2) => allExchangeStoreItemConfs.Any((ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo) => configDataExchangeStoreItemInfo.ID == exchangeStoreItem2._0024hhb())))
		{
			_1 = true;
		}
		foreach (ConfigDataExchangeStoreItemInfo exchangeStoreItemConf in allExchangeStoreItemConfs)
		{
			if (exchangeStoreItemConf.StoreInstanceID == _1)
			{
				ExchangeStoreItem exchangeStoreItem = _1.FirstOrDefault((ExchangeStoreItem exchangeStoreItem2) => exchangeStoreItem2._0024hhb() == exchangeStoreItemConf.ID);
				if (exchangeStoreItem != null)
				{
					_0024nEA.Add(exchangeStoreItem);
					continue;
				}
				exchangeStoreItem = new ExchangeStoreItem(exchangeStoreItemConf.ID, 0);
				_0024nEA.Add(exchangeStoreItem);
				_1 = true;
			}
		}
	}

	public int _0024Uhb()
	{
		return _0024MEA;
	}

	public IEnumerable<ExchangeStoreItem> _0024vhb()
	{
		return _0024nEA;
	}

	public ExchangeStoreItem _0024Vhb(int _1)
	{
		return _0024nEA.Find((ExchangeStoreItem exchangeStoreItem) => exchangeStoreItem._0024hhb() == _1);
	}
}
