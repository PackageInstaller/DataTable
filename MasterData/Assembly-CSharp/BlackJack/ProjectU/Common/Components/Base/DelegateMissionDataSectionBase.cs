using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DelegateMissionDataSectionBase : DataSection
{
	public List<WaitUnlockDelegateMissionInfo> m_waitUnlockDelegateMissionInfos = new List<WaitUnlockDelegateMissionInfo>();

	public HashSet<int> m_unlockDelegateMissions = new HashSet<int>();

	public List<PendingDelegateMissionInfo> m_pendingDelegateMissions = new List<PendingDelegateMissionInfo>();

	public List<ProcessingDelegateMissionInfo> m_processingDelegateMissions = new List<ProcessingDelegateMissionInfo>();

	public HashSet<int> m_completedMissions = new HashSet<int>();

	public int m_slot;

	public List<WaitCooperateDelegateMissionInfo> m_waitCooperateMissions = new List<WaitCooperateDelegateMissionInfo>();

	public List<int> m_dailyFregmentCharacters = new List<int>();

	public Dictionary<int, int> m_dailyAccpetTimes = new Dictionary<int, int>();

	public int m_dailyPushlishCooperateTimes;

	public int m_dailyPushblishSharedTimes;

	public Dictionary<int, List<int>> m_delegateId2LastSetCharIds = new Dictionary<int, List<int>>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_DelegateMission;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_unlockDelegateMissions.Clear();
		m_processingDelegateMissions.Clear();
		m_completedMissions.Clear();
		m_waitUnlockDelegateMissionInfos.Clear();
		m_waitCooperateMissions.Clear();
		m_dailyFregmentCharacters.Clear();
		m_dailyAccpetTimes.Clear();
		m_pendingDelegateMissions.Clear();
		m_delegateId2LastSetCharIds.Clear();
	}
}
