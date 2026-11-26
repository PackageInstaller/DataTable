using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.Streamix.Core;

public class InstanceProperty
{
	private Dictionary<int, float> m_FloatProperties;

	private Dictionary<int, Vector4> m_VectorProperties;

	private Dictionary<string, bool> m_Keywords;

	public Dictionary<int, float> FloatPropertiesReadOnly => m_FloatProperties;

	public Dictionary<int, Vector4> VectorPropertiesReadOnly => m_VectorProperties;

	public Dictionary<string, bool> KeywordsReadOnly => m_Keywords;

	private Dictionary<int, float> FloatProperties
	{
		get
		{
			if (m_FloatProperties == null)
			{
				m_FloatProperties = new Dictionary<int, float>();
			}
			return m_FloatProperties;
		}
	}

	private Dictionary<int, Vector4> VectorProperties
	{
		get
		{
			if (m_VectorProperties == null)
			{
				m_VectorProperties = new Dictionary<int, Vector4>();
			}
			return m_VectorProperties;
		}
	}

	private Dictionary<string, bool> Keywords
	{
		get
		{
			if (m_Keywords == null)
			{
				m_Keywords = new Dictionary<string, bool>();
			}
			return m_Keywords;
		}
	}

	public void SetFloat(int propertyId, in float value)
	{
		FloatProperties.set_Item(propertyId, value);
	}

	public void SetVector(int propertyId, in Vector4 value)
	{
		VectorProperties.set_Item(propertyId, value);
	}

	public void SetKeyword(string keyword, in bool value)
	{
		Keywords.set_Item(keyword, value);
	}

	public void Clear()
	{
		m_FloatProperties?.Clear();
		m_VectorProperties?.Clear();
		m_Keywords?.Clear();
	}
}
