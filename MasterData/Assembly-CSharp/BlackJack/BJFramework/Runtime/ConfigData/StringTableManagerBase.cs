using System;
using System.Collections.Generic;

namespace BlackJack.BJFramework.Runtime.ConfigData;

public abstract class StringTableManagerBase
{
	protected ClientConfigDataLoaderBase m_configLoader;

	protected string m_currLocalization;

	protected List<string> m_localizationList = new List<string>();

	protected bool m_isInitLoadDefaultStringTable;

	public string CurrLocalization => m_currLocalization;

	public List<string> LocalizationList => new List<string>(m_localizationList);

	public StringTableManagerBase(ClientConfigDataLoaderBase p1)
	{
		m_configLoader = p1;
	}

	public void InitLocalization(string p1)
	{
		SetLocalization(p1);
	}

	public virtual void SetLocalization(string p1)
	{
		if (!string.IsNullOrEmpty(p1) && m_localizationList.Contains(p1) && !(m_currLocalization == p1))
		{
			ClearCurrentLocalizeion();
			m_currLocalization = p1;
			if (m_isInitLoadDefaultStringTable)
			{
				InitDefaultStringTable();
			}
		}
	}

	protected virtual void InitDefaultStringTable()
	{
		throw new NotImplementedException();
	}

	protected virtual void ClearCurrentLocalizeion()
	{
		throw new NotImplementedException();
	}

	public virtual string GetStringInDefaultStringTable(string p1)
	{
		throw new NotImplementedException();
	}
}
