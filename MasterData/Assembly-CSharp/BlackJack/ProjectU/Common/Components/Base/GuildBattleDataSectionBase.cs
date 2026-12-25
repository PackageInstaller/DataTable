using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GuildBattleDataSectionBase : DataSection
{
	protected GuildBattleSetDefFormationInfo m_lastSetDefFormation;

	public GuildBattleAttackBattleInfo m_curAttackBattleInfo;

	public GuildBattlePVEBattleInfo m_curPVEBattleInfo;

	public int m_sweepStorageCount;

	public Dictionary<int, HashSet<int>> m_finishPveLevelInfos = new Dictionary<int, HashSet<int>>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_GuildBattle;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_finishPveLevelInfos.Clear();
	}

	public void _0024Owc(GuildBattleAttackBattleInfo p1)
	{
		m_curAttackBattleInfo = p1;
		_0024wHd();
	}

	public GuildBattleAttackBattleInfo _0024pwc()
	{
		return m_curAttackBattleInfo;
	}

	public void _0024Pwc()
	{
		m_curAttackBattleInfo = null;
		_0024wHd();
	}

	public void _0024qwc(GuildBattlePVEBattleInfo p1)
	{
		m_curPVEBattleInfo = p1;
		_0024wHd();
	}

	public GuildBattlePVEBattleInfo _0024Qwc()
	{
		return m_curPVEBattleInfo;
	}

	public void _0024rwc()
	{
		m_curPVEBattleInfo = null;
		_0024wHd();
	}

	public void _0024Rwc(GuildBattleSetDefFormationInfo p1)
	{
		m_lastSetDefFormation = p1;
		_0024wHd();
	}

	public GuildBattleSetDefFormationInfo _0024swc()
	{
		return m_lastSetDefFormation;
	}
}
