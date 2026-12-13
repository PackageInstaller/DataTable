using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Profiling;

public static class GameObjectInstanteUtil
{
	public static T Instantiate<T>(T _1, Vector3 _1, Quaternion _1) where T : UnityEngine.Object
	{
		T val = UnityEngine.Object.Instantiate(_1, _1, _1);
		AddGameObjectToCache(val);
		return val;
	}

	public static T Instantiate<T>(T _1, Transform _1, bool _1) where T : UnityEngine.Object
	{
		T val = UnityEngine.Object.Instantiate(_1, _1, _1);
		AddGameObjectToCache(val);
		return val;
	}

	public static T Instantiate<T>(T _1, Transform _1) where T : UnityEngine.Object
	{
		T val = UnityEngine.Object.Instantiate(_1, _1);
		AddGameObjectToCache(val);
		return val;
	}

	public static T Instantiate<T>(T _1, Vector3 _1, Quaternion _1, Transform _1) where T : UnityEngine.Object
	{
		T val = UnityEngine.Object.Instantiate(_1, _1, _1, _1);
		AddGameObjectToCache(val);
		return val;
	}

	public static T Instantiate<T>(T _1) where T : UnityEngine.Object
	{
		T val = UnityEngine.Object.Instantiate(_1);
		AddGameObjectToCache(val);
		return val;
	}

	public static void AddGameObjectToCache(object _1)
	{
	}

	public static void DumpGameObjectInfo(int _1)
	{
	}

	public static void DumpSystemMemoryInfo(string _1 = "", bool _1 = true)
	{
		float num = 1E-06f;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"@@@@    MemUseage Check Start {_1}:");
		stringBuilder.AppendFormat("TotalAllocMemroyFormation: {0}M ", (float)Profiler.GetTotalAllocatedMemoryLong() * num);
		stringBuilder.AppendFormat("TotalReservedMemoryFormation: {0}M ", (float)Profiler.GetTotalReservedMemoryLong() * num);
		stringBuilder.AppendFormat("TotalUnuseReservedMemoryFormation: {0}M ", (float)Profiler.GetTotalUnusedReservedMemoryLong() * num);
		stringBuilder.AppendFormat("GetMonoHeapSize: {0}M ", (float)Profiler.GetMonoHeapSizeLong() * num);
		stringBuilder.AppendFormat("GetMonoUsedSize: {0}M ", (float)Profiler.GetMonoUsedSizeLong() * num);
		stringBuilder.AppendFormat("GC TotalMemory:{0}M ", (float)GC.GetTotalMemory(forceFullCollection: false) * num);
		stringBuilder.AppendFormat("GC CollectionCount:{0} ", GC.CollectionCount(0));
		stringBuilder.AppendLine();
		long num2 = 0L;
		long num3 = 0L;
		Texture2D[] array = Resources.FindObjectsOfTypeAll<Texture2D>();
		stringBuilder.AppendFormat("Texture2d usage of count:{0}", array.Length);
		stringBuilder.AppendLine();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Texture2D[] array2 = array;
		foreach (Texture2D texture2D in array2)
		{
			num3 = Profiler.GetRuntimeMemorySizeLong(texture2D);
			num2 += num3;
			if (_1)
			{
				if (dictionary.ContainsKey(texture2D.name))
				{
					dictionary.get_Item(texture2D.name)++;
				}
				else
				{
					dictionary.set_Item(texture2D.name, 1);
				}
			}
		}
		if (_1)
		{
			foreach (KeyValuePair<string, int> item in dictionary)
			{
				if (item.Value > 1)
				{
					stringBuilder.AppendFormat("Texture2d:{0}, count: {1}  ", item.Key, item.Value);
				}
			}
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendFormat("Texture2d total usage :{0}M", (float)num2 * num);
		stringBuilder.AppendLine();
		long num4 = 0L;
		long num5 = 0L;
		GameObject[] array3 = Resources.FindObjectsOfTypeAll<GameObject>();
		dictionary.Clear();
		stringBuilder.AppendLine($" go usage of count:{array3.Length}");
		GameObject[] array4 = array3;
		foreach (GameObject gameObject in array4)
		{
			num5 = Profiler.GetRuntimeMemorySizeLong(gameObject);
			num4 += num5;
			if (_1)
			{
				if (dictionary.ContainsKey(gameObject.name))
				{
					dictionary.get_Item(gameObject.name)++;
				}
				else
				{
					dictionary.set_Item(gameObject.name, 1);
				}
			}
		}
		if (_1)
		{
			foreach (KeyValuePair<string, int> item2 in dictionary)
			{
				if (item2.Value > 1)
				{
					stringBuilder.AppendFormat("go:{0}, count: {1}  ", item2.Key, item2.Value);
				}
			}
			stringBuilder.AppendLine();
		}
		stringBuilder.Append($" go total usage :{(float)num4 * num}M\r\n");
		long num6 = 0L;
		long num7 = 0L;
		Font[] array5 = Resources.FindObjectsOfTypeAll<Font>();
		stringBuilder.AppendFormat("font usage of count:{0}  \r\n", array5.Length);
		Font[] array6 = array5;
		foreach (Font font in array6)
		{
			num7 = Profiler.GetRuntimeMemorySizeLong(font);
			num6 += num7;
			if ((float)num7 * num > 0.1f)
			{
				stringBuilder.AppendFormat("font:{0}, size: {1}M. ", font.name, (float)num7 * num);
			}
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("font total usage :{0}M \r\n", (float)num6 * num);
		long num8 = 0L;
		long num9 = 0L;
		Shader[] array7 = Resources.FindObjectsOfTypeAll<Shader>();
		stringBuilder.AppendFormat("shader usage of count:{0} ", array7.Length);
		Shader[] array8 = array7;
		for (int i = 0; i < array8.Length; i++)
		{
			num9 = Profiler.GetRuntimeMemorySizeLong(array8[i]);
			num8 += num9;
		}
		stringBuilder.AppendFormat("shader total usage :{0}M \r\n", (float)num8 * num);
		stringBuilder.AppendLine("@@@@    MemUseage Check end");
		Debug.LogWarning(stringBuilder.ToString());
	}

	public static T InstantiateEx<T>(this UnityEngine.Object _1, T _1, Vector3 _1, Quaternion _1) where T : UnityEngine.Object
	{
		return Instantiate(_1, _1, _1);
	}

	public static T InstantiateEx<T>(this UnityEngine.Object _1, T _1, Transform _1, bool _1) where T : UnityEngine.Object
	{
		return Instantiate(_1, _1, _1);
	}

	public static T InstantiateEx<T>(this UnityEngine.Object _1, T _1, Transform _1) where T : UnityEngine.Object
	{
		return Instantiate(_1, _1);
	}

	public static T InstantiateEx<T>(this UnityEngine.Object _1, T _1, Vector3 _1, Quaternion _1, Transform _1) where T : UnityEngine.Object
	{
		return Instantiate(_1, _1, _1, _1);
	}

	public static T InstantiateEx<T>(this UnityEngine.Object _1, T _1) where T : UnityEngine.Object
	{
		return Instantiate(_1);
	}
}
