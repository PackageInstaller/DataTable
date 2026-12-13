using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Client;

public class RiftDataSection : RiftDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		RiftInfoDataSectionNtf riftInfoDataSectionNtf = _1 as RiftInfoDataSectionNtf;
		_0024Kcb((ushort)riftInfoDataSectionNtf.Version, (ushort)riftInfoDataSectionNtf.Version);
		m_completedSections.AddRange(riftInfoDataSectionNtf.CompletedSections);
		foreach (ProRiftSectionLevelInfo levelInfo in riftInfoDataSectionNtf.LevelInfos)
		{
			RiftBattleLevelInfo riftBattleLevelInfo = PBTransformer._0024OcB(levelInfo);
			int value = m_battleLevelCache._0024Bnb(riftBattleLevelInfo);
			m_battleLevelId2Index.Add(riftBattleLevelInfo.m_sectionId, value);
		}
		foreach (ProRiftChapterInfo chapterInfo in riftInfoDataSectionNtf.ChapterInfos)
		{
			m_chapterInfos.Add(PBTransformer._0024NcB(chapterInfo));
		}
		m_totalAchievementCount = riftInfoDataSectionNtf.TotalAchievementCount;
		m_totalStarCount = riftInfoDataSectionNtf.TotalStarCount;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_completedSections.Clear();
		m_battleLevelId2Index.Clear();
		m_chapterInfos.Clear();
	}
}
