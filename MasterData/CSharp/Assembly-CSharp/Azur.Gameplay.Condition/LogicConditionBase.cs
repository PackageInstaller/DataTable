using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public abstract class LogicConditionBase : ILogicCond, IBaseCond
{
	protected List<IBaseCond> m_SubConditionList = new List<IBaseCond>();

	protected bool m_NeedUpdate;

	private Action<int> m_ChangeCallback;

	private int m_ID;

	private ELogicConditionType m_CondType;

	public void Init(int id, ConditionData conditionData, Action<int> changeCallback)
	{
		m_ID = id;
		m_ChangeCallback = changeCallback;
		m_CondType = conditionData.LogicConditionType;
		if (conditionData.SubConditionDataList != null)
		{
			foreach (ConditionData subConditionData in conditionData.SubConditionDataList)
			{
				IBaseCond item = AzurWorld.ConditionMgr.CreateCond(subConditionData, OnSubconditionChange, isSub: true);
				m_SubConditionList.Add(item);
			}
		}
		OnInit();
	}

	public bool CheckCond()
	{
		return OnCheckEnd();
	}

	public void Clear()
	{
		foreach (IBaseCond subCondition in m_SubConditionList)
		{
			AzurWorld.ConditionMgr.Free(subCondition);
		}
		m_SubConditionList.Clear();
		OnClear();
		m_ChangeCallback = null;
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	public int GetId()
	{
		return m_ID;
	}

	public void SetVariable<T>(string key, T value)
	{
		foreach (IBaseCond subCondition in m_SubConditionList)
		{
			subCondition.SetVariable(key, value);
		}
	}

	public bool NeedUpdate()
	{
		return m_NeedUpdate;
	}

	public ELogicConditionType GetCondType()
	{
		return m_CondType;
	}

	protected abstract void OnInit();

	protected abstract void OnClear();

	protected abstract void OnUpdate(float deltaTime);

	protected abstract bool OnCheckEnd();

	protected void NotifyConditionChange()
	{
		m_ChangeCallback?.Invoke(m_ID);
	}

	private void OnSubconditionChange(int subID)
	{
		NotifyConditionChange();
	}
}
