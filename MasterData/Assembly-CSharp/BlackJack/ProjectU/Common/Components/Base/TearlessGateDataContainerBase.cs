using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateDataContainerBase : ITearlessGateDataContainerBase
{
	private TearlessGateDataSectionBase _0024otb;

	public virtual void _0024PgD(TearlessGateDataSectionBase p1)
	{
		_0024otb = p1;
	}

	public TearlessGateGameInfo _0024JkE()
	{
		return _0024otb.GameInfo;
	}

	public int _0024kkE()
	{
		if (_0024otb.GameInfo != null)
		{
			return _0024otb.GameInfo.GameConfId;
		}
		return -1;
	}

	public void _0024KkE(TearlessGateGameInfo p1)
	{
		_0024otb.GameInfo = p1;
		_0024otb._0024wHd();
	}

	public void _0024lkE(int p1)
	{
		if (_0024otb.GameInfo != null)
		{
			_0024otb.GameInfo.LevelGroupConfId = p1;
			_0024otb._0024wHd();
		}
	}

	public TearlessGateLevelInfo _0024LkE()
	{
		if (_0024otb.GameInfo == null)
		{
			return null;
		}
		return _0024mkE(_0024otb.GameInfo.CurLevelIndex);
	}

	public TearlessGateLevelInfo _0024mkE(int p1)
	{
		if (_0024otb.GameInfo == null || p1 < 0 || p1 >= _0024otb.GameInfo.LevelInfos.Count)
		{
			return null;
		}
		return _0024otb.GameInfo.LevelInfos.get_Item(p1);
	}

	public void _0024MkE(TearlessGateLevelInfo p1)
	{
		TearlessGateGameInfo gameInfo = _0024otb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.LevelInfos.Clear();
			gameInfo.LevelInfos.Add(p1);
			gameInfo.CurLevelIndex = 0;
			_0024otb._0024wHd();
		}
	}

	public void _0024nkE(TearlessGateLevelInfo p1)
	{
		if (_0024otb.GameInfo != null)
		{
			_0024otb.GameInfo.LevelInfos.Add(p1);
			_0024otb._0024wHd();
		}
	}

	public int _0024NkE()
	{
		if (_0024otb.GameInfo != null)
		{
			return _0024otb.GameInfo.CurLevelIndex;
		}
		return -1;
	}

	public void _0024okE(int p1)
	{
		if (_0024otb.GameInfo != null && p1 >= 0 && p1 <= _0024otb.GameInfo.LevelInfos.Count)
		{
			_0024otb.GameInfo.CurLevelIndex = p1;
			_0024otb._0024wHd();
		}
	}

	public int _0024OkE()
	{
		return _0024JkE()?.Level ?? (-1);
	}

	public int _0024pkE()
	{
		return _0024JkE()?.TotalLevel ?? (-1);
	}

	public void _0024PkE(int p1)
	{
		if (_0024otb.GameInfo != null)
		{
			_0024otb.GameInfo.Level = p1;
			_0024otb.GameInfo.TotalLevel++;
			_0024otb._0024wHd();
		}
	}

	public void _0024qkE(int p1, int p2)
	{
		if (_0024otb.GameInfo != null)
		{
			if (!_0024otb.GameInfo.Level2ExtraInfo.TryGetValue(p1, out var value))
			{
				value = new TearlessGateLevelExtraInfo();
				_0024otb.GameInfo.Level2ExtraInfo.set_Item(p1, value);
			}
			value.ExtraEventIdList.Add(p2);
			_0024otb._0024wHd();
		}
	}

	public List<int> _0024QkE(int p1)
	{
		if (_0024otb.GameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!_0024otb.GameInfo.Level2ExtraInfo.TryGetValue(p1, out var value))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return value.ExtraEventIdList;
	}

	public HashSet<int> _0024rkE()
	{
		if (_0024otb.GameInfo != null)
		{
			return _0024otb.GameInfo.DeadCharIds;
		}
		return new HashSet<int>();
	}

	public void _0024RkE(IEnumerable<int> p1)
	{
		if (_0024otb.GameInfo == null)
		{
			return;
		}
		foreach (int item in p1)
		{
			_0024otb.GameInfo.DeadCharIds.Remove(item);
		}
		_0024otb._0024wHd();
	}

	public void _0024skE(IEnumerable<int> p1)
	{
		if (_0024otb.GameInfo == null)
		{
			return;
		}
		foreach (int item in p1)
		{
			_0024otb.GameInfo.DeadCharIds.Add(item);
		}
		_0024otb._0024wHd();
	}

	public int _0024SkE()
	{
		if (_0024otb.GameInfo != null)
		{
			return _0024otb.GameInfo.FatigueValue;
		}
		return 0;
	}

	public void _0024tkE(int p1)
	{
		if (_0024otb.GameInfo != null)
		{
			_0024otb.GameInfo.FatigueValue = p1;
			_0024otb._0024wHd();
		}
	}

	public int _0024TkE(int p1)
	{
		TearlessGateGameInfo gameInfo = _0024otb.GameInfo;
		if (gameInfo == null)
		{
			return 0;
		}
		int fatigueValue = gameInfo.FatigueValue;
		gameInfo.FatigueValue += p1;
		gameInfo.FatigueValue = Math.Min(gameInfo.MaxFatigueValue, Math.Max(0, gameInfo.FatigueValue));
		_0024otb._0024wHd();
		return gameInfo.FatigueValue - fatigueValue;
	}

	public int _0024ukE()
	{
		return _0024otb.WeeklyCompleteTimes;
	}

	public void _0024UkE(int p1)
	{
		_0024otb.WeeklyCompleteTimes = p1;
		_0024otb._0024wHd();
	}

	public HashSet<int> _0024vkE()
	{
		return _0024otb.WeeklyRewardIdxSet;
	}

	public void _0024VkE(int p1)
	{
		_0024otb.WeeklyRewardIdxSet.Add(p1);
		_0024otb._0024wHd();
	}

	public void _0024wkE()
	{
		_0024otb.WeeklyRewardIdxSet.Clear();
		_0024otb._0024wHd();
	}

	public void _0024WkE(List<int> p1)
	{
		if (_0024otb.GameInfo != null)
		{
			_0024otb.GameInfo.UsedBattleActiveItems = p1;
			_0024otb._0024wHd();
		}
	}

	public IEnumerable<int> _0024xkE()
	{
		if (_0024otb.GameInfo != null)
		{
			return _0024otb.GameInfo.UsedBattleActiveItems;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024XkE()
	{
		if (_0024otb.GameInfo != null && _0024otb.GameInfo.UsedBattleActiveItems.Count != 0)
		{
			_0024otb.GameInfo.UsedBattleActiveItems.Clear();
			_0024otb._0024wHd();
		}
	}

	public bool _0024ykE()
	{
		return _0024LkE()?.IsTriggerPerfectExplorationEvent ?? false;
	}

	public void _0024YkE(bool p1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024LkE();
		if (tearlessGateLevelInfo != null && tearlessGateLevelInfo.IsTriggerPerfectExplorationEvent != p1)
		{
			tearlessGateLevelInfo.IsTriggerPerfectExplorationEvent = p1;
			_0024otb._0024wHd();
		}
	}

	public TearlessGateGridInfo[,] _0024zkE()
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024LkE();
		if (tearlessGateLevelInfo != null)
		{
			return tearlessGateLevelInfo.GridInfos;
		}
		return EnumerableEmptyRefs.EmptyTearlessGateGridInfos;
	}

	public TearlessGateGridInfo _0024ZkE(Grid2D p1)
	{
		return _0024aKE(p1.X, p1.Y);
	}

	public TearlessGateGridInfo _0024aKE(int p1, int p2)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024LkE();
		if (tearlessGateLevelInfo == null || p1 < 0 || p1 >= tearlessGateLevelInfo.GridInfos.GetLength(0) || p2 < 0 || p2 >= tearlessGateLevelInfo.GridInfos.GetLength(1))
		{
			return null;
		}
		return tearlessGateLevelInfo.GridInfos[p1, p2];
	}

	public void _0024AKE(TearlessGateGridInfo p1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024LkE();
		if (tearlessGateLevelInfo == null || p1.Pos.X < 0 || p1.Pos.X >= tearlessGateLevelInfo.GridInfos.GetLength(0) || p1.Pos.Y < 0 || p1.Pos.Y >= tearlessGateLevelInfo.GridInfos.GetLength(1))
		{
			DebugUtility._0024WDb("SetGridInfo error index={0}", p1.Pos);
		}
		else
		{
			tearlessGateLevelInfo.GridInfos[p1.Pos.X, p1.Pos.Y] = p1;
			_0024otb._0024wHd();
		}
	}

	public void _0024bKE(Grid2D p1, TearlessGateGridState p2)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZkE(p1);
		if (tearlessGateGridInfo != null)
		{
			tearlessGateGridInfo.GridState = p2;
			tearlessGateGridInfo.StateParam = 0;
			_0024otb._0024wHd();
		}
	}

	public void _0024BKE(Grid2D p1, int p2)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZkE(p1);
		if (tearlessGateGridInfo != null && tearlessGateGridInfo is TearlessGateChooseGridInfo tearlessGateChooseGridInfo)
		{
			tearlessGateChooseGridInfo.ChosenIdx = p2;
			_0024otb._0024wHd();
		}
	}

	public void _0024cKE(Grid2D p1, TearlessGateGridFlag p2)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZkE(p1);
		if (tearlessGateGridInfo != null)
		{
			tearlessGateGridInfo._0024Gnb(p2);
			_0024otb._0024wHd();
		}
	}

	public void _0024CKE(Grid2D p1, TearlessGateGridFlag p2)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZkE(p1);
		if (tearlessGateGridInfo != null)
		{
			tearlessGateGridInfo._0024hnb(p2);
			_0024otb._0024wHd();
		}
	}

	public bool _0024dKE(Grid2D p1, int p2, List<TearlessGateStoreItem> p3)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZkE(p1);
		if (tearlessGateGridInfo == null)
		{
			return false;
		}
		if (!(tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo))
		{
			return false;
		}
		tearlessGateRandomShopGridInfo.RandomRuleId = p2;
		tearlessGateRandomShopGridInfo.StoreItems = p3;
		_0024otb._0024wHd();
		return true;
	}

	public void _0024DKE(Grid2D p1, int p2, int p3)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZkE(p1);
		if (tearlessGateGridInfo != null && tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo)
		{
			TearlessGateStoreItem tearlessGateStoreItem = tearlessGateRandomShopGridInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem2) => tearlessGateStoreItem2.Id == p2);
			if (tearlessGateStoreItem != null)
			{
				tearlessGateStoreItem.SellNum += p3;
				_0024otb._0024wHd();
			}
		}
	}

	public void _0024eKE(TearlessGateResidentShopInfo p1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024JkE();
		if (tearlessGateGameInfo != null)
		{
			tearlessGateGameInfo.ResidentShopInfo = p1;
			_0024otb._0024wHd();
		}
	}

	public TearlessGateResidentShopInfo _0024EKE()
	{
		return _0024JkE()?.ResidentShopInfo;
	}

	public bool _0024fKE(List<TearlessGateStoreItem> p1)
	{
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024EKE();
		if (tearlessGateResidentShopInfo == null)
		{
			return false;
		}
		tearlessGateResidentShopInfo.RefreshNum++;
		tearlessGateResidentShopInfo.StoreItems.Clear();
		tearlessGateResidentShopInfo.StoreItems.AddRange(p1);
		_0024otb._0024wHd();
		return true;
	}

	public bool _0024FKE(int p1, int p2)
	{
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024EKE();
		if (tearlessGateResidentShopInfo == null)
		{
			return false;
		}
		TearlessGateStoreItem tearlessGateStoreItem = tearlessGateResidentShopInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem2) => tearlessGateStoreItem2.Id == p1);
		if (tearlessGateStoreItem == null)
		{
			return false;
		}
		tearlessGateStoreItem.SellNum += p2;
		_0024otb._0024wHd();
		return true;
	}

	public int _0024gKE(int p1)
	{
		if (_0024otb.m_facultyIdToLevelDict.ContainsKey(p1))
		{
			return _0024otb.m_facultyIdToLevelDict.get_Item(p1);
		}
		return 0;
	}

	public void _0024GKE(int p1, int p2)
	{
		_0024otb.m_facultyIdToLevelDict.set_Item(p1, p2);
		_0024otb._0024wHd();
	}

	public Dictionary<int, int> _0024hKE()
	{
		return _0024otb.m_facultyIdToLevelDict;
	}

	public void _0024HKE()
	{
		_0024otb.m_facultyIdToLevelDict.Clear();
		_0024otb._0024wHd();
	}

	public void _0024iKE(TearlessGateStatType p1, int p2 = 1)
	{
		if (_0024otb.GameInfo != null)
		{
			_0024otb.GameInfo.StatInfo._0024unb(p1, p2);
			_0024otb._0024wHd();
		}
	}

	public void _0024IKE(TearlessGateStatType p1, int p2, int p3 = 1)
	{
		if (_0024otb.GameInfo != null)
		{
			_0024otb.GameInfo.StatInfo._0024Unb(p1, p2, p3);
			_0024otb._0024wHd();
		}
	}

	public void _0024jKE(TearlessGateStatType p1, int p2)
	{
		if (_0024otb.GameInfo != null)
		{
			_0024otb.GameInfo.StatInfo._0024vnb(p1, p2);
			_0024otb._0024wHd();
		}
	}

	public void _0024JKE(TearlessGateStatType p1, int p2, int p3)
	{
		if (_0024otb.GameInfo != null)
		{
			_0024otb.GameInfo.StatInfo._0024Vnb(p1, p2, p3);
			_0024otb._0024wHd();
		}
	}

	public int _0024kKE(TearlessGateStatType p1)
	{
		if (_0024otb.GameInfo == null)
		{
			return 0;
		}
		return _0024otb.GameInfo.StatInfo._0024wnb(p1);
	}

	public int _0024KKE(TearlessGateStatType p1, int p2)
	{
		if (_0024otb.GameInfo == null)
		{
			return 0;
		}
		return _0024otb.GameInfo.StatInfo._0024Wnb(p1, p2);
	}

	public Dictionary<int, int> _0024lKE(TearlessGateStatType p1)
	{
		if (_0024otb.GameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyDictionary;
		}
		return _0024otb.GameInfo.StatInfo._0024xnb(p1);
	}

	public void _0024LKE(TearlessGateStatType p1, int p2 = 1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024JkE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024unb(p1, p2);
			_0024otb._0024wHd();
		}
	}

	public void _0024mKE(TearlessGateStatType p1, int p2, int p3 = 1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024JkE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024Unb(p1, p2, p3);
			_0024otb._0024wHd();
		}
	}

	public void _0024MKE(TearlessGateStatType p1, int p2)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024JkE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024vnb(p1, p2);
			_0024otb._0024wHd();
		}
	}

	public void _0024nKE(TearlessGateStatType p1, int p2, int p3)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024JkE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024Vnb(p1, p2, p3);
			_0024otb._0024wHd();
		}
	}

	public int _0024NKE(TearlessGateStatType p1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024JkE();
		if (tearlessGateGameInfo == null || !tearlessGateGameInfo.LevelStatInfo.ContainsKey(tearlessGateGameInfo.CurLevelIndex))
		{
			return 0;
		}
		return tearlessGateGameInfo.LevelStatInfo.get_Item(tearlessGateGameInfo.CurLevelIndex)._0024wnb(p1);
	}

	public int _0024oKE(TearlessGateStatType p1, int p2)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024JkE();
		if (tearlessGateGameInfo == null || !tearlessGateGameInfo.LevelStatInfo.ContainsKey(tearlessGateGameInfo.CurLevelIndex))
		{
			return 0;
		}
		return tearlessGateGameInfo.LevelStatInfo.get_Item(tearlessGateGameInfo.CurLevelIndex)._0024Wnb(p1, p2);
	}

	public Dictionary<int, int> _0024OKE(TearlessGateStatType p1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024JkE();
		if (tearlessGateGameInfo == null || !tearlessGateGameInfo.LevelStatInfo.ContainsKey(tearlessGateGameInfo.CurLevelIndex))
		{
			return EnumerableEmptyRefs.EmptyDictionary;
		}
		return tearlessGateGameInfo.LevelStatInfo.get_Item(tearlessGateGameInfo.CurLevelIndex)._0024xnb(p1);
	}

	public void _0024pKE()
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024JkE();
		if (tearlessGateGameInfo != null)
		{
			tearlessGateGameInfo.LevelStatInfo.Clear();
			_0024otb._0024wHd();
		}
	}

	public void _0024PKE(Grid2D p1, int p2)
	{
		if (_0024ZkE(p1) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			tearlessGateBattleGridInfo.BufIds.Add(p2);
			_0024otb._0024wHd();
		}
	}

	public void _0024qKE(Grid2D p1, int p2)
	{
		if (_0024ZkE(p1) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			tearlessGateBattleGridInfo.BufIds.Remove(p2);
			_0024otb._0024wHd();
		}
	}

	public List<int> _0024QKE()
	{
		return _0024otb.m_handbookCollectedItems;
	}

	public void _0024rKE(int p1)
	{
		if (!_0024otb.m_handbookCollectedItems.Contains(p1))
		{
			_0024otb.m_handbookCollectedItems.Add(p1);
			_0024otb._0024wHd();
		}
	}

	public List<int> _0024RKE()
	{
		return _0024otb.m_handbookReceivedItems;
	}

	public void _0024sKE(int p1)
	{
		if (!_0024otb.m_handbookReceivedItems.Contains(p1))
		{
			_0024otb.m_handbookReceivedItems.Add(p1);
			_0024otb._0024wHd();
		}
	}

	public List<int> _0024SKE()
	{
		return _0024otb.m_handbookReceivedSerieses;
	}

	public void _0024tKE(int p1)
	{
		if (!_0024otb.m_handbookReceivedSerieses.Contains(p1))
		{
			_0024otb.m_handbookReceivedSerieses.Add(p1);
			_0024otb._0024wHd();
		}
	}

	public List<int> _0024TKE(int p1)
	{
		List<int> value = null;
		if (_0024otb.m_handbookReceivedChapters.TryGetValue(p1, out value))
		{
			return value;
		}
		return null;
	}

	public void _0024uKE(int p1, int p2)
	{
		List<int> value = null;
		if (!_0024otb.m_handbookReceivedChapters.TryGetValue(p1, out value))
		{
			value = new List<int>();
			_0024otb.m_handbookReceivedChapters.Add(p1, value);
		}
		if (!value.Contains(p2))
		{
			value.Add(p2);
			_0024otb._0024wHd();
		}
	}

	public List<int> _0024UKE()
	{
		if (_0024otb.GameInfo != null)
		{
			return _0024otb.GameInfo.UsedFaBaoList;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public int _0024vKE()
	{
		return _0024otb.GameInfo?.FabaoEnergy ?? 0;
	}

	public void _0024VKE(int p1)
	{
		TearlessGateGameInfo gameInfo = _0024otb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.FabaoEnergy = p1;
			_0024otb._0024wHd();
		}
	}

	public void _0024wKE(int p1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024LkE();
		if (tearlessGateLevelInfo != null)
		{
			tearlessGateLevelInfo.BufIds.Add(p1);
			_0024otb._0024wHd();
		}
	}

	public void _0024WKE(int p1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024LkE();
		if (tearlessGateLevelInfo != null)
		{
			tearlessGateLevelInfo.BufIds.Remove(p1);
			_0024otb._0024wHd();
		}
	}
}
