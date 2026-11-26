using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using LitJson;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public class SerializationUtility<T>
{
	[SerializeField]
	private List<T> target;

	public List<T> ToList()
	{
		return target;
	}

	public SerializationUtility(List<T> target)
	{
		this.target = target;
	}
}
[Serializable]
public class SerializationUtility<TKey, TValue> : ISerializationCallbackReceiver
{
	[SerializeField]
	private List<TKey> keys;

	[SerializeField]
	private List<TValue> values;

	private Dictionary<TKey, TValue> target;

	public Dictionary<TKey, TValue> ToDictionary()
	{
		return target;
	}

	public SerializationUtility(Dictionary<TKey, TValue> target)
	{
		this.target = target;
	}

	public void OnBeforeSerialize()
	{
		keys = new List<TKey>(target.Keys);
		values = new List<TValue>(target.Values);
	}

	public void OnAfterDeserialize()
	{
		int num = Math.Min(keys.Count, values.Count);
		target = new Dictionary<TKey, TValue>(num);
		for (int i = 0; i < num; i++)
		{
			target.Add(keys.get_Item(i), values.get_Item(i));
		}
	}
}
public class SerializationUtility
{
	public static byte[] Serialize(object obj)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		MemoryStream memoryStream = new MemoryStream();
		binaryFormatter.Serialize(memoryStream, obj);
		byte[] buffer = memoryStream.GetBuffer();
		memoryStream.Close();
		return buffer;
	}

	public static object Deserialize(byte[] bytes)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		MemoryStream memoryStream = new MemoryStream(bytes);
		object result = binaryFormatter.Deserialize(memoryStream);
		memoryStream.Close();
		return result;
	}

	public static StringBuilder Serialize2Json(object snapData, StringBuilder sb, int indent = 0)
	{
		sb.Clear();
		JsonWriter writer = new JsonWriter(sb)
		{
			IndentValue = indent,
			PrettyPrint = (indent > 0)
		};
		JsonMapper.ToJson(snapData, writer);
		return sb;
	}

	public static T DeserializeFromJson<T>(string jsonContent)
	{
		try
		{
			return JsonMapper.ToObject<T>(jsonContent);
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			return default;
		}
	}
}
