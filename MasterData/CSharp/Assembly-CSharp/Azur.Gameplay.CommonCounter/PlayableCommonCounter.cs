using System;
using Azur.Gameplay.Log;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.CommonCounter;

public class PlayableCommonCounter : IClass
{
	protected int m_TargetValue;

	protected int m_ComboValue;

	protected int m_BestComboValue;

	protected int m_BestHistoryValue;

	protected EPlayableCommonCounterMode m_Mode;

	protected float m_ComboInterval;

	protected string m_TipLangKey;

	protected bool m_IsNewCounter;

	protected float m_LastIncreaseTime;

	protected bool m_IsInCombo;

	protected bool m_Visible;

	protected bool m_HasReachTarget;

	protected bool m_HasComboStart;

	protected bool m_HasComboEnd;

	public Action<PlayableCommonCounterUIOptions> onDispatchInitUI;

	public Action<int, int, int> onDispatchUpdateUI;

	public Action<bool> onDispatchSetVisible;

	public Action<int> onDispatchComboStart;

	public Action<int> onDispatchComboEnd;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool hasInitialized { get; protected set; }

	public int currentValue { get; protected set; }

	public int belongPlayableId { get; private set; }

	public bool isRunning { get; protected set; }

	protected virtual ELogModule m_LogModule => ELogModule.World;

	public event Action OnCounterReachTarget;

	public event Action OnCounterComboStart;

	public event Action OnCounterComboEnd;

	public virtual void OnReset()
	{
		ResetCounterData();
		ResetCounterConfig();
		DisposeUIModule();
		OnCounterReachTarget = null;
		OnCounterComboStart = null;
		OnCounterComboEnd = null;
		onDispatchInitUI = null;
		onDispatchUpdateUI = null;
		onDispatchSetVisible = null;
		onDispatchComboStart = null;
		onDispatchComboEnd = null;
	}

	public void Init(PlayableCommonCounterInitData initData)
	{
		if (initData == null)
		{
			MJLog.LogError("关卡通用计数器初始化失败,初始化数据为空", m_LogModule);
			return;
		}
		bool isReInit = hasInitialized;
		ResetCounterConfig();
		m_Mode = initData.mode;
		m_TargetValue = initData.targetValue;
		m_ComboValue = initData.comboValue;
		m_BestComboValue = initData.bestComboValue;
		m_ComboInterval = initData.comboInterval;
		m_BestHistoryValue = initData.bestHistoryValue;
		m_TipLangKey = initData.tipLangKey;
		m_IsNewCounter = initData.isNewCounter;
		ResetCounterData();
		currentValue = initData.currentValue;
		hasInitialized = true;
		InitUIModule(isReInit);
		UpdateUI(force: true);
	}

	private void ResetCounterData()
	{
		currentValue = 0;
		isRunning = false;
		m_HasReachTarget = false;
		m_HasComboStart = false;
		m_HasComboEnd = false;
		m_ComboValue = 0;
		m_BestComboValue = 0;
		m_LastIncreaseTime = 0f;
		m_IsInCombo = false;
	}

	private void ResetCounterConfig()
	{
		hasInitialized = false;
		m_Mode = EPlayableCommonCounterMode.None;
		m_TargetValue = 0;
		m_ComboValue = 0;
		m_BestComboValue = 0;
		m_BestHistoryValue = 0;
		m_ComboInterval = 0f;
		m_TipLangKey = null;
		belongPlayableId = 0;
	}

	public void SetValue(int value)
	{
		if (!hasInitialized)
		{
			MJLog.LogError("关卡通用计数器设置值失败,计数器未初始化", m_LogModule);
			return;
		}
		int oldValue = currentValue;
		currentValue = value;
		CheckValueStates(oldValue);
		UpdateUI();
	}

	public void AddOrSubstract(int delta)
	{
		if (hasInitialized)
		{
			int oldValue = currentValue;
			int num = currentValue + delta;
			currentValue = num;
			if (delta > 0)
			{
				CheckComboState(delta);
			}
			CheckValueStates(oldValue);
			UpdateUI();
		}
	}

