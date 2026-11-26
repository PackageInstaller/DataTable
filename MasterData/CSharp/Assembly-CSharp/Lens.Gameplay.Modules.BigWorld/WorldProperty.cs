using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldProperty : BaseProperty
{
	private Dictionary<string, int> m_intProperties;

	private Dictionary<string, float> m_floatProperties;

	private Dictionary<string, bool> m_boolProperties;

	private Dictionary<string, string> m_strProperties;

	private Dictionary<string, Vector2> m_v2Properties;

	private Dictionary<string, Vector3> m_v3Properties;

	public int worldGuid { get; private set; }

	public WorldProperty()
	{
		m_intProperties = new Dictionary<string, int>();
		m_floatProperties = new Dictionary<string, float>();
		m_boolProperties = new Dictionary<string, bool>();
		m_strProperties = new Dictionary<string, string>();
		m_v2Properties = new Dictionary<string, Vector2>();
		m_v3Properties = new Dictionary<string, Vector3>();
	}

	public void SetWorldGuid(int guid)
	{
		worldGuid = guid;
	}

	public override void OnReset()
	{
		base.OnReset();
		worldGuid = 0;
		m_intProperties.Clear();
		m_floatProperties.Clear();
		m_boolProperties.Clear();
		m_strProperties.Clear();
		m_v2Properties.Clear();
		m_v3Properties.Clear();
	}

	public int GetIntProperty(string propertyName)
	{
		if (!m_intProperties.TryGetValue(propertyName, out var value))
		{
			return 0;
		}
		return value;
	}

	public float GetFloatProperty(string propertyName)
	{
		if (!m_floatProperties.TryGetValue(propertyName, out var value))
		{
			return 0f;
		}
		return value;
	}

	public bool GetBoolProperty(string propertyName)
	{
		bool value;
		return m_boolProperties.TryGetValue(propertyName, out value) & value;
	}

	public string GetStringProperty(string propertyName)
	{
		if (!m_strProperties.TryGetValue(propertyName, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	public Vector2 GetV2Property(string propertyName)
	{
		if (!m_v2Properties.TryGetValue(propertyName, out var value))
		{
			return Vector2.zero;
		}
		return value;
	}

	public Vector3 GetV3Property(string propertyName)
	{
		if (!m_v3Properties.TryGetValue(propertyName, out var value))
		{
			return Vector3.zero;
		}
		return value;
	}

	public void SetProperty(string propertyName, int value)
	{
		m_intProperties.set_Item(propertyName, value);
	}

	public void SetProperty(string propertyName, float value)
	{
		m_floatProperties.set_Item(propertyName, value);
	}

	public void SetProperty(string propertyName, bool value)
	{
		m_boolProperties.set_Item(propertyName, value);
	}

	public void SetProperty(string propertyName, string value)
	{
		m_strProperties.set_Item(propertyName, value);
	}

	public void SetProperty(string propertyName, Vector2 value)
	{
		m_v2Properties.set_Item(propertyName, value);
	}

	public void SetProperty(string propertyName, Vector3 value)
	{
		m_v3Properties.set_Item(propertyName, value);
	}

	public void SetProperty(Dictionary<string, float> dict)
	{
		foreach (KeyValuePair<string, float> item in dict)
		{
			SetProperty(item.Key, item.Value);
		}
	}
}
