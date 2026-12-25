using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompExpeditionTeam : GuildCompExpeditionTeamBase, IGuildCompExpeditionTeam, IGuildCompExpeditionTeamBase, IGuildCompBase, IGuildExpeditionTeamBase, IGuildExpeditionTeam
{
	protected IGuildExpeditionTeamDataContainer m_dc;

	public GuildCompExpeditionTeam(IGuildCompOwner p1, IGuildExpeditionTeamDataContainer p2)
		: base(p1, p2)
	{
		m_dc = p2;
	}

	public void SaveExpeditionTeam(int p1, List<int> p2)
	{
		if (0 <= p1 && p1 < _0024McC())
		{
			m_dc.SetUserTeam(p1, p2);
		}
	}

	public GuildExpeditionTeamInfo GetExpeditionTeam(int p1)
	{
		return m_dc.GetUserTeam()._0024ah(p1);
	}

	public void UseExpeditionTeam(int p1, List<int> p2, string p3)
	{
		if (p2 != null && p2.Count > 0)
		{
			SaveExpeditionTeam(p1, p2);
		}
		m_dc.SetTeamCD(p1);
		m_compMembersBase._0024JCC(p3);
	}

	public List<int> GetInCoolingCharIds()
	{
		List<int> list = new List<int>();
		foreach (GuildExpeditionTeamInfo item in m_dc.GetUserTeam()._0024bh())
		{
			if (item.ColdState)
			{
				list.AddRange(item.CharIds);
			}
		}
		return list;
	}

	public override void GmResetExpeditionTeamCD(string p1)
	{
		m_dc.GetUserTeam()._0024Ch();
	}

	public void UseExpeditionTeamBySweep(int p1, string p2)
	{
		SaveExpeditionTeam(p1, EnumerableEmptyRefs.EmptyListInts);
		m_dc.SetTeamCD(p1);
		m_compMembersBase._0024JCC(p2);
	}
}