	private void CheckComboState(int delta)
	{
		float time = Time.time;
		float num = time - m_LastIncreaseTime;
		if (m_ComboInterval <= 0f)
		{
			m_LastIncreaseTime = time;
			return;
		}
		if (m_LastIncreaseTime <= 0f || num >= m_ComboInterval)
		{
			if (m_IsInCombo)
			{
				m_IsInCombo = false;
				DispatchCounterComboEnd();
				OnComboEnd();
			}
			m_ComboValue = delta;
		}
		else
		{
			m_ComboValue += delta;
			if (!m_IsInCombo)
			{
				m_IsInCombo = true;
				DispatchCounterComboStart();
				OnComboStart();
			}
		}
		if (m_ComboValue > m_BestComboValue)
		{
			m_BestComboValue = m_ComboValue;
		}
		m_LastIncreaseTime = time;
	}

	public void Reset()
	{
		if (hasInitialized)
		{
			if (m_IsInCombo)
			{
				m_IsInCombo = false;
				DispatchCounterComboEnd();
				OnComboEnd();
			}
			currentValue = 0;
			m_HasReachTarget = false;
			m_HasComboStart = false;
			m_HasComboEnd = false;
			m_ComboValue = 0;
			m_LastIncreaseTime = 0f;
			UpdateUI();
		}
	}

	private void CheckValueStates(int oldValue)
	{
		if (currentValue >= m_TargetValue && m_TargetValue > 0 && !m_HasReachTarget)
		{
			m_HasReachTarget = true;
			DispatchCounterReachTarget();
			OnReachTarget();
		}
		else if (currentValue < m_TargetValue)
		{
			m_HasReachTarget = false;
		}
	}

	protected void OnReachTarget()
	{
		OnCounterReachTarget?.Invoke();
	}

	protected void OnComboStart()
	{
		OnCounterComboStart?.Invoke();
	}

	protected void OnComboEnd()
	{
		OnCounterComboEnd?.Invoke();
	}

	public void UpdateUI(bool force = false)
	{
		if (force || (hasInitialized && m_Visible))
		{
			DispatchCounterUpdateUIEvent();
		}
	}

	public void SetUIVisible(bool visible)
	{
		if (m_Visible != visible)
		{
			m_Visible = visible;
			DispatchSetCounterUIVisibleEvent();
		}
	}

	protected void DispatchInitCounterUIEvent()
	{
		onDispatchInitUI?.Invoke(GetUIModuleOptions());
	}

	protected void DispatchCounterUpdateUIEvent()
	{
		onDispatchUpdateUI?.Invoke(currentValue, m_ComboValue, m_BestComboValue);
	}

	protected void DispatchCounterReachTarget()
	{
	}

	protected void DispatchCounterComboStart()
	{
		onDispatchComboStart?.Invoke(currentValue);
	}

	protected void DispatchCounterComboEnd()
	{
		onDispatchComboEnd?.Invoke(currentValue);
	}

	protected void DispatchSetCounterUIVisibleEvent()
	{
		onDispatchSetVisible?.Invoke(m_Visible);
	}

	protected void InitUIModule(bool isReInit)
	{
		DispatchInitCounterUIEvent();
	}

	protected void DisposeUIModule()
	{
		DispatchSetCounterUIVisibleEvent();
	}

	public virtual PlayableCommonCounterUIOptions GetUIModuleOptions()
	{
		if (!hasInitialized)
		{
			return null;
		}
		PlayableCommonCounterUIOptions playableCommonCounterUIOptions = ClassManager.Get<PlayableCommonCounterUIOptions>();
		playableCommonCounterUIOptions.counterMode = m_Mode;
		playableCommonCounterUIOptions.currentValue = currentValue;
		playableCommonCounterUIOptions.targetValue = m_TargetValue;
		playableCommonCounterUIOptions.comboValue = m_ComboValue;
		playableCommonCounterUIOptions.bestComboValue = m_BestComboValue;
		playableCommonCounterUIOptions.bestHistoryValue = m_BestHistoryValue;
		playableCommonCounterUIOptions.comboInterval = m_ComboInterval;
		playableCommonCounterUIOptions.tipKey = m_TipLangKey;
		playableCommonCounterUIOptions.isNewCounter = m_IsNewCounter;
		return playableCommonCounterUIOptions;
	}
}
