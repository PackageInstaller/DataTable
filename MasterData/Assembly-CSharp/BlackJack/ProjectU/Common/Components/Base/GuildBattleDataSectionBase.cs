using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GuildBattleDataSectionBase : DataSection
{
	protected GuildBattleSetDefFormationInfo m_lastSetDefFormation;

	public GuildBattleAttackBattleInfo m_curAttackBattleInfo;

	public GuildBattlePVEBattleInfo m_curPVEBattleInfo;

	public int m_sweepStorageCount;

	public Dictionary<int, HashSet<int>> m_finishPveLevelInfos = new Dictionary<int, HashSet<int>>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_GuildBattle;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_finishPveLevelInfos.Clear();
	}

	public void _0024Tvc(GuildBattleAttackBattleInfo _1)
	{
		m_curAttackBattleInfo = _1;
		_0024uGd();
	}

	public GuildBattleAttackBattleInfo _0024uvc()
	{
		return m_curAttackBattleInfo;
	}

	public void _0024Uvc()
	{
		m_curAttackBattleInfo = null;
		_0024uGd();
	}

	public void _0024vvc(GuildBattlePVEBattleInfo _1)
	{
		m_curPVEBattleInfo = _1;
		_0024uGd();
	}

	public GuildBattlePVEBattleInfo _0024Vvc()
	{
		return m_curPVEBattleInfo;
	}

	public void _0024wvc()
	{
		m_curPVEBattleInfo = null;
		_0024uGd();
	}

	public void _0024Wvc(GuildBattleSetDefFormationInfo _1)
	{
		m_lastSetDefFormation = _1;
		_0024uGd();
	}

	public GuildBattleSetDefFormationInfo _0024xvc()
	{
		return m_lastSetDefFormation;
	}
}
