using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Gameplay;
using cfg.common;

namespace Model;

public class TipListData : IDisposable
{
	private ETipRefreshType _refreshType;

	private int _refreshId;

	private List<int> _tipCfgList;

	private int _curId;

	private uint _timerId;

	private bool _isTest;

	public TipListData(int refreshId, int latestTipId)
	{
		_refreshType = ETipRefreshType.None;
		_refreshId = refreshId;
		_tipCfgList = CollectionPool<List<int>, int>.Get();
		_curId = latestTipId;
		_timerId = 0u;
		SetTipConfig();
	}

	public void Dispose()
	{
		ClearTipData();
		DestroyTimer();
	}

	public List<string> GetTipInfo()
	{
		LoadTipSet loadTipSet = PbConfigManager.GetTables().TbLoadTipSet.Get(_refreshId);
		if (loadTipSet == null)
		{
			return null;
		}
		ETipRefreshOrder result = ETipRefreshOrder.None;
		if (Enum.TryParse<ETipRefreshOrder>(IntToStringCache.ToStringCached(loadTipSet.RefreshOrder), out result))
		{
			if (_isTest)
			{
				result = ETipRefreshOrder.Random;
			}
			int num = -1;
			switch (result)
			{
			case ETipRefreshOrder.Ascending:
				num = GetNextValueAscending();
				break;
			case ETipRefreshOrder.Descending:
				num = GetNextValueDescending();
				break;
			case ETipRefreshOrder.Random:
				num = GetNextValueRandom();
				break;
			default:
				throw new ArgumentOutOfRangeException("_refreshType", _refreshType, null);
			case ETipRefreshOrder.None:
				break;
			}
			LoadTipRes loadTipRes = PbConfigManager.GetTables().TbLoadTipRes.Get(num);
			string value = "";
			string value2 = "";
			if (loadTipRes != null)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)loadTipRes.TipTitle, out value);
				LocalizationManager.Instance.TryGetLanguage((ulong)loadTipRes.TipDetail, out value2);
			}
			List<string> list = CollectionPool<List<string>, string>.Get();
			list.Add(value);
			list.Add(value2);
			_curId = num;
			return list;
		}
		throw new ArgumentOutOfRangeException("_refreshType", _refreshType, null);
	}

	public int GetCurTipId()
	{
		return _curId;
	}

	private int GetNextValueAscending()
	{
		if (_curId == -1)
		{
			return _tipCfgList.get_Item(0);
		}
		int num = _tipCfgList.IndexOf(_curId);
		if (num == -1)
		{
			throw new ArgumentException("Current value not found in the list.");
		}
		num = (num + 1) % _tipCfgList.Count;
		return _tipCfgList.get_Item(num);
	}

	private int GetNextValueDescending()
	{
		if (_curId == -1)
		{
			return _tipCfgList.get_Item(_tipCfgList.Count - 1);
		}
		int num = _tipCfgList.IndexOf(_curId);
		if (num == -1)
		{
			throw new ArgumentException("Current value not found in the list.");
		}
		num = (num - 1 + _tipCfgList.Count) % _tipCfgList.Count;
		return _tipCfgList.get_Item(num);
	}

	private int GetNextValueRandom()
	{
		if (_tipCfgList.Count < 2)
		{
			return 0;
		}
		int num = _tipCfgList.IndexOf(_curId);
		Random random = new Random();
		int num2 = 0;
		do
		{
			num2 = random.Next(_tipCfgList.Count);
		}
		while (num2 == num);
		return _tipCfgList.get_Item(num2);
	}

	private void SetTipConfig()
	{
		if (_isTest)
		{
			_refreshId = 1;
		}
		LoadTipSet loadTipSet = PbConfigManager.GetTables().TbLoadTipSet.Get(_refreshId);
		if (loadTipSet != null)
		{
			if (!Enum.TryParse<ETipRefreshType>(IntToStringCache.ToStringCached(loadTipSet.RefreshType), out _refreshType))
			{
				throw new ArgumentOutOfRangeException("_refreshType", _refreshType, null);
			}
			InitTipList(loadTipSet.TipSubject);
			InitRefreshType();
		}
	}

	private void InitTipList(int subType)
	{
		foreach (LoadTipRes data in PbConfigManager.GetTables().TbLoadTipRes.DataList)
		{
			if (data.SubjectId == subType && !data.TipDisable)
			{
				_tipCfgList.Add(data.Id);
			}
		}
		_tipCfgList.Sort(SortTip);
	}

	private void InitRefreshType()
	{
		if (_isTest)
		{
			_refreshType = ETipRefreshType.OnClick;
		}
		switch (_refreshType)
		{
		case ETipRefreshType.OnOpen:
			Signals.Get<LoadingTipChanged>().Dispatch(GetTipInfo());
			break;
		case ETipRefreshType.OnClick:
			OnClick();
			break;
		case ETipRefreshType.TimeBased:
			OnTimeBased();
			break;
		default:
			throw new ArgumentOutOfRangeException("_refreshType", _refreshType, null);
		case ETipRefreshType.None:
		case ETipRefreshType.RowByRow:
			break;
		}
	}

	public void OnClick()
	{
		if (_tipCfgList.Count > 0 && _refreshType == ETipRefreshType.OnClick && (_timerId == 0 || !MonoSingleton<TimerManager>.Instance.CheckTimerValid(_timerId)))
		{
			LoadTipSet loadTipSet = PbConfigManager.GetTables().TbLoadTipSet.Get(_refreshId);
			if (loadTipSet != null)
			{
				_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(DestroyTimer, (_isTest || loadTipSet.RefreshParam.Count <= 0) ? MillisecondTOSecond(5000) : MillisecondTOSecond(loadTipSet.RefreshParam.get_Item(0)));
				Signals.Get<LoadingTipChanged>().Dispatch(GetTipInfo());
			}
		}
	}

	private void DestroyTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void OnTimeBased()
	{
		if (_tipCfgList.Count > 0)
		{
			LoadTipSet loadTipSet = PbConfigManager.GetTables().TbLoadTipSet.Get(_refreshId);
			if (loadTipSet != null)
			{
				_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeTimeCB, 0f, -1, (_isTest || loadTipSet.RefreshParam.Count <= 0) ? MillisecondTOSecond(5000) : MillisecondTOSecond(loadTipSet.RefreshParam.get_Item(0)));
			}
		}
	}

	private void OnTimeTimeCB()
	{
		Signals.Get<LoadingTipChanged>().Dispatch(GetTipInfo());
	}

	private float MillisecondTOSecond(int s = 0)
	{
		return (float)Math.Round((float)s / 1000f, 3);
	}

	private int SortTip(int a_id, int b_id)
	{
		int tipSort = PbConfigManager.GetTables().TbLoadTipRes.Get(a_id).TipSort;
		int tipSort2 = PbConfigManager.GetTables().TbLoadTipRes.Get(b_id).TipSort;
		return tipSort - tipSort2;
	}

	private void ClearTipData()
	{
		CollectionPool<List<int>, int>.Release(_tipCfgList);
	}
}
