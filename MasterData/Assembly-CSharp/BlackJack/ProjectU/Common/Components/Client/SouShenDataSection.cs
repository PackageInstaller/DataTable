using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SouShenDataSection : SouShenDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		SouShenDataSectionNtf souShenDataSectionNtf = p1 as SouShenDataSectionNtf;
		_0024PCb((ushort)souShenDataSectionNtf.Version, (ushort)souShenDataSectionNtf.Version);
		GuildHallInfo = PBTransformer._0024VfB(souShenDataSectionNtf.GuildHall);
		SelectCardInfo = PBTransformer._0024SfB(souShenDataSectionNtf.SelectCardInfo);
		ActiveTaskInfo = PBTransformer._0024UfB(souShenDataSectionNtf.ActiveTaskInfo);
		if (souShenDataSectionNtf.AchieveTypeInfos != null)
		{
			foreach (ProSouShenAchieveTypeInfo achieveTypeInfo in souShenDataSectionNtf.AchieveTypeInfos)
			{
				AchievmentTypeInfoDict.set_Item(achieveTypeInfo.AchieveType, PBTransformer._0024GFB(achieveTypeInfo));
			}
		}
		foreach (int finishedExploreEvent in souShenDataSectionNtf.FinishedExploreEvents)
		{
			FinishedExploreEvents.Add(finishedExploreEvent);
		}
		foreach (ProInt2LongPair exploreEventStartTime in souShenDataSectionNtf.ExploreEventStartTimes)
		{
			ExploreEventStartTimes.Add(exploreEventStartTime.Key, new DateTime(exploreEventStartTime.Value));
		}
		foreach (ProSouShenExploreClientData exploreClientDatum in souShenDataSectionNtf.ExploreClientData)
		{
			SouShenExploreClientData souShenExploreClientData = PBTransformer._0024HFB(exploreClientDatum);
			ExploreClientDatas.Add(souShenExploreClientData.AreaId, souShenExploreClientData);
		}
	}
}
