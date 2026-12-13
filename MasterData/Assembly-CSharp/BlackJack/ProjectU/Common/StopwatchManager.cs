using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class StopwatchManager
{
	public struct StatisticResult(string _1, double _1, int _1, double _1)
	{
		public string _msg = _1;

		public double _averageTime = _1;

		public int _count = _1;

		public double _totalTime = _1;

		public string log => $"{_msg} total: {_totalTime}, count: {_count}, average: {_averageTime}";
	}

	public struct Result(int _1, string _1, double _1)
	{
		public int _watchID = _1;

		public string _msg = _1;

		public double _time = _1;

		public string key => $"[RuningTime - {_watchID:D2}] {_msg} ";

		public string log => $"[RuningTime - {_watchID:D2}] {_msg} {_time} ";
	}

	private static Dictionary<int, Stopwatch> _0024cX = new Dictionary<int, Stopwatch>(128);

	private static bool _0024CX = false;

	private static List<Result> _0024dX = new List<Result>(512);

	public static void _0024Udb(int _1)
	{
		if (_0024CX)
		{
			if (!_0024cX.TryGetValue(_1, out var value))
			{
				value = new Stopwatch();
				_0024cX.Add(_1, value);
			}
			value.Reset();
			value.Start();
		}
	}

	public static void _0024vdb(int _1, string _1)
	{
		if (_0024CX && _0024cX.TryGetValue(_1, out var value))
		{
			value.Stop();
			_0024dX.Add(new Result(_1, _1, value.Elapsed.TotalSeconds));
		}
	}

	private static int _0024Vdb(StatisticResult _1, StatisticResult _1)
	{
		if (!(_1._totalTime > _1._totalTime))
		{
			return 1;
		}
		return -1;
	}

	public static void _0024wdb()
	{
		if (!_0024CX || _0024dX.Count == 0)
		{
			return;
		}
		Dictionary<string, List<double>> dictionary = new Dictionary<string, List<double>>();
		foreach (Result item in _0024dX)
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
		list.Sort((StatisticResult statisticResult, StatisticResult statisticResult2) => (!(statisticResult._totalTime > statisticResult2._totalTime)) ? 1 : (-1));
		string text = $"[Device:] {SystemInfo.deviceName},{SystemInfo.deviceModel},{SystemInfo.deviceType};\n[Processor:] {SystemInfo.processorType},{SystemInfo.processorFrequency}MHz,{SystemInfo.processorCount}Cores;\n[Memory:]{SystemInfo.systemMemorySize}MB;\n[MaxTextureSize:] {SystemInfo.maxTextureSize};\n[OperatingSystem:] {SystemInfo.operatingSystem};\n[Graphic:] {SystemInfo.graphicsDeviceName},{SystemInfo.graphicsDeviceType},{SystemInfo.graphicsMemorySize}MB";
		Debug.Log(text);
		_0024xdb(Debug.Log, _0024dX, list);
		string text2 = string.Format("{0}{1}{2}_{3}{4:D2}{5:D2}_{6:D2}{7:D2}{8:D2}.log", Application.persistentDataPath, Path.AltDirectorySeparatorChar, "RunningTime", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
		StreamWriter streamWriter = new StreamWriter(text2);
		streamWriter.WriteLine(text2);
		streamWriter.WriteLine(text);
		streamWriter.WriteLine();
		_0024xdb(streamWriter.WriteLine, _0024dX, list);
		streamWriter.WriteLine();
		streamWriter.WriteLine("File closed.");
		streamWriter.Close();
		_0024dX.Clear();
	}

	public static void _0024Wdb(bool _1 = true)
	{
		_0024CX = _1;
	}

	private static void _0024xdb(Action<string> _1, List<Result> _1, List<StatisticResult> _1)
	{
		_1("--------------------- LOG ------------------------");
		foreach (Result item in _1)
		{
			_1(item.log);
		}
		_1("--------------------- STATISTIC ------------------------");
		foreach (StatisticResult item2 in _1)
		{
			_1(item2.log);
		}
	}
}
