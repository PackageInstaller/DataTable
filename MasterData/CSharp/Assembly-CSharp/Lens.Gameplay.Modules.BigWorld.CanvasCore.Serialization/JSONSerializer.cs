using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer.Internal;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Services;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;

public static class JSONSerializer
{
	public enum EGraphType
	{
		None,
		Flow,
		Fsm,
		BehaviourTree
	}

	private static object serializerLock;

	private static fsSerializer serializer;

	private static Dictionary<string, fsData> dataCache;

	private static Dictionary<string, fsData> m_KeyCache;

	private static Dictionary<string, fsData> fsmDataCache;

	private static Dictionary<string, fsData> flowDataCache;

	private static Dictionary<string, fsData> behaviourTreeDataCache;

	private static Dictionary<string, byte[]> m_JsonToByte;

	public static int fsDataCacheCount => dataCache?.Count ?? 0;

	static JSONSerializer()
	{
		serializerLock = new object();
		FlushMem();
	}

	public static void FlushMem()
	{
		serializer = new fsSerializer();
		dataCache = new Dictionary<string, fsData>();
		fsmDataCache = new Dictionary<string, fsData>();
		flowDataCache = new Dictionary<string, fsData>();
		behaviourTreeDataCache = new Dictionary<string, fsData>();
		m_JsonToByte = new Dictionary<string, byte[]>();
		m_KeyCache = new Dictionary<string, fsData>();
		fsMetaType.FlushMem();
	}

