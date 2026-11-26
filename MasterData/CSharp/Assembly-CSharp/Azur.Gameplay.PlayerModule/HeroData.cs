using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine.Pool;

namespace Azur.Gameplay.PlayerModule;

public class HeroData : IStoreData<HeroItemInfo>, IStoreData<HeroAttrInfo>, IStoreData<HeroBattleInfo>, IStoreData<KiboDuelHeroAttrInfo>
{
	public ulong guid;

	public int serverConfigId;

	public int configId;

	public int clothingId;

	public int lv;

	public int heroExp;

	public int heroRank;

	public int soulEssenceGuid;

	public List<int> systemSkillLevel = new List<int>();

	public int heroStar;

	public int heroGrade;

	public List<int> accessoryGuidList = new List<int>();

	public int waguid;

	public ulong petId;

	public int favorabilityExp;

	public int favorabilityLevel;

	public List<int> storeFavorRewards = new List<int>();

	public List<int> runeIds = new List<int>();

	public uint type;

	public ulong trailPetId;

	public uint charKiboState;

	public ulong rankReward;

	public uint playerId;

	public List<int> furnitures = new List<int>();

	public uint dailyGiftNum;

	public AttrInfoCollectionData attrInfoCollection = new AttrInfoCollectionData();

	public AttrInfoCollectionData displayAttrInfoCollection = new AttrInfoCollectionData();

	public Dictionary<int, int> skillDic = new Dictionary<int, int>();

	public AttrModuleInfo attrModuleInfo;

	public Dictionary<int, InjectData.SkillInfo> skillInfoDic = new Dictionary<int, InjectData.SkillInfo>();

	public Dictionary<int, InjectData.SkillInfo> spiritSkillDic = new Dictionary<int, InjectData.SkillInfo>();

	public Dictionary<int, InjectData.SkillInfo> ornamentSkillDic = new Dictionary<int, InjectData.SkillInfo>();

	public List<InjectData.SkillInfo> kiBoDuelSkills = new List<InjectData.SkillInfo>();

	public Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrInfoDic => attrInfoCollection.attrDic;

	public Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> displayAttrInfoDic => displayAttrInfoCollection.attrDic;

	public HeroData(ulong guid)
	{
		this.guid = guid;
	}

	public bool GetIsTrialHero()
	{
		return EntityManager.GetFightObjType(guid) == FightObjType.FOTrialHero;
	}

	public bool GetIsNormalHero()
	{
		return EntityManager.GetFightObjType(guid) == FightObjType.FOHero;
	}

	public void SetConfigIds(bool trail, int confId)
	{
		if (trail)
		{
			serverConfigId = DataUtil.GetUuid2ConfigId(guid);
			TDHeroInterim data = TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetData(serverConfigId);
			configId = ((data.id != 0) ? data.GetHeroId() : serverConfigId);
		}
		else
		{
			serverConfigId = confId;
			configId = confId;
		}
	}

	public ulong GetWearPet()
	{
		if (trailPetId != 0L)
		{
			return trailPetId;
		}
		return petId;
	}

	public ulong GetRankReward()
	{
		return rankReward;
	}

	public List<Lens.Gameplay.Modules.BigWorld.AttrInfo> GetAttrInfoes()
	{
		return attrInfoCollection.ToList();
	}

	public Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> GetCloneAttrInfoDic()
	{
		Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> dictionary = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();
		foreach (KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> item in attrInfoDic)
		{
			dictionary.set_Item(item.Key, item.Value);
		}
		return dictionary;
	}

	public List<InjectData.SkillInfo> GetCloneSkillLevel()
	{
		List<InjectData.SkillInfo> list = new List<InjectData.SkillInfo>();
		foreach (KeyValuePair<int, InjectData.SkillInfo> item in skillInfoDic)
		{
			list.Add(item.Value.Clone());
		}
		return list;
	}

