using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DelegateMissionDataContainerBase : IDelegateMissionDataContainerBase
{
	protected DelegateMissionDataSectionBase m_dsBase;

	public virtual void _0024FYe(DelegateMissionDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public bool _0024nye(int p1)
	{
		return m_dsBase.m_unlockDelegateMissions.Contains(p1);
	}

	public void _0024jye(PendingDelegateMissionInfo p1)
	{
		m_dsBase.m_pendingDelegateMissions.Add(p1);
		m_dsBase._0024wHd();
	}

	public void _0024Jye(int p1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Iye(p1);
		if (processingDelegateMissionInfo != null)
		{
			processingDelegateMissionInfo.m_isPendingTransformed = true;
			m_dsBase._0024wHd();
		}
	}

	public void _0024kye(ProcessingDelegateMissionInfo p1)
	{
		m_dsBase.m_processingDelegateMissions.Add(p1);
		m_dsBase._0024wHd();
	}

	public bool _0024Lye(int p1, int p2)
	{
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024Hye(p1);
		if (pendingDelegateMissionInfo == null)
		{
			return false;
		}
		pendingDelegateMissionInfo.ReduceTimeSecond += p2;
		m_dsBase._0024wHd();
		return true;
	}

	public bool _0024mye(int p1, DateTime p2)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Iye(p1);
		if (processingDelegateMissionInfo == null)
		{
			return false;
		}
		processingDelegateMissionInfo.m_endTime = p2;
		m_dsBase._0024wHd();
		return true;
	}

	public void _0024Mye(int p1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Iye(p1);
		if (processingDelegateMissionInfo != null)
		{
			processingDelegateMissionInfo.m_isCompleted = true;
			m_dsBase._0024wHd();
		}
	}

	public void _0024Nye(int p1)
	{
		m_dsBase.m_unlockDelegateMissions.Add(p1);
		m_dsBase._0024wHd();
	}

	public void _0024oye(int p1)
	{
		if (m_dsBase.m_unlockDelegateMissions.Remove(p1))
		{
			m_dsBase._0024wHd();
		}
	}

	public bool _0024Oye(int p1)
	{
		return m_dsBase.m_completedMissions.Contains(p1);
	}

	public void _0024pye(int p1)
	{
		m_dsBase.m_completedMissions.Add(p1);
		m_dsBase._0024wHd();
	}

	public void _0024Pye(int p1)
	{
		m_dsBase.m_slot = p1;
		m_dsBase._0024wHd();
	}

	public int _0024qye()
	{
		return m_dsBase.m_slot;
	}

	public IEnumerable<int> _0024Qye()
	{
		return m_dsBase.m_unlockDelegateMissions;
	}

	public IEnumerable<PendingDelegateMissionInfo> _0024rye()
	{
		return m_dsBase.m_pendingDelegateMissions;
	}

	public IEnumerable<ProcessingDelegateMissionInfo> _0024Rye()
	{
		return m_dsBase.m_processingDelegateMissions;
	}

	public WaitUnlockDelegateMissionInfo _0024sye(int p1)
	{
		return m_dsBase.m_waitUnlockDelegateMissionInfos.Find((WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo) => waitUnlockDelegateMissionInfo.Id == p1);
	}

	public void _0024Sye(WaitUnlockDelegateMissionInfo p1, int p2, int p3)
	{
		if (p1 != null)
		{
			p1.UnlockCondProgress.set_Item(p2, p3);
			m_dsBase._0024wHd();
		}
	}

	public IEnumerable<WaitUnlockDelegateMissionInfo> _0024tye()
	{
		return m_dsBase.m_waitUnlockDelegateMissionInfos;
	}

	public bool _0024Tye(int p1, int p2)
	{
		WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = _0024sye(p1);
		if (waitUnlockDelegateMissionInfo != null)
		{
			return false;
		}
		waitUnlockDelegateMissionInfo = new WaitUnlockDelegateMissionInfo();
		waitUnlockDelegateMissionInfo.Id = p1;
		for (int i = 0; i < p2; i++)
		{
			waitUnlockDelegateMissionInfo.UnlockCondProgress.Add(0);
		}
		m_dsBase.m_waitUnlockDelegateMissionInfos.Add(waitUnlockDelegateMissionInfo);
		m_dsBase._0024wHd();
		return true;
	}

	public bool _0024uye(int p1)
	{
		WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = _0024sye(p1);
		if (waitUnlockDelegateMissionInfo != null)
		{
			m_dsBase.m_waitUnlockDelegateMissionInfos.Remove(waitUnlockDelegateMissionInfo);
			m_dsBase._0024wHd();
			return true;
		}
		return false;
	}

	public void _0024Uye(WaitUnlockDelegateMissionInfo p1)
	{
		if (p1 != null)
		{
			for (int i = 0; i < p1.UnlockCondProgress.Count; i++)
			{
				p1.UnlockCondProgress.set_Item(i, 0);
			}
			m_dsBase._0024wHd();
		}
	}

	public List<WaitCooperateDelegateMissionInfo> _0024vye()
	{
		return m_dsBase.m_waitCooperateMissions;
	}

	public WaitCooperateDelegateMissionInfo _0024Vye(int p1)
	{
		return m_dsBase.m_waitCooperateMissions.Find((WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo) => waitCooperateDelegateMissionInfo.m_id == p1);
	}

	public bool _0024wye(WaitCooperateDelegateMissionInfo p1)
	{
		if (_0024Vye(p1.m_id) != null)
		{
			return false;
		}
		m_dsBase.m_waitCooperateMissions.Add(p1);
		m_dsBase._0024wHd();
		return true;
	}

	public void _0024Wye(int p1)
	{
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024Vye(p1);
		if (waitCooperateDelegateMissionInfo != null)
		{
			m_dsBase.m_waitCooperateMissions.Remove(waitCooperateDelegateMissionInfo);
			m_dsBase._0024wHd();
		}
	}

	public void _0024xye()
	{
		if (_0024vye().Count > 0)
		{
			m_dsBase.m_waitCooperateMissions.Clear();
			m_dsBase._0024wHd();
		}
	}

	public void _0024Xye(int p1, string p2)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Iye(p1);
		if (processingDelegateMissionInfo != null)
		{
			processingDelegateMissionInfo.m_guildSharedInfo.SharedAssistUsers.Add(p2);
			m_dsBase._0024wHd();
			return;
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024Hye(p1);
		if (pendingDelegateMissionInfo != null)
		{
			pendingDelegateMissionInfo.GuildSharedInfo.SharedAssistUsers.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024yye(int p1, DateTime p2, ulong p3)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Iye(p1);
		if (processingDelegateMissionInfo != null)
		{
			if (processingDelegateMissionInfo.m_guildSharedInfo == null)
			{
				processingDelegateMissionInfo.m_guildSharedInfo = new DelegateMissionGuildSharedInfo();
			}
			processingDelegateMissionInfo.m_guildSharedInfo.NextAskSharedTime = p2;
			processingDelegateMissionInfo.m_guildSharedInfo.Seq = p3;
			m_dsBase._0024wHd();
			return;
		}
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024Hye(p1);
		if (pendingDelegateMissionInfo != null)
		{
			if (pendingDelegateMissionInfo.GuildSharedInfo == null)
			{
				pendingDelegateMissionInfo.GuildSharedInfo = new DelegateMissionGuildSharedInfo();
			}
			pendingDelegateMissionInfo.GuildSharedInfo.NextAskSharedTime = p2;
			pendingDelegateMissionInfo.GuildSharedInfo.Seq = p3;
			m_dsBase._0024wHd();
		}
	}

	public void _0024Yye(int p1, DateTime p2, ulong p3)
	{
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = _0024Vye(p1);
		if (waitCooperateDelegateMissionInfo != null)
		{
			waitCooperateDelegateMissionInfo.m_nextAskCooperateTime = p2;
			waitCooperateDelegateMissionInfo.m_guildSeq = p3;
			m_dsBase._0024wHd();
		}
	}

	public void _0024zye(int p1)
	{
		if (!m_dsBase.m_dailyFregmentCharacters.Contains(p1))
		{
			m_dsBase.m_dailyFregmentCharacters.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public void _0024Zye(int p1)
	{
		if (m_dsBase.m_dailyFregmentCharacters.Contains(p1))
		{
			m_dsBase.m_dailyFregmentCharacters.Remove(p1);
			m_dsBase._0024wHd();
		}
	}

	public List<int> _0024aYe()
	{
		return m_dsBase.m_dailyFregmentCharacters;
	}

	public void _0024AYe()
	{
		if (m_dsBase.m_dailyFregmentCharacters.Count > 0)
		{
			m_dsBase.m_dailyFregmentCharacters.Clear();
			m_dsBase._0024wHd();
		}
	}

	public void _0024bYe(int p1, int p2)
	{
		int num = ((!m_dsBase.m_dailyAccpetTimes.TryGetValue(p1, out num)) ? p2 : (num + p2));
		if (num < 0)
		{
			num = 0;
		}
		m_dsBase.m_dailyAccpetTimes.set_Item(p1, num);
		m_dsBase._0024wHd();
	}

	public int _0024BYe(int p1)
	{
		int value = 0;
		m_dsBase.m_dailyAccpetTimes.TryGetValue(p1, out value);
		return value;
	}

	public void _0024cYe()
	{
		if (m_dsBase.m_dailyAccpetTimes.Count > 0)
		{
			m_dsBase.m_dailyAccpetTimes.Clear();
			m_dsBase._0024wHd();
		}
	}

	public void _0024CYe(int p1)
	{
		if (p1 != 0)
		{
			m_dsBase.m_dailyPushlishCooperateTimes += p1;
			if (m_dsBase.m_dailyPushlishCooperateTimes < 0)
			{
				m_dsBase.m_dailyPushlishCooperateTimes = 0;
			}
			m_dsBase._0024wHd();
		}
	}

	public int _0024dYe()
	{
		return m_dsBase.m_dailyPushlishCooperateTimes;
	}

	public void _0024DYe(int p1)
	{
		if (p1 != 0)
		{
			m_dsBase.m_dailyPushblishSharedTimes += p1;
			if (m_dsBase.m_dailyPushblishSharedTimes < 0)
			{
				m_dsBase.m_dailyPushblishSharedTimes = 0;
			}
			m_dsBase._0024wHd();
		}
	}

	public int _0024eYe()
	{
		return m_dsBase.m_dailyPushblishSharedTimes;
	}

	public void _0024EYe(int p1, List<int> p2)
	{
		m_dsBase.m_delegateId2LastSetCharIds.set_Item(p1, p2);
		m_dsBase._0024wHd();
	}

	public List<int> _0024fYe(int p1)
	{
		if (!m_dsBase.m_delegateId2LastSetCharIds.TryGetValue(p1, out var value))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return value;
	}

	public PendingDelegateMissionInfo _0024Hye(int p1)
	{
		return m_dsBase.m_pendingDelegateMissions.Find((PendingDelegateMissionInfo pendingDelegateMissionInfo) => pendingDelegateMissionInfo.Id == p1);
	}

	public ProcessingDelegateMissionInfo _0024iye(HashSet<int> p1, DateTime p2)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = null;
		foreach (ProcessingDelegateMissionInfo item in _0024Rye())
		{
			if ((item.m_isCompleted || !(item.m_endTime < p2)) && !p1.Contains(item.m_id))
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

	public ProcessingDelegateMissionInfo _0024Iye(int p1)
	{
		return m_dsBase.m_processingDelegateMissions.Find((ProcessingDelegateMissionInfo processingDelegateMissionInfo) => processingDelegateMissionInfo.m_id == p1);
	}

	public void _0024lye(int p1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = _0024Iye(p1);
		if (processingDelegateMissionInfo != null)
		{
			m_dsBase.m_processingDelegateMissions.Remove(processingDelegateMissionInfo);
			m_dsBase._0024wHd();
		}
	}

	public void _0024Kye(int p1)
	{
		PendingDelegateMissionInfo pendingDelegateMissionInfo = _0024Hye(p1);
		if (pendingDelegateMissionInfo != null)
		{
			m_dsBase.m_pendingDelegateMissions.Remove(pendingDelegateMissionInfo);
			m_dsBase._0024wHd();
		}
	}

	public void _0024gye(int p1)
	{
		PendingDelegateMissionInfo value = m_dsBase.m_pendingDelegateMissions.get_Item(p1 - 1);
		m_dsBase.m_pendingDelegateMissions.set_Item(p1 - 1, m_dsBase.m_pendingDelegateMissions.get_Item(p1));
		m_dsBase.m_pendingDelegateMissions.set_Item(p1, value);
		m_dsBase._0024wHd();
	}

	public PendingDelegateMissionInfo _0024Gye()
	{
		return m_dsBase.m_pendingDelegateMissions.FirstOrDefault();
	}

	public int _0024hye()
	{
		return m_dsBase.m_pendingDelegateMissions.Count;
	}
}
