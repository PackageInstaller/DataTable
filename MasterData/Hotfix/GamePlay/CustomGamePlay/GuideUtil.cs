using CSnap.Core;

namespace CustomGamePlay;

public static class GuideUtil
{
	public static void SynchronizeGuideData_Client(World world, int guideId, VersionList<int> guideIdList)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendGuideDataReliable>.Index) is SendGuideDataReliable sendGuideDataReliable)
		{
			sendGuideDataReliable.CurrentGuideId = guideId;
			sendGuideDataReliable.GuideCompleteList = new VersionList<int>(guideIdList);
			ReliableEventUtil.ClientSendReliableEvent(world, sendGuideDataReliable);
		}
	}

	public static void SynchronizeGuideTrigger_Client(World world, int nextGuideId, int nextGuideStepId, VersionList<int> dataList)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendGuideTriggerIdReliable>.Index) is SendGuideTriggerIdReliable sendGuideTriggerIdReliable)
		{
			sendGuideTriggerIdReliable.GuideId = nextGuideId;
			sendGuideTriggerIdReliable.GuideStepId = nextGuideStepId;
			sendGuideTriggerIdReliable.GuideDataList = dataList;
			ReliableEventUtil.ClientSendReliableEvent(world, sendGuideTriggerIdReliable);
		}
	}
}
