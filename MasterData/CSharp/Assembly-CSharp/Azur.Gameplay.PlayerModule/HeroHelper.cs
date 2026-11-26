using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class HeroHelper
{
	public static bool IsHeroTypeNeedDeal(int type)
	{
		if (type != 1 && type != 5 && type != 18 && type != 27)
		{
			return type == 30;
		}
		return true;
	}

	public static InjectData.ChampionFormationData GetChampionData(ulong guId)
	{
		HeroData heroData = null;
		heroData = ((!KiboDuelAPI.IsUseKiboDuelData()) ? AzurWorld.playerMgr.myPlayerData.heroData.GetHero(guId) : StoreManager.GetStore<KiBoDuelStore>().GetHero(guId));
		return GetChampionFormationData(heroData, heroData.configId);
	}

	public static InjectData.ChampionFormationData GetChampionData(int configId)
	{
		HeroData heroData = null;
		if (!KiboDuelAPI.IsInKiBoDuel())
		{
			heroData = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(configId);
		}
		return GetChampionFormationData(heroData, configId);
	}

	public static InjectData.ChampionFormationData GetTrialChampionData(int configId)
	{
		return GetChampionFormationData(null, configId);
	}

	public static InjectData.ChampionFormationData GetOtherHeroChampionData(ulong guId)
	{
		HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(guId);
		InjectData.ChampionFormationData championFormationData = GetChampionFormationData(hero, hero.configId);
		championFormationData.playerNetworkState = EPlayerNetworkState.RemoteControlled;
		return championFormationData;
	}

	public static InjectData.ChampionFormationData GetChampionFormationData(HeroData heroData, int configId)
	{
		InjectData.ChampionFormationData championFormationData = new InjectData.ChampionFormationData();
		championFormationData.championId = configId;
		if (heroData == null)
		{
			int num = 0;
			if (num == 0)
			{
				championFormationData.championLv = 1;
				championFormationData.championStar = 0;
				championFormationData.championRarity = 1;
				championFormationData.championRank = 0;
			}
			else
			{
				championFormationData.championLv = 1;
				championFormationData.championStar = 0;
				championFormationData.championRarity = 1;
				championFormationData.championRank = 0;
				Dictionary<int, float> baseAttribute = TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetData(num).GetBaseAttribute();
				Dictionary<int, float> extraAttribute = TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetData(num).GetExtraAttribute();
				foreach (KeyValuePair<int, float> item2 in baseAttribute)
				{
					Lens.Gameplay.Modules.BigWorld.AttrInfo item = new Lens.Gameplay.Modules.BigWorld.AttrInfo
					{
						id = item2.Key,
						baseValue = item2.Value,
						percent = 0f
					};
					if (extraAttribute.TryGetValue(item2.Key, out var value))
					{
						item.extraValue = value;
					}
					championFormationData.attrs.Add(item);
				}
			}
		}
		else
		{
			championFormationData.championLv = heroData.lv;
			championFormationData.championStar = heroData.heroGrade;
			championFormationData.championRarity = 1;
			championFormationData.championRank = heroData.heroRank;
			championFormationData.serviceID = heroData.guid;
			championFormationData.PlayerID = heroData.playerId;
			championFormationData.weaponData = new InjectData.WeaponData
			{
				weaponId = heroData.waguid,
				wguid = heroData.soulEssenceGuid
			};
			foreach (Lens.Gameplay.Modules.BigWorld.AttrInfo attrInfo in heroData.GetAttrInfoes())
			{
				championFormationData.attrs.Add(attrInfo);
			}
			championFormationData.skillLevel = heroData.GetCloneSkillLevel();
			if (heroData.kiBoDuelSkills != null && heroData.kiBoDuelSkills.Count >= 0)
			{
				foreach (InjectData.SkillInfo kiBoDuelSkill in heroData.kiBoDuelSkills)
				{
					championFormationData.kiBoSkillLevel.Add(kiBoDuelSkill.Clone());
				}
			}
			if (AzurWorld.service.entity.TryGetEntitySyncBlock(heroData.guid, out var syncBlock))
			{
				championFormationData.hp = syncBlock.hp;
				championFormationData.sp = syncBlock.sp;
			}
		}
		return championFormationData;
	}

	public static int CreateHeroEntity(HeroCreateData createData, Action<EntityHandle> callBack, Action cancelCallback = null)
	{
		InjectData.ChampionFormationData championFormationData = null;
		if (createData.isPhantomHero)
		{
			championFormationData = GetTrialChampionData(createData.heroConfigId);
		}
		else
		{
			championFormationData = ((createData.heroGuid == 0L) ? GetChampionData(createData.heroConfigId) : GetChampionData(createData.heroGuid));
		}
		if (!createData.isPhantomHero && championFormationData.PlayerID == 0)
		{
			championFormationData.PlayerID = AzurWorld.playerMgr.myPlayerId;
		}
		championFormationData.onlineMode = AzurWorld.Instance.OnlineMode;
		championFormationData.championId = ((championFormationData.championId == 0) ? createData.heroConfigId : championFormationData.championId);
		championFormationData.customPreloadStateId = createData.customPreloadStateId;
		championFormationData.stateModeTypeMask = createData.stateModeTypeMask;
		championFormationData.isPhantomHero = createData.isPhantomHero;
		championFormationData.createModule = createData.createModule;
		ECreateModule createModule = createData.createModule;
		if (createModule == ECreateModule.Fishing || createModule == ECreateModule.Story)
		{
			championFormationData.skillLevel.Clear();
		}
		return EntityManager.CreateAvatarHero(createData.heroGuid, createData.heroConfigId, createData.position, createData.rotation, championFormationData, createData.avatarData, callBack, cancelCallback);
	}

	public static int CreateHeroEntity(ulong guId, int configId, Vector3 position, Quaternion rotation, InjectData.ChampionFormationData championData, AvatarData avatarData, Action<EntityHandle> callBack, Action cancelCallback = null)
	{
		championData.onlineMode = AzurWorld.Instance.OnlineMode;
		return EntityManager.CreateAvatarHero(guId, configId, position, rotation, championData, avatarData, callBack, cancelCallback);
	}

	public static int CheckCanReviveHero(ulong guId, int configId, Vector3 position, Quaternion rotation, InjectData.ChampionFormationData championData, AvatarData avatarData, Action<EntityHandle> callBack)
	{
		championData.onlineMode = AzurWorld.Instance.OnlineMode;
		return EntityManager.CreateAvatarHero(guId, configId, position, rotation, championData, avatarData, callBack);
	}
}
