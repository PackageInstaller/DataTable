using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DebugListRecorder<T>
{
	public Dictionary<T, DebugListRecorderData> ListMap = new Dictionary<T, DebugListRecorderData>();

	public Dictionary<string, T> TagMap = new Dictionary<string, T>();

	public void AddRecord(T key, string info, bool needStack = false)
	{
		if (!ListMap.TryGetValue(key, out var value))
		{
			value = new DebugListRecorderData();
			ListMap.Add(key, value);
		}
		value.Infos.Add(new DebugListRecorderInfos
		{
			Frame = Time.frameCount,
			Info = info,
			Stack = (needStack ? StackTraceUtility.ExtractStackTrace() : null)
		});
	}

	public void AddTag(string tag, T key)
	{
		TagMap.set_Item(tag, key);
	}

	public DebugListRecorderData GetData(string tag)
	{
		if (!TagMap.TryGetValue(tag, out var value))
		{
			return null;
		}
		if (!ListMap.TryGetValue(value, out var value2))
		{
			return null;
		}
		return value2;
	}

	public void ToFile(string path)
	{
		using FileStream fileStream = File.OpenWrite(path);
		fileStream.SetLength(0L);
		using StreamWriter streamWriter = new StreamWriter(fileStream);
		foreach (KeyValuePair<T, DebugListRecorderData> item in ListMap)
		{
			streamWriter.WriteLine(item.Key);
			foreach (DebugListRecorderInfos info in item.Value.Infos)
			{
				streamWriter.WriteLine($"{info.Frame} {info.Info}");
				if (!string.IsNullOrEmpty(info.Stack))
				{
					streamWriter.WriteLine(info.Stack);
				}
			}
			streamWriter.WriteLine();
			streamWriter.WriteLine();
		}
	}

	public void ToFile(T key, string path)
	{
		using FileStream fileStream = File.OpenWrite(path);
		fileStream.SetLength(0L);
		if (!ListMap.TryGetValue(key, out var value))
		{
			return;
		}
		using StreamWriter streamWriter = new StreamWriter(fileStream);
		foreach (DebugListRecorderInfos info in value.Infos)
		{
			streamWriter.WriteLine($"{info.Frame} {info.Info}");
			if (!string.IsNullOrEmpty(info.Stack))
			{
				streamWriter.WriteLine(info.Stack);
			}
		}
	}
}
