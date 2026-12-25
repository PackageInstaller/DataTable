using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SixXuanXuDataContainerBase : ISixXuanXuDataContainerBase
{
	protected SixXuanXuDataSectionBase m_dsBase;

	public virtual void _0024FgD(SixXuanXuDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public SixXuanXuEntryInfo _0024MIE(int p1)
	{
		if (!m_dsBase.m_entryInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024nIE(int p1)
	{
		if (m_dsBase.m_entryInfos.ContainsKey(p1))
		{
			return false;
		}
		m_dsBase.m_entryInfos.set_Item(p1, new SixXuanXuEntryInfo
		{
			EntryId = p1
		});
		m_dsBase._0024wHd();
		return true;
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024NIE()
	{
		return m_dsBase.m_entryInfos.Values;
	}

	public bool _0024oIE(int p1)
	{
		return m_dsBase.m_entryInfos.ContainsKey(p1);
	}

	public SixXuanXuLevelRecordInfo _0024OIE(int p1, int p2)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
		if (sixXuanXuEntryInfo == null)
		{
			return null;
		}
		if (!sixXuanXuEntryInfo.LevelRecords.TryGetValue(p2, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024pIE(int p1, int p2)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
		if (sixXuanXuEntryInfo == null)
		{
			return false;
		}
		if (sixXuanXuEntryInfo.LevelRecords.TryGetValue(p2, out var _))
		{
			return false;
		}
		sixXuanXuEntryInfo.LevelRecords.set_Item(p2, new SixXuanXuLevelRecordInfo
		{
			LevelId = p2
		});
		m_dsBase._0024wHd();
		return true;
	}

	public bool _0024PIE(int p1, int p2)
	{
		return _0024MIE(p1)?.CompletedLevelIds.Contains(p2) ?? false;
	}

	public void _0024qIE(int p1, int p2)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
		if (sixXuanXuEntryInfo == null)
		{
			return;
		}
		SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = _0024OIE(p1, p2);
		if (sixXuanXuLevelRecordInfo == null)
		{
			if (!_0024pIE(p1, p2))
			{
				return;
			}
			sixXuanXuLevelRecordInfo = _0024OIE(p1, p2);
			if (sixXuanXuLevelRecordInfo == null)
			{
				return;
			}
		}
		sixXuanXuEntryInfo.CompletedLevelIds.Add(p2);
		sixXuanXuLevelRecordInfo.Completed = true;
		m_dsBase._0024wHd();
	}

	public void _0024QIE(int p1, int p2, SixXuanXuChallengeRecordInfo p3)
	{
		if (p3 == null)
		{
			return;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
		if (sixXuanXuEntryInfo == null)
		{
			return;
		}
		SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = _0024OIE(p1, p2);
		if (sixXuanXuLevelRecordInfo == null)
		{
			if (!_0024pIE(p1, p2))
			{
				return;
			}
			sixXuanXuLevelRecordInfo = _0024OIE(p1, p2);
			if (sixXuanXuLevelRecordInfo == null)
			{
				return;
			}
		}
		sixXuanXuEntryInfo.CompletedLevelIds.Add(p2);
		sixXuanXuLevelRecordInfo.Completed = true;
		sixXuanXuLevelRecordInfo.ChallengeRecord = p3;
		m_dsBase._0024wHd();
	}

	public void _0024rIE(int p1, int p2)
	{
		SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = _0024OIE(p1, p2);
		if (sixXuanXuLevelRecordInfo != null && sixXuanXuLevelRecordInfo.ChallengeRecord != null)
		{
			sixXuanXuLevelRecordInfo.ChallengeRecord = null;
			m_dsBase._0024wHd();
		}
	}

	public void _0024RIE(int p1, SixXuanXuLevelRecordInfo p2)
	{
		if (p2 == null)
		{
			return;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
		if (sixXuanXuEntryInfo != null)
		{
			sixXuanXuEntryInfo.LevelRecords.set_Item(p2.LevelId, p2);
			if (p2.Completed)
			{
				sixXuanXuEntryInfo.CompletedLevelIds.Add(p2.LevelId);
			}
			else
			{
				sixXuanXuEntryInfo.CompletedLevelIds.Remove(p2.LevelId);
			}
			m_dsBase._0024wHd();
		}
	}

	public void _0024sIE(int p1, IEnumerable<int> p2)
	{
		if (p2 == null)
		{
			return;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
		if (sixXuanXuEntryInfo == null)
		{
			return;
		}
		bool flag = false;
		foreach (int item in p2)
		{
			if (item > 0)
			{
				flag |= sixXuanXuEntryInfo.UnlockedTalismanIds.Add(item);
			}
		}
		if (flag)
		{
			m_dsBase._0024wHd();
		}
	}

	public bool _0024SIE(int p1, int p2)
	{
		return _0024MIE(p1)?.UnlockedTalismanIds.Contains(p2) ?? false;
	}

	public List<int> _0024tIE(int p1)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
		if (sixXuanXuEntryInfo != null)
		{
			return new List<int>(sixXuanXuEntryInfo.EquippedTalismanIds);
		}
		return new List<int>();
	}

	public void _0024TIE(int p1, IEnumerable<int> p2)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
		if (sixXuanXuEntryInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		if (p2 != null)
		{
			foreach (int item in p2)
			{
				if (item > 0)
				{
					list.Add(item);
				}
			}
		}
		sixXuanXuEntryInfo.EquippedTalismanIds.Clear();
		sixXuanXuEntryInfo.EquippedTalismanIds.AddRange(list);
		m_dsBase._0024wHd();
	}

	public bool _0024uIE(IEnumerable<int> p1)
	{
		if (p1 == null)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in p1)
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
			m_dsBase._0024wHd();
		}
		return flag;
	}

	public void _0024UIE(int p1, IEnumerable<int> p2)
	{
		if (p2 == null)
		{
			return;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
		if (sixXuanXuEntryInfo == null)
		{
			return;
		}
		bool flag = false;
		foreach (int item in p2)
		{
			flag |= sixXuanXuEntryInfo.ClaimedDamageRewardStageIds.Add(item);
		}
		if (flag)
		{
			m_dsBase._0024wHd();
		}
	}

	public void _0024vIE(int p1, int p2)
	{
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
		if (sixXuanXuEntryInfo != null && sixXuanXuEntryInfo.LastRankScore != p2)
		{
			sixXuanXuEntryInfo.LastRankScore = p2;
			m_dsBase._0024wHd();
		}
	}

	public int _0024VIE(int p1)
	{
		return _0024MIE(p1)?.LastRankScore ?? 0;
	}

	public int _0024wIE(int p1)
	{
		int num = 0;
		foreach (KeyValuePair<int, SixXuanXuChallengeRecordInfo> item in _0024XIE(p1))
		{
			num += item.Value.Damage;
		}
		return num;
	}

	public IEnumerable<int> _0024WIE(int p1)
	{
		foreach (KeyValuePair<int, SixXuanXuChallengeRecordInfo> item in _0024XIE(p1))
		{
			yield return item.Key;
		}
	}

	public HashSet<int> _0024xIE(int p1, int p2)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, SixXuanXuChallengeRecordInfo> item in _0024XIE(p1))
		{
			if (item.Key == p2 || item.Value.CharInfos == null)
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

	public Dictionary<int, SixXuanXuChallengeRecordInfo> _0024XIE(int p1)
	{
		Dictionary<int, SixXuanXuChallengeRecordInfo> dictionary = new Dictionary<int, SixXuanXuChallengeRecordInfo>();
		SixXuanXuEntryInfo sixXuanXuEntryInfo = _0024MIE(p1);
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

	public void _0024yIE(int p1)
	{
		m_dsBase._0024tWc(p1);
	}
}
