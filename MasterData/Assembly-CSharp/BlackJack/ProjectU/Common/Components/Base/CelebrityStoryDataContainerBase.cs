using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CelebrityStoryDataContainerBase : ICelebrityStoryDataContainerBase
{
	private CelebrityStoryDataSectionBase _0024sOb;

	public virtual void _0024dZd(CelebrityStoryDataSectionBase _1)
	{
		_0024sOb = _1;
	}

	public void _0024Roe(int _1)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024soe(_1);
		if (celebrityStoryEntryInfo != null && celebrityStoryEntryInfo.CurGameInfo != null)
		{
			celebrityStoryEntryInfo.CurGameInfo = null;
			_0024sOb._0024scd();
		}
	}

	public CelebrityStoryEntryInfo _0024soe(int _1)
	{
		_0024sOb.m_entryInfos.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024Soe(int _1)
	{
		_0024sOb.m_entryInfos.Remove(_1);
		_0024sOb._0024scd();
	}

	public CelebrityStoryGameInfo _0024toe(int _1)
	{
		return _0024soe(_1)?.CurGameInfo;
	}

	public void _0024Toe(int _1, CelebrityStoryGameInfo _1)
	{
		if (!_0024sOb.m_entryInfos.TryGetValue(_1, out var value))
		{
			value = new CelebrityStoryEntryInfo
			{
				EntryId = _1
			};
			_0024sOb.m_entryInfos.set_Item(_1, value);
		}
		value.CurGameInfo = _1;
		_0024sOb._0024scd();
	}

	public void _0024uoe(int _1, CelebrityStoryEventInfo _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024toe(_1);
		if (celebrityStoryGameInfo != null && _1 != null)
		{
			celebrityStoryGameInfo.EventHisInfos.Add(_1);
			_0024sOb._0024scd();
		}
	}

	public void _0024Uoe(int _1, CelebrifyStoryOriginPropType _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024toe(_1);
		if (celebrityStoryGameInfo == null || _1 == 0)
		{
			return;
		}
		int num = 0;
		if (celebrityStoryGameInfo._0024eFb(_1))
		{
			num = celebrityStoryGameInfo._0024EFb(_1) + _1;
			if (num < 0)
			{
				num = 0;
			}
		}
		else
		{
			num = celebrityStoryGameInfo._0024fFb(_1) + _1;
		}
		celebrityStoryGameInfo.CelebrityProps.set_Item((int)_1, num);
		_0024sOb._0024scd();
	}

	public void _0024voe(int _1, int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024toe(_1);
		if (celebrityStoryGameInfo != null && _1 != 0 && _1 > 0)
		{
			int value = 0;
			celebrityStoryGameInfo.EventGroupRates.TryGetValue(_1, out value);
			value += _1;
			celebrityStoryGameInfo.EventGroupRates.set_Item(_1, value);
			_0024sOb._0024scd();
		}
	}

	public void _0024Voe(int _1, int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024toe(_1);
		if (celebrityStoryGameInfo != null && _1 != 0 && _1 > 0)
		{
			int value = 0;
			celebrityStoryGameInfo.EventRates.TryGetValue(_1, out value);
			value += _1;
			celebrityStoryGameInfo.EventRates.set_Item(_1, value);
			_0024sOb._0024scd();
		}
	}

	public void _0024woe(int _1, int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024toe(_1);
		if (celebrityStoryGameInfo != null && _1 > 0 && _1 > 0 && celebrityStoryGameInfo.CurAge < _1)
		{
			celebrityStoryGameInfo.AgeForceEvents.set_Item(_1, _1);
			_0024sOb._0024scd();
		}
	}

	public void _0024Woe(int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024toe(_1);
		if (celebrityStoryGameInfo != null && _1 > 0)
		{
			celebrityStoryGameInfo.BackgroupPic = _1;
			_0024sOb._0024scd();
		}
	}

	public void _0024xoe(int _1, int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024toe(_1);
		if (celebrityStoryGameInfo != null && _1 > 0 && _1 > 0)
		{
			celebrityStoryGameInfo.SpineId = _1;
			celebrityStoryGameInfo.SpineGroupId = _1;
			_0024sOb._0024scd();
		}
	}

	public void _0024Xoe(int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024toe(_1);
		if (celebrityStoryGameInfo != null && _1 > 0)
		{
			celebrityStoryGameInfo.LastEndId = _1;
			_0024sOb._0024scd();
		}
	}

	public void _0024yoe(int _1, int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024toe(_1);
		if (celebrityStoryGameInfo != null && _1 > celebrityStoryGameInfo.CurAge)
		{
			celebrityStoryGameInfo.CurAge = _1;
			_0024sOb._0024scd();
		}
	}

	public bool _0024Yoe(int _1, CelebrifyStoryOriginPropType _1, int _1)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024soe(_1);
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
		_0024sOb._0024scd();
		return true;
	}

	public void _0024zoe(int _1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024toe(_1);
		if (celebrityStoryGameInfo != null)
		{
			CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024soe(_1);
			int value = 0;
			celebrityStoryEntryInfo.EndingTimes.TryGetValue(celebrityStoryGameInfo.LastEndId, out value);
			value++;
			celebrityStoryEntryInfo.EndingTimes.set_Item(celebrityStoryGameInfo.LastEndId, value);
			celebrityStoryEntryInfo.GameTimes++;
			celebrityStoryGameInfo.IsGameOver = true;
			_0024sOb._0024scd();
		}
	}

	public bool _0024Zoe(int _1, int _1)
	{
		return _0024soe(_1)?.UnlockOriginIds.Contains(_1) ?? false;
	}

	public void _0024aOe(int _1, int _1)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024soe(_1);
		if (celebrityStoryEntryInfo != null)
		{
			celebrityStoryEntryInfo.UnlockOriginIds.Add(_1);
			_0024sOb._0024scd();
		}
	}
}
