using System;
using System.Collections.Generic;
using CSnapDicList;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class DictionaryPerformanceTest : MonoBehaviour
{
	private class TestResult
	{
		public double AddTime;

		public double GetTime;

		public double RemoveTime;

		public long MemoryUsed;

		public long OperationsCount;
	}

	[BurstCompile]
	private struct DictionaryTestJob : IJob
	{
		[ReadOnly]
		public NativeArray<int> keys;

		[ReadOnly]
		public NativeArray<int> values;

		public NativeHashMap<int, int> dict;

		public NativeArray<long> operationCount;

		public int operationType;

		public void Execute()
		{
			long num = 0L;
			switch (operationType)
			{
			case 0:
			{
				for (int j = 0; j < keys.Length; j++)
				{
					dict.TryAdd(keys.get_Item(j), values.get_Item(j));
					num++;
				}
				break;
			}
			case 1:
			{
				for (int k = 0; k < keys.Length; k++)
				{
					dict.TryGetValue(keys.get_Item(k), out var _);
					num++;
				}
				break;
			}
			case 2:
			{
				for (int i = 0; i < keys.Length; i++)
				{
					dict.Remove(keys.get_Item(i));
					num++;
				}
				break;
			}
			}
			operationCount.set_Item(0, num);
		}
	}

	private const int SMALL_SIZE = 1000;

	private const int MEDIUM_SIZE = 10000;

	private const int LARGE_SIZE = 100000;

	private const int WARM_UP_COUNT = 3;

	private const int TEST_ITERATIONS = 5;

	private void RunTest(int size)
	{
		Debug.Log($"\n=== Performance Test (Size: {size:N0}) ===\n");
		NativeArray<int> keys = new NativeArray<int>(size, Allocator.TempJob);
		NativeArray<int> values = new NativeArray<int>(size, Allocator.TempJob);
		NativeArray<long> operationCount = new NativeArray<long>(1, Allocator.TempJob);
		try
		{
			Unity.Mathematics.Random random = new Unity.Mathematics.Random((uint)UnityEngine.Random.Range(1, int.MaxValue));
			for (int i = 0; i < size; i++)
			{
				keys.set_Item(i, random.NextInt());
				values.set_Item(i, random.NextInt());
			}
			TestResult testResult = TestDictionary(keys, values, size);
			TestResult testResult2 = TestNativeHashMap(keys, values, size, operationCount);
			TestResult testResult3 = TestCSnapDict(keys, values, size);
			PrintResults("Dictionary", testResult, size);
			PrintResults("NativeHashMap", testResult2, size);
			PrintResults("CSnapDict", testResult3, size);
			PrintComparison(testResult, testResult2, testResult3);
		}
		finally
		{
			keys.Dispose();
			values.Dispose();
			operationCount.Dispose();
		}
	}

	private TestResult TestDictionary(NativeArray<int> keys, NativeArray<int> values, int size)
	{
		TestResult testResult = new TestResult();
		for (int i = 0; i < 8; i++)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>(size);
			long totalMemory = GC.GetTotalMemory(forceFullCollection: true);
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			for (int j = 0; j < size; j++)
			{
				dictionary.Add(keys.get_Item(j), values.get_Item(j));
			}
			if (i >= 3)
			{
				testResult.AddTime += (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
				testResult.MemoryUsed += GC.GetTotalMemory(forceFullCollection: false) - totalMemory;
				testResult.OperationsCount += size;
			}
			realtimeSinceStartup = Time.realtimeSinceStartup;
			for (int k = 0; k < size; k++)
			{
				dictionary.get_Item(keys.get_Item(k));
			}
			if (i >= 3)
			{
				testResult.GetTime += (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
			}
			realtimeSinceStartup = Time.realtimeSinceStartup;
			for (int l = 0; l < size; l++)
			{
				dictionary.Remove(keys.get_Item(l));
			}
			if (i >= 3)
			{
				testResult.RemoveTime += (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
			}
		}
		testResult.AddTime /= 5.0;
		testResult.GetTime /= 5.0;
		testResult.RemoveTime /= 5.0;
		testResult.MemoryUsed /= 5L;
		testResult.OperationsCount /= 5L;
		return testResult;
	}

	private TestResult TestNativeHashMap(NativeArray<int> keys, NativeArray<int> values, int size, NativeArray<long> operationCount)
	{
		TestResult testResult = new TestResult();
		for (int i = 0; i < 8; i++)
		{
			using NativeHashMap<int, int> dict = new NativeHashMap<int, int>(size, Allocator.TempJob);
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			new DictionaryTestJob
			{
				dict = dict,
				keys = keys,
				values = values,
				operationCount = operationCount,
				operationType = 0
			}.Schedule().Complete();
			if (i >= 3)
			{
				testResult.AddTime += (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
				testResult.OperationsCount += operationCount.get_Item(0);
			}
			realtimeSinceStartup = Time.realtimeSinceStartup;
			new DictionaryTestJob
			{
				dict = dict,
				keys = keys,
				values = values,
				operationCount = operationCount,
				operationType = 1
			}.Schedule().Complete();
			if (i >= 3)
			{
				testResult.GetTime += (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
			}
			realtimeSinceStartup = Time.realtimeSinceStartup;
			new DictionaryTestJob
			{
				dict = dict,
				keys = keys,
				values = values,
				operationCount = operationCount,
				operationType = 2
			}.Schedule().Complete();
			if (i >= 3)
			{
				testResult.RemoveTime += (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
			}
		}
		testResult.AddTime /= 5.0;
		testResult.GetTime /= 5.0;
		testResult.RemoveTime /= 5.0;
		testResult.OperationsCount /= 5L;
		return testResult;
	}

	private TestResult TestCSnapDict(NativeArray<int> keys, NativeArray<int> values, int size)
	{
		TestResult testResult = new TestResult();
		for (int i = 0; i < 8; i++)
		{
			CSnapDict<int, int> cSnapDict = new CSnapDict<int, int>(size);
			long totalMemory = GC.GetTotalMemory(forceFullCollection: true);
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			for (int j = 0; j < size; j++)
			{
				cSnapDict.Add(keys.get_Item(j), values.get_Item(j));
			}
			if (i >= 3)
			{
				testResult.AddTime += (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
				testResult.MemoryUsed += GC.GetTotalMemory(forceFullCollection: false) - totalMemory;
				testResult.OperationsCount += size;
			}
			realtimeSinceStartup = Time.realtimeSinceStartup;
			for (int k = 0; k < size; k++)
			{
				cSnapDict.TryGetValue(keys.get_Item(k), out var _);
			}
			if (i >= 3)
			{
				testResult.GetTime += (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
			}
			realtimeSinceStartup = Time.realtimeSinceStartup;
			for (int l = 0; l < size; l++)
			{
				cSnapDict.Remove(keys.get_Item(l));
			}
			if (i >= 3)
			{
				testResult.RemoveTime += (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
			}
		}
		testResult.AddTime /= 5.0;
		testResult.GetTime /= 5.0;
		testResult.RemoveTime /= 5.0;
		testResult.MemoryUsed /= 5L;
		testResult.OperationsCount /= 5L;
		return testResult;
	}

	private void PrintResults(string name, TestResult result, int size)
	{
		Debug.Log($"\n{name} Results (size: {size:N0}):");
		Debug.Log($"Add:    {result.AddTime:F2}ms ({result.OperationsCount:N0} ops, {(double)result.OperationsCount / result.AddTime:F2} ops/ms)");
		Debug.Log($"Get:    {result.GetTime:F2}ms");
		Debug.Log($"Remove: {result.RemoveTime:F2}ms");
		if (result.MemoryUsed > 0)
		{
			Debug.Log($"Memory: {(float)result.MemoryUsed / 1024f:F2}KB");
		}
	}

	private void PrintComparison(TestResult dict, TestResult native, TestResult snap)
	{
		Debug.Log("\nPerformance Comparison (Dictionary = 1.0):");
		Debug.Log($"Add    - Native: {dict.AddTime / native.AddTime:F2}x, CSnap: {dict.AddTime / snap.AddTime:F2}x");
		Debug.Log($"Get    - Native: {dict.GetTime / native.GetTime:F2}x, CSnap: {dict.GetTime / snap.GetTime:F2}x");
		Debug.Log($"Remove - Native: {dict.RemoveTime / native.RemoveTime:F2}x, CSnap: {dict.RemoveTime / snap.RemoveTime:F2}x");
		if (snap.MemoryUsed > 0)
		{
			Debug.Log($"Memory - CSnap: {(float)dict.MemoryUsed / (float)snap.MemoryUsed:F2}x");
		}
	}

	private void Start()
	{
		Debug.Log("Starting Performance Tests...");
		RunTest(1000);
		RunTest(10000);
		RunTest(100000);
		Debug.Log("Performance Tests Completed");
	}
}
