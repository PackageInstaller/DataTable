using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildGuildBattleDataContainer : GuildGuildBattleDataContainerBase, IGuildGuildBattleDataContainer, IGuildGuildBattleDataContainerBase
{
	private GuildGuildBattleDataSection m_ds;

	public override void Init(GuildGuildBattleDataSectionBase p1)
	{
		base.Init(p1);
		m_ds = p1 as GuildGuildBattleDataSection;
	}

	public void SetIsApply(bool p1)
	{
		m_ds.SetIsApply(p1);
	}

	public void SetIsAutoApply(bool p1, bool p2)
	{
		m_ds.SetIsAutoApply(p1, p2);
	}

	public void SetSingleDefFormation(GuildBattleDefFormationSimpleInfo p1)
	{
		m_ds.SetSingleDefFormation(p1);
	}

	public void SetDefFormation(List<GuildBattleDefFormationSimpleInfo> p1)
	{
		m_ds.SetDefFormation(p1);
	}

	public void SetGroupMemberDefFormation(ulong p1, GuildBattleAttackIndexInfo p2, List<GuildBattleDefFormationSimpleInfo> p3)
	{
		m_ds.SetGroupMemberDefFormation(p1, p2, p3);
	}

	public void ResetDefFormation(int p1)
	{
		m_ds.ResetDefFormation(p1);
	}

	public void SwapDefFormationIndex(int p1, int p2)
	{
		m_ds.SwapDefFormationIndex(p1, p2);
	}

	public GuildBattleEntityStaticInfo GetGuildBattleEntityStaticInfo()
	{
		return m_ds.GetGuildBattleEntityStaticInfo();
	}

	public GuildBattleEntityDynamicInfo GetGuildBattleEntityDynamicInfo()
	{
		return m_ds.GetGuildBattleEntityDynamicInfo();
	}

	public ConfigDataGuildBattleInfo GetGuildBattleConfig()
	{
		return m_ds.GetGuildBattleConfig();
	}

	public void SetScore(int p1)
	{
		m_ds.SetScore(p1);
	}

	public void AddScore(int p1)
	{
		m_ds.AddScore(p1);
	}

	public List<GuildBattleReportInfo> GetAllBattleReports()
	{
		return m_ds.m_battleReports;
	}

	public void SetAttackInstruction(ulong p1, int p2)
	{
		m_ds.SetAttackInstruction(p1, p2);
	}
}
