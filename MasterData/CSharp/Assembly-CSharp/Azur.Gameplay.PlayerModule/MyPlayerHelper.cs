using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public static class MyPlayerHelper
{
	public static void GetHeroCreateDataByGuid(ulong heroGuid, ref HeroCreateData data, bool ignorePet = false)
	{
		if (heroGuid == 0L)
		{
			return;
		}
		HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid);
		ulong wearPet = hero.GetWearPet();
		data.heroGuid = hero.guid;
		if (!ignorePet)
		{
			data.petGuid = wearPet;
			Lens.Gameplay.UI.PetData pet = AzurWorld.playerMgr.myPlayerData.petData.GetPet(wearPet);
			if (pet != null)
			{
				data.petConfigId = pet.configId;
				data.petSkinId = (int)pet.wearSkinId;
			}
		}
		GetHeroCreateDataByConfigId(hero.configId, ref data);
	}

	public static void GetHeroCreateDataByConfigId(int heroConfigId, ref HeroCreateData data)
	{
		if (heroConfigId != 0)
		{
			data.heroConfigId = heroConfigId;
			FormationUtil.ApplyPlayerMainRoleAvatar(ref data);
		}
	}

	public static int GetPlayerDefaultId(EPlayerSexType sex = EPlayerSexType.Female)
	{
		int result = 0;
		switch (sex)
		{
		case EPlayerSexType.Male:
			result = TDGameTable.GetDataByDefaultInt("AVATAR_HERO_ID_MALE", 199002);
			break;
		case EPlayerSexType.Female:
			result = TDGameTable.GetDataByDefaultInt("AVATAR_HERO_ID_FEMALE", 199001);
			break;
		}
		return result;
	}

	public static int GetHeroModelConstId(int sex)
	{
		if (sex != 1)
		{
			return 9999999;
		}
		return 9999998;
	}

	public static string GetMainHeroEmptyPath(int sex)
	{
		string empty = string.Empty;
		if (sex == 1)
		{
			return TDGameExtend.stringVal(TDGameTable.GetData("AVATAR_PREFAB_PATH_MALE"));
		}
		return TDGameExtend.stringVal(TDGameTable.GetData("AVATAR_PREFAB_PATH_FEMALE"));
	}

	public static void GetInjectPetData(InjectData.PetData inPetData, Lens.Gameplay.UI.PetData storeData)
	{
		if (inPetData == null || storeData == null)
		{
			return;
		}
		inPetData.petId = storeData.configId;
		inPetData.level = storeData.lv;
		inPetData.specialParam = (int)storeData.special;
		inPetData.colorParam = (int)storeData.color;
		inPetData.flashParam = inPetData.specialParam == 2 || inPetData.specialParam == 3 || inPetData.specialParam == 5;
		inPetData.starColorId = (int)storeData.colorMatId;
		inPetData.wearSkinId = (int)storeData.wearSkinId;
		inPetData.enemyType = (int)storeData.enemyType;
		foreach (KeyValuePair<int, int> item in storeData.skillDic)
		{
			inPetData.skillIdDict.set_Item(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> item2 in storeData.attrDict)
		{
			inPetData.attrs.Add(item2.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> inherentSkill in storeData.inherentSkills)
		{
			inPetData.inherentSkills.Add(inherentSkill.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> mountSkill in storeData.mountSkills)
		{
			inPetData.mountSkills.Add(mountSkill.Value);
		}
		inPetData.inherentSkills.Sort((InjectData.SkillInfo skill1, InjectData.SkillInfo skill2) =>
		{
			int num = skill1.skillSlot.CompareTo(skill2.skillSlot);
			return (num != 0) ? num : skill1.skillId.CompareTo(skill2.skillId);
		});
		foreach (KeyValuePair<int, InjectData.SkillInfo> geneSkill in storeData.geneSkills)
		{
			inPetData.geneSkills.Add(geneSkill.Value);
		}
	}

	public static void GetInjectVehicleData(InjectData.VehicleData inVehicleData, VehicleData storeData)
	{
		if (inVehicleData == null || storeData == null)
		{
			return;
		}
		foreach (KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> item in storeData.attrDict)
		{
			inVehicleData.attrs.Add(item.Value);
		}
	}

	public static void GetCurSceneBirthPos(ref Vector3 position, ref Quaternion rotation)
	{
		AzurWorld.positionMgr.GetCurSceneBirthPos(ref position, ref rotation);
		AzurWorld.positionMgr.PopulateClientSceneBirth(ref position, ref rotation);
	}

	public static void GetSceneLoadBirthPosAndRot(out Vector3 position, out Vector3 rotation)
	{
		AzurWorld.positionMgr.GetSceneLoadBirthPosAndRot(out position, out rotation);
	}

	public static void GetTargetBirthPos(ref Vector3 position, ref Quaternion rotation)
	{
		AzurWorld.positionMgr.GetTargetBirthPos(ref position, ref rotation);
	}

	public static bool IsOwnClothes(int clothId)
	{
		IReadOnlyList<PartInfo> list_Clothes = AzurWorld.playerMgr.myPlayerData.avatarData.list_Clothes;
		for (int i = 0; i < list_Clothes.Count; i++)
		{
			if (list_Clothes.get_Item(i).id == clothId)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsClothUnLock(int clothingId)
	{
		return AzurWorld.playerMgr.myPlayerData.unlockedClothes.Contains(clothingId);
	}

	private static AvatarData GetAvatarDataBySex(int sex)
	{
		AvatarData avatarData = null;
		PlayerWardrobeData playerWardrobeDataBySex = AzurWorld.playerMgr.myPlayerData.GetPlayerWardrobeDataBySex(sex);
		if (playerWardrobeDataBySex != null && playerWardrobeDataBySex.complexion > 0)
		{
			playerWardrobeDataBySex.GetAvatarData(ref avatarData);
		}
		return avatarData ?? AzurWorld.avatarMgr.GetDefaultData(sex);
	}

	public static AvatarData GetAvatarData(EPlayerSexType sexType, List<ClothesControl.EClothesRegion> myRegions, List<ClothesControl.EClothesRegion> hideRegions, List<int> clothesIds, bool isDefaultAvatarData)
	{
		AvatarData avatarData = null;
		AvatarData selfData = AzurWorld.avatarMgr.GetSelfData();
		if (isDefaultAvatarData || myRegions == null)
		{
			avatarData = AzurWorld.avatarMgr.GetDefaultData((int)sexType).Clone();
		}
		else
		{
			avatarData = ((selfData.Sex == (int)sexType) ? selfData.Clone() : GetAvatarDataBySex((int)sexType).Clone());
		}
		if (myRegions != null)
		{
			foreach (KeyValuePair<int, List<int>> item in avatarData.ClothesDict)
			{
				if (!myRegions.Contains((ClothesControl.EClothesRegion)item.Key))
				{
					item.Value.Clear();
				}
			}
		}
		if (clothesIds != null)
		{
			for (int i = 0; i < clothesIds.Count; i++)
			{
				avatarData.SetClothesId(clothesIds.get_Item(i));
			}
		}
		if (hideRegions != null)
		{
			for (int j = 0; j < hideRegions.Count; j++)
			{
				avatarData.RemoveClothesId((int)hideRegions.get_Item(j));
			}
		}
		return avatarData;
	}

	public static AvatarData GetAvatarDataForPreview(EPlayerSexType sexType, bool useDefaultAvatarData)
	{
		AvatarData avatarData;
		if (useDefaultAvatarData)
		{
			avatarData = AzurWorld.avatarMgr.GetDefaultData((int)sexType).Clone();
		}
		else
		{
			AvatarData selfData = AzurWorld.avatarMgr.GetSelfData();
			avatarData = ((selfData != null && selfData.Sex == (int)sexType) ? selfData.Clone() : GetAvatarDataBySex((int)sexType).Clone());
		}
		avatarData.SetSex((int)sexType);
		return avatarData;
	}

	public static AvatarController LoadUIPreviewWithPrefabContainer(LPrefabContainer heroMain, AvatarData avatarData, EPlayerSexType sexType, int pathClothId = 0, bool isSync = true, string animName = "Idle")
	{
		avatarData.SetSex((int)sexType);
		int playerDefaultId = GetPlayerDefaultId(sexType);
		string mainHeroPath = GameUtil.GetMainHeroPath(playerDefaultId, avatarData, pathClothId);
		heroMain.prefabName = mainHeroPath;
		heroMain.euler = Vector3.zero;
		ModelControl component = heroMain.prefab.GetComponent<ModelControl>();
		BiologyAvatar component2 = component.transform.GetChild(0).GetComponent<BiologyAvatar>();
		component2.isSync = isSync;
		AvatarController result = AzurWorld.avatarMgr.SetAvatarUIPreviewWithLoadStateNames(component, avatarData, playerDefaultId, new string[1] { "Idle" });
		PlayableAnimator component3 = component2.GetComponent<PlayableAnimator>();
		component3.Play(animName);
		component3.updateMode = PlayableAnimator.UpdateMode.Normal;
		return result;
	}

	public static AvatarController LoadMyAvatarDefaultWithPrefabContainer(LPrefabContainer heroMain, EPlayerSexType sexType)
	{
		return LoadMyAvatarWithPrefabContainer(heroMain, null, null, sexType);
	}

	public static AvatarController LoadMyAvatarWithPrefabContainer(LPrefabContainer heroMain, EPlayerSexType sexType)
	{
		List<ClothesControl.EClothesRegion> myRegions = new List<ClothesControl.EClothesRegion>
		{
			ClothesControl.EClothesRegion.Back,
			ClothesControl.EClothesRegion.Breast,
			ClothesControl.EClothesRegion.Cloth,
			ClothesControl.EClothesRegion.Head,
			ClothesControl.EClothesRegion.Weapon
		};
		return LoadMyAvatarWithPrefabContainer(heroMain, myRegions, null, sexType);
	}

	public static AvatarController LoadDefaultAvatarWithPrefabContainer(LPrefabContainer heroMain, EPlayerSexType sexType, List<int> clothesIds, bool isDefaultAvatarData)
	{
		return LoadMyAvatarWithPrefabContainer(heroMain, null, null, sexType, clothesIds, isSync: true, "Idle", isDefaultAvatarData);
	}

	public static AvatarController LoadMyAvatarWithPrefabContainer(LPrefabContainer heroMain, EPlayerSexType sexType, List<int> clothesIds)
	{
		List<ClothesControl.EClothesRegion> list = new List<ClothesControl.EClothesRegion>
		{
			ClothesControl.EClothesRegion.Back,
			ClothesControl.EClothesRegion.Breast,
			ClothesControl.EClothesRegion.Cloth,
			ClothesControl.EClothesRegion.Head,
			ClothesControl.EClothesRegion.Weapon
		};
		for (int i = 0; i < clothesIds.Count; i++)
		{
			TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothesIds.get_Item(i));
			if (data != null && list.Contains((ClothesControl.EClothesRegion)data.typeId))
			{
				list.Remove((ClothesControl.EClothesRegion)data.typeId);
			}
		}
		return LoadMyAvatarWithPrefabContainer(heroMain, list, null, sexType, clothesIds);
	}

	public static AvatarController LoadMyAvatarWithPrefabContainer(LPrefabContainer heroMain, List<ClothesControl.EClothesRegion> myRegions, List<ClothesControl.EClothesRegion> hideRegions, EPlayerSexType sexType = EPlayerSexType.Male, List<int> clothesIds = null, bool isSync = true, string animName = "Idle", bool isDefaultAvatarData = false)
	{
		int clothId = 0;
		if (clothesIds != null && clothesIds.Count > 0)
		{
			clothId = clothesIds.get_Item(0);
		}
		AvatarData avatarData = GetAvatarData(sexType, myRegions, hideRegions, clothesIds, isDefaultAvatarData);
		avatarData.SetSex((int)sexType);
		int playerDefaultId = GetPlayerDefaultId(sexType);
		string mainHeroPath = GameUtil.GetMainHeroPath(playerDefaultId, avatarData, clothId);
		heroMain.prefabName = mainHeroPath;
		heroMain.euler = Vector3.zero;
		ModelControl component = heroMain.prefab.GetComponent<ModelControl>();
		BiologyAvatar component2 = component.transform.GetChild(0).GetComponent<BiologyAvatar>();
		component2.isSync = isSync;
		AvatarController result = AzurWorld.avatarMgr.SetAvatarUIPreviewWithLoadStateNames(component, avatarData, playerDefaultId, new string[1] { "Idle" });
		PlayableAnimator component3 = component2.GetComponent<PlayableAnimator>();
		component3.Play(animName);
		component3.updateMode = PlayableAnimator.UpdateMode.Normal;
		return result;
	}

	public static void SetClothByAvatarCtrl(AvatarController avatarCtrl, int clothId)
	{
		avatarCtrl.SetClothes(clothId);
	}

	public static void RemoveClothByAvatarCtrl(AvatarController avatarCtrl, int clothId)
	{
		avatarCtrl.RemoveClothes(clothId);
	}

	public static void SetClothColorByAvatarCtrl(AvatarController avatarCtrl, int clothId, int colorId)
	{
		avatarCtrl.SetClothColorFormula(clothId, colorId);
	}

	public static void SetSilkValueByAvatarCtrl(AvatarController avatarCtrl, int clothId, int stockingId, int silkValue)
	{
		avatarCtrl.SetSilkValue(clothId, stockingId, silkValue);
	}

	public static void ChangeAvatarDefaultState(AvatarController avatarCtrl, bool isDefaultAvatarData)
	{
		AvatarData selfData = AzurWorld.avatarMgr.GetSelfData();
		AvatarData avatarData;
		if (isDefaultAvatarData)
		{
			avatarData = AzurWorld.avatarMgr.GetDefaultData(avatarCtrl.Sex).Clone();
		}
		else
		{
			avatarData = ((selfData.Sex != avatarCtrl.Sex) ? GetAvatarDataBySex(avatarCtrl.Sex).Clone() : selfData.Clone());
		}
		int num = 0;
		if (avatarCtrl.AvatarData.ClothesDict.ContainsKey(1) && avatarCtrl.AvatarData.ClothesDict.get_Item(1).Count > 0)
		{
			num = avatarCtrl.AvatarData.ClothesDict.get_Item(1).get_Item(0);
		}
		if (num != 0)
		{
			avatarData.SetClothesId(num);
		}
		avatarCtrl.SetAvatarData(avatarData, AnimatorControllerType.UIPreview, new string[1] { "Idle" });
	}
}
