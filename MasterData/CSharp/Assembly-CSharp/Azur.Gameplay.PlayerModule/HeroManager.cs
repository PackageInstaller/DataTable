using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Manager.Reward;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using ProtoBuf;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class HeroManager : BasePlay<EHeroEvent>
{
	private List<ulong[]> m_heroFavorAbilityChangeCache = new List<ulong[]>();

	private Dictionary<ulong, HeroPreviewData> m_previewHeroList = new Dictionary<ulong, HeroPreviewData>();

	private Dictionary<ulong, HeroPreviewData> m_previewHeroListMaxLevel = new Dictionary<ulong, HeroPreviewData>();

	private EHeroModuleType m_selModuleName;

	private IEventDispatcher<EGameFlowEvent>.Listener m_cutWorldCompleteHandler;

	private List<TDElementType> m_ElementList = new List<TDElementType>();

	private const int HeroGradeReddotItemCount = 6;

	private const uint CharDataTypeStory = 1u;

	private const uint CharDataTypeVoice = 2u;

	private const uint CharDataTypeDrama = 3u;

	private static readonly uint[] CharDataTypes = new uint[3] { 1u, 2u, 3u };

	private Dictionary<ulong, HeroData> m_tmpHeros = new Dictionary<ulong, HeroData>();

	protected override void OnCreate()
	{
		base.OnCreate();
		m_cutWorldCompleteHandler = OnCutWorldComplete;
	}

	protected override void OnInit()
	{
		base.OnInit();
		RegisterNetListener();
		RegisterEvent(EHeroEvent.ESyncHeroFavorAbility, OnHeroFavorAbilityUp);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, m_cutWorldCompleteHandler);
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		UnregisterNetListener();
		UnregisterEvent(EHeroEvent.ESyncHeroFavorAbility, OnHeroFavorAbilityUp);
		if (m_cutWorldCompleteHandler != null)
		{
			GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, m_cutWorldCompleteHandler);
			m_cutWorldCompleteHandler = null;
		}
	}

	public int CreateHeroEntity(HeroCreateData data, Action<EntityHandle> callback = null)
	{
		return EntityManager.CreateAvatarHero(data.heroGuid, data.heroConfigId, data.position, data.rotation, null, data.avatarData, callback, null, data.isPhotoHero);
	}

	public List<TDElementType> GetElements(int heroId)
	{
		m_ElementList.Clear();
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId);
		if (data == null)
		{
			MJLog.LogError("HeroManager.GetElements hero is null, heroid: {0}", heroId);
		}
		int element = data.element;
		if (element != 0)
		{
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element);
			if (data2 != null)
			{
				m_ElementList.Add(data2);
			}
		}
		int subElement = data.subElement;
		if (subElement != 0)
		{
			TDElementType data3 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(subElement);
			if (data3 != null)
			{
				m_ElementList.Add(data3);
			}
		}
		return m_ElementList;
	}

	public void HeroHintInfo(int hintCode)
	{
		string key;
		switch (hintCode)
		{
		default:
			return;
		case 1:
			key = "notice_common_lackGold";
			break;
		case 2:
			key = "notice_hero_lackLevel";
			break;
		case 3:
			key = "notice_common_lackItem";
			break;
		case 4:
			key = "notice_hero_rankMax";
			break;
		case 5:
			key = "notice_hero_levelMax";
			break;
		case 6:
			key = "notice_hero_chooseLevelItem";
			break;
		case 7:
			key = "notice_common_lackItem";
			break;
		case 0:
			key = "notice_hero_chooseStarItem";
			break;
		}
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue(key));
	}

	public string GetHeroNameWithDefault(ulong heroId, int heroConfigId = 0)
	{
		if (heroId == 0L)
		{
			return string.Empty;
		}
		if (heroConfigId == 0)
		{
			HeroData hero = GetHero(heroId);
			if (hero != null)
			{
				heroConfigId = hero.configId;
			}
		}
		if (heroId == GetDefaultHeroGuid())
		{
			return AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroConfigId);
		if (data.rowOffset == 0)
		{
			return string.Empty;
		}
		return data.name.ToString();
	}

	public string FormatLevel(int lv)
	{
		if (lv >= 10)
		{
			return lv.ToString();
		}
		return $"0{lv}";
	}

	public string AddComma(long value)
	{
		bool flag = value < 0;
		string text = Math.Abs(value).ToString();
		string text2 = "";
		int num = 0;
		for (int num2 = text.Length - 1; num2 >= 0; num2--)
		{
			text2 = text.get_Chars(num2) + text2;
			num++;
			if (num == 3 && num2 > 0)
			{
				text2 = "," + text2;
				num = 0;
			}
		}
		if (!flag)
		{
			return text2;
		}
		return "-" + text2;
	}

	public float SliderChange(float value)
	{
		return 0.1f + value * 0.8f;
	}

	public HeroPreviewData GetPreviewHeroData(ulong heroId, bool isMaxLevel = false, bool showCurrentProperty = false)
	{
		Dictionary<ulong, HeroPreviewData> dictionary = (isMaxLevel ? m_previewHeroListMaxLevel : m_previewHeroList);
		if (!dictionary.TryGetValue(heroId, out var value) | showCurrentProperty)
		{
			value = new HeroPreviewData
			{
				guid = heroId
			};
			HeroData hero = GetHero(heroId);
			value.configId = hero?.configId ?? ((int)heroId);
			InitHeroPreviewDataAll(value, isMaxLevel);
			if (hero != null && hero.systemSkillLevel != null)
			{
				value.systemSkillLevel = hero.systemSkillLevel;
			}
			dictionary.set_Item(heroId, value);
		}
		return value;
	}

	private void InitHeroPreviewDataAll(HeroPreviewData hero, bool isMaxLevel)
	{
		InitHeroPreviewDataLevel(hero, isMaxLevel);
		InitHeroPreviewDataSkill(hero, isMaxLevel);
		InitHeroPreviewDataStar(hero, isMaxLevel);
	}

	private void InitHeroPreviewDataStar(HeroPreviewData hero, bool isMaxLevel)
	{
		if (isMaxLevel)
		{
			hero.heroGrade = TDGameTable.GetDataByDefaultInt("HERO_MAX_GRADE", 0);
		}
		else
		{
			hero.heroGrade = GetHero(hero.guid)?.heroGrade ?? 0;
		}
	}

	private void InitHeroPreviewDataLevel(HeroPreviewData hero, bool isMaxLevel)
	{
		if (isMaxLevel)
		{
			TDTalentRank talentRankMaxTpl = TDTalentRankTable.GetTalentRankMaxTpl(hero.configId);
			hero.heroRank = talentRankMaxTpl.rank;
			hero.lv = talentRankMaxTpl.rankLevelLimit;
		}
		else
		{
			HeroData hero2 = GetHero(hero.guid);
			if (hero2 != null)
			{
				hero.heroRank = hero2.heroRank;
				hero.lv = hero2.lv;
			}
			else
			{
				hero.heroRank = 1;
				hero.lv = 1;
			}
		}
		hero.runeIds = new List<int>();
		TDTalentRank talentRankByHeroAndRank = TDTalentRankTable.GetTalentRankByHeroAndRank(hero.configId, hero.heroRank);
		if (talentRankByHeroAndRank.rowOffset != 0 && talentRankByHeroAndRank.rankBreakthroughItem != null)
		{
			hero.runeIds.AddRange(talentRankByHeroAndRank.rankBreakthroughItem);
		}
	}

	private void InitHeroPreviewDataSkill(HeroPreviewData hero, bool isMaxLevel)
	{
		hero.systemSkillLevel = new List<int>();
		HeroData hero2 = GetHero(hero.guid);
		if (hero2 != null)
		{
			for (int i = 0; i < hero2.systemSkillLevel.Count; i++)
			{
				int item = ((!isMaxLevel) ? 1 : TDSkillLevelTable.GetMaxLevel(hero2.systemSkillLevel.get_Item(i)));
				hero.systemSkillLevel.Add(item);
			}
			return;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero.configId);
		if (data.skillSystem == null)
		{
			return;
		}
		foreach (int item3 in data.skillSystem)
		{
			int item2 = ((!isMaxLevel) ? 1 : TDSkillLevelTable.GetMaxLevel(item3));
			hero.systemSkillLevel.Add(item2);
		}
	}

	public Dictionary<int, HeroSkillMap> GetHeroAllSystemSkills(HeroPreviewData heroItemInfo)
	{
		List<int> skillSystem = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroItemInfo.configId).skillSystem;
		List<int> systemSkillLevel = heroItemInfo.systemSkillLevel;
		Dictionary<int, HeroSkillMap> dictionary = new Dictionary<int, HeroSkillMap>();
		if (skillSystem == null)
		{
			return dictionary;
		}
		for (int i = 0; i < skillSystem.Count; i++)
		{
			int num = skillSystem.get_Item(i);
			int skillLevel = ((systemSkillLevel == null || i >= systemSkillLevel.Count) ? 1 : systemSkillLevel.get_Item(i));
			if (dictionary.ContainsKey(num))
			{
				MJLog.LogError("GetHeroAllSystemSkills duplicate skillId: {0}", num);
			}
			dictionary.set_Item(num, new HeroSkillMap(num, skillLevel));
			List<int> childSkillList = TDSkillTable.GetChildSkillList(num);
			if (childSkillList == null)
			{
				continue;
			}
			foreach (int item in childSkillList)
			{
				if (dictionary.ContainsKey(item))
				{
					MJLog.LogError("GetHeroAllSystemSkills duplicate child skillId: {0}", item);
				}
				dictionary.set_Item(item, new HeroSkillMap(item, skillLevel));
			}
		}
		return dictionary;
	}

	public List<HeroSkillMap> GetHeroSystemSkillList(HeroPreviewData heroItemInfo)
	{
		List<int> skillSystem = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroItemInfo.configId).skillSystem;
		List<int> systemSkillLevel = heroItemInfo.systemSkillLevel;
		List<HeroSkillMap> list = new List<HeroSkillMap>();
		if (skillSystem == null)
		{
			return list;
		}
		for (int i = 0; i < skillSystem.Count; i++)
		{
			int skillId = skillSystem.get_Item(i);
			int skillLevel = ((systemSkillLevel == null || i >= systemSkillLevel.Count) ? 1 : systemSkillLevel.get_Item(i));
			list.Add(new HeroSkillMap(skillId, skillLevel));
		}
		return list;
	}

	public Dictionary<int, float> GetHeroConfigProperty(HeroPreviewData heroData, int lv = 0, int rank = 0)
	{
		lv = ((lv != 0) ? lv : heroData.lv);
		rank = ((rank != 0) ? rank : heroData.heroRank);
		return TDHeroTable.GetHeroConfigProperty(heroData.configId, lv, rank);
	}

	public Dictionary<int, float> GetHeroStarGiftByHeroIdAndRank(int configId, int rank, List<int> runeIds = null)
	{
		Dictionary<int, TDTalentRank> talentRankTplsByHeroId = TDTalentRankTable.GetTalentRankTplsByHeroId(configId);
		if (talentRankTplsByHeroId == null || talentRankTplsByHeroId.Count == 0)
		{
			MJLog.LogError("GetHeroStarGiftByHeroIdAndRank talentRank table empty for configID: {0}", configId);
			return new Dictionary<int, float>();
		}
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		for (int i = 0; i < rank; i++)
		{
			if (!talentRankTplsByHeroId.TryGetValue(i, out var value))
			{
				continue;
			}
			foreach (KeyValuePair<int, float> item in TDTalentRankTable.ParseTalentRankAttribute(value))
			{
				if (!dictionary.ContainsKey(item.Key))
				{
					dictionary.set_Item(item.Key, 0f);
				}
				dictionary.get_Item(item.Key) += item.Value;
			}
			if (value.rankBreakthroughItem != null)
			{
				AddRuneAttributes(value.rankBreakthroughItem, dictionary);
			}
		}
		if (runeIds != null)
		{
			AddRuneAttributes(runeIds, dictionary);
		}
		return dictionary;
	}

	public void AddRuneAttributes(List<int> runeIds, Dictionary<int, float> attributeAll)
	{
		if (runeIds == null)
		{
			return;
		}
		foreach (int runeId in runeIds)
		{
			if (runeId == 0)
			{
				continue;
			}
			TDTalentRune data = TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetData(runeId);
			if (data.rowOffset == 0)
			{
				continue;
			}
			foreach (KeyValuePair<int, float> item in TDTalentRankTable.ParseTalentRuneAttribute(data))
			{
				if (!attributeAll.ContainsKey(item.Key))
				{
					attributeAll.set_Item(item.Key, 0f);
				}
				attributeAll.get_Item(item.Key) += item.Value;
			}
		}
	}

	public void SortAttrById(List<AttrSortData> datas)
	{
		datas.Sort((AttrSortData a, AttrSortData b) =>
		{
			int num = ((a.id != 5) ? a.id : 0);
			int value = ((b.id != 5) ? b.id : 0);
			return num.CompareTo(value);
		});
	}

	public Dictionary<int, int> AutoLvUp(Dictionary<int, int> expBookTable, long upExp)
	{
		List<int> list = new List<int>(expBookTable.Keys);
		list.Sort((int a, int b) => b.CompareTo(a));
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		long num = upExp;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			int num3 = list.get_Item(num2);
			dictionary.set_Item(num3, 0);
			if (num >= num3)
			{
				int num4 = (int)Math.Min(num / num3, expBookTable.get_Item(num3));
				dictionary.set_Item(num3, num4);
				num -= num4 * num3;
			}
		}
		if (num > 0)
		{
			for (int num5 = list.Count - 1; num5 >= 0; num5--)
			{
				int num6 = list.get_Item(num5);
				if (num <= num6 && expBookTable.get_Item(num6) > dictionary.get_Item(num6))
				{
					dictionary.get_Item(num6)++;
					break;
				}
			}
		}
		return dictionary;
	}

	public void ReqWearPetWithCheck(ulong heroGuid, ulong petGuid, OnNetMsgCallback callback)
	{
		if (LuaShitManager.FormationManager.DoFunc<bool>("checkCanChangeFormation") && LuaShitManager.FormationManager.DoFunc<ulong, Action, bool>("checkCanChangeFormationPet", petGuid, () =>
		{
			ReqWearPet(heroGuid, petGuid, callback);
		}))
		{
			ReqWearPet(heroGuid, petGuid, callback);
		}
	}

	private void OnHeroFavorAbilityUp(EHeroEvent eventType, VarList args)
	{
		if (!UIManager.IsPageShowed("PageGiveGift") && !StoryManager.GetIsPlaying() && !AzurWorld.proxyCenter.TryGetDungeonId(out var _) && args.GetObject(0) is List<ulong[]> { Count: >0 } list)
		{
			pageHeroFavorabilityLevelUpOptions pageHeroFavorabilityLevelUpOptions2 = ClassManager.Get<pageHeroFavorabilityLevelUpOptions>();
			pageHeroFavorabilityLevelUpOptions2.heroList.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				pageHeroFavorabilityLevelUpOptions2.heroList.Add(new HeroFavorLevelUpInfo
				{
					heroId = list.get_Item(i)[0],
					startLevel = (int)list.get_Item(i)[1]
				});
			}
			UIManager.Open("pageHeroFavorabilityLevelUp", pageHeroFavorabilityLevelUpOptions2);
		}
		LuaShitManager.L_HeroStore.DoAction("call", "favorLvChange");
	}

	private void OnCutWorldComplete(EGameFlowEvent eventType, VarList args)
	{
		StoreManager.GetStore<EntrustTaskNewStore>()?.openRuneRelatedPage();
	}

	public void ReqUpgradeHeroSkill(ulong heroGuid, uint skillId, OnNetMsgCallback callback)
	{
		CSLvUpSkill cSLvUpSkill = ProtoFactory.Get<CSLvUpSkill>();
		cSLvUpSkill.heroId = heroGuid;
		cSLvUpSkill.skillId = skillId;
		NetManager.SendMessage(CSProtoIDType.CSProtoLvUpSkill, cSLvUpSkill, callback);
	}

	public void ReqUpgradeHero(ulong heroGuid, LuaTable items, OnNetMsgCallback callback)
	{
		CSLvUpHero data = ProtoFactory.Get<CSLvUpHero>();
		data.heroId = heroGuid;
		items.ForEach((int index, LuaTable luaTable) =>
		{
			SimpleItem simpleItem = ProtoFactory.Get<SimpleItem>();
			simpleItem.itemId = luaTable.Get<uint>("item_id");
			simpleItem.itemNum = luaTable.Get<uint>("item_num");
			data.items.Add(simpleItem);
		});
		NetManager.SendMessage(CSProtoIDType.CSProtoLvUpHero, data, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				Rewards rewards = rspData as Rewards;
				if (callback != null)
				{
					callback(errorCode, rewards);
				}
				ShowReward(rewards).Forget();
			}
			else if (callback != null)
			{
				callback(errorCode, rspData);
			}
		});
	}

	private async UniTaskVoid ShowReward(Rewards dropReward)
	{
		await UniTask.WaitForSeconds(1.1f);
		WorldHelper.GetRewardData(dropReward, DataConst.tempDropRewardList);
		WorldAdapter.ShowCommonRewardsWithShowType(DataConst.tempDropRewardList, 3, TDWordsTable.GetValue("notice_soulessenceStore"));
	}

	public void ReqStarUpHero(ulong heroGuid, OnNetMsgCallback callback)
	{
		CSUint64 cSUint = ProtoFactory.Get<CSUint64>();
		cSUint.u64 = heroGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoStarUpHero, cSUint, callback);
	}

	public void ReqGradeUpHero(ulong heroGuid, OnNetMsgCallback callback)
	{
		CSUint64 cSUint = ProtoFactory.Get<CSUint64>();
		cSUint.u64 = heroGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoGradeUpHero, cSUint, callback);
	}

	public void ReqWearPet(ulong heroGuid, ulong petGuid, OnNetMsgCallback callback)
	{
		CSWearPet cSWearPet = ProtoFactory.Get<CSWearPet>();
		cSWearPet.heroGuid = heroGuid;
		cSWearPet.petGuid = petGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoWearPet, cSWearPet, callback);
	}

	public void ReqUpdateHeroCharData(uint heroConfigId, uint type, LuaTable recordIds, OnNetMsgCallback callback)
	{
		SCCharDataSync sCCharDataSync = ProtoFactory.Get<SCCharDataSync>();
		sCCharDataSync.heroId = heroConfigId;
		sCCharDataSync.typeId = type;
		uint[] updatedRecordIds = new uint[recordIds.Length];
		sCCharDataSync.recordIds = updatedRecordIds;
		recordIds.ForEach((int index, uint id) =>
		{
			updatedRecordIds[index - 1] = id;
		});
		NetManager.SendMessage(CSProtoIDType.CSProtoCharDataUpdateHero, sCCharDataSync, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				AzurWorld.playerMgr.myPlayerData.SyncHeroCharData(((IExtensible)rspData) as SCCharDataRsp);
				HeroData heroByConfigId = GetHeroByConfigId((int)heroConfigId);
				if (heroByConfigId != null && AzurWorld.RedDotMgr != null)
				{
					for (int i = 0; i < updatedRecordIds.Length; i++)
					{
						AzurWorld.RedDotMgr.RefreshRedDot(GetCharDataItemKey(heroByConfigId.guid, type, (int)updatedRecordIds[i]));
					}
				}
				Dispatch(EHeroEvent.ESyncHeroCharData);
				WorldAdapter.SendSyncHeroCharData();
				RefreshAllHeroCharDataReddot();
			}
			if (callback != null)
			{
				callback(errorCode, rspData);
			}
		});
	}

	public void ReqHeroRuneEquip(ulong heroGuid, LuaTable slotIds, LuaTable costItems, bool useGiftItem, OnNetMsgCallback callback)
	{
		Dispatch(EHeroEvent.ERuneEquipFeedbackBegin, VarList.Get() < GetHero(heroGuid));
		CSHeroRuneEquip data = ProtoFactory.Get<CSHeroRuneEquip>();
		data.heroId = heroGuid;
		uint[] slotIdsCopy = new uint[slotIds.Length];
		data.slotIds = slotIdsCopy;
		slotIds.ForEach((int index, uint id) =>
		{
			slotIdsCopy[index - 1] = id;
		});
		data.useGiftItem = useGiftItem;
		costItems?.ForEach((int _, LuaTable tab) =>
		{
			TypeItem item = new TypeItem
			{
				itemId = tab.SafeGet<uint>("itemId"),
				itemNum = tab.SafeGet<uint>("itemNum"),
				itemType = tab.SafeGet<uint>("itemType")
			};
			data.costItems.Add(item);
		});
		NetManager.SendMessage(CSProtoIDType.CSProtoHeroRuneEquip, data, (int code, object response) =>
		{
			callback?.Invoke(code, response);
			OpenHeroRuneEquipSuccess(code, heroGuid, slotIdsCopy);
		});
	}

	public void RequestHeroRuneEquip(ulong heroGuid, int[] slotIds, TypeItem[] costItems, bool useGiftItem, OnNetMsgCallback callback)
	{
		Dispatch(EHeroEvent.ERuneEquipFeedbackBegin, VarList.Get() < GetHero(heroGuid));
		CSHeroRuneEquip cSHeroRuneEquip = ProtoFactory.Get<CSHeroRuneEquip>();
		cSHeroRuneEquip.heroId = heroGuid;
		uint[] slotIdsCast = new uint[slotIds.Length];
		for (int i = 0; i < slotIds.Length; i++)
		{
			slotIdsCast[i] = (uint)slotIds[i];
		}
		cSHeroRuneEquip.slotIds = slotIdsCast;
		cSHeroRuneEquip.useGiftItem = useGiftItem;
		cSHeroRuneEquip.costItems.AddRange(costItems);
		NetManager.SendMessage(CSProtoIDType.CSProtoHeroRuneEquip, cSHeroRuneEquip, (int code, object response) =>
		{
			callback?.Invoke(code, response);
			OpenHeroRuneEquipSuccess(code, heroGuid, slotIdsCast);
		});
	}

	private void OpenHeroRuneEquipSuccess(int errorCode, ulong heroGuid, uint[] slotIds)
	{
		if (errorCode != 0 || heroGuid == 0L || slotIds == null || slotIds.Length == 0)
		{
			Dispatch(EHeroEvent.ERuneEquipFeedbackClosed, VarList.Get() < GetHero(heroGuid));
			return;
		}
		HeroData hero = GetHero(heroGuid);
		if (hero?.runeIds == null || hero.runeIds.Count == 0)
		{
			Dispatch(EHeroEvent.ERuneEquipFeedbackClosed, VarList.Get() < GetHero(heroGuid));
			return;
		}
		List<int> list = new List<int>(slotIds.Length);
		for (int i = 0; i < slotIds.Length; i++)
		{
			int num = (int)slotIds[i];
			if (num >= 0 && num < hero.runeIds.Count)
			{
				int num2 = hero.runeIds.get_Item(num);
				if (num2 > 0)
				{
					list.Add(num2);
				}
			}
		}
		if (list.Count == 0)
		{
			Dispatch(EHeroEvent.ERuneEquipFeedbackClosed, VarList.Get() < GetHero(heroGuid));
			return;
		}
		bool flag = list.Count > 1;
		UIManager.Open<PageUiStarGiftPop>(new PageStarBlessPopOptions
		{
			auto = flag,
			heroGuid = heroGuid,
			runeIdList = list,
			txtSubTitle = GetHeroRuneEquipSubTitle(list, flag),
			callback = () =>
			{
				Dispatch(EHeroEvent.ERuneEquipFeedbackClosed, VarList.Get() < GetHero(heroGuid));
			}
		});
	}

	private static string GetHeroRuneEquipSubTitle(List<int> runeIdList, bool isAuto)
	{
		if (isAuto)
		{
			return TDWordsTable.GetValue("ui_hero_rune_quick_equip");
		}
		if (runeIdList == null || runeIdList.Count == 0)
		{
			return string.Empty;
		}
		TDTalentRune data = TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetData(runeIdList.get_Item(0), showErrorTips: false);
		if (data.rowOffset == 0 || data.runeItem <= 0)
		{
			return string.Empty;
		}
		return AzurWorld.ItemMgr.getCommonItem(data.runeItem)?.name ?? string.Empty;
	}

	public void ReqUpgradeHeroRune(ulong heroGuid, OnNetMsgCallback callback)
	{
		CSHeroRuneLevelUp cSHeroRuneLevelUp = ProtoFactory.Get<CSHeroRuneLevelUp>();
		cSHeroRuneLevelUp.heroId = heroGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoHeroRuneLevelUp, cSHeroRuneLevelUp, callback);
	}

	public void ReqEquipClothing(ulong heroGuid, int clothingId, Action<bool> callback)
	{
		CSUpdateSkin cSUpdateSkin = ProtoFactory.Get<CSUpdateSkin>();
		cSUpdateSkin.heroGuid = heroGuid;
		cSUpdateSkin.skinId = (uint)clothingId;
		NetManager.SendMessage(CSProtoIDType.CSProtoHeroUpdateSkin, cSUpdateSkin, (int code, object msgData) =>
		{
			if (code == 0)
			{
				string k = $"HeroClothing_{clothingId}";
				if (AzurWorld.RedDotMgr.HaveNew(k))
				{
					AzurWorld.RedDotMgr.ClearNew(k);
				}
				string str = "HeroClothing_ClearNew" + clothingId;
				if (IsHeroClothingNew(clothingId))
				{
					GameUtil.SetLocalBoolValue(str, flag: true);
				}
				callback(obj: true);
			}
			else
			{
				callback(obj: false);
			}
		});
	}

	public void ReqGetCharKibo(ulong heroGuid, int kiBoConfigId, OnNetMsgCallback callback)
	{
		CSPetGetCharKibo cSPetGetCharKibo = ProtoFactory.Get<CSPetGetCharKibo>();
		cSPetGetCharKibo.heroGuid = heroGuid;
		cSPetGetCharKibo.configId = (uint)kiBoConfigId;
		NetManager.SendMessage(CSProtoIDType.CSProtoPetGetCharKibo, cSPetGetCharKibo, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				MarkHeroPetReddotDirty(heroGuid);
				if (msgData is Rewards { rewards: not null } rewards && rewards.rewards.Count > 0)
				{
					RewardShowBundle bundle = RewardShowBundle.Create(rewards.rewards, (int)rewards.src, forceShow: false, "", ignoreQueueCheck: false, DataConst.rewardShowType.full);
					AzurWorld.RewardManager.ShowReward(bundle, isOne: false, null);
				}
			}
			if (callback != null)
			{
				callback(errorCode, msgData);
			}
		});
	}

	public void RegisterNetListener()
	{
		ListenNetMsg(CSProtoIDType.CSProtoCharDataGetAll, OnSocket_CSProtoSyncPlayerCharData);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagChangeRefreshGradeItemReddot);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttrChangeRefreshGradeItemReddot);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroFavorChange, OnHeroFavorChangeRefreshCharDataReddot);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskFinished, OnTaskFinishedRefreshCharDataReddot);
	}

	public void UnregisterNetListener()
	{
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnBagChangeRefreshGradeItemReddot);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttrChangeRefreshGradeItemReddot);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroFavorChange, OnHeroFavorChangeRefreshCharDataReddot);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskFinished, OnTaskFinishedRefreshCharDataReddot);
	}

	private void OnBagChangeRefreshGradeItemReddot(EBagEvent id, VarList args)
	{
		RefreshAllHeroGradeItemReddot();
		RefreshAllHeroTalentReddot();
	}

	private void OnPlayerAttrChangeRefreshGradeItemReddot(EPlayerEvent id, VarList args)
	{
		RefreshAllHeroGradeItemReddot();
		RefreshAllHeroTalentReddot();
	}

	private void OnHeroFavorChangeRefreshCharDataReddot(EWorldEvent id, VarList args)
	{
		ulong heroGuid = args.GetUlong(0);
		MarkHeroCharDataReddotDirtyByType(heroGuid, 1u);
		MarkHeroCharDataReddotDirtyByType(heroGuid, 3u);
	}

	private void OnTaskFinishedRefreshCharDataReddot(ETaskEvent id, VarList args)
	{
		Dictionary<ulong, HeroData> normalHero = GetNormalHero();
		if (normalHero == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, HeroData> item in normalHero)
		{
			HeroData value = item.Value;
			if (value != null && value.configId != 0)
			{
				MarkHeroCharDataReddotDirtyByType(item.Key, 3u);
			}
		}
	}

	public void OnSocket_CSProtoSyncPlayerCharData(int protoId, object netInfo)
	{
		if (netInfo is SCCharDataAll sCCharDataAll)
		{
			AzurWorld.playerMgr.myPlayerData.heroData.SyncHeroCharData(sCCharDataAll.herosCharDatas);
			Dispatch(EHeroEvent.ESyncHeroCharData);
			WorldAdapter.SendSyncHeroCharData();
			RefreshAllHeroCharDataReddot();
		}
	}

	public void SyncMyPlayerHeroData(PlayerHerosInfo data, bool isEnterGame)
	{
		if (data == null)
		{
			return;
		}
		RegisterHeroRootReddotIfNeeded();
		bool flag = false;
		m_heroFavorAbilityChangeCache.Clear();
		foreach (HeroItemInfo hero3 in data.heros)
		{
			HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(hero3.guid);
			int num = hero?.configId ?? 0;
			int num2 = hero?.lv ?? 0;
			int num3 = hero?.favorabilityLevel ?? 0;
			int num4 = hero?.heroGrade ?? 0;
			int num5 = hero?.heroRank ?? 0;
			ulong num6 = hero?.rankReward ?? 0;
			bool flag2 = hero == null || hero.configId == 0;
			if (!isEnterGame)
			{
				if (flag2)
				{
					WorldAdapter.HeroMarkNew(hero3.guid);
					TitleVoiceUtility.AddToVoiceQueue(int.Parse(TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)hero3.confId).voice));
				}
				if (hero3.trialPet != 0L)
				{
					flag = true;
				}
				else if (((hero == null || hero.trailPetId != 0) && hero3.trialPet == 0L) || hero?.petId != hero3.petId)
				{
					flag = true;
				}
			}
			AzurWorld.playerMgr.myPlayerData.heroData.SyncOneHeroBaseInfo(hero3);
			if (AzurWorld.RedDotMgr != null && hero3.ShouldSerializeHeroStar() && num4 != (int)hero3.heroGrade)
			{
				AzurWorld.RedDotMgr.MarkDirtyTree($"HeroGrade_{hero3.guid}");
			}
			if (AzurWorld.RedDotMgr != null && (hero3.ShouldSerializeWguid() || hero3.oguids != null))
			{
				AzurWorld.RedDotMgr.MarkDirtyTree($"HeroWeapon_{hero3.guid}");
			}
			HeroData hero2 = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(hero3.guid);
			if (AzurWorld.RedDotMgr != null && !flag2 && hero2 != null && (num5 != hero2.heroRank || num6 != hero2.rankReward))
			{
				MarkHeroTalentReddotDirty(hero3.guid);
			}
			if (flag2)
			{
				RegisterHeroOwnedReddots(hero3.guid);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroNumChange, VarList.Get() < hero3.guid);
			}
			else if (hero2 != null && num != hero2.configId)
			{
				MarkHeroCharDataReddotDirty(hero3.guid);
			}
			if (isEnterGame)
			{
				continue;
			}
			DispatchSyncHeroServerData(hero3.guid);
			if (hero3.ShouldSerializeHeroLv() && num2 > 0 && num2 < hero3.heroLv)
			{
				WorldAdapter.HeroLevelUp(hero3.guid);
			}
			if (hero3.ShouldSerializeFavorabilityLv() && num3 < hero3.favorabilityLv)
			{
				if (!flag2)
				{
					WorldAdapter.HeroFavorLevelUp(hero3.guid);
					m_heroFavorAbilityChangeCache.Add(new ulong[2]
					{
						hero3.guid,
						(ulong)num3
					});
				}
				MarkHeroPetReddotDirty(hero3.guid);
			}
		}
		foreach (GroupHero battleInfo in data.battleInfos)
		{
			ObjBattleInfo objBattleInfo = new ObjBattleInfo();
			objBattleInfo.uuid = battleInfo.heroId;
			objBattleInfo.hp = battleInfo.hp;
			objBattleInfo.sp = battleInfo.sp;
			objBattleInfo.aliveState = battleInfo.aliveState;
			objBattleInfo.rescueVal = battleInfo.rescueVal;
			AzurWorld.service.entity.OnSyncEntityInfo(battleInfo.heroId, objBattleInfo);
		}
		if (flag)
		{
			Dispatch(EHeroEvent.ESyncHeroWearPet);
		}
		if (m_heroFavorAbilityChangeCache.Count != 0)
		{
			Dispatch(EHeroEvent.ESyncHeroFavorAbility, VarList.Get() < m_heroFavorAbilityChangeCache);
			m_heroFavorAbilityChangeCache.Clear();
		}
		if (isEnterGame)
		{
			List<HeroItemInfo> list = new List<HeroItemInfo>(data.heros);
			list.Sort((HeroItemInfo a, HeroItemInfo b) => ((a.guid >> 32) & 0xFFFFFF).CompareTo((b.guid >> 32) & 0xFFFFFF));
			List<int> list2 = new List<int>(list.Count);
			foreach (HeroItemInfo item in list)
			{
				list2.Add(int.Parse(TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)item.confId).voice));
			}
			TitleVoiceUtility.SetVoiceList(AzurWorld.playerMgr.myPlayerId, list2);
		}
		else
		{
			Dispatch(EHeroEvent.ESyncHeroServerDataList);
			WorldAdapter.SendSyncHeroServerDataList();
		}
	}

	public void DispatchSyncHeroServerData(ulong heroGuid)
	{
		Dispatch(EHeroEvent.ESyncHeroServerData, VarList.Get() < AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid));
	}

	private void RegisterHeroRootReddotIfNeeded()
	{
		if (AzurWorld.RedDotMgr.GetRedDot("Hero") == null)
		{
			AzurWorld.RedDotMgr.RegistRedDot("Hero");
		}
	}

	private void RegisterHeroOwnedReddots(ulong heroGuid)
	{
		RedDotNode parent = AzurWorld.RedDotMgr.GetRedDot("Hero") ?? AzurWorld.RedDotMgr.RegistRedDot("Hero");
		string heroNewRedDotKey = GetHeroNewRedDotKey(heroGuid);
		AzurWorld.RedDotMgr.RegistRedDot(heroNewRedDotKey, parent, (RedDotNode node) => !PlayerPrefsUtility.HasKey(heroNewRedDotKey), isRefresh: true);
		string id = $"HeroHead_{heroGuid}";
		RedDotNode parent2 = AzurWorld.RedDotMgr.RegistRedDot(id, parent, CheckHeroHead, isRefresh: true);
		string id2 = $"HeroProperty_{heroGuid}";
		RedDotNode parent3 = AzurWorld.RedDotMgr.RegistRedDot(id2, parent2, null, isRefresh: true);
		AzurWorld.RedDotMgr.RegistRedDot($"HeroClothing_{heroGuid}", parent3, CheckHeroClothingReddot, isRefresh: true);
		string id3 = $"HeroData_{heroGuid}";
		RedDotNode parent4 = AzurWorld.RedDotMgr.RegistRedDot(id3, parent2, null, isRefresh: true);
		string id4 = $"HeroTalent_{heroGuid}";
		AzurWorld.RedDotMgr.RegistRedDot(id4, CheckHeroTalentTabReddot, isRefresh: true);
		AzurWorld.RedDotMgr.RegistRedDot($"HeroTalentReward_{heroGuid}", parent2, CheckTalentRewardReddot, isRefresh: true);
		AzurWorld.RedDotMgr.RegistRedDot($"HeroTalentRankUp_{heroGuid}", parent2, CheckTalentRankUpReddot, isRefresh: true);
		AzurWorld.RedDotMgr.RegistRedDot($"HeroPet_{heroGuid}", parent4, CheckHeroPetReddot, isRefresh: true);
		string id5 = $"HeroGrade_{heroGuid}";
		RedDotNode parent5 = AzurWorld.RedDotMgr.RegistRedDot(id5, parent3);
		for (int num = 1; num <= 6; num++)
		{
			AzurWorld.RedDotMgr.RegistRedDot($"HeroGradeItem_{heroGuid}_{num}", parent5, CheckGradeItemReddot, isRefresh: true);
		}
		AzurWorld.RedDotMgr.RegistRedDot($"HeroGradeTab_{heroGuid}", parent5, CheckGradeTabReddot, isRefresh: true);
		HeroData hero = GetHero(heroGuid);
		if (hero != null)
		{
			AzurWorld.AccessoryMgr?.AddRedot(hero);
		}
		RegisterHeroCharDataReddots(heroGuid);
	}

	public void MarkHeroNewRead(ulong heroGuid)
	{
		string heroNewRedDotKey = GetHeroNewRedDotKey(heroGuid);
		if (!PlayerPrefsUtility.HasKey(heroNewRedDotKey))
		{
			PlayerPrefsUtility.SetInt(heroNewRedDotKey, 1);
			AzurWorld.RedDotMgr.RefreshRedDot(heroNewRedDotKey);
		}
	}

	private string GetHeroNewRedDotKey(ulong heroGuid)
	{
		return $"HeroNew_{heroGuid}";
	}

	private void RefreshAllHeroGradeItemReddot()
	{
		if (AzurWorld.RedDotMgr == null)
		{
			return;
		}
		Dictionary<ulong, HeroData> normalHero = GetNormalHero();
		if (normalHero == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, HeroData> item in normalHero)
		{
			HeroData value = item.Value;
			if (value != null && value.configId != 0)
			{
				AzurWorld.RedDotMgr.MarkDirtyTree($"HeroGrade_{item.Key}");
			}
		}
	}

	public bool CheckGradeItemReddot(RedDotNode node)
	{
		ulong heroGuid = ulong.Parse(node.name.Split('_')[1]);
		int num = int.Parse(node.name.Split('_')[2]);
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null || hero.configId == 0)
		{
			return false;
		}
		int num2 = hero.heroGrade + 1;
		if (num != num2)
		{
			return false;
		}
		int dataByDefaultInt = TDGameTable.GetDataByDefaultInt("HERO_MAX_GRADE", 6);
		if (hero.heroGrade >= dataByDefaultInt)
		{
			return false;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero.configId);
		if (data.rowOffset == 0 || data.gradeUpItem == null)
		{
			return false;
		}
		int num3 = num - 1;
		if (num3 < 0 || num3 >= data.gradeUpItem.Count)
		{
			return false;
		}
		List<int> list = data.gradeUpItem.get_Item(num3);
		if (list == null || list.Count < 2)
		{
			return false;
		}
		int num4 = list.get_Item(0);
		int num5 = list.get_Item(1);
		if (num4 > 0 && num5 > 0)
		{
			return AzurWorld.BagMgr.getItemNumByItemId(num4) >= num5;
		}
		return false;
	}

	public bool CheckGradeTabReddot(RedDotNode node)
	{
		ulong heroGuid = ulong.Parse(node.name.Split('_')[1]);
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null || hero.configId == 0)
		{
			return false;
		}
		int num = hero.heroGrade + 1;
		int dataByDefaultInt = TDGameTable.GetDataByDefaultInt("HERO_MAX_GRADE", 6);
		if (hero.heroGrade >= dataByDefaultInt)
		{
			return false;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero.configId);
		if (data.rowOffset == 0 || data.gradeUpItem == null)
		{
			return false;
		}
		int num2 = num - 1;
		if (num2 < 0 || num2 >= data.gradeUpItem.Count)
		{
			return false;
		}
		List<int> list = data.gradeUpItem.get_Item(num2);
		if (list == null || list.Count < 2)
		{
			return false;
		}
		int num3 = list.get_Item(0);
		int num4 = list.get_Item(1);
		if (num3 > 0 && num4 > 0)
		{
			return AzurWorld.BagMgr.getItemNumByItemId(num3) >= num4;
		}
		return false;
	}

	private HeroData GetHeroFromReddotNode(RedDotNode node)
	{
		ulong heroGuid = ulong.Parse(node.name.Split('_')[1]);
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero != null && hero.configId != 0)
		{
			return hero;
		}
		return null;
	}

	private bool CheckHeroClothingReddot(RedDotNode node)
	{
		HeroData heroFromReddotNode = GetHeroFromReddotNode(node);
		if (heroFromReddotNode == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, TDHeroClothing> item in TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance())
		{
			TDHeroClothing value = item.Value;
			if (value.hero == heroFromReddotNode.configId && value.clothingid != heroFromReddotNode.configId && AzurWorld.RedDotMgr.HaveNew(StringTool.Format("HeroClothing_{0}", value.clothingid)))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckHeroHead(RedDotNode node)
	{
		HeroData heroFromReddotNode = GetHeroFromReddotNode(node);
		if (heroFromReddotNode == null)
		{
			return false;
		}
		return PlayerPrefsUtility.HasKey(GetHeroNewRedDotKey(heroFromReddotNode.guid));
	}

	public bool CheckTalentRewardReddot(RedDotNode node)
	{
		HeroData heroFromReddotNode = GetHeroFromReddotNode(node);
		if (heroFromReddotNode == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, TDTalentRankReward> item in TDBaseTable<TDTalentRankRewardTable, TDTalentRankReward, int>.GetInstance())
		{
			int level = item.Value.level;
			if (heroFromReddotNode.heroRank >= level && !IsRankRewardGetted(heroFromReddotNode, level))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHeroTalentTabReddot(RedDotNode node)
	{
		if (!CheckTalentBlessReddot(node) && !CheckTalentRewardReddot(node))
		{
			return CheckTalentRankUpReddot(node);
		}
		return true;
	}

	public bool CheckTalentRankUpReddot(RedDotNode node)
	{
		HeroData heroFromReddotNode = GetHeroFromReddotNode(node);
		if (heroFromReddotNode == null)
		{
			return false;
		}
		TDTalentRank talentRankByHeroAndRank = TDTalentRankTable.GetTalentRankByHeroAndRank(heroFromReddotNode.configId, heroFromReddotNode.heroRank);
		if (talentRankByHeroAndRank.rowOffset == 0)
		{
			return false;
		}
		List<int> rankBreakthroughItem = talentRankByHeroAndRank.rankBreakthroughItem;
		if (rankBreakthroughItem == null || rankBreakthroughItem.Count == 0)
		{
			return false;
		}
		List<int> runeIds = heroFromReddotNode.runeIds;
		if (runeIds == null || runeIds.Count == 0 || runeIds.Contains(0))
		{
			return false;
		}
		int heroMaxRank = GetHeroMaxRank(heroFromReddotNode.configId);
		if (heroFromReddotNode.heroRank >= heroMaxRank)
		{
			return false;
		}
		TDTalentRank talentRankByHeroAndRank2 = TDTalentRankTable.GetTalentRankByHeroAndRank(heroFromReddotNode.configId, heroFromReddotNode.heroRank + 1);
		if (talentRankByHeroAndRank2.rowOffset != 0 && heroFromReddotNode.lv >= talentRankByHeroAndRank2.rankLevelLimit)
		{
			return IsCostEnough(talentRankByHeroAndRank.rankBreakthroughCoin);
		}
		return false;
	}

	public bool CheckTalentBlessReddot(RedDotNode node)
	{
		HeroData heroFromReddotNode = GetHeroFromReddotNode(node);
		if (heroFromReddotNode == null)
		{
			return false;
		}
		TDTalentRank talentRankByHeroAndRank = TDTalentRankTable.GetTalentRankByHeroAndRank(heroFromReddotNode.configId, heroFromReddotNode.heroRank);
		if (talentRankByHeroAndRank.rowOffset == 0)
		{
			return false;
		}
		List<int> rankBreakthroughItem = talentRankByHeroAndRank.rankBreakthroughItem;
		if (rankBreakthroughItem == null || rankBreakthroughItem.Count == 0)
		{
			return false;
		}
		List<int> runeIds = heroFromReddotNode.runeIds;
		RuneStore store = StoreManager.GetStore<RuneStore>();
		for (int i = 0; i < rankBreakthroughItem.Count; i++)
		{
			if ((runeIds == null || i >= runeIds.Count || runeIds.get_Item(i) == 0) && store.OnCheckIsCanMaterialByRuneId(rankBreakthroughItem.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private int GetHeroMaxRank(int heroConfigId)
	{
		TDTalentRank talentRankMaxTpl = TDTalentRankTable.GetTalentRankMaxTpl(heroConfigId);
		if (talentRankMaxTpl.rowOffset == 0)
		{
			return 0;
		}
		return talentRankMaxTpl.rank;
	}

	private bool IsCostEnough(List<List<int>> coinList)
	{
		if (coinList == null || coinList.Count == 0)
		{
			return true;
		}
		foreach (List<int> coin in coinList)
		{
			if (coin != null && coin.Count >= 3)
			{
				int itemType = coin.get_Item(0);
				int itemId = coin.get_Item(1);
				if (coin.get_Item(2) > AzurWorld.ItemMgr.GetItemNum(itemType, itemId))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool IsRankRewardGetted(HeroData heroData, int rewardLevel)
	{
		if (rewardLevel < 0 || rewardLevel >= 64)
		{
			return false;
		}
		return (heroData.rankReward & (ulong)(1L << rewardLevel)) != 0;
	}

	private void MarkHeroTalentReddotDirty(ulong heroGuid)
	{
		if (AzurWorld.RedDotMgr != null)
		{
			AzurWorld.RedDotMgr.MarkDirty($"HeroTalent_{heroGuid}");
			AzurWorld.RedDotMgr.MarkDirty($"HeroTalentReward_{heroGuid}");
			AzurWorld.RedDotMgr.MarkDirty($"HeroTalentRankUp_{heroGuid}");
		}
	}

	private void RefreshAllHeroTalentReddot()
	{
		if (AzurWorld.RedDotMgr == null)
		{
			return;
		}
		Dictionary<ulong, HeroData> normalHero = GetNormalHero();
		if (normalHero == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, HeroData> item in normalHero)
		{
			HeroData value = item.Value;
			if (value != null && value.configId != 0)
			{
				MarkHeroTalentReddotDirty(item.Key);
			}
		}
	}

	public bool CheckHeroPetReddot(RedDotNode node)
	{
		HeroData heroFromReddotNode = GetHeroFromReddotNode(node);
		if (heroFromReddotNode == null)
		{
			return false;
		}
		TDCharKibo data = TDBaseTable<TDCharKiboTable, TDCharKibo, int>.GetData(heroFromReddotNode.configId);
		TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroFromReddotNode.configId);
		if (data2.rowOffset == 0 || data2.kiboId == null || data2.kiboId.Count == 0)
		{
			return false;
		}
		int num = data2.kiboId.get_Item(0);
		if (num <= 0)
		{
			return false;
		}
		if (data.getType != 1)
		{
			return false;
		}
		List<List<int>> condList = AzurWorld.ConditionMgr.ParseConditionStrGroup(data.unlockCondition);
		if (!AzurWorld.ConditionMgr.CheckCond(condList))
		{
			return false;
		}
		return AzurWorld.petMgr.GetPetItemByConfigId(num) == null;
	}

	private void MarkHeroPetReddotDirty(ulong heroGuid)
	{
		AzurWorld.RedDotMgr?.MarkDirty($"HeroPet_{heroGuid}");
	}

	public bool getIsCharDataRead(ulong heroGuid, uint dataType, uint dataId)
	{
		HeroData hero = GetHero(heroGuid);
		if (hero == null || hero.configId == 0)
		{
			return false;
		}
		Dictionary<uint, HeroCharDataSingle> charDataInfoList = GetCharDataInfoList((uint)hero.configId);
		if (charDataInfoList != null && charDataInfoList.TryGetValue(dataType, out var value) && value.recordIds != null)
		{
			return value.recordIds.Contains(dataId);
		}
		return false;
	}

	private List<int> GetCharDataAllIds(int heroConfigId, uint dataType)
	{
		TDCharData data = TDBaseTable<TDCharDataTable, TDCharData, int>.GetData(heroConfigId);
		if (data.rowOffset == 0)
		{
			return null;
		}
		return dataType switch
		{
			1u => data.characterStory, 
			2u => data.characterVoice, 
			3u => data.characterPlot, 
			_ => null, 
		};
	}

	private void RegisterHeroCharDataReddots(ulong heroGuid)
	{
		HeroData hero = GetHero(heroGuid);
		if (hero == null || hero.configId == 0)
		{
			return;
		}
		uint[] charDataTypes = CharDataTypes;
		foreach (uint num in charDataTypes)
		{
			string text = $"HeroCharDataType_{heroGuid}_{num}";
			RedDotNode redDotNode = AzurWorld.RedDotMgr.GetRedDot(text) ?? AzurWorld.RedDotMgr.RegistRedDot(text);
			List<int> charDataAllIds = GetCharDataAllIds(hero.configId, num);
			HashSet<string> hashSet = new HashSet<string>();
			if (charDataAllIds != null)
			{
				for (int j = 0; j < charDataAllIds.Count; j++)
				{
					int num2 = charDataAllIds.get_Item(j);
					if (num2 > 0)
					{
						hashSet.Add(GetCharDataItemKey(heroGuid, num, num2));
					}
				}
			}
			for (int num3 = redDotNode.childCount - 1; num3 >= 0; num3--)
			{
				string name = redDotNode.children.get_Item(num3).name;
				if (!hashSet.Contains(name))
				{
					AzurWorld.RedDotMgr.UnRegistRedDot(name);
				}
			}
			foreach (string item in hashSet)
			{
				if (AzurWorld.RedDotMgr.GetRedDot(item) == null)
				{
					AzurWorld.RedDotMgr.RegistRedDot(item, redDotNode, CheckHeroCharDataItemReddot);
				}
			}
		}
	}

	private static string GetCharDataItemKey(ulong heroGuid, uint dataType, int dataId)
	{
		return $"HeroCharDataTypeItem_{heroGuid}_{dataType}_{dataId}";
	}

	public bool CheckHeroCharDataItemReddot(RedDotNode node)
	{
		string[] array = node.name.Split('_');
		if (array.Length < 4)
		{
			return false;
		}
		if (!ulong.TryParse(array[1], out var result) || !uint.TryParse(array[2], out var result2) || !uint.TryParse(array[3], out var result3))
		{
			return false;
		}
		if (!IsHeroCharDataUnlocked(result2, result3))
		{
			return false;
		}
		if (result2 == 3)
		{
			TDCharPlot data = TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetData((int)result3);
			if (data.rowOffset == 0 || (data.taskId != 0 && AzurWorld.TaskMgr.IsFinishTask(data.taskId)))
			{
				return false;
			}
		}
		return !getIsCharDataRead(result, result2, result3);
	}

	private static bool IsHeroCharDataUnlocked(uint dataType, uint dataId)
	{
		List<List<int>> listListInt;
		switch (dataType)
		{
		case 1u:
		{
			TDCharStory data3 = TDBaseTable<TDCharStoryTable, TDCharStory, int>.GetData((int)dataId);
			if (data3.rowOffset == 0)
			{
				return false;
			}
			listListInt = Singleton<TableMgr>.Instance.GetListListInt(data3.unlockConditionVStr);
			break;
		}
		case 2u:
		{
			TDCharVoice data2 = TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetData((int)dataId);
			if (data2.rowOffset == 0)
			{
				return false;
			}
			listListInt = Singleton<TableMgr>.Instance.GetListListInt(data2.unlockConditionVStr);
			break;
		}
		case 3u:
		{
			TDCharPlot data = TDBaseTable<TDCharPlotTable, TDCharPlot, int>.GetData((int)dataId);
			if (data.rowOffset == 0)
			{
				return false;
			}
			listListInt = Singleton<TableMgr>.Instance.GetListListInt(data.unlockConditionVStr);
			break;
		}
		default:
			return false;
		}
		return AzurWorld.ConditionMgr.CheckCond(listListInt);
	}

	private void MarkHeroCharDataReddotDirty(ulong heroGuid)
	{
		if (AzurWorld.RedDotMgr == null)
		{
			return;
		}
		HeroData hero = GetHero(heroGuid);
		if (hero != null && hero.configId != 0)
		{
			RegisterHeroCharDataReddots(heroGuid);
			uint[] charDataTypes = CharDataTypes;
			foreach (uint dataType in charDataTypes)
			{
				MarkHeroCharDataReddotDirtyByType(heroGuid, dataType);
			}
		}
	}

	private void MarkHeroCharDataReddotDirtyByType(ulong heroGuid, uint dataType)
	{
		HeroData hero = GetHero(heroGuid);
		if (hero == null || hero.configId == 0)
		{
			return;
		}
		List<int> charDataAllIds = GetCharDataAllIds(hero.configId, dataType);
		if (charDataAllIds == null)
		{
			return;
		}
		for (int i = 0; i < charDataAllIds.Count; i++)
		{
			int num = charDataAllIds.get_Item(i);
			if (num > 0)
			{
				AzurWorld.RedDotMgr.MarkDirty(GetCharDataItemKey(heroGuid, dataType, num));
			}
		}
		AzurWorld.RedDotMgr.MarkDirty($"HeroCharDataType_{heroGuid}_{dataType}");
	}

	private void RefreshAllHeroCharDataReddot()
	{
		Dictionary<ulong, HeroData> normalHero = GetNormalHero();
		if (normalHero == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, HeroData> item in normalHero)
		{
			HeroData value = item.Value;
			if (value != null && value.configId != 0)
			{
				MarkHeroCharDataReddotDirty(item.Key);
			}
		}
	}

	public void DispatchRefreshMainPlayer()
	{
		Dispatch(EHeroEvent.ERefreshMainPlayer);
	}

	public ulong GetDefaultHeroGuid()
	{
		return AzurWorld.playerMgr.myPlayerData.heroData.GetDefaultHeroGuid();
	}

	public Dictionary<ulong, HeroData> GetHero()
	{
		return AzurWorld.playerMgr.myPlayerData.heroData.GetAllHero();
	}

	public Dictionary<ulong, HeroData> GetNormalHero()
	{
		Dictionary<ulong, HeroData> dictionary = new Dictionary<ulong, HeroData>();
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		foreach (KeyValuePair<ulong, HeroData> item in AzurWorld.playerMgr.myPlayerData.heroData.GetAllHero())
		{
			if (item.Value.GetIsNormalHero() && DataUtil.GetUuid2PlayerId(item.Key) == myPlayerId)
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		return dictionary;
	}

	public Dictionary<ulong, HeroData> GetNormalHeroNOGC()
	{
		m_tmpHeros.Clear();
		Dictionary<ulong, HeroData> dictionary = AzurWorld.playerMgr?.myPlayerData?.heroData.GetAllHero();
		if (dictionary == null)
		{
			return m_tmpHeros;
		}
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		foreach (KeyValuePair<ulong, HeroData> item in dictionary)
		{
			if (item.Value.GetIsNormalHero() && DataUtil.GetUuid2PlayerId(item.Key) == myPlayerId)
			{
				m_tmpHeros.Add(item.Key, item.Value);
			}
		}
		return m_tmpHeros;
	}

	public HeroData GetHero(ulong heroGuid)
	{
		return AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid);
	}

	public HeroData GetHeroByConfigId(int heroConfigId)
	{
		return AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroConfigId);
	}

	public string GetHeroName(ulong heroGuid)
	{
		return TDBaseTable<TDHeroTable, TDHero, int>.GetData(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid).configId).name.ToString();
	}

	public string GetHeroPlayerName(ulong heroGuid)
	{
		if (heroGuid == GetDefaultHeroGuid())
		{
			return AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
		}
		return TDBaseTable<TDHeroTable, TDHero, int>.GetData(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid).configId).name.ToString();
	}

	public ulong GetHeroPetGuid(ulong heroGuid)
	{
		return GetHero(heroGuid)?.GetWearPet() ?? 0;
	}

	public Dictionary<uint, HeroCharDataSingle> GetCharDataInfoList(uint heroConfigId)
	{
		return AzurWorld.playerMgr.myPlayerData.heroData.GetCharDataInfoList(heroConfigId);
	}

	public uint GetCharKiboState(ulong heroGuid)
	{
		return AzurWorld.playerMgr.myPlayerData.heroData.GetCharKiboState(heroGuid);
	}

	public int GetUsingClothingId(ulong heroGuid, int heroConfigId)
	{
		return AzurWorld.playerMgr.myPlayerData.heroData.GetUsingClothingId(heroGuid, heroConfigId);
	}

	public bool HasHeroClothing(int clothingId)
	{
		return AzurWorld.playerMgr.myPlayerData.heroData.HasHeroClothing(clothingId);
	}

	public bool IsHeroClothingNew(int clothingId)
	{
		return AzurWorld.playerMgr.myPlayerData.heroData.IsHeroClothingNew(clothingId);
	}
}
