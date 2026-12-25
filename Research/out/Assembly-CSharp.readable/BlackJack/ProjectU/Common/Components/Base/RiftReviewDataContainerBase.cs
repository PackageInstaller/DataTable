using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RiftReviewDataContainerBase : IRiftReviewDataContainerBase
{
	private RiftReviewDataSectionBase _0024Btb;

	public virtual void _0024yFD(RiftReviewDataSectionBase p1)
	{
		_0024Btb = p1;
	}

	public bool _0024tgE(int p1)
	{
		return _0024Btb.m_sectionInfos.FindIndex((RiftReviewSectionInfo riftReviewSectionInfo) => riftReviewSectionInfo.m_sectionId == p1) >= 0;
	}

	public void _0024TgE(int p1, ItemInfo p2)
	{
		int num = _0024Btb.m_sectionInfos.FindIndex((RiftReviewSectionInfo riftReviewSectionInfo2) => riftReviewSectionInfo2.m_sectionId == p1);
		RiftReviewSectionInfo riftReviewSectionInfo;
		if (num >= 0)
		{
			riftReviewSectionInfo = _0024Btb.m_sectionInfos.get_Item(num);
		}
		else
		{
			riftReviewSectionInfo = new RiftReviewSectionInfo
			{
				m_sectionId = p1
			};
			_0024Btb.m_sectionInfos.Add(riftReviewSectionInfo);
		}
		if (p2 != null)
		{
			ItemInfo itemInfo = riftReviewSectionInfo.m_getRewards.FirstOrDefault((ItemInfo itemInfo2) => itemInfo2.ItemType == p2.ItemType && itemInfo2.ItemId == p2.ItemId);
			if (itemInfo != null)
			{
				itemInfo.Count += p2.Count;
			}
			else
			{
				riftReviewSectionInfo.m_getRewards.Add(new ItemInfo
				{
					ItemType = p2.ItemType,
					ItemId = p2.ItemId,
					Count = p2.Count
				});
			}
		}
		_0024Btb._0024wHd();
	}

	public IEnumerable<int> _0024ugE()
	{
		foreach (RiftReviewSectionInfo sectionInfo in _0024Btb.m_sectionInfos)
		{
			yield return sectionInfo.m_sectionId;
		}
	}

	public int _0024UgE(int p1, int p2)
	{
		RiftReviewSectionInfo riftReviewSectionInfo = _0024Btb.m_sectionInfos.FirstOrDefault((RiftReviewSectionInfo riftReviewSectionInfo2) => riftReviewSectionInfo2.m_sectionId == p1);
		if (riftReviewSectionInfo != null)
		{
			ItemInfo itemInfo = riftReviewSectionInfo.m_getRewards.FirstOrDefault((ItemInfo itemInfo2) => itemInfo2.ItemId == p2);
			if (itemInfo != null)
			{
				return itemInfo.Count;
			}
		}
		return 0;
	}

	public void _0024vgE()
	{
		_0024Btb.m_sectionInfos.Clear();
		_0024Btb.m_achievementDialogInfos.Clear();
		_0024Btb._0024wHd();
	}

	public IEnumerable<int> _0024VgE(int p1)
	{
		RiftReviewAchievementDialogueInfo riftReviewAchievementDialogueInfo = _0024Btb.m_achievementDialogInfos.FirstOrDefault((RiftReviewAchievementDialogueInfo riftReviewAchievementDialogueInfo2) => riftReviewAchievementDialogueInfo2.m_riftReviewInfoId == p1);
		if (riftReviewAchievementDialogueInfo != null)
		{
			return riftReviewAchievementDialogueInfo.m_achievementDialogueIds;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024wgE(int p1, int p2)
	{
		RiftReviewAchievementDialogueInfo riftReviewAchievementDialogueInfo = _0024Btb.m_achievementDialogInfos.FirstOrDefault((RiftReviewAchievementDialogueInfo riftReviewAchievementDialogueInfo2) => riftReviewAchievementDialogueInfo2.m_riftReviewInfoId == p1);
		if (riftReviewAchievementDialogueInfo == null)
		{
			riftReviewAchievementDialogueInfo = new RiftReviewAchievementDialogueInfo
			{
				m_riftReviewInfoId = p1
			};
			_0024Btb.m_achievementDialogInfos.Add(riftReviewAchievementDialogueInfo);
		}
		if (!riftReviewAchievementDialogueInfo.m_achievementDialogueIds.Contains(p2))
		{
			riftReviewAchievementDialogueInfo.m_achievementDialogueIds.Add(p2);
			_0024Btb._0024wHd();
		}
	}
}
