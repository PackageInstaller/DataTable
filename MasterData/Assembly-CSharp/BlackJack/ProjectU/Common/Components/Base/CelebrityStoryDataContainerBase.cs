using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CelebrityStoryDataContainerBase : ICelebrityStoryDataContainerBase
{
	private CelebrityStoryDataSectionBase _0024ORb;

	public virtual void _0024AED(CelebrityStoryDataSectionBase _1)
	{
		_0024ORb = _1;
	}

	public void _0024LUe(int _1)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024mUe(_1);
		if (celebrityStoryEntryInfo != null && celebrityStoryEntryInfo.CurGameInfo != null)
		{
			celebrityStoryEntryInfo.CurGameInfo = null;
			_0024ORb._0024uGd();
		}
	}

	public CelebrityStoryEntryInfo _0024mUe(int _1)
	{
		_0024ORb.m_entryInfos.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024MUe(int _1)
	{
		_0024ORb.m_entryInfos.Remove(_1);
		_0024ORb._0024uGd();
	}

	public CelebrityStoryGameInfo _0024nUe(int _1)
	{
		return _0024mUe(_1)?.CurGameInfo;
	}

	public void _0024NUe(int _1, CelebrityStoryGameInfo _1)
	{
		if (!_0024ORb.m_entryInfos.TryGetValue(_1, out var value))
		{
			value = new CelebrityStoryEntryInfo
			{
				EntryId = _1
			};
			_0024ORb.m_entryInfos.set_Item(_1, value);
		}
		value.CurGameInfo = _1;
		_0024ORb._0024uGd();
	}

	public void _0024oUe(int _1, CelebrityStoryEventInfo _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024nUe(_1);
		if (celebrityStoryGameInfo != null && _1 != null)
		{
			celebrityStoryGameInfo.EventHisInfos.Add(_1);
			_0024ORb._0024uGd();
		}
	}

	public void _0024OUe(int _1, CelebrifyStoryOriginPropType _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024nUe(_1);
		if (celebrityStoryGameInfo == null || _1 == 0)
		{
			return;
		}
		int num = 0;
		if (celebrityStoryGameInfo._0024FFb(_1))
		{
			num = celebrityStoryGameInfo._0024gFb(_1) + _1;
			if (num < 0)
			{
				num = 0;
			}
		}
		else
		{
			num = celebrityStoryGameInfo._0024GFb(_1) + _1;
		}
		celebrityStoryGameInfo.CelebrityProps.set_Item((int)_1, num);
		_0024ORb._0024uGd();
	}

	public void _0024pUe(int _1, int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024nUe(_1);
		if (celebrityStoryGameInfo != null && _1 != 0 && _1 > 0)
		{
			int value = 0;
			celebrityStoryGameInfo.EventGroupRates.TryGetValue(_1, out value);
			value += _1;
			celebrityStoryGameInfo.EventGroupRates.set_Item(_1, value);
			_0024ORb._0024uGd();
		}
	}

	public void _0024PUe(int _1, int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024nUe(_1);
		if (celebrityStoryGameInfo != null && _1 != 0 && _1 > 0)
		{
			int value = 0;
			celebrityStoryGameInfo.EventRates.TryGetValue(_1, out value);
			value += _1;
			celebrityStoryGameInfo.EventRates.set_Item(_1, value);
			_0024ORb._0024uGd();
		}
	}

	public void _0024qUe(int _1, int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024nUe(_1);
		if (celebrityStoryGameInfo != null && _1 > 0 && _1 > 0 && celebrityStoryGameInfo.CurAge < _1)
		{
			celebrityStoryGameInfo.AgeForceEvents.set_Item(_1, _1);
			_0024ORb._0024uGd();
		}
	}

	public void _0024QUe(int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024nUe(_1);
		if (celebrityStoryGameInfo != null && _1 > 0)
		{
			celebrityStoryGameInfo.BackgroupPic = _1;
			_0024ORb._0024uGd();
		}
	}

	public void _0024rUe(int _1, int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024nUe(_1);
		if (celebrityStoryGameInfo != null && _1 > 0 && _1 > 0)
		{
			celebrityStoryGameInfo.SpineId = _1;
			celebrityStoryGameInfo.SpineGroupId = _1;
			_0024ORb._0024uGd();
		}
	}

	public void _0024RUe(int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024nUe(_1);
		if (celebrityStoryGameInfo != null && _1 > 0)
		{
			celebrityStoryGameInfo.LastEndId = _1;
			_0024ORb._0024uGd();
		}
	}

	public void _0024sUe(int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024nUe(_1);
		if (celebrityStoryGameInfo != null && _1 > celebrityStoryGameInfo.CurAge)
		{
			celebrityStoryGameInfo.CurAge = _1;
			_0024ORb._0024uGd();
		}
	}

	public bool _0024SUe(int _1, CelebrifyStoryOriginPropType _1, int _1)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024mUe(_1);
		if (celebrityStoryEntryInfo == null || _1 <= 0)
		{
			return false;
		}
		int value = 0;
		celebrityStoryEntryInfo.HisHighScore.TryGetValue((int)_1, out value);
		if (_1 <= value)
		{
			return false;
		}
		celebrityStoryEntryInfo.HisHighScore.set_Item((int)_1, _1);
		_0024ORb._0024uGd();
		return true;
	}

	public void _0024tUe(int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024nUe(_1);
		if (celebrityStoryGameInfo != null)
		{
			CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024mUe(_1);
			int value = 0;
			celebrityStoryEntryInfo.EndingTimes.TryGetValue(celebrityStoryGameInfo.LastEndId, out value);
			value++;
			celebrityStoryEntryInfo.EndingTimes.set_Item(celebrityStoryGameInfo.LastEndId, value);
			celebrityStoryEntryInfo.GameTimes++;
			celebrityStoryGameInfo.IsGameOver = true;
			_0024ORb._0024uGd();
		}
	}

	public bool _0024TUe(int _1, int _1)
	{
		return _0024mUe(_1)?.UnlockOriginIds.Contains(_1) ?? false;
	}

	public void _0024uUe(int _1, int _1)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024mUe(_1);
		if (celebrityStoryEntryInfo != null)
		{
			celebrityStoryEntryInfo.UnlockOriginIds.Add(_1);
			_0024ORb._0024uGd();
		}
	}
}
