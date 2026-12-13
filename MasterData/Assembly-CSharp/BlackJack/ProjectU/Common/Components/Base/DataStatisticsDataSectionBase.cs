using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DataStatisticsDataSectionBase : DataSection
{
	public Dictionary<StatisticalDataType, long> m_singleData = new Dictionary<StatisticalDataType, long>();

	public Dictionary<StatisticalDataType, Dictionary<int, long>> m_keyValueData = new Dictionary<StatisticalDataType, Dictionary<int, long>>();

	public Dictionary<StatisticalDataType, long> m_dailySingleData = new Dictionary<StatisticalDataType, long>();

	public Dictionary<StatisticalDataType, Dictionary<int, long>> m_dailyKeyValueData = new Dictionary<StatisticalDataType, Dictionary<int, long>>();

	public Dictionary<int, Dictionary<CharStatisticalDataType, long>> m_characterData = new Dictionary<int, Dictionary<CharStatisticalDataType, long>>();

	public Dictionary<int, Dictionary<CharStatisticalDataType, Dictionary<int, long>>> m_characterKeyValueData = new Dictionary<int, Dictionary<CharStatisticalDataType, Dictionary<int, long>>>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_DataStatistics;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_singleData.Clear();
		m_keyValueData.Clear();
		m_dailySingleData.Clear();
		m_dailyKeyValueData.Clear();
		m_characterData.Clear();
		m_characterKeyValueData.Clear();
	}
}
