namespace Lens.Gameplay.Modules.BigWorld;

internal class TriggerCounter
{
	private int m_CurrentCount;

	private EElementTriggerType m_TriggerType;

	private int m_CfgTriggerFrequency;

	private int m_CfgTriggerCounter;

	public int CurrentCount => m_CurrentCount;

	private int triggerCount
	{
		get
		{
			if (m_TriggerType == EElementTriggerType.TimeEvent)
			{
				return m_CfgTriggerFrequency;
			}
			if (m_TriggerType == EElementTriggerType.TriggerEvent)
			{
				if (m_CfgTriggerCounter != 0)
				{
					return m_CfgTriggerCounter;
				}
				return 1;
			}
			return m_CfgTriggerCounter;
		}
	}

	public void Initialize(int cfgTriggerFrequency, int cfgTriggerCounter, EElementTriggerType triggerType)
	{
		m_CfgTriggerFrequency = cfgTriggerFrequency;
		m_CfgTriggerCounter = cfgTriggerCounter;
		m_TriggerType = triggerType;
		m_CurrentCount = 0;
	}

	public void Reset()
	{
		m_CurrentCount = 0;
	}

	public void Increment()
	{
		m_CurrentCount++;
	}

	public bool CanTrigger()
	{
		if (triggerCount > -1)
		{
			return triggerCount > m_CurrentCount;
		}
		return true;
	}

	public bool CanTrigger(int cfgCounter)
	{
		if (cfgCounter > -1 && cfgCounter <= m_CurrentCount)
		{
			return false;
		}
		return true;
	}

	public bool IsMaxReached()
	{
		if (triggerCount > 0 && m_CurrentCount >= triggerCount)
		{
			return true;
		}
		return false;
	}

	public void SetCount(int count)
	{
		m_CurrentCount = count;
	}

	public int GetTriggerCount()
	{
		return triggerCount;
	}
}
