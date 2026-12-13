using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class GuildLogInfo
{
	public int m_modeId;

	public DateTime m_time;

	public readonly List<string> m_params = new List<string>();

	public GuildLogInfo _0024EIb()
	{
		GuildLogInfo guildLogInfo = new GuildLogInfo();
		guildLogInfo.m_modeId = m_modeId;
		guildLogInfo.m_time = m_time;
		guildLogInfo.m_params.AddRange(m_params);
		return guildLogInfo;
	}

	public string _0024fIb()
	{
		GuildMessageId modeId = (GuildMessageId)m_modeId;
		string result = "";
		switch (modeId)
		{
		case GuildMessageId.GuildMessageId_JoinGuild:
		case GuildMessageId.GuildMessageId_QuitGuild:
		case GuildMessageId.GuildMessageId_GuildAppoint:
		case GuildMessageId.GuildMessageId_ChairmanTransfer:
		case GuildMessageId.GuildMessageId_GuildDisappoint:
		{
			ConfigDataGuildMessage value2 = ConfigDataLoader.Instance.GetAllConfigDataGuildMessage().FirstOrDefault((KeyValuePair<int, ConfigDataGuildMessage> keyValuePair) => keyValuePair.Value.GuildMessageId == modeId).Value;
			if (value2 != null)
			{
				result = CombineStringTools.ReplaceHasParamContent(value2.Content, (m_params.Count > 0) ? m_params.get_Item(0) : "");
			}
			break;
		}
		case GuildMessageId.GuildMessageId_GuildImpeach:
		case GuildMessageId.GuildMessageId_ExpeditionBossFightStart:
		case GuildMessageId.GuildMessageId_ExpeditionBossRewardStart:
		{
			ConfigDataGuildMessage value = ConfigDataLoader.Instance.GetAllConfigDataGuildMessage().FirstOrDefault((KeyValuePair<int, ConfigDataGuildMessage> keyValuePair) => keyValuePair.Value.GuildMessageId == modeId).Value;
			if (value != null)
			{
				result = value.Content;
			}
			break;
		}
		}
		return result;
	}
}
