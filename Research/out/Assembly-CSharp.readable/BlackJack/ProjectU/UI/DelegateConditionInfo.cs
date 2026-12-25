using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public abstract class DelegateConditionInfo
{
	protected string m_descFormat = string.Empty;

	protected string m_progressFormat = string.Empty;

	protected List<DelegateConditionParamInfo> m_paramInfoList = new List<DelegateConditionParamInfo>();

	protected List<int> m_paramList = new List<int>();

	public abstract DelegateCondType condType { get; }

	protected DelegateConditionInfo()
	{
		ConfigDataDelegateCondTypeInfo configDataDelegateCondTypeInfo = ConfigDataLoader.Instance.GetConfigDataDelegateCondTypeInfo((int)condType);
		m_descFormat = configDataDelegateCondTypeInfo.DescStrKey;
		m_progressFormat = configDataDelegateCondTypeInfo.Desc2StrKey;
	}

	public void InitParamInfoList()
	{
		OnInitParamInfoList();
	}

	protected virtual void OnInitParamInfoList()
	{
	}

	protected virtual void OnAnalyzeParams(DelegateAcceptCondInfo p1)
	{
	}

	protected void AddParamInfo(EDelegateConditionParamType p1)
	{
		DelegateConditionParamInfo conditionParamInfo = DelegateUIUtility.GetConditionParamInfo(p1);
		m_paramInfoList.Add(conditionParamInfo);
	}

	protected void AddParam(int p1)
	{
		m_paramList.Add(p1);
	}

	protected void ClearParams()
	{
		m_paramList.Clear();
	}

	protected int GetParam(int p1)
	{
		if (m_paramList != null && p1 >= 0 && p1 < m_paramList.Count)
		{
			return m_paramList.get_Item(p1);
		}
		return 0;
	}

	public abstract int GetCount(IStaticActor p1);

	public abstract bool CheckCountComplete(int p1, int p2);

	public string GetProgressStr(DelegateAcceptCondInfo p1, int p2)
	{
		return GetStr(p1, p2: true, p2);
	}

	public string GetTargetStr(DelegateAcceptCondInfo p1)
	{
		return GetStr(p1, p2: false, 0);
	}

	public void AnalyzeParams(DelegateAcceptCondInfo p1)
	{
		ClearParams();
		OnAnalyzeParams(p1);
	}

	public void AnalyzeParams(int p1, int p2)
	{
		ClearParams();
		AddParam(p1);
		AddParam(p2);
	}

	public string GetTargetStr(int p1)
	{
		try
		{
			string format = ConfigDataUtils._0024Shb(m_descFormat);
			object[] array = new object[m_paramInfoList.Count + 1];
			array[m_paramInfoList.Count] = p1.ToString();
			for (int i = 0; i < m_paramInfoList.Count; i++)
			{
				DelegateConditionParamInfo delegateConditionParamInfo = m_paramInfoList.get_Item(i);
				array[i] = delegateConditionParamInfo.GetString(m_paramList.get_Item(i));
			}
			return string.Format(format, array);
		}
		catch
		{
		}
		return string.Empty;
	}

	public string GetProgressStr(int p1, int p2)
	{
		try
		{
			string format = ConfigDataUtils._0024Shb(m_progressFormat);
			object[] array = new object[m_paramInfoList.Count + 2];
			array[m_paramInfoList.Count] = p1.ToString();
			array[m_paramInfoList.Count + 1] = p2.ToString();
			for (int i = 0; i < m_paramInfoList.Count; i++)
			{
				DelegateConditionParamInfo delegateConditionParamInfo = m_paramInfoList.get_Item(i);
				array[i] = delegateConditionParamInfo.GetString(m_paramList.get_Item(i));
			}
			return string.Format(format, array);
		}
		catch
		{
		}
		return string.Empty;
	}

	public virtual int GetMaxCount(DelegateAcceptCondInfo p1)
	{
		return p1.Count;
	}

	private string GetStr(DelegateAcceptCondInfo p1, bool p2, int p3)
	{
		AnalyzeParams(p1);
		try
		{
			string format;
			object[] array;
			if (p2)
			{
				format = ConfigDataUtils._0024Shb(m_progressFormat);
				array = new object[m_paramInfoList.Count + 2];
				array[m_paramInfoList.Count] = p3.ToString();
				array[m_paramInfoList.Count + 1] = GetMaxCount(p1).ToString();
			}
			else
			{
				format = ConfigDataUtils._0024Shb(m_descFormat);
				array = new object[m_paramInfoList.Count + 1];
				array[m_paramInfoList.Count] = GetMaxCount(p1).ToString();
			}
			for (int i = 0; i < m_paramInfoList.Count; i++)
			{
				DelegateConditionParamInfo delegateConditionParamInfo = m_paramInfoList.get_Item(i);
				array[i] = delegateConditionParamInfo.GetString(m_paramList.get_Item(i));
			}
			return string.Format(format, array);
		}
		catch
		{
		}
		return string.Empty;
	}
}