	private void RefreshAttributes(AttrModuleInfo info, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrDict, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> displayAttrDict, bool isBattle = false)
	{
		GameUtil.PackHeroAttrModules(info, attrDict, displayAttrDict, isBattle);
	}

	private void RefreshHeroSkill(AttrModuleInfo info, bool isBattle = false)
	{
		foreach (KeyValuePair<int, AttrModule> moduel in info.moduels)
		{
			if (isBattle && moduel.Value.moduleType == 7)
			{
				continue;
			}
			foreach (KeyValuePair<int, HeroAttrSubModuleInfo> subModule in moduel.Value.subModules)
			{
				if (moduel.Value.moduleType == 1 && subModule.Value.skills != null)
				{
					GameUtil.RefreshSkillInfo(subModule.Value.skills.skills, spiritSkillDic);
				}
				if (moduel.Value.moduleType == 2 && subModule.Value.skills != null)
				{
					GameUtil.RefreshSkillInfo(subModule.Value.skills.skills, ornamentSkillDic);
				}
				if (subModule.Value.skills == null)
				{
					continue;
				}
				GameUtil.RefreshSkillInfo(subModule.Value.skills.skills, skillInfoDic);
				foreach (UnitSkillInfo skill in subModule.Value.skills.skills)
				{
					GameUtil.RefreshSkill((int)skill.skillId, (int)skill.skillLv, skillDic);
				}
			}
		}
	}

	public void Populate(HeroAttrInfo heroInfo)
	{
		if (attrModuleInfo == null)
		{
			attrModuleInfo = new AttrModuleInfo();
		}
		attrModuleInfo.RefreshModules(heroInfo);
		Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> dictionary = CollectionPool<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>, KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>.Get();
		Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> dictionary2 = CollectionPool<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>, KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>.Get();
		RefreshAttributes(attrModuleInfo, dictionary, dictionary2, isBattle: true);
		attrInfoCollection.SetAttrInfoes(dictionary);
		displayAttrInfoCollection.SetAttrInfoes(dictionary2);
		skillDic.Clear();
		skillInfoDic.Clear();
		spiritSkillDic.Clear();
		ornamentSkillDic.Clear();
		RefreshHeroSkill(attrModuleInfo, isBattle: true);
		CollectionPool<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>, KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>.Release(dictionary);
		CollectionPool<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>, KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>.Release(dictionary2);
	}

