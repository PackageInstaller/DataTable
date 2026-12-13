using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RiftReviewDataSection : RiftReviewDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		RiftReviewDataSectionNtf riftReviewDataSectionNtf = _1 as RiftReviewDataSectionNtf;
		_0024Kcb((ushort)riftReviewDataSectionNtf.Version, (ushort)riftReviewDataSectionNtf.Version);
		m_sectionInfos.AddRange(PBTransformer._0024JDB(riftReviewDataSectionNtf.SectionInfos));
		m_achievementDialogInfos.AddRange(PBTransformer._0024LDB(riftReviewDataSectionNtf.AchievementDialogInfos));
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_sectionInfos.Clear();
		m_achievementDialogInfos.Clear();
	}
}
