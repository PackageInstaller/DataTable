using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class TimeScaleManager : Singleton<TimeScaleManager>
{
	private class TimeScaleItemMap
	{
		private class TimeScaleInfo : ClassPoolObj
		{
			public int id;

			public float timeScale;

			public List<int> disableIdList = new List<int>();

			public bool enabled;

			public void SetTimeScale(float p1)
			{
				timeScale = p1;
			}
		}

		private List<TimeScaleInfo> m_list = new List<TimeScaleInfo>();

		private float m_timeScale;

		private Action m_actionOnTimeScaleChanged;

		public float timeScale => m_timeScale;

		public void Init(Action p1)
		{
			m_actionOnTimeScaleChanged = p1;
			UpdateTimeScale();
		}

		public void Clear()
		{
			foreach (TimeScaleInfo item in m_list)
			{
				item.Release();
			}
			m_list.Clear();
			UpdateTimeScale();
			InvokeActionOnTimeScaleChanged();
		}

		public void SetTimeScale(int p1, float p2)
		{
			int num = IndexOf(p1);
			if (num < 0)
			{
				if (!CheckSame(p2, 1f))
				{
					TimeScaleInfo timeScaleInfo = Singleton<ClassPoolManager>.Instance.Fetch<TimeScaleInfo>();
					timeScaleInfo.id = p1;
					timeScaleInfo.timeScale = p2;
					timeScaleInfo.enabled = true;
					m_list.Add(timeScaleInfo);
					UpdateTimeScale();
					InvokeActionOnTimeScaleChanged();
				}
			}
			else if (!CheckSame(p2, m_list.get_Item(num).timeScale) || !m_list.get_Item(num).enabled)
			{
				m_list.get_Item(num).timeScale = p2;
				m_list.get_Item(num).enabled = true;
				UpdateTimeScale();
				InvokeActionOnTimeScaleChanged();
			}
		}

		public void SetEnable(int p1, ETimeScaleEnableId p2, bool p3)
		{
			int num = IndexOf(p1);
			if (num < 0)
			{
				return;
			}
			if (p3)
			{
				m_list.get_Item(num).disableIdList.Remove((int)p2);
				if (m_list.get_Item(num).disableIdList.Count == 0)
				{
					m_list.get_Item(num).enabled = true;
					UpdateTimeScale();
					InvokeActionOnTimeScaleChanged();
				}
				return;
			}
			if (m_list.get_Item(num).disableIdList.Count == 0)
			{
				m_list.get_Item(num).enabled = false;
				UpdateTimeScale();
				InvokeActionOnTimeScaleChanged();
			}
			if (!m_list.get_Item(num).disableIdList.Contains((int)p2))
			{
				m_list.get_Item(num).disableIdList.Add((int)p2);
			}
		}

		public void ResetTimeScale(int p1)
		{
			int num = IndexOf(p1);
			if (num >= 0)
			{
				m_list.get_Item(num).Release();
				m_list.RemoveAt(num);
				UpdateTimeScale();
				InvokeActionOnTimeScaleChanged();
			}
		}

		private bool CheckSame(float p1, float p2)
		{
			return (double)Mathf.Abs(p1 - p2) < 0.0001;
		}

		private int IndexOf(int p1)
		{
			for (int i = 0; i < m_list.Count; i++)
			{
				if (m_list.get_Item(i).id == p1)
				{
					return i;
				}
			}
			return -1;
		}

		private void UpdateTimeScale()
		{
			m_timeScale = 1f;
			for (int i = 0; i < m_list.Count; i++)
			{
				if (m_list.get_Item(i).enabled)
				{
					m_timeScale *= m_list.get_Item(i).timeScale;
				}
			}
		}

		private void InvokeActionOnTimeScaleChanged()
		{
			if (m_actionOnTimeScaleChanged != null)
			{
				m_actionOnTimeScaleChanged();
			}
		}
	}

	private TimeScaleItemMap m_staticMap = new TimeScaleItemMap();

	private TimeScaleItemMap m_dynamicMap = new TimeScaleItemMap();

	private PriorityStack<float> m_overrideStack = new PriorityStack<float>();

	private int m_dynamicIdCursor;

	private EPerformTimeScaleMode m_performTimeScaleMode;

	private bool m_ignorePerformTimeScale;

	private TimerMap m_staticTimerMap = new TimerMap();

	private float m_timeScale = 1f;

	public EPerformTimeScaleMode performTimeScaleMode => m_performTimeScaleMode;

	protected override void Init()
	{
		m_staticMap.Init(OnTimeScaleChanged);
		m_dynamicMap.Init(OnTimeScaleChanged);
		m_overrideStack.Init(0, -1f, OnOverrideStackChanged);
		OnTimeScaleChanged();
		m_staticTimerMap.onTimeUp = OnStaticTimeUp;
		Singleton<TickManager>.Instance.RegisterGlobalTick(OnTick);
	}

	private void OnTimeScaleChanged()
	{
		float num = 1f;
		if (m_overrideStack.IsTop(0))
		{
			num *= m_staticMap.timeScale;
			num *= m_dynamicMap.timeScale;
		}
		else
		{
			num = m_overrideStack.topValue;
		}
		m_timeScale = num;
		Time.timeScale = num;
		Debug.Log($"TimeScaleManager OnTimeScaleChanged {num}");
		UpdateAudioSetting(num);
	}

	private void UpdateAudioSetting(float p1)
	{
		try
		{
			AudioPlayUtility.PlaySoundIndependently(((double)(p1 - 1f) > 0.01) ? "CB_CombatSpeedUpEnable" : "CB_CombatSpeedUpDisable");
			float p2 = ((!((double)p1 > 0.01)) ? 1000f : (100f / p1));
			AudioPlayUtility.SetRTPC("RTPC_CombatTimeStretchBus", p2);
			AudioPlayUtility.SetRTPC("RTPC_CombatTimeStretchGoEffect", p2);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void OnOverrideStackChanged(PriorityStack<float> p1)
	{
		OnTimeScaleChanged();
	}

	private void OnStaticTimeUp(int p1)
	{
		m_staticMap.ResetTimeScale(p1);
	}

	private void OnTick(float p1)
	{
		m_staticTimerMap.Tick(p1);
	}

	public void ClearOnBattleEnd()
	{
		m_ignorePerformTimeScale = false;
		m_dynamicMap.Clear();
		ResetStaticTimeScale(ETimeScaleId.Perform);
		ResetStaticTimeScale(ETimeScaleId.Dodge);
	}

	public void SetPerformTimeScaleMode(EPerformTimeScaleMode p1)
	{
		m_performTimeScaleMode = p1;
		if (!m_ignorePerformTimeScale)
		{
			SetStaticTimeScale(ETimeScaleId.Perform, GetPerformTimeScale(m_performTimeScaleMode));
		}
	}

	public void ResetPerformTimeScaleMode()
	{
		SetPerformTimeScaleMode(EPerformTimeScaleMode.Normal);
	}

	public EPerformTimeScaleMode TogglePerformTimeScaleMode()
	{
		m_performTimeScaleMode++;
		if (m_performTimeScaleMode >= EPerformTimeScaleMode.Max)
		{
			m_performTimeScaleMode = EPerformTimeScaleMode.Normal;
		}
		SetPerformTimeScaleMode(performTimeScaleMode);
		return performTimeScaleMode;
	}

	public void SetStaticTimeScaleDuration(ETimeScaleId p1, float p2, float p3)
	{
		m_staticTimerMap.Start((int)p1, p3);
		SetStaticTimeScale(p1, p2);
	}

	public void SetStaticTimeScale(ETimeScaleId p1, float p2)
	{
		Debug.Log($"TimeScaleManager SetStaticTimeScale {p1} {p2}");
		m_staticMap.SetTimeScale((int)p1, p2);
	}

	public void ResetStaticTimeScale(ETimeScaleId p1)
	{
		m_staticMap.ResetTimeScale((int)p1);
	}

	public void SetOverrideTimeScale(EOverrideTimeScaleStackId p1, float p2)
	{
		m_overrideStack.AddItem((int)p1, p2);
	}

	public void ResetOverrideTimeScale(EOverrideTimeScaleStackId p1)
	{
		m_overrideStack.Remove((int)p1);
	}

	public void ClearOverrideTimeScale()
	{
		m_overrideStack.RemoveAll();
	}

	public int SetDynamicTimeScale(float p1)
	{
		if (m_dynamicIdCursor < 0)
		{
			m_dynamicIdCursor = 0;
		}
		m_dynamicIdCursor++;
		m_dynamicMap.SetTimeScale(m_dynamicIdCursor, p1);
		return m_dynamicIdCursor;
	}

	public void ResetDynamicTimeScale(int p1)
	{
		m_dynamicMap.ResetTimeScale(p1);
	}

	public void ResetDynamicTimeScaleRef(ref int p1)
	{
		ResetDynamicTimeScale(p1);
		p1 = -1;
	}

	private float GetPerformTimeScale(EPerformTimeScaleMode p1)
	{
		float num = 100f;
		switch (p1)
		{
		case EPerformTimeScaleMode.Normal:
			if (BattleHelper._0024uvb())
			{
				num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode3_1);
			}
			else
			{
				num = ((!BattleStaticVar.isTeamUpMode) ? ((float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode1_1)) : ((float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode2_1)));
			}
			break;
		case EPerformTimeScaleMode.SpeedX2:
			if (BattleHelper._0024uvb())
			{
				num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode3_2);
			}
			else
			{
				num = ((!BattleStaticVar.isTeamUpMode) ? ((float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode1_2)) : ((float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode2_2)));
			}
			break;
		case EPerformTimeScaleMode.SpeedX3:
			if (BattleHelper._0024uvb())
			{
				num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode3_3);
			}
			else
			{
				num = ((!BattleStaticVar.isTeamUpMode) ? ((float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode1_3)) : ((float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode2_3)));
			}
			break;
		}
		return num / 100f;
	}

	public void SetIgnorePerformTimeScale(bool p1)
	{
		m_ignorePerformTimeScale = p1;
		if (m_ignorePerformTimeScale)
		{
			ResetStaticTimeScale(ETimeScaleId.Perform);
		}
		else
		{
			SetStaticTimeScale(ETimeScaleId.Perform, GetPerformTimeScale(m_performTimeScaleMode));
		}
	}

	public void SetStaticTimeScaleEnable(ETimeScaleId p1, ETimeScaleEnableId p2, bool p3)
	{
		m_staticMap.SetEnable((int)p1, p2, p3);
	}
}
