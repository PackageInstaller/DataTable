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

	public StringTableManagerBase(ClientConfigDataLoaderBase _1)
	{
		m_configLoader = _1;
	}

	public void InitLocalization(string _1)
	{
		SetLocalization(_1);
	}

	public virtual void SetLocalization(string _1)
	{
		if (!string.IsNullOrEmpty(_1) && m_localizationList.Contains(_1) && !(m_currLocalization == _1))
		{
			ClearCurrentLocalizeion();
			m_currLocalization = _1;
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

	public virtual string GetStringInDefaultStringTable(string _1)
	{
		throw new NotImplementedException();
	}
}