	private static ICacheDictionary<string, byte[]> _CreateByteDict()
	{
		return new SafeCacheDictionaryRH<string, byte[]>("fsDataBytes", 50, 15f)
		{
			cacheGCOccludeMask = CacheGCOccludeMask.Editor
		};
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void __FlushDataCache()
	{
		dataCache = new Dictionary<string, fsData>();
		behaviourTreeDataCache = new Dictionary<string, fsData>();
		fsmDataCache = new Dictionary<string, fsData>();
		flowDataCache = new Dictionary<string, fsData>();
		m_JsonToByte = new Dictionary<string, byte[]>();
	}

	public static string Serialize(Type type, object instance, List<UnityEngine.Object> references = null, bool pretyJson = false, EGraphType graphType = EGraphType.None)
	{
		lock (serializerLock)
		{
			serializer.PurgeTemporaryData();
			serializer.ReferencesDatabase = references;
			Type overrideConverterType = (typeof(UnityEngine.Object).RTIsAssignableFrom(type) ? typeof(fsReflectedConverter) : null);
			_ = serializer.TrySerialize(type, instance, out var data, overrideConverterType).AssertSuccess().HasWarnings;
			serializer.ReferencesDatabase = null;
			string text = fsJsonPrinter.ToJson(data, pretyJson);
			if (Threader.applicationIsPlaying || Application.isPlaying)
			{
				dataCache.set_Item(text, data);
			}
			return text;
		}
	}

	public static T Deserialize<T>(string json, List<UnityEngine.Object> references = null)
	{
		return (T)Internal_Deserialize(typeof(T), json, references, null);
	}

	public static object Deserialize(Type type, string json, List<UnityEngine.Object> references = null)
	{
		return Internal_Deserialize(type, json, references, null);
	}

	public static T TryDeserializeOverwrite<T>(T instance, string json, List<UnityEngine.Object> references = null) where T : class
	{
		return (T)Internal_Deserialize(typeof(T), json, references, instance);
	}

	public static T TryDeserializeOverwrite<T>(T instance, string key, string json, List<UnityEngine.Object> references = null) where T : class
	{
		return (T)Internal_Deserialize(key, json, typeof(T), references, instance);
	}

	public static T TryDeserializeOverwrite<T>(T instance, EGraphType graphType, string name, string json, List<UnityEngine.Object> references = null) where T : class
	{
		if (string.IsNullOrEmpty(name))
		{
			return (T)Internal_Deserialize(typeof(T), json, references, instance);
		}
		return (T)Internal_Deserialize(typeof(T), graphType, name, json, references, instance);
	}

	public static T TryDeserializeOverwrite<T>(T instance, string key, string json, ref fsData cacheData, List<UnityEngine.Object> references = null) where T : class
	{
		if (string.IsNullOrEmpty(key))
		{
			return (T)Internal_Deserialize(typeof(T), json, references, instance);
		}
		return (T)Internal_Deserialize(typeof(T), key, json, references, instance, ref cacheData);
	}

	public static object TryDeserializeOverwrite(object instance, string json, List<UnityEngine.Object> references = null)
	{
		return Internal_Deserialize(instance.GetType(), json, references, instance);
	}

	private static object Internal_Deserialize(Type type, string json, List<UnityEngine.Object> references, object instance)
	{
		lock (serializerLock)
		{
			serializer.PurgeTemporaryData();
			fsData value = default;
			if (Threader.applicationIsPlaying)
			{
				if (!dataCache.TryGetValue(json, out value))
				{
					dataCache.set_Item(json, value = fsJsonParser.Parse(json));
				}
			}
			else
			{
				value = fsJsonParser.Parse(json);
			}
			serializer.ReferencesDatabase = references;
			Type overrideConverterType = ((instance is UnityEngine.Object) ? typeof(fsReflectedConverter) : null);
			_ = serializer.TryDeserialize(value, type, ref instance, overrideConverterType).AssertSuccess().HasWarnings;
			serializer.ReferencesDatabase = null;
			return instance;
		}
	}

	private static object Internal_Deserialize(string key, string json, Type type, List<UnityEngine.Object> references, object instance)
	{
		lock (serializerLock)
		{
			bool flag = false;
			serializer.PurgeTemporaryData();
			fsData fsData2 = default;
			if (m_JsonToByte.TryGetValue(key, out var value))
			{
				fsData2 = FsDataHelper.FromBytes(value);
				flag = true;
			}
			else
			{
				fsData2 = fsJsonParser.Parse(json);
				m_JsonToByte.Add(key, FsDataHelper.ToBytes(fsData2));
			}
			serializer.ReferencesDatabase = references;
			Type overrideConverterType = ((instance is UnityEngine.Object) ? typeof(fsReflectedConverter) : null);
			_ = serializer.TryDeserialize(fsData2, type, ref instance, overrideConverterType).AssertSuccess().HasWarnings;
			serializer.ReferencesDatabase = null;
			if (flag)
			{
				FsDataHelper.Free(ref fsData2);
			}
			return instance;
		}
	}

	private static object Internal_Deserialize(Type type, EGraphType graphType, string name, string json, List<UnityEngine.Object> references, object instance)
	{
		lock (serializerLock)
		{
			serializer.PurgeTemporaryData();
			fsData data = default;
			if (Threader.applicationIsPlaying)
			{
				if (!GetValue(graphType, name, json, out data))
				{
					MJLog.LogError("序列化失败", ELogModule.Graph);
				}
			}
			else
			{
				data = fsJsonParser.Parse(json);
			}
			serializer.ReferencesDatabase = references;
			Type overrideConverterType = ((instance is UnityEngine.Object) ? typeof(fsReflectedConverter) : null);
			_ = serializer.TryDeserialize(data, type, ref instance, overrideConverterType).AssertSuccess().HasWarnings;
			serializer.ReferencesDatabase = null;
			return instance;
		}
	}

	private static object Internal_Deserialize(Type type, string key, string json, List<UnityEngine.Object> references, object instance, ref fsData cacheData)
	{
		lock (serializerLock)
		{
			serializer.PurgeTemporaryData();
			fsData data = cacheData;
			if (data.IsNull)
			{
				if (Threader.applicationIsPlaying)
				{
					if (!GetFSDataValue(key, json, out data))
					{
						MJLog.LogError("序列化失败", ELogModule.Graph);
					}
				}
				else
				{
					data = fsJsonParser.Parse(json);
				}
				cacheData = data;
			}
			serializer.ReferencesDatabase = references;
			Type overrideConverterType = ((instance is UnityEngine.Object) ? typeof(fsReflectedConverter) : null);
			_ = serializer.TryDeserialize(data, type, ref instance, overrideConverterType).AssertSuccess().HasWarnings;
			serializer.ReferencesDatabase = null;
			return instance;
		}
	}

	private static bool GetFSDataValue(string key, string json, out fsData data)
	{
		data = default;
		if (!m_KeyCache.TryGetValue(key, out data))
		{
			m_KeyCache.set_Item(key, data = fsJsonParser.Parse(json));
		}
		return true;
	}

	private static bool GetValue(EGraphType graphType, string name, string json, out fsData data)
	{
		data = default;
		switch (graphType)
		{
		case EGraphType.BehaviourTree:
			if (!behaviourTreeDataCache.TryGetValue(name, out data))
			{
				behaviourTreeDataCache.set_Item(name, data = fsJsonParser.Parse(json));
			}
			return true;
		case EGraphType.Flow:
			if (!flowDataCache.TryGetValue(name, out data))
			{
				flowDataCache.set_Item(name, data = fsJsonParser.Parse(json));
			}
			return true;
		case EGraphType.Fsm:
			if (!fsmDataCache.TryGetValue(name, out data))
			{
				fsmDataCache.set_Item(name, data = fsJsonParser.Parse(json));
			}
			return true;
		default:
			return false;
		}
	}

	public static void SerializeAndExecuteNoCycles(Type type, object instance, Action<object, fsData> call)
	{
		lock (serializerLock)
		{
			serializer.IgnoreSerializeCycleReferences = true;
			serializer.onAfterObjectSerialized += call;
			try
			{
				Serialize(type, instance);
			}
			finally
			{
				serializer.IgnoreSerializeCycleReferences = false;
				serializer.onAfterObjectSerialized -= call;
			}
		}
	}

	public static void SerializeAndExecuteNoCycles(Type type, object instance, Action<object> beforeCall, Action<object, fsData> afterCall)
	{
		lock (serializerLock)
		{
			serializer.IgnoreSerializeCycleReferences = true;
			serializer.onBeforeObjectSerialized += beforeCall;
			serializer.onAfterObjectSerialized += afterCall;
			try
			{
				Serialize(type, instance);
			}
			finally
			{
				serializer.IgnoreSerializeCycleReferences = false;
				serializer.onBeforeObjectSerialized -= beforeCall;
				serializer.onAfterObjectSerialized -= afterCall;
			}
		}
	}

	public static T Clone<T>(T original)
	{
		return (T)Clone((object)original);
	}

	public static object Clone(object original)
	{
		Type type = original.GetType();
		List<UnityEngine.Object> references = new List<UnityEngine.Object>();
		string json = Serialize(type, original, references);
		return Deserialize(type, json, references);
	}

	public static void CopySerialized(object source, object target)
	{
		Type type = source.GetType();
		List<UnityEngine.Object> references = new List<UnityEngine.Object>();
		string json = Serialize(type, source, references);
		TryDeserializeOverwrite(target, json, references);
	}

	public static void ShowData(string json, string fileName = "")
	{
		string contents = PrettifyJson(json);
		string text = Path.GetTempPath() + (string.IsNullOrEmpty(fileName) ? Guid.NewGuid().ToString() : fileName) + ".json";
		File.WriteAllText(text, contents);
		Process.Start(text);
	}

	public static string PrettifyJson(string json)
	{
		return fsJsonPrinter.PrettyJson(fsJsonParser.Parse(json));
	}

	public static void ConvertJsonToID(string json, EGraphType type, string name)
	{
		if (dataCache.TryGetValue(json, out var value))
		{
			switch (type)
			{
			case EGraphType.BehaviourTree:
				behaviourTreeDataCache.set_Item(name, value);
				dataCache.Remove(json);
				break;
			case EGraphType.Flow:
				flowDataCache.set_Item(name, value);
				dataCache.Remove(json);
				break;
			case EGraphType.Fsm:
				fsmDataCache.set_Item(name, value);
				dataCache.Remove(json);
				break;
			}
		}
	}

	public static string GetMd5(string text)
	{
		using MD5 mD = MD5.Create();
		byte[] buffer = mD.ComputeHash(Encoding.UTF8.GetBytes(text));
		byte[] array = mD.ComputeHash(buffer);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public static void ClearCache()
	{
		dataCache.Clear();
		fsmDataCache.Clear();
		flowDataCache.Clear();
		behaviourTreeDataCache.Clear();
		serializer?.PurgeTemporaryData();
		MJLog.LogError("GM使用忽略，非GM看到需要告知程序", ELogModule.Graph);
	}
}
