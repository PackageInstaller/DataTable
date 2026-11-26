using System.Collections.Generic;
using Azur.Gameplay.World.Object;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class BreakableProperty
{
	private List<string> m_propertyListNames = new List<string>();

	private Dictionary<string, int> m_intProperties = new Dictionary<string, int>();

	private Dictionary<string, float> m_floatProperties = new Dictionary<string, float>();

	private Dictionary<string, bool> m_boolProperties = new Dictionary<string, bool>();

	private Dictionary<string, string> m_strProperties = new Dictionary<string, string>();

	public bool isEmpty { get; private set; }

	public BreakableProperty()
	{
		isEmpty = true;
	}

	public int GetIntProperty(EPropertyValueType type, string propertyName)
	{
		if (type == EPropertyValueType.Int && m_intProperties.ContainsKey(propertyName))
		{
			return m_intProperties.get_Item(propertyName);
		}
		return 0;
	}

	public float GetFloatProperty(EPropertyValueType type, string propertyName)
	{
		if (type == EPropertyValueType.Float && m_floatProperties.ContainsKey(propertyName))
		{
			return m_floatProperties.get_Item(propertyName);
		}
		return 0f;
	}

	public bool GetBoolProperty(EPropertyValueType type, string propertyName)
	{
		if (type == EPropertyValueType.Bool && m_boolProperties.ContainsKey(propertyName))
		{
			return m_boolProperties.get_Item(propertyName);
		}
		return false;
	}

	public string GetStringProperty(EPropertyValueType type, string propertyName)
	{
		if (type == EPropertyValueType.String && m_strProperties.ContainsKey(propertyName))
		{
			return m_strProperties.get_Item(propertyName);
		}
		return null;
	}

	public void SetProperty(string propertyName, int value)
	{
		isEmpty = false;
		m_propertyListNames.Add(propertyName);
		m_intProperties.set_Item(propertyName, value);
	}

	public void SetProperty(string propertyName, float value)
	{
		isEmpty = false;
		m_propertyListNames.Add(propertyName);
		m_floatProperties.set_Item(propertyName, value);
	}

	public void SetProperty(string propertyName, bool value)
	{
		isEmpty = false;
		m_propertyListNames.Add(propertyName);
		m_boolProperties.set_Item(propertyName, value);
	}

	public void SetProperty(string propertyName, string value)
	{
		isEmpty = false;
		m_propertyListNames.Add(propertyName);
		m_strProperties.set_Item(propertyName, value);
	}

	public void OnReset()
	{
		isEmpty = true;
		if (m_intProperties != null)
		{
			m_intProperties.Clear();
		}
		if (m_floatProperties != null)
		{
			m_floatProperties.Clear();
		}
		if (m_boolProperties != null)
		{
			m_boolProperties.Clear();
		}
		if (m_strProperties != null)
		{
			m_strProperties.Clear();
		}
		if (m_propertyListNames != null)
		{
			m_propertyListNames.Clear();
		}
	}

	public int GetPropertyDataCount()
	{
		return m_propertyListNames.Count;
	}

	public string GetPropertyDataName(int index)
	{
		if (m_propertyListNames.IndexOutOfList(index))
		{
			return string.Empty;
		}
		return m_propertyListNames.get_Item(index);
	}
}
