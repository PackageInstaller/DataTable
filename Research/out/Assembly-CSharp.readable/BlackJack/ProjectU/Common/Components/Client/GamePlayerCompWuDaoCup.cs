using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompWuDaoCup : GamePlayerCompWuDaoCupBase, IGamePlayerCompWuDaoCup, IGamePlayerCompWuDaoCupBase, IGamePlayerComp, IGamePlayerWuDaoCupBase, IGamePlayerWuDaoCup
{
	private IWuDaoCupDataContainerBase _0024Fgb;

	private IGamePlayerCompBattle _0024ggb;

	private IGamePlayerCompBag _0024Ggb;

	public GamePlayerCompWuDaoCup(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Fgb = _0024NrB()._0024xRd();
		_0024ggb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		_0024Ggb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024vED(int p1, int p2)
	{
		int num = _0024Fgb._0024pmE(p1);
		if (p2 > num)
		{
			_0024Fgb._0024QmE(p1);
		}
		_0024Fgb._0024qmE(p1, p2);
	}

	public void _0024VED(int p1, int p2, int p3)
	{
		_0024Rrc(p1, p2);
		_0024ggb._0024MKd(p3);
	}

	public void _0024wED(int p1, int p2, bool p3, List<BagItem> p4, List<BagItem> p5, List<RewardSlotKey> p6, int p7, bool p8, List<int> p9, BattleRecord p10, List<int> p11)
	{
		List<BagItem> list = null;
		if (p4 != null || p5 != null)
		{
			list = new List<BagItem>();
			if (p4 != null)
			{
				list.AddRange(p4);
			}
			if (p5 != null)
			{
				list.AddRange(p5);
			}
		}
		if (list != null)
		{
			_0024Ggb._0024Rud(list);
		}
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(p2);
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ((configDataWuDaoCupLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId) : null);
		if (configDataWuDaoCupLevelInfo == null || configDataWuDaoCupSectInfo == null)
		{
			return;
		}
		BattleStatisticsInfo p12 = _0024ggb._0024QUd()?._0024Sfb();
		if (p9 != null && configDataWuDaoCupLevelInfo != null)
		{
			int p13 = _0024Fgb._0024PmE(p1);
			foreach (int item in p9)
			{
				if (item != p2 && !_0024Fgb._0024nmE(p1, item))
				{
					ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(item);
					if (configDataWuDaoCupLevelInfo2 != null)
					{
						int p14 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo2.Prosperity)?.Level ?? 1;
						_0024Fgb._0024rmE(p1, item, configDataWuDaoCupLevelInfo2.SectId, configDataWuDaoCupLevelInfo2.Difficulty, p14, p13, null);
					}
				}
			}
		}
		foreach (int item2 in p11)
		{
			_0024ggb._0024YKd(item2);
		}
		_0024src(p1, p2, configDataWuDaoCupLevelInfo, configDataWuDaoCupSectInfo, p3, p6, p10, p12);
	}

	public void _0024WED(int p1, int p2, List<BagItem> p3, List<RewardSlotKey> p4, List<int> p5)
	{
		if (p3 != null)
		{
			_0024Ggb._0024Rud(p3);
		}
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(p2);
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ((configDataWuDaoCupLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId) : null);
		if (configDataWuDaoCupLevelInfo == null || configDataWuDaoCupSectInfo == null)
		{
			return;
		}
		int p6 = _0024Fgb._0024PmE(p1);
		if (p5 != null && configDataWuDaoCupLevelInfo != null)
		{
			foreach (int item in p5)
			{
				if (item != p2 && !_0024Fgb._0024nmE(p1, item))
				{
					ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(item);
					if (configDataWuDaoCupLevelInfo2 != null)
					{
						int p7 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo2.Prosperity)?.Level ?? 0;
						_0024Fgb._0024rmE(p1, item, configDataWuDaoCupLevelInfo2.SectId, configDataWuDaoCupLevelInfo2.Difficulty, p7, p6, null);
					}
				}
			}
		}
		_0024Src(p1, p2, configDataWuDaoCupLevelInfo, configDataWuDaoCupSectInfo, p4);
	}

	public void _0024xED(int p1)
	{
		_0024trc(p1);
	}

	public void _0024XED(int p1, int p2, int p3)
	{
		if (p3 == 0)
		{
			_0024Fgb._0024smE(p1, p2);
		}
		else
		{
			_0024Fgb._0024RmE(p1, p2, p3);
		}
	}

	public ConfigDataWuDaoCupLevelInfo _0024yED(int p1, int p2)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024Fgb._0024MmE(p1);
		if (wuDaoCupEntryInfo == null)
		{
			return null;
		}
		int currentDifficulty = wuDaoCupEntryInfo.CurrentDifficulty;
		if (currentDifficulty <= 0)
		{
			return null;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(p2);
		if (configDataWuDaoCupSectInfo == null)
		{
			return null;
		}
		foreach (int finishedLevel in wuDaoCupEntryInfo.FinishedLevels)
		{
			ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(finishedLevel);
			if (configDataWuDaoCupLevelInfo != null && configDataWuDaoCupLevelInfo.SectId == p2 && configDataWuDaoCupLevelInfo.Difficulty == currentDifficulty)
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

	public int _0024YED(int p1, int p2)
	{
		return _0024Fgb._0024OmE(p1, p2);
	}

	public HashSet<int> _0024zED(int p1, int p2)
	{
		HashSet<int> hashSet = new HashSet<int>();
		WuDaoCupEntryInfo wuDaoCupEntryInfo = _0024Fgb._0024MmE(p1);
		if (wuDaoCupEntryInfo == null)
		{
			return hashSet;
		}
		foreach (RewardSlotKey rewardedSlot in wuDaoCupEntryInfo.RewardedSlots)
		{
			if (rewardedSlot.ProsperityId == p2)
			{
				hashSet.Add(rewardedSlot.Difficulty);
			}
		}
		return hashSet;
	}

	public int _0024ZED(int p1)
	{
		return _0024Fgb._0024PmE(p1);
	}

	public HashSet<int> _0024afD(int p1)
	{
		return _0024Fgb._0024MmE(p1)?.FinishedLevels;
	}

	public IEnumerable<WuDaoCupEntryInfo> _0024AfD()
	{
		return (_0024Fgb as IWuDaoCupDataContainer)?._0024tgD();
	}
}
