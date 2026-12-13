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

	protected virtual void OnAnalyzeParams(DelegateAcceptCondInfo _1)
	{
	}

	protected void AddParamInfo(EDelegateConditionParamType _1)
	{
		DelegateConditionParamInfo conditionParamInfo = DelegateUIUtility.GetConditionParamInfo(_1);
		m_paramInfoList.Add(conditionParamInfo);
	}

	protected void AddParam(int _1)
	{
		m_paramList.Add(_1);
	}

	protected void ClearParams()
	{
		m_paramList.Clear();
	}

	protected int GetParam(int _1)
	{
		if (m_paramList != null && _1 >= 0 && _1 < m_paramList.Count)
		{
			return m_paramList.get_Item(_1);
		}
		return 0;
	}

	public abstract int GetCount(IStaticActor _1);

	public abstract bool CheckCountComplete(int _1, int _1);

	public string GetProgressStr(DelegateAcceptCondInfo _1, int _1)
	{
		return GetStr(_1, _1: true, _1);
	}

	public string GetTargetStr(DelegateAcceptCondInfo _1)
	{
		return GetStr(_1, _1: false, 0);
	}

	public void AnalyzeParams(DelegateAcceptCondInfo _1)
	{
		ClearParams();
		OnAnalyzeParams(_1);
	}

	public void AnalyzeParams(int _1, int _1)
	{
		ClearParams();
		AddParam(_1);
		AddParam(_1);
	}

	public string GetTargetStr(int _1)
	{
		try
		{
			string format = ConfigDataUtils._0024MGb(m_descFormat);
			object[] array = new object[m_paramInfoList.Count + 1];
			array[m_paramInfoList.Count] = _1.ToString();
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

	public string GetProgressStr(int _1, int _1)
	{
		try
		{
			string format = ConfigDataUtils._0024MGb(m_progressFormat);
			object[] array = new object[m_paramInfoList.Count + 2];
			array[m_paramInfoList.Count] = _1.ToString();
			array[m_paramInfoList.Count + 1] = _1.ToString();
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

	public virtual int GetMaxCount(DelegateAcceptCondInfo _1)
	{
		return _1.Count;
	}

	private string GetStr(DelegateAcceptCondInfo _1, bool _1, int _1)
	{
		AnalyzeParams(_1);
		try
		{
			string format;
			object[] array;
			if (_1)
			{
				format = ConfigDataUtils._0024MGb(m_progressFormat);
				array = new object[m_paramInfoList.Count + 2];
				array[m_paramInfoList.Count] = _1.ToString();
				array[m_paramInfoList.Count + 1] = GetMaxCount(_1).ToString();
			}
			else
			{
				format = ConfigDataUtils._0024MGb(m_descFormat);
				array = new object[m_paramInfoList.Count + 1];
				array[m_paramInfoList.Count] = GetMaxCount(_1).ToString();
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
