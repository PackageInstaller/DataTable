using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TaiWuXiShuaiDataContainerBase : ITaiWuXiShuaiDataContainerBase
{
	protected TaiWuXiShuaiDataSectionBase m_dsBase;

	public virtual void _0024ngD(TaiWuXiShuaiDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public TaiWuXiShuaiEntryInfo _0024RJE(int p1)
	{
		if (!m_dsBase.m_entryInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024sJE(int p1)
	{
		if (m_dsBase.m_entryInfos.ContainsKey(p1))
		{
			return false;
		}
		m_dsBase.m_entryInfos.set_Item(p1, new TaiWuXiShuaiEntryInfo
		{
			EntryId = p1
		});
		m_dsBase._0024wHd();
		return true;
	}

	public bool _0024SJE(int p1)
	{
		if (!m_dsBase.m_entryInfos.ContainsKey(p1))
		{
			return false;
		}
		m_dsBase.m_entryInfos.set_Item(p1, new TaiWuXiShuaiEntryInfo
		{
			EntryId = p1
		});
		m_dsBase._0024wHd();
		return true;
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024tJE()
	{
		return m_dsBase.m_entryInfos.Values;
	}

	public bool _0024TJE(int p1)
	{
		return m_dsBase.m_entryInfos.ContainsKey(p1);
	}

	public void _0024uJE(int p1)
	{
		m_dsBase._0024VWc(p1);
	}

	public void _0024UJE(int p1, int p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.CricketLuck != p2)
		{
			taiWuXiShuaiEntryInfo.CricketLuck = p2;
			m_dsBase._0024wHd();
		}
	}

	public TaiWuXiShuaiCatchNodeState _0024vJE(int p1, int p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo == null)
		{
			return null;
		}
		if (!taiWuXiShuaiEntryInfo.CatchNodeStates.TryGetValue(p2, out var value))
		{
			return null;
		}
		return value;
	}

	public TaiWuXiShuaiCatchNodeState _0024VJE(int p1, int p2, int p3, int p4)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo == null)
		{
			return null;
		}
		if (taiWuXiShuaiEntryInfo.CatchNodeStates.TryGetValue(p2, out var value))
		{
			return value;
		}
		value = new TaiWuXiShuaiCatchNodeState
		{
			CatchNodeId = p2,
			CurrentCount = p3,
			LastRecoverTime = p4
		};
		taiWuXiShuaiEntryInfo.CatchNodeStates.set_Item(p2, value);
		m_dsBase._0024wHd();
		return value;
	}

	public void _0024wJE(int p1, TaiWuXiShuaiCatchNodeState p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null && p2 != null)
		{
			taiWuXiShuaiEntryInfo.CatchNodeStates.set_Item(p2.CatchNodeId, p2);
			m_dsBase._0024wHd();
		}
	}

	public TaiWuXiShuaiCricketInfo _0024WJE(int p1, long p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo == null)
		{
			return null;
		}
		if (!taiWuXiShuaiEntryInfo.CricketInfos.TryGetValue(p2, out var value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<TaiWuXiShuaiCricketInfo> _0024xJE(int p1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			return taiWuXiShuaiEntryInfo.CricketInfos.Values;
		}
		return Enumerable.Empty<TaiWuXiShuaiCricketInfo>();
	}

	public int _0024XJE(int p1)
	{
		return _0024RJE(p1)?.CricketInfos.Count ?? 0;
	}

	public IReadOnlyList<long> _0024yJE(int p1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			return taiWuXiShuaiEntryInfo.CommonCricketUids.ToArray();
		}
		return Array.Empty<long>();
	}

	public void _0024YJE(int p1, IEnumerable<long> p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			List<long> list = ((p2 == null) ? new List<long>() : p2.ToList());
			if (!taiWuXiShuaiEntryInfo.CommonCricketUids.SequenceEqual(list))
			{
				taiWuXiShuaiEntryInfo.CommonCricketUids.Clear();
				taiWuXiShuaiEntryInfo.CommonCricketUids.AddRange(list);
				m_dsBase._0024wHd();
			}
		}
	}

	public int _0024zJE(int p1, int p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo == null || p2 <= 0)
		{
			return 0;
		}
		if (!taiWuXiShuaiEntryInfo.ToolInfos.TryGetValue(p2, out var value))
		{
			return 0;
		}
		return value;
	}

	public void _0024ZJE(int p1, int p2, int p3)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo == null || p2 <= 0)
		{
			return;
		}
		p3 = Math.Max(0, p3);
		if (!taiWuXiShuaiEntryInfo.ToolInfos.TryGetValue(p2, out var value) || value != p3)
		{
			if (p3 <= 0)
			{
				taiWuXiShuaiEntryInfo.ToolInfos.Remove(p2);
			}
			else
			{
				taiWuXiShuaiEntryInfo.ToolInfos.set_Item(p2, p3);
			}
			m_dsBase._0024wHd();
		}
	}

	public void _0024akE(int p1, int p2, int p3)
	{
		if (p3 > 0)
		{
			_0024ZJE(p1, p2, _0024zJE(p1, p2) + p3);
		}
	}

	public bool _0024AkE(int p1, int p2, int p3)
	{
		if (p3 <= 0)
		{
			return true;
		}
		int num = _0024zJE(p1, p2);
		if (num < p3)
		{
			return false;
		}
		_0024ZJE(p1, p2, num - p3);
		return true;
	}

	public long _0024bkE(int p1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo == null)
		{
			return 0L;
		}
		taiWuXiShuaiEntryInfo.CricketUidSeed++;
		m_dsBase._0024wHd();
		return taiWuXiShuaiEntryInfo.CricketUidSeed;
	}

	public void _0024BkE(int p1, TaiWuXiShuaiCricketInfo p2)
	{
		if (p2 != null && p2.CricketUid > 0)
		{
			TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
			if (taiWuXiShuaiEntryInfo != null)
			{
				taiWuXiShuaiEntryInfo.CricketInfos.set_Item(p2.CricketUid, p2);
				m_dsBase._0024wHd();
			}
		}
	}

	public void _0024ckE(int p1, TaiWuXiShuaiCricketInfo p2)
	{
		_0024BkE(p1, p2);
	}

	public bool _0024CkE(int p1, long p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo == null || !taiWuXiShuaiEntryInfo.CricketInfos.Remove(p2))
		{
			return false;
		}
		for (int i = 0; i < taiWuXiShuaiEntryInfo.CommonCricketUids.Count; i++)
		{
			if (taiWuXiShuaiEntryInfo.CommonCricketUids.get_Item(i) == p2)
			{
				taiWuXiShuaiEntryInfo.CommonCricketUids.set_Item(i, 0L);
			}
		}
		m_dsBase._0024wHd();
		return true;
	}

	public bool _0024dkE(int p1, TaiWuXiShuaiCricketInfo p2, int p3)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo == null || p2 == null)
		{
			return false;
		}
		TaiWuXiShuaiHandbookInfo taiWuXiShuaiHandbookInfo = _0024wuc(p2, p3);
		for (int i = 0; i < taiWuXiShuaiEntryInfo.HandbookInfos.Count; i++)
		{
			if (taiWuXiShuaiEntryInfo.HandbookInfos.get_Item(i).Equals(taiWuXiShuaiHandbookInfo))
			{
				TaiWuXiShuaiHandbookInfo value = taiWuXiShuaiEntryInfo.HandbookInfos.get_Item(i);
				value.Count++;
				if (value.Grade < taiWuXiShuaiHandbookInfo.Grade)
				{
					value.Grade = taiWuXiShuaiHandbookInfo.Grade;
				}
				taiWuXiShuaiEntryInfo.HandbookInfos.set_Item(i, value);
				m_dsBase._0024wHd();
				return false;
			}
		}
		taiWuXiShuaiEntryInfo.HandbookInfos.Add(taiWuXiShuaiHandbookInfo);
		m_dsBase._0024wHd();
		return true;
	}

	public int _0024DkE(int p1)
	{
		return _0024RJE(p1)?.HandbookInfos.Count ?? 0;
	}

	public bool _0024ekE(int p1, int p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			return taiWuXiShuaiEntryInfo.HandbookRewardOfNum >= p2;
		}
		return false;
	}

	public void _0024EkE(int p1, int p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.HandbookRewardOfNum < p2)
		{
			taiWuXiShuaiEntryInfo.HandbookRewardOfNum = p2;
			m_dsBase._0024wHd();
		}
	}

	public bool _0024fkE(int p1, int p2)
	{
		bool value = default;
		return (_0024RJE(p1)?.PassedMasterNodeIds.TryGetValue(p2, out value) ?? false) & value;
	}

	public void _0024FkE(int p1, int p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null && !_0024fkE(p1, p2))
		{
			taiWuXiShuaiEntryInfo.PassedMasterNodeIds.set_Item(p2, true);
			m_dsBase._0024wHd();
		}
	}

	public bool _0024gkE(int p1, int p2)
	{
		return _0024RJE(p1)?.ReceivedTreasureNodeIds.Contains(p2) ?? false;
	}

	public void _0024GkE(int p1, int p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.ReceivedTreasureNodeIds.Add(p2))
		{
			m_dsBase._0024wHd();
		}
	}

	public void _0024hkE(int p1, TaiWuXiShuaiCaptureSessionInfo p2)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			taiWuXiShuaiEntryInfo.CurCaptureSeason = p2;
		}
	}

	public TaiWuXiShuaiCaptureSessionInfo _0024HkE(int p1)
	{
		return _0024RJE(p1)?.CurCaptureSeason;
	}

	public void _0024ikE(int p1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024RJE(p1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			taiWuXiShuaiEntryInfo.CurCaptureSeason = null;
		}
	}

	protected TaiWuXiShuaiHandbookInfo _0024wuc(TaiWuXiShuaiCricketInfo p1, int p2)
	{
		TaiWuXiShuaiHandbookInfo result = new TaiWuXiShuaiHandbookInfo
		{
			CricketType = p1.CricketType,
			Grade = p1.Grade,
			Count = 1,
			FirstGotTime = p2
		};
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			result.ColorId = p1.ColorId;
			result.PartId = p1.PartId;
		}
		else
		{
			result.SpecialId = p1.SpecialId;
		}
		return result;
	}
}
