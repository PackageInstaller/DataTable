using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ExchangeStore
{
	private readonly int _0024EfA;

	private readonly List<ExchangeStoreItem> _0024ffA = new List<ExchangeStoreItem>();

	private readonly ConfigDataStoreInfo _0024FfA;

	public ConfigDataStoreInfo Conf => _0024FfA;

	public ExchangeStore(int p1)
	{
		_0024EfA = p1;
		_0024FfA = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
	}

	public void _0024aib(ExchangeStoreItem p1)
	{
		_0024ffA.Add(p1);
	}

	public ExchangeStore(int p1, IEnumerable<ExchangeStoreItem> p2, out bool p3)
	{
		_0024EfA = p1;
		_0024FfA = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		p3 = false;
		IEnumerable<ConfigDataExchangeStoreItemInfo> allExchangeStoreItemConfs = ConfigDataExchangeStoreHelper.GetConfigDataStoreItemInfos(p1);
		if (p2.All((ExchangeStoreItem exchangeStoreItem2) => allExchangeStoreItemConfs.Any((ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo) => configDataExchangeStoreItemInfo.ID == exchangeStoreItem2._0024nHb())))
		{
			p3 = true;
		}
		foreach (ConfigDataExchangeStoreItemInfo exchangeStoreItemConf in allExchangeStoreItemConfs)
		{
			if (exchangeStoreItemConf.StoreInstanceID == p1)
			{
				ExchangeStoreItem exchangeStoreItem = p2.FirstOrDefault((ExchangeStoreItem exchangeStoreItem2) => exchangeStoreItem2._0024nHb() == exchangeStoreItemConf.ID);
				if (exchangeStoreItem != null)
				{
					_0024ffA.Add(exchangeStoreItem);
					continue;
				}
				exchangeStoreItem = new ExchangeStoreItem(exchangeStoreItemConf.ID, 0);
				_0024ffA.Add(exchangeStoreItem);
				p3 = true;
			}
		}
	}

	public int _0024Aib()
	{
		return _0024EfA;
	}

	public IEnumerable<ExchangeStoreItem> _0024bib()
	{
		return _0024ffA;
	}

	public ExchangeStoreItem _0024Bib(int p1)
	{
		return _0024ffA.Find((ExchangeStoreItem exchangeStoreItem) => exchangeStoreItem._0024nHb() == p1);
	}
}
