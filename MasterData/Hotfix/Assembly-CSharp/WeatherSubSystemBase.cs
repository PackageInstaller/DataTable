using UnityEngine;

public class WeatherSubSystemBase
{
	protected WeatherMgr m_WeatherMgr;

	protected Material m_Material;

	protected WeatherNode m_CurrentWeatherNode;

	protected WeatherNode m_PreviousWeatherNode;

	protected WeatherAsset m_ActiveWeatherAsset;

	protected WeatherAsset m_NextWeatherAsset;

	protected bool m_TransitionStatus;

	protected float m_TransitionTimer;

	protected float m_TransitionInterval;

	protected bool m_ExecutingTransition;

	protected bool m_RevertTransition;

	protected bool m_SubSystemActive = true;

	protected int m_CurrentTier;

	public virtual void Init(WeatherMgr weatherMgr, Material mat)
	{
		m_WeatherMgr = weatherMgr;
		m_Material = mat;
	}

	public virtual void UpdateRealtimeWeather(float dayPercent, float startPoint, float interpolatePhase)
	{
		if (!m_SubSystemActive)
		{
			return;
		}
		setRealtimeParam(dayPercent, startPoint, interpolatePhase);
		executeOutOfControl();
		if (m_ExecutingTransition)
		{
			if (!m_TransitionStatus)
			{
				if (m_RevertTransition)
				{
					setRevertTargetParam();
				}
				else
				{
					recordRevertData();
				}
			}
		}
		else
		{
			executeInControl();
		}
	}

	protected virtual void setRealtimeParam(float dayPercent, float startPoint, float interpolatePhase)
	{
	}

	protected virtual void enableSubSystem(bool active)
	{
		m_SubSystemActive = active;
	}

	protected virtual void checkSubSystem()
	{
	}

	protected virtual void executeOutOfControl()
	{
	}

	protected virtual void executeInControl()
	{
	}

	public virtual void UpdateWeatherNodeData(float percent)
	{
		if (!m_SubSystemActive)
		{
			return;
		}
		setWeatherNodeParam(percent);
		if (percent <= 0f || percent >= 1f)
		{
			recordRevertData();
		}
		executeOutOfControl();
		if (m_ExecutingTransition)
		{
			if (!m_TransitionStatus && m_RevertTransition)
			{
				setRevertTargetParam();
			}
		}
		else
		{
			executeInControl();
		}
	}

	protected virtual void setWeatherNodeParam(float percent)
	{
	}

	public virtual void ChangeWeatherNode(WeatherNode currentWeatherNode, WeatherNode previousWeatherNode)
	{
		m_CurrentWeatherNode = currentWeatherNode;
		m_PreviousWeatherNode = previousWeatherNode;
	}

	public virtual void ChangeWeatherAsset(WeatherAsset currentWeatherAsset, WeatherAsset nextWeatherAsset)
	{
		m_ActiveWeatherAsset = currentWeatherAsset;
		m_NextWeatherAsset = nextWeatherAsset;
	}

	protected virtual void recordLastData(bool resetData = false)
	{
	}

	protected virtual void recordRevertData()
	{
	}

	protected bool canUpdateControlProperty()
	{
		if (m_ExecutingTransition)
		{
			if (!m_RevertTransition)
			{
				return !m_TransitionStatus;
			}
			return false;
		}
		return true;
	}

	public virtual void SetTotalTransitionFactor(float factor, float transitionInterval = 3f, bool resetData = false)
	{
		if (m_TransitionStatus || m_RevertTransition)
		{
			recordLastData(resetData);
		}
		else if (!m_ExecutingTransition)
		{
			recordLastData(resetData);
		}
		m_RevertTransition = false;
		m_TransitionStatus = true;
		m_ExecutingTransition = true;
		m_TransitionTimer = 0f;
		m_TransitionInterval = transitionInterval;
	}

	public virtual void Transition(float percent)
	{
		if (m_SubSystemActive)
		{
			setTransitionParam(percent);
			executeInControl();
		}
	}

	protected virtual void setTransitionParam(float percent)
	{
	}

	public virtual void RevertWeather(float interval = 3f)
	{
		if (m_TransitionStatus)
		{
			recordLastData();
			m_TransitionStatus = false;
		}
		m_RevertTransition = true;
		m_TransitionInterval = interval;
		m_TransitionTimer = 0f;
		setRevertTargetParam();
	}

	protected virtual void setRevertTargetParam()
	{
	}

	protected virtual void RevertTransition(float percent)
	{
		if (m_SubSystemActive)
		{
			setTransitionParam(percent);
			executeInControl();
		}
	}

	public virtual void TickSubSystem(float dTime)
	{
		checkSubSystem();
		if (m_SubSystemActive)
		{
			normalTick(dTime);
		}
	}

	protected void normalTick(float dTime)
	{
		if (!m_ExecutingTransition || !(m_TransitionInterval > 0f))
		{
			return;
		}
		if (m_TransitionStatus)
		{
			m_TransitionTimer += dTime;
			if (m_TransitionTimer >= m_TransitionInterval)
			{
				m_TransitionInterval = 0f;
				m_TransitionTimer = 0f;
				m_TransitionStatus = false;
				Transition(1f);
				recordLastData();
			}
			else
			{
				Transition(m_TransitionTimer / m_TransitionInterval);
			}
		}
		else if (m_RevertTransition)
		{
			m_TransitionTimer += dTime;
			if (m_TransitionTimer >= m_TransitionInterval)
			{
				m_TransitionInterval = 0f;
				m_TransitionTimer = 0f;
				m_RevertTransition = false;
				m_ExecutingTransition = false;
				RevertTransition(1f);
				recordLastData();
			}
			else
			{
				RevertTransition(m_TransitionTimer / m_TransitionInterval);
			}
		}
	}

	public virtual void Reset()
	{
	}

	public void CancelTransition()
	{
		m_ExecutingTransition = false;
		m_TransitionStatus = false;
		m_RevertTransition = false;
		m_TransitionTimer = 0f;
	}

	public void SetTier(int targetTier)
	{
		if (targetTier != m_CurrentTier)
		{
			m_CurrentTier = targetTier;
			onTierChange();
		}
	}

	protected virtual void onTierChange()
	{
	}
}
