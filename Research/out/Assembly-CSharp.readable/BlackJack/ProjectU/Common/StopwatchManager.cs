using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class StopwatchManager
{
	public struct StatisticResult(string p1, double p2, int p3, double p4)
	{
		public string _msg = p1;

		public double _averageTime = p2;

		public int _count = p3;

		public double _totalTime = p4;

		public string log => $"{_msg} total: {_totalTime}, count: {_count}, average: {_averageTime}";
	}

	public struct Result(int p1, string p2, double p3)
	{
		public int _watchID = p1;

		public string _msg = p2;

		public double _time = p3;

		public string key => $"[RuningTime - {_watchID:D2}] {_msg} ";

		public string log => $"[RuningTime - {_watchID:D2}] {_msg} {_time} ";
	}

	private static Dictionary<int, Stopwatch> _0024SX = new Dictionary<int, Stopwatch>(128);

	private static bool _0024tX = false;

	private static List<Result> _0024TX = new List<Result>(512);

	public static void _0024aeb(int p1)
	{
		if (_0024tX)
		{
			if (!_0024SX.TryGetValue(p1, out var value))
			{
				value = new Stopwatch();
				_0024SX.Add(p1, value);
			}
			value.Reset();
			value.Start();
		}
	}

	public static void _0024Aeb(int p1, string p2)
	{
		if (_0024tX && _0024SX.TryGetValue(p1, out var value))
		{
			value.Stop();
			_0024TX.Add(new Result(p1, p2, value.Elapsed.TotalSeconds));
		}
	}

	private static int _0024beb(StatisticResult p1, StatisticResult p2)
	{
		if (!(p1._totalTime > p2._totalTime))
		{
			return 1;
		}
		return -1;
	}

	public static void _0024Beb()
	{
		if (!_0024tX || _0024TX.Count == 0)
		{
			return;
		}
		Dictionary<string, List<double>> dictionary = new Dictionary<string, List<double>>();
		foreach (Result item in _0024TX)
		{
			string key = item.key;
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = new List<double>(10);
				dictionary.Add(key, value);
			}
			value.Add(item._time);
		}
		List<StatisticResult> list = new List<StatisticResult>(50);
		foreach (KeyValuePair<string, List<double>> item2 in dictionary)
		{
			if (item2.Value.Count == 0)
			{
				continue;
			}
			double num = 0.0;
			foreach (double item3 in item2.Value)
			{
				num += item3;
			}
			list.Add(new StatisticResult(item2.Key, num / (double)item2.Value.Count, item2.Value.Count, num));
		}
		list.Sort((StatisticResult p1, StatisticResult p2) => (!(p1._totalTime > p2._totalTime)) ? 1 : (-1));
		string text = $"[Device:] {SystemInfo.deviceName},{SystemInfo.deviceModel},{SystemInfo.deviceType};\n[Processor:] {SystemInfo.processorType},{SystemInfo.processorFrequency}MHz,{SystemInfo.processorCount}Cores;\n[Memory:]{SystemInfo.systemMemorySize}MB;\n[MaxTextureSize:] {SystemInfo.maxTextureSize};\n[OperatingSystem:] {SystemInfo.operatingSystem};\n[Graphic:] {SystemInfo.graphicsDeviceName},{SystemInfo.graphicsDeviceType},{SystemInfo.graphicsMemorySize}MB";
		Debug.Log(text);
		_0024Ceb(Debug.Log, _0024TX, list);
		string text2 = string.Format("{0}{1}{2}_{3}{4:D2}{5:D2}_{6:D2}{7:D2}{8:D2}.log", Application.persistentDataPath, Path.AltDirectorySeparatorChar, "RunningTime", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
		StreamWriter streamWriter = new StreamWriter(text2);
		streamWriter.WriteLine(text2);
		streamWriter.WriteLine(text);
		streamWriter.WriteLine();
		_0024Ceb(streamWriter.WriteLine, _0024TX, list);
		streamWriter.WriteLine();
		streamWriter.WriteLine("File closed.");
		streamWriter.Close();
		_0024TX.Clear();
	}

	public static void _0024ceb(bool p1 = true)
	{
		_0024tX = p1;
	}

	private static void _0024Ceb(Action<string> p1, List<Result> p2, List<StatisticResult> p3)
	{
		p1("--------------------- LOG ------------------------");
		foreach (Result item in p2)
		{
			p1(item.log);
		}
		p1("--------------------- STATISTIC ------------------------");
		foreach (StatisticResult item2 in p3)
		{
			p1(item2.log);
		}
	}
}
