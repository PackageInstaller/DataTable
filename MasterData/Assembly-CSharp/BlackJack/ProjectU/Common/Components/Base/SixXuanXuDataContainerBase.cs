using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SixXuanXuDataContainerBase : ISixXuanXuDataContainerBase
{
	protected SixXuanXuDataSectionBase m_dsBase;

	public virtual void _0024DfD(SixXuanXuDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public SixXuanXuEntryInfo _0024whE(int _1)
	{
		if (!m_dsBase.m_entryInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024WhE(int _1)
	{
		if (m_dsBase.m_entryInfos.ContainsKey(_1))
		{
			return false;
		}
		m_dsBase.m_entryInfos.set_Item(_1, new SixXuanXuEntryInfo
		{
			EntryId = _1
		});
		m_dsBase._0024uGd();
		return true;
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024xhE()
	{
		return m_dsBase.m_entryInfos.Values;
	}

	public bool _0024XhE(int _1)
	{
		return m_dsBase.m_entryInfos.ContainsKey(_1);
	}

	public SixXuanXuLevelRecordInfo _0024yhE(int _1, int _1)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo == null)
		{
			return null;
		}
		if (!sixXuanXuEntryInfo.LevelRecords.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024YhE(int _1, int _1)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo == null)
		{
			return false;
		}
		if (sixXuanXuEntryInfo.LevelRecords.TryGetValue(_1, out var _))
		{
			return false;
		}
		sixXuanXuEntryInfo.LevelRecords.set_Item(_1, new SixXuanXuLevelRecordInfo
		{
			LevelId = _1
		});
		m_dsBase._0024uGd();
		return true;
	}

	public bool _0024zhE(int _1, int _1)
	{
		return _0024whE(_1)?.CompletedLevelIds.Contains(_1) ?? false;
	}

	public void _0024ZhE(int _1, int _1)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo == null)
		{
			return;
		}
		SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = _0024yhE(_1, _1);
		if (sixXuanXuLevelRecordInfo == null)
		{
			if (!_0024YhE(_1, _1))
			{
				return;
			}
			sixXuanXuLevelRecordInfo = _0024yhE(_1, _1);
			if (sixXuanXuLevelRecordInfo == null)
			{
				return;
			}
		}
		sixXuanXuEntryInfo.CompletedLevelIds.Add(_1);
		sixXuanXuLevelRecordInfo.Completed = true;
		m_dsBase._0024uGd();
	}

	public void _0024aHE(int _1, int _1, SixXuanXuChallengeRecordInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo == null)
		{
			return;
		}
		SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = _0024yhE(_1, _1);
		if (sixXuanXuLevelRecordInfo == null)
		{
			if (!_0024YhE(_1, _1))
			{
				return;
			}
			sixXuanXuLevelRecordInfo = _0024yhE(_1, _1);
			if (sixXuanXuLevelRecordInfo == null)
			{
				return;
			}
		}
		sixXuanXuEntryInfo.CompletedLevelIds.Add(_1);
		sixXuanXuLevelRecordInfo.Completed = true;
		sixXuanXuLevelRecordInfo.ChallengeRecord = _1;
		m_dsBase._0024uGd();
	}

	public void _0024AHE(int _1, int _1)
	{
		SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = _0024yhE(_1, _1);
		if (sixXuanXuLevelRecordInfo != null && sixXuanXuLevelRecordInfo.ChallengeRecord != null)
		{
			sixXuanXuLevelRecordInfo.ChallengeRecord = null;
			m_dsBase._0024uGd();
		}
	}

	public void _0024bHE(int _1, SixXuanXuLevelRecordInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo != null)
		{
			sixXuanXuEntryInfo.LevelRecords.set_Item(_1.LevelId, _1);
			if (_1.Completed)
			{
				sixXuanXuEntryInfo.CompletedLevelIds.Add(_1.LevelId);
			}
			else
			{
				sixXuanXuEntryInfo.CompletedLevelIds.Remove(_1.LevelId);
			}
			m_dsBase._0024uGd();
		}
	}

	public void _0024BHE(int _1, IEnumerable<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo == null)
		{
			return;
		}
		bool flag = false;
		foreach (int item in _1)
		{
			if (item > 0)
			{
				flag |= sixXuanXuEntryInfo.UnlockedTalismanIds.Add(item);
			}
		}
		if (flag)
		{
			m_dsBase._0024uGd();
		}
	}

	public bool _0024cHE(int _1, int _1)
	{
		return _0024whE(_1)?.UnlockedTalismanIds.Contains(_1) ?? false;
	}

	public List<int> _0024CHE(int _1)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo != null)
		{
			return new List<int>(sixXuanXuEntryInfo.EquippedTalismanIds);
		}
		return new List<int>();
	}

	public void _0024dHE(int _1, IEnumerable<int> _1)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				if (item > 0)
				{
					list.Add(item);
				}
			}
		}
		sixXuanXuEntryInfo.EquippedTalismanIds.Clear();
		sixXuanXuEntryInfo.EquippedTalismanIds.AddRange(list);
		m_dsBase._0024uGd();
	}

	public bool _0024DHE(IEnumerable<int> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in _1)
		{
			if (item > 0)
			{
				hashSet.Add(item);
			}
		}
		if (hashSet.Count == 0)
		{
			return false;
		}
		bool flag = false;
		foreach (SixXuanXuEntryInfo value in m_dsBase.m_entryInfos.Values)
		{
			if (value != null)
			{
				flag |= value.UnlockedTalismanIds.RemoveWhere(hashSet.Contains) > 0;
				flag |= value.EquippedTalismanIds.RemoveAll(hashSet.Contains) > 0;
			}
		}
		if (flag)
		{
			m_dsBase._0024uGd();
		}
		return flag;
	}

	public void _0024eHE(int _1, IEnumerable<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo == null)
		{
			return;
		}
		bool flag = false;
		foreach (int item in _1)
		{
			flag |= sixXuanXuEntryInfo.ClaimedDamageRewardStageIds.Add(item);
		}
		if (flag)
		{
			m_dsBase._0024uGd();
		}
	}

	public void _0024EHE(int _1, int _1)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo != null && sixXuanXuEntryInfo.LastRankScore != _1)
		{
			sixXuanXuEntryInfo.LastRankScore = _1;
			m_dsBase._0024uGd();
		}
	}

	public int _0024fHE(int _1)
	{
		return _0024whE(_1)?.LastRankScore ?? 0;
	}

	public int _0024FHE(int _1)
	{
		int num = 0;
		foreach (KeyValuePair<int, SixXuanXuChallengeRecordInfo> item in _0024hHE(_1))
		{
			num += item.Value.Damage;
		}
		return num;
	}

	public IEnumerable<int> _0024gHE(int _1)
	{
		foreach (KeyValuePair<int, SixXuanXuChallengeRecordInfo> item in _0024hHE(_1))
		{
			yield return item.Key;
		}
	}

	public HashSet<int> _0024GHE(int _1, int _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, SixXuanXuChallengeRecordInfo> item in _0024hHE(_1))
		{
			if (item.Key == _1 || item.Value.CharInfos == null)
			{
				continue;
			}
			foreach (CharSimpleInfo charInfo in item.Value.CharInfos)
			{
				if (charInfo != null && charInfo.CharId > 0)
				{
					hashSet.Add(charInfo.CharId);
				}
			}
		}
		return hashSet;
	}

	public Dictionary<int, SixXuanXuChallengeRecordInfo> _0024hHE(int _1)
	{
		Dictionary<int, SixXuanXuChallengeRecordInfo> dictionary = new Dictionary<int, SixXuanXuChallengeRecordInfo>();
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024whE(_1);
		if (sixXuanXuEntryInfo == null)
		{
			return dictionary;
		}
		foreach (KeyValuePair<int, SixXuanXuLevelRecordInfo> levelRecord in sixXuanXuEntryInfo.LevelRecords)
		{
			if (levelRecord.Value != null && levelRecord.Value.ChallengeRecord != null)
			{
				dictionary.set_Item(levelRecord.Key, levelRecord.Value.ChallengeRecord);
			}
		}
		return dictionary;
	}

	public void _0024HHE(int _1)
	{
		m_dsBase._0024yVc(_1);
	}
}
