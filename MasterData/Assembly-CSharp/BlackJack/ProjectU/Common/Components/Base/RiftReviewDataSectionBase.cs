using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class RiftReviewDataSectionBase : DataSection
{
	public List<RiftReviewSectionInfo> m_sectionInfos = new List<RiftReviewSectionInfo>();

	public List<RiftReviewAchievementDialogueInfo> m_achievementDialogInfos = new List<RiftReviewAchievementDialogueInfo>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_RiftReview;
	}
}
