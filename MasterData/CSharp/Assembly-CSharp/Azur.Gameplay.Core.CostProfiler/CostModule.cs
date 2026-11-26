using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Azur.Gameplay.Log;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Core.CostProfiler;

public class CostModule : IClass
{
	public string moduleName;

	public object key;

	public double startTime;

	public double lastEndTime;

	public List<string> remakes;

	public int repeatTimes;

	private List<CostRecord> m_Records;

	private Dictionary<CostType, Dictionary<string, CostRecord>> m_RecordMap;

	public IReadOnlyList<CostRecord> Records => m_Records;

	public IReadOnlyList<string> Remarks => remakes;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		repeatTimes = 0;
		startTime = (lastEndTime = 0.0);
		remakes = null;
		if (m_Records == null || m_Records.Count == 0)
		{
			return;
		}
		foreach (CostRecord record in m_Records)
		{
			ClassManager.Free(record);
		}
		m_Records.Clear();
		m_RecordMap.Clear();
	}

	public void Begin(string moduleName, object key, object[] others)
	{
		this.moduleName = moduleName;
		this.key = key;
		if (others != null && others.Length > 0)
		{
			remakes = new List<string> { string.Join("-", others) };
		}
		else
		{
			remakes = new List<string>();
		}
		if (m_Records == null)
		{
			m_Records = new List<CostRecord>();
		}
		if (m_RecordMap == null)
		{
			m_RecordMap = new Dictionary<CostType, Dictionary<string, CostRecord>>();
		}
		if (lastEndTime <= 0.01)
		{
			startTime = (lastEndTime = Time.realtimeSinceStartup);
		}
		repeatTimes++;
	}

	public void BeginRecord(string recordValue, CostType mode, string methodName)
	{
		CostRecord record = GetRecord(recordValue, mode);
		if (record.startTime > 0.0010000000474974513)
		{
			MJLog.LogError("CostProfiler.BeginRecord:当前记录已开始，无法重新开始：{0} => {1}", key, recordValue);
			return;
		}
		record.startMethod = methodName;
		record.startTime = Time.realtimeSinceStartup;
	}

	public void EndRecord(string recordValue, CostType mode, string remake, string method)
	{
		CostRecord record = GetRecord(recordValue, mode);
		if (record.startTime == 0.0)
		{
			record.startTime = lastEndTime;
		}
		if (record.endTime > 0.0010000000474974513)
		{
			MJLog.LogError("CostProfiler.EndRecord:当前记录已结束，结束时间将被覆盖：{0} => {1}", key, recordValue);
		}
		lastEndTime = (record.endTime = Time.realtimeSinceStartup);
		record.remake = remake;
		record.endMethod = method;
	}

	public bool End()
	{
		repeatTimes--;
		if (repeatTimes > 0)
		{
			return false;
		}
		ExportToCsv();
		m_RecordMap.Clear();
		return true;
	}

	private CostRecord GetRecord(string recordValue, CostType mode)
	{
		if (!m_RecordMap.TryGetValue(mode, out var value))
		{
			value = new Dictionary<string, CostRecord>();
			m_RecordMap.Add(mode, value);
		}
		if (!value.TryGetValue(recordValue, out var value2))
		{
			value2 = ClassManager.Get<CostRecord>();
			value2.mode = mode;
			value2.currentKey = recordValue;
			value.Add(recordValue, value2);
			m_Records.Add(value2);
		}
		return value2;
	}

	private void ExportToCsv()
	{
		if (m_Records == null || m_Records.Count == 0)
		{
			return;
		}
		try
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			string path = $"{moduleName}_{key}_{(int)(((double)realtimeSinceStartup - startTime) * 1000.0)}ms_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
			string text = Path.Combine(Application.persistentDataPath, "CostProfiler");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string text2 = Path.Combine(text, path);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("起始调用,结束调用,调用对象,操作关键字,操作类型,开始时间(s),结束时间(s),执行时间(s),执行时间(ms),上级,备注");
			m_Records.Sort((CostRecord a, CostRecord b) => (a.startTime == b.startTime) ? a.objIndex.CompareTo(b.objIndex) : a.startTime.CompareTo(b.startTime));
			foreach (CostRecord record in m_Records)
			{
				stringBuilder.AppendLine($"{record.startMethod},{record.endMethod},{record.currentKey},{record.mode},{record.startTime:F4},{record.endTime:F4},{record.endTime - record.startTime:F4},{(record.endTime - record.startTime) * 1000.0:F4},{record.remake}");
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("累计耗时,开始时间(s),结束时间(s),执行时间(s),执行时间(ms)");
			stringBuilder.AppendLine($",{startTime:F4},{realtimeSinceStartup:F4},{(double)realtimeSinceStartup - startTime:F4},{((double)realtimeSinceStartup - startTime) * 1000.0:F4}");
			File.WriteAllText(text2, stringBuilder.ToString(), Encoding.UTF8);
			MJLog.LogError("CostProfiler ExportToCsv success, file : {0}", text2);
		}
		catch (Exception ex)
		{
			MJLog.LogError("CostProfiler ExportToCsv failed: {0}", ex.Message);
		}
	}

	public void AddRecord(string recordKey, CostType mode, double duration, params string[] remakes)
	{
		CostRecord record = GetRecord(recordKey, mode);
		record.endTime = Time.realtimeSinceStartup;
		record.startTime = record.endTime - duration;
		record.remake = ((remakes != null) ? string.Join("^", remakes) : "");
	}

	public void AddRemark(string remark)
	{
		if (remakes == null)
		{
			remakes = new List<string>();
		}
		remakes.Add(remark);
	}
}
