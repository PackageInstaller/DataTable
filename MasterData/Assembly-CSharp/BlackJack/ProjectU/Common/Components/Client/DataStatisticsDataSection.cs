using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class DataStatisticsDataSection : DataStatisticsDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		DataStatisticsDataSectionNtf dataStatisticsDataSectionNtf = _1 as DataStatisticsDataSectionNtf;
		_0024Kcb((ushort)dataStatisticsDataSectionNtf.Version, (ushort)dataStatisticsDataSectionNtf.Version);
		ClearInitedData();
		foreach (ProStatisticalData data in dataStatisticsDataSectionNtf.Datas)
		{
			m_singleData.Add((StatisticalDataType)data.TypeId, data.Nums);
		}
		foreach (ProStatisticalKeyValueData keyData in dataStatisticsDataSectionNtf.KeyDatas)
		{
			Dictionary<int, long> dictionary = new Dictionary<int, long>();
			foreach (StatisticalKeyValue subKeyDatum in keyData.SubKeyData)
			{
				dictionary.Add(subKeyDatum.Key, subKeyDatum.Value);
			}
			m_keyValueData.Add((StatisticalDataType)keyData.TypeId, dictionary);
		}
		foreach (ProStatisticalData dailyData in dataStatisticsDataSectionNtf.DailyDatas)
		{
			m_dailySingleData.Add((StatisticalDataType)dailyData.TypeId, dailyData.Nums);
		}
		foreach (ProStatisticalKeyValueData dailyKeyData in dataStatisticsDataSectionNtf.DailyKeyDatas)
		{
			Dictionary<int, long> dictionary2 = new Dictionary<int, long>();
			foreach (StatisticalKeyValue subKeyDatum2 in dailyKeyData.SubKeyData)
			{
				dictionary2.Add(subKeyDatum2.Key, subKeyDatum2.Value);
			}
			m_dailyKeyValueData.Add((StatisticalDataType)dailyKeyData.TypeId, dictionary2);
		}
		foreach (ProCharStatisticalData charData in dataStatisticsDataSectionNtf.CharDatas)
		{
			Dictionary<CharStatisticalDataType, long> dictionary3 = new Dictionary<CharStatisticalDataType, long>();
			foreach (ProStatisticalData datum in charData.Data)
			{
				dictionary3.Add((CharStatisticalDataType)datum.TypeId, datum.Nums);
			}
			m_characterData.Add(charData.CharId, dictionary3);
		}
		foreach (ProCharStatisticalKeyValueData charKeyData in dataStatisticsDataSectionNtf.CharKeyDatas)
		{
			Dictionary<CharStatisticalDataType, Dictionary<int, long>> dictionary4 = new Dictionary<CharStatisticalDataType, Dictionary<int, long>>();
			foreach (ProStatisticalKeyValueData keyDatum in charKeyData.KeyData)
			{
				Dictionary<int, long> dictionary5 = new Dictionary<int, long>();
				foreach (StatisticalKeyValue subKeyDatum3 in keyDatum.SubKeyData)
				{
					dictionary5.Add(subKeyDatum3.Key, subKeyDatum3.Value);
				}
				dictionary4.Add((CharStatisticalDataType)keyDatum.TypeId, dictionary5);
			}
			m_characterKeyValueData.Add(charKeyData.CharId, dictionary4);
		}
	}
}
