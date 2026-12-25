using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class BattleInfoDataSection : BattleInfoDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		BattleInfoDataSectionNtf battleInfoDataSectionNtf = p1 as BattleInfoDataSectionNtf;
		_0024QCb((ushort)battleInfoDataSectionNtf.Version);
		m_battleInfo.m_battleProcessInfo = PBTransformer._0024Fxb(battleInfoDataSectionNtf.BattleProcessInfo);
		m_battleInfo.m_completedAchievementIds.AddRange(battleInfoDataSectionNtf.CompletedAchievementIds);
		m_battleInfo.m_gainedTreasureBoxIds.AddRange(battleInfoDataSectionNtf.GainedTreasureBoxIds);
		foreach (ProBattleFormationArchiveInfo item in battleInfoDataSectionNtf.FormationArchiveInfo)
		{
			BattleFormationArchiveInfo battleFormationArchiveInfo = PBTransformer._0024Hxb(item);
			m_battleInfo.m_archType2Info.Add(battleFormationArchiveInfo.m_archiveType, battleFormationArchiveInfo);
		}
		m_battleInfo.GameSessionId = battleInfoDataSectionNtf.GameSessionId;
	}
}
