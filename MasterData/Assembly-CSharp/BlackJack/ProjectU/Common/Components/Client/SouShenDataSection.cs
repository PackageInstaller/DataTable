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
		_0024jcb((ushort)souShenDataSectionNtf.Version, (ushort)souShenDataSectionNtf.Version);
		GuildHallInfo = PBTransformer._0024AEB(souShenDataSectionNtf.GuildHall);
		SelectCardInfo = PBTransformer._0024XeB(souShenDataSectionNtf.SelectCardInfo);
		ActiveTaskInfo = PBTransformer._0024ZeB(souShenDataSectionNtf.ActiveTaskInfo);
		if (souShenDataSectionNtf.AchieveTypeInfos != null)
		{
			foreach (ProSouShenAchieveTypeInfo achieveTypeInfo in souShenDataSectionNtf.AchieveTypeInfos)
			{
				AchievmentTypeInfoDict.set_Item(achieveTypeInfo.AchieveType, PBTransformer._0024LEB(achieveTypeInfo));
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
			SouShenExploreClientData souShenExploreClientData = PBTransformer._0024MEB(exploreClientDatum);
			ExploreClientDatas.Add(souShenExploreClientData.AreaId, souShenExploreClientData);
		}
	}
}
