using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ActivityCampDataSection : ActivityCampDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ActivityCampDataSectionNtf activityCampDataSectionNtf = _1 as ActivityCampDataSectionNtf;
		_0024Kcb((ushort)activityCampDataSectionNtf.Version, (ushort)activityCampDataSectionNtf.Version);
		foreach (ProDictionary timelineId2PlayTime in activityCampDataSectionNtf.TimelineId2PlayTimes)
		{
			m_timelineId2PlayTimes.set_Item(timelineId2PlayTime.Key, timelineId2PlayTime.Value);
		}
		foreach (ProActivityOperationInfo operationInfo in activityCampDataSectionNtf.OperationInfos)
		{
			m_operationInCampInfos.set_Item(operationInfo.OperationId, PBTransformer._0024fVb(operationInfo));
		}
		foreach (ProActivityCampInfo campInfo in activityCampDataSectionNtf.CampInfos)
		{
			m_campInfos.set_Item(campInfo.Id, PBTransformer._0024eVb(campInfo));
		}
		m_rewardReceivedCollection.AddRange(activityCampDataSectionNtf.RewardReceivedCollection);
		_0024xuc();
	}
}
