using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using LitJson;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class SoulEssenceManager : BasePlay<EBagEvent>
{
	public enum ESoulEssenceSelectRejectReason
	{
		None,
		OverOwnCount,
		MaterialSlotFull,
		SoulLocked,
		ExpOverflow,
		StarOverFlow
	}

	public struct SoulEssenceCostSlotSelectResult
	{
		public bool Success;

		public bool RemoveItem;

		public bool AddItem;

		public int RemoveIndex;

		public int UpdateIndex;

		public int NewQuantity;

		public SelectItem ItemToAdd;

		public ESoulEssenceSelectRejectReason RejectReason;
	}

	public struct SoulEssenceCostWarnCollectResult
	{
		public bool WarnHighRarity;

		public bool WarnStarred;

		public bool WarnStrengthened;

		public bool WarnOverStar;

		public bool WarnOverLv;

		public List<SelectItem> Result;
	}

	private sealed class SoulRecommendLogItem
	{
		public int pos;

		public List<int> equip;
	}

	public class SoulessenceItem
	{
		public int guid;

		public int soulEssenceId;

		public int level;

		public int rarity;

		public ulong wearHero;

		public int star;

		public uint exp;

		public bool bLock;

		public int rank;

		public long order;

		public int getTime;
	}

	public class SoulEssenceSkillEntry
	{
		public int id;

		public int skillLv;

		public string skillName;

		public string skillDesc;

		public int previewSkillLv;
	}

	public class SelectItem
	{
		public int itemType;

		public int itemId;

		public int guid;

		public int itemSelectNum;
	}

	public const int AutoStarSelectTypeNone = 0;

	public const int AutoStarSelectTypeGradeItem = 1;

	public const int AutoStarSelectTypeSameSoul = 2;

	public const int AutoStarSelectTypeLockedSoul = 3;

	private BagNewRedDotSeenSet m_soulEssenceNewSeen;

	public int MaxStar = TDGameTable.GetData("SOULESSENCE_MAX_GRADE").intVal;

	public int MaxLevel = 100;

	public int MaxRank = 7;

	private Dictionary<int, SoulessenceItem> soulEssenceMap;

	private List<SoulessenceItem> soulEssenceList;

	private Dictionary<int, int> ConfigIdGuidMap;

	private List<int> soulessenceStoryList;

	private List<uint> m_lockOperationIdList;

	private int timer;

	private BagNewRedDotSeenSet SoulEssenceNewSeen => m_soulEssenceNewSeen ?? (m_soulEssenceNewSeen = new BagNewRedDotSeenSet("SoulEssenceNewSeen_"));

	protected override void OnCreate()
	{
		base.OnCreate();
		soulEssenceMap = new Dictionary<int, SoulessenceItem>();
		soulEssenceList = new List<SoulessenceItem>();
		soulessenceStoryList = new List<int>();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		TimerMgr.instance.Stop(timer);
		soulEssenceMap.Clear();
		soulEssenceList.Clear();
		soulessenceStoryList.Clear();
	}

	public Dictionary<int, SoulessenceItem> getSoulEssenceMap()
	{
		return soulEssenceMap;
	}

	public List<SoulessenceItem> getSoulEssenceList()
	{
		return soulEssenceList;
	}

	public int getSoulEssenceListCount()
	{
		return soulEssenceList.Count;
	}

	public SoulessenceItem getsoulessenceItem(int guid)
	{
		if (soulEssenceMap == null)
		{
			return null;
		}
		soulEssenceMap.TryGetValue(guid, out var value);
		return value;
	}

	public void refreshSoulEssenceData(SoulEssence data)
	{
		foreach (SoulessenceItem soulEssence in soulEssenceList)
		{
			if (soulEssence.guid == data.guid)
			{
				soulEssence.soulEssenceId = (int)data.id;
				soulEssence.level = (int)data.lv;
				soulEssence.star = (int)data.advance;
				soulEssence.exp = data.exp;
				soulEssence.bLock = data.@lock;
				soulEssence.wearHero = data.wearHero;
				soulEssence.rank = (int)data.rank;
				soulEssence.order = data.lv * 100000000 + data.advance * 1000000 + TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData((int)data.id).rarity * 1000;
			}
		}
	}

	public void insertSoulEssenceData(SoulEssence data)
	{
		if (data != null)
		{
			TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData((int)data.id);
			SoulessenceItem soulessenceItem = new SoulessenceItem
			{
				guid = (int)data.guid,
				soulEssenceId = (int)data.id,
				level = (int)data.lv,
				star = (int)data.advance,
				exp = data.exp,
				bLock = data.@lock,
				wearHero = data.wearHero,
				rank = (int)data.rank,
				getTime = (int)data.getTime
			};
			int num = 0;
			if (data2 != null)
			{
				num = data2.rarity;
			}
			soulessenceItem.order = data.lv * 100000000 + data.advance * 1000000 + num * 1000;
			soulEssenceList.Add(soulessenceItem);
			soulEssenceMap.set_Item((int)data.guid, soulessenceItem);
		}
	}

	public bool getHasSoulEssence(int cfgId)
	{
		if (soulEssenceMap == null)
		{
			return false;
		}
		foreach (SoulessenceItem value in soulEssenceMap.Values)
		{
			if (value.soulEssenceId == cfgId)
			{
				return true;
			}
		}
		return false;
	}

	public int getSoulEssenceNum(uint cfgId)
	{
		if (soulEssenceMap == null)
		{
			return 0;
		}
		int num = 0;
		foreach (SoulessenceItem value in soulEssenceMap.Values)
		{
			if (value.soulEssenceId == cfgId)
			{
				num++;
			}
		}
		return num;
	}

	public bool getIsEquipByConfigId(int configId)
	{
		if (soulEssenceMap == null)
		{
			return false;
		}
		foreach (SoulessenceItem value in soulEssenceMap.Values)
		{
			if (value.soulEssenceId == configId && value.wearHero != 0L)
			{
				return true;
			}
		}
		return false;
	}

	public bool isSoulessenceStoryPlayed(int soulEssenceId)
	{
		return soulessenceStoryList.Contains(soulEssenceId);
	}

	public AccessoryManager.SkillEntry getExclusiveSkill(int configId, int grade)
	{
		TDSoulessenceGrade exclusiveSkillsByIdAndGrade = TDSoulessenceGradeTable.GetExclusiveSkillsByIdAndGrade(configId, grade);
		if (exclusiveSkillsByIdAndGrade.rowOffset == 0)
		{
			return null;
		}
		TDSkillEntry tplBySkillEntryIdAndLv = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(exclusiveSkillsByIdAndGrade.skillId, exclusiveSkillsByIdAndGrade.skillLv);
		if (tplBySkillEntryIdAndLv.rowOffset == 0)
		{
			return null;
		}
		return new AccessoryManager.SkillEntry
		{
			id = tplBySkillEntryIdAndLv.id,
			skillEntryId = tplBySkillEntryIdAndLv.skillEntryId,
			skillLv = tplBySkillEntryIdAndLv.skillLv,
			skillName = tplBySkillEntryIdAndLv.skillName.value,
			skillDesc = TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv),
			profession = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(configId).validProfession
		};
	}

	public List<AccessoryManager.SkillEntry> getSkillEntry(int configId, int grade, bool ignoreLock = false)
	{
		return getSkillEntry(configId, grade, ignoreLock, includeDescription: true);
	}

	public List<AccessoryManager.SkillEntry> getSkillEntry(int configId, int grade, bool ignoreLock, bool includeDescription)
	{
		List<TDSoulessenceGrade> normalSkillsByIdAndGrade = TDSoulessenceGradeTable.GetNormalSkillsByIdAndGrade(configId, grade);
		List<AccessoryManager.SkillEntry> list = new List<AccessoryManager.SkillEntry>(normalSkillsByIdAndGrade.Count);
		if (normalSkillsByIdAndGrade.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < normalSkillsByIdAndGrade.Count; i++)
		{
			if (!ignoreLock || grade >= normalSkillsByIdAndGrade.get_Item(i).grade)
			{
				TDSkillEntry tplBySkillEntryIdAndLv = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(normalSkillsByIdAndGrade.get_Item(i).skillId, normalSkillsByIdAndGrade.get_Item(i).skillLv);
				AccessoryManager.SkillEntry item = new AccessoryManager.SkillEntry
				{
					id = tplBySkillEntryIdAndLv.id,
					skillEntryId = tplBySkillEntryIdAndLv.skillEntryId,
					skillLv = tplBySkillEntryIdAndLv.skillLv,
					skillName = tplBySkillEntryIdAndLv.skillName.value,
					skillDesc = (includeDescription ? TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv) : null),
					bLock = (grade < normalSkillsByIdAndGrade.get_Item(i).grade),
					iconPath = tplBySkillEntryIdAndLv.icon[0]
				};
				list.Add(item);
			}
		}
		return list;
	}

	public List<AccessoryManager.SkillEntry> getSkillEntryWithCompare(SoulessenceItem oldItem, SoulessenceItem newItem)
	{
		List<AccessoryManager.SkillEntry> skillEntry = getSkillEntry(oldItem?.soulEssenceId ?? 0, (oldItem != null) ? (oldItem.star - 1) : 0, ignoreLock: true);
		List<AccessoryManager.SkillEntry> skillEntry2 = getSkillEntry(newItem?.soulEssenceId ?? 0, (newItem != null) ? (newItem.star - 1) : 0, ignoreLock: true);
		return getCompareEntry(skillEntry, skillEntry2);
	}

	public List<AccessoryManager.SkillEntry> getExclusiveSkillEntryWithCompare(SoulessenceItem oldItem, SoulessenceItem newItem)
	{
		AccessoryManager.SkillEntry exclusiveSkill = getExclusiveSkill(oldItem?.soulEssenceId ?? 0, (oldItem != null) ? (oldItem.star - 1) : 0);
		AccessoryManager.SkillEntry exclusiveSkill2 = getExclusiveSkill(newItem?.soulEssenceId ?? 0, (newItem != null) ? (newItem.star - 1) : 0);
		return getCompareEntry(new List<AccessoryManager.SkillEntry> { exclusiveSkill }, new List<AccessoryManager.SkillEntry> { exclusiveSkill2 });
	}

	public List<AccessoryManager.SkillEntry> getCompareEntry(List<AccessoryManager.SkillEntry> oldList, List<AccessoryManager.SkillEntry> newList)
	{
		Dictionary<int, AccessoryManager.SkillEntry> dictionary = new Dictionary<int, AccessoryManager.SkillEntry>();
		foreach (AccessoryManager.SkillEntry old in oldList)
		{
			if (old != null)
			{
				dictionary.set_Item(old.skillEntryId, new AccessoryManager.SkillEntry
				{
					id = old.id,
					skillEntryId = old.skillEntryId,
					skillLv = old.skillLv,
					previewSkillLv = 0,
					skillName = old.skillName,
					skillDesc = old.skillDesc,
					profession = old.profession,
					iconPath = old.iconPath
				});
			}
		}
		foreach (AccessoryManager.SkillEntry @new in newList)
		{
			if (@new != null)
			{
				if (dictionary.TryGetValue(@new.skillEntryId, out var value))
				{
					value.id = @new.id;
					value.previewSkillLv = @new.skillLv;
					continue;
				}
				dictionary.set_Item(@new.skillEntryId, new AccessoryManager.SkillEntry
				{
					id = @new.id,
					skillEntryId = @new.skillEntryId,
					skillLv = 0,
					previewSkillLv = @new.skillLv,
					skillName = @new.skillName,
					skillDesc = @new.skillDesc,
					profession = @new.profession,
					iconPath = @new.iconPath
				});
			}
		}
		List<AccessoryManager.SkillEntry> list = new List<AccessoryManager.SkillEntry>(dictionary.Values);
		list.Sort((AccessoryManager.SkillEntry a, AccessoryManager.SkillEntry b) =>
		{
			int num = b.skillLv.CompareTo(a.skillLv);
			return (num != 0) ? num : a.id.CompareTo(b.id);
		});
		return list;
	}

	public bool getIsInBreakState(int guid)
	{
		SoulessenceItem soulessenceItem = getsoulessenceItem(guid);
		if (soulessenceItem == null)
		{
			return false;
		}
		int maxLevelByGuid = getMaxLevelByGuid(guid);
		if (soulessenceItem.level < maxLevelByGuid)
		{
			return false;
		}
		List<TDSoulessenceRank> children = TDSoulessenceRankTable.GetChildren(soulessenceItem.soulEssenceId);
		if (children == null || children.Count == 0)
		{
			return false;
		}
		int num = 0;
		foreach (TDSoulessenceRank item in children)
		{
			if (item.rank > num)
			{
				num = item.rank;
			}
		}
		if (soulessenceItem.rank >= num)
		{
			return false;
		}
		string condition = TDSoulessenceRankTable.GetRankUpTableDataByIdAndRank(soulessenceItem.soulEssenceId, soulessenceItem.rank).condition;
		if (string.IsNullOrEmpty(condition) || condition == "0")
		{
			return false;
		}
		bool isGroup = condition.Contains(',');
		return !WorldAdapter.CheckConditionIsComplete(condition, isGroup);
	}

	public Dictionary<int, int> getAttListByGuid(int guid)
	{
		SoulessenceItem soulessenceItem = getsoulessenceItem(guid);
		if (soulessenceItem == null)
		{
			return new Dictionary<int, int>();
		}
		return getAttListByGuidByItem(soulessenceItem);
	}

	public Dictionary<int, int> getAttListByGuidByItem(SoulessenceItem soulessenceItem)
	{
		if (soulessenceItem == null)
		{
			return new Dictionary<int, int>();
		}
		int soulEssenceId = soulessenceItem.soulEssenceId;
		int level = soulessenceItem.level;
		int rank = soulessenceItem.rank;
		return getConfigAttList(soulEssenceId, level, rank);
	}

	public Dictionary<int, int> getConfigAttList(int configId, int level, int rank)
	{
		if (level == 0)
		{
			level = 1;
		}
		if (rank == 0)
		{
			rank = 1;
		}
		return TDSoulessenceTable.GetProperty(configId, level, rank);
	}

	public int getExpMax(int id, int lv)
	{
		int rarity = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(id).rarity;
		return TDSoulessenceLevelTable.GetExp(TDSoulessenceLevelTable.GetTplById(lv, rarity));
	}

	public bool getIsMaxLevel(int guid)
	{
		SoulessenceItem soulessenceItem = getsoulessenceItem(guid);
		int maxLevel = TDSoulessenceLevelTable.GetMaxLevel(TDSoulessenceLevelTable.GetTplById(rarity: TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId).rarity, lv: soulessenceItem.level));
		return soulessenceItem.level >= maxLevel;
	}

	public Tuple<bool, bool> canSoulEssenceAdvance(int guid)
	{
		SoulessenceItem soulessenceItem = getsoulessenceItem(guid);
		if (soulessenceItem == null)
		{
			return new Tuple<bool, bool>(item1: false, item2: false);
		}
		List<TDSoulessenceRank> children = TDSoulessenceRankTable.GetChildren(soulessenceItem.soulEssenceId);
		if (children == null || children.Count == 0)
		{
			return new Tuple<bool, bool>(item1: false, item2: false);
		}
		if (MaxStar > soulessenceItem.rank && soulessenceItem.level == children.get_Item(soulessenceItem.rank).rankLevelLimit)
		{
			List<List<int>> rankUpItem = children.get_Item(soulessenceItem.rank).rankUpItem;
			if (rankUpItem != null)
			{
				foreach (List<int> item in rankUpItem)
				{
					if (item != null && item.Count >= 2)
					{
						int itemId = item.get_Item(0);
						int num = item.get_Item(1);
						int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(itemId);
						if (num > itemNumByItemId)
						{
							return new Tuple<bool, bool>(item1: true, item2: false);
						}
					}
				}
				if (AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(2) < children.get_Item(soulessenceItem.rank).rankUpCoin)
				{
					return new Tuple<bool, bool>(item1: true, item2: false);
				}
				return new Tuple<bool, bool>(item1: true, item2: true);
			}
		}
		return new Tuple<bool, bool>(item1: false, item2: false);
	}

	public SoulessenceItem getPreviewSoulEssenceItem(int configId)
	{
		return new SoulessenceItem
		{
			soulEssenceId = configId,
			rank = 1,
			level = 1,
			exp = 0u,
			star = 1
		};
	}

	public SoulessenceItem getPreviewMaxLevelSoulEssenceItem(int configId)
	{
		SoulessenceItem soulessenceItem = new SoulessenceItem
		{
			soulEssenceId = configId,
			rank = 7,
			level = 100
		};
		soulessenceItem.exp = (uint)TDSoulessenceLevelTable.GetTplById(soulessenceItem.level, TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(configId).rarity).exp_all;
		soulessenceItem.star = MaxStar;
		return soulessenceItem;
	}

	public void sortAttrId(List<KeyValuePair<int, int>> datas)
	{
		datas.Sort((KeyValuePair<int, int> a, KeyValuePair<int, int> b) =>
		{
			int num = ((a.Key != 5) ? a.Key : 0);
			int value = ((b.Key != 5) ? b.Key : 0);
			return num.CompareTo(value);
		});
	}

	public int getMaxLevelByGuid(int guid)
	{
		SoulessenceItem soulessenceItem = getsoulessenceItem(guid);
		if (soulessenceItem == null)
		{
			return 0;
		}
		return getMaxLevelByUnlockedRank(soulessenceItem.soulEssenceId);
	}

	public int getMaxRankByGuid(int guid)
	{
		SoulessenceItem soulessenceItem = getsoulessenceItem(guid);
		if (soulessenceItem == null)
		{
			return 0;
		}
		return getMaxUnlockedRank(soulessenceItem.soulEssenceId);
	}

	public int getMaxUnlockedRank(int configId)
	{
		List<TDSoulessenceRank> children = TDSoulessenceRankTable.GetChildren(configId);
		if (children == null || children.Count == 0)
		{
			return 1;
		}
		List<TDSoulessenceRank> list = new List<TDSoulessenceRank>(children);
		list.Sort((TDSoulessenceRank a, TDSoulessenceRank b) => a.rank.CompareTo(b.rank));
		int num = 1;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			TDSoulessenceRank tDSoulessenceRank = list.get_Item(num2);
			if (tDSoulessenceRank.rank >= 1 && tDSoulessenceRank.rank <= 8)
			{
				if (!isRankConditionUnlocked(tDSoulessenceRank.condition))
				{
					num = tDSoulessenceRank.rank;
					break;
				}
				if (tDSoulessenceRank.rank > num)
				{
					num = tDSoulessenceRank.rank;
				}
			}
		}
		return num;
	}

	public int getMaxLevelByUnlockedRank(int configId)
	{
		int maxUnlockedRank = getMaxUnlockedRank(configId);
		if (maxUnlockedRank == 0)
		{
			return 0;
		}
		return getMaxLevelByRank(configId, maxUnlockedRank);
	}

	private static bool isRankConditionUnlocked(string condition)
	{
		if (string.IsNullOrEmpty(condition) || condition == "0")
		{
			return true;
		}
		bool isGroup = condition.Contains(',');
		return WorldAdapter.CheckConditionIsComplete(condition, isGroup);
	}

	public int getMaxLevelByRank(int configId, int rank)
	{
		List<TDSoulessenceRank> children = TDSoulessenceRankTable.GetChildren(configId);
		if (children == null || children.Count == 0)
		{
			return 0;
		}
		foreach (TDSoulessenceRank item in children)
		{
			if (item.rank == rank)
			{
				return item.rankLevelLimit;
			}
		}
		return 0;
	}

	private int GetSelectItemStarContribution(SelectItem item)
	{
		if (item == null)
		{
			return 0;
		}
		if (item.itemType == 3)
		{
			return item.itemSelectNum;
		}
		if (item.itemType == 9)
		{
			return getsoulessenceItem(item.guid)?.star ?? 0;
		}
		return 0;
	}

	public Tuple<int, int, bool> getStarUpSelectItem(List<SelectItem> selectItems, int targetGuid)
	{
		SoulessenceItem soulessenceItem = getsoulessenceItem(targetGuid);
		if (soulessenceItem == null)
		{
			return new Tuple<int, int, bool>(0, 0, item3: false);
		}
		int num = 0;
		if (selectItems != null)
		{
			foreach (SelectItem selectItem in selectItems)
			{
				num += GetSelectItemStarContribution(selectItem);
			}
		}
		int num2 = soulessenceItem.star + num;
		bool item = num2 > MaxStar;
		return new Tuple<int, int, bool>(num, num2, item);
	}

	public Tuple<int, int, bool, int> getLevelUpSelectItemExp(List<SelectItem> selectItems, int targetGuid)
	{
		TDGame data = TDGameTable.GetData("WEAPON_LEVELUP_GOLD");
		float num = ((data != null) ? ((float)data.intVal / 10000f) : 0f);
		int num2 = 0;
		SoulessenceItem soulessenceItem = getsoulessenceItem(targetGuid);
		if (soulessenceItem == null)
		{
			return new Tuple<int, int, bool, int>(0, 0, item3: false, 0);
		}
		TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId);
		if (data2.id == 0)
		{
			return new Tuple<int, int, bool, int>(0, 0, item3: false, 0);
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		if (selectItems != null)
		{
			foreach (SelectItem selectItem in selectItems)
			{
				if (selectItem.itemType == 3)
				{
					int itemUnitExp = getItemUnitExp(selectItem.itemId);
					int num6 = selectItem.itemSelectNum * itemUnitExp;
					num3 += num6;
				}
				if (selectItem.itemType != 9)
				{
					continue;
				}
				Tuple<int, int> soulessenceUnitExp = getSoulessenceUnitExp(selectItem.guid);
				num4 += soulessenceUnitExp.Item1;
				SoulessenceItem soulessenceItem2 = getsoulessenceItem(selectItem.guid);
				if (soulessenceItem2 != null)
				{
					TDSoulessence data3 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem2.soulEssenceId);
					if (data3.id != 0)
					{
						num5 += data3.reishiExp;
					}
				}
			}
		}
		num2 = num3 + num4;
		int maxLevelByGuid = getMaxLevelByGuid(targetGuid);
		if (maxLevelByGuid == 0)
		{
			return new Tuple<int, int, bool, int>(0, 0, item3: false, 0);
		}
		int expAll = TDSoulessenceLevelTable.GetExpAll(TDSoulessenceLevelTable.GetTplById(maxLevelByGuid, data2.rarity));
		int expAll2 = TDSoulessenceLevelTable.GetExpAll(TDSoulessenceLevelTable.GetTplById(soulessenceItem.level, data2.rarity));
		int num7 = expAll - expAll2 - (int)soulessenceItem.exp;
		bool item = num2 > num7;
		int item2 = num2 - num7;
		num2 = Math.Min(num2, num7);
		int item3 = (int)Math.Floor((float)(num3 + num5) * num);
		return new Tuple<int, int, bool, int>(num2, item3, item, item2);
	}

	public int getItemUnitExp(int itemId)
	{
		List<int> useFunction = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId).useFunction;
		if (useFunction != null && useFunction.Count > 0)
		{
			return useFunction.get_Item(0);
		}
		return 0;
	}

	public Tuple<int, int> getSoulessenceUnitExp(int soulessenceGuid)
	{
		TDGame data = TDGameTable.GetData("WEAPON_LEVELUP_GOLD");
		float num = ((data != null) ? ((float)data.intVal / 10000f) : 0f);
		SoulessenceItem soulessenceItem = getsoulessenceItem(soulessenceGuid);
		TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId);
		int num2 = TDSoulessenceLevelTable.GetExpAll(TDSoulessenceLevelTable.GetTplById(soulessenceItem.level, data2.rarity)) + (int)soulessenceItem.exp;
		TDGame data3 = TDGameTable.GetData("SOULESSENCE_EXP_RATIO");
		float num3 = ((data3 != null) ? ((float)data3.intVal / 10000f) : 0f);
		int item = data2.reishiExp + (int)((float)num2 * num3);
		int item2 = (int)((float)data2.reishiExp * num);
		return new Tuple<int, int>(item, item2);
	}

	public List<SelectItem> getSoulessenceForAutoLevelSelect(int? filterQuality, uint targetGuid)
	{
		int num = filterQuality ?? 100000;
		List<SoulessenceItem> list = new List<SoulessenceItem>(getSoulEssenceList());
		list.Sort((SoulessenceItem a, SoulessenceItem b) =>
		{
			if (a != null && b != null)
			{
				if (a.order != b.order)
				{
					return a.order.CompareTo(b.order);
				}
				if (a.soulEssenceId != b.soulEssenceId)
				{
					return a.soulEssenceId.CompareTo(b.soulEssenceId);
				}
			}
			return 0;
		});
		List<SelectItem> list2 = new List<SelectItem>();
		int num2 = 0;
		foreach (SoulessenceItem item in list)
		{
			TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(item.soulEssenceId);
			if (item.wearHero == 0L && !item.bLock && data.rarity <= num && targetGuid != item.guid)
			{
				list2.Add(new SelectItem
				{
					guid = item.guid,
					itemType = 9,
					itemId = item.soulEssenceId,
					itemSelectNum = 1
				});
				num2++;
				if (num2 >= 4)
				{
					break;
				}
			}
		}
		return list2;
	}

	public Tuple<List<SelectItem>, int> getItemsForAutoStarSelect(int targetGuid)
	{
		SoulessenceItem soulessenceItem = getsoulessenceItem(targetGuid);
		List<SelectItem> list = new List<SelectItem>();
		int num = MaxStar - soulessenceItem.star;
		if (num <= 0)
		{
			return new Tuple<List<SelectItem>, int>(list, 0);
		}
		int soulessenceGradeItemId = GetSoulessenceGradeItemId(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId));
		int num2 = ((soulessenceGradeItemId > 0) ? AzurWorld.BagMgr.getItemNumByItemId(soulessenceGradeItemId) : 0);
		if (num2 > 0)
		{
			int num3 = Math.Min(num, num2);
			if (num3 > 0)
			{
				list.Add(new SelectItem
				{
					itemType = 3,
					itemId = soulessenceGradeItemId,
					itemSelectNum = num3
				});
			}
			return new Tuple<List<SelectItem>, int>(list, 1);
		}
		List<SoulessenceItem> sameNamePureSouls = GetSameNamePureSouls(targetGuid, bLocked: false);
		int val = Math.Min(num, 4);
		int num4 = Math.Min(val, sameNamePureSouls.Count);
		if (sameNamePureSouls.Count > 0)
		{
			for (int i = 0; i < num4; i++)
			{
				SoulessenceItem soulessenceItem2 = sameNamePureSouls.get_Item(i);
				list.Add(new SelectItem
				{
					itemType = 9,
					itemId = soulessenceItem2.soulEssenceId,
					guid = soulessenceItem2.guid,
					itemSelectNum = 1
				});
			}
			return new Tuple<List<SelectItem>, int>(list, 2);
		}
		List<SoulessenceItem> sameNamePureSouls2 = GetSameNamePureSouls(targetGuid, bLocked: true);
		if (sameNamePureSouls2.Count > 0)
		{
			int num5 = Math.Min(val, sameNamePureSouls2.Count);
			for (int j = 0; j < num5; j++)
			{
				SoulessenceItem soulessenceItem3 = sameNamePureSouls2.get_Item(j);
				list.Add(new SelectItem
				{
					itemType = 9,
					itemId = soulessenceItem3.soulEssenceId,
					guid = soulessenceItem3.guid,
					itemSelectNum = 1
				});
			}
			return new Tuple<List<SelectItem>, int>(list, 3);
		}
		return new Tuple<List<SelectItem>, int>(list, 0);
	}

	private List<SoulessenceItem> GetSameNamePureSouls(int targetGuid, bool bLocked)
	{
		SoulessenceItem soulessenceItem = getsoulessenceItem(targetGuid);
		if (soulessenceItem == null)
		{
			return new List<SoulessenceItem>();
		}
		Dictionary<int, SoulessenceItem> dictionary = getSoulEssenceMap();
		List<SoulessenceItem> list = new List<SoulessenceItem>();
		foreach (KeyValuePair<int, SoulessenceItem> item in dictionary)
		{
			SoulessenceItem value = item.Value;
			if (value.guid != targetGuid && value.soulEssenceId == soulessenceItem.soulEssenceId && value.level == 1 && value.star == 1 && value.exp == 0 && value.wearHero == 0L && bLocked == value.bLock)
			{
				list.Add(value);
			}
		}
		list.Sort((SoulessenceItem a, SoulessenceItem b) =>
		{
			int num = a.order.CompareTo(b.order);
			return (num != 0) ? num : a.guid.CompareTo(b.guid);
		});
		return list;
	}

	private static int GetSoulessenceGradeItemId(TDSoulessence tpl)
	{
		PropertyInfo property = typeof(TDSoulessence).GetProperty("gradeItem");
		if (property == null)
		{
			return 0;
		}
		object value = property.GetValue(tpl, null);
		if (value is int)
		{
			return (int)value;
		}
		return 0;
	}

	public Tuple<List<SoulEssenceAddLvCost>, List<int>> getAdvancedSelectItem(List<SelectItem> selectItems)
	{
		List<SoulEssenceAddLvCost> list = new List<SoulEssenceAddLvCost>();
		List<int> list2 = new List<int>();
		if (selectItems != null)
		{
			foreach (SelectItem selectItem in selectItems)
			{
				if (selectItem.itemType == 3)
				{
					list.Add(new SoulEssenceAddLvCost
					{
						id = (uint)selectItem.itemId,
						num = (uint)selectItem.itemSelectNum
					});
				}
				if (selectItem.itemType == 9)
				{
					list2.Add(selectItem.guid);
				}
			}
		}
		return new Tuple<List<SoulEssenceAddLvCost>, List<int>>(list, list2);
	}

	public void openSoulessencSwitch(Dictionary<string, object> options = null)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("hideBg", UIManager.IsPageShowed("pageHero"));
		UIManager.Open("pageHeroSoulEssenceSwitch", luaOptions);
	}

	public bool getSoulessenceStoryRedInfo(int soulessenceId)
	{
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceId);
		if (data.story == 0)
		{
			return false;
		}
		LuaTable table = LuaShitManager.GetTable("L_ConditionManager");
		if (table != null)
		{
			LuaTable luaTable = table.DoFunc<string, LuaTable>("isComplete", data.storyLock);
			if (luaTable == null)
			{
				return false;
			}
			if (!luaTable.Get<int, bool>(1))
			{
				return false;
			}
		}
		return !isSoulessenceStoryPlayed(soulessenceId);
	}

	public int GetSoulEssenceMaxStar(uint cfgId)
	{
		if (soulEssenceMap == null)
		{
			return 0;
		}
		int num = 0;
		foreach (SoulessenceItem value in soulEssenceMap.Values)
		{
			if (value.soulEssenceId == cfgId && value.star > num)
			{
				num = value.star;
			}
		}
		return num;
	}

	private static SoulEssenceCostSlotSelectResult CreateEmptyCostSlotResult()
	{
		return new SoulEssenceCostSlotSelectResult
		{
			Success = false,
			RemoveItem = false,
			AddItem = false,
			RejectReason = ESoulEssenceSelectRejectReason.None,
			RemoveIndex = -1,
			UpdateIndex = -1,
			NewQuantity = 0,
			ItemToAdd = null
		};
	}

	private static int CountSelectMaterialGroups(List<SelectItem> items)
	{
		if (items == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < items.Count; i++)
		{
			if (items.get_Item(i) != null)
			{
				num++;
			}
		}
		return num;
	}

	public static bool TryFindSelectItem(List<SelectItem> items, int itemType, int id, out SelectItem data, out int index)
	{
		data = null;
		index = -1;
		if (items == null || id == 0)
		{
			return false;
		}
		for (int i = 0; i < items.Count; i++)
		{
			SelectItem selectItem = items.get_Item(i);
			if (selectItem != null && selectItem.itemType == itemType && ((itemType == 9) ? selectItem.guid : selectItem.itemId) == id)
			{
				data = selectItem;
				index = i;
				return true;
			}
		}
		return false;
	}

	private static bool IsSelectItemMatchCell(SelectItem item, CellSoulEssenceSubmitItemParams cell)
	{
		if (item == null || cell == null || item.itemType != cell.itemType)
		{
			return false;
		}
		if (item.itemType == 9)
		{
			if (cell.guid != 0)
			{
				return item.guid == cell.guid;
			}
			return false;
		}
		if (cell.itemId != 0)
		{
			return item.itemId == cell.itemId;
		}
		return false;
	}

	private static int ResolveMaterialSelectIndex(List<SelectItem> items, CellSoulEssenceSubmitItemParams cell, int hintIndex)
	{
		if (items == null || cell == null)
		{
			return -1;
		}
		if (hintIndex >= 0 && hintIndex < items.Count && IsSelectItemMatchCell(items.get_Item(hintIndex), cell))
		{
			return hintIndex;
		}
		int id = ((cell.itemType == 9) ? cell.guid : cell.itemId);
		TryFindSelectItem(items, cell.itemType, id, out var _, out var index);
		return index;
	}

	public SoulEssenceCostSlotSelectResult EvaluateLevelUpSelectDelta(List<SelectItem> items, int targetSoulEssenceGuid, CellSoulEssenceSubmitItemParams cell, int delta, int maxCostSlot, int displaySlotCount, int hintIndex = -1)
	{
		SoulEssenceCostSlotSelectResult result = CreateEmptyCostSlotResult();
		if (items == null || cell == null || cell.empty)
		{
			return result;
		}
		int itemType = cell.itemType;
		bool flag = itemType == 9;
		int num = ((itemType != 3) ? 1 : cell.itemNum);
		int num2 = ResolveMaterialSelectIndex(items, cell, hintIndex);
		int num3 = ((num2 >= 0 && num2 < items.Count) ? items.get_Item(num2).itemSelectNum : 0);
		int num4 = num3 + delta;
		if (num4 <= 0)
		{
			if (num2 >= 0 && num2 < items.Count)
			{
				result.Success = true;
				result.RemoveItem = true;
				result.RemoveIndex = num2;
			}
			return result;
		}
		if (flag && num4 > 1)
		{
			if (num2 >= 0 && num2 < items.Count)
			{
				result.Success = true;
				result.RemoveItem = true;
				result.RemoveIndex = num2;
			}
			return result;
		}
		if (!flag && num4 > num)
		{
			result.RejectReason = ESoulEssenceSelectRejectReason.OverOwnCount;
			return result;
		}
		if (num4 > num3 && targetSoulEssenceGuid != 0 && IsLevelUpExpOverCapacity(items, targetSoulEssenceGuid))
		{
			result.RejectReason = ESoulEssenceSelectRejectReason.ExpOverflow;
			return result;
		}
		if (num2 < 0)
		{
			if (displaySlotCount >= maxCostSlot)
			{
				result.RejectReason = ESoulEssenceSelectRejectReason.MaterialSlotFull;
				return result;
			}
			if (flag && cell.guid != 0)
			{
				SoulessenceItem soulessenceItem = getsoulessenceItem(cell.guid);
				if (soulessenceItem != null && soulessenceItem.bLock)
				{
					result.RejectReason = ESoulEssenceSelectRejectReason.SoulLocked;
					return result;
				}
			}
			result.Success = true;
			result.AddItem = true;
			result.ItemToAdd = new SelectItem
			{
				itemType = cell.itemType,
				itemId = cell.itemId,
				guid = cell.guid,
				itemSelectNum = ((num4 <= 0) ? 1 : num4)
			};
			return result;
		}
		if (items.get_Item(num2) == null)
		{
			return result;
		}
		result.Success = true;
		result.UpdateIndex = num2;
		result.NewQuantity = num4;
		return result;
	}

	public SoulEssenceCostSlotSelectResult EvaluateStarUpSelectDelta(List<SelectItem> items, int targetSoulEssenceGuid, CellSoulEssenceSubmitItemParams cell, int delta, int maxCostSlot, int hintIndex = -1)
	{
		SoulEssenceCostSlotSelectResult result = CreateEmptyCostSlotResult();
		if (items == null || cell == null || cell.empty)
		{
			return result;
		}
		int itemType = cell.itemType;
		bool flag = itemType == 9;
		int num = ((itemType != 3) ? 1 : cell.itemNum);
		int num2 = ResolveMaterialSelectIndex(items, cell, hintIndex);
		int num3 = ((num2 >= 0 && num2 < items.Count) ? items.get_Item(num2).itemSelectNum : 0);
		int num4 = num3 + delta;
		if (num4 <= 0)
		{
			if (num2 >= 0 && num2 < items.Count)
			{
				result.Success = true;
				result.RemoveItem = true;
				result.RemoveIndex = num2;
			}
			return result;
		}
		if (flag && num4 > 1)
		{
			if (num2 >= 0 && num2 < items.Count)
			{
				result.Success = true;
				result.RemoveItem = true;
				result.RemoveIndex = num2;
			}
			return result;
		}
		if (!flag && num4 > num)
		{
			result.RejectReason = ESoulEssenceSelectRejectReason.OverOwnCount;
			return result;
		}
		if (num4 > num3 && targetSoulEssenceGuid != 0 && getStarUpSelectItem(items, targetSoulEssenceGuid).Item2 >= MaxStar)
		{
			result.RejectReason = ESoulEssenceSelectRejectReason.StarOverFlow;
			return result;
		}
		if (num2 < 0)
		{
			if (CountSelectMaterialGroups(items) >= maxCostSlot)
			{
				result.RejectReason = ESoulEssenceSelectRejectReason.MaterialSlotFull;
				return result;
			}
			if (flag && cell.guid != 0)
			{
				SoulessenceItem soulessenceItem = getsoulessenceItem(cell.guid);
				if (soulessenceItem != null && soulessenceItem.bLock)
				{
					result.RejectReason = ESoulEssenceSelectRejectReason.SoulLocked;
					return result;
				}
			}
			result.Success = true;
			result.AddItem = true;
			result.ItemToAdd = new SelectItem
			{
				itemType = cell.itemType,
				itemId = cell.itemId,
				guid = cell.guid,
				itemSelectNum = ((num4 <= 0) ? 1 : num4)
			};
			return result;
		}
		if (items.get_Item(num2) == null)
		{
			return result;
		}
		result.Success = true;
		result.UpdateIndex = num2;
		result.NewQuantity = num4;
		return result;
	}

	public bool IsLevelUpExpOverCapacity(List<SelectItem> items, int targetSoulEssenceGuid)
	{
		if (targetSoulEssenceGuid == 0)
		{
			return false;
		}
		SoulessenceItem soulessenceItem = getsoulessenceItem(targetSoulEssenceGuid);
		if (soulessenceItem == null)
		{
			return false;
		}
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId);
		int maxLevelByGuid = getMaxLevelByGuid(targetSoulEssenceGuid);
		if (maxLevelByGuid == 0)
		{
			return false;
		}
		int num = SumLevelUpMaterialExp(items);
		return TDSoulessenceLevelTable.GetLv(TDSoulessenceLevelTable.GetTplByExp(TDSoulessenceLevelTable.GetExpAll(TDSoulessenceLevelTable.GetTplById(soulessenceItem.level, data.rarity)) + (int)soulessenceItem.exp + num, data.rarity)) >= maxLevelByGuid;
	}

	private int SumLevelUpMaterialExp(List<SelectItem> selectItems)
	{
		int num = 0;
		if (selectItems == null)
		{
			return 0;
		}
		foreach (SelectItem selectItem in selectItems)
		{
			if (selectItem != null)
			{
				if (selectItem.itemType == 3)
				{
					num += selectItem.itemSelectNum * getItemUnitExp(selectItem.itemId);
				}
				if (selectItem.itemType == 9)
				{
					num += getSoulessenceUnitExp(selectItem.guid).Item1;
				}
			}
		}
		return num;
	}

	public bool IsStarOver(List<SelectItem> items, int targetSoulEssenceGuid)
	{
		if (targetSoulEssenceGuid == 0)
		{
			return false;
		}
		return getStarUpSelectItem(items, targetSoulEssenceGuid).Item3;
	}

	private bool WouldStarUpExceedCapWithPendingChange(List<SelectItem> items, int targetSoulEssenceGuid, int index, CellSoulEssenceSubmitItemParams cell, int afterNum)
	{
		List<SelectItem> list = CloneSelectItemsForSim(items);
		if (index >= 0 && index < list.Count && list.get_Item(index) != null)
		{
			list.get_Item(index).itemSelectNum = afterNum;
		}
		else if (cell != null)
		{
			list.Add(new SelectItem
			{
				itemType = cell.itemType,
				itemId = cell.itemId,
				guid = cell.guid,
				itemSelectNum = afterNum
			});
		}
		return IsStarOver(list, targetSoulEssenceGuid);
	}

	private static SelectItem CloneSelectItem(SelectItem s)
	{
		if (s == null)
		{
			return null;
		}
		return new SelectItem
		{
			itemType = s.itemType,
			itemId = s.itemId,
			guid = s.guid,
			itemSelectNum = s.itemSelectNum
		};
	}

	private static List<SelectItem> CloneSelectItemsForSim(List<SelectItem> src)
	{
		List<SelectItem> list = new List<SelectItem>();
		if (src == null)
		{
			return list;
		}
		for (int i = 0; i < src.Count; i++)
		{
			SelectItem selectItem = src.get_Item(i);
			list.Add((selectItem == null) ? null : CloneSelectItem(selectItem));
		}
		return list;
	}

	public List<uint> GetLockOperationCache()
	{
		return m_lockOperationIdList;
	}

	public void ClearLockOperationCache()
	{
		m_lockOperationIdList.Clear();
	}

	public void SoulEssenceLockOperation(ESoulEssenceLockOperation opType, Action<bool> callback)
	{
		if (m_lockOperationIdList == null)
		{
			m_lockOperationIdList = new List<uint>();
		}
		m_lockOperationIdList.Clear();
		Func<SoulessenceItem, bool> func = opType switch
		{
			ESoulEssenceLockOperation.LockAboveSR => (Func<SoulessenceItem, bool>)((SoulessenceItem item) =>
			{
				TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(item.soulEssenceId);
				if (data == null)
				{
					return false;
				}
				return !item.bLock && data.rarity >= 3;
			}), 
			ESoulEssenceLockOperation.UnlockAllSR => (SoulessenceItem item) =>
			{
				TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(item.soulEssenceId);
				if (data == null)
				{
					return false;
				}
				return item.bLock && data.rarity == 3;
			}, 
			_ => (SoulessenceItem _) => false, 
		};
		for (int num = 0; num < soulEssenceList.Count; num++)
		{
			if (func(soulEssenceList.get_Item(num)))
			{
				m_lockOperationIdList.Add((uint)soulEssenceList.get_Item(num).guid);
			}
		}
		if (m_lockOperationIdList.Count <= 0)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", _GetLockOperationFlyMsg(opType));
			callback?.Invoke(obj: true);
			return;
		}
		bool bLock = opType switch
		{
			ESoulEssenceLockOperation.LockAboveSR => true, 
			ESoulEssenceLockOperation.UnlockAllSR => false, 
		};
		req_lockMultipleSoulEssences(m_lockOperationIdList.ToArray(), bLock, (int errorCode, object _) =>
		{
			if (errorCode != 0)
			{
				callback?.Invoke(obj: false);
			}
			else
			{
				for (int i = 0; i < m_lockOperationIdList.Count; i++)
				{
					SoulessenceItem soulessenceItem = getsoulessenceItem((int)m_lockOperationIdList.get_Item(i));
					if (soulessenceItem != null)
					{
						soulessenceItem.bLock = bLock;
					}
				}
				callback?.Invoke(obj: true);
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", _GetLockOperationFlyMsg(opType));
				DispatchEvent(EBagEvent.SoulEssenceDecomposeLockOp, VarList.Get().AddBool(bLock));
			}
		});
	}

	private string _GetLockOperationFlyMsg(ESoulEssenceLockOperation opType)
	{
		return opType switch
		{
			ESoulEssenceLockOperation.LockAboveSR => TDWordsTable.GetData("soulessence_decompose_batch_lock_notice").words.value, 
			ESoulEssenceLockOperation.UnlockAllSR => TDWordsTable.GetData("soulessence_decompose_batch_unlock_notice").words.value, 
		};
	}

	public SoulEssenceCostWarnCollectResult CollectWarnSoulEssencesInCost(List<SelectItem> src, int soulGuid)
	{
		SoulEssenceCostWarnCollectResult result = new SoulEssenceCostWarnCollectResult
		{
			WarnHighRarity = false,
			WarnStarred = false,
			WarnStrengthened = false,
			WarnOverStar = false,
			WarnOverLv = false,
			Result = new List<SelectItem>()
		};
		if (src == null)
		{
			return result;
		}
		if (soulGuid != 0)
		{
			result.WarnOverStar = IsStarOver(src, soulGuid);
			result.WarnOverLv = IsLevelUpExpOverCapacity(src, soulGuid);
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < src.Count; i++)
		{
			SelectItem selectItem = src.get_Item(i);
			if (selectItem == null || selectItem.itemType != 9 || selectItem.guid == 0 || hashSet.Contains(selectItem.guid))
			{
				continue;
			}
			SoulessenceItem soulessenceItem = getsoulessenceItem(selectItem.guid);
			if (soulessenceItem == null)
			{
				continue;
			}
			TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId);
			bool flag = data.id != 0 && data.rarity >= 3;
			bool flag2 = soulessenceItem.star > 1;
			bool flag3 = soulessenceItem.level > 1 || soulessenceItem.exp != 0 || soulessenceItem.rank > 1;
			if (flag || flag2 || flag3)
			{
				if (flag)
				{
					result.WarnHighRarity = true;
				}
				if (flag2)
				{
					result.WarnStarred = true;
				}
				if (flag3)
				{
					result.WarnStrengthened = true;
				}
				hashSet.Add(selectItem.guid);
				result.Result.Add(selectItem);
			}
		}
		return result;
	}

	public List<SoulessenceItem> GetQuickEquipTargetList(ulong heroGuid)
	{
		global::Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid);
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero.configId);
		List<int> recommend_soulessence = data.recommend_soulessence1;
		List<int> recommend_soulessence2 = data.recommend_soulessence2;
		bool hasEquipped = hero.soulEssenceGuid != 0;
		int equippedRarity = 0;
		if (hasEquipped)
		{
			SoulessenceItem soulessenceItem = getsoulessenceItem(hero.soulEssenceGuid);
			if (soulessenceItem != null)
			{
				TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId);
				if (data2 != null)
				{
					equippedRarity = data2.rarity;
				}
			}
		}
		List<SoulessenceItem> list = getSoulEssenceMap().Values.Where((SoulessenceItem soulEssenceData) =>
		{
			if (soulEssenceData.wearHero != 0L && soulEssenceData.wearHero != heroGuid)
			{
				return false;
			}
			TDSoulessence data3 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulEssenceData.soulEssenceId);
			if (data3 == null)
			{
				return false;
			}
			return (!hasEquipped || data3.rarity >= equippedRarity) ? true : false;
		}).ToList();
		Dictionary<int, int> recommendOrderMap = new Dictionary<int, int>();
		for (int num = 0; num < recommend_soulessence.Count; num++)
		{
			if (!recommendOrderMap.ContainsKey(recommend_soulessence.get_Item(num)))
			{
				recommendOrderMap.set_Item(recommend_soulessence.get_Item(num), num);
			}
		}
		for (int num2 = 0; num2 < recommend_soulessence2.Count; num2++)
		{
			if (!recommendOrderMap.ContainsKey(recommend_soulessence2.get_Item(num2)))
			{
				recommendOrderMap.set_Item(recommend_soulessence2.get_Item(num2), recommend_soulessence.Count + num2);
			}
		}
		int heroProfession = data.position;
		list.Sort((SoulessenceItem leftSoulEssence, SoulessenceItem rightSoulEssence) =>
		{
			TDSoulessence data3 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(leftSoulEssence.soulEssenceId);
			TDSoulessence data4 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(rightSoulEssence.soulEssenceId);
			int num3 = QueryProfessionPriority(data4, heroProfession).CompareTo(QueryProfessionPriority(data3, heroProfession));
			if (num3 != 0)
			{
				return num3;
			}
			num3 = data4.rarity.CompareTo(data3.rarity);
			if (num3 != 0)
			{
				return num3;
			}
			num3 = QueryRecommendPriority(leftSoulEssence.soulEssenceId, recommendOrderMap).CompareTo(QueryRecommendPriority(rightSoulEssence.soulEssenceId, recommendOrderMap));
			if (num3 != 0)
			{
				return num3;
			}
			num3 = rightSoulEssence.level.CompareTo(leftSoulEssence.level);
			if (num3 != 0)
			{
				return num3;
			}
			num3 = rightSoulEssence.star.CompareTo(leftSoulEssence.star);
			return (num3 != 0) ? num3 : rightSoulEssence.soulEssenceId.CompareTo(leftSoulEssence.soulEssenceId);
		});
		return list;
	}

	private int QueryRecommendPriority(int value, Dictionary<int, int> priorityMap)
	{
		if (!priorityMap.TryGetValue(value, out var value2))
		{
			return int.MaxValue;
		}
		return value2;
	}

	private int QueryProfessionPriority(TDSoulessence data, int heroProfession)
	{
		if (data.validProfession == 0 || data.validProfession == heroProfession)
		{
			return 1;
		}
		return 0;
	}

	public string getsoulessenceRecommend(ulong heroGuid)
	{
		global::Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null)
		{
			return string.Empty;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero.configId);
		if (data == null)
		{
			return string.Empty;
		}
		return BuildSoulRecommendListJson(data.recommend_soulessence1, data.recommend_soulessence2);
	}

	private static string BuildSoulRecommendListJson(List<int> recommendList1, List<int> recommendList2)
	{
		List<SoulRecommendLogItem> list = new List<SoulRecommendLogItem>();
		int pos = 0;
		AppendSoulRecommendLogEntries(list, recommendList1, ref pos);
		AppendSoulRecommendLogEntries(list, recommendList2, ref pos);
		if (list.Count != 0)
		{
			return JsonMapper.ToJson(list);
		}
		return string.Empty;
	}

	private static void AppendSoulRecommendLogEntries(List<SoulRecommendLogItem> entries, List<int> idList, ref int pos)
	{
		if (idList == null)
		{
			return;
		}
		for (int i = 0; i < idList.Count; i++)
		{
			int num = idList.get_Item(i);
			if (num > 0)
			{
				entries.Add(new SoulRecommendLogItem
				{
					pos = pos++,
					equip = new List<int> { num }
				});
			}
		}
	}

	public void req_CSProtoLiZiStoryRecored(int configId, OnNetMsgCallback callback = null)
	{
		if (isSoulessenceStoryPlayed(configId))
		{
			callback?.Invoke(0, null);
			return;
		}
		CSLiZiStoryRecored cSLiZiStoryRecored = ProtoFactory.Get<CSLiZiStoryRecored>();
		cSLiZiStoryRecored.SetCfgId((uint)configId);
		NetManager.SendMessage(CSProtoIDType.CSProtoLiZiStoryRecored, cSLiZiStoryRecored, (int errorCode, object msgData) =>
		{
			if (errorCode != 0)
			{
				callback?.Invoke(errorCode, msgData);
			}
			else
			{
				if (!soulessenceStoryList.Contains(configId))
				{
					soulessenceStoryList.Add(configId);
				}
				EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.SoulEssenceStoryRecordChange);
				callback?.Invoke(errorCode, msgData);
				AzurWorld.RedDotMgr.MarkDirtyTree($"SoulEssenceStory_{configId}");
				AzurWorld.RedDotMgr.MarkDirtyTree($"SoulEssenceBagTipStory_{configId}");
				AzurWorld.RedDotMgr.MarkDirtyTree($"SoulEssenceUpgrateDeatilStory_{configId}");
				AzurWorld.RedDotMgr.MarkDirtyTree($"SoulEssenceInfoDeatilStory_{configId}");
				AzurWorld.RedDotMgr.MarkDirtyTree($"SoulEssencePageHeroStory_{configId}");
			}
		});
	}

	public void req_equipSoulEssence(ulong heroId, uint guid, OnNetMsgCallback callback = null)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetData(1002).words.value;
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		CSMoveSoulEssence msg = ProtoFactory.Get<CSMoveSoulEssence>();
		msg.SetHeroId(heroId);
		msg.SetGuid(guid);
		Action func = () =>
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoMoveSoulEssence, msg, (int errorCode, object msgData) =>
			{
				if (errorCode != 0)
				{
					callback?.Invoke(errorCode, msgData);
				}
				else
				{
					callback?.Invoke(errorCode, msgData);
					EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.SoulEssenceSwitch);
				}
			});
		};
		SoulessenceItem soulessenceItem = getsoulessenceItem((int)guid);
		if (soulessenceItem != null && soulessenceItem.wearHero != 0L)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			string txtContent = string.Format(TDWordsTable.GetValue("notice_weapon_change"), AzurWorld.heroMgr.GetHeroPlayerName(soulessenceItem.wearHero));
			pageCommonTipParams.txtContent = txtContent;
			pageCommonTipParams.confirmCallback = () =>
			{
				func();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			func();
		}
	}

	public void req_composeSoulEssence(CSComposeSoulEssence data, OnNetMsgCallback callback = null)
	{
		uint guid = data.guid;
		NetManager.SendMessage(CSProtoIDType.CSProtoComposeSoulEssence, data, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.SoulEssencelvUp, VarList.Get().AddInt((int)guid));
		});
	}

	public void req_risingStarSoulEssence(CSRisingStarSoulEssence data, OnNetMsgCallback callback = null)
	{
		int guid = (int)data.guid;
		int lastStarLv = getsoulessenceItem(guid)?.star ?? 0;
		NetManager.SendMessage(CSProtoIDType.CSProtoRisingStarSoulEssence, data, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.SoulEssenceRisingStar);
			if (errorCode == 0)
			{
				SoulessenceItem soulessenceItem = getsoulessenceItem(guid);
				if (soulessenceItem != null)
				{
					PageSoulEssenceStarUpSuccessPopOptions options = new PageSoulEssenceStarUpSuccessPopOptions
					{
						soulEssenceConfigId = soulessenceItem.soulEssenceId,
						lastStarLv = lastStarLv,
						curStarLv = soulessenceItem.star
					};
					if (UIManager.GetPage("pageSoulEssenceUpgrade") is PageSoulEssenceUpgrade pageSoulEssenceUpgrade)
					{
						pageSoulEssenceUpgrade.ShowSoulEssenceStarUpSuccess(options);
					}
					else
					{
						UIManager.Open<PageUiStarGiftPop>(options);
					}
				}
			}
		});
	}

	public void req_lockSoulEssence(uint guid, bool bLock, OnNetMsgCallback callback = null)
	{
		CSSetLockSoulEssence cSSetLockSoulEssence = ProtoFactory.Get<CSSetLockSoulEssence>();
		cSSetLockSoulEssence.SetGuid(guid);
		cSSetLockSoulEssence.SetLock(bLock);
		NetManager.SendMessage(CSProtoIDType.CSProtoSetLockSoulEssence, cSSetLockSoulEssence, (int errorCode, object msgData) =>
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("soulessenceGuid", guid);
			luaOptions.table.Set("lock", bLock);
			callback?.Invoke(errorCode, luaOptions);
			if (errorCode == 0)
			{
				SoulessenceItem soulessenceItem = getsoulessenceItem((int)guid);
				if (soulessenceItem != null)
				{
					soulessenceItem.bLock = bLock;
				}
				EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.SoulEssenceLockStatusChange, VarList.Get().AddInt((int)guid).AddBool(bLock));
			}
		});
	}

	public void req_lockMultipleSoulEssences(uint[] guids, bool bLock, OnNetMsgCallback callback = null)
	{
		CSSetLockSoulEssence cSSetLockSoulEssence = ProtoFactory.Get<CSSetLockSoulEssence>();
		cSSetLockSoulEssence.guids = guids;
		cSSetLockSoulEssence.SetLock(bLock);
		NetManager.SendMessage(CSProtoIDType.CSProtoSetLockSoulEssence, cSSetLockSoulEssence, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
		});
	}

	public void rsp_syncSoulEssence(SoulEssenceBagInfo info, bool isEnterGame)
	{
		List<SoulEssence> soulessences = info.soulessences;
		uint[] delPos = info.delPos;
		uint[] cfgStoryIds = info.cfgStoryIds;
		List<uint> list = new List<uint>();
		bool flag = delPos != null && delPos.Length != 0;
		bool flag2 = false;
		if (soulessences != null)
		{
			foreach (SoulEssence item2 in soulessences)
			{
				int id = (int)item2.id;
				if (TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(id) != null)
				{
					if (getsoulessenceItem((int)item2.guid) == null)
					{
						AzurWorld.RedDotMgr.RegistRedDot($"SoulEssenceStory_{id}", CheckSoulEssenceStoryReddot);
						AzurWorld.RedDotMgr.RegistRedDot($"SoulEssenceBagTipStory_{id}", CheckSoulEssenceStoryReddot);
						AzurWorld.RedDotMgr.RegistRedDot($"SoulEssenceUpgrateDeatilStory_{id}", CheckSoulEssenceStoryReddot);
						AzurWorld.RedDotMgr.RegistRedDot($"SoulEssenceInfoDeatilStory_{id}", CheckSoulEssenceStoryReddot);
						AzurWorld.RedDotMgr.RegistRedDot($"SoulEssencePageHeroStory_{id}", CheckSoulEssenceStoryReddot);
					}
					if (getsoulessenceItem((int)item2.guid) == null)
					{
						flag2 = true;
						insertSoulEssenceData(item2);
						RegisterSoulEssenceItemRedDot((int)item2.guid);
					}
					else
					{
						list.Add(item2.guid);
						refreshSoulEssenceData(item2);
						RegisterSoulEssenceItemRedDot((int)item2.guid);
					}
				}
			}
		}
		if (delPos != null && delPos.Length != 0)
		{
			HashSet<uint> delSet = new HashSet<uint>();
			uint[] array = delPos;
			foreach (uint item in array)
			{
				delSet.Add(item);
			}
			if (soulEssenceMap != null)
			{
				foreach (uint item3 in delSet)
				{
					UnregisterSoulEssenceItemRedDot((int)item3);
					soulEssenceMap.Remove((int)item3);
				}
			}
			soulEssenceList.RemoveAll((SoulessenceItem soulessenceItem) => delSet.Contains((uint)soulessenceItem.guid));
		}
		if (cfgStoryIds != null && cfgStoryIds.Length != 0)
		{
			for (int num = 0; num < cfgStoryIds.Length; num++)
			{
				soulessenceStoryList.Add((int)cfgStoryIds[num]);
			}
		}
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.SoulEssenceChange, VarList.Get().AddBool(flag | flag2).AddObject(list));
		LuaShitManager.GetTable("L_ReddotStore").DoAction("onSoulessenceChange");
		if (!(flag | flag2))
		{
			return;
		}
		Dictionary<ulong, global::Azur.Gameplay.PlayerModule.HeroData> normalHero = AzurWorld.heroMgr.GetNormalHero();
		if (normalHero == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, global::Azur.Gameplay.PlayerModule.HeroData> item4 in normalHero)
		{
			if (item4.Value != null && item4.Value.configId != 0)
			{
				AzurWorld.RedDotMgr.MarkDirtyTree($"HeroWeapon_{item4.Key}");
			}
		}
	}

	public void req_decomposeSoulEssence(uint[] guids, OnNetMsgCallback callback = null)
	{
		CSDecomposeSoulEssence cSDecomposeSoulEssence = ProtoFactory.Get<CSDecomposeSoulEssence>();
		cSDecomposeSoulEssence.guids = guids;
		NetManager.SendMessage(CSProtoIDType.CSProtoDecomposeSoulEssence, cSDecomposeSoulEssence, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
			if (msgData is Rewards { rewards: not null } rewards)
			{
				TDWordsTable.GetValue("notice_soulessenceStore");
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				List<Lens.Gameplay.UI.CommonItem> list = DataUtil.ParseRewardConfig(rewards.rewards, needSort: true);
				for (int i = 0; i < list.Count; i++)
				{
					LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
					luaTable2.Set("itemtype", list.get_Item(i).itemType);
					luaTable2.Set("itemid", list.get_Item(i).itemId);
					luaTable2.Set("itemnum", list.get_Item(i).itemNum);
					luaTable.Set(i + 1, luaTable2);
				}
				LuaShitManager.GetTable("L_RewardManager").DoAction("showPage", luaTable, rewards.src);
			}
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.SoulEssenceDecomposeSuccess);
		});
	}

	private void RegisterSoulEssenceItemRedDot(int guid)
	{
		string soulEssenceItemRedDotKey = GetSoulEssenceItemRedDotKey(guid);
		if (AzurWorld.RedDotMgr.GetRedDot(soulEssenceItemRedDotKey) == null)
		{
			AzurWorld.RedDotMgr.RegistRedDot(soulEssenceItemRedDotKey, CheckSoulEssenceItemRedDotNew, isRefresh: true);
		}
	}

	private void UnregisterSoulEssenceItemRedDot(int guid)
	{
		AzurWorld.RedDotMgr.UnRegistRedDot(GetSoulEssenceItemRedDotKey(guid));
	}

	private string GetSoulEssenceItemRedDotKey(int guid)
	{
		return string.Format("{0}_{1}_{2}", "SoulEssence", AzurWorld.playerMgr.myPlayerId, guid);
	}

	private bool CheckSoulEssenceItemRedDotNew(RedDotNode node)
	{
		if (node == null || string.IsNullOrEmpty(node.name))
		{
			return false;
		}
		if (!BagNewRedDotSeenSet.TryParseGuid(node.name, out var guid))
		{
			return !PlayerPrefsUtility.HasKey(node.name);
		}
		return !SoulEssenceNewSeen.IsSeen(guid, node.name);
	}

	public void ClearAllSoulEssenceItemRedDots()
	{
		List<SoulessenceItem> list = getSoulEssenceList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (SoulessenceItem item in list)
		{
			if (item == null)
			{
				continue;
			}
			int guid = item.guid;
			if (SoulEssenceNewSeen.TryMark(guid))
			{
				flag = true;
				string soulEssenceItemRedDotKey = GetSoulEssenceItemRedDotKey(guid);
				if (AzurWorld.RedDotMgr.GetRedDot(soulEssenceItemRedDotKey) != null)
				{
					AzurWorld.RedDotMgr.RefreshRedDot(soulEssenceItemRedDotKey);
				}
			}
		}
		if (flag)
		{
			SoulEssenceNewSeen.Save();
		}
	}

	public string GetSoulEssenceStarUpRedDotKey(int guid)
	{
		return string.Format("{0}_{1}_{2}", "SoulEssenceStarUp", AzurWorld.playerMgr.myPlayerId, guid);
	}

	public int CountEligibleSoulEssenceStarUpMaterials(int targetGuid)
	{
		return GetSameNamePureSouls(targetGuid, bLocked: false).Count;
	}

	public bool CanSoulEssenceStarUp(int guid)
	{
		SoulessenceItem soulessenceItem = getsoulessenceItem(guid);
		if (soulessenceItem == null || soulessenceItem.star >= MaxStar)
		{
			return false;
		}
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulessenceItem.soulEssenceId);
		if (data.id == 0)
		{
			return false;
		}
		int soulessenceGradeItemId = GetSoulessenceGradeItemId(data);
		if (soulessenceGradeItemId > 0 && AzurWorld.BagMgr.getItemNumByItemId(soulessenceGradeItemId) > 0)
		{
			return true;
		}
		return CountEligibleSoulEssenceStarUpMaterials(guid) > 0;
	}

	private bool CheckSoulEssenceStarUpRedDot(RedDotNode node)
	{
		string[] array = node.name.Split('_');
		if (array.Length < 3 || !int.TryParse(array[^1], out var result))
		{
			return false;
		}
		return CanSoulEssenceStarUp(result);
	}

	public void EnsureSoulEssenceStarUpRedDot(int guid)
	{
		string soulEssenceStarUpRedDotKey = GetSoulEssenceStarUpRedDotKey(guid);
		if (AzurWorld.RedDotMgr.GetRedDot(soulEssenceStarUpRedDotKey) == null)
		{
			AzurWorld.RedDotMgr.RegistRedDot(soulEssenceStarUpRedDotKey, CheckSoulEssenceStarUpRedDot, isRefresh: true);
		}
		else
		{
			AzurWorld.RedDotMgr.RefreshRedDot(soulEssenceStarUpRedDotKey);
		}
	}

	public bool CheckSoulEssenceStoryReddot(RedDotNode node)
	{
		int num = int.Parse(node.name.Split('_')[1]);
		if (TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(num).story == 0)
		{
			return false;
		}
		List<int> storyLock = TDSoulessenceTable.GetStoryLock(num);
		if (storyLock.Count != 0 && !AzurWorld.ConditionMgr.CheckCond(storyLock))
		{
			return false;
		}
		return !isSoulessenceStoryPlayed(num);
	}
}
