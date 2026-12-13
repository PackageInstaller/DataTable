using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompBattlePve : GuildCompBattlePveBase, IGuildCompBattlePve, IGuildCompBattlePveBase, IGuildCompBase, IGuildBattlePveBase, IGuildBattlePve
{
	protected IGuildBattlePveDataContainer m_dc;

	public GuildCompBattlePve(IGuildCompOwner _1, IGuildBattlePveDataContainer _1)
		: base(_1, _1)
	{
		m_dc = _1;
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

	public int GetCurPveLevelGroupId(int _1)
	{
		if (_1 < 1 || _1 > 2)
		{
			return -1;
		}
		return m_dc.GetLevelGroupInfo(_1);
	}

	public void UpdatePveLevelGroupId(int _1, int _1)
	{
		if (_1 >= 1 && _1 <= 2)
		{
			m_dc.UpdateLevelGroupId(_1, _1);
		}
	}
}
