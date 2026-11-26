using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class CommonBlackBoard : ICommonBlackBoard, IClass
{
	private Dictionary<Type, CommonSubBlackBoard> m_CommonSubBlackBoardDict = new Dictionary<Type, CommonSubBlackBoard>();

	private Dictionary<string, Type> m_KeyTypeDict = new Dictionary<string, Type>();

	private Dictionary<string, string> m_CachedKeyDict;

	private bool m_KeyDictDirty = true;

	private static readonly ConcurrentDictionary<Type, string> s_TypeHandlers = new ConcurrentDictionary<Type, string>(new Dictionary<Type, string>
	{
		{
			typeof(List<int>),
			"list<int>"
		},
		{
			typeof(List<float>),
			"list<float>"
		},
		{
			typeof(List<string>),
			"list<string>"
		},
		{
			typeof(List<Vector3>),
			"list<vector3>"
		}
	});

	public IReadOnlyDictionary<string, string> GetKeyDict
	{
		get
		{
			if (!m_KeyDictDirty && m_CachedKeyDict != null)
			{
				return m_CachedKeyDict;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(m_KeyTypeDict.Count);
			foreach (KeyValuePair<string, Type> item in m_KeyTypeDict)
			{
				dictionary.set_Item(item.Key, GetTypeName(item.Value));
			}
			m_CachedKeyDict = dictionary;
			m_KeyDictDirty = false;
			return dictionary;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool GetValue<T>(string name, out T value)
	{
		value = default;
		Type typeFromHandle = typeof(T);
		if (m_KeyTypeDict.TryGetValue(name, out var value2) && value2 != typeFromHandle)
		{
			LogTypeMismatchWarning(name, typeFromHandle, value2);
			return false;
		}
		if (!m_CommonSubBlackBoardDict.TryGetValue(typeFromHandle, out var value3))
		{
			return false;
		}
		return ((CommonSubBlackBoard<T>)value3).GetValue(name, out value);
	}

	public bool TryGetValue<T>(string name, out T value)
	{
		return GetValue<T>(name, out value);
	}

	private void LogTypeMismatchWarning(string name, Type expectedType, Type storedType)
	{
	}

	public void SetValue<T>(string name, T value)
	{
		Type typeFromHandle = typeof(T);
		if (!m_CommonSubBlackBoardDict.TryGetValue(typeFromHandle, out var value2))
		{
			value2 = new CommonSubBlackBoard<T>();
			m_CommonSubBlackBoardDict.Add(typeFromHandle, value2);
		}
		if (!m_KeyTypeDict.ContainsKey(name) || m_KeyTypeDict.get_Item(name) != typeFromHandle)
		{
			m_KeyTypeDict.set_Item(name, typeFromHandle);
			m_KeyDictDirty = true;
		}
		((CommonSubBlackBoard<T>)value2).SetValue(name, value);
	}

	public bool RemoveValue<T>(string name)
	{
		Type typeFromHandle = typeof(T);
		if (!m_CommonSubBlackBoardDict.TryGetValue(typeFromHandle, out var value))
		{
			return false;
		}
		if (m_KeyTypeDict.Remove(name))
		{
			m_KeyDictDirty = true;
		}
		return ((CommonSubBlackBoard<T>)value).RemoveValue(name);
	}

	public bool ContainsKey(string name)
	{
		return m_KeyTypeDict.ContainsKey(name);
	}

	public bool ContainsKey<T>(string name)
	{
		if (m_KeyTypeDict.TryGetValue(name, out var value))
		{
			return value == typeof(T);
		}
		return false;
	}

	public IEnumerable<string> GetAllKeys()
	{
		return m_KeyTypeDict.Keys;
	}

	public IEnumerable<string> GetKeysOfType<T>()
	{
		Type typeFromHandle = typeof(T);
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, Type> item in m_KeyTypeDict)
		{
			if (item.Value == typeFromHandle)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	private string GetTypeName(Type type)
	{
		if (s_TypeHandlers.TryGetValue(type, out var value))
		{
			return value.ToLower();
		}
		string text2;
		if (type.IsGenericType)
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			Type[] genericArguments = type.GetGenericArguments();
			string text = genericTypeDefinition.Name;
			int num = text.IndexOf('`');
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(text.ToLower());
			stringBuilder.Append('<');
			for (int i = 0; i < genericArguments.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(GetTypeName(genericArguments[i]));
			}
			stringBuilder.Append('>');
			text2 = stringBuilder.ToString();
		}
		else
		{
			text2 = type.Name.ToLower();
		}
		s_TypeHandlers.TryAdd(type, text2);
		return text2.ToLower();
	}

	public bool GetIntValue(string name, out int value)
	{
		return GetValue<int>(name, out value);
	}

	public bool GetStringValue(string name, out string value)
	{
		return GetValue<string>(name, out value);
	}

	public bool GetFloatValue(string name, out float value)
	{
		return GetValue<float>(name, out value);
	}

	public bool GetBoolValue(string name, out bool value)
	{
		return GetValue<bool>(name, out value);
	}

	public bool GetVector3Value(string name, out Vector3 value)
	{
		return GetValue<Vector3>(name, out value);
	}

	public bool GetListIntValue(string name, out List<int> value)
	{
		return GetValue<List<int>>(name, out value);
	}

	public bool GetListFloatValue(string name, out List<float> value)
	{
		return GetValue<List<float>>(name, out value);
	}

	public bool GetListStringValue(string name, out List<string> value)
	{
		return GetValue<List<string>>(name, out value);
	}

	public bool GetListVector3Value(string name, out List<Vector3> value)
	{
		return GetValue<List<Vector3>>(name, out value);
	}

	public void OnReset()
	{
		foreach (KeyValuePair<Type, CommonSubBlackBoard> item in m_CommonSubBlackBoardDict)
		{
			item.Value.Clear();
		}
		m_KeyTypeDict.Clear();
		m_CommonSubBlackBoardDict.Clear();
		m_CachedKeyDict = null;
		m_KeyDictDirty = true;
	}
}
