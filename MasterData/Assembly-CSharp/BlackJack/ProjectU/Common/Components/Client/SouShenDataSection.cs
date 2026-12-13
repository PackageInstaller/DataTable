using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SouShenDataSection : SouShenDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		SouShenDataSectionNtf souShenDataSectionNtf = _1 as SouShenDataSectionNtf;
		_0024Kcb((ushort)souShenDataSectionNtf.Version, (ushort)souShenDataSectionNtf.Version);
		GuildHallInfo = PBTransformer._0024oEB(souShenDataSectionNtf.GuildHall);
		SelectCardInfo = PBTransformer._0024lEB(souShenDataSectionNtf.SelectCardInfo);
		ActiveTaskInfo = PBTransformer._0024nEB(souShenDataSectionNtf.ActiveTaskInfo);
		if (souShenDataSectionNtf.AchieveTypeInfos != null)
		{
			foreach (ProSouShenAchieveTypeInfo achieveTypeInfo in souShenDataSectionNtf.AchieveTypeInfos)
			{
				AchievmentTypeInfoDict.set_Item(achieveTypeInfo.AchieveType, PBTransformer._0024zEB(achieveTypeInfo));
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
			SouShenExploreClientData souShenExploreClientData = PBTransformer._0024afB(exploreClientDatum);
			ExploreClientDatas.Add(souShenExploreClientData.AreaId, souShenExploreClientData);
		}
	}
}
