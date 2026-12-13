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

	protected GamePlayerCompRiftReviewBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_dcBase = _0024kPB()._0024hmd();
		m_compBasicBase = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024kPB()._0024ikD<GamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024kPB()._0024ikD<GamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024kPB()._0024ikD<GamePlayerCompConditionBase>("Condition");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compCharacterBase = _0024kPB()._0024ikD<GamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		return true;
	}

	public bool _0024VWD(int _1, out int _1)
	{
		if (!_0024wWD(_1, out _1))
		{
			return false;
		}
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
		if (configDataRiftReviewLevelInfo == null)
		{
			_1 = 3101;
			return false;
		}
		int num = configDataRiftReviewLevelInfo.FirstEnergySuccess;
		if (_0024WWD(_1))
		{
			num = Math.Max(configDataRiftReviewLevelInfo.EnergySuccess, configDataRiftReviewLevelInfo.EnergyFail);
		}
		if (!m_compBasicBase._0024bDD(num))
		{
			_1 = 2005;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024wWD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_RiftReview, out _1))
		{
			return false;
		}
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		if (configDataRiftReviewSectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!m_compOperationalActivityBase._0024tvD(configDataRiftReviewSectionInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (configDataRiftReviewSectionInfo.OpenDay > 0)
		{
			DateTime dateTime = _0024XWD(_1);
			if (m_compBasicBase._0024Jpd() < dateTime)
			{
				_1 = 6955;
				return false;
			}
		}
		if (_0024WWD(_1))
		{
			_1 = 0;
			return true;
		}
		if (configDataRiftReviewSectionInfo.PreSectionId != 0 && !_0024WWD(configDataRiftReviewSectionInfo.PreSectionId))
		{
			_1 = 3311;
			return false;
		}
		return m_compConditionBase._0024kkD(configDataRiftReviewSectionInfo.UnlockConditions, out _1);
	}

	public bool _0024WWD(int _1)
	{
		return m_dcBase._0024uye(_1);
	}

	public IEnumerable<int> _0024xWD(RiftChapterDifficult _1, out int _1)
	{
		_1 = 0;
		foreach (KeyValuePair<int, ConfigDataRiftReviewInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewInfo())
		{
			ConfigDataRiftReviewInfo value = item.Value;
			if (m_compOperationalActivityBase._0024tvD(value.ActivityId, out var _, ActivtyOpenLimitFlag.InOperation))
			{
				ConfigDataRiftReviewDifficultyInfo configDataRiftReviewDifficultyInfoByDifficulty = ConfigDataLoader.Instance.GetConfigDataRiftReviewDifficultyInfoByDifficulty(_1);
				if (configDataRiftReviewDifficultyInfoByDifficulty != null)
				{
					_1 = configDataRiftReviewDifficultyInfoByDifficulty.RecommendLevel;
				}
				switch (_1)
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

	public DateTime _0024XWD(int _1)
	{
		DateTime result = m_compBasicBase._0024Jpd();
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		if (configDataRiftReviewSectionInfo == null)
		{
			return result;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(configDataRiftReviewSectionInfo.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			return result;
		}
		return UnnaturalTimeCalculator._0024rMb(iLBOperationalActivityBase._0024FCe()).AddDays(configDataRiftReviewSectionInfo.OpenDay);
	}

	public int _0024yWD(int _1)
	{
		return _0024zcc(_1).Count();
	}

	public int _0024YWD(int _1)
	{
		IEnumerable<int> enumerable = _0024zcc(_1);
		int num = 0;
		foreach (int item in enumerable)
		{
			if (m_compBattleBase._0024ufd(item))
			{
				num++;
			}
		}
		return num;
	}

	public IEnumerable<int> _0024zWD(int _1)
	{
		return m_dcBase._0024Wye(_1);
	}

	public void _0024ZWD(int _1)
	{
		ConfigDataRiftReviewAchievementDialogue configDataRiftReviewAchievementDialogue = ConfigDataLoader.Instance.GetConfigDataRiftReviewAchievementDialogue(_1);
		if (configDataRiftReviewAchievementDialogue != null)
		{
			int infoId = configDataRiftReviewAchievementDialogue.InfoId;
			m_dcBase._0024xye(infoId, _1);
		}
	}

	public bool _0024axD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_RiftReview, out _1))
		{
			return false;
		}
		ConfigDataRiftReviewAchievementDialogue configDataRiftReviewAchievementDialogue = ConfigDataLoader.Instance.GetConfigDataRiftReviewAchievementDialogue(_1);
		if (configDataRiftReviewAchievementDialogue == null)
		{
			_1 = 3101;
			return false;
		}
		int infoId = configDataRiftReviewAchievementDialogue.InfoId;
		ConfigDataRiftReviewInfo configDataRiftReviewInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewInfo(infoId);
		if (configDataRiftReviewInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!m_compOperationalActivityBase._0024tvD(configDataRiftReviewInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (_0024zWD(infoId).Contains(_1))
		{
			_1 = 14750;
			return false;
		}
		if (_0024YWD(infoId) < configDataRiftReviewAchievementDialogue.UnlockAchievementCount)
		{
			_1 = 14751;
			return false;
		}
		_1 = 0;
		return true;
	}

	private IEnumerable<int> _0024zcc(int _1)
	{
		ConfigDataRiftReviewInfo configDataRiftReviewInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewInfo(_1);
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
			List<int> list2 = _0024BCc(item);
			foreach (int item2 in list2)
			{
				yield return item2;
			}
		}
	}

	public void _0024NEe(int _1)
	{
		ConfigDataRiftReviewInfo configDataRiftReviewInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewInfo(_1);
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
					m_compBattleBase._0024Vfd(configDataRiftReviewLevelInfo.BattleSceneId, _1: true);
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
			int num = (int)m_compBagBase._0024FCD(item4);
			if (num > 0)
			{
				m_compBagBase._0024ocD(ItemType.ItemType_Item, item4, num, GameFunctionType.GameFunctionType_GM);
			}
		}
		m_dcBase._0024wye();
	}

	protected int _0024Zcc(int _1)
	{
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		if (configDataRiftReviewSectionInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId)?.BattleSceneId ?? 0;
	}

	protected bool _0024aCc(int _1, bool _1, List<int> _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1, out int _1)
	{
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		if (configDataRiftReviewSectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
		if (configDataRiftReviewLevelInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (_1 == null)
		{
			_1 = EnumerableEmptyRefs.EmptyListInts;
		}
		if (_1)
		{
			_0024eCc(_1, _1, _1, _1);
			if (_1 != null && _1.Any())
			{
				foreach (int item in _1)
				{
					if (!m_compBattleBase._0024ufd(item) && !_0024DCc(_1, item, _1, _1, out _1))
					{
						return false;
					}
				}
				_0024bCc(configDataRiftReviewSectionInfo, _1, _1, _1);
			}
			if (_1 != null && _1.Any())
			{
				foreach (int item2 in _1)
				{
					if (!m_compBattleBase._0024Wfd(item2) && !_0024CCc(_1, item2, _1, _1, out _1))
					{
						return false;
					}
				}
				_0024ACc(configDataRiftReviewSectionInfo, _1, _1);
			}
		}
		else if (configDataRiftReviewLevelInfo.EnergyFail > 0)
		{
			m_compBasicBase._0024deD(-configDataRiftReviewLevelInfo.EnergyFail, GameFunctionType.GameFunctionType_RiftReview, _1: true, _1.ToString());
		}
		m_compBattleBase._0024nfd();
		_1 = 0;
		return true;
	}

	private void _0024ACc(ConfigDataRiftReviewSectionInfo _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1)
	{
		foreach (int groupSectionId in _1.GroupSectionIds)
		{
			ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(groupSectionId);
			if (configDataRiftReviewSectionInfo == null || configDataRiftReviewSectionInfo.Difficulty > _1.Difficulty)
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
				if (!m_compBattleBase._0024Wfd(battleTreasureBoxId))
				{
					_0024CCc(groupSectionId, battleTreasureBoxId, _1, _1, out var _);
				}
			}
		}
	}

	private void _0024bCc(ConfigDataRiftReviewSectionInfo _1, List<int> _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1)
	{
		List<int> list = new List<int>();
		foreach (int achievementId in _1)
		{
			AchievementInfo achievementInfo = _1.AutoCompleteAchievement.FirstOrDefault((AchievementInfo achievementInfo2) => achievementInfo2.Key == achievementId);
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
			if (!m_compBattleBase._0024ufd(item))
			{
				int num = _0024cCc(item, _1.GroupSectionIds);
				_0024DCc(num, item, _1, _1, out var _);
			}
		}
	}

	private List<int> _0024BCc(int _1)
	{
		int num = _0024Zcc(_1);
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

	private int _0024cCc(int _1, List<int> _1)
	{
		foreach (int item in _1)
		{
			if (_0024BCc(item).Contains(_1))
			{
				return item;
			}
		}
		return 0;
	}

	protected bool _0024CCc(int _1, int _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1, out int _1)
	{
		m_compBattleBase._0024xfd(_1);
		ConfigDataBattleTreasureBoxInfo configDataBattleTreasureBoxInfo = ConfigDataLoader.Instance.GetConfigDataBattleTreasureBoxInfo(_1);
		List<BagItem> list = new List<BagItem>();
		bool flag = _0024oEe(configDataBattleTreasureBoxInfo.DropId, list, out _1, GameFunctionType.GameFunctionType_TreasureBox, _1);
		BagItemHelper._0024OKB(_1, list);
		if (flag)
		{
			_0024dCc(_1, list, _1);
		}
		return flag;
	}

	private void _0024dCc(int _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
			if (configDataRiftReviewSectionInfo != null && configDataRiftReviewSectionInfo.MaxReward.Count > 0)
			{
				int itemId = configDataRiftReviewSectionInfo.MaxReward.get_Item(0).ItemId;
				int num = 0;
				foreach (BagItem item in _1)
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
					m_dcBase._0024Uye(_1, itemInfo);
					if (_1 != null)
					{
						int num2 = _1.FindIndex((RiftReviewSectionInfo riftReviewSectionInfo2) => riftReviewSectionInfo2.m_sectionId == _1);
						RiftReviewSectionInfo riftReviewSectionInfo;
						if (num2 >= 0)
						{
							riftReviewSectionInfo = _1.get_Item(num2);
						}
						else
						{
							riftReviewSectionInfo = new RiftReviewSectionInfo
							{
								m_sectionId = _1
							};
							_1.Add(riftReviewSectionInfo);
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
		m_dcBase._0024Uye(_1, null);
	}

	protected virtual bool _0024oEe(int _1, List<BagItem> _1, out int _1, GameFunctionType _1, int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024DCc(int _1, int _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1, out int _1)
	{
		m_compBattleBase._0024Ufd(_1);
		m_operateLog.OutputAchievementOperateLog(AchievementType.AchievementType_RiftReview, _1);
		List<BagItem> list = new List<BagItem>();
		ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(_1);
		if (!_0024oEe(configDataBattleAchievementInfo.Reward, list, out _1, GameFunctionType.GameFunctionType_BattleAchievement, _1))
		{
			return false;
		}
		BagItemHelper._0024OKB(_1, list);
		_0024dCc(_1, list, _1);
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			"achievementid",
			_1.ToString()
		} };
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_CompleteRiftReviewAchievement, dictionary);
		return true;
	}

	protected void _0024eCc(int _1, List<int> _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1)
	{
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
		bool flag = !_0024WWD(_1);
		int num = (flag ? configDataRiftReviewLevelInfo.FirstPlayerExpReward : configDataRiftReviewLevelInfo.PlayerExpReward);
		if (num > 0)
		{
			m_compBasicBase._0024CeD(num, GameFunctionType.GameFunctionType_RiftReview, _1.ToString());
		}
		if (_1 != null && _1.Count > 0)
		{
			int num2 = (flag ? configDataRiftReviewLevelInfo.FirstCharacterExpReward : configDataRiftReviewLevelInfo.CharacterExpReward);
			if (num2 > 0)
			{
				foreach (int item in _1)
				{
					m_compCharacterBase._0024chD(item, num2, GameFunctionType.GameFunctionType_RiftReview);
				}
			}
		}
		int num3 = (flag ? configDataRiftReviewLevelInfo.FirstEnergySuccess : configDataRiftReviewLevelInfo.EnergySuccess);
		if (num3 > 0)
		{
			m_compBasicBase._0024deD(-num3, GameFunctionType.GameFunctionType_RiftReview, _1: true, _1.ToString());
		}
		if (flag && _0024oEe(configDataRiftReviewLevelInfo.FirstRewardDropId, _1, out var _, GameFunctionType.GameFunctionType_RiftReview, _1))
		{
			_0024dCc(_1, _1, _1);
		}
		_0024ECc(configDataRiftReviewSectionInfo, _1, _1);
	}

	private void _0024ECc(ConfigDataRiftReviewSectionInfo _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1)
	{
		foreach (int groupSectionId in _1.GroupSectionIds)
		{
			ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(groupSectionId);
			if (configDataRiftReviewSectionInfo != null && configDataRiftReviewSectionInfo.Difficulty <= _1.Difficulty && !_0024WWD(groupSectionId))
			{
				List<BagItem> list = new List<BagItem>();
				ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
				bool flag = _0024oEe(configDataRiftReviewLevelInfo.FirstRewardDropId, list, out var _, GameFunctionType.GameFunctionType_RiftReview, groupSectionId);
				BagItemHelper._0024OKB(_1, list);
				if (flag)
				{
					_0024dCc(groupSectionId, _1, _1);
				}
			}
		}
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		return new List<BattleType> { BattleType.BattleType_RiftReview };
	}

	public bool _0024NFd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024oFd(BattleType _1)
	{
		return null;
	}

	public BattleBase _0024OFd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return new Battle4SinglePlayer(_1);
	}

	public void _0024pFd(BattleType _1)
	{
	}

	public void _0024PFd(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	public BattleCamp _0024qFd(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024QFd(BattleType _1)
	{
		return false;
	}

	public bool _0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	public void _0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		int[] array = m_compBattleBase._0024hfd();
		if (array.Length < 2)
		{
			_0024mPB("BattleType_RiftReview param count invalid");
		}
		else
		{
			_1 = array[1];
		}
	}

	public void _0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	public void _0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	public IEnumerable<int> _0024TFd(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
