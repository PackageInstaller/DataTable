using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompStorySummary : GamePlayerCompStorySummaryBase, IGamePlayerCompStorySummary, IGamePlayerCompStorySummaryBase, IGamePlayerComp, IGamePlayerStorySummaryBase, IGamePlayerStorySummary
{
	private IStorySummaryDataContainer _0024PFb;

	public GamePlayerCompStorySummary(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024PFb = _0024NrB()._0024vRd() as IStorySummaryDataContainer;
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		_0024ikB();
		return true;
	}

	public List<StorySummarySpecialItemInfo> _0024ydD(int p1)
	{
		List<StorySummarySpecialItemInfo> list = new List<StorySummarySpecialItemInfo>();
		if (_0024PFb._0024kgD().ItemInfos.TryGetValue(p1, out var value))
		{
			list.AddRange(value.SpecialItemInfos.Values);
		}
		return list;
	}

	public void _0024YdD(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		StorySummaryEntryOfClientInfo storySummaryEntryOfClientInfo = _0024PFb._0024kgD();
		if (storySummaryEntryOfClientInfo.FlatCataLogs.TryGetValue(p1, out var value))
		{
			_0024HkB(storySummaryEntryOfClientInfo, value, out p2, out p3, 1);
		}
	}

	private void _0024HkB(StorySummaryEntryOfClientInfo p1, StorySummaryCataLogOfClientInfo p2, out int p3, out int p4, int p5)
	{
		p3 = 0;
		p4 = 0;
		if (p2 == null || p5 > 100)
		{
			return;
		}
		foreach (int itemId in p2.Conf.ItemIds)
		{
			if (p1.ItemInfos.TryGetValue(itemId, out var value))
			{
				p3 += value.LevelTotals;
				p4 += value.CompleteLevels;
			}
		}
		foreach (StorySummaryCataLogOfClientInfo child in p2.Children)
		{
			_0024HkB(p1, child, out var p6, out var p7, p5 + 1);
			p3 += p6;
			p4 += p7;
		}
	}

	public void _0024zdD(int p1, int p2)
	{
		_0024ZJc(p1, p2);
	}

	private void _0024ikB()
	{
		StorySummaryEntryOfClientInfo p = _0024PFb._0024kgD();
		foreach (KeyValuePair<int, ConfigDataStorySumEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStorySumEntryInfo())
		{
			foreach (int dirId in item.Value.DirIds)
			{
				if (ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(dirId) != null)
				{
					StorySummaryCataLogOfClientInfo p2 = new StorySummaryCataLogOfClientInfo(dirId);
					_0024IkB(p, p2, 1);
				}
			}
		}
	}

	private void _0024IkB(StorySummaryEntryOfClientInfo p1, StorySummaryCataLogOfClientInfo p2, int p3)
	{
		if (p1 == null || p2 == null || p3 > 100)
		{
			return;
		}
		p1.FlatCataLogs.set_Item(p2.CataLogId, p2);
		foreach (int childId in p2.Conf.ChildIds)
		{
			if (ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(childId) != null)
			{
				StorySummaryCataLogOfClientInfo storySummaryCataLogOfClientInfo = new StorySummaryCataLogOfClientInfo(childId);
				p2.Children.Add(storySummaryCataLogOfClientInfo);
				_0024IkB(p1, storySummaryCataLogOfClientInfo, p3 + 1);
			}
		}
	}
}
