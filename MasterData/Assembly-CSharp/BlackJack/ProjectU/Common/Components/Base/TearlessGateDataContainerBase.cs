using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateDataContainerBase : ITearlessGateDataContainerBase
{
	private TearlessGateDataSectionBase _0024vPb;

	public virtual void _0024qaD(TearlessGateDataSectionBase _1)
	{
		_0024vPb = _1;
	}

	public TearlessGateGameInfo _0024KcE()
	{
		return _0024vPb.GameInfo;
	}

	public int _0024lcE()
	{
		if (_0024vPb.GameInfo != null)
		{
			return _0024vPb.GameInfo.GameConfId;
		}
		return -1;
	}

	public void _0024LcE(TearlessGateGameInfo _1)
	{
		_0024vPb.GameInfo = _1;
		_0024vPb._0024scd();
	}

	public void _0024mcE(int _1)
	{
		if (_0024vPb.GameInfo != null)
		{
			_0024vPb.GameInfo.LevelGroupConfId = _1;
			_0024vPb._0024scd();
		}
	}

	public TearlessGateLevelInfo _0024McE()
	{
		if (_0024vPb.GameInfo == null)
		{
			return null;
		}
		return _0024ncE(_0024vPb.GameInfo.CurLevelIndex);
	}

	public TearlessGateLevelInfo _0024ncE(int _1)
	{
		if (_0024vPb.GameInfo == null || _1 < 0 || _1 >= _0024vPb.GameInfo.LevelInfos.Count)
		{
			return null;
		}
		return _0024vPb.GameInfo.LevelInfos.get_Item(_1);
	}

	public void _0024NcE(TearlessGateLevelInfo _1)
	{
		TearlessGateGameInfo gameInfo = _0024vPb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.LevelInfos.Clear();
			gameInfo.LevelInfos.Add(_1);
			gameInfo.CurLevelIndex = 0;
			_0024vPb._0024scd();
		}
	}

	public void _0024ocE(TearlessGateLevelInfo _1)
	{
		if (_0024vPb.GameInfo != null)
		{
			_0024vPb.GameInfo.LevelInfos.Add(_1);
			_0024vPb._0024scd();
		}
	}

	public int _0024OcE()
	{
		if (_0024vPb.GameInfo != null)
		{
			return _0024vPb.GameInfo.CurLevelIndex;
		}
		return -1;
	}

	public void _0024pcE(int _1)
	{
		if (_0024vPb.GameInfo != null && _1 >= 0 && _1 <= _0024vPb.GameInfo.LevelInfos.Count)
		{
			_0024vPb.GameInfo.CurLevelIndex = _1;
			_0024vPb._0024scd();
		}
	}

	public int _0024PcE()
	{
		return _0024KcE()?.Level ?? (-1);
	}

	public int _0024qcE()
	{
		return _0024KcE()?.TotalLevel ?? (-1);
	}

	public void _0024QcE(int _1)
	{
		if (_0024vPb.GameInfo != null)
		{
			_0024vPb.GameInfo.Level = _1;
			_0024vPb.GameInfo.TotalLevel++;
			_0024vPb._0024scd();
		}
	}

	public void _0024rcE(int _1, int _1)
	{
		if (_0024vPb.GameInfo != null)
		{
			if (!_0024vPb.GameInfo.Level2ExtraInfo.TryGetValue(_1, out var value))
			{
				value = new TearlessGateLevelExtraInfo();
				_0024vPb.GameInfo.Level2ExtraInfo.set_Item(_1, value);
			}
			value.ExtraEventIdList.Add(_1);
			_0024vPb._0024scd();
		}
	}

	public List<int> _0024RcE(int _1)
	{
		if (_0024vPb.GameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!_0024vPb.GameInfo.Level2ExtraInfo.TryGetValue(_1, out var value))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return value.ExtraEventIdList;
	}

	public HashSet<int> _0024scE()
	{
		if (_0024vPb.GameInfo != null)
		{
			return _0024vPb.GameInfo.DeadCharIds;
		}
		return new HashSet<int>();
	}

	public void _0024ScE(IEnumerable<int> _1)
	{
		if (_0024vPb.GameInfo == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024vPb.GameInfo.DeadCharIds.Remove(item);
		}
		_0024vPb._0024scd();
	}

	public void _0024tcE(IEnumerable<int> _1)
	{
		if (_0024vPb.GameInfo == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024vPb.GameInfo.DeadCharIds.Add(item);
		}
		_0024vPb._0024scd();
	}

	public int _0024TcE()
	{
		if (_0024vPb.GameInfo != null)
		{
			return _0024vPb.GameInfo.FatigueValue;
		}
		return 0;
	}

	public void _0024ucE(int _1)
	{
		if (_0024vPb.GameInfo != null)
		{
			_0024vPb.GameInfo.FatigueValue = _1;
			_0024vPb._0024scd();
		}
	}

	public int _0024UcE(int _1)
	{
		TearlessGateGameInfo gameInfo = _0024vPb.GameInfo;
		if (gameInfo == null)
		{
			return 0;
		}
		int fatigueValue = gameInfo.FatigueValue;
		gameInfo.FatigueValue += _1;
		gameInfo.FatigueValue = Math.Min(gameInfo.MaxFatigueValue, Math.Max(0, gameInfo.FatigueValue));
		_0024vPb._0024scd();
		return gameInfo.FatigueValue - fatigueValue;
	}

	public int _0024vcE()
	{
		return _0024vPb.WeeklyCompleteTimes;
	}

	public void _0024VcE(int _1)
	{
		_0024vPb.WeeklyCompleteTimes = _1;
		_0024vPb._0024scd();
	}

	public HashSet<int> _0024wcE()
	{
		return _0024vPb.WeeklyRewardIdxSet;
	}

	public void _0024WcE(int _1)
	{
		_0024vPb.WeeklyRewardIdxSet.Add(_1);
		_0024vPb._0024scd();
	}

	public void _0024xcE()
	{
		_0024vPb.WeeklyRewardIdxSet.Clear();
		_0024vPb._0024scd();
	}

	public void _0024XcE(List<int> _1)
	{
		if (_0024vPb.GameInfo != null)
		{
			_0024vPb.GameInfo.UsedBattleActiveItems = _1;
			_0024vPb._0024scd();
		}
	}

	public IEnumerable<int> _0024ycE()
	{
		if (_0024vPb.GameInfo != null)
		{
			return _0024vPb.GameInfo.UsedBattleActiveItems;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024YcE()
	{
		if (_0024vPb.GameInfo != null && _0024vPb.GameInfo.UsedBattleActiveItems.Count != 0)
		{
			_0024vPb.GameInfo.UsedBattleActiveItems.Clear();
			_0024vPb._0024scd();
		}
	}

	public bool _0024zcE()
	{
		return _0024McE()?.IsTriggerPerfectExplorationEvent ?? false;
	}

	public void _0024ZcE(bool _1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024McE();
		if (tearlessGateLevelInfo != null && tearlessGateLevelInfo.IsTriggerPerfectExplorationEvent != _1)
		{
			tearlessGateLevelInfo.IsTriggerPerfectExplorationEvent = _1;
			_0024vPb._0024scd();
		}
	}

	public TearlessGateGridInfo[,] _0024aCE()
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024McE();
		if (tearlessGateLevelInfo != null)
		{
			return tearlessGateLevelInfo.GridInfos;
		}
		return EnumerableEmptyRefs.EmptyTearlessGateGridInfos;
	}

	public TearlessGateGridInfo _0024ACE(Grid2D _1)
	{
		return _0024bCE(_1.X, _1.Y);
	}

	public TearlessGateGridInfo _0024bCE(int _1, int _1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024McE();
		if (tearlessGateLevelInfo == null || _1 < 0 || _1 >= tearlessGateLevelInfo.GridInfos.GetLength(0) || _1 < 0 || _1 >= tearlessGateLevelInfo.GridInfos.GetLength(1))
		{
			return null;
		}
		return tearlessGateLevelInfo.GridInfos[_1, _1];
	}

	public void _0024BCE(TearlessGateGridInfo _1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024McE();
		if (tearlessGateLevelInfo == null || _1.Pos.X < 0 || _1.Pos.X >= tearlessGateLevelInfo.GridInfos.GetLength(0) || _1.Pos.Y < 0 || _1.Pos.Y >= tearlessGateLevelInfo.GridInfos.GetLength(1))
		{
			DebugUtility._0024Pdb("SetGridInfo error index={0}", _1.Pos);
		}
		else
		{
			tearlessGateLevelInfo.GridInfos[_1.Pos.X, _1.Pos.Y] = _1;
			_0024vPb._0024scd();
		}
	}

	public void _0024cCE(Grid2D _1, TearlessGateGridState _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ACE(_1);
		if (tearlessGateGridInfo != null)
		{
			tearlessGateGridInfo.GridState = _1;
			tearlessGateGridInfo.StateParam = 0;
			_0024vPb._0024scd();
		}
	}

	public void _0024CCE(Grid2D _1, int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ACE(_1);
		if (tearlessGateGridInfo != null && tearlessGateGridInfo is TearlessGateChooseGridInfo tearlessGateChooseGridInfo)
		{
			tearlessGateChooseGridInfo.ChosenIdx = _1;
			_0024vPb._0024scd();
		}
	}

	public void _0024dCE(Grid2D _1, TearlessGateGridFlag _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ACE(_1);
		if (tearlessGateGridInfo != null)
		{
			tearlessGateGridInfo._0024xmb(_1);
			_0024vPb._0024scd();
		}
	}

	public void _0024DCE(Grid2D _1, TearlessGateGridFlag _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ACE(_1);
		if (tearlessGateGridInfo != null)
		{
			tearlessGateGridInfo._0024Xmb(_1);
			_0024vPb._0024scd();
		}
	}

	public bool _0024eCE(Grid2D _1, int _1, List<TearlessGateStoreItem> _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ACE(_1);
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
		_0024vPb._0024scd();
		return true;
	}

	public void _0024ECE(Grid2D _1, int _1, int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ACE(_1);
		if (tearlessGateGridInfo != null && tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo)
		{
			TearlessGateStoreItem tearlessGateStoreItem = tearlessGateRandomShopGridInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem2) => tearlessGateStoreItem2.Id == _1);
			if (tearlessGateStoreItem != null)
			{
				tearlessGateStoreItem.SellNum += _1;
				_0024vPb._0024scd();
			}
		}
	}

	public void _0024fCE(TearlessGateResidentShopInfo _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024KcE();
		if (tearlessGateGameInfo != null)
		{
			tearlessGateGameInfo.ResidentShopInfo = _1;
			_0024vPb._0024scd();
		}
	}

	public TearlessGateResidentShopInfo _0024FCE()
	{
		return _0024KcE()?.ResidentShopInfo;
	}

	public bool _0024gCE(List<TearlessGateStoreItem> _1)
	{
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024FCE();
		if (tearlessGateResidentShopInfo == null)
		{
			return false;
		}
		tearlessGateResidentShopInfo.RefreshNum++;
		tearlessGateResidentShopInfo.StoreItems.Clear();
		tearlessGateResidentShopInfo.StoreItems.AddRange(_1);
		_0024vPb._0024scd();
		return true;
	}

	public bool _0024GCE(int _1, int _1)
	{
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024FCE();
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
		_0024vPb._0024scd();
		return true;
	}

	public int _0024hCE(int _1)
	{
		if (_0024vPb.m_facultyIdToLevelDict.ContainsKey(_1))
		{
			return _0024vPb.m_facultyIdToLevelDict.get_Item(_1);
		}
		return 0;
	}

	public void _0024HCE(int _1, int _1)
	{
		_0024vPb.m_facultyIdToLevelDict.set_Item(_1, _1);
		_0024vPb._0024scd();
	}

	public Dictionary<int, int> _0024iCE()
	{
		return _0024vPb.m_facultyIdToLevelDict;
	}

	public void _0024ICE()
	{
		_0024vPb.m_facultyIdToLevelDict.Clear();
		_0024vPb._0024scd();
	}

	public void _0024jCE(TearlessGateStatType _1, int _1 = 1)
	{
		if (_0024vPb.GameInfo != null)
		{
			_0024vPb.GameInfo.StatInfo._0024KMb(_1, _1);
			_0024vPb._0024scd();
		}
	}

	public void _0024JCE(TearlessGateStatType _1, int _1, int _1 = 1)
	{
		if (_0024vPb.GameInfo != null)
		{
			_0024vPb.GameInfo.StatInfo._0024lMb(_1, _1, _1);
			_0024vPb._0024scd();
		}
	}

	public void _0024kCE(TearlessGateStatType _1, int _1)
	{
		if (_0024vPb.GameInfo != null)
		{
			_0024vPb.GameInfo.StatInfo._0024LMb(_1, _1);
			_0024vPb._0024scd();
		}
	}

	public void _0024KCE(TearlessGateStatType _1, int _1, int _1)
	{
		if (_0024vPb.GameInfo != null)
		{
			_0024vPb.GameInfo.StatInfo._0024mMb(_1, _1, _1);
			_0024vPb._0024scd();
		}
	}

	public int _0024lCE(TearlessGateStatType _1)
	{
		if (_0024vPb.GameInfo == null)
		{
			return 0;
		}
		return _0024vPb.GameInfo.StatInfo._0024MMb(_1);
	}

	public int _0024LCE(TearlessGateStatType _1, int _1)
	{
		if (_0024vPb.GameInfo == null)
		{
			return 0;
		}
		return _0024vPb.GameInfo.StatInfo._0024nMb(_1, _1);
	}

	public Dictionary<int, int> _0024mCE(TearlessGateStatType _1)
	{
		if (_0024vPb.GameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyDictionary;
		}
		return _0024vPb.GameInfo.StatInfo._0024NMb(_1);
	}

	public void _0024MCE(TearlessGateStatType _1, int _1 = 1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024KcE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024KMb(_1, _1);
			_0024vPb._0024scd();
		}
	}

	public void _0024nCE(TearlessGateStatType _1, int _1, int _1 = 1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024KcE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024lMb(_1, _1, _1);
			_0024vPb._0024scd();
		}
	}

	public void _0024NCE(TearlessGateStatType _1, int _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024KcE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024LMb(_1, _1);
			_0024vPb._0024scd();
		}
	}

	public void _0024oCE(TearlessGateStatType _1, int _1, int _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024KcE();
		if (tearlessGateGameInfo != null)
		{
			if (!tearlessGateGameInfo.LevelStatInfo.TryGetValue(tearlessGateGameInfo.CurLevelIndex, out var value))
			{
				value = new TearlessGateStatInfo();
				tearlessGateGameInfo.LevelStatInfo.Add(tearlessGateGameInfo.CurLevelIndex, value);
			}
			value._0024mMb(_1, _1, _1);
			_0024vPb._0024scd();
		}
	}

	public int _0024OCE(TearlessGateStatType _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024KcE();
		if (tearlessGateGameInfo == null || !tearlessGateGameInfo.LevelStatInfo.ContainsKey(tearlessGateGameInfo.CurLevelIndex))
		{
			return 0;
		}
		return tearlessGateGameInfo.LevelStatInfo.get_Item(tearlessGateGameInfo.CurLevelIndex)._0024MMb(_1);
	}

	public int _0024pCE(TearlessGateStatType _1, int _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024KcE();
		if (tearlessGateGameInfo == null || !tearlessGateGameInfo.LevelStatInfo.ContainsKey(tearlessGateGameInfo.CurLevelIndex))
		{
			return 0;
		}
		return tearlessGateGameInfo.LevelStatInfo.get_Item(tearlessGateGameInfo.CurLevelIndex)._0024nMb(_1, _1);
	}

	public Dictionary<int, int> _0024PCE(TearlessGateStatType _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024KcE();
		if (tearlessGateGameInfo == null || !tearlessGateGameInfo.LevelStatInfo.ContainsKey(tearlessGateGameInfo.CurLevelIndex))
		{
			return EnumerableEmptyRefs.EmptyDictionary;
		}
		return tearlessGateGameInfo.LevelStatInfo.get_Item(tearlessGateGameInfo.CurLevelIndex)._0024NMb(_1);
	}

	public void _0024qCE()
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024KcE();
		if (tearlessGateGameInfo != null)
		{
			tearlessGateGameInfo.LevelStatInfo.Clear();
			_0024vPb._0024scd();
		}
	}

	public void _0024QCE(Grid2D _1, int _1)
	{
		if (_0024ACE(_1) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			tearlessGateBattleGridInfo.BufIds.Add(_1);
			_0024vPb._0024scd();
		}
	}

	public void _0024rCE(Grid2D _1, int _1)
	{
		if (_0024ACE(_1) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			tearlessGateBattleGridInfo.BufIds.Remove(_1);
			_0024vPb._0024scd();
		}
	}

	public List<int> _0024RCE()
	{
		return _0024vPb.m_handbookCollectedItems;
	}

	public void _0024sCE(int _1)
	{
		if (!_0024vPb.m_handbookCollectedItems.Contains(_1))
		{
			_0024vPb.m_handbookCollectedItems.Add(_1);
			_0024vPb._0024scd();
		}
	}

	public List<int> _0024SCE()
	{
		return _0024vPb.m_handbookReceivedItems;
	}

	public void _0024tCE(int _1)
	{
		if (!_0024vPb.m_handbookReceivedItems.Contains(_1))
		{
			_0024vPb.m_handbookReceivedItems.Add(_1);
			_0024vPb._0024scd();
		}
	}

	public List<int> _0024TCE()
	{
		return _0024vPb.m_handbookReceivedSerieses;
	}

	public void _0024uCE(int _1)
	{
		if (!_0024vPb.m_handbookReceivedSerieses.Contains(_1))
		{
			_0024vPb.m_handbookReceivedSerieses.Add(_1);
			_0024vPb._0024scd();
		}
	}

	public List<int> _0024UCE(int _1)
	{
		List<int> value = null;
		if (_0024vPb.m_handbookReceivedChapters.TryGetValue(_1, out value))
		{
			return value;
		}
		return null;
	}

	public void _0024vCE(int _1, int _1)
	{
		List<int> value = null;
		if (!_0024vPb.m_handbookReceivedChapters.TryGetValue(_1, out value))
		{
			value = new List<int>();
			_0024vPb.m_handbookReceivedChapters.Add(_1, value);
		}
		if (!value.Contains(_1))
		{
			value.Add(_1);
			_0024vPb._0024scd();
		}
	}

	public List<int> _0024VCE()
	{
		if (_0024vPb.GameInfo != null)
		{
			return _0024vPb.GameInfo.UsedFaBaoList;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public int _0024wCE()
	{
		return _0024vPb.GameInfo?.FabaoEnergy ?? 0;
	}

	public void _0024WCE(int _1)
	{
		TearlessGateGameInfo gameInfo = _0024vPb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.FabaoEnergy = _1;
			_0024vPb._0024scd();
		}
	}

	public void _0024xCE(int _1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024McE();
		if (tearlessGateLevelInfo != null)
		{
			tearlessGateLevelInfo.BufIds.Add(_1);
			_0024vPb._0024scd();
		}
	}

	public void _0024XCE(int _1)
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024McE();
		if (tearlessGateLevelInfo != null)
		{
			tearlessGateLevelInfo.BufIds.Remove(_1);
			_0024vPb._0024scd();
		}
	}
}
