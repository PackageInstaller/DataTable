using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class EffectLifecycleRecorder
{
	private sealed class Record
	{
		public string Path;

		public int CreateFrame;

		public int PlayFrame;

		public int FreeStartFrame;

		public int ToFreeFrame;

		public int OnFreeFrame;
	}

	private sealed class Stat
	{
		public int count;

		public int freeStartMedian;

		public int totalMedian;
	}

	private static readonly Dictionary<int, Record> s_active = new Dictionary<int, Record>();

	private static readonly List<Record> s_finished = new List<Record>();

	private static readonly StringBuilder s_sb = new StringBuilder(65536);

	private static bool s_headerWritten;

	public static bool Enabled = false;

	private static string Dir => Path.Combine(Application.dataPath, "..", "Logs", "EffectABTest");

	private static string Tag
	{
		get
		{
			if (!Macro.EFFECT_AUTO_PLAY_OPTIMIZATION)
			{
				return "auto_off";
			}
			return "auto_on";
		}
	}

	private static string CsvPath => Path.Combine(Dir, "lifecycle_" + Tag + ".csv");

	private static string ReportPath => Path.Combine(Dir, "compare_report.txt");

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void InstallExitFlush()
	{
		Application.quitting -= Flush;
		Application.quitting += Flush;
	}

	public static void OnCreated(int handleIndex, string effectPath)
	{
		if (Enabled && handleIndex > 0)
		{
			s_active.set_Item(handleIndex, new Record
			{
				Path = (effectPath ?? "?"),
				CreateFrame = TimeManager.frameCount,
				PlayFrame = -1,
				FreeStartFrame = -1,
				ToFreeFrame = -1,
				OnFreeFrame = -1
			});
		}
	}

	public static void OnPlayed(int handleIndex)
	{
		if (Enabled && handleIndex > 0 && s_active.TryGetValue(handleIndex, out var value) && value.PlayFrame < 0)
		{
			value.PlayFrame = TimeManager.frameCount;
		}
	}

	public static void OnFreeStart(int handleIndex)
	{
		if (Enabled && handleIndex > 0 && s_active.TryGetValue(handleIndex, out var value))
		{
			value.FreeStartFrame = TimeManager.frameCount;
		}
	}

	public static void OnToFree(int handleIndex)
	{
		if (Enabled && handleIndex > 0 && s_active.TryGetValue(handleIndex, out var value))
		{
			value.ToFreeFrame = TimeManager.frameCount;
		}
	}

	public static void OnFreeComplete(int handleIndex)
	{
		if (Enabled && handleIndex > 0 && s_active.TryGetValue(handleIndex, out var value))
		{
			value.OnFreeFrame = TimeManager.frameCount;
			s_active.Remove(handleIndex);
			s_finished.Add(value);
			if (s_finished.Count % 32 == 0)
			{
				Flush();
			}
		}
	}

	public static void Flush()
	{
		if (s_finished.Count == 0)
		{
			return;
		}
		try
		{
			if (!Directory.Exists(Dir))
			{
				Directory.CreateDirectory(Dir);
			}
			s_sb.Clear();
			if (!s_headerWritten && !File.Exists(CsvPath))
			{
				s_sb.AppendLine("path,createFrame,playFrame,freeStartFrame,toFreeFrame,onFreeFrame,createToFreeStart,createToOnFree");
			}
			foreach (Record item in s_finished)
			{
				s_sb.Append(item.Path).Append(',').Append(item.CreateFrame)
					.Append(',')
					.Append(item.PlayFrame)
					.Append(',')
					.Append(item.FreeStartFrame)
					.Append(',')
					.Append(item.ToFreeFrame)
					.Append(',')
					.Append(item.OnFreeFrame)
					.Append(',')
					.Append((item.FreeStartFrame >= 0) ? (item.FreeStartFrame - item.CreateFrame) : (-1))
					.Append(',')
					.Append((item.OnFreeFrame >= 0) ? (item.OnFreeFrame - item.CreateFrame) : (-1))
					.Append('\n');
			}
			s_headerWritten = true;
			File.AppendAllText(CsvPath, s_sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			s_finished.Clear();
		}
		catch (Exception ex)
		{
			MJLog.LogError("[EffectLifecycleRecorder] Flush failed: {0}", ex.ToString(), ELogModule.Effect);
		}
	}

	public static string CompareAndReport(int toleranceFrames = 6)
	{
		Flush();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"[EffectLifecycleRecorder] 对比报告 (容差 {toleranceFrames} 帧 ≈ {(float)toleranceFrames * TimeManager.fixedDeltaTime * 1000f:F0}ms)");
		string path = Path.Combine(Dir, "lifecycle_auto_on.csv");
		string path2 = Path.Combine(Dir, "lifecycle_auto_off.csv");
		if (!File.Exists(path) || !File.Exists(path2))
		{
			stringBuilder.AppendLine($"缺少数据文件: on={File.Exists(path)} off={File.Exists(path2)}，请两边各测一场后再对比。目录: {Dir}");
			string text = stringBuilder.ToString();
			MJLog.LogError("{0}", text, ELogModule.Effect);
			return text;
		}
		List<string[]> list = Load(path);
		List<string[]> list2 = Load(path2);
		stringBuilder.AppendLine($"auto_on 记录 {list.Count} 条 / auto_off 记录 {list2.Count} 条");
		Dictionary<string, Stat> dictionary = GroupMedian(list);
		Dictionary<string, Stat> dictionary2 = GroupMedian(list2);
		SortedSet<string> sortedSet = new SortedSet<string>();
		foreach (string key in dictionary.Keys)
		{
			sortedSet.Add(key);
		}
		foreach (string key2 in dictionary2.Keys)
		{
			sortedSet.Add(key2);
		}
		int num = 0;
		stringBuilder.AppendLine("---- 逐特效对比 (auto_on 相对 auto_off，帧数 = 差值×fixedDeltaTime) ----");
		foreach (string item in sortedSet)
		{
			bool flag = dictionary.TryGetValue(item, out var value);
			bool flag2 = dictionary2.TryGetValue(item, out var value2);
			if (!flag || !flag2)
			{
				num++;
				stringBuilder.AppendLine($"[仅一边存在] {item}: on={flag}({(flag ? value.count : 0)}实例) off={flag2}({(flag2 ? value2.count : 0)}实例)");
				continue;
			}
			int num2 = value.freeStartMedian - value2.freeStartMedian;
			int num3 = value.totalMedian - value2.totalMedian;
			string text2 = ((Mathf.Abs(num2) > toleranceFrames) ? " <== 存活时长差异" : "");
			string text3 = ((Mathf.Abs(num3) > toleranceFrames) ? " <== 总时长差异" : "");
			if (text2.Length > 0 || text3.Length > 0)
			{
				num++;
			}
			stringBuilder.AppendLine($"{item}: 实例 on={value.count}/off={value2.count} | 存活(create→freeStart) on={value.freeStartMedian} off={value2.freeStartMedian} 差={num2}{text2} | 总(create→onFree) on={value.totalMedian} off={value2.totalMedian} 差={num3}{text3}");
		}
		stringBuilder.AppendLine((num == 0) ? "结论：全部特效在容差内一致 ✅" : $"结论：{num} 个特效超出容差，见上行标注 ❌");
		string text4 = stringBuilder.ToString();
		try
		{
			if (!Directory.Exists(Dir))
			{
				Directory.CreateDirectory(Dir);
			}
			File.WriteAllText(ReportPath, text4, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (Exception ex)
		{
			MJLog.LogError("[EffectLifecycleRecorder] report write failed: {0}", ex.ToString(), ELogModule.Effect);
		}
		return text4;
	}

	private static List<string[]> Load(string path)
	{
		List<string[]> list = new List<string[]>();
		string[] array = File.ReadAllLines(path);
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text) && !text.StartsWith("path,"))
			{
				string[] array2 = text.Split(',');
				if (array2.Length >= 7)
				{
					list.Add(array2);
				}
			}
		}
		return list;
	}

	private static Dictionary<string, Stat> GroupMedian(List<string[]> rows)
	{
		Dictionary<string, List<int[]>> dictionary = new Dictionary<string, List<int[]>>();
		foreach (string[] row in rows)
		{
			if (int.TryParse(row[6], out var result) && int.TryParse(row[7], out var result2))
			{
				string key = row[0];
				if (!dictionary.TryGetValue(key, out var value))
				{
					dictionary.set_Item(key, value = new List<int[]>());
				}
				value.Add(new int[2] { result, result2 });
			}
		}
		Dictionary<string, Stat> dictionary2 = new Dictionary<string, Stat>();
		foreach (KeyValuePair<string, List<int[]>> item in dictionary)
		{
			List<int> list = new List<int>(item.Value.Count);
			List<int> list2 = new List<int>(item.Value.Count);
			foreach (int[] item2 in item.Value)
			{
				list.Add(item2[0]);
				list2.Add(item2[1]);
			}
			list.Sort();
			list2.Sort();
			dictionary2.set_Item(item.Key, new Stat
			{
				count = item.Value.Count,
				freeStartMedian = list.get_Item(list.Count / 2),
				totalMedian = list2.get_Item(list2.Count / 2)
			});
		}
		return dictionary2;
	}

	public static void Reset()
	{
		s_active.Clear();
		s_finished.Clear();
	}
}
