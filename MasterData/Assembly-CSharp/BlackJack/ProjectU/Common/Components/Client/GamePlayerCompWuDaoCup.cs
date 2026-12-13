using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompWuDaoCup : GamePlayerCompWuDaoCupBase, IGamePlayerCompWuDaoCup, IGamePlayerCompWuDaoCupBase, IGamePlayerComp, IGamePlayerWuDaoCupBase, IGamePlayerWuDaoCup
{
	private IWuDaoCupDataContainerBase _0024iFb;

	private IGamePlayerCompBattle _0024IFb;

	private IGamePlayerCompBag _0024jFb;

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
		_0024iFb = _0024fQB()._0024vQd();
		_0024IFb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		_0024jFb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024tDD(int _1, int _1)
	{
		int num = _0024iFb._0024XKE(_1);
		if (_1 > num)
		{
			_0024iFb._0024zKE(_1);
		}
		_0024iFb._0024YKE(_1, _1);
	}

	public void _0024TDD(int _1, int _1, int _1)
	{
		_0024Xqc(_1, _1);
		_0024IFb._0024KJd(_1);
	}

	public void _0024uDD(int _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<RewardSlotKey> _1, int _1, bool _1, List<int> _1, BattleRecord _1, List<int> _1)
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
			_0024jFb._0024Ptd(list);
		}
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(_1);
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ((configDataWuDaoCupLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId) : null);
		if (configDataWuDaoCupLevelInfo == null || configDataWuDaoCupSectInfo == null)
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = _0024IFb._0024OTd()?._0024MEb();
		if (_1 != null && configDataWuDaoCupLevelInfo != null)
		{
			int num = _0024iFb._0024yKE(_1);
			foreach (int item in _1)
			{
				if (item != _1 && !_0024iFb._0024VKE(_1, item))
				{
					ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(item);
					if (configDataWuDaoCupLevelInfo2 != null)
					{
						int num2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo2.Prosperity)?.Level ?? 1;
						_0024iFb._0024ZKE(_1, item, configDataWuDaoCupLevelInfo2.SectId, configDataWuDaoCupLevelInfo2.Difficulty, num2, num, null);
					}
				}
			}
		}
		foreach (int item2 in _1)
		{
			_0024IFb._0024WJd(item2);
		}
		_0024yqc(_1, _1, configDataWuDaoCupLevelInfo, configDataWuDaoCupSectInfo, _1, _1, _1, battleStatisticsInfo);
	}

	public void _0024UDD(int _1, int _1, List<BagItem> _1, List<RewardSlotKey> _1, List<int> _1)
	{
		if (_1 != null)
		{
			_0024jFb._0024Ptd(_1);
		}
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(_1);
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ((configDataWuDaoCupLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId) : null);
		if (configDataWuDaoCupLevelInfo == null || configDataWuDaoCupSectInfo == null)
		{
			return;
		}
		int num = _0024iFb._0024yKE(_1);
		if (_1 != null && configDataWuDaoCupLevelInfo != null)
		{
			foreach (int item in _1)
			{
				if (item != _1 && !_0024iFb._0024VKE(_1, item))
				{
					ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(item);
					if (configDataWuDaoCupLevelInfo2 != null)
					{
						int num2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo2.Prosperity)?.Level ?? 0;
						_0024iFb._0024ZKE(_1, item, configDataWuDaoCupLevelInfo2.SectId, configDataWuDaoCupLevelInfo2.Difficulty, num2, num, null);
					}
				}
			}
		}
		_0024Yqc(_1, _1, configDataWuDaoCupLevelInfo, configDataWuDaoCupSectInfo, _1);
	}

	public void _0024vDD(int _1)
	{
		_0024zqc(_1);
	}

	public void _0024VDD(int _1, int _1, int _1)
	{
		if (_1 == 0)
		{
			_0024iFb._0024AlE(_1, _1);
		}
		else
		{
			_0024iFb._0024alE(_1, _1, _1);
		}
	}

	public ConfigDataWuDaoCupLevelInfo _0024wDD(int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024iFb._0024vKE(_1);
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

	public int _0024WDD(int _1, int _1)
	{
		return _0024iFb._0024xKE(_1, _1);
	}

	public HashSet<int> _0024xDD(int _1, int _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024iFb._0024vKE(_1);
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

	public int _0024XDD(int _1)
	{
		return _0024iFb._0024yKE(_1);
	}

	public HashSet<int> _0024yDD(int _1)
	{
		return _0024iFb._0024vKE(_1)?.FinishedLevels;
	}

	public IEnumerable<WuDaoCupEntryInfo> _0024YDD()
	{
		return (_0024iFb as IWuDaoCupDataContainer)?._0024rfD();
	}
}
