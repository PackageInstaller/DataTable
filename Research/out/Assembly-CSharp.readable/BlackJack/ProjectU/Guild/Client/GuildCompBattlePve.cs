using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompBattlePve : GuildCompBattlePveBase, IGuildCompBattlePve, IGuildCompBattlePveBase, IGuildCompBase, IGuildBattlePveBase, IGuildBattlePve
{
	protected IGuildBattlePveDataContainer m_dc;

	public GuildCompBattlePve(IGuildCompOwner p1, IGuildBattlePveDataContainer p2)
		: base(p1, p2)
	{
		m_dc = p2;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		return true;
	}

	public int GetCurPveLevelGroupId(int p1)
	{
		if (p1 < 1 || p1 > 2)
		{
			return -1;
		}
		return m_dc.GetLevelGroupInfo(p1);
	}

	public void UpdatePveLevelGroupId(int p1, int p2)
	{
		if (p1 >= 1 && p1 <= 2)
		{
			m_dc.UpdateLevelGroupId(p1, p2);
		}
	}
}
