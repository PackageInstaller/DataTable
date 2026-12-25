using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class JiuruCompanionDataSection : JiuruCompanionDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		JiuruCompanionDataSectionNtf jiuruCompanionDataSectionNtf = p1 as JiuruCompanionDataSectionNtf;
		_0024PCb((ushort)jiuruCompanionDataSectionNtf.Version, (ushort)jiuruCompanionDataSectionNtf.Version);
		m_lastDifficultyLevel = jiuruCompanionDataSectionNtf.LastDifficultyLevel;
		foreach (int finishedGrade in jiuruCompanionDataSectionNtf.FinishedGrades)
		{
			m_finishedGrades.Add(finishedGrade);
		}
		foreach (ProJiuruCompanionEnterInfo usedEnterInfo in jiuruCompanionDataSectionNtf.UsedEnterInfos)
		{
			JiuruCompanionEnterInfo jiuruCompanionEnterInfo = PBTransformer._0024LcB(usedEnterInfo);
			m_usedEnterInfos.Add(jiuruCompanionEnterInfo.EnterType, jiuruCompanionEnterInfo);
		}
		foreach (int rewardedDifficulty in jiuruCompanionDataSectionNtf.RewardedDifficulties)
		{
			m_rewardedDifficulties.Add(rewardedDifficulty);
		}
		foreach (ProJiuruCompanionEnterInfo passedEnterInfo in jiuruCompanionDataSectionNtf.PassedEnterInfos)
		{
			JiuruCompanionEnterInfo jiuruCompanionEnterInfo2 = PBTransformer._0024LcB(passedEnterInfo);
			m_passedEnterInfos.Add(jiuruCompanionEnterInfo2.EnterType, jiuruCompanionEnterInfo2);
		}
	}
}
