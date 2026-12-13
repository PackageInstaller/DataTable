using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class OldWorldClassicDataSection : OldWorldClassicDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		OldWorldClassicDataSectionNtf oldWorldClassicDataSectionNtf = _1 as OldWorldClassicDataSectionNtf;
		m_weeklyCurrencyGet = oldWorldClassicDataSectionNtf.WeeklyCurrencyGet;
		foreach (int item in oldWorldClassicDataSectionNtf.WeeklyTreasureBoxGet)
		{
			m_weeklyTreasureBoxGet.Add((GameFunctionType)item);
		}
		foreach (ProInt32List item2 in oldWorldClassicDataSectionNtf.OpenFunctionTypeOnWeeklyRefresh)
		{
			List<GameFunctionType> list = new List<GameFunctionType>();
			foreach (int value in item2.Values)
			{
				list.Add((GameFunctionType)value);
			}
			m_openFunctionTypeOnWeeklyRefresh.Add(list);
		}
		m_lastCurrencyRefreshTime = new DateTime(oldWorldClassicDataSectionNtf.LastCurrencyRefreshTime);
		_0024jcb((ushort)oldWorldClassicDataSectionNtf.Version, (ushort)oldWorldClassicDataSectionNtf.Version);
	}
}
