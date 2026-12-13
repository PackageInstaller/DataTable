using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RiftReviewDataContainerBase : IRiftReviewDataContainerBase
{
	private RiftReviewDataSectionBase _0024fSb;

	public virtual void _0024wED(RiftReviewDataSectionBase _1)
	{
		_0024fSb = _1;
	}

	public bool _0024CfE(int _1)
	{
		return _0024fSb.m_sectionInfos.FindIndex((RiftReviewSectionInfo riftReviewSectionInfo) => riftReviewSectionInfo.m_sectionId == _1) >= 0;
	}

	public void _0024dfE(int _1, ItemInfo _1)
	{
		int num = _0024fSb.m_sectionInfos.FindIndex((RiftReviewSectionInfo riftReviewSectionInfo2) => riftReviewSectionInfo2.m_sectionId == _1);
		RiftReviewSectionInfo riftReviewSectionInfo;
		if (num >= 0)
		{
			riftReviewSectionInfo = _0024fSb.m_sectionInfos.get_Item(num);
		}
		else
		{
			riftReviewSectionInfo = new RiftReviewSectionInfo
			{
				m_sectionId = _1
			};
			_0024fSb.m_sectionInfos.Add(riftReviewSectionInfo);
		}
		if (_1 != null)
		{
			ItemInfo itemInfo = riftReviewSectionInfo.m_getRewards.FirstOrDefault((ItemInfo itemInfo2) => itemInfo2.ItemType == _1.ItemType && itemInfo2.ItemId == _1.ItemId);
			if (itemInfo != null)
			{
				itemInfo.Count += _1.Count;
			}
			else
			{
				riftReviewSectionInfo.m_getRewards.Add(new ItemInfo
				{
					ItemType = _1.ItemType,
					ItemId = _1.ItemId,
					Count = _1.Count
				});
			}
		}
		_0024fSb._0024uGd();
	}

	public IEnumerable<int> _0024DfE()
	{
		foreach (RiftReviewSectionInfo sectionInfo in _0024fSb.m_sectionInfos)
		{
			yield return sectionInfo.m_sectionId;
		}
	}

	public int _0024efE(int _1, int _1)
	{
		RiftReviewSectionInfo riftReviewSectionInfo = _0024fSb.m_sectionInfos.FirstOrDefault((RiftReviewSectionInfo riftReviewSectionInfo2) => riftReviewSectionInfo2.m_sectionId == _1);
		if (riftReviewSectionInfo != null)
		{
			ItemInfo itemInfo = riftReviewSectionInfo.m_getRewards.FirstOrDefault((ItemInfo itemInfo2) => itemInfo2.ItemId == _1);
			if (itemInfo != null)
			{
				return itemInfo.Count;
			}
		}
		return 0;
	}

	public void _0024EfE()
	{
		_0024fSb.m_sectionInfos.Clear();
		_0024fSb.m_achievementDialogInfos.Clear();
		_0024fSb._0024uGd();
	}

	public IEnumerable<int> _0024ffE(int _1)
	{
		RiftReviewAchievementDialogueInfo riftReviewAchievementDialogueInfo = _0024fSb.m_achievementDialogInfos.FirstOrDefault((RiftReviewAchievementDialogueInfo riftReviewAchievementDialogueInfo2) => riftReviewAchievementDialogueInfo2.m_riftReviewInfoId == _1);
		if (riftReviewAchievementDialogueInfo != null)
		{
			return riftReviewAchievementDialogueInfo.m_achievementDialogueIds;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024FfE(int _1, int _1)
	{
		RiftReviewAchievementDialogueInfo riftReviewAchievementDialogueInfo = _0024fSb.m_achievementDialogInfos.FirstOrDefault((RiftReviewAchievementDialogueInfo riftReviewAchievementDialogueInfo2) => riftReviewAchievementDialogueInfo2.m_riftReviewInfoId == _1);
		if (riftReviewAchievementDialogueInfo == null)
		{
			riftReviewAchievementDialogueInfo = new RiftReviewAchievementDialogueInfo
			{
				m_riftReviewInfoId = _1
			};
			_0024fSb.m_achievementDialogInfos.Add(riftReviewAchievementDialogueInfo);
		}
		if (!riftReviewAchievementDialogueInfo.m_achievementDialogueIds.Contains(_1))
		{
			riftReviewAchievementDialogueInfo.m_achievementDialogueIds.Add(_1);
			_0024fSb._0024uGd();
		}
	}
}
