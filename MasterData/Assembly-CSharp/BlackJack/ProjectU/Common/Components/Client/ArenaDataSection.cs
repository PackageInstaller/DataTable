using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ArenaDataSection : ArenaDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ArenaDataSectionNtf arenaDataSectionNtf = _1 as ArenaDataSectionNtf;
		_0024jcb((ushort)arenaDataSectionNtf.Version, (ushort)arenaDataSectionNtf.Version);
		foreach (ProArenaBattleReportInfo arenaReport in arenaDataSectionNtf.ArenaReports)
		{
			int value = m_report._0024yMb(PBTransformer._0024IVb(arenaReport));
			m_instanceId2CacheIndex.Add(arenaReport.InstanceId, value);
		}
		m_arenaPlayerInfo = PBTransformer._0024BVb(arenaDataSectionNtf.ArenaPlayerData);
		m_curBattleInfo = PBTransformer._0024EVb(arenaDataSectionNtf.CurBattleInfo);
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_instanceId2CacheIndex.Clear();
		m_arenaPlayerInfo = new ArenaPlayerInfo();
		m_curBattleInfo = new ArenaBattleInfo();
		m_report._0024bnb();
	}
}
