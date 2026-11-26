using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;

namespace Azur.Gameplay.Condition;

public abstract class WorldCondBase : IWorldCond, IBaseCond
{
	private int m_Id;

	private List<int> m_CondList;

	private string m_LanguageKey;

	private Action<int> m_ChangeCallback;

	protected bool m_NeedUpdate;

	protected Action<int> GetChangeCallback => m_ChangeCallback;

	public ECondType GetCondType()
	{
		return OnGetCondType();
	}

	protected abstract ECondType OnGetCondType();

	public int GetId()
	{
		return m_Id;
	}

	public void Init(int id, ConditionData conditionData, Action<int> changeCallback)
	{
		Init(id, conditionData.ParamList, string.Empty, changeCallback);
	}

	public void Init(int id, List<int> cond, Action<int> changeCallback)
	{
		Init(id, cond, string.Empty, changeCallback);
	}

	public void Init(int id, List<int> cond, string languageKey, Action<int> changeCallback)
	{
		if (m_CondList == null)
		{
			m_CondList = AzurCollectionPool<List<int>, int>.Get();
		}
		m_CondList.Clear();
		if (cond != null)
		{
			m_CondList.AddRange(cond);
		}
		m_Id = id;
		m_LanguageKey = languageKey;
		m_ChangeCallback = changeCallback;
		OnInit(cond);
	}

	protected abstract void OnInit(List<int> cond);

	public bool CheckCond()
	{
		return OnCheckCond();
	}

	protected abstract bool OnCheckCond();

	public string ShowMsg()
	{
		return OnShowMsg();
	}

	public bool NeedUpdate()
	{
		return m_NeedUpdate;
	}

	protected virtual string OnShowMsg()
	{
		return string.Empty;
	}

	public void Clear()
	{
		OnClear();
		m_NeedUpdate = false;
		m_ChangeCallback = null;
		m_CondList?.Clear();
	}

	public string GetLanguageKey()
	{
		return m_LanguageKey;
	}

	public List<int> GetCondList()
	{
		return m_CondList;
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	public void SetVariable<T>(string key, T value)
	{
	}

	public void SetVariable<T>(T value)
	{
		OnSetVariable(value);
	}

	protected virtual void OnSetVariable<T>(T value)
	{
	}

	protected void NotifyConditionChange()
	{
		m_ChangeCallback?.Invoke(GetId());
	}

	protected abstract void OnClear();
}
