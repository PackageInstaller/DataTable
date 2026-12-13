using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TaiWuXiShuaiDataContainerBase : ITaiWuXiShuaiDataContainerBase
{
	protected TaiWuXiShuaiDataSectionBase m_dsBase;

	public virtual void _0024NaD(TaiWuXiShuaiDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public TaiWuXiShuaiEntryInfo _0024SBE(int _1)
	{
		if (!m_dsBase.m_entryInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024tBE(int _1)
	{
		if (m_dsBase.m_entryInfos.ContainsKey(_1))
		{
			return false;
		}
		m_dsBase.m_entryInfos.set_Item(_1, new TaiWuXiShuaiEntryInfo
		{
			EntryId = _1
		});
		m_dsBase._0024scd();
		return true;
	}

	public bool _0024TBE(int _1)
	{
		if (!m_dsBase.m_entryInfos.ContainsKey(_1))
		{
			return false;
		}
		m_dsBase.m_entryInfos.set_Item(_1, new TaiWuXiShuaiEntryInfo
		{
			EntryId = _1
		});
		m_dsBase._0024scd();
		return true;
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024uBE()
	{
		return m_dsBase.m_entryInfos.Values;
	}

	public bool _0024UBE(int _1)
	{
		return m_dsBase.m_entryInfos.ContainsKey(_1);
	}

	public void _0024vBE(int _1)
	{
		m_dsBase._0024FRc(_1);
	}

	public void _0024VBE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.CricketLuck != _1)
		{
			taiWuXiShuaiEntryInfo.CricketLuck = _1;
			m_dsBase._0024scd();
		}
	}

	public TaiWuXiShuaiCatchNodeState _0024wBE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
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

	public TaiWuXiShuaiCatchNodeState _0024WBE(int _1, int _1, int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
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
		m_dsBase._0024scd();
		return value;
	}

	public void _0024xBE(int _1, TaiWuXiShuaiCatchNodeState _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null && _1 != null)
		{
			taiWuXiShuaiEntryInfo.CatchNodeStates.set_Item(_1.CatchNodeId, _1);
			m_dsBase._0024scd();
		}
	}

	public TaiWuXiShuaiCricketInfo _0024XBE(int _1, long _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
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

	public IEnumerable<TaiWuXiShuaiCricketInfo> _0024yBE(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			return taiWuXiShuaiEntryInfo.CricketInfos.Values;
		}
		return Enumerable.Empty<TaiWuXiShuaiCricketInfo>();
	}

	public int _0024YBE(int _1)
	{
		return _0024SBE(_1)?.CricketInfos.Count ?? 0;
	}

	public IReadOnlyList<long> _0024zBE(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			return taiWuXiShuaiEntryInfo.CommonCricketUids.ToArray();
		}
		return Array.Empty<long>();
	}

	public void _0024ZBE(int _1, IEnumerable<long> _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			List<long> list = ((_1 == null) ? new List<long>() : _1.ToList());
			if (!taiWuXiShuaiEntryInfo.CommonCricketUids.SequenceEqual(list))
			{
				taiWuXiShuaiEntryInfo.CommonCricketUids.Clear();
				taiWuXiShuaiEntryInfo.CommonCricketUids.AddRange(list);
				m_dsBase._0024scd();
			}
		}
	}

	public int _0024acE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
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

	public void _0024AcE(int _1, int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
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
			m_dsBase._0024scd();
		}
	}

	public void _0024bcE(int _1, int _1, int _1)
	{
		if (_1 > 0)
		{
			_0024AcE(_1, _1, _0024acE(_1, _1) + _1);
		}
	}

	public bool _0024BcE(int _1, int _1, int _1)
	{
		if (_1 <= 0)
		{
			return true;
		}
		int num = _0024acE(_1, _1);
		if (num < _1)
		{
			return false;
		}
		_0024AcE(_1, _1, num - _1);
		return true;
	}

	public long _0024ccE(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo == null)
		{
			return 0L;
		}
		taiWuXiShuaiEntryInfo.CricketUidSeed++;
		m_dsBase._0024scd();
		return taiWuXiShuaiEntryInfo.CricketUidSeed;
	}

	public void _0024CcE(int _1, TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 != null && _1.CricketUid > 0)
		{
			TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
			if (taiWuXiShuaiEntryInfo != null)
			{
				taiWuXiShuaiEntryInfo.CricketInfos.set_Item(_1.CricketUid, _1);
				m_dsBase._0024scd();
			}
		}
	}

	public void _0024dcE(int _1, TaiWuXiShuaiCricketInfo _1)
	{
		_0024CcE(_1, _1);
	}

	public bool _0024DcE(int _1, long _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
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
		m_dsBase._0024scd();
		return true;
	}

	public bool _0024ecE(int _1, TaiWuXiShuaiCricketInfo _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo == null || _1 == null)
		{
			return false;
		}
		TaiWuXiShuaiHandbookInfo taiWuXiShuaiHandbookInfo = _0024HPc(_1, _1);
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
				m_dsBase._0024scd();
				return false;
			}
		}
		taiWuXiShuaiEntryInfo.HandbookInfos.Add(taiWuXiShuaiHandbookInfo);
		m_dsBase._0024scd();
		return true;
	}

	public int _0024EcE(int _1)
	{
		return _0024SBE(_1)?.HandbookInfos.Count ?? 0;
	}

	public bool _0024fcE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			return taiWuXiShuaiEntryInfo.HandbookRewardOfNum >= _1;
		}
		return false;
	}

	public void _0024FcE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.HandbookRewardOfNum < _1)
		{
			taiWuXiShuaiEntryInfo.HandbookRewardOfNum = _1;
			m_dsBase._0024scd();
		}
	}

	public bool _0024gcE(int _1, int _1)
	{
		bool value = default;
		return (_0024SBE(_1)?.PassedMasterNodeIds.TryGetValue(_1, out value) ?? false) & value;
	}

	public void _0024GcE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null && !_0024gcE(_1, _1))
		{
			taiWuXiShuaiEntryInfo.PassedMasterNodeIds.set_Item(_1, true);
			m_dsBase._0024scd();
		}
	}

	public bool _0024hcE(int _1, int _1)
	{
		return _0024SBE(_1)?.ReceivedTreasureNodeIds.Contains(_1) ?? false;
	}

	public void _0024HcE(int _1, int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null && taiWuXiShuaiEntryInfo.ReceivedTreasureNodeIds.Add(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public void _0024icE(int _1, TaiWuXiShuaiCaptureSessionInfo _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			taiWuXiShuaiEntryInfo.CurCaptureSeason = _1;
		}
	}

	public TaiWuXiShuaiCaptureSessionInfo _0024IcE(int _1)
	{
		return _0024SBE(_1)?.CurCaptureSeason;
	}

	public void _0024jcE(int _1)
	{
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = _0024SBE(_1);
		if (taiWuXiShuaiEntryInfo != null)
		{
			taiWuXiShuaiEntryInfo.CurCaptureSeason = null;
		}
	}

	protected TaiWuXiShuaiHandbookInfo _0024HPc(TaiWuXiShuaiCricketInfo _1, int _1)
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
