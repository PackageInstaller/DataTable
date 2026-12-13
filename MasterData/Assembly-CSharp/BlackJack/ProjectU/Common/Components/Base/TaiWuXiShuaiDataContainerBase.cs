using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TaiWuXiShuaiDataContainerBase : ITaiWuXiShuaiDataContainerBase
{
	protected TaiWuXiShuaiDataSectionBase m_dsBase;

	public virtual void _0024lfD(TaiWuXiShuaiDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public TaiWuXiShuaiEntryInfo _0024bIE(int _1)
	{
		if (!m_dsBase.m_entryInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024BIE(int _1)
	{
		if (m_dsBase.m_entryInfos.ContainsKey(_1))
		{
			return false;
		}
		m_dsBase.m_entryInfos.set_Item(_1, new TaiWuXiShuaiEntryInfo
		{
			EntryId = _1
		});
		m_dsBase._0024uGd();
		return true;
	}

	public bool _0024cIE(int _1)
	{
		if (!m_dsBase.m_entryInfos.ContainsKey(_1))
		{
			return false;
		}
		m_dsBase.m_entryInfos.set_Item(_1, new TaiWuXiShuaiEntryInfo
		{
			EntryId = _1
		});
		m_dsBase._0024uGd();
		return true;
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024CIE()
	{
		return m_dsBase.m_entryInfos.Values;
	}

	public bool _0024dIE(int _1)
	{
		return m_dsBase.m_entryInfos.ContainsKey(_1);
	}

	public void _0024DIE(int _1)
	{
		m_dsBase._0024Awc(_1);
	}

	public void _0024eIE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.CricketLuck != _1)
		{
			taiWuXiShuaiEntryInfo.CricketLuck = _1;
			m_dsBase._0024uGd();
		}
	}

	public TaiWuXiShuaiCatchNodeState _0024EIE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo == null)
		{
			return null;
		}
		if (!taiWuXiShuaiEntryInfo.CatchNodeStates.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public TaiWuXiShuaiCatchNodeState _0024fIE(int _1, int _1, int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo == null)
		{
			return null;
		}
		if (taiWuXiShuaiEntryInfo.CatchNodeStates.TryGetValue(_1, out var value))
		{
			return value;
		}
		value = new TaiWuXiShuaiCatchNodeState
		{
			CatchNodeId = _1,
			CurrentCount = _1,
			LastRecoverTime = _1
		};
		taiWuXiShuaiEntryInfo.CatchNodeStates.set_Item(_1, value);
		m_dsBase._0024uGd();
		return value;
	}

	public void _0024FIE(int _1, TaiWuXiShuaiCatchNodeState _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null && _1 != null)
		{
			taiWuXiShuaiEntryInfo.CatchNodeStates.set_Item(_1.CatchNodeId, _1);
			m_dsBase._0024uGd();
		}
	}

	public TaiWuXiShuaiCricketInfo _0024gIE(int _1, long _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo == null)
		{
			return null;
		}
		if (!taiWuXiShuaiEntryInfo.CricketInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<TaiWuXiShuaiCricketInfo> _0024GIE(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			return taiWuXiShuaiEntryInfo.CricketInfos.Values;
		}
		return Enumerable.Empty<TaiWuXiShuaiCricketInfo>();
	}

	public int _0024hIE(int _1)
	{
		return _0024bIE(_1)?.CricketInfos.Count ?? 0;
	}

	public IReadOnlyList<long> _0024HIE(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			return taiWuXiShuaiEntryInfo.CommonCricketUids.ToArray();
		}
		return Array.Empty<long>();
	}

	public void _0024iIE(int _1, IEnumerable<long> _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			List<long> list = ((_1 == null) ? new List<long>() : _1.ToList());
			if (!taiWuXiShuaiEntryInfo.CommonCricketUids.SequenceEqual(list))
			{
				taiWuXiShuaiEntryInfo.CommonCricketUids.Clear();
				taiWuXiShuaiEntryInfo.CommonCricketUids.AddRange(list);
				m_dsBase._0024uGd();
			}
		}
	}

	public int _0024IIE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo == null || _1 <= 0)
		{
			return 0;
		}
		if (!taiWuXiShuaiEntryInfo.ToolInfos.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	public void _0024jIE(int _1, int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo == null || _1 <= 0)
		{
			return;
		}
		_1 = Math.Max(0, _1);
		if (!taiWuXiShuaiEntryInfo.ToolInfos.TryGetValue(_1, out var value) || value != _1)
		{
			if (_1 <= 0)
			{
				taiWuXiShuaiEntryInfo.ToolInfos.Remove(_1);
			}
			else
			{
				taiWuXiShuaiEntryInfo.ToolInfos.set_Item(_1, _1);
			}
			m_dsBase._0024uGd();
		}
	}

	public void _0024JIE(int _1, int _1, int _1)
	{
		if (_1 > 0)
		{
			_0024jIE(_1, _1, _0024IIE(_1, _1) + _1);
		}
	}

	public bool _0024kIE(int _1, int _1, int _1)
	{
		if (_1 <= 0)
		{
			return true;
		}
		int num = _0024IIE(_1, _1);
		if (num < _1)
		{
			return false;
		}
		_0024jIE(_1, _1, num - _1);
		return true;
	}

	public long _0024KIE(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo == null)
		{
			return 0L;
		}
		taiWuXiShuaiEntryInfo.CricketUidSeed++;
		m_dsBase._0024uGd();
		return taiWuXiShuaiEntryInfo.CricketUidSeed;
	}

	public void _0024lIE(int _1, TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 != null && _1.CricketUid > 0)
		{
			TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
			if (taiWuXiShuaiEntryInfo != null)
			{
				taiWuXiShuaiEntryInfo.CricketInfos.set_Item(_1.CricketUid, _1);
				m_dsBase._0024uGd();
			}
		}
	}

	public void _0024LIE(int _1, TaiWuXiShuaiCricketInfo _1)
	{
		_0024lIE(_1, _1);
	}

	public bool _0024mIE(int _1, long _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo == null || !taiWuXiShuaiEntryInfo.CricketInfos.Remove(_1))
		{
			return false;
		}
		for (int i = 0; i < taiWuXiShuaiEntryInfo.CommonCricketUids.Count; i++)
		{
			if (taiWuXiShuaiEntryInfo.CommonCricketUids.get_Item(i) == _1)
			{
				taiWuXiShuaiEntryInfo.CommonCricketUids.set_Item(i, 0L);
			}
		}
		m_dsBase._0024uGd();
		return true;
	}

	public bool _0024MIE(int _1, TaiWuXiShuaiCricketInfo _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo == null || _1 == null)
		{
			return false;
		}
		TaiWuXiShuaiHandbookInfo taiWuXiShuaiHandbookInfo = _0024BTc(_1, _1);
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
				m_dsBase._0024uGd();
				return false;
			}
		}
		taiWuXiShuaiEntryInfo.HandbookInfos.Add(taiWuXiShuaiHandbookInfo);
		m_dsBase._0024uGd();
		return true;
	}

	public int _0024nIE(int _1)
	{
		return _0024bIE(_1)?.HandbookInfos.Count ?? 0;
	}

	public bool _0024NIE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			return taiWuXiShuaiEntryInfo.HandbookRewardOfNum >= _1;
		}
		return false;
	}

	public void _0024oIE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.HandbookRewardOfNum < _1)
		{
			taiWuXiShuaiEntryInfo.HandbookRewardOfNum = _1;
			m_dsBase._0024uGd();
		}
	}

	public bool _0024OIE(int _1, int _1)
	{
		bool value = default;
		return (_0024bIE(_1)?.PassedMasterNodeIds.TryGetValue(_1, out value) ?? false) & value;
	}

	public void _0024pIE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null && !_0024OIE(_1, _1))
		{
			taiWuXiShuaiEntryInfo.PassedMasterNodeIds.set_Item(_1, true);
			m_dsBase._0024uGd();
		}
	}

	public bool _0024PIE(int _1, int _1)
	{
		return _0024bIE(_1)?.ReceivedTreasureNodeIds.Contains(_1) ?? false;
	}

	public void _0024qIE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.ReceivedTreasureNodeIds.Add(_1))
		{
			m_dsBase._0024uGd();
		}
	}

	public void _0024QIE(int _1, TaiWuXiShuaiCaptureSessionInfo _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			taiWuXiShuaiEntryInfo.CurCaptureSeason = _1;
		}
	}

	public TaiWuXiShuaiCaptureSessionInfo _0024rIE(int _1)
	{
		return _0024bIE(_1)?.CurCaptureSeason;
	}

	public void _0024RIE(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024bIE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			taiWuXiShuaiEntryInfo.CurCaptureSeason = null;
		}
	}

	protected TaiWuXiShuaiHandbookInfo _0024BTc(TaiWuXiShuaiCricketInfo _1, int _1)
	{
		TaiWuXiShuaiHandbookInfo result = new TaiWuXiShuaiHandbookInfo
		{
			CricketType = _1.CricketType,
			Grade = _1.Grade,
			Count = 1,
			FirstGotTime = _1
		};
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			result.ColorId = _1.ColorId;
			result.PartId = _1.PartId;
		}
		else
		{
			result.SpecialId = _1.SpecialId;
		}
		return result;
	}
}
