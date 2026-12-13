using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildGuildBattleDataContainer : GuildGuildBattleDataContainerBase, IGuildGuildBattleDataContainer, IGuildGuildBattleDataContainerBase
{
	private GuildGuildBattleDataSection m_ds;

	public override void Init(GuildGuildBattleDataSectionBase _1)
	{
		base.Init(_1);
		m_ds = _1 as GuildGuildBattleDataSection;
	}

	public void SetIsApply(bool _1)
	{
		m_ds.SetIsApply(_1);
	}

	public void SetIsAutoApply(bool _1, bool _1)
	{
		m_ds.SetIsAutoApply(_1, _1);
	}

	public void SetSingleDefFormation(GuildBattleDefFormationSimpleInfo _1)
	{
		m_ds.SetSingleDefFormation(_1);
	}

	public void SetDefFormation(List<GuildBattleDefFormationSimpleInfo> _1)
	{
		m_ds.SetDefFormation(_1);
	}

	public void SetGroupMemberDefFormation(ulong _1, GuildBattleAttackIndexInfo _1, List<GuildBattleDefFormationSimpleInfo> _1)
	{
		m_ds.SetGroupMemberDefFormation(_1, _1, _1);
	}

	public void ResetDefFormation(int _1)
	{
		m_ds.ResetDefFormation(_1);
	}

	public void SwapDefFormationIndex(int _1, int _1)
	{
		m_ds.SwapDefFormationIndex(_1, _1);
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

	public void SetScore(int _1)
	{
		m_ds.SetScore(_1);
	}

	public void AddScore(int _1)
	{
		m_ds.AddScore(_1);
	}

	public List<GuildBattleReportInfo> GetAllBattleReports()
	{
		return m_ds.m_battleReports;
	}

	public void SetAttackInstruction(ulong _1, int _1)
	{
		m_ds.SetAttackInstruction(_1, _1);
	}
}
