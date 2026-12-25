using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildBattlePveDataContainer : GuildBattlePveDataContainerBase, IGuildBattlePveDataContainer, IGuildBattlePveDataContainerBase
{
	private GuildBattlePveDataSection m_ds;

	public override void Init(GuildBattlePveDataSectionBase p1)
	{
		base.Init(p1);
		m_ds = p1 as GuildBattlePveDataSection;
	}

	public void ClearUserInfo()
	{
		for (int i = 0; i < m_ds.CurPVELevelGroupIds.Length; i++)
		{
			m_ds.CurPVELevelGroupIds[i] = 0;
		}
	}

	public int GetLevelGroupInfo(int p1)
	{
		return m_ds.CurPVELevelGroupIds[p1 - 1];
	}

	public void UpdateLevelGroupId(int p1, int p2)
	{
		m_ds.CurPVELevelGroupIds[p1 - 1] = p2;
	}
}
