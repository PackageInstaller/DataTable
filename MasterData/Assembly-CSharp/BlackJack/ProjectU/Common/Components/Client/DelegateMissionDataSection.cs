using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class DelegateMissionDataSection : DelegateMissionDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		DelegateMissionDataSectionNtf delegateMissionDataSectionNtf = _1 as DelegateMissionDataSectionNtf;
		_0024Kcb((ushort)delegateMissionDataSectionNtf.Version, (ushort)delegateMissionDataSectionNtf.Version);
		ClearInitedData();
		foreach (int unlockMission in delegateMissionDataSectionNtf.UnlockMissions)
		{
			m_unlockDelegateMissions.Add(unlockMission);
		}
		foreach (ProPendingDelegateMissionInfo pendingMission in delegateMissionDataSectionNtf.PendingMissions)
		{
			m_pendingDelegateMissions.Add(PBTransformer._0024Czb(pendingMission));
		}
		foreach (ProProcessingDelegateMissionInfo processingMission in delegateMissionDataSectionNtf.ProcessingMissions)
		{
			m_processingDelegateMissions.Add(PBTransformer._0024Dzb(processingMission));
		}
		foreach (int completedMission in delegateMissionDataSectionNtf.CompletedMissions)
		{
			m_completedMissions.Add(completedMission);
		}
		m_slot = delegateMissionDataSectionNtf.Slot;
		foreach (ProWaitUnlockDelegateMissionInfo waitUnlockInfo in delegateMissionDataSectionNtf.WaitUnlockInfos)
		{
			WaitUnlockDelegateMissionInfo waitUnlockDelegateMissionInfo = new WaitUnlockDelegateMissionInfo();
			waitUnlockDelegateMissionInfo.Id = waitUnlockInfo.Id;
			waitUnlockDelegateMissionInfo.UnlockCondProgress.AddRange(waitUnlockInfo.UnlockCondProgress);
			m_waitUnlockDelegateMissionInfos.Add(waitUnlockDelegateMissionInfo);
		}
		foreach (ProWaitCooperateDelegateMissionInfo waitCooperateInfo in delegateMissionDataSectionNtf.WaitCooperateInfos)
		{
			m_waitCooperateMissions.Add(PBTransformer._0024Ezb(waitCooperateInfo));
		}
		m_dailyFregmentCharacters.AddRange(delegateMissionDataSectionNtf.DailyFregmentCharacters);
		foreach (ProDictionary dailyAccpetTime in delegateMissionDataSectionNtf.DailyAccpetTimes)
		{
			m_dailyAccpetTimes.Add(dailyAccpetTime.Key, dailyAccpetTime.Value);
		}
		m_dailyPushblishSharedTimes = delegateMissionDataSectionNtf.DailyPushblishSharedTimes;
		m_dailyPushlishCooperateTimes = delegateMissionDataSectionNtf.DailyPushlishCooperateTimes;
		foreach (KeyValuePair<int, ProInt32List> delegateId2LastSetCharId in delegateMissionDataSectionNtf.DelegateId2LastSetCharIds)
		{
			m_delegateId2LastSetCharIds.Add(delegateId2LastSetCharId.Key, PBTransformer._0024rYb(delegateId2LastSetCharId.Value));
		}
	}
}
