using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class AutoPlayRecordSequenceTask : Task
{
	private List<string> m_pathList = new List<string>();

	private int m_index;

	private bool m_skipPerform;

	public AutoPlayRecordSequenceTask(string p1, bool p2)
	{
		m_skipPerform = p2;
		AnalyzeInputStr(p1);
	}

	protected override bool OnStart(object p1, Action<bool> p2)
	{
		m_index = 0;
		StartPlayRecordTask(m_index);
		return base.OnStart(p1, p2);
	}

	private void StartPlayRecordTask(int p1)
	{
		if (p1 < m_pathList.Count)
		{
			Singleton<BattleManager>.DestroyInstance();
			AutoPlayRecordTask autoPlayRecordTask = new AutoPlayRecordTask(m_pathList.get_Item(p1), m_skipPerform);
			autoPlayRecordTask.EventOnStop += OnSubTaskStop;
			autoPlayRecordTask.Start();
		}
		else
		{
			CommonUITask.Instance.EnterCamp();
			Stop();
		}
	}

	private void OnSubTaskStop(Task p1)
	{
		m_index++;
		StartPlayRecordTask(m_index);
	}

	private void AnalyzeInputStr(string p1)
	{
		m_pathList.Clear();
		if (string.IsNullOrEmpty(p1))
		{
			return;
		}
		string[] array = p1.Split('|');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				m_pathList.Add(text);
			}
		}
	}
}
