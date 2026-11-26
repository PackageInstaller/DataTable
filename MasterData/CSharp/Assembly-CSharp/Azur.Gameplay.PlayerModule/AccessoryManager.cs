using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI.Utility;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using LitJson;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class AccessoryManager : BasePlay<EBagEvent>
{
	public class AccessoryHomogyIconData
	{
		public string level;

		public string levelIcon;

		public string levelBgIcon;

		public string levelColor;

		public string levelProgessColor;

		public string levelScoreValueLigth;
	}

	private sealed class AccessoryRecommendLogItem
	{
		public int id;

		public int pos;

		public List<int> equip;
	}

	public enum AccessorySubAttrType
	{
		Att = 1,
		Skill
	}

	public enum AccessoryType
	{
		Weapon = 1,
		Coat,
		Pants,
		Earring,
		Ring
	}

	public class AccessoryItem
	{
		public int guid;

		public int accessoryId;

		public int level;

		public int rarity;

		public ulong wearHero;

		public bool bLock;

		public uint grade;

		public int group;

		public float score;

		public List<SubInfo> infos;

		public bool del;

		public int maxValue;

		public uint quality;

		public List<(int itemType, int itemId, int itemNum)> decomposes;
	}

	public class SubInfo
	{
		public int type;

		public int key;

		public int val;

		public int quality;

		public int sort;
	}

	public class AccessoryAtt
	{
		public int groupId;

		public int attId;

		public float value;

		public string showName;

		public string desc;

		public int index;

		public int elemType;
	}

	public class SkillEntry
	{
		public int id;

		public int subAttrId;

		public int skillEntryId;

		public int skillLv;

		public string skillName;

		public string skillDesc;

		public bool bLock;

		public int previewSkillLv;

		public string iconPath;

		public int star;

		public int firstUnlockLevel;

		public int profession;
	}

	public class AccessoryAttPack
	{
		public AccessoryAtt elemAtt;

		public List<AccessoryAtt> mainAtt;

		public List<SkillEntry> subAtt;
	}

	public class SuitSkillDesc
	{
		public int index;

		public string desc;

		public bool active;
	}

	public class SuitDescData
	{
		public List<SuitSkillDesc> suit;

		public string name;
	}

	public class EquipListSuitBrief
	{
		public string txt_suitName;

		public string txt_suitValue;
	}

	public class AccessoryUpgradeData
	{
		public TDAccessoryUpgrade config;

		public int maxGrade;
	}

	public const int MAX_QUALITY_NUM = 5;

	private static readonly string[] s_accessoryHeadRankIcons = new string[4] { "UI/Atlas/CellIcon/tex_icon_iconbg_1.png", "UI/Atlas/CellIcon/tex_icon_iconbg_2.png", "UI/Atlas/CellIcon/tex_icon_iconbg_3.png", "UI/Atlas/CellIcon/tex_icon_iconbg_4.png" };

	private List<string> m_listQualityPath = new List<string> { "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_gary01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_green01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_blue01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_purple01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_gold01.png" };

	private static readonly AccessoryHomogyIconData[] s_accessoryHomogyIconDatas = new AccessoryHomogyIconData[6]
	{
		new AccessoryHomogyIconData
		{
			level = "C",
			levelIcon = "AccessoryHomology/tex_accessory_score_icon_pfc",
			levelBgIcon = "AccessoryHomology/tex_starlink_lens_bg_pf05",
			levelColor = "#83CFBB",
			levelProgessColor = "#59FFD4",
			levelScoreValueLigth = "AccessoryHomology/tex_accessory_score_icon_pfcbg"
		},
		new AccessoryHomogyIconData
		{
			level = "B",
			levelIcon = "AccessoryHomology/tex_accessory_score_icon_pfb",
			levelBgIcon = "AccessoryHomology/tex_starlink_lens_bg_pf04",
			levelColor = "#7595FF",
			levelProgessColor = "#6E9AFF",
			levelScoreValueLigth = "AccessoryHomology/tex_accessory_score_icon_pfabg"
		},
		new AccessoryHomogyIconData
		{
			level = "A",
			levelIcon = "AccessoryHomology/tex_accessory_score_icon_pfa",
			levelBgIcon = "AccessoryHomology/tex_starlink_lens_bg_pf04",
			levelColor = "#7595FF",
			levelProgessColor = "#6E9AFF",
			levelScoreValueLigth = "AccessoryHomology/tex_accessory_score_icon_pfabg"
		},
		new AccessoryHomogyIconData
		{
			level = "S",
			levelIcon = "AccessoryHomology/tex_accessory_score_icon_pfs",
			levelBgIcon = "AccessoryHomology/tex_starlink_lens_bg_pf03",
			levelColor = "#B873FF",
			levelProgessColor = "#EA88FF",
			levelScoreValueLigth = "AccessoryHomology/tex_accessory_score_icon_pfsbg"
		},
		new AccessoryHomogyIconData
		{
			level = "SS",
			levelIcon = "AccessoryHomology/tex_accessory_score_icon_pfss",
			levelBgIcon = "AccessoryHomology/tex_starlink_lens_bg_pf02",
			levelColor = "#FFD052",
			levelProgessColor = "#F4A320",
			levelScoreValueLigth = "AccessoryHomology/tex_accessory_score_icon_pfssbg"
		},
		new AccessoryHomogyIconData
		{
			level = "SSS",
			levelIcon = "AccessoryHomology/tex_accessory_score_icon_pfsss",
			levelBgIcon = "AccessoryHomology/tex_starlink_lens_bg_pf01",
			levelColor = "#FFD2EB",
			levelProgessColor = "#E9D67C",
			levelScoreValueLigth = "AccessoryHomology/tex_accessory_score_icon_pfsssbg"
		}
	};

	private BagNewRedDotSeenSet m_accessoryNewSeen;

	private readonly Dictionary<int, int> m_accessoryStarUpMaterialCounts = new Dictionary<int, int>(128);

	private bool m_accessoryStarUpMaterialsDirty = true;

	private bool m_accessoryStarUpRedDotsDirty = true;

	private uint m_accessoryStarUpRedDotRequirementsVersion;

	private Dictionary<int, AccessoryItem> accessoryMap;

	private List<int> accessoryGuidList;

	private int curSelectHeroUid;

	private RedDotNode m_root;

	private HashSet<int> m_accessoryStarUpSessionCleared;

	private BagNewRedDotSeenSet AccessoryNewSeen => m_accessoryNewSeen ?? (m_accessoryNewSeen = new BagNewRedDotSeenSet("AccessoryNewSeen_"));

	protected override void OnCreate()
	{
		base.OnCreate();
		accessoryMap = new Dictionary<int, AccessoryItem>();
		InvalidateAccessoryStarUpMaterials();
		accessoryGuidList = new List<int>();
		RegisterNetListener();
		RegisterReddot();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		accessoryMap.Clear();
		m_accessoryStarUpMaterialCounts.Clear();
		InvalidateAccessoryStarUpMaterials();
		m_accessoryStarUpSessionCleared?.Clear();
		accessoryGuidList.Clear();
		OnUnregisterEvents();
	}

	private void RegisterNetListener()
	{
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroNumChange, OnHeroNumChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroWearSoulessenceChange, OnHeroWearSoulEssenceChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroWearAccessoryChange, OnHeroWearAccessoryChange);
		EventAdapter<ESystemUnlockEvent>.GetInstance().Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChanged);
		ListenNetMsg(CSProtoIDType.CSProtoUpdateOrnament, OnSocket_CSProtoUpdateOrnament);
		ListenNetMsg(CSProtoIDType.CSProtoAllEquipOrnamentSync, OnSocket_CSProtoAllEquipOrnamentSync);
	}

	public void OnUnregisterEvents()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroNumChange, OnHeroNumChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroWearSoulessenceChange, OnHeroWearSoulEssenceChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroWearAccessoryChange, OnHeroWearAccessoryChange);
		EventAdapter<ESystemUnlockEvent>.GetInstance().Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChanged);
		CancelNetMsg(CSProtoIDType.CSProtoUpdateOrnament, OnSocket_CSProtoUpdateOrnament);
		CancelNetMsg(CSProtoIDType.CSProtoAllEquipOrnamentSync, OnSocket_CSProtoAllEquipOrnamentSync);
	}

	private void OnSocket_CSProtoUpdateOrnament(int errorCode, object msgData)
	{
		rsp_syncAccessoryBag(msgData as SCUpdateOrnament);
	}

	private void OnSocket_CSProtoAllEquipOrnamentSync(int errorCode, object msgData)
	{
		rsp_syncAccessoryBag_all(msgData as SCGetAllEquipOrnament);
	}

	public Dictionary<int, AccessoryItem> getHeroAccessory()
	{
		return accessoryMap;
	}

	public List<int> getAccessoryGuidList()
	{
		return accessoryGuidList;
	}

	public AccessoryItem getAccessory(int guid)
	{
		accessoryMap.TryGetValue(guid, out var value);
		return value;
	}

	public int getAccessoryTotalNum()
	{
		return accessoryGuidList.Count;
	}

	public bool getIsEquipped(int guid)
	{
		return getAccessory(guid).wearHero != 0;
	}

	public int getAccessoryMaxLevel(int accessoryId)
	{
		return TDAccessoryLevelTable.GetMaxLevelByAccessoryId(accessoryId);
	}

	public bool getIsMaxLevel(int guid)
	{
		AccessoryItem accessory = getAccessory(guid);
		if (accessory != null)
		{
			int accessoryMaxLevel = getAccessoryMaxLevel(accessory.accessoryId);
			return accessory.level >= accessoryMaxLevel;
		}
		return false;
	}

	public string getAccessoryHeadRankIcon(int rarity)
	{
		int num = rarity - 1;
		if (num < 0 || num >= s_accessoryHeadRankIcons.Length)
		{
			return null;
		}
		return s_accessoryHeadRankIcons[num];
	}

	public AccessoryHomogyIconData getAccessoryHomogyIconData(int id)
	{
		int num = id - 1;
		if (num < 0 || num >= s_accessoryHomogyIconDatas.Length)
		{
			return null;
		}
		return s_accessoryHomogyIconDatas[num];
	}

	public AccessoryAttPack getPackAtt(AccessoryItem serverData)
	{
		return getPackAtt(serverData, includeSkillDescription: true);
	}

	internal AccessoryAttPack getPackAtt(AccessoryItem serverData, bool includeSkillDescription)
	{
		return new AccessoryAttPack
		{
			elemAtt = GetElemAttByIdAndLv(serverData.accessoryId, serverData.level, serverData.quality),
			mainAtt = GetMainAttByIdAndLv(serverData.accessoryId, serverData.level, serverData.quality),
			subAtt = GetSubAttByIdAndGrade(serverData.accessoryId, (int)serverData.grade, includeSkillDescription)
		};
	}

	public AccessoryAttPack getPreviewPackAttByConfigId(int configId)
	{
		return getPreviewPackAttByConfigId(configId, includeSkillDescription: true);
	}

	internal AccessoryAttPack getPreviewPackAttByConfigId(int configId, bool includeSkillDescription)
	{
		return new AccessoryAttPack
		{
			elemAtt = GetElemAttByIdAndLv(configId, 0, 0u),
			mainAtt = GetMainAttByIdAndLv(configId, 0, 0u),
			subAtt = GetSubAttByIdAndGrade(configId, 0, includeSkillDescription)
		};
	}

	public AccessoryAtt GetElemAttByIdAndLv(int configId, int level, uint quality)
	{
		AccessoryAtt accessoryAtt = new AccessoryAtt();
		accessoryAtt.elemType = -1;
		int elementAttr = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(configId).elementAttr;
		if (elementAttr != 0)
		{
			List<TDAccessoryMain> tplsByGroupIdAndLevel = TDAccessoryMainTable.GetTplsByGroupIdAndLevel(elementAttr, level);
			if (tplsByGroupIdAndLevel == null || tplsByGroupIdAndLevel.Count == 0)
			{
				return accessoryAtt;
			}
			TDAccessoryMain tDAccessoryMain = tplsByGroupIdAndLevel.get_Item(0);
			int num = ((tDAccessoryMain.battleInfo.Count > 0) ? tDAccessoryMain.battleInfo.get_Item(0) : 0);
			float num2 = tDAccessoryMain.value;
			if (quality != 0)
			{
				num2 *= 1f + (float)TDBaseTable<TDAccessoryQualityTable, TDAccessoryQuality, int>.GetData((int)quality).value / 10000f;
			}
			accessoryAtt = new AccessoryAtt
			{
				groupId = tDAccessoryMain.groupId,
				attId = num,
				value = num2,
				showName = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(num).name.value,
				index = tDAccessoryMain.mainAttrId,
				elemType = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(num).elementType
			};
		}
		return accessoryAtt;
	}

	public List<AccessoryAtt> GetMainAttByIdAndLv(int configId, int level, uint quality)
	{
		List<AccessoryAtt> list = new List<AccessoryAtt>();
		foreach (TDAccessoryMain item in TDAccessoryMainTable.GetTplsByGroupIdAndLevel(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(configId).mainAttr, level))
		{
			int num = ((item.battleInfo.Count > 0) ? item.battleInfo.get_Item(0) : 0);
			float num2 = item.value;
			if (quality != 0)
			{
				num2 *= 1f + (float)TDBaseTable<TDAccessoryQualityTable, TDAccessoryQuality, int>.GetData((int)quality).value / 10000f;
			}
			list.Add(new AccessoryAtt
			{
				groupId = item.groupId,
				attId = num,
				value = num2,
				showName = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(num).name.value,
				index = item.mainAttrId,
				elemType = -1
			});
		}
		return list;
	}

	public List<SkillEntry> GetSubAttByIdAndGrade(int configId, int grade)
	{
		return GetSubAttByIdAndGrade(configId, grade, includeSkillDescription: true);
	}

	private List<SkillEntry> GetSubAttByIdAndGrade(int configId, int grade, bool includeSkillDescription)
	{
		List<SkillEntry> list = new List<SkillEntry>();
		List<TDAccessorySkillEntry> tplsByAccessoryIdAndStar = TDAccessorySkillEntryTable.GetTplsByAccessoryIdAndStar(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(configId).subAttr, grade);
		for (int i = 0; i < tplsByAccessoryIdAndStar.Count; i++)
		{
			TDSkillEntry tplBySkillEntryIdAndLv = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(tplsByAccessoryIdAndStar.get_Item(i).skillId, tplsByAccessoryIdAndStar.get_Item(i).skillLv);
			SkillEntry item = new SkillEntry
			{
				id = tplBySkillEntryIdAndLv.id,
				subAttrId = tplsByAccessoryIdAndStar.get_Item(i).subAttrId,
				skillEntryId = tplBySkillEntryIdAndLv.skillEntryId,
				skillLv = tplBySkillEntryIdAndLv.skillLv,
				skillName = tplBySkillEntryIdAndLv.skillName.value,
				skillDesc = (includeSkillDescription ? TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv) : null),
				bLock = (grade < tplsByAccessoryIdAndStar.get_Item(i).star),
				iconPath = tplBySkillEntryIdAndLv.icon[0],
				star = tplsByAccessoryIdAndStar.get_Item(i).star
			};
			list.Add(item);
		}
		list.Sort((SkillEntry x, SkillEntry y) => x.subAttrId.CompareTo(y.subAttrId));
		return list;
	}

	public AccessoryAttPack getPreviewStarSubAtt(int configId, int starLv)
	{
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(configId);
		if (data.id == 0)
		{
			MJLog.LogError("[AccessoryManager] getPackAttByConfigId: 配置不存在，configId={0}", configId);
			return new AccessoryAttPack
			{
				subAtt = new List<SkillEntry>()
			};
		}
		AccessoryAttPack accessoryAttPack = new AccessoryAttPack
		{
			subAtt = new List<SkillEntry>()
		};
		List<TDAccessorySkillEntry> tplsByAccessoryIdAndStar = TDAccessorySkillEntryTable.GetTplsByAccessoryIdAndStar(data.subAttr, starLv);
		if (tplsByAccessoryIdAndStar.Count == 0)
		{
			MJLog.LogError("获取AccessorySkillEntry表配置失败，请检查配置是否正确，configId:{0},star:{1}", configId, starLv);
			return accessoryAttPack;
		}
		for (int i = 0; i < tplsByAccessoryIdAndStar.Count; i++)
		{
			TDSkillEntry tplBySkillEntryIdAndLv = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(tplsByAccessoryIdAndStar.get_Item(i).skillId, tplsByAccessoryIdAndStar.get_Item(i).skillLv);
			if (tplBySkillEntryIdAndLv == null)
			{
				MJLog.LogError("skillEntryCfg，请检查配置是否正确，skillId:{0},skillLv:{1}", tplsByAccessoryIdAndStar.get_Item(i).skillId, tplsByAccessoryIdAndStar.get_Item(i).skillLv);
				return accessoryAttPack;
			}
			SkillEntry item = new SkillEntry
			{
				id = tplBySkillEntryIdAndLv.id,
				subAttrId = tplsByAccessoryIdAndStar.get_Item(i).subAttrId,
				skillEntryId = tplBySkillEntryIdAndLv.skillEntryId,
				skillLv = tplBySkillEntryIdAndLv.skillLv,
				skillName = tplBySkillEntryIdAndLv.skillName.value,
				skillDesc = TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv),
				bLock = (tplsByAccessoryIdAndStar.get_Item(i).star > starLv),
				iconPath = tplBySkillEntryIdAndLv.icon[0],
				star = tplsByAccessoryIdAndStar.get_Item(i).star,
				firstUnlockLevel = TDAccessorySkillEntryTable.GetFirstUnlockLevel(data.subAttr, tplsByAccessoryIdAndStar.get_Item(i).subAttrId)
			};
			accessoryAttPack.subAtt.Add(item);
		}
		accessoryAttPack.subAtt.Sort((SkillEntry x, SkillEntry y) => x.subAttrId.CompareTo(y.subAttrId));
		return accessoryAttPack;
	}

	public Dictionary<int, float> getMergeAttDic(AccessoryItem serverData)
	{
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		AccessoryAttPack packAtt = getPackAtt(serverData);
		if (packAtt.mainAtt != null)
		{
			foreach (AccessoryAtt item in packAtt.mainAtt)
			{
				if (!dictionary.ContainsKey(item.attId))
				{
					dictionary.set_Item(item.attId, 0f);
				}
				dictionary.get_Item(item.attId) += item.value;
			}
		}
		return dictionary;
	}

	public float LuaTryGetServerDataMergeAttrDicValue(int guid, int dictKey)
	{
		float value = 0f;
		AccessoryItem accessory = getAccessory(guid);
		if (accessory != null)
		{
			getMergeAttDic(accessory).TryGetValue(dictKey, out value);
		}
		return value;
	}

	public (Dictionary<int, Dictionary<int, int>> suitAtt, Dictionary<int, int> suitNum) _getActiveSuitAtt(List<AccessoryItem> serverDataList)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (AccessoryItem serverData in serverDataList)
		{
			if (serverData == null || serverData.accessoryId == 0)
			{
				continue;
			}
			int setId = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(serverData.accessoryId).setId;
			if (setId != 0)
			{
				if (!dictionary.ContainsKey(setId))
				{
					dictionary.set_Item(setId, 0);
				}
				dictionary.get_Item(setId)++;
			}
		}
		Dictionary<int, Dictionary<int, int>> dictionary2 = new Dictionary<int, Dictionary<int, int>>();
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			int key = item.Key;
			int value = item.Value;
			TDAccessorySet data = TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetData(key);
			if (data.id == 0)
			{
				continue;
			}
			List<List<int>> skill = data.skill;
			if (skill == null)
			{
				continue;
			}
			foreach (List<int> item2 in skill)
			{
				if (item2 == null || item2.Count < 2)
				{
					continue;
				}
				int num = item2.get_Item(0);
				int value2 = item2.get_Item(1);
				if (value >= num)
				{
					if (!dictionary2.ContainsKey(key))
					{
						dictionary2.set_Item(key, new Dictionary<int, int>());
					}
					dictionary2.get_Item(key).set_Item(num, value2);
				}
			}
		}
		return (suitAtt: dictionary2, suitNum: dictionary);
	}

	public SuitDescData getSuitDescByAccConfigId(int accessoryId)
	{
		int setId = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessoryId).setId;
		if (setId == 0)
		{
			return new SuitDescData
			{
				suit = new List<SuitSkillDesc>(),
				name = ""
			};
		}
		return getSuitDescBySuitId(setId);
	}

	public SuitDescData getSuitDescBySuitId(int suitId)
	{
		SuitDescData suitDescData = new SuitDescData
		{
			suit = new List<SuitSkillDesc>()
		};
		TDAccessorySet data = TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetData(suitId);
		List<List<int>> skill = data.skill;
		if (skill != null)
		{
			foreach (List<int> item in skill)
			{
				int num = item.get_Item(0);
				int skillId = item.get_Item(1);
				string format = TDWordsTable.GetValue("notice_accessory_setnumber").Replace("%s", "{0}");
				string desc = string.Concat(str1: TDSkillLevelTable.GetSkillDescribe(TDSkillLevelTable.GetIDBySkillAndLevel(skillId, 1)), str0: string.Format(format, num));
				suitDescData.suit.Add(new SuitSkillDesc
				{
					index = num,
					desc = desc
				});
			}
			suitDescData.suit.Sort((SuitSkillDesc a, SuitSkillDesc b) => a.index.CompareTo(b.index));
		}
		suitDescData.name = data.name.value;
		return suitDescData;
	}

	public List<EquipListSuitBrief> getEquipListSuitBrief(List<int> accessoryList)
	{
		List<AccessoryItem> list = new List<AccessoryItem>();
		foreach (int accessory2 in accessoryList)
		{
			if (accessory2 != 0)
			{
				AccessoryItem accessory = getAccessory(accessory2);
				if (accessory != null)
				{
					list.Add(accessory);
				}
			}
		}
		(Dictionary<int, Dictionary<int, int>> suitAtt, Dictionary<int, int> suitNum) tuple = _getActiveSuitAtt(list);
		Dictionary<int, Dictionary<int, int>> item = tuple.suitAtt;
		Dictionary<int, int> item2 = tuple.suitNum;
		List<EquipListSuitBrief> list2 = new List<EquipListSuitBrief>();
		foreach (KeyValuePair<int, Dictionary<int, int>> item3 in item)
		{
			int key = item3.Key;
			SuitDescData suitDescBySuitId = getSuitDescBySuitId(key);
			List<List<int>> skill = TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetData(key).skill;
			if (skill != null && skill.Count != 0)
			{
				List<int> list3 = skill.get_Item(skill.Count - 1);
				int num = ((list3 != null && list3.Count > 0) ? list3.get_Item(0) : 0);
				list2.Add(new EquipListSuitBrief
				{
					txt_suitName = suitDescBySuitId.name,
					txt_suitValue = $"【{item2.get_Item(key)}/{num}】"
				});
			}
		}
		return list2;
	}

	public string getShowLevelTxt(AccessoryItem serverData)
	{
		if (serverData == null)
		{
			return "";
		}
		if (serverData.level != 0)
		{
			return $"+{serverData.level}";
		}
		return "";
	}

	public int getAccessoryNum(uint accessoryId)
	{
		int num = 0;
		foreach (KeyValuePair<int, AccessoryItem> item in getHeroAccessory())
		{
			if (item.Value.accessoryId == accessoryId)
			{
				num++;
			}
		}
		return num;
	}

	public Dictionary<int, float> getAccessoryListAttDic(List<int> idList)
	{
		List<AccessoryItem> list = new List<AccessoryItem>();
		foreach (int id in idList)
		{
			AccessoryItem accessory = getAccessory(id);
			list.Add(accessory);
		}
		return _getAccessoryListAttDic(list);
	}

	public Dictionary<int, float> _getAccessoryListAttDic(List<AccessoryItem> serverDataList)
	{
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		foreach (AccessoryItem serverData in serverDataList)
		{
			if (serverData == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, float> item2 in getMergeAttDic(serverData))
			{
				if (!dictionary.ContainsKey(item2.Key))
				{
					dictionary.set_Item(item2.Key, 0f);
				}
				dictionary.get_Item(item2.Key) += item2.Value;
			}
		}
		Dictionary<int, Dictionary<int, int>> item = _getActiveSuitAtt(serverDataList).suitAtt;
		foreach (KeyValuePair<int, Dictionary<int, int>> item3 in item)
		{
			foreach (KeyValuePair<int, int> item4 in item3.Value)
			{
				int value = item4.Value;
				TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(value);
				if (data.id == 0 || data.skillType != 2)
				{
					continue;
				}
				TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(value, 1);
				if (string.IsNullOrEmpty(skillLevel.id))
				{
					continue;
				}
				int subSkillId = skillLevel.subSkillId;
				if (subSkillId <= 0)
				{
					continue;
				}
				TDSkillsubAttrup data2 = TDBaseTable<TDSkillsubAttrupTable, TDSkillsubAttrup, int>.GetData(subSkillId);
				if (data2.id <= 0)
				{
					continue;
				}
				foreach (KeyValuePair<int, float> attribute in data2.GetAttributeList())
				{
					if (!dictionary.ContainsKey(attribute.Key))
					{
						dictionary.set_Item(attribute.Key, 0f);
					}
					dictionary.get_Item(attribute.Key) += attribute.Value;
				}
			}
		}
		return dictionary;
	}

	public Dictionary<int, float> getAccessoryListAttDic_trial(List<uint> accessoryList)
	{
		List<AccessoryItem> list = new List<AccessoryItem>();
		foreach (uint accessory in accessoryList)
		{
			if (accessory == 0)
			{
				continue;
			}
			TDAccessoryInterim data = TDBaseTable<TDAccessoryInterimTable, TDAccessoryInterim, int>.GetData((int)accessory);
			if (data.id == 0)
			{
				continue;
			}
			AccessoryItem accessoryItem = new AccessoryItem
			{
				accessoryId = data.accessoryid,
				level = data.level,
				group = data.mainAttr,
				infos = new List<SubInfo>()
			};
			List<int> accessorysub = data.accessorysub;
			if (accessorysub != null)
			{
				foreach (int item in accessorysub)
				{
					TDAccessorySub data2 = TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>.GetData(item);
					if (data2.id != 0)
					{
						accessoryItem.infos.Add(new SubInfo
						{
							type = data2.type,
							key = data2.parameter,
							val = data2.maxValue,
							quality = 0
						});
					}
				}
			}
			list.Add(accessoryItem);
		}
		return _getAccessoryListAttDic(list);
	}

	public Dictionary<int, float> getAccessoryListAttDic_trial(List<TDHeroInterim.AccessorySetData> accessoryList)
	{
		List<AccessoryItem> list = new List<AccessoryItem>();
		if (accessoryList == null)
		{
			return _getAccessoryListAttDic(list);
		}
		foreach (TDHeroInterim.AccessorySetData accessory in accessoryList)
		{
			if (accessory.IsValid())
			{
				list.Add(new AccessoryItem
				{
					accessoryId = accessory.configId,
					level = accessory.level,
					grade = (uint)accessory.grade,
					quality = (uint)accessory.quality,
					infos = new List<SubInfo>()
				});
			}
		}
		return _getAccessoryListAttDic(list);
	}

	public List<int> getAccessoryGuidsById(uint accessoryId)
	{
		List<int> list = new List<int>();
		Dictionary<int, AccessoryItem> allInfo = getHeroAccessory();
		foreach (KeyValuePair<int, AccessoryItem> item in allInfo)
		{
			if (item.Value.accessoryId == accessoryId)
			{
				list.Add(item.Key);
			}
		}
		list.Sort((int a, int b) =>
		{
			AccessoryItem accessoryItem = allInfo.get_Item(a);
			AccessoryItem accessoryItem2 = allInfo.get_Item(b);
			return (accessoryItem.level == accessoryItem2.level) ? a.CompareTo(b) : accessoryItem.level.CompareTo(accessoryItem2.level);
		});
		return list;
	}

	public string _getColorfulValue(int configId, int attId, float attValue, int? quality)
	{
		int subAttr = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(configId).subAttr;
		if (subAttr == 0)
		{
			return "+" + TDBattleInfoTable.getShowTxt(attId, attValue);
		}
		int key = quality.GetValueOrDefault();
		if (!quality.HasValue)
		{
			TDAccessorySub? tplByGroupIdAndParameter = TDAccessorySubTable.GetTplByGroupIdAndParameter(subAttr, attId);
			if (tplByGroupIdAndParameter.HasValue)
			{
				int maxValue = tplByGroupIdAndParameter.Value.maxValue;
				int minValue = tplByGroupIdAndParameter.Value.minValue;
				float num = (float)(maxValue - minValue) / 5f;
				key = Mathf.Clamp(Mathf.FloorToInt((attValue - (float)minValue) / num), 0, 4);
			}
		}
		string showTxt = TDBattleInfoTable.getShowTxt(attId, attValue);
		string key2 = "+" + showTxt;
		string equipmentColorAst = TDBaseTable<TDRarityTable, TDRarity, int>.GetData(key).equipmentColorAst;
		string colorHtmlValue = GetColorHtmlValue(equipmentColorAst);
		return GameUtil.FillColor(key2, colorHtmlValue);
	}

	private string GetColorHtmlValue(string colorKey)
	{
		if (string.IsNullOrEmpty(colorKey))
		{
			return "#ffffff";
		}
		FieldInfo field = typeof(DataConst.ColorHtml).GetField(colorKey, BindingFlags.Static | BindingFlags.Public);
		if (field != null && field.FieldType == typeof(string))
		{
			return (string)field.GetValue(null);
		}
		return "#ffffff";
	}

	public SuitDescData getSuitDescWithActiveState(int suitId, ulong heroGuid)
	{
		SuitDescData suitDescBySuitId = getSuitDescBySuitId(suitId);
		if (heroGuid == 0L || suitDescBySuitId.suit == null || suitDescBySuitId.suit.Count == 0)
		{
			return suitDescBySuitId;
		}
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null)
		{
			return suitDescBySuitId;
		}
		List<AccessoryItem> list = new List<AccessoryItem>();
		foreach (int accessoryGuid in hero.accessoryGuidList)
		{
			if (accessoryGuid != 0)
			{
				AccessoryItem accessory = getAccessory(accessoryGuid);
				if (accessory != null)
				{
					list.Add(accessory);
				}
			}
		}
		int num = (_getActiveSuitAtt(list).suitNum.TryGetValue(suitId, out var value) ? value : 0);
		foreach (SuitSkillDesc item in suitDescBySuitId.suit)
		{
			item.active = num >= item.index;
		}
		return suitDescBySuitId;
	}

	public string getSuitContainsDesc(int suitId)
	{
		List<TDAccessory> tplListBySuitId = TDAccessoryTable.GetTplListBySuitId(suitId);
		List<string> list = new List<string>();
		foreach (TDAccessory item in tplListBySuitId)
		{
			list.Add(item.name.value);
		}
		string arg = string.Join("/", list);
		return string.Format(TDWordsTable.GetValue("ui_packageIncludes"), arg);
	}

	public int getCurSelectHeroUid()
	{
		return curSelectHeroUid;
	}

	public void setCurSelectHeroUid(int uid)
	{
		curSelectHeroUid = uid;
	}

	public bool HasEnoughInventorySpace()
	{
		return getAccessoryTotalNum() < TDGameTable.GetData("BAG_LIMIT_ACCESSORY").intVal;
	}

	public bool CheckInventorySpaceAndShowTip(Action onInventoryFullConfirm = null)
	{
		if (HasEnoughInventorySpace())
		{
			return true;
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_tips_accessorybag_full_cannot_dungeon");
		pageCommonTipParams.confirmCallback = onInventoryFullConfirm ?? new Action(OpenAccessoryBag);
		GameUtil.ShowCommonTip(pageCommonTipParams);
		return false;
	}

	private void OpenAccessoryBag()
	{
		PageBagOptions pageBagOptions = ClassManager.Get<PageBagOptions>();
		pageBagOptions.jumpType = 2;
		UIManager.Open("pageBag", pageBagOptions);
	}

	public bool CheckRewardBagLimit(List<CellBasicItemParams> rewardData)
	{
		Dictionary<DataConst.ResType, (int, Func<int>, Func<int>, DataConst.ResType[])> dictionary = new Dictionary<DataConst.ResType, (int, Func<int>, Func<int>, DataConst.ResType[])>();
		dictionary.set_Item(DataConst.ResType.accessory, (0, (Func<int>)(() => AzurWorld.AccessoryMgr.getAccessoryTotalNum()), (Func<int>)(() => TDGameTable.GetData("BAG_LIMIT_ACCESSORY").intVal), new DataConst.ResType[2]
		{
			DataConst.ResType.accessory,
			DataConst.ResType.customAccessory
		}));
		dictionary.set_Item(DataConst.ResType.soulessence, (0, (Func<int>)(() => AzurWorld.SoulEssenceMgr.getSoulEssenceListCount()), (Func<int>)(() => TDGameTable.GetData("BAG_LIMIT_SOULESSENCE").intVal), new DataConst.ResType[1] { DataConst.ResType.soulessence }));
		dictionary.set_Item(DataConst.ResType.petEgg, (0, (Func<int>)(() =>
		{
			LuaTable table = LuaShitManager.GetTable("L_PetStore");
			return (table != null) ? table.DoFunc<int>("getUnhatchEggNum") : 0;
		}), (Func<int>)(() => TDGameTable.GetData("BAG_LIMIT_SOULESSENCE").intVal), new DataConst.ResType[1] { DataConst.ResType.petEgg }));
		Dictionary<DataConst.ResType, (int, Func<int>, Func<int>, DataConst.ResType[])> dictionary2 = dictionary;
		HashSet<DataConst.ResType> hashSet = new HashSet<DataConst.ResType>();
		foreach (CellBasicItemParams rewardDatum in rewardData)
		{
			DataConst.ResType itemType = (DataConst.ResType)rewardDatum.itemType;
			foreach (KeyValuePair<DataConst.ResType, (int, Func<int>, Func<int>, DataConst.ResType[])> item in dictionary2)
			{
				if (Array.IndexOf(item.Value.Item4, itemType) >= 0)
				{
					dictionary2.set_Item(item.Key, (dictionary2.get_Item(item.Key).Item1 + 1, item.Value.Item2, item.Value.Item3, item.Value.Item4));
					hashSet.Add(item.Key);
					break;
				}
			}
		}
		foreach (DataConst.ResType item2 in hashSet)
		{
			(int, Func<int>, Func<int>, DataConst.ResType[]) tuple = dictionary2.get_Item(item2);
			if (tuple.Item2() + tuple.Item1 > tuple.Item3())
			{
				return true;
			}
		}
		return false;
	}

	public AccessoryUpgradeData getAccessoryUpgradeConfig(int rarity, int grade)
	{
		AccessoryUpgradeData accessoryUpgradeData = new AccessoryUpgradeData();
		List<TDAccessoryUpgrade> tplsByRarity = TDAccessoryUpgradeTable.GetTplsByRarity(rarity);
		foreach (TDAccessoryUpgrade item in tplsByRarity)
		{
			if (grade == item.grade)
			{
				accessoryUpgradeData.config = item;
				break;
			}
		}
		accessoryUpgradeData.maxGrade = tplsByRarity.get_Item(tplsByRarity.Count - 1).grade;
		return accessoryUpgradeData;
	}

	public List<SkillEntry> getHeroSubSkillEntry(ulong heroId, int compareGuidId = 0, bool ignoreLock = false)
	{
		Dictionary<int, SkillEntry> dictionary = new Dictionary<int, SkillEntry>();
		List<int> list = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroId).accessoryGuidList;
		foreach (int item in list)
		{
			AddAccessorySkillEntry(item, dictionary, isCompareValue: false);
		}
		foreach (KeyValuePair<int, SkillEntry> item2 in dictionary)
		{
			item2.Value.previewSkillLv = item2.Value.skillLv;
		}
		if (compareGuidId != 0)
		{
			AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(compareGuidId);
			if (accessory != null)
			{
				TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory.accessoryId);
				if (data != null)
				{
					int num = 0;
					if (data.type >= 1 && data.type <= list.Count)
					{
						num = list.get_Item(data.type - 1);
					}
					if (num != 0)
					{
						AddAccessorySkillEntry(num, dictionary, isCompareValue: true, -1);
					}
					AddAccessorySkillEntry(compareGuidId, dictionary, isCompareValue: true);
				}
				else
				{
					MJLog.LogError("获取对比饰品配置失败，accessoryId:{0}", accessory.accessoryId);
				}
			}
			else
			{
				MJLog.LogError("获取对比饰品数据失败，guid:{0}", compareGuidId);
			}
		}
		return (from x in dictionary.Values
			orderby x.previewSkillLv descending, x.id
			select x).ToList();
		void AddAccessorySkillEntry(int guid, Dictionary<int, SkillEntry> dataDict, bool isCompareValue, int delta = 1)
		{
			AccessoryItem accessory2 = AzurWorld.AccessoryMgr.getAccessory(guid);
			if (accessory2 != null)
			{
				TDAccessory data2 = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory2.accessoryId);
				int grade = (int)accessory2.grade;
				List<TDAccessorySkillEntry> tplsByAccessoryIdAndStar = TDAccessorySkillEntryTable.GetTplsByAccessoryIdAndStar(data2.subAttr, grade);
				if (tplsByAccessoryIdAndStar.Count == 0)
				{
					MJLog.LogError("获取AccessorySkillEntry表配置失败，请检查配置是否正确，configId:{0},star:{1}", data2.id, grade);
				}
				else
				{
					for (int i = 0; i < tplsByAccessoryIdAndStar.Count; i++)
					{
						TDSkillEntry tplBySkillEntryIdAndLv = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(tplsByAccessoryIdAndStar.get_Item(i).skillId, tplsByAccessoryIdAndStar.get_Item(i).skillLv);
						if (tplBySkillEntryIdAndLv == null)
						{
							MJLog.LogError("skillEntryCfg为空，请检查配置是否正确，skillId:{0},skillLv:{1}", tplsByAccessoryIdAndStar.get_Item(i).skillId, tplsByAccessoryIdAndStar.get_Item(i).skillLv);
						}
						else if (!ignoreLock || tplsByAccessoryIdAndStar.get_Item(i).star <= accessory2.grade)
						{
							if (!dataDict.TryGetValue(tplBySkillEntryIdAndLv.skillEntryId, out var value))
							{
								value = new SkillEntry
								{
									id = tplBySkillEntryIdAndLv.id,
									skillEntryId = tplBySkillEntryIdAndLv.skillEntryId,
									skillLv = 0,
									previewSkillLv = 0,
									skillName = tplBySkillEntryIdAndLv.skillName.value,
									skillDesc = TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv),
									bLock = (tplsByAccessoryIdAndStar.get_Item(i).star > accessory2.grade),
									iconPath = tplBySkillEntryIdAndLv.icon[0]
								};
								dataDict.set_Item(tplBySkillEntryIdAndLv.skillEntryId, value);
							}
							int num2 = tplBySkillEntryIdAndLv.skillLv * delta;
							if (isCompareValue)
							{
								value.previewSkillLv += num2;
								TDSkillEntry tplBySkillEntryIdAndLv2 = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(tplsByAccessoryIdAndStar.get_Item(i).skillId, value.previewSkillLv);
								value.skillDesc = TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv2);
							}
							else
							{
								value.skillLv += num2;
							}
						}
					}
				}
			}
		}
	}

	public LuaTable GetAccessoryDataToLua(int guid)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(guid);
		if (accessory == null)
		{
			return luaTable;
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory.accessoryId);
		if (data == null)
		{
			return luaTable;
		}
		if (data.position != 0)
		{
			luaTable.Set("positionIcon", TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(data.position).icon[0]);
		}
		if (data.elementAttr != 0)
		{
			int battleInfoByGroupId = TDAccessoryMainTable.GetBattleInfoByGroupId(data.elementAttr);
			if (battleInfoByGroupId != 0)
			{
				TDBattleInfo data2 = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(battleInfoByGroupId);
				if (data2 != null)
				{
					TDElementType data3 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(data2.elementType);
					int num = 2;
					if (data3 != null && data3.elementIcon != null && data3.elementIcon.Length > num)
					{
						luaTable.Set("elementIcon", data3.elementIcon[num]);
					}
				}
			}
		}
		if (accessory.quality != 0)
		{
			int quality = (int)accessory.quality;
			TDAccessoryQuality data4 = TDBaseTable<TDAccessoryQualityTable, TDAccessoryQuality, int>.GetData(quality);
			if (data4 != null)
			{
				if (data4.name != null)
				{
					luaTable.Set("txtQuality", data4.name.ToString());
				}
				int num2 = quality - 1;
				if (m_listQualityPath != null && num2 >= 0 && num2 < m_listQualityPath.Count)
				{
					luaTable.Set("accessoryQualityIcon", m_listQualityPath.get_Item(num2));
				}
			}
		}
		List<TDAccessoryUpgrade> tplsByRarity = TDAccessoryUpgradeTable.GetTplsByRarity(data.rarity);
		if (tplsByRarity != null && tplsByRarity.Count > 0)
		{
			luaTable.Set("maxStarNum", tplsByRarity.get_Item(tplsByRarity.Count - 1).grade);
			luaTable.Set("starNum", accessory.grade);
		}
		return luaTable;
	}

	public List<AccessoryItem> GetQuickEquipTargetList(ulong heroGuid, int accessoryType)
	{
		int configId = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid).configId;
		TDHero heroConfig = TDBaseTable<TDHeroTable, TDHero, int>.GetData(configId);
		List<AccessoryItem> list = getHeroAccessory().Values.Where((AccessoryItem accessory) =>
		{
			if (accessory == null)
			{
				return false;
			}
			if (accessory.wearHero != 0L && accessory.wearHero != heroGuid)
			{
				return false;
			}
			TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory.accessoryId);
			return !(data == null) && data.type == accessoryType;
		}).ToList();
		Dictionary<int, int> recommendMap = GetHeroRecommendAccessoryMap(heroGuid, accessoryType);
		list.Sort((AccessoryItem accessoryLeft, AccessoryItem accessoryRight) =>
		{
			int num = QueryRecommendPriority(accessoryLeft.accessoryId, recommendMap);
			int num2 = num.CompareTo(QueryRecommendPriority(accessoryRight.accessoryId, recommendMap));
			if (num2 != 0)
			{
				return num2;
			}
			if (num == int.MaxValue)
			{
				TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessoryLeft.accessoryId);
				TDAccessory data2 = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessoryRight.accessoryId);
				num2 = data2.rarity.CompareTo(data.rarity);
				if (num2 != 0)
				{
					return num2;
				}
				bool value = data.position == heroConfig.position;
				num2 = (data2.position == heroConfig.position).CompareTo(value);
				if (num2 != 0)
				{
					return num2;
				}
				num2 = QueryElementPriority(accessoryRight.accessoryId, heroConfig).CompareTo(QueryElementPriority(accessoryLeft.accessoryId, heroConfig));
				if (num2 != 0)
				{
					return num2;
				}
			}
			num2 = accessoryRight.level.CompareTo(accessoryLeft.level);
			if (num2 != 0)
			{
				return num2;
			}
			num2 = accessoryRight.grade.CompareTo(accessoryLeft.grade);
			if (num2 != 0)
			{
				return num2;
			}
			num2 = accessoryRight.quality.CompareTo(accessoryLeft.quality);
			return (num2 != 0) ? num2 : accessoryRight.accessoryId.CompareTo(accessoryLeft.accessoryId);
		});
		return list;
	}

	public Dictionary<int, int> GetHeroRecommendAccessoryMap(ulong heroGuid, int accessoryType)
	{
		List<TDAccessoryRecommend> dataByHeroConfigId = TDAccessoryRecommendTable.GetDataByHeroConfigId(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid).configId);
		dataByHeroConfigId.Sort((TDAccessoryRecommend x, TDAccessoryRecommend y) => y.lv.CompareTo(x.lv));
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int num = 0; num < dataByHeroConfigId.Count; num++)
		{
			Dictionary<int, int> dictionary2 = dictionary;
			dictionary2.set_Item(accessoryType switch
			{
				1 => dataByHeroConfigId.get_Item(num).recommend1, 
				2 => dataByHeroConfigId.get_Item(num).recommend2, 
				3 => dataByHeroConfigId.get_Item(num).recommend3, 
				4 => dataByHeroConfigId.get_Item(num).recommend4, 
				5 => dataByHeroConfigId.get_Item(num).recommend5, 
			}, num);
		}
		return dictionary;
	}

	private int QueryRecommendPriority(int value, Dictionary<int, int> priorityMap)
	{
		if (!priorityMap.TryGetValue(value, out var value2))
		{
			return int.MaxValue;
		}
		return value2;
	}

	private int QueryElementPriority(int accessoryId, TDHero heroData)
	{
		int battleInfoByGroupId = TDAccessoryMainTable.GetBattleInfoByGroupId(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessoryId).elementAttr);
		int num = ((battleInfoByGroupId > 0) ? TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(battleInfoByGroupId).elementType : 0);
		if (num == heroData.element)
		{
			return 2;
		}
		if (num == heroData.subElement)
		{
			return 1;
		}
		return 0;
	}

	private void RegisterReddot()
	{
		foreach (KeyValuePair<ulong, HeroData> item in AzurWorld.heroMgr.GetNormalHero())
		{
			AddRedot(item.Value);
		}
	}

	public void AddRedot(HeroData heroData)
	{
		if (heroData != null)
		{
			RedDotNode redDot = AzurWorld.RedDotMgr.GetRedDot($"HeroHead_{heroData.guid}");
			RedDotNode parent = AzurWorld.RedDotMgr.RegistRedDot($"HeroWeaponInFormation_{heroData.guid}", redDot, CheckHeroWeaponInFormationReddot);
			RedDotNode parent2 = AzurWorld.RedDotMgr.RegistRedDot($"HeroWeapon_{heroData.guid}", parent);
			for (int i = 1; i <= 5; i++)
			{
				AzurWorld.RedDotMgr.RegistRedDot($"HeroAccessorySlot_{heroData.guid}_{i}", parent2, CheckAccessorySlotReddot);
			}
			AzurWorld.RedDotMgr.RegistRedDot($"HeroSoulEssence_{heroData.guid}", parent2, CheckSoulEssenceReddot, isRefresh: true);
		}
	}

	public bool CheckHeroWeaponInFormationReddot(RedDotNode node)
	{
		ulong num = ulong.Parse(node.name.Split('_')[1]);
		if (num == 0L || AzurWorld.formationMgr == null)
		{
			return false;
		}
		Formation formation = AzurWorld.formationMgr.GetFormation(AzurWorld.formationMgr.GetCurFormationType());
		if (formation?.posData == null)
		{
			return false;
		}
		for (int i = 0; i < formation.posData.Count; i++)
		{
			if (formation.posData.get_Item(i) == num)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckAccessorySlotReddot(RedDotNode node)
	{
		ulong num = ulong.Parse(node.name.Split('_')[1]);
		int num2 = int.Parse(node.name.Split('_')[2]);
		bool result = false;
		HeroData hero = AzurWorld.heroMgr.GetHero(num);
		int index = num2 - 1;
		if (hero.accessoryGuidList.get_Item(index) != 0)
		{
			if (AzurWorld.IntegrateMgr?.SystemUnlockModule?.Check(251) != true)
			{
				return false;
			}
			return CanAccessoryStarUp(hero.accessoryGuidList.get_Item(index));
		}
		Dictionary<int, AccessoryItem> heroAccessory = AzurWorld.AccessoryMgr.getHeroAccessory();
		if (heroAccessory != null && heroAccessory.Count > 0)
		{
			foreach (KeyValuePair<int, AccessoryItem> item in heroAccessory)
			{
				TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(item.Value.accessoryId);
				if (data.rowOffset == 0)
				{
					MJLog.LogError("[AccessoryManager] accessory config missing when check slot reddot, heroGuid={0}, slot={1}, accessoryGuid={2}, accessoryId={3}", num, num2, item.Value.guid, item.Value.accessoryId);
					continue;
				}
				int type = data.type;
				if (num2 != type || item.Value.wearHero != 0L)
				{
					continue;
				}
				result = true;
				break;
			}
		}
		return result;
	}

	public bool CheckSoulEssenceReddot(RedDotNode node)
	{
		ulong heroGuid = ulong.Parse(node.name.Split('_')[1]);
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null || hero.soulEssenceGuid != 0)
		{
			return false;
		}
		bool result = false;
		Dictionary<int, SoulEssenceManager.SoulessenceItem> soulEssenceMap = AzurWorld.SoulEssenceMgr.getSoulEssenceMap();
		if (soulEssenceMap != null && soulEssenceMap.Count > 0)
		{
			foreach (KeyValuePair<int, SoulEssenceManager.SoulessenceItem> item in soulEssenceMap)
			{
				if (item.Value.wearHero == 0L)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private void OnSystemUnlockChanged(ESystemUnlockEvent evt, VarList args)
	{
		if (args != null && args.GetInt(0) == 251)
		{
			RefreshAllHeroWeaponReddot();
		}
	}

	private void OnHeroNumChange(EWorldEvent id, VarList args)
	{
		ulong heroGuid = args.GetUlong(0);
		AddRedot(AzurWorld.heroMgr.GetHero(heroGuid));
	}

	private void OnHeroWearSoulEssenceChange(EWorldEvent id, VarList args)
	{
		RefreshAllHeroWeaponReddot();
	}

	private void OnHeroWearAccessoryChange(EWorldEvent id, VarList args)
	{
		InvalidateAccessoryStarUpMaterials();
		RefreshAllHeroWeaponReddot();
	}

	private void RefreshAllHeroWeaponReddot()
	{
		if (AzurWorld.RedDotMgr == null)
		{
			return;
		}
		Dictionary<ulong, HeroData> normalHero = AzurWorld.heroMgr.GetNormalHero();
		if (normalHero == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, HeroData> item in normalHero)
		{
			HeroData value = item.Value;
			if (value != null && value.configId != 0)
			{
				AzurWorld.RedDotMgr.MarkDirtyTree($"HeroWeapon_{item.Key}");
			}
		}
	}

	public string getAccessoryRecommend(ulong heroGuid, int accessoryType)
	{
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null)
		{
			return string.Empty;
		}
		List<TDAccessoryRecommend> dataByHeroConfigId = TDAccessoryRecommendTable.GetDataByHeroConfigId(hero.configId);
		if (dataByHeroConfigId == null || dataByHeroConfigId.Count == 0)
		{
			return string.Empty;
		}
		List<AccessoryRecommendLogItem> list = new List<AccessoryRecommendLogItem>(dataByHeroConfigId.Count);
		foreach (TDAccessoryRecommend item in dataByHeroConfigId)
		{
			list.Add(new AccessoryRecommendLogItem
			{
				id = item.caseId,
				pos = accessoryType,
				equip = new List<int> { item.recommend1, item.recommend2, item.recommend3, item.recommend4, item.recommend5 }
			});
		}
		return JsonMapper.ToJson(list);
	}

	public void AddWeaponRecommendPoint(ulong heroGuid, int actType, int recommendType, string recommendList, List<int> equipList)
	{
		VarList args = VarList.Get() < heroGuid < actType < recommendType < recommendList < equipList;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EWeaponRecommend, args);
	}

	public void req_equipAccessory(ulong heroGuid, int accessoryGuid, OnNetMsgCallback callback = null)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetData(1003).words.value;
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		CSMoveOrnament msg = ProtoFactory.Get<CSMoveOrnament>();
		msg.SetHeroId(heroGuid);
		msg.SetOrnamentGuid((uint)accessoryGuid);
		Action func = () =>
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoMoveOrnament, msg, (int errorCode, object msgData) =>
			{
				callback?.Invoke(errorCode, msgData);
				EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.EquipAccessoryChange);
			});
		};
		AccessoryItem accessory = getAccessory(accessoryGuid);
		if (accessory != null && accessory.wearHero != 0L)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			string value2 = TDWordsTable.GetValue("notice_accessory_equipped");
			pageCommonTipParams.txtContent = value2;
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

	public void req_upgradeAccessory(uint accessoryGuid, int autoCount, OnNetMsgCallback callback = null)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetData(1013).words.value;
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		int count = 0;
		Uint32 @uint = ProtoFactory.Get<Uint32>();
		@uint.SetU32(accessoryGuid);
		for (int i = 0; i < autoCount; i++)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoUpgradeOrnament, @uint, (int errorCode, object msgData) =>
			{
				if (++count >= autoCount)
				{
					callback?.Invoke(errorCode, msgData);
					EventAdapter<EBagEvent>.instance?.DispatchEvent(EBagEvent.UpgradeAccessorySuccess);
				}
			});
		}
	}

	public void req_enhanceAccessory(uint accessoryId, uint op, OnNetMsgCallback callback = null)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetData(1008).words.value;
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		CSEnhanceOrnament cSEnhanceOrnament = ProtoFactory.Get<CSEnhanceOrnament>();
		cSEnhanceOrnament.SetGuid(accessoryId);
		cSEnhanceOrnament.SetOp(op);
		NetManager.SendMessage(CSProtoIDType.CSProtoEnhanceOrnament, cSEnhanceOrnament, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.HomologyAccessorySuccess);
		});
	}

	public void req_breakAccessory(uint accessoryId, uint op, OnNetMsgCallback callback = null)
	{
	}

	public void req_CSProtoAccessorySmeltOrnament(int buidGuid, uint[] accessoryGuidList, OnNetMsgCallback callback = null)
	{
		CSSmeltOrnament cSSmeltOrnament = ProtoFactory.Get<CSSmeltOrnament>();
		cSSmeltOrnament.ornamentGuids = accessoryGuidList;
		NetManager.SendMessage(CSProtoIDType.CSProtoSmeltOrnament, cSSmeltOrnament, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
			if (errorCode == 0 && msgData is Rewards rewards)
			{
				AzurWorld.RewardManager?.ShowReward(rewards, 3, fromShop: false, sort: true, needCombine: true);
			}
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.SmeltAccessoryChange);
		});
	}

	public void req_setLockAccessory(int accessoryGuid, bool bLock, OnNetMsgCallback callback = null)
	{
		CSSetLockOrnament cSSetLockOrnament = ProtoFactory.Get<CSSetLockOrnament>();
		cSSetLockOrnament.SetGuid((uint)accessoryGuid);
		cSSetLockOrnament.SetLock(bLock);
		NetManager.SendMessage(CSProtoIDType.CSProtoSetLockOrnament, cSSetLockOrnament, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
			if (errorCode == 0)
			{
				if (accessoryMap.TryGetValue(accessoryGuid, out var value) && value != null)
				{
					InvalidateAccessoryStarUpMaterials();
					value.bLock = bLock;
				}
				EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.AccessoryLockChange, VarList.Get().AddInt(accessoryGuid).AddBool(bLock));
			}
		});
	}

	public void req_removeAccessory(ulong heroId, uint type, bool remove_all, OnNetMsgCallback callback = null)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetData(1003).words.value;
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		CSRemoveOrnament cSRemoveOrnament = ProtoFactory.Get<CSRemoveOrnament>();
		cSRemoveOrnament.SetHeroId(heroId);
		cSRemoveOrnament.SetType(type);
		cSRemoveOrnament.SetRemoveAll(remove_all);
		NetManager.SendMessage(CSProtoIDType.CSProtoRemoveOrnament, cSRemoveOrnament, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.RemoveEquipAccessory);
		});
	}

	public void req_quickWearAccessory(CSQuickWear data, uint type, OnNetMsgCallback callback = null)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_accessoryStore"));
			return;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoQuickWear, data, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
			_ = data.soulessenceGuid;
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.SoulEssenceSwitch);
			if (data.ornamentGuids != null)
			{
				EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.EquipAccessoryChange);
			}
		});
	}

	public void rsp_syncAccessoryBag_all(SCGetAllEquipOrnament data)
	{
		if (data != null)
		{
			syncAccessoryBag(data.ornaments, isSync: false);
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.AccessoryAllSync);
			RefreshAllHeroWeaponReddot();
		}
	}

	public void rsp_syncAccessoryBag(SCUpdateOrnament data)
	{
		if (data == null)
		{
			return;
		}
		(bool haveChange, List<int> changGuidList) tuple = syncAccessoryBag(data.ornaments, isSync: true);
		bool item = tuple.haveChange;
		List<int> item2 = tuple.changGuidList;
		bool flag = false;
		if (data.guids != null && data.guids.Length != 0)
		{
			flag = true;
			InvalidateAccessoryStarUpMaterials();
			uint[] guids = data.guids;
			foreach (uint num in guids)
			{
				if (accessoryMap.ContainsKey((int)num))
				{
					UnregisterAccessoryItemRedDot((int)num);
					accessoryMap.Remove((int)num);
				}
			}
		}
		for (int num2 = accessoryGuidList.Count - 1; num2 >= 0; num2--)
		{
			if (!accessoryMap.ContainsKey(accessoryGuidList.get_Item(num2)))
			{
				accessoryGuidList.RemoveAt(num2);
			}
		}
		bool flag2 = flag | item;
		bool flag3 = item2 != null && item2.Count > 0;
		if (flag2 | flag3)
		{
			InvalidateAccessoryStarUpMaterials();
			RefreshAllHeroWeaponReddot();
		}
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.AccessoryPartChange, VarList.Get().AddBool(flag2).AddObject(item2));
	}

	private (bool haveChange, List<int> changGuidList) syncAccessoryBag(List<Ornament> list, bool isSync)
	{
		bool flag = false;
		bool flag2 = false;
		List<int> list2 = new List<int>();
		if (list == null)
		{
			return (haveChange: false, changGuidList: list2);
		}
		InvalidateAccessoryStarUpMaterials();
		foreach (Ornament item in list)
		{
			if (isSync && !accessoryMap.ContainsKey((int)item.guid))
			{
				LuaShitManager.L_ReddotManager.DoAction("markNew", "JewelNew_%s", item.guid);
			}
			if (item.del)
			{
				if (accessoryMap.ContainsKey((int)item.guid))
				{
					UnregisterAccessoryItemRedDot((int)item.guid);
					accessoryMap.Remove((int)item.guid);
					flag = true;
				}
				continue;
			}
			list2.Add((int)item.guid);
			bool flag3 = accessoryMap.TryGetValue((int)item.guid, out var value);
			AccessoryItem accessoryItem = (flag3 ? value : new AccessoryItem());
			accessoryItem.guid = (int)item.guid;
			accessoryItem.rarity = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData((int)item.id).rarity;
			accessoryItem.accessoryId = (int)item.id;
			accessoryItem.level = (int)item.lv;
			accessoryItem.wearHero = item.wearHero;
			accessoryItem.bLock = item.@lock;
			accessoryItem.grade = item.grade;
			accessoryItem.group = (int)item.group;
			accessoryItem.del = item.del;
			accessoryItem.score = item.score;
			accessoryItem.quality = item.quality;
			if (item.infos != null && item.infos.Count > 0)
			{
				accessoryItem.infos = new List<SubInfo>();
				foreach (OrnamentSecondAttr info in item.infos)
				{
					if (info != null)
					{
						accessoryItem.infos.Add(new SubInfo
						{
							type = (int)info.type,
							key = info.key,
							val = info.val,
							sort = (int)info.sort
						});
					}
				}
				accessoryItem.infos.Sort((SubInfo a, SubInfo b) => a.sort.CompareTo(b.sort));
			}
			if (item.decomposes != null && item.decomposes.Count > 0)
			{
				accessoryItem.decomposes = new List<(int, int, int)>();
				foreach (RewardItemInfo decompose in item.decomposes)
				{
					if (decompose != null)
					{
						accessoryItem.decomposes.Add(((int)decompose.itemType, (int)decompose.itemId, (int)decompose.itemNum));
					}
				}
			}
			if (!flag3)
			{
				flag2 = true;
				accessoryMap.set_Item((int)item.guid, accessoryItem);
				accessoryGuidList.Add((int)item.guid);
			}
		}
		for (int num = accessoryGuidList.Count - 1; num >= 0; num--)
		{
			if (!accessoryMap.ContainsKey(accessoryGuidList.get_Item(num)))
			{
				accessoryGuidList.RemoveAt(num);
			}
		}
		InvalidateAccessoryStarUpMaterials();
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			int num3 = list2.get_Item(num2);
			if (accessoryMap.ContainsKey(num3))
			{
				RegisterAccessoryItemRedDot(num3);
			}
		}
		if (flag2)
		{
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.AccessoryHaveAdd);
		}
		return (haveChange: flag | flag2, changGuidList: list2);
	}

	private void RegisterAccessoryItemRedDot(int guid)
	{
		string accessoryItemRedDotKey = GetAccessoryItemRedDotKey(guid);
		if (AzurWorld.RedDotMgr.GetRedDot(accessoryItemRedDotKey) == null)
		{
			AzurWorld.RedDotMgr.RegistRedDot(accessoryItemRedDotKey, CheckAccessoryItemRedDotNew, isRefresh: true);
		}
		EnsureAccessoryStarUpRedDot(guid);
	}

	private void UnregisterAccessoryItemRedDot(int guid)
	{
		AzurWorld.RedDotMgr.UnRegistRedDot(GetAccessoryItemRedDotKey(guid));
		AzurWorld.RedDotMgr.UnRegistRedDot(GetAccessoryStarUpRedDotKey(guid));
		AzurWorld.RedDotMgr.UnRegistRedDot(GetAccessoryEquipListStarUpRedDotKey(guid));
		AzurWorld.RedDotMgr.UnRegistRedDot(GetAccessoryEquipListRedDotKey(guid));
	}

	private string GetAccessoryItemRedDotKey(int guid)
	{
		return string.Format("{0}_{1}_{2}", "Accessory", AzurWorld.playerMgr.myPlayerId, guid);
	}

	public string GetAccessoryStarUpRedDotKey(int guid)
	{
		return string.Format("{0}_{1}_{2}", "AccessoryStarUp", AzurWorld.playerMgr.myPlayerId, guid);
	}

	public string GetAccessoryEquipListRedDotKey(int guid)
	{
		return string.Format("{0}_{1}_{2}", "AccessoryEquipList", AzurWorld.playerMgr.myPlayerId, guid);
	}

	public string GetAccessoryEquipListStarUpRedDotKey(int guid)
	{
		return string.Format("{0}_{1}_{2}", "AccessoryEquipListStarUp", AzurWorld.playerMgr.myPlayerId, guid);
	}

	public string GetAccessoryStarUpTabRedDotKey(int accessoryType)
	{
		return string.Format("{0}_{1}_{2}", "AccessoryStarUpTab", AzurWorld.playerMgr.myPlayerId, accessoryType);
	}

	private bool CheckAccessoryItemRedDotNew(RedDotNode node)
	{
		if (node == null || string.IsNullOrEmpty(node.name))
		{
			return false;
		}
		if (!BagNewRedDotSeenSet.TryParseGuid(node.name, out var guid))
		{
			return !PlayerPrefsUtility.HasKey(node.name);
		}
		return !AccessoryNewSeen.IsSeen(guid, node.name);
	}

	private void InvalidateAccessoryStarUpMaterials()
	{
		m_accessoryStarUpMaterialsDirty = true;
		m_accessoryStarUpRedDotsDirty = true;
	}

	private static bool IsEligibleStarUpMaterial(AccessoryItem item)
	{
		if (item != null && item.wearHero == 0L && !item.bLock)
		{
			return item.grade == 0;
		}
		return false;
	}

	private void EnsureAccessoryStarUpMaterialCounts()
	{
		if (!m_accessoryStarUpMaterialsDirty)
		{
			return;
		}
		m_accessoryStarUpMaterialCounts.Clear();
		if (accessoryMap != null)
		{
			foreach (KeyValuePair<int, AccessoryItem> item in accessoryMap)
			{
				AccessoryItem value = item.Value;
				if (IsEligibleStarUpMaterial(value))
				{
					m_accessoryStarUpMaterialCounts.TryGetValue(value.accessoryId, out var value2);
					m_accessoryStarUpMaterialCounts.set_Item(value.accessoryId, value2 + 1);
				}
			}
		}
		m_accessoryStarUpMaterialsDirty = false;
	}

	private static bool TryGetAccessoryRedDotValue(RedDotNode node, out int value)
	{
		value = 0;
		if (node == null || string.IsNullOrEmpty(node.name))
		{
			return false;
		}
		int num = node.name.IndexOf('_');
		int num2 = node.name.LastIndexOf('_');
		if (num >= 0 && num2 > num)
		{
			return int.TryParse(node.name.AsSpan(num2 + 1), out value);
		}
		return false;
	}

	private bool CheckAccessoryStarUpRedDot(RedDotNode node)
	{
		if (!TryGetAccessoryRedDotValue(node, out var value))
		{
			return false;
		}
		AccessoryItem accessory = getAccessory(value);
		if (accessory != null && accessory.wearHero != 0L)
		{
			return CanAccessoryStarUp(value);
		}
		return false;
	}

	public void EnsureAccessoryStarUpRedDot(int guid)
	{
		AzurWorld.RedDotMgr.RegistRedDot(GetAccessoryStarUpRedDotKey(guid), CheckAccessoryStarUpRedDot, isRefresh: true, 251);
	}

	public int CountEligibleStarUpMaterials(int accessoryId, int excludeGuid)
	{
		if (accessoryMap == null || accessoryMap.Count == 0)
		{
			return 0;
		}
		EnsureAccessoryStarUpMaterialCounts();
		m_accessoryStarUpMaterialCounts.TryGetValue(accessoryId, out var value);
		AccessoryItem accessory = getAccessory(excludeGuid);
		if (accessory != null && accessory.accessoryId == accessoryId && IsEligibleStarUpMaterial(accessory))
		{
			return value - 1;
		}
		return value;
	}

	public bool CanAccessoryStarUp(int guid)
	{
		AccessoryItem accessory = getAccessory(guid);
		if (accessory == null)
		{
			return false;
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory.accessoryId);
		if (data.id == 0)
		{
			return false;
		}
		int nextGrade = (int)(accessory.grade + 1);
		if (!TDAccessoryUpgradeTable.TryGetStarUpMaterialRequirement(data.rarity, nextGrade, out var count))
		{
			return false;
		}
		return CountEligibleStarUpMaterials(accessory.accessoryId, guid) >= count;
	}

	private bool IsAccessoryStarUpSessionCleared(int guid)
	{
		if (m_accessoryStarUpSessionCleared != null)
		{
			return m_accessoryStarUpSessionCleared.Contains(guid);
		}
		return false;
	}

	private bool CheckAccessoryEquipListStarUpRedDot(RedDotNode node)
	{
		if (!TryGetAccessoryRedDotValue(node, out var value))
		{
			return false;
		}
		AccessoryItem accessory = getAccessory(value);
		if (accessory != null && accessory.wearHero != 0L)
		{
			return CanAccessoryStarUp(value);
		}
		return false;
	}

	private bool CheckAccessoryStarUpTabRedDot(RedDotNode node)
	{
		if (TryGetAccessoryRedDotValue(node, out var value))
		{
			return HasAccessoryStarUpRedDotByType(value);
		}
		return false;
	}

	public bool HasAccessoryStarUpRedDotByType(int accessoryType)
	{
		if (accessoryType <= 0 || accessoryMap == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, AccessoryItem> item in accessoryMap)
		{
			AccessoryItem value = item.Value;
			if (value != null && value.wearHero != 0L)
			{
				TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(value.accessoryId);
				if (data.id != 0 && data.type == accessoryType && CanAccessoryStarUp(value.guid))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void EnsureAccessoryEquipListRedDot(int guid)
	{
		string accessoryEquipListRedDotKey = GetAccessoryEquipListRedDotKey(guid);
		string accessoryItemRedDotKey = GetAccessoryItemRedDotKey(guid);
		string accessoryEquipListStarUpRedDotKey = GetAccessoryEquipListStarUpRedDotKey(guid);
		RedDotNode parent = AzurWorld.RedDotMgr.GetRedDot(accessoryEquipListRedDotKey) ?? AzurWorld.RedDotMgr.RegistRedDot(accessoryEquipListRedDotKey);
		AzurWorld.RedDotMgr.RegistRedDot(accessoryItemRedDotKey, parent, CheckAccessoryItemRedDotNew, isRefresh: true);
		AzurWorld.RedDotMgr.RegistRedDot(accessoryEquipListStarUpRedDotKey, parent, CheckAccessoryEquipListStarUpRedDot, isRefresh: true, 251);
		AzurWorld.RedDotMgr.RefreshRedDot(accessoryEquipListRedDotKey);
	}

	public void EnsureAccessoryStarUpTabRedDot(int accessoryType)
	{
		if (accessoryType > 0)
		{
			string accessoryStarUpTabRedDotKey = GetAccessoryStarUpTabRedDotKey(accessoryType);
			if (AzurWorld.RedDotMgr.GetRedDot(accessoryStarUpTabRedDotKey) == null)
			{
				AzurWorld.RedDotMgr.RegistRedDot(accessoryStarUpTabRedDotKey, CheckAccessoryStarUpTabRedDot, isRefresh: true, 251);
			}
			else
			{
				AzurWorld.RedDotMgr.RefreshRedDot(accessoryStarUpTabRedDotKey);
			}
		}
	}

	public void ResetAccessoryStarUpSession()
	{
		if (m_accessoryStarUpRedDotsDirty || m_accessoryStarUpRedDotRequirementsVersion != TDAccessoryUpgradeTable.StarUpRequirementsVersion)
		{
			m_accessoryStarUpSessionCleared?.Clear();
			RefreshAccessoryStarUpRelatedRedDots();
		}
		else
		{
			if (m_accessoryStarUpSessionCleared == null || m_accessoryStarUpSessionCleared.Count == 0)
			{
				return;
			}
			List<int> list = ListPool2<int>.Get();
			HashSet<int> hashSet = HashSetPool2<int>.Get();
			try
			{
				list.AddRange(m_accessoryStarUpSessionCleared);
				m_accessoryStarUpSessionCleared.Clear();
				for (int i = 0; i < list.Count; i++)
				{
					int guid = list.get_Item(i);
					AzurWorld.RedDotMgr.RefreshRedDot(GetAccessoryEquipListStarUpRedDotKey(guid));
					AccessoryItem accessory = getAccessory(guid);
					if (accessory != null)
					{
						TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory.accessoryId);
						if (data.id != 0)
						{
							hashSet.Add(data.type);
						}
					}
				}
				foreach (int item in hashSet)
				{
					AzurWorld.RedDotMgr.RefreshRedDot(GetAccessoryStarUpTabRedDotKey(item));
				}
			}
			finally
			{
				HashSetPool2<int>.Release(hashSet);
				ListPool2<int>.Release(list);
			}
		}
	}

	public void MarkAccessoryStarUpSessionCleared(int guid)
	{
		if (guid <= 0)
		{
			return;
		}
		if (m_accessoryStarUpSessionCleared == null)
		{
			m_accessoryStarUpSessionCleared = new HashSet<int>();
		}
		if (!m_accessoryStarUpSessionCleared.Add(guid))
		{
			return;
		}
		AzurWorld.RedDotMgr.RefreshRedDot(GetAccessoryEquipListStarUpRedDotKey(guid));
		AccessoryItem accessory = getAccessory(guid);
		if (accessory != null)
		{
			TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory.accessoryId);
			if (data.id != 0)
			{
				AzurWorld.RedDotMgr.RefreshRedDot(GetAccessoryStarUpTabRedDotKey(data.type));
			}
		}
	}

	public void MarkAccessoryStarUpSessionClearedByType(int accessoryType)
	{
		if (accessoryType <= 0 || accessoryMap == null)
		{
			return;
		}
		if (m_accessoryStarUpSessionCleared == null)
		{
			m_accessoryStarUpSessionCleared = new HashSet<int>();
		}
		bool flag = false;
		foreach (KeyValuePair<int, AccessoryItem> item in accessoryMap)
		{
			AccessoryItem value = item.Value;
			if (value != null)
			{
				TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(value.accessoryId);
				if (data.id != 0 && data.type == accessoryType && m_accessoryStarUpSessionCleared.Add(value.guid))
				{
					flag = true;
					AzurWorld.RedDotMgr.RefreshRedDot(GetAccessoryEquipListStarUpRedDotKey(value.guid));
				}
			}
		}
		if (flag)
		{
			AzurWorld.RedDotMgr.RefreshRedDot(GetAccessoryStarUpTabRedDotKey(accessoryType));
		}
	}

	private void RefreshExistingAccessoryRedDot(string key)
	{
		AzurWorld.RedDotMgr.GetRedDot(key)?.RefreshState();
	}

	private void RefreshAccessoryStarUpRelatedRedDots()
	{
		if (accessoryMap == null)
		{
			return;
		}
		m_accessoryStarUpRedDotRequirementsVersion = TDAccessoryUpgradeTable.StarUpRequirementsVersion;
		m_accessoryStarUpRedDotsDirty = false;
		HashSet<int> hashSet = HashSetPool2<int>.Get();
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		string text = string.Format("{0}_{1}_", "AccessoryStarUp", myPlayerId);
		string text2 = string.Format("{0}_{1}_", "AccessoryEquipListStarUp", myPlayerId);
		string text3 = string.Format("{0}_{1}_", "Accessory", myPlayerId);
		try
		{
			foreach (KeyValuePair<int, AccessoryItem> item in accessoryMap)
			{
				AccessoryItem value = item.Value;
				if (value != null)
				{
					string text4 = value.guid.ToString();
					RefreshExistingAccessoryRedDot(text + text4);
					RefreshExistingAccessoryRedDot(text2 + text4);
					RefreshExistingAccessoryRedDot(text3 + text4);
					TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(value.accessoryId);
					if (data.id != 0 && hashSet.Add(data.type))
					{
						RefreshExistingAccessoryRedDot(GetAccessoryStarUpTabRedDotKey(data.type));
					}
				}
			}
			RefreshAllHeroWeaponReddot();
		}
		finally
		{
			HashSetPool2<int>.Release(hashSet);
		}
	}

	public void RefreshAccessoryStarUpRedDots()
	{
		InvalidateAccessoryStarUpMaterials();
		RefreshAccessoryStarUpRelatedRedDots();
	}

	public void ClearAccessoryItemRedDotsByType(int accessoryType = 0)
	{
		if (accessoryMap == null || accessoryMap.Count == 0)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		bool flag = false;
		foreach (KeyValuePair<int, AccessoryItem> item in accessoryMap)
		{
			AccessoryItem value = item.Value;
			if (value == null)
			{
				continue;
			}
			int num = 0;
			if (accessoryType > 0)
			{
				TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(value.accessoryId);
				if (data.id == 0 || data.type != accessoryType)
				{
					continue;
				}
				num = data.type;
			}
			else
			{
				TDAccessory data2 = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(value.accessoryId);
				if (data2.id != 0)
				{
					num = data2.type;
				}
			}
			int guid = value.guid;
			if (AccessoryNewSeen.TryMark(guid))
			{
				flag = true;
				string accessoryItemRedDotKey = GetAccessoryItemRedDotKey(guid);
				if (AzurWorld.RedDotMgr.GetRedDot(accessoryItemRedDotKey) != null)
				{
					AzurWorld.RedDotMgr.RefreshRedDot(accessoryItemRedDotKey);
				}
				string accessoryEquipListRedDotKey = GetAccessoryEquipListRedDotKey(guid);
				if (AzurWorld.RedDotMgr.GetRedDot(accessoryEquipListRedDotKey) != null)
				{
					AzurWorld.RedDotMgr.RefreshRedDot(accessoryEquipListRedDotKey);
				}
			}
			if (num > 0)
			{
				hashSet.Add(num);
			}
		}
		if (flag)
		{
			AccessoryNewSeen.Save();
		}
		foreach (int item2 in hashSet)
		{
			AzurWorld.RedDotMgr.RefreshRedDot(GetAccessoryStarUpTabRedDotKey(item2));
		}
	}

	public void rsp_OrnamentGradeUp(int targetGuid, LuaTable materialGuids, OnNetMsgCallback callback = null)
	{
		List<uint> list = new List<uint>();
		LuaTable luaTable = materialGuids.Get<LuaTable>("costList");
		for (int i = 0; i < luaTable.Length; i++)
		{
			int num = i + 1;
			int item = luaTable.Get<int>(num);
			list.Add((uint)item);
		}
		CSOrnamentGradeUp cSOrnamentGradeUp = ProtoFactory.Get<CSOrnamentGradeUp>();
		cSOrnamentGradeUp.targetGuid = (uint)targetGuid;
		cSOrnamentGradeUp.materialGuids = list.ToArray();
		NetManager.SendMessage(CSProtoIDType.CSProtoOrnamentGradeUp, cSOrnamentGradeUp, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.AccessoryOrnamentGradeUp);
		});
	}

	public void rsp_OrnamentInherit(int targetGuid, int sourceGuid, OnNetMsgCallback callback = null)
	{
		CSOrnamentInherit cSOrnamentInherit = ProtoFactory.Get<CSOrnamentInherit>();
		cSOrnamentInherit.targetQualityGuid = (uint)targetGuid;
		cSOrnamentInherit.sourceQualityGuid = (uint)sourceGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoOrnamentInherit, cSOrnamentInherit, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
			EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.AccessoryOrnamentInherit);
		});
	}
}
