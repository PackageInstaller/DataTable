using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Utility;

public class FsmRuntimeCondition : IClass
{
	internal FsmConditionData m_conditionData;

	internal Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType m_parameterType;

	internal int m_parameterIndex;

	private bool m_isMeet;

	private bool m_isDirty;

	private bool m_hasValidParameter;

	private EFsmStateType m_fromStateName;

	private EFsmStateType m_toStateName;

	private FsmGlobalData m_globalData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public static FsmRuntimeCondition New(FsmConditionData conditionData, FsmGlobalData globalData, EFsmStateType fromStateName, EFsmStateType toStateName)
	{
		FsmRuntimeCondition fsmRuntimeCondition = ClassManager.Get<FsmRuntimeCondition>();
		fsmRuntimeCondition.Initialize(conditionData, globalData);
		fsmRuntimeCondition.m_fromStateName = fromStateName;
		fsmRuntimeCondition.m_toStateName = toStateName;
		return fsmRuntimeCondition;
	}

	public void Initialize(FsmConditionData conditionData, FsmGlobalData globalData)
	{
		m_globalData = globalData;
		m_conditionData = conditionData;
		m_parameterIndex = conditionData.index;
		m_parameterType = globalData.animatorGlobalTypeParas[conditionData.index];
		if (m_parameterIndex >= 0)
		{
			m_hasValidParameter = true;
			m_isDirty = true;
			RegisterParameterChangeListener();
		}
	}

	private void RegisterParameterChangeListener()
	{
		switch (m_parameterType)
		{
		case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Bool:
			m_globalData.parameterChangeListeners.RegisterBoolListener(m_parameterIndex, OnBoolParameterChanged);
			break;
		case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Float:
			m_globalData.parameterChangeListeners.RegisterFloatListener(m_parameterIndex, OnFloatParameterChanged);
			break;
		case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Int:
			m_globalData.parameterChangeListeners.RegisterIntListener(m_parameterIndex, OnIntParameterChanged);
			break;
		case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Trigger:
			m_globalData.parameterChangeListeners.RegisterTriggerListener(m_parameterIndex, OnTriggerParameterChanged);
			break;
		case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Custom:
			m_globalData.parameterChangeListeners.registerStringListener(m_parameterIndex, OnCustomParameterChanged);
			break;
		}
	}

	private void UnregisterParameterChangeListener()
	{
		switch (m_parameterType)
		{
		case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Bool:
			m_globalData.parameterChangeListeners.UnregisterBoolListener(m_parameterIndex, OnBoolParameterChanged);
			break;
		case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Float:
			m_globalData.parameterChangeListeners.UnregisterFloatListener(m_parameterIndex, OnFloatParameterChanged);
			break;
		case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Int:
			m_globalData.parameterChangeListeners.UnregisterIntListener(m_parameterIndex, OnIntParameterChanged);
			break;
		case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Trigger:
			m_globalData.parameterChangeListeners.UnregisterTriggerListener(m_parameterIndex, OnTriggerParameterChanged);
			break;
		case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Custom:
			m_globalData.parameterChangeListeners.unregisterStringListener(m_parameterIndex, OnCustomParameterChanged);
			break;
		}
	}

	private void OnBoolParameterChanged(bool newValue)
	{
		MarkDirty();
	}

	private void OnFloatParameterChanged(float newValue)
	{
		MarkDirty();
	}

	private void OnIntParameterChanged(int newValue)
	{
		MarkDirty();
	}

	private void OnTriggerParameterChanged(bool newValue)
	{
		MarkDirty();
	}

	private void OnCustomParameterChanged(string newValue)
	{
		MarkDirty();
	}

	public void MarkDirty()
	{
		m_isDirty = true;
	}

	private void RecalculateConditionResult()
	{
		if (m_hasValidParameter)
		{
			switch (m_parameterType)
			{
			case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Bool:
				UpdateBoolConditionResult(m_globalData.GetBool(m_parameterIndex));
				break;
			case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Float:
				UpdateFloatConditionResult(m_globalData.GetFloat(m_parameterIndex));
				break;
			case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Int:
				UpdateIntConditionResult(m_globalData.GetInteger(m_parameterIndex));
				break;
			case Lens.Gameplay.Modules.BigWorld.EAnimatorControllerParameterType.Trigger:
				UpdateTriggerConditionResult(m_globalData.GetTrigger(m_parameterIndex));
				break;
			}
		}
	}

	private void UpdateBoolConditionResult(bool value)
	{
		switch (m_conditionData.mode)
		{
		case Lens.Gameplay.Modules.BigWorld.AnimConditionMode.If:
			m_isMeet = value;
			break;
		case Lens.Gameplay.Modules.BigWorld.AnimConditionMode.IfNot:
			m_isMeet = !value;
			break;
		}
	}

	private void UpdateFloatConditionResult(float value)
	{
		switch (m_conditionData.mode)
		{
		case Lens.Gameplay.Modules.BigWorld.AnimConditionMode.Greater:
			m_isMeet = value > m_conditionData.threshold;
			break;
		case Lens.Gameplay.Modules.BigWorld.AnimConditionMode.Less:
			m_isMeet = value < m_conditionData.threshold;
			break;
		}
	}

	private void UpdateIntConditionResult(int value)
	{
		switch (m_conditionData.mode)
		{
		case Lens.Gameplay.Modules.BigWorld.AnimConditionMode.Greater:
			m_isMeet = value > (int)m_conditionData.threshold;
			break;
		case Lens.Gameplay.Modules.BigWorld.AnimConditionMode.Less:
			m_isMeet = value < (int)m_conditionData.threshold;
			break;
		case Lens.Gameplay.Modules.BigWorld.AnimConditionMode.Equals:
			m_isMeet = value == (int)m_conditionData.threshold;
			break;
		case Lens.Gameplay.Modules.BigWorld.AnimConditionMode.NotEqual:
			m_isMeet = value != (int)m_conditionData.threshold;
			break;
		}
	}

	private void UpdateTriggerConditionResult(bool value)
	{
		switch (m_conditionData.mode)
		{
		case Lens.Gameplay.Modules.BigWorld.AnimConditionMode.If:
			m_isMeet = value;
			break;
		case Lens.Gameplay.Modules.BigWorld.AnimConditionMode.IfNot:
			m_isMeet = !value;
			break;
		}
	}

	public bool IsMeet()
	{
		if (!m_hasValidParameter)
		{
			return false;
		}
		if (m_isDirty)
		{
			RecalculateConditionResult();
			m_isDirty = false;
		}
		return m_isMeet;
	}

	public FsmConditionData GetConditionData()
	{
		return m_conditionData;
	}

	public void OnReset()
	{
		if (m_hasValidParameter)
		{
			UnregisterParameterChangeListener();
		}
		m_globalData = null;
		m_conditionData = null;
		m_hasValidParameter = false;
		m_isMeet = false;
		m_isDirty = false;
	}
}
