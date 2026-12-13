using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMomentDataSectionBase : GuildSelfDataSectionBase
{
	public List<GuildMomentInfo> m_momentInfos = new List<GuildMomentInfo>();

	public uint m_seq;

	public override void ClearInitedData()
	{
		m_momentInfos.Clear();
	}

	public override GuildDataSectionId _0024Azc()
	{
		return GuildDataSectionId.MomentDS;
	}
}
