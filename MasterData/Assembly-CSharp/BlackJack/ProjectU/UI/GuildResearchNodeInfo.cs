using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class GuildResearchNodeInfo
{
	public enum GuildResearchSkillTreeItemStateType
	{
		NotOpen,
		FullLevel,
		Open,
		CanOpen,
		End
	}

	public GuildTalentStatusInfo m_guildTalentStatusInfo;

	public GuildResearchSkillTreeItemStateType m_statusType;

	public bool m_isRecommend;

	public int m_nodeId = -1;

	public ConfigDataGuildTalentTree m_configDataInfo;

	public int CurrentLevel => m_guildTalentStatusInfo.m_level;

	public int CurrentExp
	{
		get
		{
			if (CurrentLevel == MaxLevel)
			{
				return CurrentLevelMaxExp;
			}
			return m_guildTalentStatusInfo.m_experience;
		}
	}

	public int CurrentLevelMaxExp
	{
		get
		{
			if (m_configDataInfo.LevelExp.Count <= m_guildTalentStatusInfo.m_level)
			{
				return m_configDataInfo.LevelExp.get_Item(m_configDataInfo.LevelExp.Count - 1);
			}
			return m_configDataInfo.LevelExp.get_Item(m_guildTalentStatusInfo.m_level);
		}
	}

	public int MaxLevel => m_configDataInfo.LevelExp.Count;

	public GuildResearchNodeInfo(ConfigDataGuildTalentTree _1)
	{
		m_configDataInfo = _1;
		UpdateType();
	}

	public void UpdateType()
	{
		if (m_configDataInfo == null)
		{
			return;
		}
		m_nodeId = m_configDataInfo.ID;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024mxd() == null)
		{
			return;
		}
		IGuild guild = projectUPlayerContext.GamePlayer._0024mxd();
		m_guildTalentStatusInfo = guild._0024WbC(m_nodeId);
		m_isRecommend = guild._0024XbC() == m_nodeId;
		if (guild.CheckTalentLevelFull(m_nodeId))
		{
			m_statusType = GuildResearchSkillTreeItemStateType.FullLevel;
		}
		else if (guild.CheckTalentPrerequestsFilled(m_nodeId))
		{
			if (m_guildTalentStatusInfo.m_level == 0 && m_guildTalentStatusInfo.m_experience == 0)
			{
				m_statusType = GuildResearchSkillTreeItemStateType.CanOpen;
			}
			else
			{
				m_statusType = GuildResearchSkillTreeItemStateType.Open;
			}
		}
		else
		{
			m_statusType = GuildResearchSkillTreeItemStateType.NotOpen;
		}
	}
}
