using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ShrineDataSectionBase : DataSection
{
	public int m_curTributePeriod;

	public int m_lastTributePeriod;

	public DateTime m_startTime;

	public int m_dailyTributeTimes;

	public int m_accumulateTributeTimes;

	public int m_lastTributeTimes;

	public ShrineState m_shrineState;

	public ShrineState m_lastShrineState;

	public HashSet<int> m_dailyRewardList = new HashSet<int>();

	public HashSet<int> m_accumulateRewardList = new HashSet<int>();

	public Dictionary<int, int> m_bonusRewardDic = new Dictionary<int, int>();

	public int m_shrineShowId;

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Shrine;
	}

	public override void ClearInitedData()
	{
		m_curTributePeriod = 0;
		m_dailyTributeTimes = 0;
		m_accumulateTributeTimes = 0;
		m_lastTributeTimes = 0;
		m_dailyRewardList.Clear();
		m_accumulateRewardList.Clear();
		m_bonusRewardDic.Clear();
		m_shrineState = ShrineState.None;
		m_lastShrineState = ShrineState.None;
		m_shrineShowId = 0;
	}
}
