using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompStorySummary : GamePlayerCompStorySummaryBase, IGamePlayerCompStorySummary, IGamePlayerCompStorySummaryBase, IGamePlayerComp, IGamePlayerStorySummaryBase, IGamePlayerStorySummary
{
	private IStorySummaryDataContainer _0024sfb;

	public GamePlayerCompStorySummary(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024sfb = _0024fQB()._0024tQd() as IStorySummaryDataContainer;
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		_0024ZjB();
		return true;
	}

	public List<StorySummarySpecialItemInfo> _0024wcD(int _1)
	{
		List<StorySummarySpecialItemInfo> list = new List<StorySummarySpecialItemInfo>();
		if (_0024sfb._0024ifD().ItemInfos.TryGetValue(_1, out var value))
		{
			list.AddRange(value.SpecialItemInfos.Values);
		}
		return list;
	}

	public void _0024WcD(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		StorySummaryEntryOfClientInfo storySummaryEntryOfClientInfo = _0024sfb._0024ifD();
		if (storySummaryEntryOfClientInfo.FlatCataLogs.TryGetValue(_1, out var value))
		{
			_0024zjB(storySummaryEntryOfClientInfo, value, out _1, out _1, 1);
		}
	}

	private void _0024zjB(StorySummaryEntryOfClientInfo _1, StorySummaryCataLogOfClientInfo _1, out int _1, out int _1, int _1)
	{
		_1 = 0;
		_1 = 0;
		if (_1 == null || _1 > 100)
		{
			return;
		}
		foreach (int itemId in _1.Conf.ItemIds)
		{
			if (_1.ItemInfos.TryGetValue(itemId, out var value))
			{
				_1 += value.LevelTotals;
				_1 += value.CompleteLevels;
			}
		}
		foreach (StorySummaryCataLogOfClientInfo child in _1.Children)
		{
			_0024zjB(_1, child, out var _2, out var _3, _1 + 1);
			_1 += _2;
			_1 += _3;
		}
	}

	public void _0024xcD(int _1, int _1)
	{
		_0024Ljc(_1, _1);
	}

	private void _0024ZjB()
	{
		StorySummaryEntryOfClientInfo storySummaryEntryOfClientInfo = _0024sfb._0024ifD();
		foreach (KeyValuePair<int, ConfigDataStorySumEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStorySumEntryInfo())
		{
			foreach (int dirId in item.Value.DirIds)
			{
				if (ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(dirId) != null)
				{
					StorySummaryCataLogOfClientInfo storySummaryCataLogOfClientInfo = new StorySummaryCataLogOfClientInfo(dirId);
					_0024aJB(storySummaryEntryOfClientInfo, storySummaryCataLogOfClientInfo, 1);
				}
			}
		}
	}

	private void _0024aJB(StorySummaryEntryOfClientInfo _1, StorySummaryCataLogOfClientInfo _1, int _1)
	{
		if (_1 == null || _1 == null || _1 > 100)
		{
			return;
		}
		_1.FlatCataLogs.set_Item(_1.CataLogId, _1);
		foreach (int childId in _1.Conf.ChildIds)
		{
			if (ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(childId) != null)
			{
				StorySummaryCataLogOfClientInfo storySummaryCataLogOfClientInfo = new StorySummaryCataLogOfClientInfo(childId);
				_1.Children.Add(storySummaryCataLogOfClientInfo);
				_0024aJB(_1, storySummaryCataLogOfClientInfo, _1 + 1);
			}
		}
	}
}
