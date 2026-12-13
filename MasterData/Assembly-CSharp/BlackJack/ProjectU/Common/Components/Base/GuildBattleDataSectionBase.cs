using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GuildBattleDataSectionBase : DataSection
{
	protected GuildBattleSetDefFormationInfo m_lastSetDefFormation;

	public GuildBattleAttackBattleInfo m_curAttackBattleInfo;

	public GuildBattlePVEBattleInfo m_curPVEBattleInfo;

	public int m_sweepStorageCount;

	public Dictionary<int, HashSet<int>> m_finishPveLevelInfos = new Dictionary<int, HashSet<int>>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_GuildBattle;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_finishPveLevelInfos.Clear();
	}

	public void _0024YQc(GuildBattleAttackBattleInfo _1)
	{
		m_curAttackBattleInfo = _1;
		_0024scd();
	}

	public GuildBattleAttackBattleInfo _0024zQc()
	{
		return m_curAttackBattleInfo;
	}

	public void _0024ZQc()
	{
		m_curAttackBattleInfo = null;
		_0024scd();
	}

	public void _0024arc(GuildBattlePVEBattleInfo _1)
	{
		m_curPVEBattleInfo = _1;
		_0024scd();
	}

	public GuildBattlePVEBattleInfo _0024Arc()
	{
		return m_curPVEBattleInfo;
	}

	public void _0024brc()
	{
		m_curPVEBattleInfo = null;
		_0024scd();
	}

	public void _0024Brc(GuildBattleSetDefFormationInfo _1)
	{
		m_lastSetDefFormation = _1;
		_0024scd();
	}

	public GuildBattleSetDefFormationInfo _0024crc()
	{
		return m_lastSetDefFormation;
	}
}
