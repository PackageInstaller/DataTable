using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompExpeditionTeam : GuildCompExpeditionTeamBase, IGuildCompExpeditionTeam, IGuildCompExpeditionTeamBase, IGuildCompBase, IGuildExpeditionTeamBase, IGuildExpeditionTeam
{
	protected IGuildExpeditionTeamDataContainer m_dc;

	public GuildCompExpeditionTeam(IGuildCompOwner _1, IGuildExpeditionTeamDataContainer _1)
		: base(_1, _1)
	{
		m_dc = _1;
	}

	public void SaveExpeditionTeam(int _1, List<int> _1)
	{
		if (0 <= _1 && _1 < _0024VWc())
		{
			m_dc.SetUserTeam(_1, _1);
		}
	}

	public GuildExpeditionTeamInfo GetExpeditionTeam(int _1)
	{
		return m_dc.GetUserTeam()._0024ZG(_1);
	}

	public void UseExpeditionTeam(int _1, List<int> _1, string _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			SaveExpeditionTeam(_1, _1);
		}
		m_dc.SetTeamCD(_1);
		m_compMembersBase._0024Sxc(_1);
	}

	public List<int> GetInCoolingCharIds()
	{
		List<int> list = new List<int>();
		foreach (GuildExpeditionTeamInfo item in m_dc.GetUserTeam()._0024Ah())
		{
			if (item.ColdState)
			{
				list.AddRange(item.CharIds);
			}
		}
		return list;
	}

	public override void GmResetExpeditionTeamCD(string _1)
	{
		m_dc.GetUserTeam()._0024ch();
	}

	public void UseExpeditionTeamBySweep(int _1, string _1)
	{
		SaveExpeditionTeam(_1, EnumerableEmptyRefs.EmptyListInts);
		m_dc.SetTeamCD(_1);
		m_compMembersBase._0024Sxc(_1);
	}
}
