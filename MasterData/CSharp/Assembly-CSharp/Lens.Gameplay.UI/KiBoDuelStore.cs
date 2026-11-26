using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class KiBoDuelStore : BaseStore
{
	public struct PetInfoGpn
	{
		public string name;

		public int index;
	}

	public enum EUnlockContentType
	{
		level = 1,
		skill
	}

	public class PetDuelGroupInfo
	{
		public int slot;

		public List<TrialPet> petGuids;

		public ulong hero;

		public List<UnitSkillInfo> heroSkills;

		public int levelId;

		public int lockSlot;
	}

	public class PetDuelRecordInfo
	{
		public int id;

		public int star;

		public ulong successTime;
	}

	public class TrialPet
	{
		public ulong guid;

		public bool isTrial;

		public ulong id;
	}

	public class PetExpInfo
	{
		public ulong guid;

		public int oldLevel;

		public int nowLevel;

		public int oldExp;

		public int nowExp;
	}

	public enum KiboDuelLevelType
	{
		player,
		mix,
		system
	}

	public enum CommonRewardStatus
	{
		complete = 1,
		notComp,
		got
	}

	public class AreaLevelRewardData
	{
		public int itemType;

		public int itemId;

		public int itemNum;

		public bool isReceived;
	}

	public enum ESyncKiboStoreType
	{
		Duel,
		Nest,
		Arena
	}

	private const int kiBoDuelBlockSlot = 98;

	public Dictionary<int, List<int>> curLevelIds = new Dictionary<int, List<int>>();

	public int curRealUseFormationSlot = 1;

	public int curUseFormationSlot = 1;

	public Dictionary<int, PetDuelGroupInfo> petDuelFormationGroupInfo = new Dictionary<int, PetDuelGroupInfo>();

	public Dictionary<int, PetDuelRecordInfo> petDuelRecordInfo = new Dictionary<int, PetDuelRecordInfo>();

	public Dictionary<int, PetDuelAreaInfoData> petDuelAreaInfo = new Dictionary<int, PetDuelAreaInfoData>();

	public HashSet<int> lockLevel = new HashSet<int>();

	public int curChallengeLevelId = 1001;

	public int curChallengeGroupId = 1001;

	public int lastChapterModeLevelId = -1;

	public Dictionary<ulong, ulong> trialPetGuids = new Dictionary<ulong, ulong>();

	public List<PetExpInfo> petExpInfo = new List<PetExpInfo>();

	public ulong curHeroGuid;

	public Queue<UIOptions> areaLvUpQueue = new Queue<UIOptions>();

	public Dictionary<int, int> unlockSkills = new Dictionary<int, int>();

	public int canUseSkillNum = -1;

	public List<int> canUseSkillPool;

	private const int cellWidth = 200;

	private const int cellHeight = 100;

	private const int widthDelta = 100;

	private const int heightDelta = 50;

	private const int heightSize = 5;

	private const int startFixWidth = 100;

	private const int endFixWidth = 0;

	public List<string> nameEnumList = new List<string>
	{
		"A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
		"K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
		"U", "V", "W", "X", "Y", "Z"
	};

	private Dictionary<int, int> level2GroupDict = new Dictionary<int, int>();

	public int curMapId;

	public ulong curPetDuelHeroGuid;

	private bool setHasInitSync;

	public Dictionary<ulong, int> arenaNpcList = new Dictionary<ulong, int>(4);

	private Dictionary<int, Dictionary<int, TDKiboDuelChapter>> modeInfo;

	private Dictionary<int, List<TDKiboDuelGroup>> chapterInfo;

	private Dictionary<int, List<int>> preCondtion;

	private Dictionary<int, Dictionary<int, TDKiboDuelAreaLevel>> areaLevelMaps;

	private Dictionary<int, List<TDWorldFilterMark>> idToList;

	private Dictionary<int, List<TDWorldFilterMark>> markTypeToList = new Dictionary<int, List<TDWorldFilterMark>>();

	private Dictionary<int, List<TDKiboDuel>> areaTypeToList = new Dictionary<int, List<TDKiboDuel>>();

	private double m_reqInviteTime;

	public Dictionary<uint, Dictionary<ulong, PetData>> allNestPetDict = new Dictionary<uint, Dictionary<ulong, PetData>>();

	public Dictionary<ulong, Dictionary<ulong, PetData>> npcNestPetDict = new Dictionary<ulong, Dictionary<ulong, PetData>>(4);

	public Dictionary<uint, List<ulong>> allCardsDict = new Dictionary<uint, List<ulong>>();

	public Dictionary<ulong, List<ulong>> npcCardsDict = new Dictionary<ulong, List<ulong>>(4);

	public Dictionary<uint, NestCost> nestCostDict = new Dictionary<uint, NestCost>();

	public Dictionary<ulong, NpcNestCost> npcNestCostDict = new Dictionary<ulong, NpcNestCost>(4);

	public Dictionary<ulong, CNestCoopNpcInfo> nestCoopNpcInfos = new Dictionary<ulong, CNestCoopNpcInfo>(4);

	public Dictionary<ulong, NestTowerData> nestTowerDataDict = new Dictionary<ulong, NestTowerData>();

	private Dictionary<ulong, PetStatisticsData> nestStatisticsData = new Dictionary<ulong, PetStatisticsData>();

	public Dictionary<int, MatchTeamMemberData> posToNestTeamMemberData = new Dictionary<int, MatchTeamMemberData>();

	public Dictionary<ulong, int> playerGuid2HeroConfigId = new Dictionary<ulong, int>();

	private int curNestSiteId;

	public ulong curNestHeroGuid;

	private List<RecordData> KiboDuelRecordAll = new List<RecordData>();

	private static List<RecordData> TempKiboDuelRecordAll = new List<RecordData>();

	private Dictionary<ulong, RecordData> playerRecordKiBoDataDic = new Dictionary<ulong, RecordData>();

	private Dictionary<ulong, RecordData> robotKiboRecordDataDic = new Dictionary<ulong, RecordData>();

	public Dictionary<ulong, PetData> petDict { get; private set; }

	public Dictionary<ulong, Azur.Gameplay.PlayerModule.HeroData> heroDict { get; private set; }

	public Dictionary<int, List<string>> challengeStrList { get; private set; }

	public void SyncKiBoDuelHeroInfo(KiboDuelHeroAttrInfo info)
	{
		if (info != null)
		{
			ulong heroGuid = info.heroGuid;
			AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid);
			if (!heroDict.ContainsKey(heroGuid))
			{
				heroDict.Add(heroGuid, new Azur.Gameplay.PlayerModule.HeroData(heroGuid));
			}
			heroDict.get_Item(heroGuid).Populate(info);
		}
	}

	public void SyncKiBoDuelPetInfo(List<KiboDuelPetAttrInfo> infos)
	{
		petDict.Clear();
		foreach (KiboDuelPetAttrInfo info in infos)
		{
			SyncPetInfo(info);
		}
	}

	private void SyncPetInfo(KiboDuelPetAttrInfo info, ESyncKiboStoreType type = ESyncKiboStoreType.Duel)
	{
		ulong guid = info.petGuid.guid;
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		PetData petData = null;
		petData = type switch
		{
			ESyncKiboStoreType.Nest => store.GetNestPet(guid, isCreate: true), 
			ESyncKiboStoreType.Arena => GetArenaPet(guid, isCreate: true), 
			_ => store.GetPet(guid, isCreate: true), 
		};
		switch (type)
		{
		case ESyncKiboStoreType.Nest:
			RefreshNestPetBaseInfo(petData, info);
			break;
		case ESyncKiboStoreType.Arena:
			RefreshArenaPetBaseInfo(petData, info);
			break;
		default:
			if (info.petGuid.isTrial)
			{
				RefreshTrialPetBasteInfo(petData, (int)info.petGuid.id);
			}
			else
			{
				RefreshPetBaseInfo(petData, info.petGuid.id);
			}
			break;
		}
		petData.attrDict.Clear();
		GameUtil.PackAttrInfoByFightAttr(info.attrs, petData.attrDict);
		petData.geneSkills.Clear();
		petData.inherentSkills.Clear();
		petData.skillDic.Clear();
		foreach (HeroAttrModuleInfo skill in info.skills)
		{
			GameUtil.RefreshOnePetSkillModule(skill, petData);
		}
	}

	private void RefreshTrialPetBasteInfo(PetData pet, int id)
	{
		TDTrialPet data = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData(id);
		TDKiboDuel data2 = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(KiboDuelAPI.GetCurrentLevel());
		pet.lv = ((data.trialPetLevel > 0) ? data.trialPetLevel : data2.recommendLevel);
		pet.configId = data.trialPet;
	}

	private void RefreshPetBaseInfo(PetData pet, ulong id)
	{
		PetData pet2 = StoreManager.GetStore<PetStore>().GetPet(id);
		pet.lv = pet2.lv;
		pet.rank = pet2.rank;
		pet.speed = pet2.speed;
		pet.grade = pet2.grade;
		pet.configId = pet2.configId;
		pet.special = pet2.special;
		pet.catchItem = pet2.catchItem;
		pet.baseLv = pet2.baseLv;
		pet.favorVal = pet2.favorVal;
		pet.favorLv = pet2.favorLv;
		pet.color = pet2.color;
	}

	private void RefreshNestPetBaseInfo(PetData pet, KiboDuelPetAttrInfo info)
	{
		pet.configId = (int)info.petConfId;
		pet.special = (PetSpecialType)info.special;
		pet.lv = (int)info.petLv;
		pet.color = info.petColor;
		pet.colorMatId = info.colorful;
	}

	private void RefreshArenaPetBaseInfo(PetData pet, KiboDuelPetAttrInfo info)
	{
		pet.configId = (int)info.petConfId;
		pet.special = (PetSpecialType)info.special;
		pet.lv = (int)info.petLv;
		pet.color = info.petColor;
		pet.colorMatId = info.colorful;
	}

	public void Req_SetPetDuelFormation(int slotId, List<TrialPet> petGuids, ulong heroGuid, List<UnitSkillInfo> heroSkills, int levelId, int index, Action callback)
	{
		List<TrialPet> petDuelFormationPetGuids = GetPetDuelFormationPetGuids(slotId);
		bool flag = true;
		for (int i = 0; i < petGuids.Count; i++)
		{
			if (petDuelFormationPetGuids.get_Item(i).isTrial != petGuids.get_Item(i).isTrial || petDuelFormationPetGuids.get_Item(i).id != petGuids.get_Item(i).id)
			{
				flag = false;
				break;
			}
		}
		if (flag && heroGuid != GetPetDuelFormationHeroGuid(slotId))
		{
			flag = false;
		}
		if (flag)
		{
			List<UnitSkillInfo> petDuelFormationHeroSkills = GetPetDuelFormationHeroSkills(slotId);
			if (petDuelFormationHeroSkills.Count == 0)
			{
				flag = false;
			}
			else
			{
				for (int j = 0; j < petDuelFormationHeroSkills.Count; j++)
				{
					if (petDuelFormationHeroSkills.get_Item(j).skillId != heroSkills.get_Item(j).skillId)
					{
						flag = false;
						break;
					}
				}
			}
		}
		if (flag)
		{
			return;
		}
		Protocal.Cs.PetDuelGroupInfo petDuelGroupInfo = ProtoFactory.Get<Protocal.Cs.PetDuelGroupInfo>();
		petDuelGroupInfo.slot = (uint)slotId;
		petDuelGroupInfo.petGuids.Clear();
		foreach (TrialPet petGuid in petGuids)
		{
			Protocal.Cs.TrialPet trialPet = ProtoFactory.Get<Protocal.Cs.TrialPet>();
			trialPet.isTrial = petGuid.isTrial;
			trialPet.id = petGuid.id;
			trialPet.guid = petGuid.guid;
			petDuelGroupInfo.petGuids.Add(trialPet);
		}
		petDuelGroupInfo.hero = heroGuid;
		petDuelGroupInfo.heroSkills.Clear();
		foreach (UnitSkillInfo heroSkill in heroSkills)
		{
			UnitSkillInfo unitSkillInfo = ProtoFactory.Get<UnitSkillInfo>();
			unitSkillInfo.skillId = heroSkill.skillId;
			unitSkillInfo.skillLv = heroSkill.skillLv;
			unitSkillInfo.skillSlot = heroSkill.skillSlot;
			unitSkillInfo.type = heroSkill.type;
			petDuelGroupInfo.heroSkills.Add(unitSkillInfo);
		}
		petDuelGroupInfo.duelId = (uint)levelId;
		petDuelGroupInfo.index = (uint)index;
	}

	public void Req_SetPetCurDuelFormation(int slotId, Action callback = null)
	{
	}

	public void Rsp_PetDuelFormationData(PlayerKiboDuelBase data, int errCode)
	{
		if (data == null)
		{
			return;
		}
		SetCurRealPetDuelFormationSlot((int)data.useSlot);
		SetCurPetDuelFormationSlot((int)data.useSlot);
		if (data.groups != null && data.groups.Count > 0)
		{
			foreach (Protocal.Cs.PetDuelGroupInfo group in data.groups)
			{
				List<TrialPet> list = new List<TrialPet>();
				if (group.petGuids != null)
				{
					foreach (Protocal.Cs.TrialPet petGuid in group.petGuids)
					{
						list.Add(new TrialPet
						{
							isTrial = petGuid.isTrial,
							id = petGuid.id
						});
					}
				}
				petDuelFormationGroupInfo.set_Item((int)group.slot, new PetDuelGroupInfo
				{
					slot = (int)group.slot,
					petGuids = list,
					hero = group.hero,
					heroSkills = group.heroSkills,
					levelId = (int)group.duelId,
					lockSlot = (int)group.index
				});
			}
		}
		if (setHasInitSync && data.records != null)
		{
			foreach (Protocal.Cs.PetDuelRecordInfo record in data.records)
			{
				if (record.successTime != 0L && !petDuelRecordInfo.ContainsKey((int)record.id))
				{
					HandleLevelSuccReddot((int)record.id);
				}
			}
		}
		if (data.records != null)
		{
			foreach (Protocal.Cs.PetDuelRecordInfo record2 in data.records)
			{
				petDuelRecordInfo.set_Item((int)record2.id, new PetDuelRecordInfo
				{
					id = (int)record2.id,
					star = (int)record2.star,
					successTime = record2.successTime
				});
			}
			EventAdapter<EKiboDuelStoreEvent>.instance.Dispatch(EKiboDuelStoreEvent.refreshRecordInfo);
		}
		if (data.lockedKiboDuels != null)
		{
			lockLevel.Clear();
			uint[] lockedKiboDuels = data.lockedKiboDuels;
			foreach (uint item in lockedKiboDuels)
			{
				lockLevel.Add((int)item);
			}
		}
		UpdatePetDuelAreaInfo(data.areaInfos);
		if (data.unlockSkills != null)
		{
			UpdateUnlockSkills(new List<uint>(data.unlockSkills));
		}
		EventAdapter<EKiboDuelStoreEvent>.instance.DispatchEventAsync(EKiboDuelStoreEvent.refreshFormationInfo);
		EventAdapter<EKiboDuelStoreEvent>.instance.Dispatch(EKiboDuelStoreEvent.refreshMapNodeState);
		setHasInitSync = true;
	}

	public void UpdateUnlockSkills(List<uint> unlockSkillList)
	{
	}

	public void UpdatePetDuelAreaInfo(List<PetDuelAreaInfo> areaInfos)
	{
		if (areaInfos == null)
		{
			return;
		}
		Dictionary<int, PetDuelAreaInfo> value;
		using (AzurCollectionPool<Dictionary<int, PetDuelAreaInfo>, KeyValuePair<int, PetDuelAreaInfo>>.Get(out value))
		{
			HashSet<int> value2;
			using (AzurCollectionPool<HashSet<int>, int>.Get(out value2))
			{
				foreach (PetDuelAreaInfo areaInfo in areaInfos)
				{
					value.set_Item((int)areaInfo.id, areaInfo);
				}
				foreach (PetDuelAreaInfo areaInfo2 in areaInfos)
				{
					int id = (int)areaInfo2.id;
					if (value2.Add(id))
					{
						if (!petDuelAreaInfo.ContainsKey(id))
						{
							petDuelAreaInfo.set_Item(id, new PetDuelAreaInfoData());
						}
						PetDuelAreaInfoData petDuelAreaInfoData = petDuelAreaInfo.get_Item(id);
						petDuelAreaInfoData.UpdateServerData(value.get_Item(id));
						HandAreaLevelUpgrade(petDuelAreaInfoData);
					}
				}
				EventAdapter<EKiboDuelStoreEvent>.instance.Dispatch(EKiboDuelStoreEvent.refreshAreaInfo);
			}
		}
	}

	public void HandAreaLevelUpgrade(PetDuelAreaInfoData areaInfo)
	{
		int lastLvl = areaInfo.GetLastLvl();
		if (lastLvl == -1)
		{
			return;
		}
		int lvl = areaInfo.GetLvl();
		if (lvl > lastLvl)
		{
			int id = areaInfo.GetId();
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("areaType", id);
			luaOptions.Set("fromLv", lastLvl);
			luaOptions.Set("toLv", lvl);
			HandArealLevelUpgradeReddot(id, lastLvl, lvl);
			HandleLevelUnlockReddot(id, lastLvl, lvl);
			bool flag = KiBoDuelLuaWrapper.IsInKiBoDuel();
			if (UIManager.GetPage("pageAreaLevelUpgrade") == null && UIManager.GetPage("PageFailureKiboDuel") == null && UIManager.GetPage("pagePetFinishDuel") == null && !flag)
			{
				UIManager.Open("pageAreaLevelUpgrade", luaOptions);
			}
			else
			{
				areaLvUpQueue.Enqueue((UIOptions)luaOptions);
			}
			EventAdapter<EKiboDuelStoreEvent>.instance.Dispatch(EKiboDuelStoreEvent.areaLevelChanged);
		}
	}

	public void HandArealLevelUpgradeReddot(int areaType, int oldLv, int level)
	{
		foreach (TDWorldFilterMark item in GetTdWorldFilterMarkListByMarkType(18))
		{
			int param = item.param;
			if (param != 0)
			{
				TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(param);
				int areaType2 = data.areaType;
				int areaType3 = data.areaType;
				if (areaType == areaType3 && areaType2 > oldLv && areaType2 <= level)
				{
					LuaShitManager.GetTable("L_ReddotManager").DoAction("markNew", "KiboDuel_NPC_New_%s", param);
				}
			}
		}
	}

	public void HandleLevelUnlockReddot(int areaType, int oldLv, int level)
	{
		List<TDKiboDuel> kiboDuelListByAreaType = GetKiboDuelListByAreaType(areaType);
		if (kiboDuelListByAreaType == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (TDKiboDuel item in kiboDuelListByAreaType)
		{
			int areaLevel = item.areaLevel;
			int id = item.id;
			if (areaLevel <= oldLv || areaLevel > level)
			{
				continue;
			}
			int groupIDByLevel = GetGroupIDByLevel(id);
			if (groupIDByLevel != 0)
			{
				int preLevel = GetPreLevel(id);
				if (preLevel == 0 || GetIsSuccess(preLevel))
				{
					hashSet.Add(groupIDByLevel);
				}
			}
		}
		foreach (int item2 in hashSet)
		{
			LuaShitManager.L_ReddotManager.DoAction("markNew", "KiboDuel_Group_New_%s", item2);
		}
	}

	public void HandleLevelSuccReddot(int levelId)
	{
		if (GetNextLevel(levelId) != 0 && IsUnlockAreaLevel(levelId))
		{
			int groupIDByLevel = GetGroupIDByLevel(levelId);
			LuaShitManager.L_ReddotManager.DoAction("markNew", "KiboDuel_Group_New_%s", groupIDByLevel);
		}
	}

	public void Req_CSProtoKiboDuelBattleFinish(int status, Action callback = null)
	{
	}

	public void Req_CSProtoKiboDuelStart(int duelId, Action callback = null)
	{
	}

	public void Req_CSProtoKiboDuelQuit(Action callback = null)
	{
	}

	public void Rsp_CSProtoKiboDuelAttrInfoSync(KiboDuelAllPetAttrInfo data)
	{
		foreach (KiboDuelPetAttrInfo info in data.infos)
		{
			trialPetGuids.set_Item(info.petGuid.id, info.petGuid.guid);
		}
		if (data?.heroInfo != null)
		{
			curHeroGuid = data.heroInfo.heroGuid;
		}
	}

	public void Rsp_CSProtoKiboDuelBattleFinish(CSLvUpPetRsp data)
	{
		if (data?.infos == null)
		{
			return;
		}
		petExpInfo.Clear();
		foreach (LvUpPetShowInfo info in data.infos)
		{
			petExpInfo.Add(new PetExpInfo
			{
				guid = info.petGuid,
				oldLevel = (int)info.oldLv,
				nowLevel = (int)info.nowLv,
				oldExp = (int)info.oldExp,
				nowExp = (int)info.nowExp
			});
		}
	}

	public void Req_CSProtoKiboRealStart(Action callback)
	{
	}

	public void Req_CSProtoKiboDuelGetGroup(int levelId, Action callback)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)levelId;
		NetManager.SendMessage(CSProtoIDType.CSProtoKiboDuelGetGroup, cSUint, (int errCode, object data) =>
		{
			if (callback != null)
			{
				callback();
			}
		});
	}

	public void Req_CSProtoKiboDuelGetAreaRearwd(int areaType, int level, Action callback)
	{
		CSKiboDuelGetAreaReward cSKiboDuelGetAreaReward = ProtoFactory.Get<CSKiboDuelGetAreaReward>();
		cSKiboDuelGetAreaReward.area = (uint)areaType;
		cSKiboDuelGetAreaReward.lvl = (uint)level;
		HashSet<ulong> ownedPetGuids = SnapshotOwnedPetGuids();
		NetManager.SendMessage(CSProtoIDType.CSProtoKiboDuelGetAreaReward, cSKiboDuelGetAreaReward, (int errCode, object rspData) =>
		{
			if (errCode <= 0)
			{
				DataUtil.OnHandleShowRewardWithShowType(errCode, rspData, 3, null, needCombine: true);
				ShowGetPetPageOnPetReward(areaType, level, ownedPetGuids);
				if (callback != null)
				{
					callback();
				}
			}
		});
	}

	private static HashSet<ulong> SnapshotOwnedPetGuids()
	{
		HashSet<ulong> hashSet = new HashSet<ulong>();
		PetStore store = StoreManager.GetStore<PetStore>();
		if (store == null)
		{
			return hashSet;
		}
		foreach (ulong key in store.GetOwnPetDic().Keys)
		{
			hashSet.Add(key);
		}
		return hashSet;
	}

	private void ShowGetPetPageOnPetReward(int areaType, int level, HashSet<ulong> ownedPetGuids)
	{
		if (ownedPetGuids == null || !HasPetReward(areaType, level))
		{
			return;
		}
		PetStore store = StoreManager.GetStore<PetStore>();
		if (store == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, PetData> item in store.GetOwnPetDic())
		{
			if (!ownedPetGuids.Contains(item.Key))
			{
				AzurWorld.RewardManager?.RequestTaskPetPage(item.Key);
			}
		}
	}

	private bool HasPetReward(int areaType, int level)
	{
		TDKiboDuelAreaLevel kiboDuelArealLevelConfigByAreaTypeAndLevel = GetKiboDuelArealLevelConfigByAreaTypeAndLevel(areaType, level);
		if (kiboDuelArealLevelConfigByAreaTypeAndLevel.rowOffset == 0)
		{
			return false;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(kiboDuelArealLevelConfigByAreaTypeAndLevel.reward);
		if (list == null)
		{
			return false;
		}
		foreach (RewardData item in list)
		{
			if (item.itemType == 5 || item.itemType == 30 || item.itemType == 44)
			{
				return true;
			}
		}
		return false;
	}

	public void ClearPetData()
	{
		petDict?.Clear();
	}

	public void Req_SetPetDuelArenaFormation(int slotId, List<TrialPet> petGuids, ulong heroGuid, List<UnitSkillInfo> heroSkills, int levelId, int index, Action callback = null, bool applyFormation = false)
	{
		CSChangeKiboDuelGroupInfo cSChangeKiboDuelGroupInfo = ProtoFactory.Get<CSChangeKiboDuelGroupInfo>();
		cSChangeKiboDuelGroupInfo.type = 6u;
		cSChangeKiboDuelGroupInfo.group = ProtoFactory.Get<Protocal.Cs.PetDuelGroupInfo>();
		cSChangeKiboDuelGroupInfo.group.slot = (uint)slotId;
		cSChangeKiboDuelGroupInfo.group.petGuids.Clear();
		if (petGuids != null)
		{
			foreach (TrialPet petGuid in petGuids)
			{
				Protocal.Cs.TrialPet trialPet = ProtoFactory.Get<Protocal.Cs.TrialPet>();
				trialPet.isTrial = petGuid.isTrial;
				trialPet.id = petGuid.id;
				trialPet.guid = petGuid.guid;
				cSChangeKiboDuelGroupInfo.group.petGuids.Add(trialPet);
			}
		}
		cSChangeKiboDuelGroupInfo.group.hero = heroGuid;
		cSChangeKiboDuelGroupInfo.group.heroSkills.Clear();
		if (heroSkills != null)
		{
			foreach (UnitSkillInfo heroSkill in heroSkills)
			{
				UnitSkillInfo unitSkillInfo = ProtoFactory.Get<UnitSkillInfo>();
				unitSkillInfo.skillId = heroSkill.skillId;
				unitSkillInfo.skillLv = heroSkill.skillLv;
				unitSkillInfo.skillSlot = heroSkill.skillSlot;
				unitSkillInfo.type = heroSkill.type;
				cSChangeKiboDuelGroupInfo.group.heroSkills.Add(unitSkillInfo);
			}
		}
		cSChangeKiboDuelGroupInfo.group.duelId = (uint)levelId;
		cSChangeKiboDuelGroupInfo.group.index = (uint)index;
		NetManager.SendMessage(CSProtoIDType.CSProtoKiboDuelGroupChange, cSChangeKiboDuelGroupInfo, (int errCode, object rspData) =>
		{
			if (errCode <= 0)
			{
				if (applyFormation)
				{
					Req_SetPetCurDuelArenaFormation(slotId, callback);
				}
				else if (callback != null)
				{
					callback();
				}
			}
		});
	}

	public void Req_SetPetCurDuelArenaFormation(int slotId, Action callback = null)
	{
		CSSetKiboDuelCurGroup cSSetKiboDuelCurGroup = ProtoFactory.Get<CSSetKiboDuelCurGroup>();
		cSSetKiboDuelCurGroup.type = 6u;
		cSSetKiboDuelCurGroup.curGroup = (uint)slotId;
		NetManager.SendMessage(CSProtoIDType.CSProtoSetKiboDuelCurGroup, cSSetKiboDuelCurGroup, (int errCode, object rspData) =>
		{
			if (errCode <= 0 && callback != null)
			{
				callback();
			}
		});
	}

	public PetData GetNestPet(ulong id, bool isCreate = false)
	{
		if (!petDict.TryGetValue(id, out var value) & isCreate)
		{
			value = StoreManager.GetStore<PetStore>().GetClonePet(id);
			petDict.Add(id, value);
		}
		return value;
	}

	public PetData GetPet(ulong id, bool isCreate = false)
	{
		if (!petDict.TryGetValue(id, out var value) & isCreate)
		{
			value = StoreManager.GetStore<PetStore>().GetClonePet(id);
			petDict.Add(id, value);
		}
		return value;
	}

	public Azur.Gameplay.PlayerModule.HeroData GetHero(ulong guId)
	{
		if (heroDict.TryGetValue(guId, out var value))
		{
			return value;
		}
		return null;
	}

	public PetData GetClonePet(ulong id)
	{
		PetData pet = GetPet(id, isCreate: true);
		if (pet == null)
		{
			return null;
		}
		PetData petData = new PetData(id)
		{
			configId = pet.configId,
			guid = pet.guid,
			lv = pet.lv,
			rank = pet.rank,
			special = pet.special,
			catchItem = pet.catchItem,
			baseLv = pet.baseLv,
			favorVal = pet.favorVal,
			favorLv = pet.favorLv,
			color = pet.color,
			cardIndex = pet.cardIndex,
			wearSkinId = pet.wearSkinId,
			colorMatId = pet.colorMatId
		};
		foreach (KeyValuePair<int, int> item in pet.skillDic)
		{
			petData.skillDic.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> item2 in pet.attrDict)
		{
			Lens.Gameplay.Modules.BigWorld.AttrInfo value = new Lens.Gameplay.Modules.BigWorld.AttrInfo
			{
				id = item2.Value.id,
				percent = item2.Value.percent,
				baseValue = item2.Value.baseValue,
				extraValue = item2.Value.extraValue
			};
			petData.attrDict.Add(item2.Key, value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> inherentSkill in pet.inherentSkills)
		{
			InjectData.SkillInfo value2 = new InjectData.SkillInfo
			{
				skillId = inherentSkill.Value.skillId,
				level = inherentSkill.Value.level,
				skillSlot = inherentSkill.Value.skillSlot,
				type = inherentSkill.Value.type
			};
			petData.inherentSkills.Add(inherentSkill.Key, value2);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> geneSkill in pet.geneSkills)
		{
			InjectData.SkillInfo value3 = new InjectData.SkillInfo
			{
				skillId = geneSkill.Value.skillId,
				level = geneSkill.Value.level,
				skillSlot = geneSkill.Value.skillSlot,
				type = geneSkill.Value.type
			};
			petData.geneSkills.Add(geneSkill.Key, value3);
		}
		return petData;
	}

	public List<int> GetNpcLevelIds()
	{
		if (curLevelIds.TryGetValue(curChallengeGroupId, out var value))
		{
			return value;
		}
		curLevelIds.set_Item(curChallengeGroupId, new List<int>());
		foreach (KeyValuePair<int, TDDungeon> item in TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance())
		{
			TDDungeon value2 = item.Value;
			if (value2.groupId == curChallengeGroupId)
			{
				curLevelIds.get_Item(curChallengeGroupId).Add(value2.id);
			}
		}
		curLevelIds.get_Item(curChallengeGroupId).Sort((int left, int right) =>
		{
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(left);
			TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(right);
			return data.dungeonGroupOrder - data2.dungeonGroupOrder;
		});
		return curLevelIds.get_Item(curChallengeGroupId);
	}

	public bool CheckLevelUnlocked(int levelId)
	{
		List<int> npcLevelIds = GetNpcLevelIds();
		for (int num = npcLevelIds.Count - 1; num >= 0; num--)
		{
			if (GetIsSuccess(npcLevelIds.get_Item(num)) && (levelId == npcLevelIds.get_Item(num) || levelId == npcLevelIds.get_Item(num) + 1))
			{
				return true;
			}
		}
		return npcLevelIds.get_Item(0) == levelId;
	}

	public bool CheckAreaUnlocked(int areaId)
	{
		if (areaId <= 0)
		{
			return false;
		}
		bool result = true;
		IReadOnlyList<IReadOnlyList<int>> unlockConditionList = TDBaseTable<TDAreaTable, TDArea, int>.GetData(areaId).UnlockConditionList;
		for (int i = 0; i < unlockConditionList.Count; i++)
		{
			if (unlockConditionList.get_Item(i).Count > 0)
			{
				List<int> cond = unlockConditionList.get_Item(i).ToList();
				result = AzurWorld.ConditionMgr.CheckCond(cond);
			}
		}
		return result;
	}

	public int GetDefaultSelectLevelId()
	{
		List<int> npcLevelIds = GetNpcLevelIds();
		for (int num = npcLevelIds.Count - 1; num >= 0; num--)
		{
			if (CheckLevelUnlocked(npcLevelIds.get_Item(num)))
			{
				return npcLevelIds.get_Item(num);
			}
		}
		return npcLevelIds.get_Item(0);
	}

	public int GetCurPetDuelFormationSlot()
	{
		if (TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().IsKiboLock(GetCurChallengeLevelId()) || GetIsTrailPetLevel())
		{
			return 98;
		}
		return curUseFormationSlot;
	}

	public void SetCurPetDuelFormationSlot(int slotId)
	{
		if (!TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().IsKiboLock(GetCurChallengeLevelId()))
		{
			if (slotId < 1)
			{
				slotId = 1;
			}
			curUseFormationSlot = slotId;
		}
	}

	public int GetCurRealPetDuelFormationSlot()
	{
		if (TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().IsKiboLock(GetCurChallengeLevelId()))
		{
			return 98;
		}
		return curRealUseFormationSlot;
	}

	public void SetCurRealPetDuelFormationSlot(int slotId)
	{
		if (!TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().IsKiboLock(GetCurChallengeLevelId()))
		{
			curRealUseFormationSlot = slotId;
		}
	}

	public PetDuelGroupInfo GetPetDuelFormationGroupInfo(int slotId)
	{
		if (petDuelFormationGroupInfo.ContainsKey(slotId))
		{
			return petDuelFormationGroupInfo.get_Item(slotId);
		}
		return GetDefaultKiboList(slotId);
	}

	public PetDuelGroupInfo GetDefaultKiboList(int slotId)
	{
		if (!Macro.IsKiboDuelSimulator)
		{
			return new PetDuelGroupInfo();
		}
		if (petDuelFormationGroupInfo.ContainsKey(slotId))
		{
			return petDuelFormationGroupInfo.get_Item(slotId);
		}
		petDuelFormationGroupInfo.set_Item(slotId, new PetDuelGroupInfo());
		List<TrialPet> list = new List<TrialPet>();
		for (int i = 0; i <= 7; i++)
		{
			list.Add(new TrialPet
			{
				isTrial = false,
				id = 100uL + (ulong)i,
				guid = 100uL + (ulong)i
			});
			trialPetGuids.set_Item(100uL + (ulong)i, 100uL + (ulong)i);
		}
		List<int> playerSkillList = KiboDuelSimulatorManager.instance.kiboDuelTeam.heroData.playerSkillList;
		List<UnitSkillInfo> list2 = new List<UnitSkillInfo>();
		for (int j = 0; j <= 1; j++)
		{
			list2.Add(new UnitSkillInfo
			{
				skillId = (uint)playerSkillList.get_Item(j)
			});
		}
		petDuelFormationGroupInfo.set_Item(slotId, new PetDuelGroupInfo
		{
			slot = slotId,
			petGuids = list,
			hero = (ulong)KiboDuelSimulatorManager.instance.kiboDuelTeam.heroData.GetEntityId(),
			heroSkills = list2,
			levelId = 1001,
			lockSlot = 0
		});
		return petDuelFormationGroupInfo.get_Item(slotId);
	}

	public List<TrialPet> GetPetDuelFormationPetGuids(int slotId)
	{
		PetDuelGroupInfo petDuelGroupInfo = GetPetDuelFormationGroupInfo(slotId);
		if (petDuelGroupInfo.petGuids != null && petDuelGroupInfo.petGuids.Count > 0)
		{
			return petDuelGroupInfo.petGuids;
		}
		List<TrialPet> list = new List<TrialPet>();
		for (int i = 0; i <= 7; i++)
		{
			list.Add(new TrialPet
			{
				isTrial = false,
				id = 0uL
			});
		}
		return list;
	}

	public ulong GetPetDuelFormationHeroGuid(int slotId)
	{
		int id = GetCurChallengeLevelId();
		if (AzurWorld.KiboDuelSystemMgr.IsTrialDuel(id))
		{
			return curHeroGuid;
		}
		PetDuelGroupInfo petDuelGroupInfo = GetPetDuelFormationGroupInfo(slotId);
		if (petDuelGroupInfo.hero == 0)
		{
			return 0uL;
		}
		return petDuelGroupInfo.hero;
	}

	public List<UnitSkillInfo> GetPetDuelFormationHeroSkills(int slotId)
	{
		PetDuelGroupInfo petDuelGroupInfo = GetPetDuelFormationGroupInfo(slotId);
		if (petDuelGroupInfo.heroSkills != null)
		{
			return petDuelGroupInfo.heroSkills;
		}
		return new List<UnitSkillInfo>();
	}

	public int GetCurChallengeLevelId()
	{
		return curChallengeLevelId;
	}

	public int GetTrialPetLevel(int level)
	{
		if (level > 0)
		{
			return level;
		}
		return TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(curChallengeLevelId).recommendLevel;
	}

	public void SetCurChallengeLevelId(int levelId)
	{
		curChallengeLevelId = levelId;
	}

	public string GetChapterChallengeSuccessSaveKey(int chapterId)
	{
		return $"{AzurWorld.playerMgr.myPlayerId}_pageDuelChapterPass_{chapterId}";
	}

	public string GetModeChallengeSuccessSaveKey(int modeId)
	{
		return $"{AzurWorld.playerMgr.myPlayerId}_pageDuelModeUnlock_{modeId}";
	}

	public string GetLastLevelIdSaveKey(int modeId = -1)
	{
		if (modeId == -1)
		{
			return $"{AzurWorld.playerMgr.myPlayerId}_pageDuelLastChallengeLevelId";
		}
		return $"{AzurWorld.playerMgr.myPlayerId}_pageDuelLastChallengeLevelId_{modeId}";
	}

	public int GetLastChapterModeLevelId()
	{
		if (lastChapterModeLevelId == -1)
		{
			List<TDKiboDuelGroup> chapterLevelInfoOfKiboDuelGroupTable = GetChapterLevelInfoOfKiboDuelGroupTable(GetModeInfoOfKiboDuelChapterTable(1).get_Item(0).id);
			lastChapterModeLevelId = chapterLevelInfoOfKiboDuelGroupTable.get_Item(0).id;
		}
		return lastChapterModeLevelId;
	}

	public void SetLastChapterModeLevelId(int levelId)
	{
		lastChapterModeLevelId = levelId;
	}

	public int GetCurChallengeGroupId()
	{
		return curChallengeGroupId;
	}

	public void SetCurChallengeGroupId(int groupId)
	{
		curChallengeGroupId = groupId;
	}

	public List<TrialPet> GetCurPetDuelFormationPetGuids()
	{
		return GetPetDuelFormationPetGuids(GetCurPetDuelFormationSlot());
	}

	public ulong GetCurPetDuelFormationHeroGuid()
	{
		return GetPetDuelFormationHeroGuid(GetCurPetDuelFormationSlot());
	}

	public List<UnitSkillInfo> GetCurPetDuelFormationHeroSkills()
	{
		return GetPetDuelFormationHeroSkills(GetCurPetDuelFormationSlot());
	}

	public PetDuelRecordInfo GetKiBoDuelLevelInfo(int levelId)
	{
		petDuelRecordInfo.TryGetValue(levelId, out var value);
		return value;
	}

	public bool GetIsSuccess(int levelId)
	{
		PetDuelRecordInfo kiBoDuelLevelInfo = GetKiBoDuelLevelInfo(levelId);
		if (kiBoDuelLevelInfo != null)
		{
			return kiBoDuelLevelInfo.successTime != 0;
		}
		return false;
	}

	public bool GetIsUnlock(int levelId)
	{
		bool flag = IsUnlockAreaLevel(levelId);
		if (!flag)
		{
			return false;
		}
		bool flag2 = lockLevel.Contains(levelId);
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	public int GetKiBoDuelStar(int levelId)
	{
		return GetKiBoDuelLevelInfo(levelId)?.star ?? 0;
	}

	private List<string> GetChallengeStrList(int levelId)
	{
		if (challengeStrList == null)
		{
			challengeStrList = new Dictionary<int, List<string>>();
		}
		if (challengeStrList.ContainsKey(levelId))
		{
			return challengeStrList.get_Item(levelId);
		}
		string challenge = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId).challenge;
		List<string> list = new List<string>();
		challenge.ToListString(list, '|');
		challengeStrList.Add(levelId, list);
		return list;
	}

	public bool GetKiBoDuelNpcShow(int levelId)
	{
		List<string> list = GetChallengeStrList(levelId);
		int num = GetKiBoDuelStar(levelId);
		for (int i = 0; i < list.Count; i++)
		{
			if ((num & 1) == 0)
			{
				return false;
			}
			num >>= 1;
		}
		return true;
	}

	public int GetKiBoDuelStarNum(int levelId)
	{
		int num = 0;
		for (int num2 = GetKiBoDuelStar(levelId); num2 > 0; num2 >>= 1)
		{
			num++;
		}
		return num;
	}

	public int GetChallengeCount(int levelId)
	{
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId);
		List<string> list = new List<string>();
		data.challenge.ToListString(list, '|');
		return list.Count;
	}

	public bool CheckSkillCanUse(int levelId, int skillId)
	{
		return TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId).skillList.Contains(skillId);
	}

	public int GetCanUseSkillNum()
	{
		if (canUseSkillNum == -1)
		{
			canUseSkillNum = TDGameTable.GetData("KIBO_DUEL_FORMATION_CHAR_SKILL_NUM").intVal;
		}
		return canUseSkillNum;
	}

	public List<int> GetCanUseSkillPool()
	{
		if (canUseSkillPool == null)
		{
			canUseSkillPool = new List<int>();
		}
		return canUseSkillPool;
	}

	public List<int> GetDefaultSkillIds(int levelId)
	{
		return new List<int>();
	}

	public List<UnitSkillInfo> GetDefaultSkillInfos(int levelId)
	{
		return new List<UnitSkillInfo>();
	}

	public bool CheckChapterModeUnlock(int modeId, bool bShowTips)
	{
		TDKiboDuelChapter tDKiboDuelChapter = GetModeInfoOfKiboDuelChapterTable(modeId).get_Item(1);
		List<int> cond = AzurWorld.ConditionMgr.ParseConditionStr(tDKiboDuelChapter.condition);
		int condId = AzurWorld.ConditionMgr.CreateCond(cond, null);
		IWorldCond cond2 = AzurWorld.ConditionMgr.GetCond(condId);
		bool flag = cond2.CheckCond();
		if (!bShowTips)
		{
			return flag;
		}
		if (!flag)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", cond2.ShowMsg());
			return false;
		}
		return true;
	}

	public bool CheckChapterUnlock(int chapterId, bool bShowTips)
	{
		TDKiboDuelChapter data = TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetData(chapterId);
		Dictionary<int, TDKiboDuelChapter> modeInfoOfKiboDuelChapterTable = GetModeInfoOfKiboDuelChapterTable(data.mode);
		TDKiboDuelChapter tDKiboDuelChapter = (modeInfoOfKiboDuelChapterTable.ContainsKey(data.index - 1) ? modeInfoOfKiboDuelChapterTable.get_Item(data.index - 1) : default(TDKiboDuelChapter));
		if (tDKiboDuelChapter != default(TDKiboDuelChapter))
		{
			foreach (int item in tDKiboDuelChapter.kiboDuelGroupId)
			{
				if (!GetIsSuccess(item))
				{
					if (bShowTips)
					{
						WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_petDuelStore_02"));
					}
					return false;
				}
			}
		}
		List<int> cond = AzurWorld.ConditionMgr.ParseConditionStr(data.condition);
		int condId = AzurWorld.ConditionMgr.CreateCond(cond, null);
		IWorldCond cond2 = AzurWorld.ConditionMgr.GetCond(condId);
		bool flag = cond2.CheckCond();
		if (!bShowTips)
		{
			return flag;
		}
		if (!flag)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", cond2.ShowMsg());
			return false;
		}
		return true;
	}

	public bool CheckChapterLevelUnlocked(int levelId, bool bShowTips)
	{
		TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetData(levelId);
		List<int> preConditionOfKiboDuelGroupTable = GetPreConditionOfKiboDuelGroupTable(levelId);
		if (preConditionOfKiboDuelGroupTable.Count == 0)
		{
			return true;
		}
		foreach (int item in preConditionOfKiboDuelGroupTable)
		{
			if (!GetIsSuccess(item))
			{
				if (bShowTips)
				{
					WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_petDuelStore_01"));
				}
				return false;
			}
		}
		return true;
	}

	public bool CheckPetValid(TrialPet pet, int levelId)
	{
		if (pet.id == 0)
		{
			return true;
		}
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId);
		if (data == null)
		{
			return true;
		}
		int levelType = data.levelType;
		List<int> kiboList = data.kiboList;
		if (pet.isTrial && (kiboList == null || !kiboList.Contains((int)pet.id)))
		{
			return false;
		}
		if (levelType == 1)
		{
			return true;
		}
		if (pet.isTrial && levelType == 0)
		{
			return false;
		}
		if (!pet.isTrial && levelType == 2)
		{
			return false;
		}
		return true;
	}

	public ulong GetTrialPetGuid(ulong id)
	{
		ulong num = (trialPetGuids.ContainsKey(id) ? trialPetGuids.get_Item(id) : 0);
		if (num == 0L)
		{
			num = id;
		}
		return num;
	}

	public List<string> GetPetName(List<TrialPet> data)
	{
		Dictionary<int, List<PetInfoGpn>> dictionary = new Dictionary<int, List<PetInfoGpn>>();
		List<string> list = new List<string>();
		for (int i = 0; i < data.Count; i++)
		{
			int index = i;
			TrialPet trialPet = data.get_Item(i);
			if (trialPet.id == 0)
			{
				list.Add(string.Empty);
				continue;
			}
			if (trialPet.isTrial)
			{
				int trialPet2 = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData((int)trialPet.id).trialPet;
				string value = TDBaseTable<TDPetTable, TDPet, int>.GetData(trialPet2).name.value;
				int num = CheckRepeatName(dictionary, trialPet2, value);
				if (num > 0)
				{
					if (num == 1)
					{
						list.set_Item(dictionary.get_Item(trialPet2).get_Item(0).index, value + nameEnumList.get_Item(num - 1));
					}
					string item = value + nameEnumList.get_Item(num);
					dictionary.get_Item(trialPet2).Add(new PetInfoGpn
					{
						name = value,
						index = index
					});
					list.Add(item);
				}
				else
				{
					dictionary.set_Item(trialPet2, new List<PetInfoGpn>());
					dictionary.get_Item(trialPet2).Add(new PetInfoGpn
					{
						name = value,
						index = index
					});
					list.Add(value);
				}
				continue;
			}
			PetData pet = StoreManager.GetStore<PetStore>().GetPet(trialPet.id);
			if (pet == null)
			{
				list.Add(string.Empty);
				continue;
			}
			int num2 = CheckRepeatName(dictionary, pet.configId, pet.petName);
			if (num2 > 0)
			{
				if (num2 == 1)
				{
					list.set_Item(dictionary.get_Item(pet.configId).get_Item(0).index, pet.petName + nameEnumList.get_Item(num2 - 1));
				}
				string item2 = pet.GetPetName() + nameEnumList.get_Item(num2);
				dictionary.get_Item(pet.configId).Add(new PetInfoGpn
				{
					name = pet.petName,
					index = index
				});
				list.Add(item2);
			}
			else
			{
				dictionary.set_Item(pet.configId, new List<PetInfoGpn>());
				dictionary.get_Item(pet.configId).Add(new PetInfoGpn
				{
					name = pet.petName,
					index = index
				});
				list.Add(pet.petName);
			}
		}
		return list;
	}

	private static int CheckRepeatName(Dictionary<int, List<PetInfoGpn>> petInfo, int cfgId, string name)
	{
		if (!petInfo.TryGetValue(cfgId, out var value))
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).name == name)
			{
				num++;
			}
		}
		return num;
	}

	public string GetPetNameBySlot(int slotIndex)
	{
		return GetPetName(GetCurPetDuelFormationPetGuids()).get_Item(slotIndex);
	}

	public List<PetExpInfo> GetPetExpInfo()
	{
		return petExpInfo;
	}

	public void ResetPetExpInfo()
	{
		petExpInfo.Clear();
	}

	public bool IsLockKiBo(int formationSlotId, int slotIndex)
	{
		PetDuelGroupInfo petDuelGroupInfo = GetPetDuelFormationGroupInfo(formationSlotId);
		return slotIndex <= petDuelGroupInfo.lockSlot;
	}

	public Dictionary<int, PetDuelAreaInfoData> GetPetDuelAreaInfos()
	{
		return petDuelAreaInfo;
	}

	public PetDuelAreaInfoData GetAreaInfo(int areaType)
	{
		if (!petDuelAreaInfo.ContainsKey(areaType))
		{
			return null;
		}
		return petDuelAreaInfo.get_Item(areaType);
	}

	public List<int> GetLevelUnLockSkill(int areaType, int level)
	{
		return new List<int>();
	}

	public int GetAreaLevel(int areaType)
	{
		return GetAreaInfo(areaType)?.GetLvl() ?? 1;
	}

	public int GetAreaExp(int areaType)
	{
		return GetAreaInfo(areaType)?.GetExp() ?? 0;
	}

	public List<int> GetAreaCompleteLevel(int areaType)
	{
		PetDuelAreaInfoData areaInfo = GetAreaInfo(areaType);
		if (areaInfo == null)
		{
			return new List<int>();
		}
		return areaInfo.GetCompleteLvls();
	}

	public int GetAreaLevelStatus(int areaType, int level)
	{
		return GetAreaInfo(areaType)?.GetLvlStatus(level) ?? 2;
	}

	public UIOptions DeQueueAreaLevelUpInfo()
	{
		if (areaLvUpQueue.Count > 0)
		{
			return areaLvUpQueue.Dequeue();
		}
		return null;
	}

	public void ToNextAreaLevelUp()
	{
		UIOptions options = DeQueueAreaLevelUpInfo();
		if (options != null)
		{
			TimerMgr.instance.Once((float deltaTime) =>
			{
				UIManager.Open("pageAreaLevelUpgrade", options);
			}, 1f, "ToNextAreaLevelUp");
		}
	}

	public string GetAreaLevelRewardReddotKey(int areaType, int level)
	{
		string text = $"{areaType}_{level}";
		return "kiBoDuelAreaLevel_Reward_" + text;
	}

	public bool IsUnlockSkill(int skillId)
	{
		return unlockSkills.ContainsKey(skillId);
	}

	public Dictionary<int, int> GetUnlockSkills()
	{
		return unlockSkills;
	}

	public bool IsUnlockAreaLevel(int levelId)
	{
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId);
		if (data == null)
		{
			return false;
		}
		int areaLevel = data.areaLevel;
		if (areaLevel == 0)
		{
			return true;
		}
		int areaType = data.areaType;
		return GetAreaLevel(areaType) >= areaLevel;
	}

	public Tuple<bool, List<AreaLevelRewardData>> GetAreaLevelRewards(int areaType, int level)
	{
		List<RewardData> list = DataUtil.ParseRewardConfig(GetKiboDuelArealLevelConfigByAreaTypeAndLevel(areaType, level).reward);
		if (list == null || list.Count == 0)
		{
			return new Tuple<bool, List<AreaLevelRewardData>>(item1: false, null);
		}
		List<AreaLevelRewardData> list2 = new List<AreaLevelRewardData>();
		foreach (RewardData item in list)
		{
			list2.Add(new AreaLevelRewardData
			{
				itemId = item.itemId,
				itemType = item.itemType,
				itemNum = item.itemNum
			});
		}
		bool isReceived = GetAreaLevelStatus(areaType, level) == 3;
		foreach (AreaLevelRewardData item2 in list2)
		{
			item2.isReceived = isReceived;
		}
		return new Tuple<bool, List<AreaLevelRewardData>>(item1: true, list2);
	}

	public void ResetAreaLevelRecordData()
	{
		foreach (KeyValuePair<int, PetDuelAreaInfoData> item in petDuelAreaInfo)
		{
			item.Value.ResetRecordData();
		}
	}

	public PetData GetDuelPetItem(ulong guid)
	{
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(guid);
		if (pet != null && pet.configId != 0)
		{
			return pet;
		}
		pet = GetPet(guid);
		if (pet == null || pet.configId == 0)
		{
			return null;
		}
		return pet;
	}

	public List<PetExpInfo> GetDefaultPetExpInfos()
	{
		List<KiboDuelFormationPetInfo> petGuids = AzurWorld.KiboDuelSystemMgr.GetPetGuids();
		List<PetExpInfo> list = new List<PetExpInfo>();
		for (int i = 0; i < petGuids.Count; i++)
		{
			KiboDuelFormationPetInfo kiboDuelFormationPetInfo = petGuids.get_Item(i);
			PetData duelPetItem = GetDuelPetItem(kiboDuelFormationPetInfo.guid);
			if (duelPetItem != null)
			{
				int num = duelPetItem.PetLv();
				int exp = (int)duelPetItem.GetExp();
				list.Add(new PetExpInfo
				{
					guid = kiboDuelFormationPetInfo.guid,
					oldLevel = num,
					nowLevel = num,
					oldExp = exp,
					nowExp = exp
				});
			}
		}
		return list;
	}

	public bool GetIsUnlockLevelInGroup(int levelId, int groupId)
	{
		return GetIsUnlock(levelId);
	}

	public bool IsGroupAllSuccessClear(int groupId)
	{
		List<int> levelGroup = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(groupId).levelGroup;
		for (int i = 0; i < levelGroup.Count; i++)
		{
			int levelId = levelGroup.get_Item(i);
			if (!GetIsUnlockLevelInGroup(levelId, groupId))
			{
				break;
			}
			if (!GetIsSuccess(levelId))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsLevelGroupUnlock(int groupId)
	{
		TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(groupId);
		if (data.levelGroup == null || data.levelGroup.Count == 0)
		{
			return false;
		}
		int levelId = data.levelGroup.get_Item(0);
		return IsUnlockAreaLevel(levelId);
	}

	public int GetGroupIDByLevel(int levelId)
	{
		if (level2GroupDict.Count == 0)
		{
			foreach (KeyValuePair<int, TDKiboDuelNpcLevelGroup> item in TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance())
			{
				TDKiboDuelNpcLevelGroup value = item.Value;
				int id = value.id;
				if (value.levelGroup == null)
				{
					continue;
				}
				foreach (int item2 in value.levelGroup)
				{
					level2GroupDict.set_Item(item2, id);
				}
			}
		}
		level2GroupDict.TryGetValue(levelId, out var value2);
		return value2;
	}

	public int GetPreLevel(int levelId)
	{
		int groupIDByLevel = GetGroupIDByLevel(levelId);
		if (groupIDByLevel == 0)
		{
			return 0;
		}
		TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(groupIDByLevel);
		if (data.levelGroup == null)
		{
			return 0;
		}
		for (int i = 0; i < data.levelGroup.Count; i++)
		{
			if (data.levelGroup.get_Item(i) == levelId)
			{
				if (i == 0)
				{
					return 0;
				}
				return data.levelGroup.get_Item(i - 1);
			}
		}
		return 0;
	}

	public int GetNextLevel(int levelId)
	{
		int groupIDByLevel = GetGroupIDByLevel(levelId);
		if (groupIDByLevel == 0)
		{
			return 0;
		}
		TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(groupIDByLevel);
		if (data.levelGroup == null)
		{
			return 0;
		}
		for (int i = 0; i < data.levelGroup.Count; i++)
		{
			if (data.levelGroup.get_Item(i) == levelId)
			{
				if (i == data.levelGroup.Count - 1)
				{
					return 0;
				}
				return data.levelGroup.get_Item(i + 1);
			}
		}
		return 0;
	}

	public bool GetIsTrailPetLevel()
	{
		List<int> kiboList = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(GetCurChallengeLevelId()).kiboList;
		if (kiboList != null)
		{
			return kiboList.Count > 0;
		}
		return false;
	}

	public int GetCurPetDuelArenaFormationSlot()
	{
		return AzurWorld.KiboArenaSystemMgr.GetKiboArenaDuelCurFormationSlot();
	}

	public PetDuelGroupInfo GetPetDuelArenaFormationGroupInfo(int slotId)
	{
		Lens.Gameplay.KiboArenaSystem.PetDuelGroupInfo kiboArenaDuelSlotFormationData = AzurWorld.KiboArenaSystemMgr.GetKiboArenaDuelSlotFormationData(slotId);
		List<TrialPet> list = new List<TrialPet>();
		if (kiboArenaDuelSlotFormationData.petGuids != null)
		{
			foreach (Protocal.Cs.TrialPet petGuid in kiboArenaDuelSlotFormationData.petGuids)
			{
				list.Add(new TrialPet
				{
					isTrial = petGuid.isTrial,
					id = petGuid.id,
					guid = petGuid.guid
				});
			}
		}
		return new PetDuelGroupInfo
		{
			slot = kiboArenaDuelSlotFormationData.slot,
			petGuids = list,
			hero = kiboArenaDuelSlotFormationData.hero,
			heroSkills = kiboArenaDuelSlotFormationData.heroSkills,
			levelId = kiboArenaDuelSlotFormationData.levelId,
			lockSlot = kiboArenaDuelSlotFormationData.lockSlot
		};
	}

	public List<TrialPet> GetPetDuelArenaFormationPetGuids(int slotId)
	{
		PetDuelGroupInfo petDuelArenaFormationGroupInfo = GetPetDuelArenaFormationGroupInfo(slotId);
		if (petDuelArenaFormationGroupInfo.petGuids != null && petDuelArenaFormationGroupInfo.petGuids.Count > 0)
		{
			return petDuelArenaFormationGroupInfo.petGuids;
		}
		List<TrialPet> list = new List<TrialPet>();
		for (int i = 0; i <= 7; i++)
		{
			list.Add(new TrialPet
			{
				isTrial = false,
				id = 0uL
			});
		}
		return list;
	}

	public ulong GetPetDuelArenaFormationHeroGuid(int slotId)
	{
		int id = GetCurChallengeLevelId();
		if (AzurWorld.KiboDuelSystemMgr.IsTrialDuel(id))
		{
			return curHeroGuid;
		}
		PetDuelGroupInfo petDuelArenaFormationGroupInfo = GetPetDuelArenaFormationGroupInfo(slotId);
		if (petDuelArenaFormationGroupInfo.hero == 0)
		{
			return 0uL;
		}
		return petDuelArenaFormationGroupInfo.hero;
	}

	public List<UnitSkillInfo> GetPetDuelArenaFormationHeroSkills(int slotId)
	{
		PetDuelGroupInfo petDuelArenaFormationGroupInfo = GetPetDuelArenaFormationGroupInfo(slotId);
		if (petDuelArenaFormationGroupInfo.heroSkills != null)
		{
			return petDuelArenaFormationGroupInfo.heroSkills;
		}
		return new List<UnitSkillInfo>();
	}

	public List<bool> GetRepeatPetParam(List<TrialPet> data)
	{
		HashSet<int> hashSet = new HashSet<int>();
		List<bool> list = new List<bool>(data.Count);
		for (int i = 0; i < data.Count; i++)
		{
			int petCfgIdForFormation = GetPetCfgIdForFormation(data.get_Item(i));
			if (petCfgIdForFormation != 0 && !hashSet.Add(petCfgIdForFormation))
			{
				list.Add(item: true);
			}
			else
			{
				list.Add(item: false);
			}
		}
		return list;
	}

	public bool CheckRepeatKibo(List<TrialPet> data)
	{
		if (TDGameTable.GetData("KIBO_DUEL_PVP_SAME_CARD").intVal == 1)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < data.Count; i++)
		{
			int petCfgIdForFormation = GetPetCfgIdForFormation(data.get_Item(i));
			if (petCfgIdForFormation != 0 && !hashSet.Add(petCfgIdForFormation))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckKiboRepeat(bool isTrial, ulong petGuid, int targetSlot, List<TrialPet> data)
	{
		if (TDGameTable.GetData("KIBO_DUEL_PVP_SAME_CARD").intVal == 1)
		{
			return false;
		}
		int num = 0;
		num = ((!isTrial) ? (StoreManager.GetStore<PetStore>().GetPet(petGuid)?.configId ?? 0) : ((int)petGuid));
		for (int i = 0; i < data.Count; i++)
		{
			int petCfgIdForFormation = GetPetCfgIdForFormation(data.get_Item(i));
			if (petCfgIdForFormation != 0 && num == petCfgIdForFormation && petGuid != data.get_Item(i).id && targetSlot != i + 1)
			{
				return true;
			}
		}
		return false;
	}

	public int CalKiboDuelFormationCost(List<TrialPet> data)
	{
		int num = 0;
		for (int i = 0; i < data.Count; i++)
		{
			int petCfgIdForFormation = GetPetCfgIdForFormation(data.get_Item(i));
			if (petCfgIdForFormation != 0)
			{
				num += GetPetOriginalCost(petCfgIdForFormation);
			}
		}
		return num;
	}

	public bool CheckCostCondition(List<TrialPet> data)
	{
		return CalKiboDuelFormationCost(data) > TDGameTable.GetData("KIBO_DUEL_ARENA_MODE_COST_LIMIT").intVal;
	}

	public bool CheckArenaFormationChange(int slotId, List<TrialPet> petGuids, ulong heroGuid, List<UnitSkillInfo> heroSkills)
	{
		List<TrialPet> petDuelArenaFormationPetGuids = GetPetDuelArenaFormationPetGuids(slotId);
		bool flag = true;
		PetStore store = StoreManager.GetStore<PetStore>();
		for (int i = 0; i < petGuids.Count; i++)
		{
			ulong num = ((i < petDuelArenaFormationPetGuids.Count) ? petDuelArenaFormationPetGuids.get_Item(i).id : 0);
			bool flag2 = i < petDuelArenaFormationPetGuids.Count && petDuelArenaFormationPetGuids.get_Item(i).isTrial;
			if (num != 0 && !flag2 && store.GetPet(num) == null)
			{
				num = 0uL;
			}
			if (flag2 != petGuids.get_Item(i).isTrial || num != petGuids.get_Item(i).id)
			{
				flag = false;
				break;
			}
		}
		if (flag && heroGuid != GetPetDuelArenaFormationHeroGuid(slotId))
		{
			flag = false;
		}
		return flag;
	}

	public void ChangePetDuelMap(int mapId)
	{
		curMapId = mapId;
	}

	public int GetPetDuelMap()
	{
		return curMapId;
	}

	private static int GetPetCfgIdForFormation(TrialPet pet)
	{
		if (pet.isTrial)
		{
			return TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData((int)pet.id).trialPet;
		}
		return StoreManager.GetStore<PetStore>().GetPet(pet.id)?.configId ?? 0;
	}

	private static int GetPetOriginalCost(int petCfgId)
	{
		Dictionary<int, float> baseAttribute = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(petCfgId).GetBaseAttribute();
		if (baseAttribute == null || !baseAttribute.TryGetValue(304, out var value))
		{
			return 0;
		}
		return (int)value;
	}

	public override void Initialize()
	{
		petDict = new Dictionary<ulong, PetData>();
		heroDict = new Dictionary<ulong, Azur.Gameplay.PlayerModule.HeroData>();
		setHasInitSync = false;
	}

	public override void Clear()
	{
		setHasInitSync = false;
		petDuelRecordInfo.Clear();
		petDuelAreaInfo.Clear();
		while (areaLvUpQueue.Count > 0)
		{
			UIOptions uIOptions = areaLvUpQueue.Dequeue();
			if (uIOptions != null)
			{
				ClassManager.Free(uIOptions);
			}
		}
		lockLevel.Clear();
		ClearRecordData();
	}

	public void ClearArenaStore()
	{
		allNestPetDict.Clear();
		arenaNpcList.Clear();
		npcNestPetDict.Clear();
	}

	public PetData GetArenaPet(ulong id, bool isCreate = false)
	{
		if (!petDict.TryGetValue(id, out var value) & isCreate)
		{
			value = StoreManager.GetStore<PetStore>().GetClonePet(id);
			petDict.Add(id, value);
		}
		return value;
	}

	public void SyncArenaPetInfos(ulong playerId, List<KiboDuelPetAttrInfo> petInfos, bool isNpc = false)
	{
		foreach (KiboDuelPetAttrInfo petInfo in petInfos)
		{
			SyncPetInfo(petInfo, ESyncKiboStoreType.Arena);
			PetData arenaPet = GetArenaPet(petInfo.petGuid.guid);
			if (playerId == 0)
			{
				continue;
			}
			if (!allNestPetDict.TryGetValue((uint)playerId, out var value))
			{
				value = new Dictionary<ulong, PetData>();
				allNestPetDict.set_Item((uint)playerId, value);
			}
			value.TryAdd(petInfo.petGuid.guid, arenaPet);
			if (isNpc)
			{
				if (!npcNestPetDict.TryGetValue(playerId, out value))
				{
					value = new Dictionary<ulong, PetData>();
					npcNestPetDict.set_Item(playerId, value);
				}
				value.TryAdd(petInfo.petGuid.guid, arenaPet);
			}
		}
		if (playerId == AzurWorld.playerMgr.myPlayerId)
		{
			StoreManager.GetStore<KiboArenaStore>().SyncSelfPetInfo(petInfos);
			SyncArenaPetsToLuaPetStore(petInfos);
		}
		else
		{
			StoreManager.GetStore<KiboArenaStore>().SyncEnemyPetInfo(petInfos);
		}
	}

	private void SyncArenaPetsToLuaPetStore(List<KiboDuelPetAttrInfo> petInfos)
	{
		foreach (KiboDuelPetAttrInfo petInfo in petInfos)
		{
			PetData arenaPet = GetArenaPet(petInfo.petGuid.guid);
			if (arenaPet != null)
			{
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaTable.Set("configId", arenaPet.configId);
				luaTable.Set("guid", arenaPet.guid);
				luaTable.Set("lv", arenaPet.lv);
				luaTable.Set("exp", 0);
				luaTable.Set("color", (int)arenaPet.color);
				luaTable.Set("special", (int)arenaPet.special);
				luaTable.Set("petName", "");
				LuaShitManager.L_PetStore.DoFunc<LuaTable, LuaTable>("setTmpPetItem", luaTable);
				luaTable.Dispose();
			}
		}
	}

	public Dictionary<int, TDKiboDuelChapter> GetModeInfoOfKiboDuelChapterTable(int modeId)
	{
		TryInitModeInfo();
		return modeInfo.get_Item(modeId);
	}

	private void TryInitModeInfo()
	{
		if (modeInfo != null)
		{
			return;
		}
		modeInfo = new Dictionary<int, Dictionary<int, TDKiboDuelChapter>>();
		foreach (KeyValuePair<int, TDKiboDuelChapter> item in TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetInstance())
		{
			TDKiboDuelChapter value = item.Value;
			if (!modeInfo.ContainsKey(value.mode))
			{
				modeInfo.set_Item(value.mode, new Dictionary<int, TDKiboDuelChapter>());
			}
			modeInfo.get_Item(value.mode).set_Item(value.index, value);
		}
	}

	public List<TDKiboDuelGroup> GetChapterLevelInfoOfKiboDuelGroupTable(int chapterId)
	{
		TryInitChapterInfo();
		if (!chapterInfo.ContainsKey(chapterId))
		{
			return new List<TDKiboDuelGroup>();
		}
		return chapterInfo.get_Item(chapterId);
	}

	private void TryInitChapterInfo()
	{
		if (chapterInfo != null)
		{
			return;
		}
		chapterInfo = new Dictionary<int, List<TDKiboDuelGroup>>();
		foreach (KeyValuePair<int, TDKiboDuelGroup> item in TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance())
		{
			TDKiboDuelGroup value = item.Value;
			if (!chapterInfo.ContainsKey(value.chapterID))
			{
				chapterInfo.set_Item(value.chapterID, new List<TDKiboDuelGroup>());
			}
			chapterInfo.get_Item(value.chapterID).Add(value);
		}
	}

	public List<int> GetPreConditionOfKiboDuelGroupTable(int levelId)
	{
		TryInitPreCondition();
		return preCondtion.get_Item(levelId);
	}

	private void TryInitPreCondition()
	{
		if (preCondtion != null)
		{
			return;
		}
		preCondtion = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, TDKiboDuelGroup> item in TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance())
		{
			int key = item.Key;
			TDKiboDuelGroup value = item.Value;
			if (value.nextLevel.Count == 0)
			{
				continue;
			}
			foreach (int item2 in value.nextLevel)
			{
				if (!preCondtion.ContainsKey(item2))
				{
					preCondtion.set_Item(item2, new List<int>());
				}
				preCondtion.get_Item(item2).Add(key);
			}
		}
	}

	public TDKiboDuelAreaLevel GetKiboDuelArealLevelConfigByAreaTypeAndLevel(int areaType, int level)
	{
		TryInitAreaLevelMaps();
		if (!areaLevelMaps.ContainsKey(areaType) || !areaLevelMaps.get_Item(areaType).ContainsKey(level))
		{
			return default;
		}
		return areaLevelMaps.get_Item(areaType).get_Item(level);
	}

	private void TryInitAreaLevelMaps()
	{
		if (areaLevelMaps != null)
		{
			return;
		}
		areaLevelMaps = new Dictionary<int, Dictionary<int, TDKiboDuelAreaLevel>>();
		foreach (KeyValuePair<int, TDKiboDuelAreaLevel> item in TDBaseTable<TDKiboDuelAreaLevelTable, TDKiboDuelAreaLevel, int>.GetInstance())
		{
			TDKiboDuelAreaLevel value = item.Value;
			int areaType = value.areaType;
			int level = value.level;
			if (!areaLevelMaps.ContainsKey(areaType))
			{
				areaLevelMaps.set_Item(areaType, new Dictionary<int, TDKiboDuelAreaLevel>());
			}
			areaLevelMaps.get_Item(areaType).set_Item(level, value);
		}
	}

	public int GetMaxExpOfKiboDuelAreaLevelTable(int areaType, int level)
	{
		TDKiboDuelAreaLevel kiboDuelArealLevelConfigByAreaTypeAndLevel = GetKiboDuelArealLevelConfigByAreaTypeAndLevel(areaType, level);
		if (kiboDuelArealLevelConfigByAreaTypeAndLevel.rowOffset == 0)
		{
			return 0;
		}
		return kiboDuelArealLevelConfigByAreaTypeAndLevel.exp;
	}

	public Dictionary<int, TDKiboDuelAreaLevel> GetTDKiboDuelAreaLevels(int areaType)
	{
		TryInitAreaLevelMaps();
		if (!areaLevelMaps.ContainsKey(areaType))
		{
			return null;
		}
		return areaLevelMaps.get_Item(areaType);
	}

	public List<int> GetKiboDuelAreaLevelIds(int areaType)
	{
		Dictionary<int, TDKiboDuelAreaLevel> tDKiboDuelAreaLevels = GetTDKiboDuelAreaLevels(areaType);
		if (tDKiboDuelAreaLevels == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDKiboDuelAreaLevel> item in tDKiboDuelAreaLevels)
		{
			list.Add(item.Key);
		}
		list.Sort((int a, int b) => a - b);
		return list;
	}

	public List<TDWorldFilterMark> GetTdWorldFilterMarkListByMarkType(int markType)
	{
		TryInitIdToList();
		if (!markTypeToList.ContainsKey(markType))
		{
			List<TDWorldFilterMark> list = new List<TDWorldFilterMark>();
			foreach (KeyValuePair<int, List<TDWorldFilterMark>> idTo in idToList)
			{
				foreach (TDWorldFilterMark item in idTo.Value)
				{
					if (item.markType == markType && item.showIf == 0)
					{
						list.Add(item);
					}
				}
			}
			markTypeToList.set_Item(markType, list);
		}
		return markTypeToList.get_Item(markType);
	}

	private void TryInitIdToList()
	{
		if (idToList != null)
		{
			return;
		}
		idToList = new Dictionary<int, List<TDWorldFilterMark>>();
		foreach (KeyValuePair<int, TDWorldFilterMark> item in TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetInstance())
		{
			TDWorldFilterMark value = item.Value;
			int worldId = value.worldId;
			if (!idToList.ContainsKey(worldId))
			{
				idToList.set_Item(worldId, new List<TDWorldFilterMark>());
			}
			idToList.get_Item(worldId).Add(value);
		}
	}

	public List<TDKiboDuel> GetKiboDuelListByAreaType(int areaType)
	{
		InitAreaTypeToLevelList();
		areaTypeToList.TryGetValue(areaType, out var value);
		return value;
	}

	private void InitAreaTypeToLevelList()
	{
		if (areaTypeToList.Count != 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TDKiboDuel> item in TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance())
		{
			TDKiboDuel value = item.Value;
			int areaType = value.areaType;
			if (!areaTypeToList.ContainsKey(areaType))
			{
				areaTypeToList.set_Item(areaType, new List<TDKiboDuel>());
			}
			areaTypeToList.get_Item(areaType).Add(value);
		}
	}

	public double GetReqInviteTime()
	{
		return m_reqInviteTime;
	}

	public bool IsCanReqInviteDuel()
	{
		if (m_reqInviteTime == 0.0)
		{
			return true;
		}
		if (TimeUtility.NowServer < m_reqInviteTime + (double)TDGameExtend.floatVal(TDGameTable.GetData("KIBO_EVOLUTION_TIPS_SHOWTIME")))
		{
			return false;
		}
		return true;
	}

	public void Req_CSProtoDuelInvite(ulong playerId)
	{
		m_reqInviteTime = TimeUtility.NowServer;
		StoreManager.GetStore<KiboArenaStore>().ReqInvitePlayer((int)playerId, 50000);
	}

	public void SyncNestOtherPlayerInfo(uint playerId, KiboDuelAllPetAttrInfo allInfo)
	{
	}

	public void SyncNestGroupInfo(List<NestCoopGroup> groupList)
	{
	}

	private void SyncInternal(uint playerId, ulong npcId, KiboDuelAllPetAttrInfo allInfo, KiboDuelHeroAttrInfo heroInfo)
	{
	}

	private void SyncPlayerNestCards(NestCoopCards cards)
	{
		uint playerId = cards.playerId;
		List<ulong> value = null;
		if (playerId != 0 && !allCardsDict.TryGetValue(playerId, out value))
		{
			value = new List<ulong>();
			allCardsDict.set_Item(playerId, value);
		}
		value?.Clear();
		ulong[] guids = cards.guids;
		foreach (ulong item in guids)
		{
			value?.Add(item);
		}
	}

	private void SyncNpcNestCards(NestCoopCards cards)
	{
		ulong npcGuid = cards.npcGuid;
		List<ulong> value = null;
		if (npcGuid != 0 && !npcCardsDict.TryGetValue(npcGuid, out value))
		{
			value = new List<ulong>();
			npcCardsDict.set_Item(npcGuid, value);
		}
		value?.Clear();
		ulong[] guids = cards.guids;
		foreach (ulong item in guids)
		{
			value?.Add(item);
		}
		if (npcGuid != 0)
		{
			EventAdapter<EKiboDuelStoreEvent>.instance.Dispatch(EKiboDuelStoreEvent.refreshNpcKiBoCard, VarList.Get() < npcGuid < value);
		}
	}

	public void SyncNestCards(NestCoopCards cards)
	{
	}

	public void SyncNpcList(NestCoopNpcInfo nestCoopNpcInfo)
	{
	}

	public void SyncTowerList(NestCoopKibo kibo)
	{
	}

	public bool GetNpcInfo(ulong npcGuid, out CNestCoopNpcInfo info)
	{
		return nestCoopNpcInfos.TryGetValue(npcGuid, out info);
	}

	public IReadOnlyDictionary<ulong, CNestCoopNpcInfo> GetAllNestNpcInfo()
	{
		return nestCoopNpcInfos;
	}

	private void SyncPlayerNestCostInfo(NestCoopCostInfo costInfo)
	{
	}

	private void SyncNpcNestCostInfo(NestCoopCostInfo costInfo)
	{
	}

	public void SyncNestCostInfo(NestCoopCostInfo costInfo)
	{
	}

	public List<ulong> GetSelfPlayerNestCards()
	{
		return null;
	}

	public NestCost GetSelfPlayerNestCost()
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		if (nestCostDict.TryGetValue(myPlayerId, out var value))
		{
			return value;
		}
		return null;
	}

	public NpcNestCost GetNpcNestCostInfo(ulong uid)
	{
		if (npcNestCostDict.TryGetValue(uid, out var value))
		{
			return value;
		}
		return null;
	}

	public List<ulong> GetNpcCardsByUid(ulong npcGuid)
	{
		if (npcCardsDict.TryGetValue(npcGuid, out var value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<ulong, PetData> GetNpcPetsByNpcUId(ulong uid)
	{
		if (npcNestPetDict.TryGetValue(uid, out var value))
		{
			return value;
		}
		return null;
	}

	public bool IsNpcSummon(ulong sourcePetGuid, out ulong npcGuid)
	{
		npcGuid = 0uL;
		foreach (KeyValuePair<ulong, Dictionary<ulong, PetData>> item in npcNestPetDict)
		{
			if (item.Value.ContainsKey(sourcePetGuid))
			{
				npcGuid = item.Key;
				return true;
			}
		}
		return false;
	}

	public bool IsPlayerSummon(ulong sourcePetGuid, out uint playerGuid)
	{
		playerGuid = 0u;
		foreach (KeyValuePair<uint, Dictionary<ulong, PetData>> item in allNestPetDict)
		{
			if (item.Value.ContainsKey(sourcePetGuid))
			{
				playerGuid = item.Key;
				return true;
			}
		}
		return false;
	}

	public Dictionary<ulong, PetData> GetAllPetsByPlayerId(uint playerId)
	{
		if (allNestPetDict.TryGetValue(playerId, out var value))
		{
			return value;
		}
		return null;
	}

	public void SyncNestRecord(NestCoopStat rspData)
	{
		foreach (NestCoopDamagRecord damageRecord in rspData.damageRecords)
		{
			uint playerId = damageRecord.playerId;
			ulong npcId = damageRecord.npcId;
			if (playerId != 0 || npcId != 0L)
			{
				ulong uuid = damageRecord.uuid;
				uint damage = damageRecord.damage;
				uint takeDamage = damageRecord.takeDamage;
				uint heal = damageRecord.heal;
				if (!nestStatisticsData.TryGetValue(uuid, out var value))
				{
					Debug.LogError($"伤害同步了一个不在主推里的奇波guid {uuid}");
					continue;
				}
				value.damgeValue = damage;
				value.damgeTakenValue = takeDamage;
				value.healingValue = heal;
			}
		}
		AzurWorld.KiboDuelSystemMgr.OnRefreshStatistics();
	}

	public void InitEmptyNestStatisticsData(bool firstInit = false)
	{
		if (firstInit)
		{
			nestStatisticsData.Clear();
		}
		MultTeamNumData data = null;
		MultTeamNumData data2 = null;
		MultTeamNumData data3 = null;
		if (!AzurWorld.KiboDuelSystemMgr.IsSoloNest())
		{
			AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 0, out data);
			AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 1, out data2);
			AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 2, out data3);
		}
		foreach (KeyValuePair<uint, Dictionary<ulong, PetData>> item in allNestPetDict)
		{
			uint key = item.Key;
			foreach (KeyValuePair<ulong, PetData> item2 in item.Value)
			{
				PetData value = item2.Value;
				ulong key2 = item2.Key;
				if (nestStatisticsData.ContainsKey(key2))
				{
					continue;
				}
				PetStatisticsData petStatisticsData = new PetStatisticsData();
				if (value != null)
				{
					petStatisticsData.special = (int)value.IsSpecialPet();
					petStatisticsData.petConfigId = value.configId;
					petStatisticsData.level = value.lv;
				}
				if (!AzurWorld.KiboDuelSystemMgr.IsSoloNest())
				{
					if (data != null && data.PlayerId == key)
					{
						petStatisticsData.nestPos = 1;
					}
					if (data2 != null && data2.PlayerId == key)
					{
						petStatisticsData.nestPos = 2;
					}
					if (data3 != null && data3.PlayerId == key)
					{
						petStatisticsData.nestPos = 3;
					}
				}
				else
				{
					petStatisticsData.nestPos = 1;
				}
				petStatisticsData.ownerGuid = key;
				nestStatisticsData.Add(key2, petStatisticsData);
			}
		}
		foreach (KeyValuePair<ulong, Dictionary<ulong, PetData>> item3 in npcNestPetDict)
		{
			ulong key3 = item3.Key;
			foreach (KeyValuePair<ulong, PetData> item4 in item3.Value)
			{
				PetData value2 = item4.Value;
				ulong key4 = item4.Key;
				if (!nestStatisticsData.ContainsKey(key4))
				{
					PetStatisticsData petStatisticsData2 = new PetStatisticsData();
					if (value2 != null)
					{
						petStatisticsData2.special = (int)value2.IsSpecialPet();
						petStatisticsData2.petConfigId = value2.configId;
						petStatisticsData2.level = value2.lv;
					}
					GetNpcInfo(key3, out var info);
					if (info.npc_id != 0)
					{
						int nestNpcPos = AzurWorld.KiboDuelSystemMgr.GetNestNpcPos(info.npc_id);
						petStatisticsData2.nestPos = nestNpcPos + 1;
					}
					petStatisticsData2.ownerGuid = key3;
					nestStatisticsData.Add(key4, petStatisticsData2);
				}
			}
		}
	}

	public int GetNestOwnerPos(ulong guid)
	{
		if (AzurWorld.KiboDuelSystemMgr.IsSoloNest())
		{
			if (guid == AzurWorld.playerMgr.myPlayerId)
			{
				return 1;
			}
			return GetNpcPos(guid);
		}
		return GetPlayerPos((int)guid);
	}

	public int GetPlayerPos(int playerId)
	{
		foreach (KeyValuePair<int, MatchTeamMemberData> posToNestTeamMemberDatum in posToNestTeamMemberData)
		{
			MatchTeamMemberData value = posToNestTeamMemberDatum.Value;
			int key = posToNestTeamMemberDatum.Key;
			if (value.pid == playerId)
			{
				return key;
			}
		}
		MultTeamNumData data = null;
		MultTeamNumData data2 = null;
		MultTeamNumData data3 = null;
		AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 0, out data);
		if (data != null && data.PlayerId == playerId)
		{
			return 1;
		}
		AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 1, out data2);
		if (data2 != null && data2.PlayerId == playerId)
		{
			return 2;
		}
		AzurWorld.MultiTeamMgr.TryGetMultiDataByPosition(EMultiTeamType.MultiNest, 2, out data3);
		if (data3 != null && data3.PlayerId == playerId)
		{
			return 3;
		}
		return 0;
	}

	public int GetNpcPos(ulong npcGuid)
	{
		GetNpcInfo(npcGuid, out var info);
		if (info.npc_id != 0)
		{
			return AzurWorld.KiboDuelSystemMgr.GetNestNpcPos(info.npc_id) + 1;
		}
		return 0;
	}

	public MatchTeamMemberData GetNestTeamMemberData(int pos)
	{
		posToNestTeamMemberData.TryGetValue(pos, out var value);
		return value;
	}

	public void SetNestSiteId(int id)
	{
		curNestSiteId = id;
	}

	public int GetNestSiteId()
	{
		return curNestSiteId;
	}

	public Dictionary<ulong, PetStatisticsData> GetNestStatisticsData()
	{
		return nestStatisticsData;
	}

	public int GetHeroConfigIdByPlayerId(ulong playerId)
	{
		playerGuid2HeroConfigId.TryGetValue(playerId, out var value);
		return value;
	}

	public void ClearRecordData()
	{
		foreach (RecordData value in playerRecordKiBoDataDic.Values)
		{
			ClassManager.Free(value);
		}
		playerRecordKiBoDataDic.Clear();
		foreach (RecordData value2 in robotKiboRecordDataDic.Values)
		{
			ClassManager.Free(value2);
		}
		robotKiboRecordDataDic.Clear();
		KiboDuelRecordAll.Clear();
	}

	public void SyncKiboDuelStatsSync(KiboDuelStats stats)
	{
		for (int i = 0; i < stats.damageRecords.Count; i++)
		{
			KiboDuelDamagRecord kiboDuelDamagRecord = stats.damageRecords.get_Item(i);
			if (AzurWorld.KiboArenaSystemMgr.isInArena ? (kiboDuelDamagRecord.ownerId == AzurWorld.playerMgr.myPlayerId) : ((ulong)kiboDuelDamagRecord.camp == (ulong)KiboDuelDefine.SelfCamp))
			{
				if (playerRecordKiBoDataDic.TryGetValue(kiboDuelDamagRecord.uuid, out var value))
				{
					RepairRecordFromEntity(value, kiboDuelDamagRecord.uuid, isSelf: true);
				}
				else
				{
					value = ClassManager.Get<RecordData>();
					if (playerRecordKiBoDataDic.TryAdd(kiboDuelDamagRecord.uuid, value))
					{
						KiboDuelRecordAll.Add(value);
					}
					value.guid = (long)kiboDuelDamagRecord.uuid;
					AliveEntity aliveEntity = EntityManager.GetAliveEntityByUUID(kiboDuelDamagRecord.uuid)?.GetEntity<AliveEntity>();
					if (aliveEntity != null)
					{
						value.guid = (long)aliveEntity.data.source_pet_guid;
						value.entityType = aliveEntity.data.entityType;
						value.campType = ((aliveEntity.data.campType == ECampType.None) ? AzurWorld.KiboDuelSystemMgr.playerCampType : aliveEntity.data.campType);
						value.level = aliveEntity.data.level;
					}
					else
					{
						value.campType = ((kiboDuelDamagRecord.camp == 0) ? AzurWorld.KiboDuelSystemMgr.playerCampType : ((ECampType)kiboDuelDamagRecord.camp));
						MJLog.LogError("第一次同步时无法获取奇波entity");
					}
				}
				value.configId = (int)kiboDuelDamagRecord.confId;
				value.recordDamageValue = kiboDuelDamagRecord.damage;
				value.recordReceiveDamageValue = kiboDuelDamagRecord.takeDamage;
				value.recordHealValue = kiboDuelDamagRecord.heal;
				value.recordKilledPetCount = kiboDuelDamagRecord.kill;
				value.recordDesDefTowerCount = kiboDuelDamagRecord.destroyTower;
				value.recordDesBaseTowerCount = kiboDuelDamagRecord.destroyClam;
				continue;
			}
			ulong key = ((kiboDuelDamagRecord.uuid != 0L) ? kiboDuelDamagRecord.uuid : kiboDuelDamagRecord.confId);
			if (robotKiboRecordDataDic.TryGetValue(key, out var value2))
			{
				RepairRecordFromEntity(value2, kiboDuelDamagRecord.uuid, isSelf: false);
			}
			else
			{
				value2 = ClassManager.Get<RecordData>();
				if (robotKiboRecordDataDic.TryAdd(key, value2))
				{
					KiboDuelRecordAll.Add(value2);
				}
				value2.guid = (long)kiboDuelDamagRecord.uuid;
				AliveEntity aliveEntity2 = EntityManager.GetAliveEntityByUUID(kiboDuelDamagRecord.uuid)?.GetEntity<AliveEntity>();
				if (aliveEntity2 != null)
				{
					value2.guid = (long)aliveEntity2.data.source_pet_guid;
					value2.entityType = aliveEntity2.data.entityType;
					value2.campType = ((aliveEntity2.data.campType == ECampType.None) ? AzurWorld.KiboDuelSystemMgr.enemyCampType : aliveEntity2.data.campType);
					value2.level = aliveEntity2.data.level;
				}
				else
				{
					value2.campType = ((kiboDuelDamagRecord.camp == 0) ? AzurWorld.KiboDuelSystemMgr.enemyCampType : ((ECampType)kiboDuelDamagRecord.camp));
					MJLog.LogError("第一次同步时无法获取奇波entity");
				}
				MJLog.LogError("敌方kibo未记录过");
			}
			value2.configId = (int)kiboDuelDamagRecord.confId;
			value2.recordDamageValue = kiboDuelDamagRecord.damage;
			value2.recordReceiveDamageValue = kiboDuelDamagRecord.takeDamage;
			value2.recordHealValue = kiboDuelDamagRecord.heal;
			value2.recordKilledPetCount = kiboDuelDamagRecord.kill;
			value2.recordDesDefTowerCount = kiboDuelDamagRecord.destroyTower;
			value2.recordDesBaseTowerCount = kiboDuelDamagRecord.destroyClam;
		}
		EventAdapter<EKiboDuelStoreEvent>.instance.Dispatch(EKiboDuelStoreEvent.syncKiboSeverCount);
	}

	private void RepairRecordFromEntity(RecordData recordData, ulong uuid, bool isSelf)
	{
		if (uuid == 0L)
		{
			return;
		}
		AliveEntity aliveEntity = EntityManager.GetAliveEntityByUUID(uuid)?.GetEntity<AliveEntity>();
		if (aliveEntity != null && recordData.guid != (long)aliveEntity.data.source_pet_guid)
		{
			recordData.guid = (long)aliveEntity.data.source_pet_guid;
			recordData.entityType = aliveEntity.data.entityType;
			ref ECampType campType = ref recordData.campType;
			ECampType eCampType;
			if (aliveEntity.data.campType != ECampType.None)
			{
				eCampType = aliveEntity.data.campType;
			}
			else
			{
				eCampType = (isSelf ? AzurWorld.KiboDuelSystemMgr.playerCampType : AzurWorld.KiboDuelSystemMgr.enemyCampType);
			}
			campType = eCampType;
			recordData.level = aliveEntity.data.level;
		}
	}

	public void KiboKillEvent(KiboDuelKillEvent eventData)
	{
		EventAdapter<EKiboDuelStoreEvent>.instance.Dispatch(EKiboDuelStoreEvent.kiboKillEvent, VarList.Get() < eventData.from < eventData.to);
	}

	private RecordData GetKiboRecoderDataByDetail(KiboDuelKillEvent.Detail detail)
	{
		if ((ulong)detail.camp == (ulong)KiboDuelDefine.SelfCamp)
		{
			if (playerRecordKiBoDataDic.TryGetValue(detail.uuid, out var value))
			{
				return value;
			}
			MJLog.LogError("服务器下发的kibouuid不存在");
		}
		else if ((ulong)detail.camp == (ulong)KiboDuelDefine.EnemyCamp)
		{
			if (robotKiboRecordDataDic.TryGetValue(detail.confId, out var value2))
			{
				return value2;
			}
			MJLog.LogError("服务器下发的敌方configID不存在");
		}
		return null;
	}

	public void InitKiboRecordMap(EntityHandle handle)
	{
		if (Macro.IsKiboDuelSimulator || !KiboDuelAPI.IsInKiBoDuel())
		{
			return;
		}
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity.data.entityType != EEntityType.KiBo && entity.data.entityType != EEntityType.KiBoMonster)
		{
			return;
		}
		if (entity.data.campType == AzurWorld.KiboDuelSystemMgr.playerCampType)
		{
			long key = (AzurWorld.KiboArenaSystemMgr.isInArena ? ((long)entity.data.UUID) : RecordManager.GetGuid(handle));
			if (!playerRecordKiBoDataDic.TryGetValue((ulong)key, out var value))
			{
				value = ClassManager.Get<RecordData>();
				value.guid = (long)entity.data.source_pet_guid;
				value.configId = entity.data.configId;
				value.campType = entity.data.campType;
				value.level = entity.data.level;
				if (playerRecordKiBoDataDic.TryAdd((ulong)key, value))
				{
					KiboDuelRecordAll.Add(value);
				}
			}
			return;
		}
		long key2;
		if (AzurWorld.KiboArenaSystemMgr.isInArena)
		{
			key2 = (long)(AzurWorld.KiboArenaSystemMgr.isPVE ? entity.data.source_pet_guid : entity.data.UUID);
		}
		else
		{
			key2 = entity.data.configId;
		}
		if (!robotKiboRecordDataDic.TryGetValue((ulong)key2, out var value2))
		{
			value2 = ClassManager.Get<RecordData>();
			value2.configId = entity.data.configId;
			value2.guid = (long)entity.data.source_pet_guid;
			value2.campType = entity.data.campType;
			value2.level = entity.data.level;
			if (robotKiboRecordDataDic.TryAdd((ulong)key2, value2))
			{
				KiboDuelRecordAll.Add(value2);
			}
		}
	}

	public List<RecordData> GetEntityRecordL(ERecordValueType recordValueType, int count = 99999, EKiboDuelRecordGetType type = EKiboDuelRecordGetType.All)
	{
		RecordManager.CompareRecordD compareRecordD = new RecordManager.CompareRecordD(recordValueType);
		KiboDuelRecordAll.Sort(compareRecordD);
		TempKiboDuelRecordAll.Clear();
		switch (type)
		{
		case EKiboDuelRecordGetType.Player:
			TempKiboDuelRecordAll = playerRecordKiBoDataDic.Values.ToList();
			TempKiboDuelRecordAll.RemoveRange(count, TempKiboDuelRecordAll.Count - count);
			break;
		case EKiboDuelRecordGetType.Enemy:
			TempKiboDuelRecordAll = robotKiboRecordDataDic.Values.ToList();
			TempKiboDuelRecordAll.RemoveRange(count, TempKiboDuelRecordAll.Count - count);
			break;
		case EKiboDuelRecordGetType.All:
		{
			KiboDuelRecordAll.Sort(compareRecordD);
			int num = 0;
			foreach (RecordData item in KiboDuelRecordAll)
			{
				if (num >= count)
				{
					break;
				}
				TempKiboDuelRecordAll.Add(item);
				num++;
			}
			break;
		}
		}
		return TempKiboDuelRecordAll;
	}
}
