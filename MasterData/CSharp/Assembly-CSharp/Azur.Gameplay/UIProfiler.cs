using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lens.Framework.Managers;
using UnityEngine;

namespace Azur.Gameplay;

public class UIProfiler : IUIProfile
{
	private const string Tag = "UIProfiler";

	private static readonly string[] CSVRankKeyName = new string[5] { "avg_all_pure", "avg_newPage_pure", "avg_preOpen", "avg_doOpen", "max_all_pure" };

	private static readonly string[] CSVKeyName1 = new string[2] { "pageName", "openCount" };

	private static readonly string[] CSVKeyName2 = new string[9] { "total_all", "total_all_pure", "total_newPage", "total_newPage_pure", "total_check", "total_preOpen", "total_closeAnim", "total_openAnim", "total_doOpen" };

	private static readonly string[] CSVKeyName3 = new string[9] { "avg_all", "avg_all_pure", "avg_newPage", "avg_newPage_pure", "avg_check", "avg_preOpen", "avg_closeAnim", "avg_openAnim", "avg_doOpen" };

	private static readonly string[] TableValueName = new string[9] { "d_all", "d_all_pure", "d_newPage", "d_newPage_pure", "d_check", "d_preOpen", "d_closeAnim", "d_openAnim", "d_doOpen" };

	private bool _initialized;

	private bool _remoteMode;

	private string _remoteServerUrl = "http://192.168.211.21/devserver/logUIPageOpenTime.php";

	private Dictionary<string, object> _reqParamCache = new Dictionary<string, object>();

	private List<PageOpenRecord> _recordPool = new List<PageOpenRecord>();

	private List<PageOpenRecord> _records = new List<PageOpenRecord>();

	private Dictionary<string, PageOpenRecord> _recordingMap = new Dictionary<string, PageOpenRecord>();

	private Dictionary<string, PageStatistics> _statisticsMap = new Dictionary<string, PageStatistics>();

	private string _deviceName;

	private string _deviceModel;

	private string _platform;

	private string _appVersion;

