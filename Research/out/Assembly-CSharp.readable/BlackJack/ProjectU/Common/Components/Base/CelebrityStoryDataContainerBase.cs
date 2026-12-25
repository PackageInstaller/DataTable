using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CelebrityStoryDataContainerBase : ICelebrityStoryDataContainerBase
{
	private CelebrityStoryDataSectionBase _0024lsb;

	public virtual void _0024CFD(CelebrityStoryDataSectionBase p1)
	{
		_0024lsb = p1;
	}

	public void _0024Awe(int p1)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024bwe(p1);
		if (celebrityStoryEntryInfo != null && celebrityStoryEntryInfo.CurGameInfo != null)
		{
			celebrityStoryEntryInfo.CurGameInfo = null;
			_0024lsb._0024wHd();
		}
	}

	public CelebrityStoryEntryInfo _0024bwe(int p1)
	{
		_0024lsb.m_entryInfos.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024Bwe(int p1)
	{
		_0024lsb.m_entryInfos.Remove(p1);
		_0024lsb._0024wHd();
	}

	public CelebrityStoryGameInfo _0024cwe(int p1)
	{
		return _0024bwe(p1)?.CurGameInfo;
	}

	public void _0024Cwe(int p1, CelebrityStoryGameInfo p2)
	{
		if (!_0024lsb.m_entryInfos.TryGetValue(p1, out var value))
		{
			value = new CelebrityStoryEntryInfo
			{
				EntryId = p1
			};
			_0024lsb.m_entryInfos.set_Item(p1, value);
		}
		value.CurGameInfo = p2;
		_0024lsb._0024wHd();
	}

	public void _0024dwe(int p1, CelebrityStoryEventInfo p2)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024cwe(p1);
		if (celebrityStoryGameInfo != null && p2 != null)
		{
			celebrityStoryGameInfo.EventHisInfos.Add(p2);
			_0024lsb._0024wHd();
		}
	}

	public void _0024Dwe(int p1, CelebrifyStoryOriginPropType p2, int p3)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024cwe(p1);
		if (celebrityStoryGameInfo == null || p3 == 0)
		{
			return;
		}
		int num = 0;
		if (celebrityStoryGameInfo._0024Lgb(p2))
		{
			num = celebrityStoryGameInfo._0024mgb(p2) + p3;
			if (num < 0)
			{
				num = 0;
			}
		}
		else
		{
			num = celebrityStoryGameInfo._0024Mgb(p2) + p3;
		}
		celebrityStoryGameInfo.CelebrityProps.set_Item((int)p2, num);
		_0024lsb._0024wHd();
	}

	public void _0024ewe(int p1, int p2, int p3)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024cwe(p1);
		if (celebrityStoryGameInfo != null && p3 != 0 && p2 > 0)
		{
			int value = 0;
			celebrityStoryGameInfo.EventGroupRates.TryGetValue(p2, out value);
			value += p3;
			celebrityStoryGameInfo.EventGroupRates.set_Item(p2, value);
			_0024lsb._0024wHd();
		}
	}

	public void _0024Ewe(int p1, int p2, int p3)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024cwe(p1);
		if (celebrityStoryGameInfo != null && p3 != 0 && p2 > 0)
		{
			int value = 0;
			celebrityStoryGameInfo.EventRates.TryGetValue(p2, out value);
			value += p3;
			celebrityStoryGameInfo.EventRates.set_Item(p2, value);
			_0024lsb._0024wHd();
		}
	}

	public void _0024fwe(int p1, int p2, int p3)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024cwe(p1);
		if (celebrityStoryGameInfo != null && p2 > 0 && p3 > 0 && celebrityStoryGameInfo.CurAge < p2)
		{
			celebrityStoryGameInfo.AgeForceEvents.set_Item(p2, p3);
			_0024lsb._0024wHd();
		}
	}

	public void _0024Fwe(int p1, int p2)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024cwe(p1);
		if (celebrityStoryGameInfo != null && p2 > 0)
		{
			celebrityStoryGameInfo.BackgroupPic = p2;
			_0024lsb._0024wHd();
		}
	}

	public void _0024gwe(int p1, int p2, int p3)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024cwe(p1);
		if (celebrityStoryGameInfo != null && p3 > 0 && p2 > 0)
		{
			celebrityStoryGameInfo.SpineId = p3;
			celebrityStoryGameInfo.SpineGroupId = p2;
			_0024lsb._0024wHd();
		}
	}

	public void _0024Gwe(int p1, int p2)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024cwe(p1);
		if (celebrityStoryGameInfo != null && p2 > 0)
		{
			celebrityStoryGameInfo.LastEndId = p2;
			_0024lsb._0024wHd();
		}
	}

	public void _0024hwe(int p1, int p2)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024cwe(p1);
		if (celebrityStoryGameInfo != null && p2 > celebrityStoryGameInfo.CurAge)
		{
			celebrityStoryGameInfo.CurAge = p2;
			_0024lsb._0024wHd();
		}
	}

	public bool _0024Hwe(int p1, CelebrifyStoryOriginPropType p2, int p3)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024bwe(p1);
		if (celebrityStoryEntryInfo == null || p3 <= 0)
		{
			return false;
		}
		int value = 0;
		celebrityStoryEntryInfo.HisHighScore.TryGetValue((int)p2, out value);
		if (p3 <= value)
		{
			return false;
		}
		celebrityStoryEntryInfo.HisHighScore.set_Item((int)p2, p3);
		_0024lsb._0024wHd();
		return true;
	}

	public void _0024iwe(int p1)
	{
		CelebrityStoryGameInfo celebrityStoryGameInfo = _0024cwe(p1);
		if (celebrityStoryGameInfo != null)
		{
			CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024bwe(p1);
			int value = 0;
			celebrityStoryEntryInfo.EndingTimes.TryGetValue(celebrityStoryGameInfo.LastEndId, out value);
			value++;
			celebrityStoryEntryInfo.EndingTimes.set_Item(celebrityStoryGameInfo.LastEndId, value);
			celebrityStoryEntryInfo.GameTimes++;
			celebrityStoryGameInfo.IsGameOver = true;
			_0024lsb._0024wHd();
		}
	}

	public bool _0024Iwe(int p1, int p2)
	{
		return _0024bwe(p1)?.UnlockOriginIds.Contains(p2) ?? false;
	}

	public void _0024jwe(int p1, int p2)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _0024bwe(p1);
		if (celebrityStoryEntryInfo != null)
		{
			celebrityStoryEntryInfo.UnlockOriginIds.Add(p2);
			_0024lsb._0024wHd();
		}
	}
}
