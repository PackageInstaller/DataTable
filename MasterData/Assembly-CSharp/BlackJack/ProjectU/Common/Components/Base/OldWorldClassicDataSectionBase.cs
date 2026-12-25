using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class OldWorldClassicDataSectionBase : DataSection
{
	public List<GameFunctionType> m_weeklyTreasureBoxGet = new List<GameFunctionType>();

	public bool m_weeklyCurrencyGet;

	public List<List<GameFunctionType>> m_openFunctionTypeOnWeeklyRefresh = new List<List<GameFunctionType>>();

	public DateTime m_lastCurrencyRefreshTime;

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_OldWorldClassic;
	}

	public override void ClearInitedData()
	{
		m_weeklyTreasureBoxGet.Clear();
		m_openFunctionTypeOnWeeklyRefresh.Clear();
	}
}
