using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildBattlePveDataContainer : GuildBattlePveDataContainerBase, IGuildBattlePveDataContainer, IGuildBattlePveDataContainerBase
{
	private GuildBattlePveDataSection m_ds;

	public override void Init(GuildBattlePveDataSectionBase _1)
	{
		base.Init(_1);
		m_ds = _1 as GuildBattlePveDataSection;
	}

	public void ClearUserInfo()
	{
		for (int i = 0; i < m_ds.CurPVELevelGroupIds.Length; i++)
		{
			m_ds.CurPVELevelGroupIds[i] = 0;
		}
	}

	public int GetLevelGroupInfo(int _1)
	{
		return m_ds.CurPVELevelGroupIds[_1 - 1];
	}

	public void UpdateLevelGroupId(int _1, int _1)
	{
		m_ds.CurPVELevelGroupIds[_1 - 1] = _1;
	}
}
