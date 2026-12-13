using System;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompTalent : GuildCompTalentBase, IGuildCompTalent, IGuildCompTalentBase, IGuildCompBase, IGuildTalentBase, IGuildTalent
{
	private IGuildTalentDataContainer m_dc;

	public GuildCompTalent(IGuildCompOwner _1, IGuildTalentDataContainer _1)
		: base(_1, _1)
	{
		m_dc = _1;
	}

	public bool CheckTalentLevelFull(int _1)
	{
		return _0024FG(_1);
	}

	public bool CheckTalentPrerequestsFilled(int _1)
	{
		return _0024fG(_1);
	}

	public void UpdateTalentLevelExp(int _1, int _1, int _1, string _1, bool _1)
	{
		_0024EG(_1, _1, _1);
		m_compMembersBase._0024nBC(_1, _1);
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