	public UIProfiler()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (!_initialized)
		{
			_deviceName = SystemInfo.deviceName;
			_deviceModel = SystemInfo.deviceModel;
			_platform = InfoManager.System;
			_appVersion = InfoManager.AppVersion;
			for (int i = 0; i < 100; i++)
			{
				PageOpenRecord item = new PageOpenRecord();
				_recordPool.Add(item);
			}
			_initialized = true;
		}
	}

	public void SetEnabled(bool enabled)
	{
		if (enabled)
		{
			Initialize();
		}
	}

	public bool IsEnabled()
	{
		return _initialized;
	}

	public void SetRemoteMode(bool isRemote)
	{
		_remoteMode = isRemote;
	}

	public void Reset()
	{
		foreach (PageOpenRecord record in _records)
		{
			_recordPool.Add(record);
		}
		_records.Clear();
	}

	public PageOpenRecord CreateRecord(string pageName)
	{
		if (_recordingMap.ContainsKey(pageName))
		{
			Debug.LogError("Duplicated PageName: " + pageName);
			return null;
		}
		PageOpenRecord pageOpenRecord;
		if (_recordPool.Count > 0)
		{
			pageOpenRecord = _recordPool.Last();
			_recordPool.RemoveAt(_recordPool.Count - 1);
			pageOpenRecord.PageName = pageName;
			pageOpenRecord.Reset();
		}
		else
		{
			pageOpenRecord = new PageOpenRecord(pageName);
		}
		_recordingMap.set_Item(pageName, pageOpenRecord);
		return pageOpenRecord;
	}

	public void CompleteRecord(PageOpenRecord record)
	{
		_records.Add(record);
		if (_remoteMode)
		{
			SendRecordToLogServer(record);
		}
		else
		{
			AddRecordToStatistics(record);
		}
		_recordingMap.Remove(record.PageName);
	}

	private void AddRecordToStatistics(PageOpenRecord record)
	{
		if (record != null)
		{
			if (!_statisticsMap.ContainsKey(record.PageName))
			{
				PageStatistics value = new PageStatistics(record.PageName);
				_statisticsMap.set_Item(record.PageName, value);
			}
			_statisticsMap.get_Item(record.PageName).AddRecord(record);
		}
	}

	private void SendRecordToLogServer(PageOpenRecord record)
	{
		if (record != null)
		{
			_reqParamCache.set_Item("deviceName", (object)_deviceName);
			_reqParamCache.set_Item("deviceModel", (object)_deviceModel);
			_reqParamCache.set_Item("platform", (object)_platform);
			_reqParamCache.set_Item("appVersion", (object)_appVersion);
			_reqParamCache.set_Item("pageName", (object)record.PageName);
			_reqParamCache.set_Item("t_allStart", (object)record.TAllStart);
			_reqParamCache.set_Item("t_newPageStart", (object)record.TNewPageStart);
			_reqParamCache.set_Item("t_checkStart", (object)record.TCheckStart);
			_reqParamCache.set_Item("t_checkEnd", (object)record.TCheckEnd);
			_reqParamCache.set_Item("t_newPageEnd", (object)record.TNewPageEnd);
			_reqParamCache.set_Item("t_preOpenStart", (object)record.TPreOpenStart);
			_reqParamCache.set_Item("t_preOpenEnd", (object)record.TPreOpenEnd);
			_reqParamCache.set_Item("t_closeAnimStart", (object)record.TCloseAnimStart);
			_reqParamCache.set_Item("t_closeAnimEnd", (object)record.TCloseAnimEnd);
			_reqParamCache.set_Item("t_openAnimStart", (object)record.TOpenAnimStart);
			_reqParamCache.set_Item("t_openAnimEnd", (object)record.TOpenAnimEnd);
			_reqParamCache.set_Item("t_doOpenStart", (object)record.TDoOpenStart);
			_reqParamCache.set_Item("t_doOpenEnd", (object)record.TDoOpenEnd);
			_reqParamCache.set_Item("t_allEnd", (object)record.TAllEnd);
		}
	}

	public void TestRemoteServer(Action<bool> callback)
	{
		if (callback != null)
		{
			HttpManager.PostJsonForText(_remoteServerUrl, "", (string rsp) =>
			{
				callback(obj: true);
			}, (string rsp) =>
			{
				callback(obj: false);
			});
		}
	}

	public PageOpenRecord GetRecordingRecord(string pageName)
	{
		if (!_recordingMap.ContainsKey(pageName))
		{
			return null;
		}
		return _recordingMap.get_Item(pageName);
	}

	public void GenerateReportCSV()
	{
		string text = "";
		string[] cSVKeyName = CSVKeyName1;
		foreach (string text2 in cSVKeyName)
		{
			text = text + text2 + ",";
		}
		cSVKeyName = CSVKeyName2;
		foreach (string text3 in cSVKeyName)
		{
			text = text + text3 + ",";
			text = text + CSVKeyName3[Array.IndexOf(CSVKeyName2, text3)] + ",";
		}
		text += "\n";
		foreach (PageStatistics value in _statisticsMap.Values)
		{
			text += GenerateSingleStatStr(value);
		}
		if (Application.isMobilePlatform)
		{
			GUIUtility.systemCopyBuffer = text;
		}
		File.WriteAllText(Application.persistentDataPath + "/ui_profiler_report.csv", text);
	}

	private string GenerateSingleStatStr(PageStatistics stat)
	{
		string text = "";
		int openCount = stat.OpenCount;
		string[] cSVKeyName = CSVKeyName1;
		foreach (string name in cSVKeyName)
		{
			text = text + stat.GetType().GetProperty(name).GetValue(stat)?.ToString() + ",";
		}
		for (int j = 0; j < TableValueName.Length; j++)
		{
			double num = (double)stat.GetType().GetProperty(TableValueName[j]).GetValue(stat);
			double decimalNumber = GetDecimalNumber(num * 1000.0 / (double)openCount);
			text = text + GetDecimalNumber(num * 1000.0) + "," + decimalNumber + ",";
			if (stat.GetType().GetProperty(CSVKeyName3[j]) != null)
			{
				stat.GetType().GetProperty(CSVKeyName3[j]).SetValue(stat, decimalNumber);
			}
		}
		return text + "\n";
	}

	private double GetDecimalNumber(double number)
	{
		return Math.Floor(number / 0.1) * 0.1;
	}

	public void GenerateReportRankCSV(int rankingLength = 10)
	{
		GenerateReportRankCSV(rankingLength, CSVRankKeyName, "/ui_profiler_report_ranking.csv");
	}

	private void GenerateReportRankCSV(int rankingLength, string[] keyNameTable, string fileName)
	{
		string text = "";
		foreach (string text2 in keyNameTable)
		{
			text = text + text2 + ",";
		}
		text += "\n";
		List<PageStatistics> list = _statisticsMap.Values.ToList();
		Dictionary<int, Dictionary<int, (string, double, int)>> dictionary = new Dictionary<int, Dictionary<int, (string, double, int)>>();
		for (int j = 0; j < keyNameTable.Length; j++)
		{
			dictionary.set_Item(j, new Dictionary<int, (string, double, int)>());
			for (int k = 0; k < rankingLength && k < list.Count; k++)
			{
				PageStatistics pageStatistics = list.get_Item(k);
				dictionary.get_Item(j).set_Item(k, (pageStatistics.PageName, (double)pageStatistics.GetType().GetProperty(keyNameTable[j]).GetValue(pageStatistics), pageStatistics.OpenCount));
			}
		}
		for (int l = 0; l < rankingLength; l++)
		{
			for (int m = 0; m < keyNameTable.Length; m++)
			{
				if (dictionary.get_Item(m).ContainsKey(l))
				{
					(string, double, int) tuple = dictionary.get_Item(m).get_Item(l);
					text += $"{tuple.Item1}({GetDecimalNumber(tuple.Item2)})({tuple.Item3}),";
				}
				else
				{
					text += "/,";
				}
			}
			text += "\n";
		}
		File.WriteAllText(Application.persistentDataPath + fileName, text);
	}

	public void BeginSample(string pageName)
	{
		if (IsEnabled())
		{
			CreateRecord(pageName);
		}
	}

	public void EndSample(string pageName)
	{
		if (IsEnabled())
		{
			PageOpenRecord recordingRecord = GetRecordingRecord(pageName);
			if (recordingRecord != null)
			{
				CompleteRecord(recordingRecord);
			}
		}
	}

	public void Mark(string pageName, string key)
	{
		if (IsEnabled())
		{
			GetRecordingRecord(pageName)?.Mark(key);
		}
	}
}
