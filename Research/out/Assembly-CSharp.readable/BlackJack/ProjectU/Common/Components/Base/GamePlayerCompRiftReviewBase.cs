using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRiftReviewBase : GamePlayerCompBase, IGamePlayerCompRiftReviewBase, IGamePlayerComp, IGamePlayerRiftReviewBase, ICustomizedProviderForBattle
{
	protected IRiftReviewDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompRiftReviewBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "RiftReview";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024mRd();
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024NrB()._0024aQD<GamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024NrB()._0024aQD<GamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024NrB()._0024aQD<GamePlayerCompConditionBase>("Condition");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compCharacterBase = _0024NrB()._0024aQD<GamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		return true;
	}

	public bool _0024pde(int p1, out int p2)
	{
		if (!_0024Pde(p1, out p2))
		{
			return false;
		}
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(p1);
		ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
		if (configDataRiftReviewLevelInfo == null)
		{
			p2 = 3101;
			return false;
		}
		int p3 = configDataRiftReviewLevelInfo.FirstEnergySuccess;
		if (_0024qde(p1))
		{
			p3 = Math.Max(configDataRiftReviewLevelInfo.EnergySuccess, configDataRiftReviewLevelInfo.EnergyFail);
		}
		if (!m_compBasicBase._0024BJD(p3))
		{
			p2 = 2005;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024Pde(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_RiftReview, out p2))
		{
			return false;
		}
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(p1);
		if (configDataRiftReviewSectionInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!m_compOperationalActivityBase._0024MBe(configDataRiftReviewSectionInfo.ActivityId, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (configDataRiftReviewSectionInfo.OpenDay > 0)
		{
			DateTime dateTime = _0024rde(p1);
			if (m_compBasicBase._0024PUd() < dateTime)
			{
				p2 = 6955;
				return false;
			}
		}
		if (_0024qde(p1))
		{
			p2 = 0;
			return true;
		}
		if (configDataRiftReviewSectionInfo.PreSectionId != 0 && !_0024qde(configDataRiftReviewSectionInfo.PreSectionId))
		{
			p2 = 3311;
			return false;
		}
		return m_compConditionBase._0024cQD(configDataRiftReviewSectionInfo.UnlockConditions, out p2);
	}

	public bool _0024qde(int p1)
	{
		return m_dcBase._0024tgE(p1);
	}

	public IEnumerable<int> _0024Qde(RiftChapterDifficult p1, out int p2)
	{
		p2 = 0;
		foreach (KeyValuePair<int, ConfigDataRiftReviewInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewInfo())
		{
			ConfigDataRiftReviewInfo value = item.Value;
			if (m_compOperationalActivityBase._0024MBe(value.ActivityId, out var _, ActivtyOpenLimitFlag.InOperation))
			{
				ConfigDataRiftReviewDifficultyInfo configDataRiftReviewDifficultyInfoByDifficulty = ConfigDataLoader.Instance.GetConfigDataRiftReviewDifficultyInfoByDifficulty(p1);
				if (configDataRiftReviewDifficultyInfoByDifficulty != null)
				{
					p2 = configDataRiftReviewDifficultyInfoByDifficulty.RecommendLevel;
				}
				switch (p1)
				{
				case RiftChapterDifficult.RiftChapterDifficult_Normal:
					return value.SectionIds;
				case RiftChapterDifficult.RiftChapterDifficult_Hard:
					return value.HardSectionIds;
				case RiftChapterDifficult.RiftChapterDifficult_Difficult:
					return value.RealSectionIds;
				}
			}
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public DateTime _0024rde(int p1)
	{
		DateTime result = m_compBasicBase._0024PUd();
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(p1);
		if (configDataRiftReviewSectionInfo == null)
		{
			return result;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(configDataRiftReviewSectionInfo.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			return result;
		}
		return UnnaturalTimeCalculator._0024ANb(iLBOperationalActivityBase._0024Gke()).AddDays(configDataRiftReviewSectionInfo.OpenDay);
	}

	public int _0024Rde(int p1)
	{
		return _0024MFc(p1).Count();
	}

	public int _0024sde(int p1)
	{
		IEnumerable<int> enumerable = _0024MFc(p1);
		int num = 0;
		foreach (int item in enumerable)
		{
			if (m_compBattleBase._0024yKd(item))
			{
				num++;
			}
		}
		return num;
	}

	public IEnumerable<int> _0024Sde(int p1)
	{
		return m_dcBase._0024VgE(p1);
	}

	public void _0024tde(int p1)
	{
		ConfigDataRiftReviewAchievementDialogue configDataRiftReviewAchievementDialogue = ConfigDataLoader.Instance.GetConfigDataRiftReviewAchievementDialogue(p1);
		if (configDataRiftReviewAchievementDialogue != null)
		{
			int infoId = configDataRiftReviewAchievementDialogue.InfoId;
			m_dcBase._0024wgE(infoId, p1);
		}
	}

	public bool _0024Tde(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_RiftReview, out p2))
		{
			return false;
		}
		ConfigDataRiftReviewAchievementDialogue configDataRiftReviewAchievementDialogue = ConfigDataLoader.Instance.GetConfigDataRiftReviewAchievementDialogue(p1);
		if (configDataRiftReviewAchievementDialogue == null)
		{
			p2 = 3101;
			return false;
		}
		int infoId = configDataRiftReviewAchievementDialogue.InfoId;
		ConfigDataRiftReviewInfo configDataRiftReviewInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewInfo(infoId);
		if (configDataRiftReviewInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!m_compOperationalActivityBase._0024MBe(configDataRiftReviewInfo.ActivityId, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (_0024Sde(infoId).Contains(p1))
		{
			p2 = 14750;
			return false;
		}
		if (_0024sde(infoId) < configDataRiftReviewAchievementDialogue.UnlockAchievementCount)
		{
			p2 = 14751;
			return false;
		}
		p2 = 0;
		return true;
	}

	private IEnumerable<int> _0024MFc(int p1)
	{
		ConfigDataRiftReviewInfo configDataRiftReviewInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewInfo(p1);
		if (configDataRiftReviewInfo == null)
		{
			yield break;
		}
		List<int> list = null;
		if (configDataRiftReviewInfo.SectionIds != null && configDataRiftReviewInfo.SectionIds.Count > 0)
		{
			list = configDataRiftReviewInfo.SectionIds;
		}
		else if (configDataRiftReviewInfo.HardSectionIds != null && configDataRiftReviewInfo.HardSectionIds.Count > 0)
		{
			list = configDataRiftReviewInfo.HardSectionIds;
		}
		else if (configDataRiftReviewInfo.RealSectionIds != null && configDataRiftReviewInfo.RealSectionIds.Count > 0)
		{
			list = configDataRiftReviewInfo.RealSectionIds;
		}
		if (list == null || list.Count == 0)
		{
			yield break;
		}
		foreach (int item in list)
		{
			List<int> list2 = _0024pFc(item);
			foreach (int item2 in list2)
			{
				yield return item2;
			}
		}
	}

	public void _0024Ome(int p1)
	{
		ConfigDataRiftReviewInfo configDataRiftReviewInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewInfo(p1);
		if (configDataRiftReviewInfo == null)
		{
			return;
		}
		List<int> list = new List<int>(configDataRiftReviewInfo.SectionIds);
		list.AddRange(configDataRiftReviewInfo.HardSectionIds);
		list.AddRange(configDataRiftReviewInfo.RealSectionIds);
		foreach (int item in list)
		{
			ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(item);
			if (configDataRiftReviewSectionInfo != null)
			{
				ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
				if (configDataRiftReviewLevelInfo != null)
				{
					m_compBattleBase._0024ZKd(configDataRiftReviewLevelInfo.BattleSceneId, p2: true);
				}
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, ConfigDataRiftReviewDifficultyInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewDifficultyInfo())
		{
			foreach (RiftShowReward item3 in item2.Value.MaxReward)
			{
				hashSet.Add(item3.ItemId);
			}
		}
		foreach (int item4 in hashSet)
		{
			int num = (int)m_compBagBase._0024gID(item4);
			if (num > 0)
			{
				m_compBagBase._0024OiD(ItemType.ItemType_Item, item4, num, GameFunctionType.GameFunctionType_GM);
			}
		}
		m_dcBase._0024vgE();
	}

	protected int _0024nFc(int p1)
	{
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(p1);
		if (configDataRiftReviewSectionInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId)?.BattleSceneId ?? 0;
	}

	protected bool _0024NFc(int p1, bool p2, List<int> p3, List<int> p4, List<int> p5, List<BagItem> p6, List<BagItem> p7, List<BagItem> p8, List<RiftReviewSectionInfo> p9, out int p10)
	{
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(p1);
		if (configDataRiftReviewSectionInfo == null)
		{
			p10 = 3101;
			return false;
		}
		ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
		if (configDataRiftReviewLevelInfo == null)
		{
			p10 = 3101;
			return false;
		}
		if (p5 == null)
		{
			p5 = EnumerableEmptyRefs.EmptyListInts;
		}
		if (p2)
		{
			_0024RFc(p1, p5, p6, p9);
			if (p3 != null && p3.Any())
			{
				foreach (int item in p3)
				{
					if (!m_compBattleBase._0024yKd(item) && !_0024rFc(p1, item, p8, p9, out p10))
					{
						return false;
					}
				}
				_0024OFc(configDataRiftReviewSectionInfo, p3, p8, p9);
			}
			if (p4 != null && p4.Any())
			{
				foreach (int item2 in p4)
				{
					if (!m_compBattleBase._0024Ald(item2) && !_0024qFc(p1, item2, p7, p9, out p10))
					{
						return false;
					}
				}
				_0024oFc(configDataRiftReviewSectionInfo, p7, p9);
			}
		}
		else if (configDataRiftReviewLevelInfo.EnergyFail > 0)
		{
			m_compBasicBase._0024DkD(-configDataRiftReviewLevelInfo.EnergyFail, GameFunctionType.GameFunctionType_RiftReview, p3: true, p1.ToString());
		}
		m_compBattleBase._0024rKd();
		p10 = 0;
		return true;
	}

	private void _0024oFc(ConfigDataRiftReviewSectionInfo p1, List<BagItem> p2, List<RiftReviewSectionInfo> p3)
	{
		foreach (int groupSectionId in p1.GroupSectionIds)
		{
			ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(groupSectionId);
			if (configDataRiftReviewSectionInfo == null || configDataRiftReviewSectionInfo.Difficulty > p1.Difficulty)
			{
				continue;
			}
			ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
			if (configDataRiftReviewLevelInfo == null)
			{
				continue;
			}
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftReviewLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo == null)
			{
				continue;
			}
			foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
			{
				if (!m_compBattleBase._0024Ald(battleTreasureBoxId))
				{
					_0024qFc(groupSectionId, battleTreasureBoxId, p2, p3, out var _);
				}
			}
		}
	}

	private void _0024OFc(ConfigDataRiftReviewSectionInfo p1, List<int> p2, List<BagItem> p3, List<RiftReviewSectionInfo> p4)
	{
		List<int> list = new List<int>();
		foreach (int achievementId in p2)
		{
			AchievementInfo achievementInfo = p1.AutoCompleteAchievement.FirstOrDefault((AchievementInfo achievementInfo2) => achievementInfo2.Key == achievementId);
			if (achievementInfo != null)
			{
				if (achievementInfo.P1 > 0)
				{
					list.Add(achievementInfo.P1);
				}
				if (achievementInfo.P2 > 0)
				{
					list.Add(achievementInfo.P2);
				}
			}
		}
		foreach (int item in list)
		{
			if (!m_compBattleBase._0024yKd(item))
			{
				int p5 = _0024PFc(item, p1.GroupSectionIds);
				_0024rFc(p5, item, p3, p4, out var _);
			}
		}
	}

	private List<int> _0024pFc(int p1)
	{
		int num = _0024nFc(p1);
		if (num == 0)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num);
		if (configDataBattleSceneInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return configDataBattleSceneInfo.BattleAchievementIds;
	}

	private int _0024PFc(int p1, List<int> p2)
	{
		foreach (int item in p2)
		{
			if (_0024pFc(item).Contains(p1))
			{
				return item;
			}
		}
		return 0;
	}

	protected bool _0024qFc(int p1, int p2, List<BagItem> p3, List<RiftReviewSectionInfo> p4, out int p5)
	{
		m_compBattleBase._0024bld(p2);
		ConfigDataBattleTreasureBoxInfo configDataBattleTreasureBoxInfo = ConfigDataLoader.Instance.GetConfigDataBattleTreasureBoxInfo(p2);
		List<BagItem> p6 = new List<BagItem>();
		bool flag = _0024pme(configDataBattleTreasureBoxInfo.DropId, p6, out p5, GameFunctionType.GameFunctionType_TreasureBox, p2);
		BagItemHelper._0024wmB(p3, p6);
		if (flag)
		{
			_0024QFc(p1, p6, p4);
		}
		return flag;
	}

	private void _0024QFc(int p1, List<BagItem> p2, List<RiftReviewSectionInfo> p3)
	{
		if (p2 != null && p2.Count > 0)
		{
			ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(p1);
			if (configDataRiftReviewSectionInfo != null && configDataRiftReviewSectionInfo.MaxReward.Count > 0)
			{
				int itemId = configDataRiftReviewSectionInfo.MaxReward.get_Item(0).ItemId;
				int num = 0;
				foreach (BagItem item in p2)
				{
					if (item.m_type == ItemType.ItemType_Item && item.m_itemId == itemId)
					{
						num += item.m_count;
					}
				}
				if (num > 0)
				{
					ItemInfo itemInfo = new ItemInfo
					{
						ItemType = ItemType.ItemType_Item,
						ItemId = itemId,
						Count = num
					};
					m_dcBase._0024TgE(p1, itemInfo);
					if (p3 != null)
					{
						int num2 = p3.FindIndex((RiftReviewSectionInfo riftReviewSectionInfo2) => riftReviewSectionInfo2.m_sectionId == p1);
						RiftReviewSectionInfo riftReviewSectionInfo;
						if (num2 >= 0)
						{
							riftReviewSectionInfo = p3.get_Item(num2);
						}
						else
						{
							riftReviewSectionInfo = new RiftReviewSectionInfo
							{
								m_sectionId = p1
							};
							p3.Add(riftReviewSectionInfo);
						}
						ItemInfo itemInfo2 = riftReviewSectionInfo.m_getRewards.FirstOrDefault((ItemInfo itemInfo3) => itemInfo3.ItemType == itemInfo.ItemType && itemInfo3.ItemId == itemInfo.ItemId);
						if (itemInfo2 != null)
						{
							itemInfo2.Count += itemInfo.Count;
						}
						else
						{
							riftReviewSectionInfo.m_getRewards.Add(new ItemInfo
							{
								ItemType = itemInfo.ItemType,
								ItemId = itemInfo.ItemId,
								Count = itemInfo.Count
							});
						}
					}
				}
			}
		}
		m_dcBase._0024TgE(p1, null);
	}

	protected virtual bool _0024pme(int p1, List<BagItem> p2, out int p3, GameFunctionType p4, int p5)
	{
		p3 = 0;
		return true;
	}

	protected bool _0024rFc(int p1, int p2, List<BagItem> p3, List<RiftReviewSectionInfo> p4, out int p5)
	{
		m_compBattleBase._0024YKd(p2);
		m_operateLog.OutputAchievementOperateLog(AchievementType.AchievementType_RiftReview, p2);
		List<BagItem> p6 = new List<BagItem>();
		ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(p2);
		if (!_0024pme(configDataBattleAchievementInfo.Reward, p6, out p5, GameFunctionType.GameFunctionType_BattleAchievement, p2))
		{
			return false;
		}
		BagItemHelper._0024wmB(p3, p6);
		_0024QFc(p1, p6, p4);
		Dictionary<string, string> p7 = new Dictionary<string, string> { 
		{
			"achievementid",
			p2.ToString()
		} };
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_CompleteRiftReviewAchievement, p7);
		return true;
	}

	protected void _0024RFc(int p1, List<int> p2, List<BagItem> p3, List<RiftReviewSectionInfo> p4)
	{
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(p1);
		ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
		bool flag = !_0024qde(p1);
		int num = (flag ? configDataRiftReviewLevelInfo.FirstPlayerExpReward : configDataRiftReviewLevelInfo.PlayerExpReward);
		if (num > 0)
		{
			m_compBasicBase._0024dkD(num, GameFunctionType.GameFunctionType_RiftReview, p1.ToString());
		}
		if (p2 != null && p2.Count > 0)
		{
			int num2 = (flag ? configDataRiftReviewLevelInfo.FirstCharacterExpReward : configDataRiftReviewLevelInfo.CharacterExpReward);
			if (num2 > 0)
			{
				foreach (int item in p2)
				{
					m_compCharacterBase._0024unD(item, num2, GameFunctionType.GameFunctionType_RiftReview);
				}
			}
		}
		int num3 = (flag ? configDataRiftReviewLevelInfo.FirstEnergySuccess : configDataRiftReviewLevelInfo.EnergySuccess);
		if (num3 > 0)
		{
			m_compBasicBase._0024DkD(-num3, GameFunctionType.GameFunctionType_RiftReview, p3: true, p1.ToString());
		}
		if (flag && _0024pme(configDataRiftReviewLevelInfo.FirstRewardDropId, p3, out var _, GameFunctionType.GameFunctionType_RiftReview, p1))
		{
			_0024QFc(p1, p3, p4);
		}
		_0024sFc(configDataRiftReviewSectionInfo, p3, p4);
	}

	private void _0024sFc(ConfigDataRiftReviewSectionInfo p1, List<BagItem> p2, List<RiftReviewSectionInfo> p3)
	{
		foreach (int groupSectionId in p1.GroupSectionIds)
		{
			ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(groupSectionId);
			if (configDataRiftReviewSectionInfo != null && configDataRiftReviewSectionInfo.Difficulty <= p1.Difficulty && !_0024qde(groupSectionId))
			{
				List<BagItem> p4 = new List<BagItem>();
				ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
				bool flag = _0024pme(configDataRiftReviewLevelInfo.FirstRewardDropId, p4, out var _, GameFunctionType.GameFunctionType_RiftReview, groupSectionId);
				BagItemHelper._0024wmB(p2, p4);
				if (flag)
				{
					_0024QFc(groupSectionId, p2, p3);
				}
			}
		}
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		return new List<BattleType> { BattleType.BattleType_RiftReview };
	}

	public bool _0024sld(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Sld(BattleType p1)
	{
		return null;
	}

	public BattleBase _0024tld(BattleType p1, IPropertiesCalculaterPool p2 = null)
	{
		return new Battle4SinglePlayer(p2);
	}

	public void _0024Tld(BattleType p1)
	{
	}

	public void _0024uld(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	public BattleCamp _0024Uld(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024vld(BattleType p1)
	{
		return false;
	}

	public bool _0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		p3 = 0;
		return true;
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	public void _0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	public void _0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		int[] array = m_compBattleBase._0024lKd();
		if (array.Length < 2)
		{
			_0024PrB("BattleType_RiftReview param count invalid");
		}
		else
		{
			p3 = array[1];
		}
	}

	public void _0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	public void _0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	public IEnumerable<int> _0024yld(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
