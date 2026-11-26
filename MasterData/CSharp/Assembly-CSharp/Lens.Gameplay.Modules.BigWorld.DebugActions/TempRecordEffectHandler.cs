using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class TempRecordEffectHandler
{
	private const int RECORD_INTERVAL = 1;

	private float m_PassTime;

	private List<List<string>> m_RecordList = new List<List<string>>();

	public void Tick(float deltaTime)
	{
		m_PassTime += deltaTime;
		if (m_PassTime > 1f)
		{
			m_PassTime = 0f;
			RecordEffect();
		}
	}

	public void RecordEffect()
	{
		List<string> list = new List<string>(100);
		foreach (EffectPool value in EffectManager.dic.Values)
		{
			foreach (EffectPool.EffectHandle @using in value.usingList)
			{
				list.Add(@using.effectPath);
			}
		}
		m_RecordList.Add(list);
	}

	public void ExportRecord()
	{
		foreach (List<string> record in m_RecordList)
		{
			record.Sort((string s1, string s2) =>
			{
				float costByPath2 = TDEffectPriorityTable.GetCostByPath(s1);
				float costByPath3 = TDEffectPriorityTable.GetCostByPath(s2);
				return (costByPath2 == costByPath3) ? s1.CompareTo(s2) : costByPath3.CompareTo(costByPath2);
			});
		}
		string path = RuntimePath.PersistentPath + "/PerformanceMonitor_Effect/MJRecord_MonitorEffect__" + DateTime.Now.ToString("yyyy_MMdd_HHmm_ss") + ".csv";
		string directoryName = Path.GetDirectoryName(path);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		int num = 0;
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		Dictionary<int, Dictionary<int, int>> dictionary2 = new Dictionary<int, Dictionary<int, int>>();
		for (int num2 = 0; num2 < m_RecordList.Count; num2++)
		{
			dictionary2.set_Item(num2, new Dictionary<int, int>());
			List<string> list = m_RecordList.get_Item(num2);
			foreach (string item in list)
			{
				float costByPath = TDEffectPriorityTable.GetCostByPath(item);
				EffectManager.EGroupPriority priorityByPath = TDEffectPriorityTable.GetPriorityByPath(item);
				dictionary.set_Item(num2, dictionary.GetValueOrDefault(num2) + costByPath);
				dictionary2.get_Item(num2).set_Item((int)priorityByPath, dictionary2.get_Item(num2).GetValueOrDefault((int)priorityByPath) + 1);
			}
			num = Mathf.Max(num, list.Count);
		}
		using (StreamWriter streamWriter = new StreamWriter(path))
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			for (int num3 = 0; num3 < m_RecordList.Count; num3++)
			{
				text += $"第{num3}秒特效总Cost,{dictionary.GetValueOrDefault(num3)},,";
				text2 += $"第{num3}秒S特效总数,{dictionary2.GetValueOrDefault(num3)?.GetValueOrDefault(0)},,";
				text3 += $"第{num3}秒A特效总数,{dictionary2.GetValueOrDefault(num3)?.GetValueOrDefault(1)},,";
				text4 += $"第{num3}秒B特效总数,{dictionary2.GetValueOrDefault(num3)?.GetValueOrDefault(2)},,";
				text5 += $"第{num3}秒C特效总数,{dictionary2.GetValueOrDefault(num3)?.GetValueOrDefault(3)},,";
				text6 += $"第{num3}秒特效路径,特效评级,特效Cost,";
			}
			streamWriter.WriteLine(text);
			streamWriter.WriteLine(text2);
			streamWriter.WriteLine(text3);
			streamWriter.WriteLine(text4);
			streamWriter.WriteLine(text5);
			streamWriter.WriteLine();
			streamWriter.WriteLine(text6);
			for (int num4 = 0; num4 < num; num4++)
			{
				string text7 = "";
				for (int num5 = 0; num5 < m_RecordList.Count; num5++)
				{
					List<string> list2 = m_RecordList.get_Item(num5);
					text7 = ((num4 >= list2.Count) ? (text7 + ",,,") : (text7 + $"{list2.get_Item(num4)},{TDEffectPriorityTable.GetPriorityByPath(list2.get_Item(num4))},{TDEffectPriorityTable.GetCostByPath(list2.get_Item(num4))},"));
				}
				streamWriter.WriteLine(text7);
			}
		}
		m_RecordList.Clear();
	}
}
