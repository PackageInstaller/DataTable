using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.DropItems;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Home.Crop;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.World;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Home;

public class HomeCropBuild : BaseHomeBuild
{
	private readonly struct CropStateCnf(string _prefabPath, string _voiceName = null)
	{
		public readonly string prefabPath = _prefabPath;

		public readonly string voiceName = _voiceName;
	}

	private BaseHomeCrop m_baseHomeCrop;

	private Transform landRoot;

	private HomeCommonRendererVisible m_homeCropEdgeVisible;

	private Dictionary<string, GameObject> effectDic;

	private Transform[] corners = new Transform[4];

	private Transform[] edges = new Transform[16];

	private Transform[] turns = new Transform[8];

	private Dictionary<string, int> m_Key2TimerIdDic = new Dictionary<string, int>();

	private uint currSeedId;

	private HashSet<uint> relatedBuildGuidB4SetLocateSet = new HashSet<uint>();

	private static readonly CropStateCnf LandCnf = new CropStateCnf("Program/Home/pre_home_crop_land.prefab");

	private static readonly CropStateCnf RipeCnf = new CropStateCnf("Effect/Home/Plant/pre_home_crop_growup_01.prefab", "Play_SFX_CHAR_Home_Harvest");

	private static readonly CropStateCnf HarvestCnf = new CropStateCnf("Effect/Home/Plant/pre_home_crop_growup_02.prefab");

	private static readonly CropStateCnf WaterCnf = new CropStateCnf("Effect/Home/Plant/pre_plant_watering_ground_4.prefab", "Play_SFX_CHAR_Home_Boost");

	private bool m_IsShieldEffect = true;

	private HomeCropState currState;

	private CSHomeHarvestResult m_harvestResult;

	private List<WorldRewardData> dropRewardList = new List<WorldRewardData>();

	public BaseHomeCrop GetBaseHomeCrop()
	{
		return m_baseHomeCrop;
	}

	public HomeCropBuild(uint groupGroupType, uint blockId)
		: base(groupGroupType, blockId)
	{
	}

