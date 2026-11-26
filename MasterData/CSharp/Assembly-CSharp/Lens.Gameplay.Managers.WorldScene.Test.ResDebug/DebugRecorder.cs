using System;
using System.Collections.Generic;
using System.IO;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DebugRecorder<T>
{
	public Dictionary<T, DebugRecordData> NameMap = new Dictionary<T, DebugRecordData>();

	public Dictionary<T, DebugRecordData> Copy()
	{
		Dictionary<T, DebugRecordData> dictionary = new Dictionary<T, DebugRecordData>();
		foreach (KeyValuePair<T, DebugRecordData> item in NameMap)
		{
			dictionary.Add(item.Key, item.Value.Clone());
		}
		return dictionary;
	}

	public void AddRecord(T key, string name, int customId, object obj = null)
	{
		if (NameMap.TryGetValue(key, out var value))
		{
			value.Counter.x++;
			return;
		}
		value = new DebugRecordData
		{
			Name = name,
			Id = customId,
			CustomObj = obj,
			Stack = StackTraceUtility.ExtractStackTrace(),
			Counter = new int2(1, 0)
		};
		NameMap.set_Item(key, value);
	}

	public void RemoveRecord(T key)
	{
		if (NameMap.TryGetValue(key, out var value))
		{
			value.Counter.y++;
			if (value.Counter.x == value.Counter.y)
			{
				NameMap.Remove(key);
			}
		}
	}

	public void LogRecord(Dictionary<T, DebugRecordData> refDataMap, string logPath = "")
	{
		if (string.IsNullOrEmpty(logPath))
		{
			logPath = "D:/temp/res_" + DateTime.Now.ToString().Replace('\\', '_').Replace('/', '_')
				.Replace(':', '_') + ".log";
		}
		Dictionary<T, DebugRecordData> dictionary = new Dictionary<T, DebugRecordData>();
		foreach (KeyValuePair<T, DebugRecordData> item in NameMap)
		{
			if (!refDataMap.TryGetValue(item.Key, out var _))
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		using FileStream fileStream = File.OpenWrite(logPath);
		fileStream.SetLength(0L);
		using StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.WriteLine("New " + dictionary.Count);
		LogRecordDataMap(streamWriter, dictionary);
	}

	private static void LogRecordDataMap(StreamWriter sw, Dictionary<T, DebugRecordData> map)
	{
		Dictionary<string, List<DebugRecordData>> dictionary = new Dictionary<string, List<DebugRecordData>>();
		foreach (KeyValuePair<T, DebugRecordData> item in map)
		{
			string stack = item.Value.Stack;
			if (dictionary.TryGetValue(stack, out var value))
			{
				value.Add(item.Value);
				continue;
			}
			dictionary.set_Item(stack, new List<DebugRecordData> { item.Value });
		}
		LogStackTraceMap(sw, dictionary);
	}

	private static void LogStackTraceMap(StreamWriter sw, Dictionary<string, List<DebugRecordData>> map)
	{
		sw.WriteLine($"Stack Trace Num: {map.Count}");
		int num = 0;
		foreach (KeyValuePair<string, List<DebugRecordData>> item in map)
		{
			List<DebugRecordData> value = item.Value;
			sw.WriteLine($"{num} StackTrace: {value.Count}");
			sw.WriteLine(item.Key);
			num++;
			for (int i = 0; i < value.Count; i++)
			{
				sw.WriteLine($"{i} {value.get_Item(i).Name}, {value.get_Item(i).Counter.x}, {value.get_Item(i).Counter.y}");
			}
			sw.WriteLine();
			sw.WriteLine();
		}
	}
}
