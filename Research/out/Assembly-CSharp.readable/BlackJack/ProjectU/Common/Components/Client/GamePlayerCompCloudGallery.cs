using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCloudGallery : GamePlayerCompCloudGalleryBase, IGamePlayerCompCloudGallery, IGamePlayerCompCloudGalleryBase, IGamePlayerComp, IGamePlayerCloudGalleryBase, IGamePlayerCloudGallery
{
	private ICloudGalleryDataContainer _0024ydb;

	private IGamePlayerCompBag _0024Ydb;

	public GamePlayerCompCloudGallery(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ydb = _0024NrB()._0024pRd() as ICloudGalleryDataContainer;
		_0024Ydb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024Dwd(int p1)
	{
		_0024JrB(p1);
	}

	public void _0024ewd(int p1, List<int> p2)
	{
		List<CloudGalleryLevelInfo> list = new List<CloudGalleryLevelInfo>();
		foreach (int item2 in p2)
		{
			CloudGalleryLevelInfo item = new CloudGalleryLevelInfo(item2);
			list.Add(item);
		}
		_0024krB(p1, list);
	}

	public void _0024Ewd(int p1, int p2)
	{
		m_compBattleBase._0024MKd(p2);
		_0024KrB(p1);
	}

	public void _0024fwd(int p1, BattleRecord p2, BattleStatisticsInfo p3, List<int> p4)
	{
		_0024lrB(p1, p2, p3, p4, out var _);
	}

	public void _0024Fwd(int p1, List<BagItem> p2)
	{
		ConfigDataCloudGalleryEntryInfo entryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(p1).GetEntryInfo();
		_0024Ydb._0024Rud(p2);
		_0024LrB(entryInfo.ID, p1);
	}

	public int _0024gwd(int p1)
	{
		if (ConfigDataCloudGalleryEntryInfo.ActivityId2EntryInfoDict.ContainsKey(p1))
		{
			return ConfigDataCloudGalleryEntryInfo.ActivityId2EntryInfoDict.get_Item(p1).ID;
		}
		return 0;
	}

	public bool _0024Gwd(int p1, out int p2)
	{
		p2 = _0024ydb._0024xxe(p1);
		if (p2 == 0)
		{
			return false;
		}
		return true;
	}

	public IEnumerable<CloudGalleryLevelInfo> _0024hwd(int p1)
	{
		return _0024ydb._0024vxe(p1);
	}

	public bool _0024Hwd(int p1, out int p2)
	{
		p2 = _0024ydb._0024yxe(p1);
		if (p2 == 0)
		{
			return false;
		}
		return true;
	}

	public int _0024iwd(int p1)
	{
		return _0024ydb._0024zxe(p1);
	}

	public bool _0024Iwd(int p1, int p2)
	{
		ConfigDataCloudGalleryEntryInfo configDataCloudGalleryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(p1);
		if (_0024ydb._0024Xxe(configDataCloudGalleryEntryInfo.ID).Contains(p2))
		{
			return true;
		}
		return false;
	}

	public int _0024jwd(int p1, int p2)
	{
		int num = 0;
		foreach (CloudGalleryLevelInfo item in _0024ydb._0024vxe(p1))
		{
			foreach (int completeCharId in item.CompleteCharIdList)
			{
				if (completeCharId == p2)
				{
					num++;
				}
			}
		}
		return num;
	}
}
