using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

public class GuideGroupInfo
{
	private List<GuideStepInfo> m_stepList = new List<GuideStepInfo>();

	private bool m_enabled;

	private ConfigDataUserGuideGroup m_config;

	public int id => m_config.ID;

	public int battleSceneId => m_config.BattleSceneId;

	public string descStr => ConfigDataUtils._0024Shb(m_config.DescStrKey);

	public bool needRegisterFirstStep
	{
		get
		{
			if (m_config.FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Branch)
			{
				return m_config.FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_SuperBranch;
			}
			return false;
		}
	}

	public bool needSendComplete
	{
		get
		{
			if (m_config.FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Normal && m_config.FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Chapter)
			{
				return m_config.FuncType == UserGuideGroupFuncType.UserGuideGroupFuncType_SuperBranch;
			}
			return true;
		}
	}

	public bool needSendSdkEvent
	{
		get
		{
			if (m_config.FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Normal)
			{
				return m_config.FuncType == UserGuideGroupFuncType.UserGuideGroupFuncType_SuperBranch;
			}
			return true;
		}
	}

	public bool needShowInGmUi
	{
		get
		{
			if (m_config.FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Normal && m_config.FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Chapter)
			{
				return m_config.FuncType == UserGuideGroupFuncType.UserGuideGroupFuncType_SuperBranch;
			}
			return true;
		}
	}

	public bool needCallCampOrWorldMapOnComplete => m_config.FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Branch;

	public bool enabled
	{
		get
		{
			return m_enabled;
		}
		set
		{
			m_enabled = value;
		}
	}

	public GuideStepInfo firstStep => GetStepInfo(0);

	public List<GuideStepInfo> stepList => m_stepList;

	public int stepCount => m_stepList.Count;

	public bool canSkip => m_config.CanSkip;

	public bool isSuperBranch => m_config.FuncType == UserGuideGroupFuncType.UserGuideGroupFuncType_SuperBranch;

	public GuideGroupInfo(ConfigDataUserGuideGroup p1)
	{
		m_config = p1;
		m_enabled = p1.Enabled;
		foreach (KeyValuePair<int, ConfigDataUserGuideStep> item2 in ConfigDataLoader.Instance.GetAllConfigDataUserGuideStep())
		{
			if (item2.Key >= m_config.StartStepId && item2.Key <= m_config.EndStepId)
			{
				GuideStepInfo item = new GuideStepInfo(item2.Value);
				m_stepList.Add(item);
			}
		}
	}

	public bool NeedSortActorId(int p1)
	{
		return m_config.SortCharIds.Contains(p1);
	}

	public GuideStepInfo GetStepInfo(int p1)
	{
		if (p1 >= 0 && p1 < stepCount)
		{
			return m_stepList.get_Item(p1);
		}
		return null;
	}

	public bool CheckGameFuncType(GameFunctionType p1)
	{
		foreach (GuideStepInfo step in m_stepList)
		{
			if (step.gameFuncType == p1)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckContainsActionType(UserGuideTriggerActionType p1)
	{
		foreach (GuideStepInfo step in m_stepList)
		{
			if (step.config.TriggerActionType == p1)
			{
				return true;
			}
		}
		return false;
	}
}
