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
		m_dcBase = _0024fQB()._0024kQd();
		m_compBasicBase = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024fQB()._0024ypD<GamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024fQB()._0024ypD<GamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024fQB()._0024ypD<GamePlayerCompConditionBase>("Condition");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compCharacterBase = _0024fQB()._0024ypD<GamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	public bool _0024nce(int _1, out int _1)
	{
		if (!_0024Nce(_1, out _1))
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
		if (_0024oce(_1))
		{
			num = Math.Max(configDataRiftReviewLevelInfo.EnergySuccess, configDataRiftReviewLevelInfo.EnergyFail);
		}
		if (!m_compBasicBase._0024ZiD(num))
		{
			_1 = 2005;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Nce(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_RiftReview, out _1))
		{
			return false;
		}
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		if (configDataRiftReviewSectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!m_compOperationalActivityBase._0024KAe(configDataRiftReviewSectionInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (configDataRiftReviewSectionInfo.OpenDay > 0)
		{
			DateTime dateTime = _0024pce(_1);
			if (m_compBasicBase._0024NTd() < dateTime)
			{
				_1 = 6955;
				return false;
			}
		}
		if (_0024oce(_1))
		{
			_1 = 0;
			return true;
		}
		if (configDataRiftReviewSectionInfo.PreSectionId != 0 && !_0024oce(configDataRiftReviewSectionInfo.PreSectionId))
		{
			_1 = 3311;
			return false;
		}
		return m_compConditionBase._0024aPD(configDataRiftReviewSectionInfo.UnlockConditions, out _1);
	}

	public bool _0024oce(int _1)
	{
		return m_dcBase._0024CfE(_1);
	}

	public IEnumerable<int> _0024Oce(RiftChapterDifficult _1, out int _1)
	{
		_1 = 0;
		foreach (KeyValuePair<int, ConfigDataRiftReviewInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewInfo())
		{
			ConfigDataRiftReviewInfo value = item.Value;
			if (m_compOperationalActivityBase._0024KAe(value.ActivityId, out var _, ActivtyOpenLimitFlag.InOperation))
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

	public DateTime _0024pce(int _1)
	{
		DateTime result = m_compBasicBase._0024NTd();
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		if (configDataRiftReviewSectionInfo == null)
		{
			return result;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(configDataRiftReviewSectionInfo.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			return result;
		}
		return UnnaturalTimeCalculator._0024UMb(iLBOperationalActivityBase._0024RIe()).AddDays(configDataRiftReviewSectionInfo.OpenDay);
	}

	public int _0024Pce(int _1)
	{
		return _0024YEc(_1).Count();
	}

	public int _0024qce(int _1)
	{
		IEnumerable<int> enumerable = _0024YEc(_1);
		int num = 0;
		foreach (int item in enumerable)
		{
			if (m_compBattleBase._0024wJd(item))
			{
				num++;
			}
		}
		return num;
	}

	public IEnumerable<int> _0024Qce(int _1)
	{
		return m_dcBase._0024ffE(_1);
	}

	public void _0024rce(int _1)
	{
		ConfigDataRiftReviewAchievementDialogue configDataRiftReviewAchievementDialogue = ConfigDataLoader.Instance.GetConfigDataRiftReviewAchievementDialogue(_1);
		if (configDataRiftReviewAchievementDialogue != null)
		{
			int infoId = configDataRiftReviewAchievementDialogue.InfoId;
			m_dcBase._0024FfE(infoId, _1);
		}
	}

	public bool _0024Rce(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_RiftReview, out _1))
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
		if (!m_compOperationalActivityBase._0024KAe(configDataRiftReviewInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (_0024Qce(infoId).Contains(_1))
		{
			_1 = 14750;
			return false;
		}
		if (_0024qce(infoId) < configDataRiftReviewAchievementDialogue.UnlockAchievementCount)
		{
			_1 = 14751;
			return false;
		}
		_1 = 0;
		return true;
	}

	private IEnumerable<int> _0024YEc(int _1)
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
			List<int> list2 = _0024bfc(item);
			foreach (int item2 in list2)
			{
				yield return item2;
			}
		}
	}

	public void _0024ZKe(int _1)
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
					m_compBattleBase._0024XJd(configDataRiftReviewLevelInfo.BattleSceneId, _1: true);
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
			int num = (int)m_compBagBase._0024eHD(item4);
			if (num > 0)
			{
				m_compBagBase._0024MhD(ItemType.ItemType_Item, item4, num, GameFunctionType.GameFunctionType_GM);
			}
		}
		m_dcBase._0024EfE();
	}

	protected int _0024zEc(int _1)
	{
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		if (configDataRiftReviewSectionInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId)?.BattleSceneId ?? 0;
	}

	protected bool _0024ZEc(int _1, bool _1, List<int> _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1, out int _1)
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
			_0024Dfc(_1, _1, _1, _1);
			if (_1 != null && _1.Any())
			{
				foreach (int item in _1)
				{
					if (!m_compBattleBase._0024wJd(item) && !_0024dfc(_1, item, _1, _1, out _1))
					{
						return false;
					}
				}
				_0024Afc(configDataRiftReviewSectionInfo, _1, _1, _1);
			}
			if (_1 != null && _1.Any())
			{
				foreach (int item2 in _1)
				{
					if (!m_compBattleBase._0024YJd(item2) && !_0024cfc(_1, item2, _1, _1, out _1))
					{
						return false;
					}
				}
				_0024afc(configDataRiftReviewSectionInfo, _1, _1);
			}
		}
		else if (configDataRiftReviewLevelInfo.EnergyFail > 0)
		{
			m_compBasicBase._0024BjD(-configDataRiftReviewLevelInfo.EnergyFail, GameFunctionType.GameFunctionType_RiftReview, _1: true, _1.ToString());
		}
		m_compBattleBase._0024pJd();
		_1 = 0;
		return true;
	}

	private void _0024afc(ConfigDataRiftReviewSectionInfo _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1)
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
				if (!m_compBattleBase._0024YJd(battleTreasureBoxId))
				{
					_0024cfc(groupSectionId, battleTreasureBoxId, _1, _1, out var _);
				}
			}
		}
	}

	private void _0024Afc(ConfigDataRiftReviewSectionInfo _1, List<int> _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1)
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
			if (!m_compBattleBase._0024wJd(item))
			{
				int num = _0024Bfc(item, _1.GroupSectionIds);
				_0024dfc(num, item, _1, _1, out var _);
			}
		}
	}

	private List<int> _0024bfc(int _1)
	{
		int num = _0024zEc(_1);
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

	private int _0024Bfc(int _1, List<int> _1)
	{
		foreach (int item in _1)
		{
			if (_0024bfc(item).Contains(_1))
			{
				return item;
			}
		}
		return 0;
	}

	protected bool _0024cfc(int _1, int _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1, out int _1)
	{
		m_compBattleBase._0024zJd(_1);
		ConfigDataBattleTreasureBoxInfo configDataBattleTreasureBoxInfo = ConfigDataLoader.Instance.GetConfigDataBattleTreasureBoxInfo(_1);
		List<BagItem> list = new List<BagItem>();
		bool flag = _0024ale(configDataBattleTreasureBoxInfo.DropId, list, out _1, GameFunctionType.GameFunctionType_TreasureBox, _1);
		BagItemHelper._0024NLB(_1, list);
		if (flag)
		{
			_0024Cfc(_1, list, _1);
		}
		return flag;
	}

	private void _0024Cfc(int _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1)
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
					m_dcBase._0024dfE(_1, itemInfo);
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
		m_dcBase._0024dfE(_1, null);
	}

	protected virtual bool _0024ale(int _1, List<BagItem> _1, out int _1, GameFunctionType _1, int _1)
	{
		_1 = 0;
		return true;
	}

	protected bool _0024dfc(int _1, int _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1, out int _1)
	{
		m_compBattleBase._0024WJd(_1);
		m_operateLog.OutputAchievementOperateLog(AchievementType.AchievementType_RiftReview, _1);
		List<BagItem> list = new List<BagItem>();
		ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(_1);
		if (!_0024ale(configDataBattleAchievementInfo.Reward, list, out _1, GameFunctionType.GameFunctionType_BattleAchievement, _1))
		{
			return false;
		}
		BagItemHelper._0024NLB(_1, list);
		_0024Cfc(_1, list, _1);
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			"achievementid",
			_1.ToString()
		} };
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_CompleteRiftReviewAchievement, dictionary);
		return true;
	}

	protected void _0024Dfc(int _1, List<int> _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1)
	{
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(_1);
		ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
		bool flag = !_0024oce(_1);
		int num = (flag ? configDataRiftReviewLevelInfo.FirstPlayerExpReward : configDataRiftReviewLevelInfo.PlayerExpReward);
		if (num > 0)
		{
			m_compBasicBase._0024bjD(num, GameFunctionType.GameFunctionType_RiftReview, _1.ToString());
		}
		if (_1 != null && _1.Count > 0)
		{
			int num2 = (flag ? configDataRiftReviewLevelInfo.FirstCharacterExpReward : configDataRiftReviewLevelInfo.CharacterExpReward);
			if (num2 > 0)
			{
				foreach (int item in _1)
				{
					m_compCharacterBase._0024smD(item, num2, GameFunctionType.GameFunctionType_RiftReview);
				}
			}
		}
		int num3 = (flag ? configDataRiftReviewLevelInfo.FirstEnergySuccess : configDataRiftReviewLevelInfo.EnergySuccess);
		if (num3 > 0)
		{
			m_compBasicBase._0024BjD(-num3, GameFunctionType.GameFunctionType_RiftReview, _1: true, _1.ToString());
		}
		if (flag && _0024ale(configDataRiftReviewLevelInfo.FirstRewardDropId, _1, out var _, GameFunctionType.GameFunctionType_RiftReview, _1))
		{
			_0024Cfc(_1, _1, _1);
		}
		_0024efc(configDataRiftReviewSectionInfo, _1, _1);
	}

	private void _0024efc(ConfigDataRiftReviewSectionInfo _1, List<BagItem> _1, List<RiftReviewSectionInfo> _1)
	{
		foreach (int groupSectionId in _1.GroupSectionIds)
		{
			ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(groupSectionId);
			if (configDataRiftReviewSectionInfo != null && configDataRiftReviewSectionInfo.Difficulty <= _1.Difficulty && !_0024oce(groupSectionId))
			{
				List<BagItem> list = new List<BagItem>();
				ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
				bool flag = _0024ale(configDataRiftReviewLevelInfo.FirstRewardDropId, list, out var _, GameFunctionType.GameFunctionType_RiftReview, groupSectionId);
				BagItemHelper._0024NLB(_1, list);
				if (flag)
				{
					_0024Cfc(groupSectionId, _1, _1);
				}
			}
		}
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		return new List<BattleType> { BattleType.BattleType_RiftReview };
	}

	public bool _0024qkd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Qkd(BattleType _1)
	{
		return null;
	}

	public BattleBase _0024rkd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return new Battle4SinglePlayer(_1);
	}

	public void _0024Rkd(BattleType _1)
	{
	}

	public void _0024skd(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	public BattleCamp _0024Skd(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024tkd(BattleType _1)
	{
		return false;
	}

	public bool _0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	public void _0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		int[] array = m_compBattleBase._0024jJd();
		if (array.Length < 2)
		{
			_0024hQB("BattleType_RiftReview param count invalid");
		}
		else
		{
			_1 = array[1];
		}
	}

	public void _0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	public void _0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	public IEnumerable<int> _0024wkd(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
