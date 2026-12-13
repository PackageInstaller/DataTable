using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TearlessGateDataSection : TearlessGateDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		TearlessGateDataSectionNtf tearlessGateDataSectionNtf = _1 as TearlessGateDataSectionNtf;
		_0024jcb((ushort)tearlessGateDataSectionNtf.Version, (ushort)tearlessGateDataSectionNtf.Version);
		GameInfo = PBTransformer._0024ofB(tearlessGateDataSectionNtf.GameInfo);
		WeeklyCompleteTimes = tearlessGateDataSectionNtf.WeeklyCompleteTimes;
		WeeklyRewardIdxSet = new HashSet<int>(tearlessGateDataSectionNtf.WeeklyRewardIdxSet);
		foreach (KeyValuePair<int, int> item in tearlessGateDataSectionNtf.FacultyLevelDict)
		{
			m_facultyIdToLevelDict.Add(item.Key, item.Value);
		}
		m_handbookCollectedItems.AddRange(tearlessGateDataSectionNtf.HandbookCollectedItems);
		m_handbookReceivedItems.AddRange(tearlessGateDataSectionNtf.HandbookReceivedItems);
		m_handbookReceivedSerieses.AddRange(tearlessGateDataSectionNtf.HandbookReceivedSerieses);
		foreach (KeyValuePair<int, ProInt32List> handbookReceivedChapter in tearlessGateDataSectionNtf.HandbookReceivedChapters)
		{
			m_handbookReceivedChapters.Add(handbookReceivedChapter.Key, PBTransformer._0024LYb(handbookReceivedChapter.Value));
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		GameInfo = null;
		WeeklyCompleteTimes = 0;
		WeeklyRewardIdxSet.Clear();
		m_facultyIdToLevelDict.Clear();
		m_handbookCollectedItems.Clear();
		m_handbookReceivedItems.Clear();
		m_handbookReceivedSerieses.Clear();
		m_handbookReceivedChapters.Clear();
	}
}
