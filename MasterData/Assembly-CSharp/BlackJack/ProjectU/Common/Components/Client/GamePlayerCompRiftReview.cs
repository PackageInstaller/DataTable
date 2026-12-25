using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompRiftReview : GamePlayerCompRiftReviewBase, IGamePlayerCompRiftReview, IGamePlayerCompRiftReviewBase, IGamePlayerComp, IGamePlayerRiftReviewBase, IGamePlayerRiftReview
{
	private IRiftReviewDataContainer _0024Bfb;

	private IGamePlayerCompBattle _0024cfb;

	public GamePlayerCompRiftReview(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Bfb = _0024NrB()._0024mRd() as IRiftReviewDataContainer;
		_0024cfb = m_compBattleBase as GamePlayerCompBattle;
		return true;
	}

	public void _0024UAD(int p1)
	{
		int num = _0024nFc(p1);
		m_compBattleBase._0024LKd(BattleType.BattleType_RiftReview, p1, num);
	}

	public void _0024vAD(int p1, bool p2, List<int> p3, List<int> p4, BattleRecord p5, List<RiftReviewSectionInfo> p6)
	{
		BattleResultStatInfo battleResultStatInfo = _0024cfb._0024QUd();
		int p7 = 0;
		if (p2)
		{
			string key = m_compBasicBase._0024qkD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out var value))
			{
				_0024PrB("OnRiftReviewBattleSectionFinished, no charIds for SectionId={0}", p1);
			}
			_0024NFc(p1, p2: true, p3, p4, value, null, null, null, null, out p7);
			_0024TJB(p6);
		}
		else
		{
			_0024NFc(p1, p2: false, null, null, null, null, null, null, null, out p7);
		}
		if (p2)
		{
			_0024cfb._0024Eld(BattleType.BattleType_RiftReview, p5, battleResultStatInfo._0024Sfb());
		}
	}

	private void _0024TJB(List<RiftReviewSectionInfo> p1)
	{
		foreach (RiftReviewSectionInfo item in p1)
		{
			foreach (ItemInfo getReward in item.m_getRewards)
			{
				m_dcBase._0024TgE(item.m_sectionId, getReward);
			}
		}
	}

	public void _0024VAD(RiftChapterDifficult p1, out ItemInfo p2, out int p3, out int p4)
	{
		p2 = null;
		p3 = 0;
		p4 = 0;
		foreach (KeyValuePair<int, ConfigDataRiftReviewInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewInfo())
		{
			ConfigDataRiftReviewInfo value = item.Value;
			if (m_compOperationalActivityBase._0024MBe(value.ActivityId, out var _, ActivtyOpenLimitFlag.InOperation))
			{
				if ((int)p1 < value.ShowReward.Count)
				{
					RiftShowReward riftShowReward = value.ShowReward.get_Item((int)p1);
					p2 = new ItemInfo
					{
						ItemType = ItemType.ItemType_Item,
						ItemId = riftShowReward.ItemId,
						Count = 0
					};
					p3 = (int)m_compBagBase._0024gID(p2.ItemId);
					p4 = riftShowReward.MaxCount;
					break;
				}
			}
		}
	}

	public void _0024wAD(int p1, out ItemInfo p2, out int p3, out int p4)
	{
		p2 = null;
		p3 = 0;
		p4 = 0;
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(p1);
		if (configDataRiftReviewSectionInfo != null && configDataRiftReviewSectionInfo.MaxReward != null && configDataRiftReviewSectionInfo.MaxReward.Any())
		{
			p2 = new ItemInfo
			{
				ItemType = ItemType.ItemType_Item,
				ItemId = configDataRiftReviewSectionInfo.MaxReward.get_Item(0).ItemId,
				Count = 0
			};
			p3 = m_dcBase._0024UgE(p1, p2.ItemId);
			p4 = configDataRiftReviewSectionInfo.MaxReward.get_Item(0).MaxCount;
		}
	}

	public void _0024WAD(int p1)
	{
		_0024tde(p1);
		m_compBattleBase._0024rKd();
	}

	public bool _0024xAD(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		ConfigDataRiftReviewAchievementDialogue configDataRiftReviewAchievementDialogue = ConfigDataLoader.Instance.GetConfigDataRiftReviewAchievementDialogue(p1);
		if (configDataRiftReviewAchievementDialogue == null)
		{
			return false;
		}
		p2 = configDataRiftReviewAchievementDialogue.StartDialogId;
		p3 = configDataRiftReviewAchievementDialogue.BattleSceneId;
		if (p3 > 0)
		{
			m_compBattleBase._0024LKd(BattleType.BattleType_RiftReview, 0, p3);
			int p4 = m_compBasicBase._0024YJD().Next();
			m_compBattleBase._0024MKd(p4);
		}
		return true;
	}
}
