using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DebugFloatGraph
{
	public string m_UniqueFloatName = "";

	public int m_SamplesCount = 20;

	public List<float> m_FloatValuesList;

	public float m_GraphValueLengh;

	public float m_MinValue;

	public float m_MaxValue;

	public bool m_AutoAdjustMinMaxRange;

	public float m_TimeBeforeRemove;

	public float m_TimeBeforeRemoveCounter;

	public DebugFloatGraph()
	{
	}

	public DebugFloatGraph(string UniqueFloatName, int SamplesCount, float GraphValueLengh, bool AutoAdjustMinMaxRange, float TimeBeforeRemove)
	{
		m_UniqueFloatName = UniqueFloatName;
		m_SamplesCount = SamplesCount;
		m_FloatValuesList = new List<float>();
		m_GraphValueLengh = GraphValueLengh;
		m_AutoAdjustMinMaxRange = AutoAdjustMinMaxRange;
		m_TimeBeforeRemove = TimeBeforeRemove;
	}

	public void AddValue(float NewFloatVal)
	{
		m_FloatValuesList.Add(NewFloatVal);
		if (Mathf.Abs(GetMaximumValue()) > Mathf.Abs(GetMinimumValue()))
		{
			m_MaxValue = Mathf.Abs(GetMaximumValue());
			m_MinValue = 0f - Mathf.Abs(GetMaximumValue());
		}
		else
		{
			m_MaxValue = Mathf.Abs(GetMinimumValue());
			m_MinValue = 0f - Mathf.Abs(GetMinimumValue());
		}
		if (m_AutoAdjustMinMaxRange && Mathf.Abs(NewFloatVal) > m_GraphValueLengh)
		{
			m_GraphValueLengh = Mathf.Abs(NewFloatVal);
		}
		if (GetDidReachMaxSamples())
		{
			m_FloatValuesList.RemoveAt(0);
		}
		m_TimeBeforeRemoveCounter = 0f;
	}

	public bool GetDidReachMaxSamples()
	{
		return m_FloatValuesList.Count > m_SamplesCount;
	}

	public float GetMinimumValue()
	{
		float num = float.PositiveInfinity;
		for (int i = 0; i < m_FloatValuesList.Count; i++)
		{
			if (m_FloatValuesList.get_Item(i) < num)
			{
				num = m_FloatValuesList.get_Item(i);
			}
		}
		return num;
	}

	public float GetMaximumValue()
	{
		float num = float.NegativeInfinity;
		for (int i = 0; i < m_FloatValuesList.Count; i++)
		{
			if (m_FloatValuesList.get_Item(i) > num)
			{
				num = m_FloatValuesList.get_Item(i);
			}
		}
		return num;
	}
}
