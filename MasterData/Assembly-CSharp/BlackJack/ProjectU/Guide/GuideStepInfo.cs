using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

public class GuideStepInfo
{
	private ConfigDataUserGuideStep m_config;

	private GameFunctionType m_funcType;

	public bool needAutoHandle => m_config.TriggerType == UserGuideTriggerType.UserGuideTriggerType_Empty;

	public int id => m_config.ID;

	public ConfigDataUserGuideStep config => m_config;

	public GameFunctionType gameFuncType => m_funcType;

	public GuideStepInfo(ConfigDataUserGuideStep p1)
	{
		m_config = p1;
		if (m_config.TriggerActionType == UserGuideTriggerActionType.UserGuideTriggerActionType_NewFuncOpen && m_config.TriggerActionParamList.Count > 0)
		{
			m_funcType = GuideActionNewFuncOpen.GetFuncType(m_config.TriggerActionParamList.get_Item(0));
		}
	}

	public bool CheckCondition()
	{
		for (int i = 0; i < m_config.TriggerConditionList.Count; i++)
		{
			UserGuideTriggerConditionInfo userGuideTriggerConditionInfo = m_config.TriggerConditionList.get_Item(i);
			if (!GuideConditionUtility.CheckCondition(userGuideTriggerConditionInfo.Type, userGuideTriggerConditionInfo.Param1, userGuideTriggerConditionInfo.Param2))
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckInterruptCondition()
	{
		if (m_config.TriggerInterruptConditionList.Count > 0)
		{
			for (int i = 0; i < m_config.TriggerInterruptConditionList.Count; i++)
			{
				UserGuideTriggerConditionInfo userGuideTriggerConditionInfo = m_config.TriggerInterruptConditionList.get_Item(i);
				if (!GuideConditionUtility.CheckCondition(userGuideTriggerConditionInfo.Type, userGuideTriggerConditionInfo.Param1, userGuideTriggerConditionInfo.Param2))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public void SendStartCheckEventIdList()
	{
		for (int i = 0; i < m_config.ActionStartCheckEventIdList.Count; i++)
		{
			Singleton<SDKProxy>.Instance.Event(m_config.ActionStartCheckEventIdList.get_Item(i));
		}
	}

	public void SendEndCheckEventIdList()
	{
		for (int i = 0; i < m_config.ActionEndCheckEventIdList.Count; i++)
		{
			Singleton<SDKProxy>.Instance.Event(m_config.ActionEndCheckEventIdList.get_Item(i));
		}
	}
}
