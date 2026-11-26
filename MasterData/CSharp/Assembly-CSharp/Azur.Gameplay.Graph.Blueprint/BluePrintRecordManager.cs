using System;
using System.Collections.Generic;
using System.IO;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class BluePrintRecordManager
{
	private static BluePrintRecordManager m_instance;

	private bool m_IsRecord;

	private bool m_IsScreenShot;

	private Dictionary<string, BluePrintRecordDate> m_BluePrintRecordDateDic = new Dictionary<string, BluePrintRecordDate>();

	private Dictionary<string, BluePrintRecordDate> m_UnUsedBluePrintRecordDateDic = new Dictionary<string, BluePrintRecordDate>();

	private Dictionary<string, Dictionary<int, int>> m_NodeRunCount = new Dictionary<string, Dictionary<int, int>>();

	private List<KeyValuePair<long, string>> m_TempList = new List<KeyValuePair<long, string>>();

	private const int FILE_SAVE_COUNT = 50;

	private const string IS_RECORD_KEY = "BluePrintRecord";

	private const string IS_SCREENSHOT_KEY = "BluePrintRecordScreenShot";

	public static BluePrintRecordManager Instance => m_instance;

	public static BluePrintRecordManager CreateInstance()
	{
		m_instance = new BluePrintRecordManager();
		return m_instance;
	}

	public void Init()
	{
		m_IsRecord = PlayerPrefs.HasKey("BluePrintRecord") && PlayerPrefs.GetInt("BluePrintRecord") == 1;
		m_IsScreenShot = PlayerPrefs.HasKey("BluePrintRecordScreenShot") && PlayerPrefs.GetInt("BluePrintRecordScreenShot") == 1;
	}

	public bool GetIsRecord()
	{
		return m_IsRecord;
	}

	public bool GetIsScreenShot()
	{
		return m_IsScreenShot;
	}

	public void SetIsRecord(bool b)
	{
		m_IsRecord = b;
		PlayerPrefs.SetInt("BluePrintRecord", m_IsRecord ? 1 : 0);
	}

	public void SetIsScreenShot(bool b)
	{
		m_IsScreenShot = b;
		PlayerPrefs.SetInt("BluePrintRecordScreenShot", m_IsScreenShot ? 1 : 0);
	}

	public BluePrintRecordDate GetRecordDate(string name)
	{
		if (m_BluePrintRecordDateDic.ContainsKey(name))
		{
			return m_BluePrintRecordDateDic.get_Item(name);
		}
		if (m_UnUsedBluePrintRecordDateDic.ContainsKey(name))
		{
			return m_UnUsedBluePrintRecordDateDic.get_Item(name);
		}
		return null;
	}

	public void Dispose()
	{
		foreach (KeyValuePair<string, BluePrintRecordDate> item in m_BluePrintRecordDateDic)
		{
			item.Value.EndRecord();
			item.Value.Destroy();
		}
		foreach (KeyValuePair<string, BluePrintRecordDate> item2 in m_UnUsedBluePrintRecordDateDic)
		{
			item2.Value.Destroy();
		}
		m_BluePrintRecordDateDic.Clear();
		m_UnUsedBluePrintRecordDateDic.Clear();
	}

	public void BluePrintBegin(Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		if (graph as FlowGraph == null || m_BluePrintRecordDateDic.ContainsKey(graph.name))
		{
			return;
		}
		if (m_NodeRunCount.ContainsKey(graph.name))
		{
			m_NodeRunCount.get_Item(graph.name).Clear();
		}
		else
		{
			m_NodeRunCount.Add(graph.name, new Dictionary<int, int>());
		}
		if (!m_IsRecord)
		{
			return;
		}
		string text = Application.persistentDataPath + "/BluePrintRecord";
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string[] files = Directory.GetFiles(text);
		m_TempList.Clear();
		for (int i = 0; i < files.Length; i++)
		{
			if (files[i].EndsWith(".bytes"))
			{
				files[i] = files[i].Replace('\\', '/');
				string text2 = files[i].Replace(".bytes", string.Empty);
				int num = text2.LastIndexOf('/');
				text2 = text2.Substring(num + 1, text2.Length - num - 1);
				string[] array = text2.Split('-');
				if (array.Length > 1)
				{
					long key = long.Parse(array[0].Replace("_", string.Empty));
					m_TempList.Add(new KeyValuePair<long, string>(key, files[i]));
				}
			}
		}
		if (m_TempList.Count > 49)
		{
			m_TempList.Sort((KeyValuePair<long, string> a, KeyValuePair<long, string> b) =>
			{
				if (a.Key > b.Key)
				{
					return 1;
				}
				return (a.Key < b.Key) ? (-1) : 0;
			});
			for (int num2 = 0; num2 < m_TempList.Count - 49; num2++)
			{
				File.Delete(m_TempList.get_Item(num2).Value);
			}
		}
		string arg = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
		string name = graph.name;
		FileStream fs = new FileStream($"{text}/{arg}-{name}.bytes", FileMode.Create);
		BluePrintRecordDate bluePrintRecordDate = new BluePrintRecordDate();
		bluePrintRecordDate.BeginRecord(fs);
		m_BluePrintRecordDateDic.Add(graph.name, bluePrintRecordDate);
	}

	public void BluePrintEnd(Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph)
	{
		if (m_IsRecord && m_BluePrintRecordDateDic.ContainsKey(graph.name))
		{
			if (m_UnUsedBluePrintRecordDateDic.ContainsKey(graph.name))
			{
				m_UnUsedBluePrintRecordDateDic.get_Item(graph.name).Destroy();
			}
			m_BluePrintRecordDateDic.get_Item(graph.name).EndRecord();
			m_UnUsedBluePrintRecordDateDic.set_Item(graph.name, m_BluePrintRecordDateDic.get_Item(graph.name));
			m_BluePrintRecordDateDic.Remove(graph.name);
		}
	}

	public void BluePrintNodeBegin(Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph, int node_id, int last_node_id)
	{
		if (m_NodeRunCount.ContainsKey(graph.name))
		{
			if (!m_NodeRunCount.get_Item(graph.name).ContainsKey(node_id))
			{
				m_NodeRunCount.get_Item(graph.name).Add(node_id, 0);
			}
			m_NodeRunCount.get_Item(graph.name).get_Item(node_id)++;
		}
		if (m_IsRecord && m_BluePrintRecordDateDic.ContainsKey(graph.name))
		{
			m_BluePrintRecordDateDic.get_Item(graph.name).AddNodeBegin(node_id, last_node_id);
		}
	}

	public void BluePrintAddValue(Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph, string name, string value, int node_id)
	{
		if (m_IsRecord && m_BluePrintRecordDateDic.ContainsKey(graph.name))
		{
			m_BluePrintRecordDateDic.get_Item(graph.name).AddValueDate(name, value, node_id);
		}
	}

	public int GetNodeRunCount(Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph, int node_id)
	{
		if (graph != null && m_NodeRunCount.ContainsKey(graph.name) && m_NodeRunCount.get_Item(graph.name).ContainsKey(node_id))
		{
			return m_NodeRunCount.get_Item(graph.name).get_Item(node_id);
		}
		return 0;
	}
}
