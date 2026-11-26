using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Utility;

public class ProfilerTime
{
	public enum ELogMode
	{
		NULL,
		immediate,
		finish
	}

	public class StepData
	{
		public string name;

		public float deltaTime;

		public int deltaFrame;

		public ProfilerTime sub;
	}

	private static ELogMode _logMode = ELogMode.finish;

	public static ProfilerTime _current;

	public string name;

	public bool isIgnorFather;

	public float time;

	public float allTime;

	public int frame;

	public int allFrame;

	public ProfilerTime father;

	private string _pre = "[PT]";

	private string _strLayer = "-";

	private string strRecursion;

	private List<StepData> m_stepData = new List<StepData>();

	public ProfilerTime(string _name, bool _isIgnorFather = false)
	{
		name = _name;
		isIgnorFather = _isIgnorFather;
		time = Time.realtimeSinceStartup;
		frame = Time.frameCount;
		if (!isIgnorFather)
		{
			if (_current != null && _current.m_stepData.Count > 0)
			{
				_current.m_stepData.get_Item(_current.m_stepData.Count - 1).sub = this;
				father = _current;
				name = father.name + "_" + name;
			}
			_current = this;
		}
		StepData item = new StepData
		{
			name = "START",
			deltaTime = 0f,
			deltaFrame = 0
		};
		m_stepData.Add(item);
		_ = _logMode;
		_ = 1;
	}

	public void Stamp(string _step)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int frameCount = Time.frameCount;
		float num = realtimeSinceStartup - time;
		allTime += num;
		int num2 = frameCount - frame;
		allFrame += num2;
		string text = _step ?? "";
		time = realtimeSinceStartup;
		frame = frameCount;
		StepData stepData = new StepData();
		stepData.name = text;
		stepData.deltaTime = num;
		stepData.deltaFrame = num2;
		m_stepData.Add(stepData);
		_ = _logMode;
		_ = 1;
	}

	public void Finish()
	{
		if (father == null)
		{
			Log();
		}
		_current = father;
	}

	private string MakeLogData(StepData data)
	{
		return $"[{name}_{data.name}]  |deltaFrame:|{data.deltaFrame}|deltaTime:|{data.deltaTime * 1000f}|{data.deltaTime / allTime * 100f}%";
	}

	private void Log(int recursion = 0)
	{
		_pre = "[PT]";
		_strLayer = "-";
		strRecursion = null;
		for (int i = 0; i < recursion; i++)
		{
			strRecursion += _strLayer;
		}
		if (_logMode == ELogMode.finish)
		{
			for (int j = 0; j < m_stepData.Count; j++)
			{
				_ = 0;
				if (m_stepData.get_Item(j).sub != null)
				{
					m_stepData.get_Item(j).sub.Log(recursion + 1);
				}
			}
		}
		if (_logMode != ELogMode.immediate)
		{
			_ = _logMode;
			_ = 2;
		}
	}
}
