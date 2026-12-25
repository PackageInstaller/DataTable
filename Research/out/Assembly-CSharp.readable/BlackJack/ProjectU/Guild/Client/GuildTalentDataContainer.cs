using System;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildTalentDataContainer : GuildTalentDataContainerBase, IGuildTalentDataContainer, IGuildTalentDataContainerBase
{
	private GuildTalentDataSection m_ds;

	public override void Init(GuildTalentDataSectionBase p1)
	{
		base.Init(p1);
		m_ds = p1 as GuildTalentDataSection;
	}

	public int GetTodayItemId()
	{
		return m_ds.TodayItemId;
	}

	public DateTime GetNextRefreshTime()
	{
		return m_ds.NextRefreshTime;
	}

	public void ResetNextRefreshTime()
	{
		m_ds.NextRefreshTime = DateTime.MinValue;
	}
}
