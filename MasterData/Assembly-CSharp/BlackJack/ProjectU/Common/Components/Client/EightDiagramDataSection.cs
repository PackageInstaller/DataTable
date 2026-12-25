using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class EightDiagramDataSection : EightDiagramDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		EightDiagramDataSectionNtf eightDiagramDataSectionNtf = p1 as EightDiagramDataSectionNtf;
		_0024PCb((ushort)eightDiagramDataSectionNtf.Version, (ushort)eightDiagramDataSectionNtf.Version);
		foreach (ProEightDiagramFightRecord fightRecord in eightDiagramDataSectionNtf.FightRecords)
		{
			EightDiagramFightRecord eightDiagramFightRecord = PBTransformer._0024rZb(fightRecord);
			if (!m_fightRecords.ContainsKey(eightDiagramFightRecord.LevelId))
			{
				m_fightRecords.Add(eightDiagramFightRecord.LevelId, eightDiagramFightRecord);
			}
		}
		foreach (ProEightDiagramRewardInfo rewardInfo in eightDiagramDataSectionNtf.RewardInfos)
		{
			EightDiagramRewardInfo eightDiagramRewardInfo = PBTransformer._0024sZb(rewardInfo);
			if (!m_rewardInfos.ContainsKey(eightDiagramRewardInfo.LevelId))
			{
				m_rewardInfos.Add(eightDiagramRewardInfo.LevelId, eightDiagramRewardInfo);
			}
		}
	}
}