	private void RefreshSystemSkillLevel(HeroAttrInfo heroInfo)
	{
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(configId);
		if (data.skillSystem == null || data.skillSystem.Count == 0)
		{
			return;
		}
		foreach (HeroAttrModuleInfo module in heroInfo.modules)
		{
			if (module.moduleType != 0)
			{
				continue;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (HeroAttrSubModuleInfo subModule in module.subModules)
			{
				if (subModule.skills == null)
				{
					continue;
				}
				foreach (UnitSkillInfo skill in subModule.skills.skills)
				{
					dictionary.set_Item((int)skill.skillId, (int)skill.skillLv);
				}
			}
			if (dictionary.Count == 0)
			{
				break;
			}
			List<int> skillSystem = data.skillSystem;
			List<int> list = new List<int>(skillSystem.Count);
			for (int i = 0; i < skillSystem.Count; i++)
			{
				int key = skillSystem.get_Item(i);
				int item = (dictionary.TryGetValue(key, out var value) ? value : 0);
				list.Add(item);
			}
			bool flag = list.Count != systemSkillLevel.Count;
			if (!flag)
			{
				for (int j = 0; j < list.Count; j++)
				{
					if (list.get_Item(j) != systemSkillLevel.get_Item(j))
					{
						flag = true;
						break;
					}
				}
			}
			systemSkillLevel.Clear();
			systemSkillLevel.AddRange(list);
			if (flag)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroSkillLevelChange);
			}
			break;
		}
	}

	public void Populate(KiboDuelHeroAttrInfo heroInfo)
	{
		configId = (int)heroInfo.heroConfId;
		lv = (int)heroInfo.heroLv;
		heroStar = (int)heroInfo.heroStar;
		heroGrade = (int)heroInfo.heroGrade;
		skillDic.Clear();
		skillInfoDic.Clear();
		kiBoDuelSkills.Clear();
		foreach (UnitSkillInfo skill in heroInfo.skills)
		{
			if (skill.type == 1)
			{
				InjectData.SkillInfo item = new InjectData.SkillInfo
				{
					skillId = (int)skill.skillId,
					level = (int)skill.skillLv,
					skillSlot = (int)skill.skillSlot,
					type = (int)skill.type
				};
				kiBoDuelSkills.Add(item);
			}
			else
			{
				GameUtil.RefreshSkill((int)skill.skillId, (int)skill.skillLv, skillDic);
			}
		}
		GameUtil.RefreshSkillInfo(heroInfo.skills, skillInfoDic);
		Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> dictionary = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();
		GameUtil.PackAttrInfoByFightAttr(heroInfo.attrs, dictionary);
		attrInfoCollection.SetAttrInfoes(dictionary);
	}

	public void Populate(HeroItemInfo heroInfo)
	{
		if (heroInfo.ShouldSerializeGuid())
		{
			guid = heroInfo.guid;
		}
		if (heroInfo.ShouldSerializeConfId() || heroInfo.ShouldSerializeTrail())
		{
			bool trail = (heroInfo.ShouldSerializeTrail() ? heroInfo.trail : GetIsTrialHero());
			SetConfigIds(trail, (int)heroInfo.confId);
		}
		int num = lv;
		int lastExp = heroExp;
		EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(guid);
		if (heroInfo.ShouldSerializeHeroLv())
		{
			lv = (int)heroInfo.heroLv;
			if (aliveEntityByUUIDFast?.GetEntity<HeroEntity>() != null)
			{
				SyncLevelData syncLevelData = ClassManager.Get<SyncLevelData>();
				syncLevelData.level = lv;
				aliveEntityByUUIDFast.GetEntity<HeroEntity>().OnSyncServerData(ESyncServerDataType.EntityLevel, syncLevelData);
				ClassManager.Free(syncLevelData);
			}
			if (num != lv)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroLevelChange, VarList.Get() < lv);
			}
		}
		if (heroInfo.ShouldSerializeHeroExp())
		{
			heroExp = (int)heroInfo.heroExp;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroLevelExpChange, VarList.Get() < lv < heroExp);
			if (num != lv)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroLevelChange, VarList.Get() < lv);
			}
			WorldHelper.ShowExpHud(aliveEntityByUUIDFast, num, lastExp, lv, heroExp);
		}
		if (heroInfo.ShouldSerializeHeroRank())
		{
			heroRank = (int)heroInfo.heroRank;
		}
		if (heroInfo.ShouldSerializeWguid() && soulEssenceGuid != (int)heroInfo.wguid)
		{
			soulEssenceGuid = (int)heroInfo.wguid;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroWearSoulessenceChange, VarList.Get() < heroInfo.guid);
		}
		if (heroInfo.systemSkillLevels != null)
		{
			if (heroInfo.systemSkillLevels.Length != systemSkillLevel.Count)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroSkillLevelChange);
			}
			else
			{
				for (int i = 0; i < heroInfo.systemSkillLevels.Length; i++)
				{
					if (heroInfo.systemSkillLevels[i] != systemSkillLevel.get_Item(i))
					{
						EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroSkillLevelChange);
						break;
					}
				}
			}
			systemSkillLevel.Clear();
			uint[] systemSkillLevels = heroInfo.systemSkillLevels;
			foreach (uint item in systemSkillLevels)
			{
				systemSkillLevel.Add((int)item);
			}
		}
		if (heroInfo.ShouldSerializeHeroStar())
		{
			bool flag = heroGrade != (int)heroInfo.heroGrade;
			heroStar = (int)heroInfo.heroStar;
			heroGrade = (int)heroInfo.heroGrade;
			if (flag)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroGradeChange, VarList.Get() < heroInfo.guid);
			}
		}
		if (heroInfo.oguids != null)
		{
			accessoryGuidList.Clear();
			uint[] systemSkillLevels = heroInfo.oguids;
			foreach (uint item2 in systemSkillLevels)
			{
				accessoryGuidList.Add((int)item2);
			}
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroWearAccessoryChange, VarList.Get() < heroInfo.guid);
		}
		if (heroInfo.ShouldSerializeWaguid())
		{
			waguid = (int)heroInfo.waguid;
		}
		petId = heroInfo.petId;
		int num2 = favorabilityLevel;
		int num3 = favorabilityExp;
		if (heroInfo.ShouldSerializeFavorabilityExp())
		{
			favorabilityExp = (int)heroInfo.favorabilityExp;
		}
		if (heroInfo.ShouldSerializeFavorabilityLv())
		{
			favorabilityLevel = (int)heroInfo.favorabilityLv;
		}
		if (num2 != favorabilityLevel || num3 != favorabilityExp)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroFavorChange, VarList.Get() < heroInfo.guid < favorabilityExp < (num2 != favorabilityLevel));
			WorldHelper.ShowFavorHud(aliveEntityByUUIDFast, num2, num3, favorabilityLevel, favorabilityExp);
		}
		if (heroInfo.ShouldSerializeTrialPet())
		{
			trailPetId = heroInfo.trialPet;
		}
		if (heroInfo.ShouldSerializeCharKiboState())
		{
			charKiboState = heroInfo.charKiboState;
		}
		rankReward = heroInfo.heroRankReward;
		if (heroInfo.storeFavorRewards != null)
		{
			if (storeFavorRewards.Count != heroInfo.storeFavorRewards.Length)
			{
				storeFavorRewards.Clear();
				uint[] systemSkillLevels = heroInfo.storeFavorRewards;
				foreach (uint item3 in systemSkillLevels)
				{
					storeFavorRewards.Add((int)item3);
				}
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroFavorRewardChange, VarList.Get() < heroInfo.guid);
			}
		}
		else if (storeFavorRewards.Count > 0)
		{
			storeFavorRewards.Clear();
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroFavorRewardChange, VarList.Get() < heroInfo.guid);
		}
		if (heroInfo.runeIds != null)
		{
			runeIds.Clear();
			uint[] systemSkillLevels = heroInfo.runeIds;
			foreach (uint item4 in systemSkillLevels)
			{
				runeIds.Add((int)item4);
			}
		}
		if (heroInfo.furnitures != null && furnitures.Count != heroInfo.furnitures.Length)
		{
			furnitures.Clear();
			uint[] systemSkillLevels = heroInfo.furnitures;
			foreach (uint item5 in systemSkillLevels)
			{
				furnitures.Add((int)item5);
			}
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroFurnitureChange, VarList.Get() < heroInfo.guid);
		}
		if (heroInfo.ShouldSerializeDailyGiftNum())
		{
			dailyGiftNum = heroInfo.dailyGiftNum;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.DailyGiftNumChange, VarList.Get() < heroInfo.guid < dailyGiftNum);
		}
		if (heroInfo.ShouldSerializeType())
		{
			type = heroInfo.type;
		}
		if (heroInfo.ShouldSerializeHeroSkin())
		{
			bool flag2 = heroInfo.heroSkin != clothingId;
			clothingId = (int)heroInfo.heroSkin;
			if (flag2)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroClothChange, VarList.Get() < heroInfo.guid);
			}
		}
	}

	public void Populate(HeroBattleInfo data)
	{
	}

	public void ClearDynamicData()
	{
	}
}
