using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DelegateMissionDataContainerBase : IDelegateMissionDataContainerBase
{
	protected DelegateMissionDataSectionBase m_dsBase;

	public virtual void _0024WQe(DelegateMissionDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024eQe(int _1)
	{
		return m_dsBase.m_unlockDelegateMissions.Contains(_1);
	}

	public void _0024aQe(PendingDelegateMissionInfo _1)
	{
		m_dsBase.m_pendingDelegateMissions.Add(_1);
		m_dsBase._0024scd();
	}

	public void _0024AQe(int _1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Zqe(_1);
		if (processingDelegateMissionInfo != null)
		{
			processingDelegateMissionInfo.m_isPendingTransformed = true;
			m_dsBase._0024scd();
		}
	}

	public void _0024bQe(ProcessingDelegateMissionInfo _1)
	{
		m_dsBase.m_processingDelegateMissions.Add(_1);
		m_dsBase._0024scd();
	}

	public bool _0024CQe(int _1, int _1)
	{
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024Yqe(_1);
		if (pendingDelegateMissionInfo == null)
		{
			return false;
		}
		pendingDelegateMissionInfo.ReduceTimeSecond += _1;
		m_dsBase._0024scd();
		return true;
	}

	public bool _0024dQe(int _1, DateTime _1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Zqe(_1);
		if (processingDelegateMissionInfo == null)
		{
			return false;
		}
		processingDelegateMissionInfo.m_endTime = _1;
		m_dsBase._0024scd();
		return true;
	}

	public void _0024DQe(int _1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Zqe(_1);
		if (processingDelegateMissionInfo != null)
		{
			processingDelegateMissionInfo.m_isCompleted = true;
			m_dsBase._0024scd();
		}
	}

	public void _0024EQe(int _1)
	{
		m_dsBase.m_unlockDelegateMissions.Add(_1);
		m_dsBase._0024scd();
	}

	public void _0024fQe(int _1)
	{
		if (m_dsBase.m_unlockDelegateMissions.Remove(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public bool _0024FQe(int _1)
	{
		return m_dsBase.m_completedMissions.Contains(_1);
	}

	public void _0024gQe(int _1)
	{
		m_dsBase.m_completedMissions.Add(_1);
		m_dsBase._0024scd();
	}

	public void _0024GQe(int _1)
	{
		m_dsBase.m_slot = _1;
		m_dsBase._0024scd();
	}

	public int _0024hQe()
	{
		return m_dsBase.m_slot;
	}

	public IEnumerable<int> _0024HQe()
	{
		return m_dsBase.m_unlockDelegateMissions;
	}

	public IEnumerable<PendingDelegateMissionInfo> _0024iQe()
	{
		return m_dsBase.m_pendingDelegateMissions;
	}

	public IEnumerable<ProcessingDelegateMissionInfo> _0024IQe()
	{
		return m_dsBase.m_processingDelegateMissions;
	}

	public WaitUnlockDelegateMissionInfo _0024jQe(int _1)
	{
		return m_dsBase.m_waitUnlockDelegateMissionInfos.Find((WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo) => waitUnlockDelegateMissionInfo.Id == _1);
	}

	public void _0024JQe(WaitUnlockDelegateMissionInfo _1, int _1, int _1)
	{
		if (_1 != null)
		{
			_1.UnlockCondProgress.set_Item(_1, _1);
			m_dsBase._0024scd();
		}
	}

	public IEnumerable<WaitUnlockDelegateMissionInfo> _0024kQe()
	{
		return m_dsBase.m_waitUnlockDelegateMissionInfos;
	}

	public bool _0024KQe(int _1, int _1)
	{
		WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = _0024jQe(_1);
		if (waitUnlockDelegateMissionInfo != null)
		{
			return false;
		}
		waitUnlockDelegateMissionInfo = new WaitUnlockDelegateMissionInfo();
		waitUnlockDelegateMissionInfo.Id = _1;
		for (int i = 0; i < _1; i++)
		{
			waitUnlockDelegateMissionInfo.UnlockCondProgress.Add(0);
		}
		m_dsBase.m_waitUnlockDelegateMissionInfos.Add(waitUnlockDelegateMissionInfo);
		m_dsBase._0024scd();
		return true;
	}

	public bool _0024lQe(int _1)
	{
		WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = _0024jQe(_1);
		if (waitUnlockDelegateMissionInfo != null)
		{
			m_dsBase.m_waitUnlockDelegateMissionInfos.Remove(waitUnlockDelegateMissionInfo);
			m_dsBase._0024scd();
			return true;
		}
		return false;
	}

	public void _0024LQe(WaitUnlockDelegateMissionInfo _1)
	{
		if (_1 != null)
		{
			for (int i = 0; i < _1.UnlockCondProgress.Count; i++)
			{
				_1.UnlockCondProgress.set_Item(i, 0);
			}
			m_dsBase._0024scd();
		}
	}

	public List<WaitCooperateDelegateMissionInfo> _0024mQe()
	{
		return m_dsBase.m_waitCooperateMissions;
	}

	public WaitCooperateDelegateMissionInfo _0024MQe(int _1)
	{
		return m_dsBase.m_waitCooperateMissions.Find((WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo) => waitCooperateDelegateMissionInfo.m_id == _1);
	}

	public bool _0024nQe(WaitCooperateDelegateMissionInfo _1)
	{
		if (_0024MQe(_1.m_id) != null)
		{
			return false;
		}
		m_dsBase.m_waitCooperateMissions.Add(_1);
		m_dsBase._0024scd();
		return true;
	}

	public void _0024NQe(int _1)
	{
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024MQe(_1);
		if (waitCooperateDelegateMissionInfo != null)
		{
			m_dsBase.m_waitCooperateMissions.Remove(waitCooperateDelegateMissionInfo);
			m_dsBase._0024scd();
		}
	}

	public void _0024oQe()
	{
		if (_0024mQe().Count > 0)
		{
			m_dsBase.m_waitCooperateMissions.Clear();
			m_dsBase._0024scd();
		}
	}

	public void _0024OQe(int _1, string _1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Zqe(_1);
		if (processingDelegateMissionInfo != null)
		{
			processingDelegateMissionInfo.m_guildSharedInfo.SharedAssistUsers.Add(_1);
			m_dsBase._0024scd();
			return;
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024Yqe(_1);
		if (pendingDelegateMissionInfo != null)
		{
			pendingDelegateMissionInfo.GuildSharedInfo.SharedAssistUsers.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024pQe(int _1, DateTime _1, ulong _1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Zqe(_1);
		if (processingDelegateMissionInfo != null)
		{
			if (processingDelegateMissionInfo.m_guildSharedInfo == null)
			{
				processingDelegateMissionInfo.m_guildSharedInfo = new DelegateMissionGuildSharedInfo();
			}
			processingDelegateMissionInfo.m_guildSharedInfo.NextAskSharedTime = _1;
			processingDelegateMissionInfo.m_guildSharedInfo.Seq = _1;
			m_dsBase._0024scd();
			return;
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024Yqe(_1);
		if (pendingDelegateMissionInfo != null)
		{
			if (pendingDelegateMissionInfo.GuildSharedInfo == null)
			{
				pendingDelegateMissionInfo.GuildSharedInfo = new DelegateMissionGuildSharedInfo();
			}
			pendingDelegateMissionInfo.GuildSharedInfo.NextAskSharedTime = _1;
			pendingDelegateMissionInfo.GuildSharedInfo.Seq = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024PQe(int _1, DateTime _1, ulong _1)
	{
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024MQe(_1);
		if (waitCooperateDelegateMissionInfo != null)
		{
			waitCooperateDelegateMissionInfo.m_nextAskCooperateTime = _1;
			waitCooperateDelegateMissionInfo.m_guildSeq = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024qQe(int _1)
	{
		if (!m_dsBase.m_dailyFregmentCharacters.Contains(_1))
		{
			m_dsBase.m_dailyFregmentCharacters.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024QQe(int _1)
	{
		if (m_dsBase.m_dailyFregmentCharacters.Contains(_1))
		{
			m_dsBase.m_dailyFregmentCharacters.Remove(_1);
			m_dsBase._0024scd();
		}
	}

	public List<int> _0024rQe()
	{
		return m_dsBase.m_dailyFregmentCharacters;
	}

	public void _0024RQe()
	{
		if (m_dsBase.m_dailyFregmentCharacters.Count > 0)
		{
			m_dsBase.m_dailyFregmentCharacters.Clear();
			m_dsBase._0024scd();
		}
	}

	public void _0024sQe(int _1, int _1)
	{
		int num = ((!m_dsBase.m_dailyAccpetTimes.TryGetValue(_1, out num)) ? _1 : (num + _1));
		if (num < 0)
		{
			num = 0;
		}
		m_dsBase.m_dailyAccpetTimes.set_Item(_1, num);
		m_dsBase._0024scd();
	}

	public int _0024SQe(int _1)
	{
		int value = 0;
		m_dsBase.m_dailyAccpetTimes.TryGetValue(_1, out value);
		return value;
	}

	public void _0024tQe()
	{
		if (m_dsBase.m_dailyAccpetTimes.Count > 0)
		{
			m_dsBase.m_dailyAccpetTimes.Clear();
			m_dsBase._0024scd();
		}
	}

	public void _0024TQe(int _1)
	{
		if (_1 != 0)
		{
			m_dsBase.m_dailyPushlishCooperateTimes += _1;
			if (m_dsBase.m_dailyPushlishCooperateTimes < 0)
			{
				m_dsBase.m_dailyPushlishCooperateTimes = 0;
			}
			m_dsBase._0024scd();
		}
	}

	public int _0024uQe()
	{
		return m_dsBase.m_dailyPushlishCooperateTimes;
	}

	public void _0024UQe(int _1)
	{
		if (_1 != 0)
		{
			m_dsBase.m_dailyPushblishSharedTimes += _1;
			if (m_dsBase.m_dailyPushblishSharedTimes < 0)
			{
				m_dsBase.m_dailyPushblishSharedTimes = 0;
			}
			m_dsBase._0024scd();
		}
	}

	public int _0024vQe()
	{
		return m_dsBase.m_dailyPushblishSharedTimes;
	}

	public void _0024VQe(int _1, List<int> _1)
	{
		m_dsBase.m_delegateId2LastSetCharIds.set_Item(_1, _1);
		m_dsBase._0024scd();
	}

	public List<int> _0024wQe(int _1)
	{
		if (!m_dsBase.m_delegateId2LastSetCharIds.TryGetValue(_1, out var value))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return value;
	}

	public PendingDelegateMissionInfo _0024Yqe(int _1)
	{
		return m_dsBase.m_pendingDelegateMissions.Find((PendingDelegateMissionInfo pendingDelegateMissionInfo) => pendingDelegateMissionInfo.Id == _1);
	}

	public ProcessingDelegateMissionInfo _0024zqe(HashSet<int> _1, DateTime _1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = null;
		foreach (ProcessingDelegateMissionInfo item in _0024IQe())
		{
			if ((item.m_isCompleted || !(item.m_endTime < _1)) && !_1.Contains(item.m_id))
			{
				if (processingDelegateMissionInfo == null)
				{
					processingDelegateMissionInfo = item;
				}
				else if (processingDelegateMissionInfo.m_endTime > item.m_endTime)
				{
					processingDelegateMissionInfo = item;
				}
			}
		}
		return processingDelegateMissionInfo;
	}

	public ProcessingDelegateMissionInfo _0024Zqe(int _1)
	{
		return m_dsBase.m_processingDelegateMissions.Find((ProcessingDelegateMissionInfo processingDelegateMissionInfo) => processingDelegateMissionInfo.m_id == _1);
	}

	public void _0024cQe(int _1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Zqe(_1);
		if (processingDelegateMissionInfo != null)
		{
			m_dsBase.m_processingDelegateMissions.Remove(processingDelegateMissionInfo);
			m_dsBase._0024scd();
		}
	}

	public void _0024BQe(int _1)
	{
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024Yqe(_1);
		if (pendingDelegateMissionInfo != null)
		{
			m_dsBase.m_pendingDelegateMissions.Remove(pendingDelegateMissionInfo);
			m_dsBase._0024scd();
		}
	}

	public void _0024xqe(int _1)
	{
		PendingDelegateMissionInfo value = m_dsBase.m_pendingDelegateMissions.get_Item(_1 - 1);
		m_dsBase.m_pendingDelegateMissions.set_Item(_1 - 1, m_dsBase.m_pendingDelegateMissions.get_Item(_1));
		m_dsBase.m_pendingDelegateMissions.set_Item(_1, value);
		m_dsBase._0024scd();
	}

	public PendingDelegateMissionInfo _0024Xqe()
	{
		return m_dsBase.m_pendingDelegateMissions.FirstOrDefault();
	}

	public int _0024yqe()
	{
		return m_dsBase.m_pendingDelegateMissions.Count;
	}
}
