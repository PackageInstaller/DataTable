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

	public AutoPlayRecordSequenceTask(string _1, bool _1)
	{
		m_skipPerform = _1;
		AnalyzeInputStr(_1);
	}

	protected override bool OnStart(object _1, Action<bool> _1)
	{
		m_index = 0;
		StartPlayRecordTask(m_index);
		return base.OnStart(_1, _1);
	}

	private void StartPlayRecordTask(int _1)
	{
		if (_1 < m_pathList.Count)
		{
			Singleton<BattleManager>.DestroyInstance();
			AutoPlayRecordTask autoPlayRecordTask = new AutoPlayRecordTask(m_pathList.get_Item(_1), m_skipPerform);
			autoPlayRecordTask.EventOnStop += OnSubTaskStop;
			autoPlayRecordTask.Start();
		}
		else
		{
			CommonUITask.Instance.EnterCamp();
			Stop();
		}
	}

	private void OnSubTaskStop(Task _1)
	{
		m_index++;
		StartPlayRecordTask(m_index);
	}

	private void AnalyzeInputStr(string _1)
	{
		m_pathList.Clear();
		if (string.IsNullOrEmpty(_1))
		{
			return;
		}
		string[] array = _1.Split('|');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				m_pathList.Add(text);
			}
		}
	}
}
