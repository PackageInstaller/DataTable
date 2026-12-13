using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompWuDaoCup : GamePlayerCompWuDaoCupBase, IGamePlayerCompWuDaoCup, IGamePlayerCompWuDaoCupBase, IGamePlayerComp, IGamePlayerWuDaoCupBase, IGamePlayerWuDaoCup
{
	private IWuDaoCupDataContainerBase _0024kDb;

	private IGamePlayerCompBattle _0024KDb;

	private IGamePlayerCompBag _0024lDb;

	public GamePlayerCompWuDaoCup(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024kDb = _0024kPB()._0024smd();
		_0024KDb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		_0024lDb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024VYd(int _1, int _1)
	{
		int num = _0024kDb._0024hDE(_1);
		if (_1 > num)
		{
			_0024kDb._0024IDE(_1);
		}
		_0024kDb._0024iDE(_1, _1);
	}

	public void _0024wYd(int _1, int _1, int _1)
	{
		_0024FMc(_1, _1);
		_0024KDb._0024Ifd(_1);
	}

	public void _0024WYd(int _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<RewardSlotKey> _1, int _1, bool _1, List<int> _1, BattleRecord _1, List<int> _1)
	{
		List<BagItem> list = null;
		if (_1 != null || _1 != null)
		{
			list = new List<BagItem>();
			if (_1 != null)
			{
				list.AddRange(_1);
			}
			if (_1 != null)
			{
				list.AddRange(_1);
			}
		}
		if (list != null)
		{
			_0024lDb._0024LOd(list);
		}
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(_1);
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ((configDataWuDaoCupLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId) : null);
		if (configDataWuDaoCupLevelInfo == null || configDataWuDaoCupSectInfo == null)
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = _0024KDb._0024Kpd()?._0024lEb();
		if (_1 != null && configDataWuDaoCupLevelInfo != null)
		{
			int num = _0024kDb._0024HDE(_1);
			foreach (int item in _1)
			{
				if (item != _1 && !_0024kDb._0024fDE(_1, item))
				{
					ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(item);
					if (configDataWuDaoCupLevelInfo2 != null)
					{
						int num2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo2.Prosperity)?.Level ?? 1;
						_0024kDb._0024jDE(_1, item, configDataWuDaoCupLevelInfo2.SectId, configDataWuDaoCupLevelInfo2.Difficulty, num2, num, null);
					}
				}
			}
		}
		foreach (int item2 in _1)
		{
			_0024KDb._0024Ufd(item2);
		}
		_0024gMc(_1, _1, configDataWuDaoCupLevelInfo, configDataWuDaoCupSectInfo, _1, _1, _1, battleStatisticsInfo);
	}

	public void _0024xYd(int _1, int _1, List<BagItem> _1, List<RewardSlotKey> _1, List<int> _1)
	{
		if (_1 != null)
		{
			_0024lDb._0024LOd(_1);
		}
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(_1);
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ((configDataWuDaoCupLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId) : null);
		if (configDataWuDaoCupLevelInfo == null || configDataWuDaoCupSectInfo == null)
		{
			return;
		}
		int num = _0024kDb._0024HDE(_1);
		if (_1 != null && configDataWuDaoCupLevelInfo != null)
		{
			foreach (int item in _1)
			{
				if (item != _1 && !_0024kDb._0024fDE(_1, item))
				{
					ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(item);
					if (configDataWuDaoCupLevelInfo2 != null)
					{
						int num2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo2.Prosperity)?.Level ?? 0;
						_0024kDb._0024jDE(_1, item, configDataWuDaoCupLevelInfo2.SectId, configDataWuDaoCupLevelInfo2.Difficulty, num2, num, null);
					}
				}
			}
		}
		_0024GMc(_1, _1, configDataWuDaoCupLevelInfo, configDataWuDaoCupSectInfo, _1);
	}

	public void _0024XYd(int _1)
	{
		_0024hMc(_1);
	}

	public void _0024yYd(int _1, int _1, int _1)
	{
		if (_1 == 0)
		{
			_0024kDb._0024kDE(_1, _1);
		}
		else
		{
			_0024kDb._0024JDE(_1, _1, _1);
		}
	}

	public ConfigDataWuDaoCupLevelInfo _0024YYd(int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024kDb._0024EDE(_1);
		if (wuDaoCupEntryInfo == null)
		{
			return null;
		}
		int currentDifficulty = wuDaoCupEntryInfo.CurrentDifficulty;
		if (currentDifficulty <= 0)
		{
			return null;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(_1);
		if (configDataWuDaoCupSectInfo == null)
		{
			return null;
		}
		foreach (int finishedLevel in wuDaoCupEntryInfo.FinishedLevels)
		{
			ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(finishedLevel);
			if (configDataWuDaoCupLevelInfo != null && configDataWuDaoCupLevelInfo.SectId == _1 && configDataWuDaoCupLevelInfo.Difficulty == currentDifficulty)
			{
				return configDataWuDaoCupLevelInfo;
			}
		}
		int prosperityLevel = wuDaoCupEntryInfo.ProsperityLevel;
		foreach (ConfigDataWuDaoCupLevelInfo allLevel in configDataWuDaoCupSectInfo.GetAllLevels())
		{
			if (allLevel.Difficulty == currentDifficulty && (ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(allLevel.Prosperity)?.Level ?? 1) == prosperityLevel)
			{
				return allLevel;
			}
		}
		return null;
	}

	public int _0024zYd(int _1, int _1)
	{
		return _0024kDb._0024GDE(_1, _1);
	}

	public HashSet<int> _0024ZYd(int _1, int _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024kDb._0024EDE(_1);
		if (wuDaoCupEntryInfo == null)
		{
			return hashSet;
		}
		foreach (RewardSlotKey rewardedSlot in wuDaoCupEntryInfo.RewardedSlots)
		{
			if (rewardedSlot.ProsperityId == _1)
			{
				hashSet.Add(rewardedSlot.Difficulty);
			}
		}
		return hashSet;
	}

	public int _0024azd(int _1)
	{
		return _0024kDb._0024HDE(_1);
	}

	public HashSet<int> _0024Azd(int _1)
	{
		return _0024kDb._0024EDE(_1)?.FinishedLevels;
	}

	public IEnumerable<WuDaoCupEntryInfo> _0024bzd()
	{
		return (_0024kDb as IWuDaoCupDataContainer)?._0024SaD();
	}
}
