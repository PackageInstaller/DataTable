using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class ObjectBinding : MonoBehaviour
{
	[SerializeField]
	private List<Variable> variables;

	private Dictionary<string, Variable> _variableMap;

	public List<Variable> Variables => variables;

	private Dictionary<string, Variable> variableMap
	{
		get
		{
			if (_variableMap == null)
			{
				_variableMap = new Dictionary<string, Variable>(variables.Count);
				foreach (Variable variable in variables)
				{
					_variableMap.Add(variable.name, variable);
				}
			}
			return _variableMap;
		}
	}

	[Conditional("UNITY_EDITOR")]
	public void ClearVariable()
	{
		Variables.Clear();
		if (_variableMap != null)
		{
			_variableMap.Clear();
		}
	}

	public Variable GetVariableByName(string name)
	{
		if (variableMap.TryGetValue(name, out var value))
		{
			return value;
		}
		return null;
	}

	public bool TryGetVariableValue<T>(string name, out T value)
	{
		try
		{
			Variable variableByName = GetVariableByName(name);
			if (variableByName != null)
			{
				value = variableByName.GetValue<T>();
				return true;
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogError("[ObjectBinding][" + base.name + "] err occurred on key: " + name);
			UnityEngine.Debug.LogException(exception);
		}
		value = default;
		return false;
	}
}
