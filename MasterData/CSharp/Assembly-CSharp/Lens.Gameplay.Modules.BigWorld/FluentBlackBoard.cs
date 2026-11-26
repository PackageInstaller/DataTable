using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FluentBlackBoard : IClass
{
	public Dictionary<string, Vector3> vector3Parameters = new Dictionary<string, Vector3>();

	public Dictionary<string, bool> boolParameters = new Dictionary<string, bool>();

	public Dictionary<string, float> floatParameters = new Dictionary<string, float>();

	public Dictionary<string, int> intParameters = new Dictionary<string, int>();

	public Dictionary<string, ulong> ulongParameters = new Dictionary<string, ulong>();

	public Dictionary<string, string> stringParameters = new Dictionary<string, string>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetVector3Parameter(string parameterName, Vector3 value)
	{
		vector3Parameters.set_Item(parameterName, value);
	}

	public Vector3 GetVector3Parameter(string parameterName)
	{
		if (vector3Parameters.TryGetValue(parameterName, out var value))
		{
			return value;
		}
		return Vector3.zero;
	}

	public bool HasVector3Parameter(string parameterName)
	{
		return vector3Parameters.ContainsKey(parameterName);
	}

	public void SetBoolParameter(string parameterName, bool value)
	{
		boolParameters.set_Item(parameterName, value);
	}

	public bool GetBoolParameter(string parameterName)
	{
		if (boolParameters.TryGetValue(parameterName, out var value))
		{
			return value;
		}
		return false;
	}

	public bool HasBoolParameter(string parameterName)
	{
		return boolParameters.ContainsKey(parameterName);
	}

	public void SetFloatParameter(string parameterName, float value)
	{
		floatParameters.set_Item(parameterName, value);
	}

	public float GetFloatParameter(string parameterName)
	{
		if (floatParameters.TryGetValue(parameterName, out var value))
		{
			return value;
		}
		return 0f;
	}

	public bool HasFloatParameter(string parameterName)
	{
		return floatParameters.ContainsKey(parameterName);
	}

	public void SetIntParameter(string parameterName, int value)
	{
		intParameters.set_Item(parameterName, value);
	}

	public int GetIntParameter(string parameterName)
	{
		if (intParameters.TryGetValue(parameterName, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool HasIntParameter(string parameterName)
	{
		return intParameters.ContainsKey(parameterName);
	}

	public void SetULongParameter(string parameterName, ulong value)
	{
		ulongParameters.set_Item(parameterName, value);
	}

	public ulong GetULongParameter(string parameterName)
	{
		if (ulongParameters.TryGetValue(parameterName, out var value))
		{
			return value;
		}
		return 0uL;
	}

	public bool HasULongParameter(string parameterName)
	{
		return ulongParameters.ContainsKey(parameterName);
	}

	public void SetStringParameter(string parameterName, string value)
	{
		stringParameters.set_Item(parameterName, value);
	}

	public string GetStringParameter(string parameterName)
	{
		if (stringParameters.TryGetValue(parameterName, out var value))
		{
			return value;
		}
		return string.Empty;
	}

	public bool HasStringParameter(string parameterName)
	{
		return stringParameters.ContainsKey(parameterName);
	}

	public void OnReset()
	{
		vector3Parameters.Clear();
		boolParameters.Clear();
		floatParameters.Clear();
		intParameters.Clear();
		ulongParameters.Clear();
		stringParameters.Clear();
	}
}
