using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildMembersDataSection : GuildMembersDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ProGuildMemberDSInfo proGuildMemberDSInfo = p1 as ProGuildMemberDSInfo;
		foreach (ProGuildMemberInfo item in proGuildMemberDSInfo.MembersInfo)
		{
			m_members.Add(PBTransformer._0024NbB(item));
		}
		m_applyUsers.AddRange(proGuildMemberDSInfo.ApplyUsers);
		_0024PCb((ushort)proGuildMemberDSInfo.Version, (ushort)proGuildMemberDSInfo.Version);
	}
}
