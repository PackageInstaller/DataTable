using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCloudGallery : GamePlayerCompCloudGalleryBase, IGamePlayerCompCloudGallery, IGamePlayerCompCloudGalleryBase, IGamePlayerComp, IGamePlayerCloudGalleryBase, IGamePlayerCloudGallery
{
	private ICloudGalleryDataContainer _0024fbb;

	private IGamePlayerCompBag _0024Fbb;

	public GamePlayerCompCloudGallery(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024fbb = _0024kPB()._0024kmd() as ICloudGalleryDataContainer;
		_0024Fbb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024Xqd(int _1)
	{
		_0024gPB(_1);
	}

	public void _0024yqd(int _1, List<int> _1)
	{
		List<CloudGalleryLevelInfo> list = new List<CloudGalleryLevelInfo>();
		foreach (int item2 in _1)
		{
			CloudGalleryLevelInfo item = new CloudGalleryLevelInfo(item2);
			list.Add(item);
		}
		_0024GPB(_1, list);
	}

	public void _0024Yqd(int _1, int _1)
	{
		m_compBattleBase._0024Ifd(_1);
		_0024hPB(_1);
	}

	public void _0024zqd(int _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1)
	{
		_0024HPB(_1, _1, _1, _1, out var _);
	}

	public void _0024Zqd(int _1, List<BagItem> _1)
	{
		ConfigDataCloudGalleryEntryInfo entryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(_1).GetEntryInfo();
		_0024Fbb._0024LOd(_1);
		_0024iPB(entryInfo.ID, _1);
	}

	public int _0024aQd(int _1)
	{
		if (ConfigDataCloudGalleryEntryInfo.ActivityId2EntryInfoDict.ContainsKey(_1))
		{
			return ConfigDataCloudGalleryEntryInfo.ActivityId2EntryInfoDict.get_Item(_1).ID;
		}
		return 0;
	}

	public bool _0024AQd(int _1, out int _1)
	{
		_1 = _0024fbb._0024oPe(_1);
		if (_1 == 0)
		{
			return false;
		}
		return true;
	}

	public IEnumerable<CloudGalleryLevelInfo> _0024bQd(int _1)
	{
		return _0024fbb._0024mPe(_1);
	}

	public bool _0024BQd(int _1, out int _1)
	{
		_1 = _0024fbb._0024pPe(_1);
		if (_1 == 0)
		{
			return false;
		}
		return true;
	}

	public int _0024cQd(int _1)
	{
		return _0024fbb._0024qPe(_1);
	}

	public bool _0024CQd(int _1, int _1)
	{
		ConfigDataCloudGalleryEntryInfo configDataCloudGalleryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(_1);
		if (_0024fbb._0024OPe(configDataCloudGalleryEntryInfo.ID).Contains(_1))
		{
			return true;
		}
		return false;
	}

	public int _0024dQd(int _1, int _1)
	{
		int num = 0;
		foreach (CloudGalleryLevelInfo item in _0024fbb._0024mPe(_1))
		{
			foreach (int completeCharId in item.CompleteCharIdList)
			{
				if (completeCharId == _1)
				{
					num++;
				}
			}
		}
		return num;
	}
}
