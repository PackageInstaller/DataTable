using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using CSnapDicList;
using UnityEngine;
using UnityEngine.Profiling;

namespace CSnapGame.Scripts.Test;

public class SimplePerformanceLogger : MonoBehaviour
{
	private readonly int[] N_Values = new int[3] { 100, 10000, 100000 };

	private const int ITERATIONS = 5;

	private void Start()
	{
		RunAllTests();
	}

	private void RunAllTests()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<b>======= Performance Test Results =======</b>");
		int[] n_Values = N_Values;
		foreach (int num in n_Values)
		{
			stringBuilder.AppendLine($"\n--- Testing with N = {num:N0} ---");
			stringBuilder.AppendLine("<b>[Add Operation]</b>");
			RunOperationTest("Dictionary Add", num, TestDictionaryAdd);
			RunOperationTest("CSnapDict Add", num, TestCSnapDictAdd);
			stringBuilder.AppendLine("<b>[Get Operation]</b>");
			RunOperationTest("Dictionary Get", num, TestDictionaryGet);
			RunOperationTest("CSnapDict Get", num, TestCSnapDictGet);
			stringBuilder.AppendLine("<b>[Remove Operation]</b>");
			RunOperationTest("Dictionary Remove", num, TestDictionaryRemove);
			RunOperationTest("CSnapDict Remove", num, TestCSnapDictRemove);
		}
		UnityEngine.Debug.Log(stringBuilder.ToString());
	}

	private void RunOperationTest(string testName, int n, Action<int, int[]> testAction)
	{
		int[] arg = GenerateKeys(n);
		testAction(n, arg);
		GC.Collect();
		GC.WaitForPendingFinalizers();
		Stopwatch stopwatch = new Stopwatch();
		long num = 0L;
		for (int i = 0; i < 5; i++)
		{
			stopwatch.Restart();
			testAction(n, arg);
			stopwatch.Stop();
			num += stopwatch.ElapsedMilliseconds;
		}
		long num2 = num / 5;
		long totalAllocatedMemoryLong = Profiler.GetTotalAllocatedMemoryLong();
		testAction(n, arg);
		long num3 = Profiler.GetTotalAllocatedMemoryLong() - totalAllocatedMemoryLong;
		UnityEngine.Debug.Log($"{testName.PadRight(20)} | Avg Time: {num2} ms | Allocated: {(double)num3 / 1024.0:F2} KB");
	}

	private void TestDictionaryAdd(int n, int[] keys)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>(n);
		foreach (int num in keys)
		{
			dictionary.TryAdd(num, num);
		}
	}

	private void TestCSnapDictAdd(int n, int[] keys)
	{
		CSnapDict<int, int> cSnapDict = new CSnapDict<int, int>(n);
		foreach (int num in keys)
		{
			if (!cSnapDict.ContainsKey(num))
			{
				cSnapDict.Add(num, num);
			}
		}
	}

	private void TestDictionaryGet(int n, int[] keys)
	{
		Dictionary<int, int> dictionary = PrepareFullDictionary(n, keys);
		foreach (int key in keys)
		{
			dictionary.TryGetValue(key, out var _);
		}
	}

	private void TestCSnapDictGet(int n, int[] keys)
	{
		CSnapDict<int, int> cSnapDict = PrepareFullCSnapDict(n, keys);
		foreach (int key in keys)
		{
			cSnapDict.TryGetValue(key, out var _);
		}
	}

	private void TestDictionaryRemove(int n, int[] keys)
	{
		Dictionary<int, int> dictionary = PrepareFullDictionary(n, keys);
		foreach (int key in keys)
		{
			dictionary.Remove(key);
		}
	}

	private void TestCSnapDictRemove(int n, int[] keys)
	{
		CSnapDict<int, int> cSnapDict = PrepareFullCSnapDict(n, keys);
		foreach (int key in keys)
		{
			cSnapDict.Remove(key);
		}
	}

	private int[] GenerateKeys(int n)
	{
		int[] array = new int[n];
		System.Random random = new System.Random(42);
		for (int i = 0; i < n; i++)
		{
			array[i] = random.Next();
		}
		return array;
	}

	private Dictionary<int, int> PrepareFullDictionary(int n, int[] keys)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>(n);
		foreach (int num in keys)
		{
			dictionary.TryAdd(num, num);
		}
		return dictionary;
	}

	private CSnapDict<int, int> PrepareFullCSnapDict(int n, int[] keys)
	{
		CSnapDict<int, int> cSnapDict = new CSnapDict<int, int>(n);
		foreach (int num in keys)
		{
			if (!cSnapDict.ContainsKey(num))
			{
				cSnapDict.Add(num, num);
			}
		}
		return cSnapDict;
	}
}
