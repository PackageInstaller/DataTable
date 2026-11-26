using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_Crop : BaseHomeModule
{
	public struct HomePetAutoWorkParams
	{
		public HomeLaborType homeLaborType;

		public ulong petGuid;

		public uint fieldBuildGuid;
	}

	private static readonly Dictionary<uint, double> s_fieldBuildGuid2EradicateTimeDic = new Dictionary<uint, double>();

	private List<Collider> m_attackedCropColliderList;

	protected override string MODULE_NAME => "Crop";

	public Dictionary<HomeLaborType, Dictionary<ulong, uint>> homeLaborType2PetGuid2AutoWorkTargetFieldBuildGuidDicDic { get; private set; } = new Dictionary<HomeLaborType, Dictionary<ulong, uint>>();

	protected override void OnInitialize()
	{
		InitMultiHarvest();
	}

	protected override void OnEnterHomeScene()
	{
	}

	protected override void OnExitHomeScene()
	{
	}

	protected override void OnDispose()
	{
		DisposeCropHouseAutoWorkData();
		DisposeMultiHarvest();
	}

	private void InitCropHouseAutoWorkData()
	{
	}

	private void DisposeCropHouseAutoWorkData()
	{
		foreach (KeyValuePair<HomeLaborType, Dictionary<ulong, uint>> item in homeLaborType2PetGuid2AutoWorkTargetFieldBuildGuidDicDic)
		{
			item.Value.Clear();
		}
		homeLaborType2PetGuid2AutoWorkTargetFieldBuildGuidDicDic.Clear();
	}

	public void TrySetHomePetAutoWorkData(HomePetAutoWorkParams homePetAutoWorkParams)
	{
		HomeLaborType homeLaborType = homePetAutoWorkParams.homeLaborType;
		if (homeLaborType == HomeLaborType.PLANT || homeLaborType == HomeLaborType.WATER || homeLaborType == HomeLaborType.HARVEST)
		{
			homeLaborType2PetGuid2AutoWorkTargetFieldBuildGuidDicDic.TryGetValue(homePetAutoWorkParams.homeLaborType, out var value);
			if (value == null)
			{
				value = new Dictionary<ulong, uint>();
				homeLaborType2PetGuid2AutoWorkTargetFieldBuildGuidDicDic.TryAdd(homeLaborType, value);
			}
			ulong petGuid = homePetAutoWorkParams.petGuid;
			uint fieldBuildGuid = homePetAutoWorkParams.fieldBuildGuid;
			if (fieldBuildGuid == 0)
			{
				value.TryRemove(petGuid);
			}
			else
			{
				value.set_Item(petGuid, fieldBuildGuid);
			}
		}
	}

	public bool GetIsAnyHomePetAutoWorkingOnTargetFieldBuild(uint targetFieldBuildGuid)
	{
		return GetIsAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid(targetFieldBuildGuid, 0uL);
	}

	public bool GetIsAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid(uint targetFieldBuildGuid, ulong excludePetGuid)
	{
		foreach (KeyValuePair<HomeLaborType, Dictionary<ulong, uint>> item in homeLaborType2PetGuid2AutoWorkTargetFieldBuildGuidDicDic)
		{
			HomeLaborType key = item.Key;
			Dictionary<ulong, uint> value = item.Value;
			if (!value.ContainsKey(excludePetGuid) && value.ContainsValue(targetFieldBuildGuid))
			{
				ulong key2 = value.Find((KeyValuePair<ulong, uint> item) => item.Value == targetFieldBuildGuid).Key;
				Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(key2);
				if (pet != null && pet.capacityId == (uint)key)
				{
					return true;
				}
				value.TryRemove(key2);
			}
		}
		return false;
	}

	private static double GetEradicatePlantCooldownSec()
	{
		return TDGameTable.QueryInt(ConstType.HOME_CROP_ERADICATE_PLANT_COOLDOWN, 60);
	}

	public static void RecordEradicateCrop(uint fieldBuildGuid)
	{
		if (fieldBuildGuid != 0)
		{
			s_fieldBuildGuid2EradicateTimeDic.set_Item(fieldBuildGuid, TimeUtility.NowServer);
		}
	}

	public static bool GetIsRecentlyEradicated(uint fieldBuildGuid)
	{
		if (!s_fieldBuildGuid2EradicateTimeDic.TryGetValue(fieldBuildGuid, out var value))
		{
			return false;
		}
		if (TimeUtility.NowServer - value < GetEradicatePlantCooldownSec())
		{
			return true;
		}
		s_fieldBuildGuid2EradicateTimeDic.Remove(fieldBuildGuid);
		return false;
	}

	public static double GetMinEradicateCooldownRemainSec()
	{
		if (s_fieldBuildGuid2EradicateTimeDic.Count == 0)
		{
			return 0.0;
		}
		double nowServer = TimeUtility.NowServer;
		double eradicatePlantCooldownSec = GetEradicatePlantCooldownSec();
		double num = 0.0;
		foreach (KeyValuePair<uint, double> item in s_fieldBuildGuid2EradicateTimeDic)
		{
			double num2 = eradicatePlantCooldownSec - (nowServer - item.Value);
			if (!(num2 <= 0.0) && (num <= 0.0 || num2 < num))
			{
				num = num2;
			}
		}
		return num;
	}

	public void ReqSetHomeCropOptionSettingStatus(HomeStoreModule_Crop.EHomeCorpSetting eHomeCorpSetting, bool isOn)
	{
		if (eHomeCorpSetting == HomeStoreModule_Crop.EHomeCorpSetting.None)
		{
			return;
		}
		uint homeCropSetting = StoreManager.GetStore<HomeStore>().cropModule.homeCropSetting;
		uint num2;
		if (isOn)
		{
			uint num = (uint)eHomeCorpSetting;
			num2 = homeCropSetting | num;
		}
		else
		{
			uint num = (uint)(~eHomeCorpSetting);
			num2 = homeCropSetting & num;
		}
		if (num2 == homeCropSetting)
		{
			return;
		}
		CSCropOptionSetting cSCropOptionSetting = ProtoFactory.Get<CSCropOptionSetting>();
		cSCropOptionSetting.optionSetting = num2;
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeFieldOptionSet, cSCropOptionSetting, (int errorCode, object rspData) =>
		{
			if (errorCode != 0)
			{
				EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeCropSettingRefresh);
			}
		}, isMask: false);
	}

	private void InitMultiHarvest()
	{
		if (m_attackedCropColliderList == null)
		{
			m_attackedCropColliderList = new List<Collider>();
		}
	}

	private void DisposeMultiHarvest()
	{
		m_attackedCropColliderList.Clear();
	}

	public void OnPlayerAttackCrop()
	{
		CollisionManager.GetCropCollidersNonAlloc(m_attackedCropColliderList);
		if (m_attackedCropColliderList.Count == 0)
		{
			return;
		}
		List<uint> list = new List<uint>();
		List<HomeCropBuild> homeCropBuildList = AzurWorld.HomeMgr.BuildModule.GetHomeCropBuildList();
		foreach (Collider attackedCropCollider in m_attackedCropColliderList)
		{
			foreach (HomeCropBuild item in homeCropBuildList)
			{
				if (item.GetIsOwnCropCollider(attackedCropCollider))
				{
					if (!list.Contains(item.guid))
					{
						list.Add(item.guid);
					}
					break;
				}
			}
		}
		ReqHarvestFieldList(list);
	}

	public void ReqHarvestFieldList(List<uint> buildGuidList, Action<CSHomeHarvestResultList> callback = null)
	{
		if (buildGuidList == null || buildGuidList.Count == 0)
		{
			return;
		}
		CSHomeHarvestList cSHomeHarvestList = ProtoFactory.Get<CSHomeHarvestList>();
		cSHomeHarvestList.buildGuids = buildGuidList.ToArray();
		for (int i = 0; i < buildGuidList.Count; i++)
		{
			uint guid = buildGuidList.get_Item(i);
			HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(guid);
			if (buildData.crop != null)
			{
				buildData.crop.harvestSeedId = buildData.crop.seedId;
			}
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoFieldHarvestList, cSHomeHarvestList, (int errorCode, object rspData) =>
		{
			if (errorCode == 0 && rspData is CSHomeHarvestResultList cSHomeHarvestResultList)
			{
				OnHarvestFieldList(cSHomeHarvestResultList);
				callback?.Invoke(cSHomeHarvestResultList);
			}
		});
	}

	private void OnHarvestFieldList(CSHomeHarvestResultList homeHarvestResultList)
	{
		HomeModule_Build buildModule = AzurWorld.HomeMgr.BuildModule;
		foreach (CSHomeHarvestResult result in homeHarvestResultList.results)
		{
			uint buildGuid = result.buildGuid;
			if (buildModule.GetHomeBuild(buildGuid) is HomeCropBuild homeCropBuild)
			{
				homeCropBuild.OnHarvest(result);
			}
		}
	}

	public GameObject GetNormalCropEffectGoByUpgradedItemGrade(int upgradedItemGrade)
	{
		string stringVal = TDGameTable.GetData($"HOME_CROP_LEVELUP_EFFECT_0{upgradedItemGrade}").stringVal;
		string address = "Effect/World/" + stringVal + ".prefab";
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<GameObject>(address, EAssetOperationModule.Home);
		if (!assetOperation.Success)
		{
			return UnityEngine.Object.Instantiate(new GameObject());
		}
		GameObject result = UnityEngine.Object.Instantiate(assetOperation.GetAsset<GameObject>());
		assetOperation.Dispose();
		return result;
	}

	public GameObject GetDnaTreeEffectGoByUpgradedItemGrade(int upgradedItemGrade)
	{
		string stringVal = TDGameTable.GetData($"HOME_CROP_LEVELUP_EFFECT_BIG_0{upgradedItemGrade}").stringVal;
		string address = "Effect/World/" + stringVal + ".prefab";
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<GameObject>(address, EAssetOperationModule.Home);
		if (!assetOperation.Success)
		{
			return UnityEngine.Object.Instantiate(new GameObject());
		}
		GameObject result = UnityEngine.Object.Instantiate(assetOperation.GetAsset<GameObject>());
		assetOperation.Dispose();
		return result;
	}

	public void PlayGoldenCropHarvestAudio()
	{
		AudioManager.Play("Play_SFX_CHAR_Home_GoldenCrop_Collect");
		LogHomeCropAudio("Play_SFX_CHAR_Home_GoldenCrop_Collect");
	}

	public void PlayFruitTreeStartRelocateAudio()
	{
		AudioManager.Play("Play_SFX_CHAR_Home_Plot_PickUp");
		LogHomeCropAudio("Play_SFX_CHAR_Home_Plot_PickUp");
	}

	public void PlayFruitTreeMoveAudio()
	{
		AudioManager.Play("Play_SFX_CHAR_Home_Plot_Move");
		LogHomeCropAudio("Play_SFX_CHAR_Home_Plot_Move");
	}

	public void PlayFruitTreeEndRelocateAudio()
	{
		AudioManager.Play("Play_SFX_CHAR_Home_Plot_Place");
		LogHomeCropAudio("Play_SFX_CHAR_Home_Plot_Place");
	}

	public void PlayAutoPlantHighStarSeedAudio()
	{
		AudioManager.Play("Play_SFX_System_UI_General_Icon_Dot_Click_L4");
		LogHomeCropAudio("Play_SFX_System_UI_General_Icon_Dot_Click_L4");
	}

	public void PlayAutoReceiveSeedAudio()
	{
		AudioManager.Play("Play_SFX_System_UI_General_Tab_Click_L2");
		LogHomeCropAudio("Play_SFX_System_UI_General_Tab_Click_L2");
	}

	private void LogHomeCropAudio(string eventName)
	{
	}
}
