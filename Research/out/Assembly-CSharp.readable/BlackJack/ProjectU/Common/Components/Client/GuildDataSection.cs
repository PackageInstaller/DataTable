using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GuildDataSection : GuildDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		GuildDataSectionNtf guildDataSectionNtf = p1 as GuildDataSectionNtf;
		_0024PCb((ushort)guildDataSectionNtf.Version, (ushort)guildDataSectionNtf.Version);
		m_guildInfo.GuildId = guildDataSectionNtf.GuildId;
		m_guildInfo.CanJoinGuildTime = new DateTime(guildDataSectionNtf.CanJoinGuildTime);
		m_guildInfo.IsKickOut = guildDataSectionNtf.IsKickOut;
		foreach (ProGuildInviteInfo inviteInfo in guildDataSectionNtf.InviteInfos)
		{
			GuildInviteInfo item = PBTransformer._0024ZbB(inviteInfo);
			m_guildInfo.InviteInfos.Add(item);
		}
	}
}
