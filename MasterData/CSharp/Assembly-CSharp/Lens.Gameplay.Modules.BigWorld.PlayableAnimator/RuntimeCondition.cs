using System;
using Gameplay.Utility;
using Lens.Framework;
using Unity.Profiling;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeCondition : IClass
{
	internal PlayableDataCenter m_blackBoard;

	internal Condition m_Condition;

	private ConditionType m_type;

	private float m_threshold;

	private int m_parameterNameHash = -1;

	private bool m_hasParameterName;

	private bool m_isFloat;

	public bool isMeet;

	private bool m_lastIsMeet;

	internal Action conditionChanged;

	internal Action<bool> m_updateBoolParameterCallback;

	internal Action<float> m_updateFloatParameterGreaterCallback;

	internal Action<float> m_updateFloatParameterLessCallback;

	internal Action<int> m_updateIntegerParameterCallback;

	internal int m_handlerIndex = -1;

	private static ProfilerMarker psRuntimeConditionInitialize = new ProfilerMarker("RuntimeCondition.Initialize");

	private static ProfilerMarker updateBoolParameterCallbackCreate = new ProfilerMarker("updateBoolParameterCallbackCreate");

	private static ProfilerMarker updateFloatParameterLessCallbackCreate = new ProfilerMarker("updateFloatParameterLessCallbackCreate");

	private static ProfilerMarker updateFloatParameterGreaterCallbackCreate = new ProfilerMarker("updateFloatParameterGreaterCallbackCreate");

	private static ProfilerMarker updateIntegerParameterCallbackCreate = new ProfilerMarker("updateIntegerParameterCallbackCreate");

	private static ProfilerMarker newPlayableEventListHandlerCreate = new ProfilerMarker("newPlayableEventListHandlerCreate");

	private static ProfilerMarker switch222 = new ProfilerMarker("switch222");

	private static ProfilerMarker AddBoolChangeListener = new ProfilerMarker("AddBoolChangeListener");

	private static ProfilerMarker AddFloatChangeListener = new ProfilerMarker("AddFloatChangeListener");

	private static ProfilerMarker AddIntChangeListener = new ProfilerMarker("AddIntChangeListener");

	private static ProfilerMarker RuntimeCondition_UpdateBoolParameter = new ProfilerMarker("RuntimeCondition_UpdateBoolParameter");

	private static ProfilerMarker RuntimeCondition_UpdateBoolIsMeet = new ProfilerMarker("RuntimeCondition_UpdateBoolIsMeet");

	private static ProfilerMarker psRuntimeConditionUpdateFloatParameterGreater = new ProfilerMarker("RuntimeCondition.UpdateFloatParameterGreater");

	private static ProfilerMarker psRuntimeConditionsetLastIsMeetGreater = new ProfilerMarker("RuntimeCondition.setLastIsMeetGreater");

	private static ProfilerMarker psRuntimeConditionUpdateFloatIsMeetGreater = new ProfilerMarker("RuntimeCondition.UpdateFloatIsMeetGreater");

	private static ProfilerMarker psRuntimeConditionconditionChangedGreater = new ProfilerMarker("RuntimeCondition.conditionChangedGreater");

	private static ProfilerMarker psRuntimeConditionUpdateFloatParameterLess = new ProfilerMarker("RuntimeCondition.UpdateFloatParameterLess");

	private static ProfilerMarker psRuntimeConditionsetLastIsMeetLess = new ProfilerMarker("RuntimeCondition.setLastIsMeetLess");

	private static ProfilerMarker psRuntimeConditionUpdateFloatIsMeetLess = new ProfilerMarker("RuntimeCondition.UpdateFloatIsMeetLess");

	private static ProfilerMarker psRuntimeConditionconditionChangedLess = new ProfilerMarker("RuntimeCondition.conditionChangedLess");

	private static ProfilerMarker RuntimeCondition_OnReset = new ProfilerMarker("RuntimeCondition_OnReset");

	internal ConditionType type => m_type;

	public string parameterName => m_Condition.parameterName;

	internal float threshold => m_threshold;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public static RuntimeCondition New(Condition condition, PlayableDataCenter blackBoard)
	{
		RuntimeCondition runtimeCondition = ClassManager.Get<RuntimeCondition>();
		runtimeCondition.Initialize(condition, blackBoard);
		return runtimeCondition;
	}

	public void Initialize(Condition condition, PlayableDataCenter blackBoard)
	{
		using (new ProfilerScope(psRuntimeConditionInitialize))
		{
			m_blackBoard = blackBoard;
			m_Condition = condition;
			m_threshold = m_Condition.threshold;
			m_type = m_Condition.mode;
			m_handlerIndex = -1;
			if (string.IsNullOrEmpty(parameterName))
			{
				return;
			}
			m_parameterNameHash = AnimParamHash.ToHash(parameterName);
			using (new ProfilerScope(switch222))
			{
				switch (type)
				{
				case ConditionType.If:
				case ConditionType.IfNot:
					if (!blackBoard.HasBoolParameter(m_parameterNameHash))
					{
						break;
					}
					m_hasParameterName = true;
					UpdateBoolIsMeet(blackBoard.GetBool(m_parameterNameHash));
					m_lastIsMeet = isMeet;
					using (new ProfilerScope(updateBoolParameterCallbackCreate))
					{
						if (m_updateBoolParameterCallback == null)
						{
							m_updateBoolParameterCallback = UpdateBoolParameter;
						}
					}
					using (new ProfilerScope(AddBoolChangeListener))
					{
						m_handlerIndex = blackBoard.AddBoolChangeListener(m_parameterNameHash, m_updateBoolParameterCallback);
						break;
					}
				case ConditionType.Greater:
				case ConditionType.Less:
					if (blackBoard.HasFloatParameter(m_parameterNameHash))
					{
						m_isFloat = true;
						m_hasParameterName = true;
						if (type == ConditionType.Less)
						{
							m_lastIsMeet = (isMeet = blackBoard.GetFloat(m_parameterNameHash) < threshold);
							using (new ProfilerScope(updateFloatParameterLessCallbackCreate))
							{
								if (m_updateFloatParameterLessCallback == null)
								{
									m_updateFloatParameterLessCallback = UpdateFloatParameterLess;
								}
							}
							using (new ProfilerScope(AddFloatChangeListener))
							{
								m_handlerIndex = blackBoard.AddFloatChangeListener(m_parameterNameHash, m_updateFloatParameterLessCallback);
								break;
							}
						}
						m_lastIsMeet = (isMeet = blackBoard.GetFloat(m_parameterNameHash) > threshold);
						using (new ProfilerScope(updateFloatParameterGreaterCallbackCreate))
						{
							if (m_updateFloatParameterGreaterCallback == null)
							{
								m_updateFloatParameterGreaterCallback = UpdateFloatParameterGreater;
							}
						}
						using (new ProfilerScope(AddFloatChangeListener))
						{
							m_handlerIndex = blackBoard.AddFloatChangeListener(m_parameterNameHash, m_updateFloatParameterGreaterCallback);
							break;
						}
					}
					if (!blackBoard.HasIntegerParameter(m_parameterNameHash))
					{
						break;
					}
					m_isFloat = false;
					m_hasParameterName = true;
					UpdateIntegerIsMeet(blackBoard.GetInteger(m_parameterNameHash));
					m_lastIsMeet = isMeet;
					using (new ProfilerScope(updateIntegerParameterCallbackCreate))
					{
						if (m_updateIntegerParameterCallback == null)
						{
							m_updateIntegerParameterCallback = UpdateIntegerParameter;
						}
					}
					using (new ProfilerScope(AddIntChangeListener))
					{
						m_handlerIndex = blackBoard.AddIntChangeListener(m_parameterNameHash, m_updateIntegerParameterCallback);
						break;
					}
				case ConditionType.Equals:
				case ConditionType.NotEqual:
					if (!blackBoard.HasIntegerParameter(m_parameterNameHash))
					{
						break;
					}
					m_hasParameterName = true;
					UpdateIntegerIsMeet(blackBoard.GetInteger(m_parameterNameHash));
					m_lastIsMeet = isMeet;
					using (new ProfilerScope(updateIntegerParameterCallbackCreate))
					{
						if (m_updateIntegerParameterCallback == null)
						{
							m_updateIntegerParameterCallback = UpdateIntegerParameter;
						}
					}
					using (new ProfilerScope(AddIntChangeListener))
					{
						m_handlerIndex = blackBoard.AddIntChangeListener(m_parameterNameHash, m_updateIntegerParameterCallback);
						break;
					}
				}
			}
		}
	}

	public void SetActive(bool isActive)
	{
		if (!m_hasParameterName)
		{
			return;
		}
		switch (type)
		{
		case ConditionType.If:
		case ConditionType.IfNot:
			if (isActive)
			{
				UpdateBoolIsMeet(m_blackBoard.GetBool(m_parameterNameHash));
				m_lastIsMeet = isMeet;
			}
			m_blackBoard.SetBoolActiveListener(m_parameterNameHash, m_handlerIndex, isActive);
			break;
		case ConditionType.Greater:
		case ConditionType.Less:
			if (m_isFloat)
			{
				if (isActive)
				{
					if (type == ConditionType.Less)
					{
						m_lastIsMeet = (isMeet = m_blackBoard.GetFloat(m_parameterNameHash) < threshold);
					}
					else
					{
						m_lastIsMeet = (isMeet = m_blackBoard.GetFloat(m_parameterNameHash) > threshold);
					}
				}
				m_blackBoard.SetFloatActiveListener(m_parameterNameHash, m_handlerIndex, isActive);
			}
			else
			{
				if (isActive)
				{
					UpdateIntegerIsMeet(m_blackBoard.GetInteger(m_parameterNameHash));
					m_lastIsMeet = isMeet;
				}
				m_blackBoard.SetIntegerActiveListener(m_parameterNameHash, m_handlerIndex, isActive);
			}
			break;
		case ConditionType.Equals:
		case ConditionType.NotEqual:
			if (isActive)
			{
				UpdateIntegerIsMeet(m_blackBoard.GetInteger(m_parameterNameHash));
				m_lastIsMeet = isMeet;
			}
			m_blackBoard.SetIntegerActiveListener(m_parameterNameHash, m_handlerIndex, isActive);
			break;
		}
	}

	private void UpdateBoolParameter(bool value)
	{
		using (new ProfilerScope(RuntimeCondition_UpdateBoolParameter))
		{
			m_lastIsMeet = isMeet;
			UpdateBoolIsMeet(value);
			if (m_lastIsMeet != isMeet)
			{
				conditionChanged();
			}
		}
	}

	private void UpdateBoolIsMeet(bool value)
	{
		using (new ProfilerScope(RuntimeCondition_UpdateBoolIsMeet))
		{
			if (type == ConditionType.If)
			{
				isMeet = value;
			}
			else if (type == ConditionType.IfNot)
			{
				isMeet = !value;
			}
		}
	}

	private void UpdateFloatParameterGreater(float value)
	{
		using (new ProfilerScope(psRuntimeConditionUpdateFloatParameterGreater))
		{
			using (new ProfilerScope(psRuntimeConditionsetLastIsMeetGreater))
			{
				m_lastIsMeet = isMeet;
			}
			using (new ProfilerScope(psRuntimeConditionUpdateFloatIsMeetGreater))
			{
				isMeet = value > threshold;
			}
			using (new ProfilerScope(psRuntimeConditionconditionChangedGreater))
			{
				if (m_lastIsMeet != isMeet)
				{
					conditionChanged();
				}
			}
		}
	}

	private void UpdateFloatParameterLess(float value)
	{
		using (new ProfilerScope(psRuntimeConditionUpdateFloatParameterLess))
		{
			m_lastIsMeet = isMeet;
			isMeet = value < threshold;
			if (m_lastIsMeet != isMeet)
			{
				conditionChanged();
			}
		}
	}

	private void UpdateIntegerParameter(int value)
	{
		m_lastIsMeet = isMeet;
		UpdateIntegerIsMeet(value);
		if (m_lastIsMeet != isMeet)
		{
			conditionChanged();
		}
	}

	private void UpdateIntegerIsMeet(int value)
	{
		if (type == ConditionType.Greater)
		{
			isMeet = (float)value > threshold;
		}
		else if (type == ConditionType.Less)
		{
			isMeet = (float)value < threshold;
		}
		else if (type == ConditionType.Equals)
		{
			isMeet = value == (int)threshold;
		}
		else if (type == ConditionType.NotEqual)
		{
			isMeet = value != (int)threshold;
		}
	}

	public void OnReset()
	{
		using (new ProfilerScope(RuntimeCondition_OnReset))
		{
			if (m_handlerIndex != -1)
			{
				switch (type)
				{
				case ConditionType.If:
				case ConditionType.IfNot:
					m_blackBoard.RemoveBoolChangeListener(m_parameterNameHash, m_handlerIndex);
					break;
				case ConditionType.Greater:
				case ConditionType.Less:
					if (m_isFloat)
					{
						m_blackBoard.RemoveFloatChangeListener(m_parameterNameHash, m_handlerIndex);
					}
					else
					{
						m_blackBoard.RemoveIntChangeListener(m_parameterNameHash, m_handlerIndex);
					}
					break;
				case ConditionType.Equals:
				case ConditionType.NotEqual:
					m_blackBoard.RemoveIntChangeListener(m_parameterNameHash, m_handlerIndex);
					break;
				}
			}
			m_handlerIndex = -1;
			m_Condition = null;
			m_blackBoard = null;
			m_parameterNameHash = -1;
			m_hasParameterName = false;
			isMeet = false;
			m_lastIsMeet = false;
			conditionChanged = null;
		}
	}
}
