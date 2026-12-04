using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class ProcedureFSM : Singleton<ProcedureFSM>
{
	private Dictionary<Type, IProcedure> m_TypeProcedureMap = new Dictionary<Type, IProcedure>();

	private IProcedure m_Current { get; set; }

	public IProcedure current => m_Current;

	private ProcedureFSM()
	{
	}

	public void ActivateUpdate()
	{
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
	}

	public void AddState<T>() where T : IProcedure, new()
	{
		T val = new T();
		val.OnInit(this);
		m_TypeProcedureMap[typeof(T)] = val;
		if (m_Current == null)
		{
			m_Current = val;
		}
	}

	public T GetState<T>() where T : IProcedure
	{
		if (m_TypeProcedureMap.TryGetValue(typeof(T), out var value))
		{
			return (T)value;
		}
		return default;
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		m_Current?.OnUpdate(deltaTime, unscaledDeltaTime);
	}

	public void ChangeState<T>() where T : IProcedure
	{
		try
		{
			IProcedure value = null;
			m_TypeProcedureMap.TryGetValue(typeof(T), out value);
			ChangeState(value);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			throw;
		}
	}

	private void ChangeState(IProcedure procedure)
	{
		if (procedure == null)
		{
			Debug.LogError("ChangeState failed: procedure not found");
			return;
		}
		m_Current?.OnLeave();
		m_Current = procedure;
		m_Current.OnEnter();
	}

	public void Dispose()
	{
		FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
		foreach (KeyValuePair<Type, IProcedure> item in m_TypeProcedureMap)
		{
			item.Value.OnDestroy();
		}
		m_TypeProcedureMap.Clear();
		m_Current = null;
	}
}
