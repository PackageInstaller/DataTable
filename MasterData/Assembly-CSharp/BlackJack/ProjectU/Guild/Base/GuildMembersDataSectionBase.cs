using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMembersDataSectionBase : GuildSelfDataSectionBase
{
	public List<GuildMemberInfo> m_members = new List<GuildMemberInfo>();

	public List<string> m_applyUsers = new List<string>();

	public override void ClearInitedData()
	{
		m_members.Clear();
		m_applyUsers.Clear();
	}

	public override GuildDataSectionId _0024WdC()
	{
		return GuildDataSectionId.MembersDS;
	}
}
