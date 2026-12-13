using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompRiftReview : GamePlayerCompRiftReviewBase, IGamePlayerCompRiftReview, IGamePlayerCompRiftReviewBase, IGamePlayerComp, IGamePlayerRiftReviewBase, IGamePlayerRiftReview
{
	private IRiftReviewDataContainer _0024eEb;

	private IGamePlayerCompBattle _0024EEb;

	public GamePlayerCompRiftReview(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024eEb = _0024fQB()._0024kQd() as IRiftReviewDataContainer;
		_0024EEb = m_compBattleBase as GamePlayerCompBattle;
		return true;
	}

	public void _0024SZd(int _1)
	{
		int num = _0024zEc(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_RiftReview, _1, num);
	}

	public void _0024tZd(int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, List<RiftReviewSectionInfo> _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024EEb._0024OTd();
		int _2 = 0;
		if (_1)
		{
			string key = m_compBasicBase._0024ojD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out var value))
			{
				_0024hQB("OnRiftReviewBattleSectionFinished, no charIds for SectionId={0}", _1);
			}
			_0024ZEc(_1, _1: true, _1, _1, value, null, null, null, null, out _2);
			_0024ljB(_1);
		}
		else
		{
			_0024ZEc(_1, _1: false, null, null, null, null, null, null, null, out _2);
		}
		if (_1)
		{
			_0024EEb._0024Ckd(BattleType.BattleType_RiftReview, _1, battleResultStatInfo._0024MEb());
		}
	}

	private void _0024ljB(List<RiftReviewSectionInfo> _1)
	{
		foreach (RiftReviewSectionInfo item in _1)
		{
			foreach (ItemInfo getReward in item.m_getRewards)
			{
				m_dcBase._0024dfE(item.m_sectionId, getReward);
			}
		}
	}

	public void _0024TZd(RiftChapterDifficult _1, out ItemInfo _1, out int _1, out int _1)
	{
		_1 = null;
		_1 = 0;
		_1 = 0;
		foreach (KeyValuePair<int, ConfigDataRiftReviewInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewInfo())
		{
			ConfigDataRiftReviewInfo value = item.Value;
			if (m_compOperationalActivityBase._0024KAe(value.ActivityId, out var _, ActivtyOpenLimitFlag.InOperation))
			{
				if ((int)_1 < value.ShowReward.Count)
				{
					RiftShowReward riftShowReward = value.ShowReward.get_Item((int)_1);
					_1 = new ItemInfo
					{
						ItemType = ItemType.ItemType_Item,
						ItemId = riftShowReward.ItemId,
						Count = 0
					};
					_1 = (int)m_compBagBase._0024eHD(_1.ItemId);
					_1 = riftShowReward.MaxCount;
					break;
				}
			}
		}
	}

	public void _0024uZd(int _1, out ItemInfo _1, out int _1, out int _1)
	{
		_1 = null;
		_1 = 0;
		_1 = 0;
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		if (configDataRiftReviewSectionInfo != null && configDataRiftReviewSectionInfo.MaxReward != null && configDataRiftReviewSectionInfo.MaxReward.Any())
		{
			_1 = new ItemInfo
			{
				ItemType = ItemType.ItemType_Item,
				ItemId = configDataRiftReviewSectionInfo.MaxReward.get_Item(0).ItemId,
				Count = 0
			};
			_1 = m_dcBase._0024efE(_1, _1.ItemId);
			_1 = configDataRiftReviewSectionInfo.MaxReward.get_Item(0).MaxCount;
		}
	}

	public void _0024UZd(int _1)
	{
		_0024rce(_1);
		m_compBattleBase._0024pJd();
	}

	public bool _0024vZd(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		ConfigDataRiftReviewAchievementDialogue configDataRiftReviewAchievementDialogue = ConfigDataLoader.Instance.GetConfigDataRiftReviewAchievementDialogue(_1);
		if (configDataRiftReviewAchievementDialogue == null)
		{
			return false;
		}
		_1 = configDataRiftReviewAchievementDialogue.StartDialogId;
		_1 = configDataRiftReviewAchievementDialogue.BattleSceneId;
		if (_1 > 0)
		{
			m_compBattleBase._0024JJd(BattleType.BattleType_RiftReview, 0, _1);
			int num = m_compBasicBase._0024WID().Next();
			m_compBattleBase._0024KJd(num);
		}
		return true;
	}
}
