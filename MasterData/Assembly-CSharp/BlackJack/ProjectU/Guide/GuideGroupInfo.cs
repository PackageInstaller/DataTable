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

	public string descStr => ConfigDataUtils._0024kGb(m_config.DescStrKey);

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

	public GuideGroupInfo(ConfigDataUserGuideGroup _1)
	{
		m_config = _1;
		m_enabled = _1.Enabled;
		foreach (KeyValuePair<int, ConfigDataUserGuideStep> item2 in ConfigDataLoader.Instance.GetAllConfigDataUserGuideStep())
		{
			if (item2.Key >= m_config.StartStepId && item2.Key <= m_config.EndStepId)
			{
				GuideStepInfo item = new GuideStepInfo(item2.Value);
				m_stepList.Add(item);
			}
		}
	}

	public bool NeedSortActorId(int _1)
	{
		return m_config.SortCharIds.Contains(_1);
	}

	public GuideStepInfo GetStepInfo(int _1)
	{
		if (_1 >= 0 && _1 < stepCount)
		{
			return m_stepList.get_Item(_1);
		}
		return null;
	}

	public bool CheckGameFuncType(GameFunctionType _1)
	{
		foreach (GuideStepInfo step in m_stepList)
		{
			if (step.gameFuncType == _1)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckContainsActionType(UserGuideTriggerActionType _1)
	{
		foreach (GuideStepInfo step in m_stepList)
		{
			if (step.config.TriggerActionType == _1)
			{
				return true;
			}
		}
		return false;
	}
}
