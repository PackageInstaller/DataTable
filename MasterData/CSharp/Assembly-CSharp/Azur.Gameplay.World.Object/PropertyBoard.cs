using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.World.Object;

[Serializable]
public class PropertyBoard
{
	private static Dictionary<int, EPropertyValueType> meta2ValueType = new Dictionary<int, EPropertyValueType>
	{
		{
			typeof(int).MetadataToken,
			EPropertyValueType.Int
		},
		{
			typeof(float).MetadataToken,
			EPropertyValueType.Float
		},
		{
			typeof(bool).MetadataToken,
			EPropertyValueType.Bool
		},
		{
			typeof(string).MetadataToken,
			EPropertyValueType.String
		},
		{
			typeof(Vector2).MetadataToken,
			EPropertyValueType.Vector2
		},
		{
			typeof(Vector3).MetadataToken,
			EPropertyValueType.Vector3
		}
	};

	private List<int> _intProperties;

	private List<float> _floatProperties;

	private List<bool> _boolProperties;

	private List<string> _strProperties;

	private List<Vector2> _v2Properties;

	private List<Vector3> _v3Properties;

	private List<string> _keys;

	private List<int> _valueIndex;

	private List<EPropertyValueType> _types;

	public int Count => _keys.Count;

	public int GetInt(string propertyName)
	{
		int num = IndexOfKey(propertyName);
		if (num >= 0)
		{
			return _intProperties.get_Item(_valueIndex.get_Item(num));
		}
		return 0;
	}

	public float GetFloat(string propertyName)
	{
		int num = IndexOfKey(propertyName);
		if (num >= 0)
		{
			return _floatProperties.get_Item(_valueIndex.get_Item(num));
		}
		return 0f;
	}

	public bool GetBool(string propertyName)
	{
		int num = IndexOfKey(propertyName);
		if (num >= 0)
		{
			return _boolProperties.get_Item(_valueIndex.get_Item(num));
		}
		return false;
	}

	public string GetString(string propertyName)
	{
		int num = IndexOfKey(propertyName);
		if (num >= 0)
		{
			return _strProperties.get_Item(_valueIndex.get_Item(num));
		}
		return string.Empty;
	}

	public Vector2 GetV2(string propertyName)
	{
		int num = IndexOfKey(propertyName);
		if (num >= 0)
		{
			return _v2Properties.get_Item(_valueIndex.get_Item(num));
		}
		return Vector2.zero;
	}

	public Vector3 GetV3(string propertyName)
	{
		int num = IndexOfKey(propertyName);
		if (num >= 0)
		{
			return _v3Properties.get_Item(_valueIndex.get_Item(num));
		}
		return Vector3.zero;
	}

	public void AddData<T>(string key, T data)
	{
		IndexOfKey(key);
		_ = 0;
		int metadataToken = typeof(T).MetadataToken;
		meta2ValueType.ContainsKey(metadataToken);
	}

	public string GetKey(int index)
	{
		if (index < 0 || index >= _keys.Count)
		{
			return string.Empty;
		}
		return _keys.get_Item(index);
	}

	private int IndexOfKey(string key)
	{
		return _keys.IndexOf(key);
	}

	public EPropertyValueType GetValueType(string key)
	{
		int num = IndexOfKey(key);
		if (num >= 0)
		{
			return _types.get_Item(num);
		}
		return EPropertyValueType.None;
	}

	public EPropertyValueType GetValueType(int keyIndex)
	{
		if (keyIndex >= 0)
		{
			return _types.get_Item(keyIndex);
		}
		return EPropertyValueType.None;
	}
}
