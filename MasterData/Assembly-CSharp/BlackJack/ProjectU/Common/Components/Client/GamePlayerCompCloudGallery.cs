using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCloudGallery : GamePlayerCompCloudGalleryBase, IGamePlayerCompCloudGallery, IGamePlayerCompCloudGalleryBase, IGamePlayerComp, IGamePlayerCloudGalleryBase, IGamePlayerCloudGallery
{
	private ICloudGalleryDataContainer _0024Adb;

	private IGamePlayerCompBag _0024bdb;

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
		_0024Adb = _0024fQB()._0024nQd() as ICloudGalleryDataContainer;
		_0024bdb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024Bvd(int _1)
	{
		_0024bQB(_1);
	}

	public void _0024cvd(int _1, List<int> _1)
	{
		List<CloudGalleryLevelInfo> list = new List<CloudGalleryLevelInfo>();
		foreach (int item2 in _1)
		{
			CloudGalleryLevelInfo item = new CloudGalleryLevelInfo(item2);
			list.Add(item);
		}
		_0024BQB(_1, list);
	}

	public void _0024Cvd(int _1, int _1)
	{
		m_compBattleBase._0024KJd(_1);
		_0024cQB(_1);
	}

	public void _0024dvd(int _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1)
	{
		_0024CQB(_1, _1, _1, _1, out var _);
	}

	public void _0024Dvd(int _1, List<BagItem> _1)
	{
		ConfigDataCloudGalleryEntryInfo entryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(_1).GetEntryInfo();
		_0024bdb._0024Ptd(_1);
		_0024dQB(entryInfo.ID, _1);
	}

	public int _0024evd(int _1)
	{
		if (ConfigDataCloudGalleryEntryInfo.ActivityId2EntryInfoDict.ContainsKey(_1))
		{
			return ConfigDataCloudGalleryEntryInfo.ActivityId2EntryInfoDict.get_Item(_1).ID;
		}
		return 0;
	}

	public bool _0024Evd(int _1, out int _1)
	{
		_1 = _0024Adb._0024iwe(_1);
		if (_1 == 0)
		{
			return false;
		}
		return true;
	}

	public IEnumerable<CloudGalleryLevelInfo> _0024fvd(int _1)
	{
		return _0024Adb._0024gwe(_1);
	}

	public bool _0024Fvd(int _1, out int _1)
	{
		_1 = _0024Adb._0024jwe(_1);
		if (_1 == 0)
		{
			return false;
		}
		return true;
	}

	public int _0024gvd(int _1)
	{
		return _0024Adb._0024kwe(_1);
	}

	public bool _0024Gvd(int _1, int _1)
	{
		ConfigDataCloudGalleryEntryInfo configDataCloudGalleryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(_1);
		if (_0024Adb._0024Iwe(configDataCloudGalleryEntryInfo.ID).Contains(_1))
		{
			return true;
		}
		return false;
	}

	public int _0024hvd(int _1, int _1)
	{
		int num = 0;
		foreach (CloudGalleryLevelInfo item in _0024Adb._0024gwe(_1))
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
