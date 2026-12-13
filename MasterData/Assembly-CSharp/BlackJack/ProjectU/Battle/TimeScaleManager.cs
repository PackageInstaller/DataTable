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

			public void SetTimeScale(float _1)
			{
				timeScale = _1;
			}
		}

		private List<TimeScaleInfo> m_list = new List<TimeScaleInfo>();

		private float m_timeScale;

		private Action m_actionOnTimeScaleChanged;

		public float timeScale => m_timeScale;

		public void Init(Action _1)
		{
			m_actionOnTimeScaleChanged = _1;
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

		public void SetTimeScale(int _1, float _1)
		{
			int num = IndexOf(_1);
			if (num < 0)
			{
				if (!CheckSame(_1, 1f))
				{
					TimeScaleInfo timeScaleInfo = Singleton<ClassPoolManager>.Instance.Fetch<TimeScaleInfo>();
					timeScaleInfo.id = _1;
					timeScaleInfo.timeScale = _1;
					timeScaleInfo.enabled = true;
					m_list.Add(timeScaleInfo);
					UpdateTimeScale();
					InvokeActionOnTimeScaleChanged();
				}
			}
			else if (!CheckSame(_1, m_list.get_Item(num).timeScale) || !m_list.get_Item(num).enabled)
			{
				m_list.get_Item(num).timeScale = _1;
				m_list.get_Item(num).enabled = true;
				UpdateTimeScale();
				InvokeActionOnTimeScaleChanged();
			}
		}

		public void SetEnable(int _1, ETimeScaleEnableId _1, bool _1)
		{
			int num = IndexOf(_1);
			if (num < 0)
			{
				return;
			}
			if (_1)
			{
				m_list.get_Item(num).disableIdList.Remove((int)_1);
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
			if (!m_list.get_Item(num).disableIdList.Contains((int)_1))
			{
				m_list.get_Item(num).disableIdList.Add((int)_1);
			}
		}

		public void ResetTimeScale(int _1)
		{
			int num = IndexOf(_1);
			if (num >= 0)
			{
				m_list.get_Item(num).Release();
				m_list.RemoveAt(num);
				UpdateTimeScale();
				InvokeActionOnTimeScaleChanged();
			}
		}

		private bool CheckSame(float _1, float _1)
		{
			return (double)Mathf.Abs(_1 - _1) < 0.0001;
		}

		private int IndexOf(int _1)
		{
			for (int i = 0; i < m_list.Count; i++)
			{
				if (m_list.get_Item(i).id == _1)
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

	private void UpdateAudioSetting(float _1)
	{
		try
		{
			AudioPlayUtility.PlaySoundIndependently(((double)(_1 - 1f) > 0.01) ? "CB_CombatSpeedUpEnable" : "CB_CombatSpeedUpDisable");
			float num = ((!((double)_1 > 0.01)) ? 1000f : (100f / _1));
			AudioPlayUtility.SetRTPC("RTPC_CombatTimeStretchBus", num);
			AudioPlayUtility.SetRTPC("RTPC_CombatTimeStretchGoEffect", num);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void OnOverrideStackChanged(PriorityStack<float> _1)
	{
		OnTimeScaleChanged();
	}

	private void OnStaticTimeUp(int _1)
	{
		m_staticMap.ResetTimeScale(_1);
	}

	private void OnTick(float _1)
	{
		m_staticTimerMap.Tick(_1);
	}

	public void ClearOnBattleEnd()
	{
		m_ignorePerformTimeScale = false;
		m_dynamicMap.Clear();
		ResetStaticTimeScale(ETimeScaleId.Perform);
		ResetStaticTimeScale(ETimeScaleId.Dodge);
	}

	public void SetPerformTimeScaleMode(EPerformTimeScaleMode _1)
	{
		m_performTimeScaleMode = _1;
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

	public void SetStaticTimeScaleDuration(ETimeScaleId _1, float _1, float _1)
	{
		m_staticTimerMap.Start((int)_1, _1);
		SetStaticTimeScale(_1, _1);
	}

	public void SetStaticTimeScale(ETimeScaleId _1, float _1)
	{
		Debug.Log($"TimeScaleManager SetStaticTimeScale {_1} {_1}");
		m_staticMap.SetTimeScale((int)_1, _1);
	}

	public void ResetStaticTimeScale(ETimeScaleId _1)
	{
		m_staticMap.ResetTimeScale((int)_1);
	}

	public void SetOverrideTimeScale(EOverrideTimeScaleStackId _1, float _1)
	{
		m_overrideStack.AddItem((int)_1, _1);
	}

	public void ResetOverrideTimeScale(EOverrideTimeScaleStackId _1)
	{
		m_overrideStack.Remove((int)_1);
	}

	public void ClearOverrideTimeScale()
	{
		m_overrideStack.RemoveAll();
	}

	public int SetDynamicTimeScale(float _1)
	{
		if (m_dynamicIdCursor < 0)
		{
			m_dynamicIdCursor = 0;
		}
		m_dynamicIdCursor++;
		m_dynamicMap.SetTimeScale(m_dynamicIdCursor, _1);
		return m_dynamicIdCursor;
	}

	public void ResetDynamicTimeScale(int _1)
	{
		m_dynamicMap.ResetTimeScale(_1);
	}

	public void ResetDynamicTimeScaleRef(ref int _1)
	{
		ResetDynamicTimeScale(_1);
		_1 = -1;
	}

	private float GetPerformTimeScale(EPerformTimeScaleMode _1)
	{
		float num = 100f;
		switch (_1)
		{
		case EPerformTimeScaleMode.Normal:
			if (BattleHelper._0024MUb())
			{
				num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode3_1);
			}
			else
			{
				num = ((!BattleStaticVar.isTeamUpMode) ? ((float)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode1_1)) : ((float)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode2_1)));
			}
			break;
		case EPerformTimeScaleMode.SpeedX2:
			if (BattleHelper._0024MUb())
			{
				num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode3_2);
			}
			else
			{
				num = ((!BattleStaticVar.isTeamUpMode) ? ((float)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode1_2)) : ((float)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode2_2)));
			}
			break;
		case EPerformTimeScaleMode.SpeedX3:
			if (BattleHelper._0024MUb())
			{
				num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode3_3);
			}
			else
			{
				num = ((!BattleStaticVar.isTeamUpMode) ? ((float)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode1_3)) : ((float)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattleTimeScaleMode2_3)));
			}
			break;
		}
		return num / 100f;
	}

	public void SetIgnorePerformTimeScale(bool _1)
	{
		m_ignorePerformTimeScale = _1;
		if (m_ignorePerformTimeScale)
		{
			ResetStaticTimeScale(ETimeScaleId.Perform);
		}
		else
		{
			SetStaticTimeScale(ETimeScaleId.Perform, GetPerformTimeScale(m_performTimeScaleMode));
		}
	}

	public void SetStaticTimeScaleEnable(ETimeScaleId _1, ETimeScaleEnableId _1, bool _1)
	{
		m_staticMap.SetEnable((int)_1, _1, _1);
	}
}