	public override void Init()
	{
		base.Init();
		m_baseHomeCrop = ClassManager.Get<BaseHomeCrop>();
		m_baseHomeCrop.Init(this);
		landRoot = PrefabManager.Instance.defaultLoader.Spawn(LandCnf.prefabPath, root).transform;
		landRoot.SetParent(root);
		landRoot.ActiveTrans(isActive: false);
		m_homeCropEdgeVisible = ClassManager.Get<HomeCommonRendererVisible>();
		m_homeCropEdgeVisible.Init(landRoot.transform);
		for (int i = 0; i < 4; i++)
		{
			corners[i] = landRoot.Find($"corner{i}");
		}
		for (int j = 0; j < 16; j++)
		{
			edges[j] = landRoot.Find($"edge{j}");
		}
		for (int k = 0; k < 8; k++)
		{
			turns[k] = landRoot.Find($"turn{k}");
		}
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.BuildGridUseChange, OnBuildGridUseChange);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.CropTreeStarLevelUp, OnCropTreeStarLevel);
	}

	protected override void BeforeSetLocate(Vector2 gridPos, uint rot)
	{
		base.BeforeSetLocate(gridPos, rot);
		AzurWorld.HomeMgr.InteractModule.RemoveFarmLandNxNInteractInfo(new Vector2(buildNode.position.x, buildNode.position.z), guid);
		List<uint> list = new List<uint>();
		list.Add(guid);
		list.AddRange(GetStoreData().crop.homeBuildCropNxNData.followedBuildGuidList);
		relatedBuildGuidB4SetLocateSet.Clear();
		foreach (uint item in list)
		{
			BaseHomeBuild homeBuild = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(item);
			if (homeBuild == null)
			{
				continue;
			}
			Vector2 vector = new Vector2(homeBuild.buildNode.position.x, homeBuild.buildNode.position.z);
			for (int i = -2; i <= 2; i++)
			{
				for (int j = -2; j <= 2; j++)
				{
					Vector2 buildNode2DPos = vector + new Vector2(i, j);
					uint farmlandBuildGuidByBuildNode2DPos = AzurWorld.HomeMgr.InteractModule.GetFarmlandBuildGuidByBuildNode2DPos(buildNode2DPos);
					if (farmlandBuildGuidByBuildNode2DPos != 0 && !list.Contains(farmlandBuildGuidByBuildNode2DPos))
					{
						relatedBuildGuidB4SetLocateSet.Add(farmlandBuildGuidByBuildNode2DPos);
					}
				}
			}
		}
		list.Clear();
		list = null;
	}

	protected override void AfterSetLocate()
	{
		base.AfterSetLocate();
		AzurWorld.HomeMgr.InteractModule.AddFarmLandNxNInteractInfo(new Vector2(buildNode.position.x, buildNode.position.z), guid);
		m_baseHomeCrop.RefreshCropRootPos();
		RefreshLand();
		foreach (uint item in relatedBuildGuidB4SetLocateSet)
		{
			(AzurWorld.HomeMgr.BuildModule.GetHomeBuild(item) as HomeCropBuild)?.RefreshLand();
		}
		RefreshNxNFieldView();
	}

	protected override void _OnEntityCreate(EntityHandle handle)
	{
		base._OnEntityCreate(handle);
		Transform[] componentsInChildren = buildEntityHandle.GetEntity<HomeObjectEntity>().transform.gameObject.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.gameObject.layer == LayerMask.NameToLayer("Hidden"))
			{
				transform.gameObject.layer = LayerMask.NameToLayer("Default");
			}
		}
		landRoot.ActiveTrans(isActive: true);
		m_homeCropEdgeVisible.Init(landRoot.transform);
		AudioManager.Play("Play_SFX_CHAR_Home_Reclaim");
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public override void RefreshBuildState()
	{
		HomeBuildData storeData = GetStoreData();
		if (storeData == null)
		{
			return;
		}
		foreach (uint followedBuildGuid in storeData.crop.homeBuildCropNxNData.followedBuildGuidList)
		{
			AzurWorld.HomeMgr.BuildModule.GetHomeBuild(followedBuildGuid).RefreshBuildState();
		}
		base.RefreshBuildState();
	}

	public override void RefreshBuildFromData()
	{
		if (!isEditing)
		{
			base.RefreshBuildFromData();
			if (GetStoreData() != null)
			{
				landRoot.position = offsetNode.position;
				RefreshLand();
				_CheckState();
				m_baseHomeCrop.RefreshFromData();
			}
		}
	}

	private void _CheckState()
	{
		HomeBuildCropData crop = GetStoreData().crop;
		if (crop.GetState() == HomeCropState.HARVEST && currState != HomeCropState.HARVEST && currState != HomeCropState.NONE)
		{
			_OnPlayEffect(RipeCnf, 0, 2000, Vector3.zero);
		}
		currState = crop.GetState();
	}

	private void RefreshNxNFieldView()
	{
		if (buildEntityHandle?.GetEntity<HomeObjectEntity>() != null)
		{
			HomeBuildCropNxNData homeBuildCropNxNData = GetStoreData().crop?.homeBuildCropNxNData;
			if (GetStoreData().crop.seedId == 0 && homeBuildCropNxNData != null && homeBuildCropNxNData.mainBuildGuid == 0)
			{
				buildEntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().localScale = Vector3.one;
				buildEntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().ActiveTrans(isActive: true);
				buildEntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().localPosition = Vector3.zero;
			}
			else if (homeBuildCropNxNData == null || (guid == homeBuildCropNxNData.mainBuildGuid && homeBuildCropNxNData.followedBuildGuidList.Count == 0))
			{
				buildEntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().localScale = Vector3.one;
				buildEntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().ActiveTrans(isActive: true);
				buildEntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().localPosition = Vector3.zero;
			}
			else if (guid != homeBuildCropNxNData.mainBuildGuid)
			{
				buildEntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().ActiveTrans(isActive: false);
			}
			else
			{
				buildEntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().localScale = new Vector3(2f, 1f, 2f);
				buildEntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().position = new Vector3(m_baseHomeCrop.GetCropRoot().position.x, buildEntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().position.y, m_baseHomeCrop.GetCropRoot().position.z);
			}
		}
	}

	public override HomeBuildPutState GetPutState()
	{
		if (StoreManager.GetStore<HomeStore>().IsBuildingCountOutLimit(guid))
		{
			return HomeBuildPutState.COUNT_OUT_LIMIT;
		}
		List<uint> list = AzurCollectionPool<List<uint>, uint>.Get();
		list.Clear();
		list.Add(guid);
		list.AddRange(GetStoreData().crop.homeBuildCropNxNData.followedBuildGuidList);
		foreach (uint item in list)
		{
			AzurWorld.HomeMgr.BuildModule.GetHomeBuild(item).GetGridInfo(out var vector, out var gridSize);
			for (int i = 0; (float)i < gridSize.x; i++)
			{
				for (int j = 0; (float)j < gridSize.y; j++)
				{
					uint num = HomeUtil.Pos2GridId(new Vector2(vector.x + (float)i, vector.y + (float)j));
					if (AzurWorld.HomeMgr.BuildModule.OnIsHadBuildByGridId(num, 0u, list))
					{
						AzurCollectionPool<List<uint>, uint>.Release(list);
						return HomeBuildPutState.OVERLAP_BUILD;
					}
					if (AzurWorld.HomeMgr.BuildModule.OnCheckHasMine(num))
					{
						AzurCollectionPool<List<uint>, uint>.Release(list);
						return HomeBuildPutState.OVERLAP_MINE;
					}
					if (!AzurWorld.HomeMgr.BuildModule.OnCheckIsCanEditGrid(num))
					{
						AzurCollectionPool<List<uint>, uint>.Release(list);
						return HomeBuildPutState.OUT_OF_AREA;
					}
				}
			}
		}
		AzurCollectionPool<List<uint>, uint>.Release(list);
		return HomeBuildPutState.SUCCESS;
	}

	private void _ClearPlant()
	{
		m_baseHomeCrop.ClearPlant();
	}

	private void OnBuildGridUseChange(EHomeEvents id, VarList args)
	{
		RefreshLand();
	}

	public void RefreshLand()
	{
		for (int i = 0; i < 4; i++)
		{
			corners[i].gameObject.SetActive(!CheckCropExist(i * 3) && !CheckCropExist(i * 3 + 1) && !CheckCropExist(i * 3 + 2));
		}
		for (int j = 0; j < 16; j++)
		{
			edges[j].gameObject.SetActive(!CheckCropExist(j / 4 * 3 - 1 + j % 4) && !CheckCropExist(j / 4 * 3 + j % 4));
		}
		for (int k = 0; k < 8; k++)
		{
			turns[k].gameObject.SetActive(!CheckCropExist(k / 4 * 6 + k % 4 / 2 + 2) && CheckCropExist(k / 2 + 1 + k / 4 * 4 + k % 2 * 2));
		}
	}

	private bool CheckCropExist(int id)
	{
		if (isEditing)
		{
			return false;
		}
		while (id < 0)
		{
			id += 12;
		}
		while (id > 11)
		{
			id -= 12;
		}
		int num = 0;
		int num2 = 0;
		switch (id)
		{
		case 0:
			num = 1;
			num2 = 2;
			break;
		case 1:
			num = 2;
			num2 = 2;
			break;
		case 2:
			num = 2;
			num2 = 1;
			break;
		case 3:
			num = 2;
			num2 = 0;
			break;
		case 4:
			num = 2;
			num2 = -1;
			break;
		case 5:
			num = 1;
			num2 = -1;
			break;
		case 6:
			num = 0;
			num2 = -1;
			break;
		case 7:
			num = -1;
			num2 = -1;
			break;
		case 8:
			num = -1;
			num2 = 0;
			break;
		case 9:
			num = -1;
			num2 = 1;
			break;
		case 10:
			num = -1;
			num2 = 2;
			break;
		case 11:
			num = 0;
			num2 = 2;
			break;
		}
		uint num3 = HomeUtil.Pos2GridId(gridPos + new Vector2(num, num2));
		BaseHomeBuild baseHomeBuild = AzurWorld.HomeMgr.BuildModule.OnGetBuildByGridId(num3);
		if (baseHomeBuild != null && baseHomeBuild is HomeCropBuild)
		{
			return true;
		}
		return false;
	}

	public void OnGetNearFourGrid(ref List<uint> list)
	{
		Vector2 pos = gridPos + new Vector2(-2f, 0f);
		Vector2 pos2 = gridPos + new Vector2(2f, 0f);
		Vector2 pos3 = gridPos + new Vector2(0f, 2f);
		Vector2 pos4 = gridPos + new Vector2(0f, -2f);
		if (AzurWorld.HomeMgr.BlockModule.OnCheckGridIdInBlockArea(BlockId, pos))
		{
			uint item = HomeUtil.Pos2GridId(pos);
			list.Add(item);
		}
		if (AzurWorld.HomeMgr.BlockModule.OnCheckGridIdInBlockArea(BlockId, pos2))
		{
			uint item2 = HomeUtil.Pos2GridId(pos2);
			list.Add(item2);
		}
		if (AzurWorld.HomeMgr.BlockModule.OnCheckGridIdInBlockArea(BlockId, pos3))
		{
			uint item3 = HomeUtil.Pos2GridId(pos3);
			list.Add(item3);
		}
		if (AzurWorld.HomeMgr.BlockModule.OnCheckGridIdInBlockArea(BlockId, pos4))
		{
			uint item4 = HomeUtil.Pos2GridId(pos4);
			list.Add(item4);
		}
	}

	public override void OnRefreshSelect(float delay = -1f)
	{
		m_baseHomeCrop.OnRefreshSelect(isEditing, IsSelect);
	}

	public override void Dispose()
	{
		AzurWorld.HomeMgr.InteractModule.RemoveFarmLandNxNInteractInfo(new Vector2(buildNode.position.x, buildNode.position.z), guid);
		if (AzurWorld.HomeMgr.isInHome)
		{
			AudioManager.Play("Play_SFX_CHAR_Home_Abandon");
		}
		PrefabManager.Instance.defaultLoader.Recycle(landRoot.gameObject);
		if (effectDic != null)
		{
			foreach (KeyValuePair<string, GameObject> item in effectDic)
			{
				PrefabManager.Instance.Destroy(item.Value);
			}
			effectDic.Clear();
		}
		foreach (int value in m_Key2TimerIdDic.Values)
		{
			TimerMgr.instance.Stop(value);
		}
		m_Key2TimerIdDic.Clear();
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.BuildGridUseChange, OnBuildGridUseChange);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.CropTreeStarLevelUp, OnCropTreeStarLevel);
		base.Dispose();
		_ClearPlant();
		ClassManager.Free(m_baseHomeCrop);
		m_baseHomeCrop = null;
		ClassManager.Free(m_homeCropEdgeVisible);
		m_homeCropEdgeVisible = null;
		relatedBuildGuidB4SetLocateSet.Clear();
		relatedBuildGuidB4SetLocateSet = null;
	}

	public void InvokePlant(uint itemId)
	{
		AzurWorld.HomeMgr.InteractModule.CropBuildGuidOfCropInteract = guid;
		AzurWorld.HomeMgr.InteractModule.SeedItemIdOfCropInteract = itemId;
		AzurWorld.HomeMgr.InteractModule.followerBuildGuidListOfCropInteract = AzurWorld.HomeMgr.InteractModule.GetFollowerBuildGuidList();
		SkillUtility.CastSkill(skillId: (AzurWorld.playerMgr.myPlayerData.baseInfoData.sex != EPlayerSexType.Male) ? int.Parse(WorldAdapter.GetGameTblData("HOME_SKILLID_SOW_HEROINE", "0")) : int.Parse(WorldAdapter.GetGameTblData("HOME_SKILLID_SOW_HERO", "0")), entity: EntityManager.ControllingEntity);
	}

	public void InvokeWater()
	{
		if (EntityManager.ControllingEntity.entity.state.currentFsmStateType != EFsmStateType.Skill && GetIsCanWater())
		{
			AliveVoiceManager.PlayEntityVoice("Home_Water", isDefaultHero: true);
			AzurWorld.HomeMgr.InteractModule.buildGuildOfWaterInteract = guid;
		}
	}

	private bool GetIsCanWater()
	{
		return GetStoreData().crop.GetIsNeedWater();
	}

	public void OnPlantWater(bool isPet)
	{
		if (!GetIsCanWater())
		{
			AzurWorld.HomeMgr.InteractModule.buildGuildOfWaterInteract = 0u;
			SkillUtility.StopSkill(EntityManager.ControllingEntity);
		}
		else
		{
			GetStoreData().crop.Req_Water(isPet);
			_OnPlayEffect(WaterCnf, 0, 2000, Vector3.zero, (!isPet) ? 1500 : 0);
		}
	}

	public void InvokeHarvest()
	{
		AliveVoiceManager.PlayEntityVoice("Home_HarvestPerfect", isDefaultHero: true);
		m_IsShieldEffect = false;
		GetStoreData().crop.Req_Harvest();
	}

	public void OnEradicateCrop(bool needTip = true)
	{
		int seedId = (int)GetStoreData().crop.seedId;
		if (seedId <= 0)
		{
			return;
		}
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(seedId);
		if (data == null)
		{
			return;
		}
		if (needTip)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.Get("home_farm_iscancel", data.cropName);
			pageCommonTipParams.confirmCallback = () =>
			{
				GetStoreData().crop.Req_Delete();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			GetStoreData().crop.Req_Delete();
		}
	}

	public void InvokePetHarvest()
	{
		m_IsShieldEffect = true;
		GetStoreData().crop.Req_Harvest(null, isPet: true);
	}

	public void OnHarvest(CSHomeHarvestResult homeHarvestResult)
	{
		m_harvestResult = homeHarvestResult;
		HomeUtil.ExtractHomeLevelExp(m_harvestResult.reward.rewards);
		WorldHelper.GetRewardData(m_harvestResult.reward, dropRewardList);
		int harvestSeedId = (int)GetStoreData().crop.harvestSeedId;
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(harvestSeedId);
		if (data == null)
		{
			MJLog.LogError("收获作物种子配置有问题{0}", harvestSeedId);
		}
		m_baseHomeCrop.OnHarvest(out var hadPreLoad);
		if (hadPreLoad)
		{
			_CheckState();
		}
		AudioManager.Play("Play_SFX_CHAR_Home_Ripe");
		CreateCropDropItem(m_harvestResult.dropIds?.ToList() ?? new List<uint>(), data, hadPreLoad);
	}

	private void CreateCropDropItem(List<uint> homeDropIdList, TDHomeSeeds seedConf, bool hadPreLoad)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[家园种植掉落] \n");
		bool hasExp = seedConf.homeDropId_exp > 0 && TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(seedConf.homeDropId_exp).minValue > 0;
		LoadPriority priority = AssetLoadPriority.GetPriority((LodLevel == EAOILodLevel.High) ? "Home_Crops_Harvest_Close" : "Home_Crops_Harvest_Far");
		IReadOnlyList<string> readOnlyList = TDGameTable.GetData("HOME_TECHEXP_CRYSTAL_RESOURCE").stringListVal();
		List<Vector3> offsetPosList = seedConf.dropOffsetPathList;
		int num = -1;
		int seedHomeDropId = ((seedConf.homeDropSeedId.Count > 0) ? seedConf.homeDropSeedId.get_Item(0) : (-1));
		int nextSeedHomeDropId = ((seedConf.homeDropNextSeedId.Count > 0) ? seedConf.homeDropNextSeedId.get_Item(0) : (-1));
		homeDropIdList.Sort((uint leftDropId, uint rightDropId) =>
		{
			if (leftDropId == rightDropId)
			{
				return 0;
			}
			TDHomeDrop data = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData((int)leftDropId);
			TDHomeDrop data2 = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData((int)rightDropId);
			if (data == null || data2 == null)
			{
				if (leftDropId <= rightDropId)
				{
					return 1;
				}
				return -1;
			}
			if (data.isSurprise != data2.isSurprise)
			{
				if (data.isSurprise != 1)
				{
					return 1;
				}
				return -1;
			}
			bool flag = seedHomeDropId == leftDropId || nextSeedHomeDropId == leftDropId;
			bool flag2 = seedHomeDropId == rightDropId || nextSeedHomeDropId == rightDropId;
			if (flag != flag2)
			{
				if (!flag)
				{
					return -1;
				}
				return 1;
			}
			return (leftDropId <= rightDropId) ? 1 : (-1);
		});
		stringBuilder.Append("根据后端返回的dropId生成的掉落物:\n");
		for (int num2 = 0; num2 < homeDropIdList.Count; num2++)
		{
			int dropGoIndex;
			num = (dropGoIndex = num + 1);
			uint num3 = homeDropIdList.get_Item(num2);
			TDHomeDrop tdHomeDrop = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData((int)num3);
			if (tdHomeDrop == null)
			{
				MJLog.LogError("[家园种植掉落] homeDropId:{0} 没有对应表配置", num3, ELogModule.Home);
				continue;
			}
			string dropPrefabPath = ((tdHomeDrop.dropPath.Length != 0) ? tdHomeDrop.dropPath[0] : string.Empty);
			Vector3 offsetPos;
			if (offsetPosList.Count == 0)
			{
				offsetPos = Vector3.one * 0.092f;
			}
			else
			{
				offsetPos = offsetPosList.get_Item(dropGoIndex % offsetPosList.Count);
			}
			stringBuilder.Append($"  |--dropGoIndex:{dropGoIndex}, dropId:{num3}, dropPrefabPath:{dropPrefabPath}, offsetPos:{offsetPos}\n");
			PrefabManager.Instance.defaultLoader.SpawnAsync(dropPrefabPath, (uint resId, GameObject dropGo) =>
			{
				if (!hadPreLoad && dropGoIndex == homeDropIdList.Count - 1)
				{
					_ClearPlant();
				}
				if (dropGoIndex < offsetPosList.Count || dropGoIndex == 0)
				{
					_OnPlayEffect(HarvestCnf, dropGoIndex, 2000, offsetPos);
				}
				Action<DropItemData> collectCallback = (DropItemData dropItemData) =>
				{
					if (dropGoIndex == 0 && dropRewardList.Count > 0)
					{
						ShowDropReward();
					}
					if (tdHomeDrop.isSurprise == 1)
					{
						AzurWorld.HomeMgr.CropModule.PlayGoldenCropHarvestAudio();
					}
				};
				Action<GameObject> recycle = (GameObject obj) =>
				{
					PrefabManager.Instance.defaultLoader.Recycle(dropGo);
				};
				DropItem dropItem = dropGo?.transform?.GetComponent<DropItem>();
				if (dropItem == null)
				{
					MJLog.LogError("[家园种植掉落] 掉落预制缺少 DropItem 组件，已回收：{0}", dropPrefabPath, ELogModule.Home);
					PrefabManager.Instance.defaultLoader.Recycle(dropGo);
					if (dropGoIndex == 0)
					{
						ShowDropReward();
					}
				}
				else
				{
					dropItem.SetDropItemData(0.3f, 0f, m_baseHomeCrop.GetCropRoot().position + offsetPos, UnityEngine.Random.Range(0, 360), collectCallback, recycle);
					dropItem.noFollow = dropRewardList.Count == 0;
					dropItem.floatingDuration = dropItem.origDuration + (float)dropGoIndex * 0.2f;
				}
			}, null, defaultActive: true, EAssetOperationModule.Effect, priority);
		}
		stringBuilder.Append("根据home_seeds的dropPath列显示额外的掉落模型:\n");
		for (int num4 = 0; num4 < seedConf.dropPath.Length; num4++)
		{
			int dropGoIndex2;
			num = (dropGoIndex2 = num + 1);
			string dropPrefabPath2 = seedConf.dropPath[num4];
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(dropPrefabPath2);
			bool isCrystal = false;
			foreach (string item in readOnlyList)
			{
				if (item.Equals(fileNameWithoutExtension))
				{
					isCrystal = true;
					break;
				}
			}
			Vector3 offsetPos2;
			if (offsetPosList.Count == 0)
			{
				offsetPos2 = Vector3.one * 0.092f;
			}
			else
			{
				offsetPos2 = offsetPosList.get_Item(dropGoIndex2 % offsetPosList.Count);
			}
			stringBuilder.Append($"  |--dropGoIndex:{dropGoIndex2}, dropPrefabPath:{dropPrefabPath2}, isCryStal:{isCrystal}, offsetPos:{offsetPos2}\n");
			PrefabManager.Instance.defaultLoader.SpawnAsync(dropPrefabPath2, (uint resId, GameObject dropGo) =>
			{
				DropItem component = dropGo.transform.GetComponent<DropItem>();
				if (component == null)
				{
					MJLog.LogError("[家园种植掉落] 掉落预制缺少 DropItem 组件，已回收：{0}", dropPrefabPath2, ELogModule.Home);
					PrefabManager.Instance.defaultLoader.Recycle(dropGo);
				}
				else
				{
					if (dropGoIndex2 < offsetPosList.Count || dropGoIndex2 == 0)
					{
						_OnPlayEffect(HarvestCnf, dropGoIndex2, 2000, offsetPos2);
					}
					Action<GameObject> recycle = (GameObject obj) =>
					{
						PrefabManager.Instance.defaultLoader.Recycle(dropGo);
					};
					Action<EDropStep> stepAction = (EDropStep step) =>
					{
						if ((!m_IsShieldEffect & isCrystal & hasExp) && step == EDropStep.Recycle)
						{
							EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.CropPlayExp, VarList.Get().AddV3(dropGo.transform.position).AddInt(4));
						}
					};
					component.SetDropItemData(0.3f, 0f, m_baseHomeCrop.GetCropRoot().position + offsetPos2, UnityEngine.Random.Range(0, 360), null, recycle, null, stepAction);
					component.noFollow = isCrystal || dropRewardList.Count == 0;
					component.floatingDuration = (isCrystal ? component.origDuration : (component.origDuration + (float)dropGoIndex2 * 0.2f));
				}
			}, null, defaultActive: true, EAssetOperationModule.Effect, priority);
		}
		m_IsShieldEffect = false;
	}

	private void ShowDropReward()
	{
		bool flag = false;
		uint[] dropIds = m_harvestResult.dropIds;
		foreach (uint num in dropIds)
		{
			TDHomeDrop data = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData((int)num);
			if (data == null)
			{
				MJLog.LogError("[家园种植] 家园收获 home_drop表数据不存在 dropId:{0}", num, ELogModule.Home);
			}
			else if (data.isSurprise == 1)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			HomeUtil.OnHandleShowHomeRewardShowType(0, m_harvestResult.reward, 5);
		}
		else
		{
			HomeUtil.OnHandleShowHomeReward(0, m_harvestResult.reward);
		}
	}

	private void _OnPlayEffect(CropStateCnf cnf, int index, int duration, Vector3 offsetPos, int delayTime = 0)
	{
		LoadPriority priority = AssetLoadPriority.GetPriority((LodLevel == EAOILodLevel.High) ? "Home_Crops_Harvest_Close" : "Home_Crops_Harvest_Far");
		if (effectDic == null)
		{
			effectDic = new Dictionary<string, GameObject>();
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(cnf.prefabPath);
		string key = $"{fileNameWithoutExtension}_{index}";
		if (!effectDic.TryGetValue(key, out var value))
		{
			PrefabManager.Instance.InstantiateAsync(cnf.prefabPath, EAssetOperationModule.Effect, (uint resIs, GameObject effectObj) =>
			{
				if (!isValid)
				{
					PrefabManager.Instance.Destroy(effectObj);
				}
				else
				{
					effectObj.transform.SetParent(m_baseHomeCrop.GetCropRoot());
					effectObj.transform.Reset();
					effectObj.transform.localPosition = offsetPos;
					effectDic.Add(key, effectObj);
					OnExportEffect(effectObj, key, duration, cnf.voiceName, delayTime);
				}
			}, null, priority);
		}
		else
		{
			OnExportEffect(value, key, duration, cnf.voiceName, delayTime);
		}
	}

	private void OnExportEffect(GameObject effectObj, string targetKey, int duration, string voiceName, int delayTime = 0)
	{
		effectObj.SetActive(value: false);
		string timeTag = "refresh_homeCrop_" + targetKey;
		TimerMgr.instance.Stop(m_Key2TimerIdDic.GetValueOrDefault(timeTag));
		if (delayTime > 0)
		{
			int value = TimerMgr.instance.Once((float d) =>
			{
				effectObj.SetActive(value: true);
				if (!string.IsNullOrEmpty(voiceName))
				{
					AudioManager.Play(voiceName, effectObj);
				}
				int value3 = TimerMgr.instance.Once((float num) =>
				{
					effectObj.SetActive(value: false);
				}, (float)duration / 1000f);
				m_Key2TimerIdDic.set_Item(timeTag, value3);
			}, (float)delayTime / 1000f);
			m_Key2TimerIdDic.set_Item(timeTag, value);
		}
		else
		{
			effectObj.SetActive(value: true);
			if (!string.IsNullOrEmpty(voiceName))
			{
				AudioManager.Play(voiceName, effectObj);
			}
			int value2 = TimerMgr.instance.Once((float d1) =>
			{
				effectObj.SetActive(value: false);
			}, (float)duration / 1000f);
			m_Key2TimerIdDic.set_Item(timeTag, value2);
		}
	}

	public override EAOIGroupType OnGetAOIGroupType()
	{
		return EAOIGroupType.Crop;
	}

	public override EHomeBuildType OnGetHomeBuildType()
	{
		return EHomeBuildType.CROP;
	}

	protected override void OnSetEntityUpdatePriority(bool priorityEnable)
	{
		buildEntityHandle?.GetEntity<HomeObjectEntity>()?.SetUpdatePriority(priorityEnable);
		m_baseHomeCrop.OnSetEntityUpdatePriority(priorityEnable);
	}

	protected override void OnBuildLodLevelChanged(EAOILodLevel oldLod, EAOILodLevel newLod)
	{
		m_baseHomeCrop.OnBuildLodLevelChanged(oldLod, newLod);
	}

	public override void OnSetHomeEntityVisible(bool visible, EEntityHideSource hideSource, bool immediately)
	{
		base.OnSetHomeEntityVisible(visible, hideSource, immediately);
		if (hideSource != EEntityHideSource.HomeHiZ)
		{
			m_baseHomeCrop.OnSetHomeEntityVisible(visible, hideSource);
			m_homeCropEdgeVisible?.SetVisible(visible, hideSource);
		}
	}

	public override void OnRefreshEffect()
	{
		m_baseHomeCrop.OnRefreshEffect();
	}

	private void OnCropTreeStarLevel(EHomeEvents eHomeEvents, VarList varList)
	{
		if (varList.GetUint(0) == guid)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("home_tree_levelup_notice", TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)GetHomeBuildData().crop.seedId).cropName.value));
		}
	}

	public void ReqRelocateNxNTree()
	{
		CSCropRePlant cSCropRePlant = ProtoFactory.Get<CSCropRePlant>();
		cSCropRePlant.mainBuild = new CSBuildTargetLocate();
		cSCropRePlant.mainBuild.guid = guid;
		cSCropRePlant.mainBuild.locate = new HomeBuildLocate();
		AzurWorld.HomeMgr.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId, out var _);
		if (blockId == 0)
		{
			blockId = BlockId;
		}
		uint num2 = gridId;
		cSCropRePlant.mainBuild.locate.blockId = blockId;
		cSCropRePlant.mainBuild.locate.anchor = num2;
		cSCropRePlant.mainBuild.locate.direction = rotId;
		Vector2 vector = HomeUtil.GridId2Pos(num2);
		Position3f position3f = ProtoFactory.Get<Position3f>();
		position3f.x = vector.x;
		position3f.y = 0f;
		position3f.z = vector.y;
		cSCropRePlant.mainBuild.locate.position = position3f;
		Position3f position3f2 = ProtoFactory.Get<Position3f>();
		position3f2.x = 0f;
		position3f2.y = 0f;
		position3f2.z = 0f;
		cSCropRePlant.mainBuild.locate.rotation = position3f2;
		Position3f position3f3 = ProtoFactory.Get<Position3f>();
		position3f3.x = 1f;
		position3f3.y = 1f;
		position3f3.z = 1f;
		cSCropRePlant.mainBuild.locate.scale = position3f3;
		Position3f position3f4 = ProtoFactory.Get<Position3f>();
		position3f4.x = 0f;
		position3f4.y = 0f;
		position3f4.z = 0f;
		cSCropRePlant.mainBuild.locate.center = position3f4;
		foreach (uint followedBuildGuid in GetStoreData().crop.homeBuildCropNxNData.followedBuildGuidList)
		{
			if (AzurWorld.HomeMgr.BuildModule.GetHomeBuild(followedBuildGuid) is HomeCropBuild homeCropBuild)
			{
				CSBuildTargetLocate cSBuildTargetLocate = new CSBuildTargetLocate();
				cSBuildTargetLocate.guid = homeCropBuild.guid;
				cSBuildTargetLocate.locate = new HomeBuildLocate();
				cSBuildTargetLocate.locate.blockId = blockId;
				cSBuildTargetLocate.locate.anchor = homeCropBuild.gridId;
				cSBuildTargetLocate.locate.direction = homeCropBuild.rotId;
				Vector2 vector2 = HomeUtil.GridId2Pos(homeCropBuild.gridId);
				Position3f position3f5 = ProtoFactory.Get<Position3f>();
				position3f5.x = vector2.x;
				position3f5.y = 0f;
				position3f5.z = vector2.y;
				cSBuildTargetLocate.locate.position = position3f5;
				Position3f position3f6 = ProtoFactory.Get<Position3f>();
				position3f6.x = 0f;
				position3f6.y = 0f;
				position3f6.z = 0f;
				cSBuildTargetLocate.locate.rotation = position3f6;
				Position3f position3f7 = ProtoFactory.Get<Position3f>();
				position3f7.x = 1f;
				position3f7.y = 1f;
				position3f7.z = 1f;
				cSBuildTargetLocate.locate.scale = position3f7;
				Position3f position3f8 = ProtoFactory.Get<Position3f>();
				position3f8.x = 0f;
				position3f8.y = 0f;
				position3f8.z = 0f;
				cSBuildTargetLocate.locate.center = position3f8;
				cSCropRePlant.followerBuilds.Add(cSBuildTargetLocate);
			}
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoFieldReplant, cSCropRePlant, (int errorCode, object rspData) =>
		{
			if (errorCode != 0)
			{
				RefreshBuildState();
				foreach (uint followedBuildGuid2 in GetStoreData().crop.homeBuildCropNxNData.followedBuildGuidList)
				{
					AzurWorld.HomeMgr.BuildModule.GetHomeBuild(followedBuildGuid2).RefreshBuildState();
				}
			}
		});
		AzurWorld.HomeMgr.CropModule.PlayFruitTreeEndRelocateAudio();
	}

	public bool GetIsOwnCropCollider(Collider collider)
	{
		if (m_baseHomeCrop == null)
		{
			return false;
		}
		return m_baseHomeCrop.GetIsOwnCropCollider(collider);
	}
}
