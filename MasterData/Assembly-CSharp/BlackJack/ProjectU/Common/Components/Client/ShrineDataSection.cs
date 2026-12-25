using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ShrineDataSection : ShrineDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ShrineDataSectionNtf shrineDataSectionNtf = p1 as ShrineDataSectionNtf;
		_0024PCb((ushort)shrineDataSectionNtf.Version, (ushort)shrineDataSectionNtf.Version);
		ClearInitedData();
		m_lastTributePeriod = shrineDataSectionNtf.LastTributePeriod;
		m_startTime = new DateTime(shrineDataSectionNtf.StartDateTime);
		m_dailyTributeTimes = shrineDataSectionNtf.DailyTributeTimes;
		m_accumulateTributeTimes = shrineDataSectionNtf.AccumulateTributeTimes;
		shrineDataSectionNtf.DailyRewardList.ForEach((int item) =>
		{
			m_dailyRewardList.Add(item);
		});
		shrineDataSectionNtf.AccumulateRewardList.ForEach((int item) =>
		{
			m_accumulateRewardList.Add(item);
		});
		m_lastTributeTimes = shrineDataSectionNtf.LastTributeTimes;
		m_shrineState = (ShrineState)shrineDataSectionNtf.ShrineState;
		m_lastShrineState = (ShrineState)shrineDataSectionNtf.LastShrineState;
		shrineDataSectionNtf.BonusRewardDic.ForEach((ProDictionary proDictionary) =>
		{
			m_bonusRewardDic.Add(proDictionary.Key, proDictionary.Value);
		});
		m_shrineShowId = shrineDataSectionNtf.ShrineShowId;
	}
}
