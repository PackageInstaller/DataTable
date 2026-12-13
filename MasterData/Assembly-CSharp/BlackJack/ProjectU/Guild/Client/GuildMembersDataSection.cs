using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildMembersDataSection : GuildMembersDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ProGuildMemberDSInfo proGuildMemberDSInfo = _1 as ProGuildMemberDSInfo;
		foreach (ProGuildMemberInfo item in proGuildMemberDSInfo.MembersInfo)
		{
			m_members.Add(PBTransformer._0024gAB(item));
		}
		m_applyUsers.AddRange(proGuildMemberDSInfo.ApplyUsers);
		_0024Kcb((ushort)proGuildMemberDSInfo.Version, (ushort)proGuildMemberDSInfo.Version);
	}
}
