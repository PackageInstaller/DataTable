using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateDataContainerBase : ITearlessGateDataContainerBase
{
	private TearlessGateDataSectionBase _0024RSb;

	public virtual void _0024NfD(TearlessGateDataSectionBase _1)
	{
		_0024RSb = _1;
	}

	public TearlessGateGameInfo _0024tIE()
	{
		return _0024RSb.GameInfo;
	}

	public int _0024TIE()
	{
		if (_0024RSb.GameInfo != null)
		{
			return _0024RSb.GameInfo.GameConfId;
		}
		return -1;
	}

	public void _0024uIE(TearlessGateGameInfo _1)
	{
		_0024RSb.GameInfo = _1;
		_0024RSb._0024uGd();
	}

	public void _0024UIE(int _1)
	{
		if (_0024RSb.GameInfo != null)
		{
			_0024RSb.GameInfo.LevelGroupConfId = _1;
			_0024RSb._0024uGd();
		}
	}

	public TearlessGateLevelInfo _0024vIE()
	{
		if (_0024RSb.GameInfo == null)
		{
			return null;
		}
		return _0024VIE(_0024RSb.GameInfo.CurLevelIndex);
	}

	public TearlessGateLevelInfo _0024VIE(int _1)
	{
		if (_0024RSb.GameInfo == null || _1 < 0 || _1 >= _0024RSb.GameInfo.LevelInfos.Count)
		{
			return null;
		}
		return _0024RSb.GameInfo.LevelInfos.get_Item(_1);
	}

	public void _0024wIE(TearlessGateLevelInfo _1)
	{
		TearlessGateGameInfo gameInfo = _0024RSb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.LevelInfos.Clear();
			gameInfo.LevelInfos.Add(_1);
			gameInfo.CurLevelIndex = 0;
			_0024RSb._0024uGd();
		}
	}

	public void _0024WIE(TearlessGateLevelInfo _1)
	{
		if (_0024RSb.GameInfo != null)
		{
			_0024RSb.GameInfo.LevelInfos.Add(_1);
			_0024RSb._0024uGd();
		}
	}

	public int _0024xIE()
	{
		if (_0024RSb.GameInfo != null)
		{
			return _0024RSb.GameInfo.CurLevelIndex;
		}
		return -1;
	}

	public void _0024XIE(int _1)
	{
		if (_0024RSb.GameInfo != null && _1 >= 0 && _1 <= _0024RSb.GameInfo.LevelInfos.Count)
		{
			_0024RSb.GameInfo.CurLevelIndex = _1;
			_0024RSb._0024uGd();
		}
	}

	public int _0024yIE()
	{
		return _0024tIE()?.Level ?? (-1);
	}

	public int _0024YIE()
	{
		return _0024tIE()?.TotalLevel ?? (-1);
	}

	public void _0024zIE(int _1)
	{
		if (_0024RSb.GameInfo != null)
		{
			_0024RSb.GameInfo.Level = _1;
			_0024RSb.GameInfo.TotalLevel++;
			_0024RSb._0024uGd();
		}
	}

	public void _0024ZIE(int _1, int _1)
	{
		if (_0024RSb.GameInfo != null)
		{
			if (!_0024RSb.GameInfo.Level2ExtraInfo.TryGetValue(_1, out var value))
			{
				value = new TearlessGateLevelExtraInfo();
				_0024RSb.GameInfo.Level2ExtraInfo.set_Item(_1, value);
			}
			value.ExtraEventIdList.Add(_1);
			_0024RSb._0024uGd();
		}
	}

	public List<int> _0024ajE(int _1)
	{
		if (_0024RSb.GameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!_0024RSb.GameInfo.Level2ExtraInfo.TryGetValue(_1, out var value))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return value.ExtraEventIdList;
	}

	public HashSet<int> _0024AjE()
	{
		if (_0024RSb.GameInfo != null)
		{
			return _0024RSb.GameInfo.DeadCharIds;
		}
		return new HashSet<int>();
	}

	public void _0024bjE(IEnumerable<int> _1)
	{
		if (_0024RSb.GameInfo == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024RSb.GameInfo.DeadCharIds.Remove(item);
		}
		_0024RSb._0024uGd();
	}

	public void _0024BjE(IEnumerable<int> _1)
	{
		if (_0024RSb.GameInfo == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024RSb.GameInfo.DeadCharIds.Add(item);
		}
		_0024RSb._0024uGd();
	}

	public int _0024cjE()
	{
		if (_0024RSb.GameInfo != null)
		{
			return _0024RSb.GameInfo.FatigueValue;
		}
		return 0;
	}

	public void _0024CjE(int _1)
	{
		if (_0024RSb.GameInfo != null)
		{
			_0024RSb.GameInfo.FatigueValue = _1;
			_0024RSb._0024uGd();
		}
	}

	public int _0024djE(int _1)
	{
		TearlessGateGameInfo gameInfo = _0024RSb.GameInfo;
		if (gameInfo == null)
		{
			return 0;
		}
		int fatigueValue = gameInfo.FatigueValue;
		gameInfo.FatigueValue += _1;
		gameInfo.FatigueValue = Math.Min(gameInfo.MaxFatigueValue, Math.Max(0, gameInfo.FatigueValue));
		_0024RSb._0024uGd();
		return gameInfo.FatigueValue - fatigueValue;
	}

	public int _0024DjE()
	{
		return _0024RSb.WeeklyCompleteTimes;
	}

	public void _0024ejE(int _1)
	{
		_0024RSb.WeeklyCompleteTimes = _1;
		_0024RSb._0024uGd();
	}

	public HashSet<int> _0024EjE()
	{
		return _0024RSb.WeeklyRewardIdxSet;
	}

	public void _0024fjE(int _1)
	{
		_0024RSb.WeeklyRewardIdxSet.Add(_1);
		_0024RSb._0024uGd();
	}

	public void _0024FjE()
	{
		_0024RSb.WeeklyRewardIdxSet.Clear();
		_0024RSb._0024uGd();
	}

	public void _0024gjE(List<int> _1)
	{
		if (_0024RSb.GameInfo != null)
		{
			_0024RSb.GameInfo.UsedBattleActiveItems = _1;
			_0024RSb._0024uGd();
		}
	}

	public IEnumerable<int> _0024GjE()
	{
		if (_0024RSb.GameInfo != null)
		{
			return _0024RSb.GameInfo.UsedBattleActiveItems;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024hjE()
	{
		if (_0024RSb.GameInfo != null && _0024RSb.GameInfo.UsedBattleActiveItems.Count != 0)
		{
			_0024RSb.GameInfo.UsedBattleActiveItems.Clear();
			_0024RSb._0024uGd();
		}
	}

	public bool _0024HjE()
	{
		return _0024vIE()?.IsTriggerPerfectExplorationEvent ?? false;
	}

	public void _0024ijE(bool _1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024vIE();
		if (tearlessGateLevelInfo != null && tearlessGateLevelInfo.IsTriggerPerfectExplorationEvent != _1)
		{
			tearlessGateLevelInfo.IsTriggerPerfectExplorationEvent = _1;
			_0024RSb._0024uGd();
		}
	}

	public TearlessGateGridInfo[,] _0024IjE()
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024vIE();
		if (tearlessGateLevelInfo != null)
		{
			return tearlessGateLevelInfo.GridInfos;
		}
		return EnumerableEmptyRefs.EmptyTearlessGateGridInfos;
	}

	public TearlessGateGridInfo _0024jjE(Grid2D _1)
	{
		return _0024JjE(_1.X, _1.Y);
	}

	public TearlessGateGridInfo _0024JjE(int _1, int _1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024vIE();
		if (tearlessGateLevelInfo == null || _1 < 0 || _1 >= tearlessGateLevelInfo.GridInfos.GetLength(0) || _1 < 0 || _1 >= tearlessGateLevelInfo.GridInfos.GetLength(1))
		{
			return null;
		}
		return tearlessGateLevelInfo.GridInfos[_1, _1];
	}

	public void _0024kjE(TearlessGateGridInfo _1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024vIE();
		if (tearlessGateLevelInfo == null || _1.Pos.X < 0 || _1.Pos.X >= tearlessGateLevelInfo.GridInfos.GetLength(0) || _1.Pos.Y < 0 || _1.Pos.Y >= tearlessGateLevelInfo.GridInfos.GetLength(1))
		{
			DebugUtility._0024rdb("SetGridInfo error index={0}", _1.Pos);
		}
		else
		{
			tearlessGateLevelInfo.GridInfos[_1.Pos.X, _1.Pos.Y] = _1;
			_0024RSb._0024uGd();
		}
	}

	public void _0024KjE(Grid2D _1, TearlessGateGridState _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024jjE(_1);
		if (tearlessGateGridInfo != null)
		{
			tearlessGateGridInfo.GridState = _1;
			tearlessGateGridInfo.StateParam = 0;
			_0024RSb._0024uGd();
		}
	}

	public void _0024ljE(Grid2D _1, int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024jjE(_1);
		if (tearlessGateGridInfo != null && tearlessGateGridInfo is TearlessGateChooseGridInfo tearlessGateChooseGridInfo)
		{
			tearlessGateChooseGridInfo.ChosenIdx = _1;
			_0024RSb._0024uGd();
		}
	}

	public void _0024LjE(Grid2D _1, TearlessGateGridFlag _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024jjE(_1);
		if (tearlessGateGridInfo != null)
		{
			tearlessGateGridInfo._0024AMb(_1);
			_0024RSb._0024uGd();
		}
	}

	public void _0024mjE(Grid2D _1, TearlessGateGridFlag _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024jjE(_1);
		if (tearlessGateGridInfo != null)
		{
			tearlessGateGridInfo._0024bMb(_1);
			_0024RSb._0024uGd();
		}
	}

	public bool _0024MjE(Grid2D _1, int _1, List<TearlessGateStoreItem> _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024jjE(_1);
		if (tearlessGateGridInfo == null)
		{
			return false;
		}
		if (!(tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo))
		{
			return false;
		}
		tearlessGateRandomShopGridInfo.RandomRuleId = _1;
		tearlessGateRandomShopGridInfo.StoreItems = _1;
		_0024RSb._0024uGd();
		return true;
	}

	public void _0024njE(Grid2D _1, int _1, int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024jjE(_1);
		if (tearlessGateGridInfo != null && tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo)
		{
			TearlessGateStoreItem tearlessGateStoreItem = tearlessGateRandomShopGridInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem2) => tearlessGateStoreItem2.Id == _1);
			if (tearlessGateStoreItem != null)
			{
				tearlessGateStoreItem.SellNum += _1;
				_0024RSb._0024uGd();
			}
		}
	}

	public void _0024NjE(TearlessGateResidentShopInfo _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024tIE();
		if (tearlessGateGameInfo != null)
		{
			tearlessGateGameInfo.ResidentShopInfo = _1;
			_0024RSb._0024uGd();
		}
	}

	public TearlessGateResidentShopInfo _0024ojE()
	{
		return _0024tIE()?.ResidentShopInfo;
	}

	public bool _0024OjE(List<TearlessGateStoreItem> _1)
	{
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024ojE();
		if (tearlessGateResidentShopInfo == null)
		{
			return false;
		}
		tearlessGateResidentShopInfo.RefreshNum++;
		tearlessGateResidentShopInfo.StoreItems.Clear();
		tearlessGateResidentShopInfo.StoreItems.AddRange(_1);
		_0024RSb._0024uGd();
		return true;
	}

	public bool _0024pjE(int _1, int _1)
	{
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024ojE();
		if (tearlessGateResidentShopInfo == null)
		{
			return false;
		}
		TearlessGateStoreItem tearlessGateStoreItem = tearlessGateResidentShopInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem2) => tearlessGateStoreItem2.Id == _1);
		if (tearlessGateStoreItem == null)
		{
			return false;
		}
		tearlessGateStoreItem.SellNum += _1;
		_0024RSb._0024uGd();
		return true;
	}

	public int _0024PjE(int _1)
	{
		if (_0024RSb.m_facultyIdToLevelDict.ContainsKey(_1))
		{
			return _0024RSb.m_facultyIdToLevelDict.get_Item(_1);
		}
		return 0;
	}

	public void _0024qjE(int _1, int _1)
	{
		_0024RSb.m_facultyIdToLevelDict.set_Item(_1, _1);
		_0024RSb._0024uGd();
	}

	public Dictionary<int, int> _0024QjE()
	{
		return _0024RSb.m_facultyIdToLevelDict;
	}

	public void _0024rjE()
	{
		_0024RSb.m_facultyIdToLevelDict.Clear();
		_0024RSb._0024uGd();
	}

	public void _0024RjE(TearlessGateStatType _1, int _1 = 1)
	{
		if (_0024RSb.GameInfo != null)
		{
			_0024RSb.GameInfo.StatInfo._0024oMb(_1, _1);
			_0024RSb._0024uGd();
		}
	}

	public void _0024sjE(TearlessGateStatType _1, int _1, int _1 = 1)
	{
		if (_0024RSb.GameInfo != null)
		{
			_0024RSb.GameInfo.StatInfo._0024OMb(_1, _1, _1);
			_0024RSb._0024uGd();
		}
	}

	public void _0024SjE(TearlessGateStatType _1, int _1)
	{
		if (_0024RSb.GameInfo != null)
		{
			_0024RSb.GameInfo.StatInfo._0024pMb(_1, _1);
			_0024RSb._0024uGd();
		}
	}

	public void _0024tjE(TearlessGateStatType _1, int _1, int _1)
	{
		if (_0024RSb.GameInfo != null)
		{
			_0024RSb.GameInfo.StatInfo._0024PMb(_1, _1, _1);
			_0024RSb._0024uGd();
		}
	}

	public int _0024TjE(TearlessGateStatType _1)
	{
		if (_0024RSb.GameInfo == null)
		{
			return 0;
		}
		return _0024RSb.GameInfo.StatInfo._0024qMb(_1);
	}

	public int _0024ujE(TearlessGateStatType _1, int _1)
	{
		if (_0024RSb.GameInfo == null)
		{
			return 0;
		}
		return _0024RSb.GameInfo.StatInfo._0024QMb(_1, _1);
	}

	public Dictionary<int, int> _0024UjE(TearlessGateStatType _1)
	{
		if (_0024RSb.GameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyDictionary;
		}
		return _0024RSb.GameInfo.StatInfo._0024rMb(_1);
	}

	public void _0024vjE(TearlessGateStatType _1, int _1 = 1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024tIE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024oMb(_1, _1);
			_0024RSb._0024uGd();
		}
	}

	public void _0024VjE(TearlessGateStatType _1, int _1, int _1 = 1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024tIE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024OMb(_1, _1, _1);
			_0024RSb._0024uGd();
		}
	}

	public void _0024wjE(TearlessGateStatType _1, int _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024tIE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024pMb(_1, _1);
			_0024RSb._0024uGd();
		}
	}

	public void _0024WjE(TearlessGateStatType _1, int _1, int _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024tIE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024PMb(_1, _1, _1);
			_0024RSb._0024uGd();
		}
	}

	public int _0024xjE(TearlessGateStatType _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024tIE();
		if (tearlessGateGameInfo == null || !tearlessGateGameInfo.LevelStatInfo.ContainsKey(tearlessGateGameInfo.CurLevelIndex))
		{
			return 0;
		}
		return tearlessGateGameInfo.LevelStatInfo.get_Item(tearlessGateGameInfo.CurLevelIndex)._0024qMb(_1);
	}

	public int _0024XjE(TearlessGateStatType _1, int _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024tIE();
		if (tearlessGateGameInfo == null || !tearlessGateGameInfo.LevelStatInfo.ContainsKey(tearlessGateGameInfo.CurLevelIndex))
		{
			return 0;
		}
		return tearlessGateGameInfo.LevelStatInfo.get_Item(tearlessGateGameInfo.CurLevelIndex)._0024QMb(_1, _1);
	}

	public Dictionary<int, int> _0024yjE(TearlessGateStatType _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024tIE();
		if (tearlessGateGameInfo == null || !tearlessGateGameInfo.LevelStatInfo.ContainsKey(tearlessGateGameInfo.CurLevelIndex))
		{
			return EnumerableEmptyRefs.EmptyDictionary;
		}
		return tearlessGateGameInfo.LevelStatInfo.get_Item(tearlessGateGameInfo.CurLevelIndex)._0024rMb(_1);
	}

	public void _0024YjE()
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024tIE();
		if (tearlessGateGameInfo != null)
		{
			tearlessGateGameInfo.LevelStatInfo.Clear();
			_0024RSb._0024uGd();
		}
	}

	public void _0024zjE(Grid2D _1, int _1)
	{
		if (_0024jjE(_1) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			tearlessGateBattleGridInfo.BufIds.Add(_1);
			_0024RSb._0024uGd();
		}
	}

	public void _0024ZjE(Grid2D _1, int _1)
	{
		if (_0024jjE(_1) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			tearlessGateBattleGridInfo.BufIds.Remove(_1);
			_0024RSb._0024uGd();
		}
	}

	public List<int> _0024aJE()
	{
		return _0024RSb.m_handbookCollectedItems;
	}

	public void _0024AJE(int _1)
	{
		if (!_0024RSb.m_handbookCollectedItems.Contains(_1))
		{
			_0024RSb.m_handbookCollectedItems.Add(_1);
			_0024RSb._0024uGd();
		}
	}

	public List<int> _0024bJE()
	{
		return _0024RSb.m_handbookReceivedItems;
	}

	public void _0024BJE(int _1)
	{
		if (!_0024RSb.m_handbookReceivedItems.Contains(_1))
		{
			_0024RSb.m_handbookReceivedItems.Add(_1);
			_0024RSb._0024uGd();
		}
	}

	public List<int> _0024cJE()
	{
		return _0024RSb.m_handbookReceivedSerieses;
	}

	public void _0024CJE(int _1)
	{
		if (!_0024RSb.m_handbookReceivedSerieses.Contains(_1))
		{
			_0024RSb.m_handbookReceivedSerieses.Add(_1);
			_0024RSb._0024uGd();
		}
	}

	public List<int> _0024dJE(int _1)
	{
		List<int> value = null;
		if (_0024RSb.m_handbookReceivedChapters.TryGetValue(_1, out value))
		{
			return value;
		}
		return null;
	}

	public void _0024DJE(int _1, int _1)
	{
		List<int> value = null;
		if (!_0024RSb.m_handbookReceivedChapters.TryGetValue(_1, out value))
		{
			value = new List<int>();
			_0024RSb.m_handbookReceivedChapters.Add(_1, value);
		}
		if (!value.Contains(_1))
		{
			value.Add(_1);
			_0024RSb._0024uGd();
		}
	}

	public List<int> _0024eJE()
	{
		if (_0024RSb.GameInfo != null)
		{
			return _0024RSb.GameInfo.UsedFaBaoList;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public int _0024EJE()
	{
		return _0024RSb.GameInfo?.FabaoEnergy ?? 0;
	}

	public void _0024fJE(int _1)
	{
		TearlessGateGameInfo gameInfo = _0024RSb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.FabaoEnergy = _1;
			_0024RSb._0024uGd();
		}
	}

	public void _0024FJE(int _1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024vIE();
		if (tearlessGateLevelInfo != null)
		{
			tearlessGateLevelInfo.BufIds.Add(_1);
			_0024RSb._0024uGd();
		}
	}

	public void _0024gJE(int _1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024vIE();
		if (tearlessGateLevelInfo != null)
		{
			tearlessGateLevelInfo.BufIds.Remove(_1);
			_0024RSb._0024uGd();
		}
	}
}
