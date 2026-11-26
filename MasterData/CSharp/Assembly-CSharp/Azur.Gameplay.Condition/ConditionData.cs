using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;

namespace Azur.Gameplay.Condition;

public class ConditionData
{
	private bool m_IsLogicCondition;

	private ECondType m_EWorldConditionType;

	private ELogicConditionType m_LogicConditionType;

	private List<int> m_ParamList;

	private List<ConditionData> m_SubConditionDataList;

	public bool IsLogicCondition => m_IsLogicCondition;

	public ECondType EWorldConditionType => m_EWorldConditionType;

	public ELogicConditionType LogicConditionType => m_LogicConditionType;

	public List<int> ParamList => m_ParamList;

	public List<ConditionData> SubConditionDataList => m_SubConditionDataList;

	public void OnReset()
	{
		m_ParamList?.Clear();
		if (m_SubConditionDataList != null)
		{
			foreach (ConditionData subConditionData in m_SubConditionDataList)
			{
				subConditionData.OnReset();
				PoolManager.Instance.FastRecycle(subConditionData);
			}
			m_SubConditionDataList.Clear();
		}
		m_IsLogicCondition = false;
	}

	public void InitLogicCondition(ELogicConditionType logicConditionType)
	{
		m_IsLogicCondition = true;
		m_LogicConditionType = logicConditionType;
	}

	public void InitWorldCondition(ECondType eWorldConditionType)
	{
		m_IsLogicCondition = false;
		m_EWorldConditionType = eWorldConditionType;
	}

	public void InitParams(List<int> paramList, bool skipFirst = true)
	{
		if (m_ParamList == null)
		{
			m_ParamList = new List<int>();
		}
		m_ParamList.Clear();
		for (int i = 0; i < paramList.Count; i++)
		{
			if (!((i == 0) & skipFirst))
			{
				m_ParamList.Add(paramList.get_Item(i));
			}
		}
	}

	public void AddSubConditionData(ConditionData subConditionData)
	{
		if (m_SubConditionDataList == null)
		{
			m_SubConditionDataList = new List<ConditionData>();
		}
		m_SubConditionDataList.Add(subConditionData);
	}
}
