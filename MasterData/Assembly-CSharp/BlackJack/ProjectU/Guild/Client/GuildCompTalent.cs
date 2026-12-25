using System;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompTalent : GuildCompTalentBase, IGuildCompTalent, IGuildCompTalentBase, IGuildCompBase, IGuildTalentBase, IGuildTalent
{
	private IGuildTalentDataContainer m_dc;

	public GuildCompTalent(IGuildCompOwner p1, IGuildTalentDataContainer p2)
		: base(p1, p2)
	{
		m_dc = p2;
	}

	public bool CheckTalentLevelFull(int p1)
	{
		return _0024FG(p1);
	}

	public bool CheckTalentPrerequestsFilled(int p1)
	{
		return _0024fG(p1);
	}

	public void UpdateTalentLevelExp(int p1, int p2, int p3, string p4, bool p5)
	{
		_0024EG(p1, p2, p3);
		m_compMembersBase._0024iCC(p4, p5);
	}

	public int GetTalentTodayItem()
	{
		return m_dc.GetTodayItemId();
	}

	public DateTime GetTalentTodayItemNextRefreshTime()
	{
		return m_dc.GetNextRefreshTime();
	}

	public void ResetTalentTodayItemNextRefreshTime()
	{
		m_dc.ResetNextRefreshTime();
	}
}
