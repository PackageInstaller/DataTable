using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PetData : IStoreData<PetbaseInfo>, IStoreData<HeroAttrInfo>
{
	public string petName;

	public ulong guid;

	public uint feature;

	public int lv;

	public int configId;

	public uint exp;

	public uint rank;

	public ulong heroId;

	public bool isLock;

	public uint geneState;

	public uint urPos;

	public uint speed;

	public PetStationedWorkStatusType workStatus;

	public bool workHungry;

	public uint workBuild;

	private HomeBuildData m_homeBuildData;

	public List<uint> talentIds = new List<uint>();

	public uint capacityId;

	public uint roulettePos;

	public uint satietyVal;

	public uint canteenId;

	public uint workStartTime;

	public bool workPause;

	public uint boxId;

	public uint grade;

	public PetSpecialType special;

	public uint baseLv;

	public uint catchItem;

	public uint autoWorkState;

	public uint stationTime;

	public uint favorVal;

	public uint favorLv;

	public double dailyFavorCountSyncTime;

	public uint dailyFavorCount;

	public List<DailyFavorInfo> dailyFavorInfoList = new List<DailyFavorInfo>();

	public uint type;

	public uint color;

	public uint cardIndex;

	public uint catchLevel;

	public uint enemyType;

	public uint tourState;

	public uint colorMatId;

	public uint wearSkinId;

	public double paragliderDismountTime;

	public float paragliderDismountStamina;

	public bool canNotRelease;

	public List<Comprehension> comprehension = new List<Comprehension>();

	public List<Comprehension> kibo_comprehension = new List<Comprehension>();

	public List<PetSkillInfo> skills = new List<PetSkillInfo>();

	public uint showBuildGuid;

	public List<CNewGeneInfo> geneInfos = new List<CNewGeneInfo>();

	public Dictionary<int, InjectData.SkillInfo> geneSkills = new Dictionary<int, InjectData.SkillInfo>();

	public Dictionary<int, InjectData.SkillInfo> inherentSkills = new Dictionary<int, InjectData.SkillInfo>();

	public Dictionary<int, InjectData.SkillInfo> mountSkills = new Dictionary<int, InjectData.SkillInfo>();

	public Dictionary<int, InjectData.SkillInfo> petSlotInfo = new Dictionary<int, InjectData.SkillInfo>();

	public Dictionary<int, int> skillDic = new Dictionary<int, int>();

	public AttrInfoCollectionData attrInfoCollection = new AttrInfoCollectionData();

	public Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrDict = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();

	public Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> geneAttrDict = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();

	public Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> nonGeneAttrDict = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();

	public AttrModuleInfo attrModuleInfo;

	public int starSoulStage;

	public int starSoulNode;

	public Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> localAttrDict;

	public bool attrDirty = true;

	public int localAttrDecay;

	public bool hasServerAttr;

	private List<laborInfo> laborInfoList = new List<laborInfo>();

	private bool stationLock;

	private const int CatchForceCurrencyId = 22;

	public bool IsWorkPausing()
	{
		if (!workPause)
		{
			return canteenId != 0;
		}
		return true;
	}

	private void RefreshAttributes(AttrModuleInfo info, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrDict)
	{
		attrDict.Clear();
		geneAttrDict.Clear();
		nonGeneAttrDict.Clear();
		foreach (KeyValuePair<int, AttrModule> moduel in info.moduels)
		{
			Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result = ((moduel.Value.moduleType == 5) ? geneAttrDict : nonGeneAttrDict);
			foreach (KeyValuePair<int, HeroAttrSubModuleInfo> subModule in moduel.Value.subModules)
			{
				GameUtil.PackAttrInfoByFightAttr(subModule.Value.attrs, attrDict);
				GameUtil.PackAttrInfoByFightAttr(subModule.Value.attrs, result);
			}
		}
	}

	private void RefreshPetSkills(AttrModuleInfo info)
	{
		foreach (KeyValuePair<int, AttrModule> moduel in info.moduels)
		{
			foreach (KeyValuePair<int, HeroAttrSubModuleInfo> subModule in moduel.Value.subModules)
			{
				if (moduel.Value.moduleType == 5)
				{
					if (subModule.Value.skills != null)
					{
						GameUtil.RefreshSkillInfo(subModule.Value.skills.skills, geneSkills);
					}
				}
				else if (moduel.Value.moduleType == 4 && subModule.Value.skills != null)
				{
					GameUtil.RefreshInherentSkillInfo(subModule.Value.skills.skills, inherentSkills, mountSkills);
				}
				if (subModule.Value.skills == null)
				{
					continue;
				}
				foreach (UnitSkillInfo skill in subModule.Value.skills.skills)
				{
					GameUtil.RefreshSkill((int)skill.skillId, (int)skill.skillLv, skillDic);
				}
			}
		}
	}

	public void Populate(HeroAttrInfo petInfo)
	{
		if (GetIsTrial())
		{
			configId = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(DataUtil.GetUuid2ConfigId(petInfo.heroGuid)).petId;
		}
		else if (petInfo.ShouldSerializeHeroConfId())
		{
			SyncConfigIdFromAttrInfo(petInfo.heroConfId, "HeroAttrInfo");
		}
		if (attrModuleInfo == null)
		{
			attrModuleInfo = new AttrModuleInfo();
		}
		attrModuleInfo.RefreshModules(petInfo);
		RefreshAttributes(attrModuleInfo, attrDict);
		attrInfoCollection.SetAttrInfoes(attrDict);
		geneSkills.Clear();
		inherentSkills.Clear();
		mountSkills.Clear();
		skillDic.Clear();
		RefreshPetSkills(attrModuleInfo);
	}

	public void Populate(PetAttrInfo petInfo)
	{
		if (GetIsTrial())
		{
			configId = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(DataUtil.GetUuid2ConfigId(petInfo.guid)).petId;
		}
		else if (petInfo.ShouldSerializeConfId())
		{
			SyncConfigIdFromAttrInfo(petInfo.confId, "PetAttrInfo");
		}
		if (petInfo.ShouldSerializeType())
		{
			type = petInfo.type;
		}
		if (petInfo.ShouldSerializeColor())
		{
			color = petInfo.color;
		}
		if (petInfo.ShouldSerializeSpecial())
		{
			special = (PetSpecialType)petInfo.special;
		}
		if (petInfo.ShouldSerializeLevel())
		{
			lv = (int)petInfo.level;
		}
		if (attrModuleInfo == null)
		{
			attrModuleInfo = new AttrModuleInfo();
		}
		attrModuleInfo.RefreshModules(petInfo);
		RefreshAttributes(attrModuleInfo, attrDict);
		attrInfoCollection.SetAttrInfoes(attrDict);
		geneSkills.Clear();
		inherentSkills.Clear();
		mountSkills.Clear();
		skillDic.Clear();
		RefreshPetSkills(attrModuleInfo);
	}

	private void SyncConfigIdFromAttrInfo(uint newConfigId, string infoType)
	{
		if (newConfigId != 0 && TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey((int)newConfigId))
		{
			configId = (int)newConfigId;
		}
	}

	private string GetPetName(PetbaseInfo petBaseInfo)
	{
		if (petBaseInfo?.petName == null)
		{
			return "";
		}
		string text = Encoding.UTF8.GetString(petBaseInfo.petName);
		if (string.IsNullOrEmpty(text))
		{
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData((int)petBaseInfo.configId);
			if (data == null)
			{
				return string.Empty;
			}
			if (petBaseInfo.color != 0)
			{
				return data.nameSp.get_Item((int)(petBaseInfo.color - 1)).value;
			}
			return data.name.value;
		}
		return text;
	}

	private void SyncNormalPetInfo(PetbaseInfo petBaseInfo)
	{
		petName = GetPetName(petBaseInfo);
		configId = (int)petBaseInfo.configId;
		exp = petBaseInfo.exp;
		rank = petBaseInfo.rank;
		heroId = petBaseInfo.heroId;
		feature = petBaseInfo.feature;
		lv = (int)petBaseInfo.lv;
		comprehension = petBaseInfo.comprehensions;
		kibo_comprehension = petBaseInfo.kiboComprehensions;
		skills = petBaseInfo.inherentSkills;
		showBuildGuid = petBaseInfo.showBuildGuid;
		isLock = petBaseInfo.isLock;
		geneState = petBaseInfo.geneState;
		geneInfos.Clear();
		List<NewGeneInfo> list = petBaseInfo?.geneInfos;
		if (list != null)
		{
			foreach (NewGeneInfo item2 in list)
			{
				CNewGeneInfo cNewGeneInfo = new CNewGeneInfo();
				cNewGeneInfo.Populate(item2);
				geneInfos.Add(cNewGeneInfo);
			}
		}
		urPos = petBaseInfo.urPos;
		speed = petBaseInfo.speed;
		workStatus = (PetStationedWorkStatusType)petBaseInfo.workStatus;
		workBuild = petBaseInfo.workBuild;
		workHungry = petBaseInfo.workHungry;
		m_homeBuildData = StoreManager.GetStore<HomeStore>().GetBuildData(workBuild);
		talentIds.Clear();
		uint[] array = petBaseInfo?.talentIds;
		if (array != null)
		{
			uint[] array2 = array;
			foreach (uint item in array2)
			{
				talentIds.Add(item);
			}
		}
		capacityId = petBaseInfo.capacityId;
		roulettePos = petBaseInfo.roulettePos;
		satietyVal = petBaseInfo.satietyVal;
		canteenId = petBaseInfo.canteenId;
		workStartTime = petBaseInfo.workStartTime;
		workPause = petBaseInfo.workPause;
		boxId = petBaseInfo.boxId;
		grade = petBaseInfo.grade;
		special = (PetSpecialType)petBaseInfo.special;
		catchItem = petBaseInfo.catchItem;
		autoWorkState = petBaseInfo.autoState;
		baseLv = ((petBaseInfo.baseLv == 0) ? 1u : petBaseInfo.baseLv);
		favorVal = petBaseInfo.favorVal;
		favorLv = petBaseInfo.favorLv;
		dailyFavorCount = petBaseInfo.dailyFavorCount;
		dailyFavorInfoList.Clear();
		dailyFavorInfoList.AddRange(petBaseInfo.dailyFavorVals);
		dailyFavorCountSyncTime = petBaseInfo.dailyFavorTime;
		DebugLogDailyFavorInfo();
		color = petBaseInfo.color;
		laborInfoList.Clear();
		if (petBaseInfo.laborInfos.Count != 0)
		{
			foreach (laborInfo laborInfo in petBaseInfo.laborInfos)
			{
				laborInfoList.Add(laborInfo);
			}
		}
		stationLock = petBaseInfo.stationLock;
		catchLevel = petBaseInfo.suppressLv;
		enemyType = petBaseInfo.originalType;
		tourState = petBaseInfo.tourState;
		colorMatId = petBaseInfo.colorful;
		wearSkinId = petBaseInfo.wearSkinId;
		canNotRelease = petBaseInfo.canNotRelease;
		starSoulStage = Math.Max((int)(petBaseInfo.soulLinkLevel >> 32), 1);
		starSoulNode = Math.Max((int)(petBaseInfo.soulLinkLevel & 0xFFFFFFFFu), 1);
	}

	private static uint DeriveTrialComprehensionLevel(int attrId, int second)
	{
		if (second <= 9)
		{
			return (uint)second;
		}
		TDPetLearningenum tplByEnumId = TDPetLearningenumTable.GetTplByEnumId(attrId);
		if (tplByEnumId.rowOffset == 0)
		{
			return 0u;
		}
		List<TDPetLearningtalentTable.EPetLearningTalentValueKey> idsByEnumId = TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance().GetIdsByEnumId(tplByEnumId.id);
		if (idsByEnumId == null)
		{
			return 0u;
		}
		foreach (TDPetLearningtalentTable.EPetLearningTalentValueKey item in idsByEnumId)
		{
			TDPetLearningtalent data = TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetData(item.id);
			List<int> range = data.range;
			if (range != null && range.Count >= 2 && second <= range.get_Item(1) && second > range.get_Item(0))
			{
				return (uint)data.type;
			}
		}
		return 0u;
	}

	private static List<Comprehension> BuildTrialComprehensionFromPetAttr(List<List<int>> petAttr, IList<Comprehension> serverComprehensions)
	{
		List<Comprehension> list = new List<Comprehension>();
		if (petAttr == null)
		{
			return list;
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		if (serverComprehensions != null)
		{
			foreach (Comprehension serverComprehension in serverComprehensions)
			{
				if (serverComprehension != null)
				{
					dictionary.set_Item(serverComprehension.attrId, serverComprehension.value);
				}
			}
		}
		foreach (List<int> item in petAttr)
		{
			if (item != null && item.Count >= 2)
			{
				uint num = (uint)item.get_Item(0);
				uint num2 = DeriveTrialComprehensionLevel(item.get_Item(0), item.get_Item(1));
				dictionary.TryGetValue(num, out var value);
				list.Add(new Comprehension
				{
					attrId = num,
					value = value,
					level = num2,
					initLevel = num2
				});
			}
		}
		return list;
	}

	private static void AppendTrialSkillsFromList(List<PetSkillInfo> skills, List<List<int>> skillList)
	{
		if (skillList == null)
		{
			return;
		}
		foreach (List<int> skill in skillList)
		{
			if (skill != null && skill.Count >= 3 && skill.get_Item(2) != 0)
			{
				skills.Add(new PetSkillInfo
				{
					skillId = (uint)skill.get_Item(1),
					skillLv = 1u,
					skillSlot = (uint)skill.get_Item(0)
				});
			}
		}
	}

	private static void AppendTrialSkillsFromDict(List<PetSkillInfo> skills, Dictionary<int, int> skillDict)
	{
		if (skillDict == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in skillDict)
		{
			if (item.Value != 0)
			{
				skills.Add(new PetSkillInfo
				{
					skillId = (uint)item.Value,
					skillLv = 1u,
					skillSlot = (uint)item.Key
				});
			}
		}
	}

	private static List<PetSkillInfo> BuildTrialSkillsFromCustomized(TDPetCustomized cfg)
	{
		List<PetSkillInfo> result = new List<PetSkillInfo>();
		List<List<int>> signatureSkillList;
		Dictionary<int, int> breakSkillList;
		List<List<int>> skillList;
		if (cfg.skillType == 0)
		{
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(cfg.petId);
			signatureSkillList = data.signatureSkillList;
			breakSkillList = data.breakSkillList;
			skillList = data.skillList;
		}
		else
		{
			signatureSkillList = cfg.signatureSkillList;
			breakSkillList = cfg.breakSkillList;
			skillList = cfg.skillList;
		}
		AppendTrialSkillsFromList(result, signatureSkillList);
		AppendTrialSkillsFromDict(result, breakSkillList);
		AppendTrialSkillsFromList(result, skillList);
		return result;
	}

	private static List<CNewGeneInfo> BuildTrialGenesFromCustomized(TDPetCustomized cfg)
	{
		List<CNewGeneInfo> list = new List<CNewGeneInfo>();
		uint num = 1u;
		if (cfg.talentDnaType != 0 && cfg.talentDna != 0)
		{
			list.Add(new CNewGeneInfo
			{
				pos = num,
				geneId = (uint)cfg.talentDna,
				geneLv = 1u
			});
			num++;
		}
		if (cfg.dnaType != 0 && cfg.dna != null)
		{
			foreach (int item in cfg.dna)
			{
				if (item != 0)
				{
					list.Add(new CNewGeneInfo
					{
						pos = num,
						geneId = (uint)item,
						geneLv = 1u
					});
					num++;
				}
			}
		}
		return list;
	}

	private void SyncTrialPetInfo(PetbaseInfo petBaseInfo)
	{
		petName = GetPetName(petBaseInfo);
		TDPetCustomized data = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(DataUtil.GetUuid2ConfigId(petBaseInfo.guid));
		configId = data.petId;
		List<Comprehension> list = BuildTrialComprehensionFromPetAttr(data.petAttr, petBaseInfo.comprehensions);
		if (list.Count > 0)
		{
			comprehension = list;
		}
		else
		{
			comprehension = petBaseInfo.comprehensions;
		}
		List<PetSkillInfo> list2 = BuildTrialSkillsFromCustomized(data);
		skills = ((list2.Count > 0) ? list2 : petBaseInfo.inherentSkills);
		feature = 0u;
		lv = data.level;
		speed = (uint)data.mountSpeed;
		grade = 0u;
		exp = 0u;
		rank = 1u;
		boxId = 0u;
		roulettePos = 0u;
		heroId = petBaseInfo.heroId;
		isLock = false;
		geneState = petBaseInfo.geneState;
		geneInfos.Clear();
		List<CNewGeneInfo> list3 = BuildTrialGenesFromCustomized(data);
		if (list3.Count > 0)
		{
			geneInfos.AddRange(list3);
		}
		else
		{
			List<NewGeneInfo> list4 = petBaseInfo?.geneInfos;
			if (list4 != null)
			{
				foreach (NewGeneInfo item2 in list4)
				{
					CNewGeneInfo cNewGeneInfo = new CNewGeneInfo();
					cNewGeneInfo.Populate(item2);
					geneInfos.Add(cNewGeneInfo);
				}
			}
		}
		urPos = petBaseInfo.urPos;
		workStatus = (PetStationedWorkStatusType)petBaseInfo.workStatus;
		workBuild = petBaseInfo.workBuild;
		m_homeBuildData = StoreManager.GetStore<HomeStore>().GetBuildData(workBuild);
		talentIds.Clear();
		uint[] array = petBaseInfo?.talentIds;
		if (array != null)
		{
			uint[] array2 = array;
			foreach (uint item in array2)
			{
				talentIds.Add(item);
			}
		}
		capacityId = petBaseInfo.capacityId;
		satietyVal = petBaseInfo.satietyVal;
		canteenId = petBaseInfo.canteenId;
		workStartTime = petBaseInfo.workStartTime;
		workPause = petBaseInfo.workPause;
		special = (PetSpecialType)petBaseInfo.special;
		catchItem = petBaseInfo.catchItem;
		autoWorkState = petBaseInfo.autoState;
		baseLv = ((petBaseInfo.baseLv == 0) ? 1u : petBaseInfo.baseLv);
		favorVal = petBaseInfo.favorVal;
		favorLv = petBaseInfo.favorLv;
		dailyFavorCount = petBaseInfo.dailyFavorCount;
		dailyFavorInfoList.Clear();
		dailyFavorInfoList.AddRange(petBaseInfo.dailyFavorVals);
		dailyFavorCountSyncTime = petBaseInfo.dailyFavorTime;
		DebugLogDailyFavorInfo();
		color = petBaseInfo.color;
		laborInfoList.Clear();
		if (petBaseInfo.laborInfos.Count != 0)
		{
			foreach (laborInfo laborInfo in petBaseInfo.laborInfos)
			{
				laborInfoList.Add(laborInfo);
			}
		}
		stationLock = petBaseInfo.stationLock;
		catchLevel = petBaseInfo.suppressLv;
		enemyType = petBaseInfo.originalType;
		colorMatId = petBaseInfo.colorful;
		wearSkinId = petBaseInfo.wearSkinId;
		canNotRelease = petBaseInfo.canNotRelease;
	}

	public void Populate(PetbaseInfo petBaseInfo)
	{
		guid = petBaseInfo.guid;
		if (GetIsTrial())
		{
			SyncTrialPetInfo(petBaseInfo);
			return;
		}
		SyncNormalPetInfo(petBaseInfo);
		EntityHandle petByUUID = EntityManager.GetPetByUUID(guid);
		if (petByUUID?.GetEntity<PetEntity>() != null)
		{
			SyncLevelData syncLevelData = ClassManager.Get<SyncLevelData>();
			syncLevelData.level = lv;
			petByUUID.GetEntity<PetEntity>().OnSyncServerData(ESyncServerDataType.EntityLevel, syncLevelData);
			ClassManager.Free(syncLevelData);
		}
	}

	private void GetNewSkillSlotInfo(PetbaseInfo data)
	{
	}

	public PetData(ulong guid)
	{
		this.guid = guid;
	}

	public PetData(PetData clonePet)
	{
		configId = clonePet.configId;
		guid = clonePet.guid;
		lv = clonePet.lv;
		rank = clonePet.rank;
		special = clonePet.special;
		wearSkinId = clonePet.wearSkinId;
	}

	public bool IsHomePetEntityWorkingInBuilding()
	{
		if (!IsWorking() || m_homeBuildData == null)
		{
			return false;
		}
		if (IsWorkPausing())
		{
			return false;
		}
		return m_homeBuildData.IsProducting();
	}

	public bool IsWorking()
	{
		if (workStatus != PetStationedWorkStatusType.PswstHomeWork)
		{
			return workStatus == PetStationedWorkStatusType.PswstWildWork;
		}
		return true;
	}

	public bool IsProducting()
	{
		if (m_homeBuildData == null)
		{
			if (workBuild != 0)
			{
				m_homeBuildData = StoreManager.GetStore<HomeStore>().GetBuildData(workBuild);
			}
			if (m_homeBuildData == null)
			{
				return false;
			}
		}
		return m_homeBuildData.IsProducting();
	}

	public bool IsWildWorking()
	{
		return workStatus == PetStationedWorkStatusType.PswstWildWork;
	}

	public bool IsRest()
	{
		if (workStatus != PetStationedWorkStatusType.PswstHomeRest && workStatus != PetStationedWorkStatusType.PswstWildRest && workStatus != PetStationedWorkStatusType.PswstFieldWork && workStatus != PetStationedWorkStatusType.PswstRanchWork)
		{
			return canteenId != 0;
		}
		return true;
	}

	public bool IsInMountRoulette()
	{
		return roulettePos != 0;
	}

	public bool IsInCanteen()
	{
		return canteenId != 0;
	}

	public PetState GetGamePlayStatus()
	{
		if (IsWorking())
		{
			return PetState.PetWorking;
		}
		if (IsRest())
		{
			return PetState.PetResting;
		}
		if (GetIsInHomeHub())
		{
			return PetState.PetHub;
		}
		if (heroId != 0L)
		{
			return PetState.PetHero;
		}
		if (IsInMountRoulette())
		{
			return PetState.PetRoulette;
		}
		return PetState.PetNormal;
	}

	public uint IsSpecialPet()
	{
		return color;
	}

	public bool GetIsSpecialPet()
	{
		if (special != PetSpecialType.PstColor && special != PetSpecialType.PstFlashColor)
		{
			return special == PetSpecialType.PstColorful;
		}
		return true;
	}

	public int GetSpecialParam()
	{
		return (int)color;
	}

	public int GetSpecialColorParam()
	{
		if (special != PetSpecialType.PstColor && special != PetSpecialType.PstFlashColor)
		{
			return 0;
		}
		return (int)color;
	}

	public bool HasFlashGene()
	{
		if (special != PetSpecialType.PstFlash && special != PetSpecialType.PstFlashColor)
		{
			return special == PetSpecialType.PstFlashColorful;
		}
		return true;
	}

	public string GetPetName()
	{
		return petName;
	}

	public int PetCfgId()
	{
		return configId;
	}

	public ulong PetGuid()
	{
		return guid;
	}

	public int PetLv()
	{
		return lv;
	}

	public uint GetExp()
	{
		return exp;
	}

	public uint PetCatchItemId()
	{
		return catchItem;
	}

	public uint GetAutoWorkState()
	{
		return autoWorkState;
	}

	public uint PetFavorVal()
	{
		return favorVal;
	}

	public uint PetFavorLv()
	{
		return favorLv;
	}

	public DailyFavorInfo GetDailyFavorInfo(int sourceType)
	{
		foreach (DailyFavorInfo dailyFavorInfo in dailyFavorInfoList)
		{
			if (dailyFavorInfo.sourceType == sourceType)
			{
				return dailyFavorInfo;
			}
		}
		return null;
	}

	public ulong GetHeroId()
	{
		return heroId;
	}

	public bool GetIsTrial()
	{
		return DataUtil.GetUuid2FightObjType(guid) == 9;
	}

	public uint GetPetGrade()
	{
		return grade;
	}

	public int GetPetAbilityAllAttriDecay(long? catchCurrencyNum = null)
	{
		long num = catchCurrencyNum ?? (AzurWorld.playerMgr?.myPlayerData?.GetCurrencyNum(22)).GetValueOrDefault();
		if (catchLevel == 0 || num >= catchLevel)
		{
			return 0;
		}
		TDPetLevelDecay? petLevelDecayByLvDif = TDPetLevelDecay.GetPetLevelDecayByLvDif((int)(catchLevel - num));
		if (!petLevelDecayByLvDif.HasValue)
		{
			return 0;
		}
		if (enemyType == 2)
		{
			return petLevelDecayByLvDif.Value.eliteAttriDown;
		}
		if (enemyType == 1)
		{
			return petLevelDecayByLvDif.Value.bossAttriDown;
		}
		return petLevelDecayByLvDif.Value.normalAttriDown;
	}

	public bool GetPetAbilityLimited()
	{
		return GetPetAbilityAllAttriDecay() != 0;
	}

	public int GetNoAnnoyMinCatchForce()
	{
		if (catchLevel == 0)
		{
			return 0;
		}
		int num = (int)catchLevel;
		for (int i = 0; i <= num; i++)
		{
			if (GetPetAbilityAllAttriDecay(i) == 0)
			{
				return i;
			}
		}
		return num;
	}

	public Comprehension GetTargetAttributeComprehension(uint attrEnumNum)
	{
		foreach (Comprehension item in comprehension)
		{
			if (item.attrId == attrEnumNum)
			{
				return item;
			}
		}
		return null;
	}

	public List<laborInfo> GetLaborInfoList()
	{
		return laborInfoList;
	}

	public bool GetIsFreeWork()
	{
		return autoWorkState != 0;
	}

	public bool GetIsStationLock()
	{
		return stationLock;
	}

	public uint GetSatietyVal()
	{
		if (!Macro.IgnoreMountSatiety)
		{
			return satietyVal;
		}
		return 10000u;
	}

	public bool GetWorkPause()
	{
		return workPause;
	}

	public uint GetCanteenId()
	{
		return canteenId;
	}

	public uint GetWorkBuildingGuid()
	{
		return workBuild;
	}

	public bool GetIsInHomeHub()
	{
		foreach (ulong homeHubStationedPetGuid in StoreManager.GetStore<HomeStore>().GetHomeHubStationedPetGuidList())
		{
			if (homeHubStationedPetGuid == guid)
			{
				return true;
			}
		}
		return false;
	}

	public int GetMaxSatietyVal()
	{
		TDPetHomeTalent data = TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(configId);
		if (!(data != null))
		{
			return 0;
		}
		return data.satietyScore;
	}

	private void DebugLogDailyFavorInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[奇波抚摸] 抚摸亲和度数据同步:");
		foreach (DailyFavorInfo dailyFavorInfo in dailyFavorInfoList)
		{
			stringBuilder.Append("\n");
			stringBuilder.Append($"==> sourceType = {dailyFavorInfo.sourceType}, favorValue = {dailyFavorInfo.favorVal}");
		}
	}
}
