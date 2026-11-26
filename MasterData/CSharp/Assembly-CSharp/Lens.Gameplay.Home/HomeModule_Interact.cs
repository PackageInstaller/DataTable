using System.Collections.Generic;
using System.Linq;
using System.Linq.Extensions;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Home.Crop;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_Interact : BaseHomeModule
{
	public enum ENxNFarmLandConditionNotMetReason
	{
		None,
		NxNFarmlandInvalid,
		HasPlant
	}

	public class CustomInteractInfo : BaseInteractInfo
	{
		public string customKey;
	}

	public class BaseInteractInfo
	{
		public int interactConfigId;

		public GameObject interactGo;
	}

	public class VisitDormInteractInfo : BaseInteractInfo
	{
		public ulong heroGuid;
	}

	private List<uint> m_dataChangedHomeBuildGuidList = new List<uint>();

	private uint m_lastInteractBuildGuid;

	private bool m_lastInteractIsPet;

	public List<uint> followerBuildGuidListOfCropInteract;

	public int targetPlowFieldTypeId = -1;

	private bool m_HomeMainModeDirty = true;

	private HomeMainMode m_CachedHomeMainMode;

	private float m_ModeUpdateTimer;

	private const float MODE_UPDATE_INTERVAL = 0.15f;

	private uint m_CachedInteractBlockId;

	private TDHomeBlock m_CachedTDHomeBlock;

	private bool m_isPlow;

	private HomeFarmLandSelectGrid m_homeFarmLandSelectGrid;

	private Dictionary<Vector2, uint> m_farmLandBuildNode2DPos2BuildGuidDic;

	public bool isNxNFarmLandConditionMet;

	public ENxNFarmLandConditionNotMetReason nxnFarmLandConditionNotMetReason;

	private bool m_hasInitNxNCropInteract;

	private HashSet<uint> m_followerNxNBuildGuidSet;

	private const int HomeBuildingCustomWorldInteractConfigId = 5009;

	private List<string> m_carePages = new List<string> { "PageHomeExchangeSell" };

	private const int HomeBuildingReceiveProductsWorldInteractConfigId = 5000;

	private const int HomeBuildingOpenMainWindowWorldInteractConfigId = 5001;

	private const int HomeBuildingMoveWorldInteractConfigId = 5002;

	private const int HomeBuildingUpgradeWorldInteractConfigId = 5003;

	private const int HomeBuildingCropWorldInteractConfigId = 5004;

	private const int HomeBuildingWaterWorldInteractConfigId = 5005;

	private const int HomeBuildingHarvestWorldInteractConfigId = 5006;

	private const int HomeFruitTreeRelocateWorldInteractConfigId = 5007;

	private const int HomeNewBuildingUpgradeWorldInteractConfigId = 5008;

	private const int HomeShowPetWorldInteractConfigId = 5010;

	protected override string MODULE_NAME => "Interact";

	public uint lastInteractBlockIdWithPlayer { get; set; }

	private uint CurInteractBlockIdWithPlayer { get; set; }

	private uint CurInteractGridIdWithPlayer { get; set; }

	public uint currInteractBuildGuid { get; set; }

	public bool currInteractIsPet { get; set; }

	public uint CropBuildGuidOfCropInteract { get; set; }

	public uint SeedItemIdOfCropInteract { get; set; }

	public uint selectSeedItemId { get; set; }

	public uint buildGuildOfWaterInteract { get; set; }

	public uint targetOperationBuildGuid { get; set; }

	public uint targetOperationBlockId { get; set; }

	public uint targetOperationGridId { get; set; }

	public HomeMainMode curHomeMainMode { get; set; }

	public bool ShowBlockLight { get; set; } = true;

	public Dictionary<uint, List<BaseInteractInfo>> buildGuid2InteractInfoListDic { get; private set; } = new Dictionary<uint, List<BaseInteractInfo>>();

	protected override void OnInitialize()
	{
	}

	protected override void OnInitHomePreScene()
	{
		InitFarmLandSelectGrid();
	}

	protected override void OnInitHomeScene()
	{
		InitHomeBuildingCustomInteracts();
	}

	protected override void OnEnterHomeScene()
	{
		RefreshAllHomeBuildingWorldInteractOnEnterHome();
		InitFarmLandSelectGrid();
	}

	protected override void OnExitHomeScene()
	{
		ResetInteractData();
		ResetHomeMainMode();
		RemoveAllHomeBuildingWorldInteract();
		DisposeFarmLandSelectGrid();
		base.OnExitHomeScene();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (InHomeScene)
		{
			m_ModeUpdateTimer += deltaTime;
			if (m_ModeUpdateTimer >= 0.15f || m_HomeMainModeDirty)
			{
				_OnUpdateHomeInteract();
				m_HomeMainModeDirty = true;
				UpdateCurHomeMainMode();
				UpdateHomeFarmLandSelectGrid();
				m_ModeUpdateTimer = 0f;
				m_HomeMainModeDirty = false;
			}
		}
	}

	protected override void OnDispose()
	{
		ResetInteractData();
		ResetHomeMainMode();
		RemoveAllHomeBuildingWorldInteract();
		base.OnDispose();
	}

	protected override void OnRegisterEvents()
	{
		OnListenNetMsg(CSProtoIDType.CSProtoWorldMapSync, OnWorldMapSync);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, OnHomeBuildBlockBaseHomeBuildRefreshComplete);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.BaseHomeBuildCreated, OnBaseHomeBuildCreated);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.BeforeBaseHomeBuildRemoved, OnBeforeBaseHomeBuildRemoved);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.CurInteractHomeBuildingChange, OnCurInteractHomeBuildingChange);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.EditBuildChange, OnEditBuildChange);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.EditBuildChange, OnEditBuildChangeRefreshShowPet);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
	}

	protected override void OnUnregisterEvents()
	{
		OnCancelNetMsg(CSProtoIDType.CSProtoWorldMapSync, OnWorldMapSync);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, OnHomeBuildBlockBaseHomeBuildRefreshComplete);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.BaseHomeBuildCreated, OnBaseHomeBuildCreated);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.BeforeBaseHomeBuildRemoved, OnBeforeBaseHomeBuildRemoved);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.CurInteractHomeBuildingChange, OnCurInteractHomeBuildingChange);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.EditBuildChange, OnEditBuildChange);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.EditBuildChange, OnEditBuildChangeRefreshShowPet);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
	}

	protected override void OnRegisterSceneEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.BuildPosChange, OnHomeBuildPosChange);
	}

	protected override void OnUnregisterSceneEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.BuildPosChange, OnHomeBuildPosChange);
	}

	private void OnWorldMapSync(int code, object obj)
	{
		if (AzurWorld.HomeMgr.isInHome && AzurWorld.HomeMgr.BuildModule.GetHomeBuild(currInteractBuildGuid) == null)
		{
			_SetCurrInteractBuild(0u, currInteractIsPet);
		}
	}

	private void OnHomeBuildBlockBaseHomeBuildRefreshComplete(EHomeEvents homeEvents, VarList varList)
	{
		List<uint> dataChangedHomeBuildGuidList = varList?.GetObject(0) as List<uint>;
		RefreshHomeBuildingWorldInteractByDataChangedGuidList(dataChangedHomeBuildGuidList);
		_UpdateBuildInteract();
		WorldAdapter.SetHomeBuildInteract(currInteractBuildGuid, currInteractIsPet, forceRefresh: true);
	}

	private void _OnUpdateHomeInteract()
	{
		_UpdateBuildInteract();
	}

	private void _UpdateBuildInteract()
	{
		if (AzurWorld.HomeMgr.BlockModule.currEditBuild != null)
		{
			_SetCurrInteractBuild(0u);
			return;
		}
		lastInteractBlockIdWithPlayer = CurInteractBlockIdWithPlayer;
		uint playerRelativeGridId = GetPlayerRelativeGridId();
		CurInteractBlockIdWithPlayer = AzurWorld.HomeMgr.BuildModule.OnGeBlockIdByGridId(playerRelativeGridId);
		CurInteractGridIdWithPlayer = ((CurInteractBlockIdWithPlayer != 0) ? playerRelativeGridId : 0u);
		if (CurInteractGridIdWithPlayer != 0)
		{
			uint num = AzurWorld.HomeMgr.BuildModule.OnGetBuildGuidByGridId(CurInteractGridIdWithPlayer);
			if (num == 0)
			{
				uint playerRelativeGridId2 = GetPlayerRelativeGridId(1);
				num = AzurWorld.HomeMgr.BuildModule.OnGetBuildGuidByGridId(playerRelativeGridId2);
				CurInteractGridIdWithPlayer = ((num != 0) ? playerRelativeGridId2 : CurInteractGridIdWithPlayer);
			}
			if (num != 0)
			{
				_SetCurrInteractBuild(num);
				return;
			}
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			foreach (KeyValuePair<ulong, HomePet> homePet in AzurWorld.HomeMgr.PetModule.homePets)
			{
				HomePet value = homePet.Value;
				if (value.GetIsTransporting() && value.handle != null && (controllingEntity.entity.transform.position - value.handle.entity.transform.position).sqrMagnitude < 2f)
				{
					_SetCurrInteractBuild(value.storeData.workBuild, isPet: true);
					return;
				}
			}
		}
		_SetCurrInteractBuild(0u);
	}

	public Vector2 GetPlayerRelativeGridPos(int offsetForward = 0)
	{
		Entity entity = EntityManager.ControllingEntity?.entity;
		if (entity?.transform == null)
		{
			return Vector2.negativeInfinity;
		}
		Vector3 worldPosition = entity.transform.worldPosition;
		if (offsetForward > 0)
		{
			worldPosition += entity.transform.forward.normalized * offsetForward;
		}
		return new Vector2(worldPosition.x, worldPosition.z);
	}

	public uint GetPlayerRelativeGridId(int offsetForward = 0)
	{
		Entity entity = EntityManager.ControllingEntity?.entity;
		if (entity?.transform == null)
		{
			return 0u;
		}
		Vector3 worldPosition = entity.transform.worldPosition;
		if (offsetForward > 0)
		{
			worldPosition += entity.transform.forward.normalized * offsetForward;
		}
		return HomeUtil.Pos2GridId(worldPosition);
	}

	public void SetHomeMainModeDirty()
	{
		m_HomeMainModeDirty = true;
	}

	private TDHomeBlock GetCachedTDHomeBlock(uint blockId)
	{
		if (m_CachedInteractBlockId != blockId || m_CachedTDHomeBlock == null)
		{
			m_CachedInteractBlockId = blockId;
			m_CachedTDHomeBlock = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData((int)blockId);
		}
		return m_CachedTDHomeBlock;
	}

	protected void UpdateCurHomeMainMode()
	{
		if (m_CachedHomeMainMode == curHomeMainMode && !m_HomeMainModeDirty)
		{
			return;
		}
		if (AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerState() != EPlayerStatus.Normal)
		{
			curHomeMainMode = HomeMainMode.None;
			m_CachedHomeMainMode = curHomeMainMode;
			return;
		}
		if (CurInteractBlockIdWithPlayer == 0)
		{
			curHomeMainMode = HomeMainMode.None;
			m_CachedHomeMainMode = curHomeMainMode;
			return;
		}
		TDHomeBlock cachedTDHomeBlock = GetCachedTDHomeBlock(CurInteractBlockIdWithPlayer);
		if (cachedTDHomeBlock == null)
		{
			curHomeMainMode = HomeMainMode.None;
			m_CachedHomeMainMode = curHomeMainMode;
			return;
		}
		List<List<int>> retList = AzurCollectionPool<List<List<int>>, List<int>>.Get();
		try
		{
			cachedTDHomeBlock.unlockCondi.ToListList(ref retList, '#', '|');
			if (!ConditionHelper.CheckConditions(retList))
			{
				curHomeMainMode = HomeMainMode.BuildLock;
				m_CachedHomeMainMode = curHomeMainMode;
				return;
			}
		}
		finally
		{
			AzurCollectionPool<List<List<int>>, List<int>>.Release(retList);
		}
		if (cachedTDHomeBlock.blockType != 0)
		{
			return;
		}
		uint num = currInteractBuildGuid;
		if (num != 0)
		{
			HomeModule_Build buildModule = AzurWorld.HomeMgr.BuildModule;
			if (buildModule != null)
			{
				BaseHomeBuild homeBuild = buildModule.GetHomeBuild(num);
				if (homeBuild != null && homeBuild is HomeCropBuild)
				{
					curHomeMainMode = HomeMainMode.Crop;
					m_CachedHomeMainMode = curHomeMainMode;
					return;
				}
			}
		}
		curHomeMainMode = HomeMainMode.Build;
		m_CachedHomeMainMode = curHomeMainMode;
	}

	private void _SetCurrInteractBuild(uint guid, bool isPet = false)
	{
		currInteractBuildGuid = guid;
		currInteractIsPet = isPet;
		if (m_lastInteractBuildGuid == currInteractBuildGuid && m_lastInteractIsPet == currInteractIsPet)
		{
			return;
		}
		uint interactBuildGuid = GetInteractBuildGuid(m_lastInteractBuildGuid);
		uint interactBuildGuid2 = GetInteractBuildGuid(currInteractBuildGuid);
		if (interactBuildGuid != 0 && interactBuildGuid == interactBuildGuid2 && m_lastInteractIsPet == currInteractIsPet)
		{
			m_lastInteractBuildGuid = currInteractBuildGuid;
			m_lastInteractIsPet = currInteractIsPet;
			return;
		}
		WorldAdapter.SetHomeBuildInteract(guid, isPet);
		OnDispatchEvent(EHomeEvents.CurInteractHomeBuildingChange);
		if (m_lastInteractBuildGuid != 0)
		{
			BaseHomeBuild homeBuild = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(interactBuildGuid);
			homeBuild?.OnUpdate();
			homeBuild?.OnRefreshSelect();
		}
		BaseHomeBuild homeBuild2 = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(interactBuildGuid2);
		homeBuild2?.OnUpdate();
		homeBuild2?.OnRefreshSelect();
		m_lastInteractBuildGuid = currInteractBuildGuid;
		m_lastInteractIsPet = currInteractIsPet;
		SetHomeMainModeDirty();
	}

	private uint GetInteractBuildGuid(uint buildGuid)
	{
		if (buildGuid == 0)
		{
			return 0u;
		}
		uint valueOrDefault = (StoreManager.GetStore<HomeStore>().GetBuildData(buildGuid)?.crop?.homeBuildCropNxNData?.mainBuildGuid).GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			return buildGuid;
		}
		return valueOrDefault;
	}

	public bool GetIsInteractingBuild(uint guid)
	{
		if (!currInteractIsPet)
		{
			return GetInteractBuildGuid(currInteractBuildGuid) == GetInteractBuildGuid(guid);
		}
		return false;
	}

	public void ResetInteractData()
	{
		currInteractBuildGuid = 0u;
		m_lastInteractBuildGuid = 0u;
		m_lastInteractIsPet = false;
		ResetHeroWateringData();
	}

	private void ResetHomeMainMode()
	{
		curHomeMainMode = HomeMainMode.None;
		m_CachedHomeMainMode = HomeMainMode.None;
		m_HomeMainModeDirty = true;
	}

	public void ResetHeroWateringData()
	{
		if (buildGuildOfWaterInteract != 0)
		{
			StoreManager.GetStore<HomeStore>().GetBuildData(buildGuildOfWaterInteract)?.crop?.Req_StopWater();
			buildGuildOfWaterInteract = 0u;
		}
	}

	public uint GetCurrentInteractBlockId()
	{
		return CurInteractBlockIdWithPlayer;
	}

	public uint GetCurrentInteractGridId()
	{
		return CurInteractGridIdWithPlayer;
	}

	public uint GetCurrentInteractBuildGuid()
	{
		return currInteractBuildGuid;
	}

	public bool IsCurrentInteractPet()
	{
		return currInteractIsPet;
	}

	public void ClearCurrentInteract()
	{
		_SetCurrInteractBuild(0u);
		CurInteractBlockIdWithPlayer = 0u;
		CurInteractGridIdWithPlayer = 0u;
	}

	public HomeMainMode GetCurrentHomeMainMode()
	{
		return curHomeMainMode;
	}

	public void ReqLocateBuilding(uint guid, uint buildId, uint blockId, uint anchor, uint direction, OnNetMsgCallback callback, uint buildLevel = 0u)
	{
		AzurWorld.HomeMgr.PerformanceModule.SetIsPlayerActivelyChangeSetPass();
		CSBuildLocate cSBuildLocate = ProtoFactory.Get<CSBuildLocate>();
		cSBuildLocate.guid = guid;
		cSBuildLocate.buildId = buildId;
		cSBuildLocate.buildLevel = buildLevel;
		cSBuildLocate.locate = ProtoFactory.Get<HomeBuildLocate>();
		cSBuildLocate.locate.blockId = blockId;
		cSBuildLocate.locate.anchor = anchor;
		cSBuildLocate.locate.direction = direction;
		Vector2 vector = HomeUtil.GridId2Pos(anchor);
		Position3f position3f = ProtoFactory.Get<Position3f>();
		position3f.x = vector.x;
		position3f.y = 0f;
		position3f.z = vector.y;
		cSBuildLocate.locate.position = position3f;
		Position3f position3f2 = ProtoFactory.Get<Position3f>();
		Vector3 vector2 = Vector3.up * direction * 90f;
		position3f2.x = 0f;
		position3f2.y = vector2.y;
		position3f2.z = 0f;
		cSBuildLocate.locate.rotation = position3f2;
		Position3f position3f3 = ProtoFactory.Get<Position3f>();
		position3f3.x = 1f;
		position3f3.y = 1f;
		position3f3.z = 1f;
		cSBuildLocate.locate.scale = position3f3;
		Position3f position3f4 = ProtoFactory.Get<Position3f>();
		position3f4.x = 0f;
		position3f4.y = 0f;
		position3f4.z = 0f;
		cSBuildLocate.locate.center = position3f4;
		NetManager.SendMessage(CSProtoIDType.CSProtoBuildLocate, cSBuildLocate, (int errorCode, object rspData) =>
		{
			if (errorCode != 0)
			{
				AzurWorld.HomeMgr.BuildModule.GetHomeBuild(guid).RefreshBuildState();
			}
			callback?.Invoke(errorCode, rspData);
		});
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId);
		int num = ((data != null) ? data.groupId : (-1));
		if (num != 2016)
		{
			AliveVoiceManager.PlayEntityVoice("Home_PlaceBuilding", isDefaultHero: true);
		}
		if (num == 8001)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_home_elementcurrencystore_increase"));
		}
	}

	public void ReqUnLocateBuilding(uint guid, OnNetMsgCallback callback)
	{
		CSBuildUnlocate cSBuildUnlocate = ProtoFactory.Get<CSBuildUnlocate>();
		cSBuildUnlocate.guid = guid;
		NetManager.SendMessage(CSProtoIDType.CSProtoBuildUnlocate, cSBuildUnlocate, (int errorCode, object rspData) =>
		{
			callback?.Invoke(errorCode, rspData);
		});
	}

	public void DoHomeWorkEvent(int playerHomeSkillEffectKeyFrameValue)
	{
		switch ((HomeWorkEvent)playerHomeSkillEffectKeyFrameValue)
		{
		case HomeWorkEvent.Plant:
			StoreManager.GetStore<HomeStore>().GetBuildData(CropBuildGuidOfCropInteract)?.crop?.Req_Plant(SeedItemIdOfCropInteract, isPet: false, followerBuildGuidListOfCropInteract);
			break;
		case HomeWorkEvent.Open:
			if (m_isPlow)
			{
				InvokePlow();
			}
			else
			{
				InvokeRetireFarmland();
			}
			break;
		}
	}

	public void TryInvokePlow()
	{
		if (StoreManager.GetStore<HomeStore>().IsBuildingCountOutLimit())
		{
			WorldAdapter.ShowFlyMsg("home_building_num_1", isWordsKey: true);
			return;
		}
		HomeBuildBlock homeBuildBlock = AzurWorld.HomeMgr.BlockModule.GetHomeBlock(CurInteractBlockIdWithPlayer) as HomeBuildBlock;
		Vector2 gridPos = HomeUtil.GridId2Pos(CurInteractGridIdWithPlayer);
		if (HomeUtil.GetHomeBuildPutStateByGridInfoWhilePut(homeBuildBlock, gridPos, new Vector2(2f, 2f)) != HomeBuildPutState.SUCCESS)
		{
			WorldAdapter.ShowFlyMsg("notice_home_hoe_noplace", isWordsKey: true);
			return;
		}
		m_isPlow = true;
		targetOperationGridId = CurInteractGridIdWithPlayer;
		targetOperationBlockId = CurInteractBlockIdWithPlayer;
		AliveVoiceManager.PlayEntityVoice("Home_Plow", isDefaultHero: true);
		CastHomeSkillOfSwingHoe();
	}

	public void OnPlowingField(uint blockId, uint gridId)
	{
		if (StoreManager.GetStore<HomeStore>().IsBuildingCountOutLimit())
		{
			WorldAdapter.ShowFlyMsg("home_building_num_1", isWordsKey: true);
			return;
		}
		HomeBuildBlock homeBuildBlock = AzurWorld.HomeMgr.BlockModule.GetHomeBlock(blockId) as HomeBuildBlock;
		Vector2 gridPos = HomeUtil.GridId2Pos(gridId);
		if (HomeUtil.GetHomeBuildPutStateByGridInfoWhilePut(homeBuildBlock, gridPos, new Vector2(2f, 2f)) != HomeBuildPutState.SUCCESS)
		{
			WorldAdapter.ShowFlyMsg("notice_home_hoe_noplace", isWordsKey: true);
			return;
		}
		m_isPlow = true;
		targetOperationGridId = gridId;
		targetOperationBlockId = blockId;
		AliveVoiceManager.PlayEntityVoice("Home_Plow", isDefaultHero: true);
		CastHomeSkillOfSwingHoe();
	}

	public void InvokePlow()
	{
		if (targetOperationGridId == 0 || targetOperationBlockId == 0 || targetPlowFieldTypeId == -1 || !(AzurWorld.HomeMgr.BlockModule.GetHomeBlock(targetOperationBlockId) is HomeBuildBlock))
		{
			return;
		}
		CSFieldOperate cSFieldOperate = ProtoFactory.Get<CSFieldOperate>();
		cSFieldOperate.fieldType = (uint)targetPlowFieldTypeId;
		cSFieldOperate.locate = ProtoFactory.Get<HomeBuildLocate>();
		cSFieldOperate.locate.blockId = targetOperationBlockId;
		cSFieldOperate.locate.anchor = targetOperationGridId;
		cSFieldOperate.locate.direction = 0u;
		Vector2 vector = HomeUtil.GridId2Pos(targetOperationGridId);
		Position3f position3f = ProtoFactory.Get<Position3f>();
		position3f.x = vector.x;
		position3f.y = 0f;
		position3f.z = vector.y;
		cSFieldOperate.locate.position = position3f;
		Position3f position3f2 = ProtoFactory.Get<Position3f>();
		position3f2.x = 0f;
		position3f2.y = 0f;
		position3f2.z = 0f;
		cSFieldOperate.locate.rotation = position3f2;
		Position3f position3f3 = ProtoFactory.Get<Position3f>();
		position3f3.x = 1f;
		position3f3.y = 1f;
		position3f3.z = 1f;
		cSFieldOperate.locate.scale = position3f3;
		Position3f position3f4 = ProtoFactory.Get<Position3f>();
		position3f4.x = 0f;
		position3f4.y = 0f;
		position3f4.z = 0f;
		cSFieldOperate.locate.center = position3f4;
		AzurWorld.HomeMgr.PerformanceModule.SetIsPlayerActivelyChangeSetPass();
		NetManager.SendMessage(CSProtoIDType.CSProtoFieldOpen, cSFieldOperate, (int errorCode, object rspData) =>
		{
			if (!(rspData is WorldMapHomeBuild))
			{
				MJLog.LogError("没有返回的旱田数据");
			}
			else if (errorCode != 0)
			{
				MJLog.LogError("耕田操作失败");
			}
		});
		targetOperationGridId = 0u;
		targetOperationBlockId = 0u;
	}

	public void TryInvokeRetireFarmland()
	{
		m_isPlow = false;
		targetOperationBuildGuid = currInteractBuildGuid;
		InvokeRetireFarmland();
	}

	public void InvokeRetireFarmland()
	{
		SCFieldCloseReq sCFieldCloseReq = new SCFieldCloseReq();
		sCFieldCloseReq.fieldId = targetOperationBuildGuid;
		AzurWorld.HomeMgr.PerformanceModule.SetIsPlayerActivelyChangeSetPass();
		NetManager.SendMessage(CSProtoIDType.CSProtoFieldClose, sCFieldCloseReq, HomeUtil.OnHandleShowHomeReward);
		targetOperationBuildGuid = 0u;
	}

	public void CastHomeSkillOfSwingHoe()
	{
		int weaponId = int.Parse(WorldAdapter.GetGameTblData("HOME_WEAPON_ID_HOE", "0"));
		using WeaponAdditionTransmitArgs weaponAdditionTransmitArgs = ClassManager.Get<WeaponAdditionTransmitArgs>();
		weaponAdditionTransmitArgs.weaponId = weaponId;
		weaponAdditionTransmitArgs.add = true;
		EntityManager.ControllingEntity.entity.Transmit(ETransmitType.AddWeapon, weaponAdditionTransmitArgs);
		SkillUtility.CastSkill(skillId: (AzurWorld.playerMgr.myPlayerData.baseInfoData.sex != EPlayerSexType.Male) ? 19900150 : 19900250, entity: EntityManager.ControllingEntity);
	}

	public void FastPlowForGm()
	{
	}

	public void FastPlantForGm(uint seedId = 310032u)
	{
		List<HomeBuildCropData> list = new List<HomeBuildCropData>();
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			if (list.Count == 1)
			{
				break;
			}
			HomeBuildCropData crop = buildData.Value.crop;
			if (crop != null && crop.seedId == 0)
			{
				list.Add(crop);
			}
		}
		foreach (HomeBuildCropData item in list)
		{
			item.Req_Plant(seedId);
		}
	}

	private void InitFarmLandSelectGrid()
	{
		if (!m_hasInitNxNCropInteract)
		{
			m_homeFarmLandSelectGrid = new HomeFarmLandSelectGrid();
			m_homeFarmLandSelectGrid.Init();
			if (m_farmLandBuildNode2DPos2BuildGuidDic == null)
			{
				m_farmLandBuildNode2DPos2BuildGuidDic = new Dictionary<Vector2, uint>();
			}
			isNxNFarmLandConditionMet = false;
			nxnFarmLandConditionNotMetReason = ENxNFarmLandConditionNotMetReason.None;
			m_followerNxNBuildGuidSet = new HashSet<uint>();
			m_hasInitNxNCropInteract = true;
		}
	}

	private void DisposeFarmLandSelectGrid()
	{
		m_hasInitNxNCropInteract = false;
		m_homeFarmLandSelectGrid.Dispose();
		m_homeFarmLandSelectGrid = null;
		m_farmLandBuildNode2DPos2BuildGuidDic.Clear();
		isNxNFarmLandConditionMet = false;
		nxnFarmLandConditionNotMetReason = ENxNFarmLandConditionNotMetReason.None;
		m_followerNxNBuildGuidSet.Clear();
		m_followerNxNBuildGuidSet = null;
	}

	private void UpdateHomeFarmLandSelectGrid()
	{
		if (curHomeMainMode != HomeMainMode.Crop || UIManager.GetPage("PageHomeCropEditor") != null || AzurWorld.HomeMgr.BlockModule.OnIsEditorState())
		{
			SetFarmLandSelectGridIsActive(isActive: false);
			return;
		}
		uint mainBuildGuid = StoreManager.GetStore<HomeStore>().GetBuildData(currInteractBuildGuid).crop.homeBuildCropNxNData.mainBuildGuid;
		mainBuildGuid = ((mainBuildGuid != 0) ? mainBuildGuid : currInteractBuildGuid);
		BaseHomeBuild homeBuild = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(mainBuildGuid);
		if (selectSeedItemId == 0)
		{
			HomeBuildData storeData = homeBuild.GetStoreData();
			if (storeData != null && storeData.crop?.seedId <= 0)
			{
				SetFarmLandSelectGridIsActive(isActive: false);
				return;
			}
		}
		SetFarmLandSelectGridIsActive(isActive: true);
		if (homeBuild.GetStoreData().crop.seedId != 0)
		{
			UpdateSelectGridOfCurInteractPlant(homeBuild);
		}
		else
		{
			UpdateSelectGridOfCurSelectSeed();
		}
	}

	private void UpdateSelectGridOfCurInteractPlant(BaseHomeBuild baseHomeBuildOfCrop)
	{
		List<int> homeItemSize = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)baseHomeBuildOfCrop.GetStoreData().crop.seedId).homeItemSize;
		int width = homeItemSize.get_Item(0);
		int height = homeItemSize.get_Item(1);
		HomeCropBuild homeCropBuild = baseHomeBuildOfCrop as HomeCropBuild;
		SetFarmLandSelectGridPosAndSize(homeCropBuild.GetBaseHomeCrop().GetCropRoot().position, width, height);
		SetFarmLandSelectGridState(HomeFarmLandSelectGrid.Status.Forbid);
	}

	private void UpdateSelectGridOfCurSelectSeed()
	{
		Vector3 position = AzurWorld.HomeMgr.BuildModule.GetHomeBuild(currInteractBuildGuid).buildNode.position;
		Vector2 vector = new Vector2(position.x, position.z);
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)selectSeedItemId).subId);
		List<int> homeItemSize = data.homeItemSize;
		int num = homeItemSize.SafeGetDataSlient(0, 2) / 2;
		int num2 = homeItemSize.SafeGetDataSlient(1, 2) / 2;
		Vector3 position2 = EntityManager.ControllingEntity.entity.transform.position;
		Vector2 vector2 = new Vector2(position2.x, position2.z);
		float num3;
		if (num2 % 2 != 0)
		{
			num3 = vector.x;
		}
		else
		{
			num3 = ((!(vector2.x < vector.x)) ? (vector.x + 1f) : (vector.x - 1f));
		}
		float num4;
		if (num % 2 != 0)
		{
			num4 = vector.y;
		}
		else
		{
			num4 = ((!(vector2.y < vector.y)) ? (vector.y + 1f) : (vector.y - 1f));
		}
		Vector2 vector3 = new Vector2(num3, num4);
		Vector3 centerPointPos = new Vector3(vector3.x, position.y, vector3.y);
		int width = 2 * num2;
		int height = 2 * num;
		SetFarmLandSelectGridPosAndSize(centerPointPos, width, height);
		List<Vector2> list = AzurCollectionPool<List<Vector2>, Vector2>.Get();
		list.Clear();
		List<float> list2 = AzurCollectionPool<List<float>, float>.Get();
		list2.Clear();
		List<float> list3 = AzurCollectionPool<List<float>, float>.Get();
		list3.Clear();
		if (num2 % 2 == 0)
		{
			for (int i = 0; i < num2 / 2; i++)
			{
				int num5 = 2 * i + 1;
				list2.Add(num3 - (float)num5);
				list2.Add(num3 + (float)num5);
			}
		}
		else
		{
			for (int j = 0; j <= num2 / 2; j++)
			{
				if (j == 0)
				{
					list2.Add(num3);
					continue;
				}
				int num6 = 2 * j;
				list2.Add(num3 - (float)num6);
				list2.Add(num3 + (float)num6);
			}
		}
		if (num % 2 == 0)
		{
			for (int k = 0; k < num / 2; k++)
			{
				int num7 = 2 * k + 1;
				list3.Add(num4 - (float)num7);
				list3.Add(num4 + (float)num7);
			}
		}
		else
		{
			for (int l = 0; l <= num / 2; l++)
			{
				if (l == 0)
				{
					list3.Add(num4);
					continue;
				}
				int num8 = 2 * l;
				list3.Add(num4 - (float)num8);
				list3.Add(num4 + (float)num8);
			}
		}
		for (int m = 0; m < list2.Count; m++)
		{
			for (int n = 0; n < list3.Count; n++)
			{
				float x = list2.get_Item(m);
				float y = list3.get_Item(n);
				Vector2 item = new Vector2(x, y);
				list.Add(item);
			}
		}
		AzurCollectionPool<List<float>, float>.Release(list2);
		AzurCollectionPool<List<float>, float>.Release(list3);
		HomeStore store = StoreManager.GetStore<HomeStore>();
		WorldMapBuildType buildType = store.GetBuildData(currInteractBuildGuid).GetBuildType();
		List<int> fieldType = data.fieldType;
		isNxNFarmLandConditionMet = true;
		nxnFarmLandConditionNotMetReason = ENxNFarmLandConditionNotMetReason.None;
		m_followerNxNBuildGuidSet.Clear();
		for (int num9 = 0; num9 < list.Count; num9++)
		{
			Vector2 key = list.get_Item(num9);
			if (!isNxNFarmLandConditionMet)
			{
				break;
			}
			if (!m_farmLandBuildNode2DPos2BuildGuidDic.ContainsKey(key))
			{
				isNxNFarmLandConditionMet = false;
				nxnFarmLandConditionNotMetReason = ENxNFarmLandConditionNotMetReason.NxNFarmlandInvalid;
				break;
			}
			uint num10 = m_farmLandBuildNode2DPos2BuildGuidDic.get_Item(key);
			HomeBuildData buildData = store.GetBuildData(num10);
			if (buildData.GetBuildType() != buildType)
			{
				isNxNFarmLandConditionMet = false;
				nxnFarmLandConditionNotMetReason = ENxNFarmLandConditionNotMetReason.NxNFarmlandInvalid;
				break;
			}
			int id = TDHomeFieldtypeTable.GetDataByBuildId((int)buildData.buildId).id;
			if (!fieldType.Contains(id))
			{
				isNxNFarmLandConditionMet = false;
				nxnFarmLandConditionNotMetReason = ENxNFarmLandConditionNotMetReason.NxNFarmlandInvalid;
				break;
			}
			HomeBuildCropData crop = buildData.crop;
			if (crop != null && (crop.seedId != 0 || crop.homeBuildCropNxNData.mainBuildGuid != 0))
			{
				isNxNFarmLandConditionMet = false;
				nxnFarmLandConditionNotMetReason = ENxNFarmLandConditionNotMetReason.HasPlant;
				break;
			}
			if (num10 != currInteractBuildGuid)
			{
				m_followerNxNBuildGuidSet.Add(num10);
			}
		}
		AzurCollectionPool<List<Vector2>, Vector2>.Release(list);
		SetFarmLandSelectGridState((!isNxNFarmLandConditionMet) ? HomeFarmLandSelectGrid.Status.Forbid : HomeFarmLandSelectGrid.Status.CanPlant);
	}

	public void SetFarmLandSelectGridIsActive(bool isActive)
	{
		m_homeFarmLandSelectGrid.SetIsActive(isActive);
	}

	public void SetFarmLandSelectGridPosAndSize(Vector3 centerPointPos, int width, int height)
	{
		m_homeFarmLandSelectGrid.SetPosAndSize(centerPointPos, width, height);
	}

	public void SetFarmLandSelectGridState(HomeFarmLandSelectGrid.Status status)
	{
		m_homeFarmLandSelectGrid.SetStatus(status);
	}

	public void AddFarmLandNxNInteractInfo(Vector2 buildNode2DPos, uint buildGuid)
	{
		if (!m_farmLandBuildNode2DPos2BuildGuidDic.ContainsKey(buildNode2DPos))
		{
			m_farmLandBuildNode2DPos2BuildGuidDic.set_Item(buildNode2DPos, buildGuid);
		}
	}

	public void RemoveFarmLandNxNInteractInfo(Vector2 buildNode2DPos, uint buildGuid)
	{
		if (!m_farmLandBuildNode2DPos2BuildGuidDic.TryGetValue(buildNode2DPos, out var value) || value == buildGuid)
		{
			m_farmLandBuildNode2DPos2BuildGuidDic.Remove(buildNode2DPos);
		}
	}

	public uint GetFarmlandBuildGuidByBuildNode2DPos(Vector2 buildNode2DPos)
	{
		if (m_farmLandBuildNode2DPos2BuildGuidDic.ContainsKey(buildNode2DPos))
		{
			return m_farmLandBuildNode2DPos2BuildGuidDic.get_Item(buildNode2DPos);
		}
		return 0u;
	}

	public List<uint> GetFollowerBuildGuidList()
	{
		if (m_followerNxNBuildGuidSet.Count > 0)
		{
			return new List<uint>(m_followerNxNBuildGuidSet);
		}
		return null;
	}

	private void InitHomeBuildingCustomInteracts()
	{
		HomeBuildingCustomInteractRegistry.Register(WorldMapBuildType.WmbtHomeOrder, true, new HomeBuildingCustomInteractDef
		{
			key = "exchange",
			btnName = TDWordsTable.GetValue("ui_exchange_bag"),
			btnIcon = "Assets/Arts/UI/Icon/DialogIcon/tex_icon_homebuildinginteract_sell.png",
			priority = 105,
			onClick = OpenHomeOrderBoardPageExchange
		}, new HomeBuildingCustomInteractDef
		{
			key = "order",
			btnName = TDWordsTable.GetValue("ui_exchange_order"),
			btnIcon = "Assets/Arts/UI/Icon/DialogIcon/tex_icon_homebuildinginteract_order.png",
			priority = 104,
			onClick = OpenHomeOrderBoardPageOrder
		});
	}

	private static void OpenHomeOrderBoardPageExchange(uint buildingGuid, HomeBuildData homeBuildData)
	{
		OpenHomeOrderBoardPage(PageHomeExchangeSellAndOrderContent.PageType.Exchange);
	}

	private static void OpenHomeOrderBoardPageOrder(uint buildingGuid, HomeBuildData homeBuildData)
	{
		OpenHomeOrderBoardPage(PageHomeExchangeSellAndOrderContent.PageType.Order);
	}

	private static void OpenHomeOrderBoardPage(PageHomeExchangeSellAndOrderContent.PageType pageType)
	{
		PageHomeExchangeSellAndOrderOption pageHomeExchangeSellAndOrderOption = ClassManager.Get<PageHomeExchangeSellAndOrderOption>();
		pageHomeExchangeSellAndOrderOption.pageType = pageType;
		UIManager.Open(PageHomeExchangeSellAndOrderContent.PageName, pageHomeExchangeSellAndOrderOption);
	}

	private void RemoveAllCustomWorldInteract(GameObject interactGo, List<BaseInteractInfo> interactInfoList)
	{
		interactGo.GetComponent<WorldInteractMonoComponent>()?.RemoveAllInteractByConfigId(5009);
		interactInfoList.RemoveAll((BaseInteractInfo item) => item is CustomInteractInfo);
	}

	private void RefreshHomeBuildingCustomWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		GameObject gameObject = baseHomeBuild.buildNode.gameObject;
		if (!HomeBuildingCustomInteractRegistry.TryGetGroup(homeBuildData.GetBuildType(), out var group) || group.defs == null || group.defs.Count == 0)
		{
			RemoveAllCustomWorldInteract(gameObject, interactInfoList);
			return;
		}
		List<HomeBuildingCustomInteractDef> list = new List<HomeBuildingCustomInteractDef>();
		for (int i = 0; i < group.defs.Count; i++)
		{
			HomeBuildingCustomInteractDef homeBuildingCustomInteractDef = group.defs.get_Item(i);
			if (homeBuildingCustomInteractDef != null && !string.IsNullOrEmpty(homeBuildingCustomInteractDef.key) && (homeBuildingCustomInteractDef.canShow == null || homeBuildingCustomInteractDef.canShow(homeBuildData)))
			{
				list.Add(homeBuildingCustomInteractDef);
			}
		}
		if (list.Count == 0)
		{
			RemoveAllCustomWorldInteract(gameObject, interactInfoList);
			return;
		}
		list.Sort((HomeBuildingCustomInteractDef a, HomeBuildingCustomInteractDef b) => b.priority.CompareTo(a.priority));
		List<CustomInteractInfo> list2 = interactInfoList.OfType<CustomInteractInfo>().ToList();
		bool flag = list2.Count == list.Count;
		if (flag)
		{
			for (int num = 0; num < list.Count; num++)
			{
				string key = list.get_Item(num).key;
				if (Enumerable.Count(list2, (CustomInteractInfo item) => item.customKey == key) == 0)
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			return;
		}
		RemoveAllCustomWorldInteract(gameObject, interactInfoList);
		TDHomeBuildingGroup data = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(homeBuildData.GetBuildGroupId());
		string text = null;
		if (data != null && data.interactIconInterface != null && data.interactIconInterface.Length != 0)
		{
			text = data.interactIconInterface[0];
		}
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			HomeBuildingCustomInteractDef homeBuildingCustomInteractDef2 = list.get_Item(num2);
			string param = $"{buildingGuid}#{homeBuildingCustomInteractDef2.key}";
			WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddMonoInteractByConfigId(gameObject, 5009, (IClass)null, param, false);
			if (worldInteractObject != null)
			{
				interactInfoList.Add(new CustomInteractInfo
				{
					interactConfigId = 5009,
					interactGo = gameObject,
					customKey = homeBuildingCustomInteractDef2.key
				});
				WorldInteractData data2 = worldInteractObject.GetData();
				data2.OverridePriority = homeBuildingCustomInteractDef2.priority;
				data2.OverrideBtnIcon = (string.IsNullOrEmpty(homeBuildingCustomInteractDef2.btnIcon) ? text : homeBuildingCustomInteractDef2.btnIcon);
				if (!string.IsNullOrEmpty(homeBuildingCustomInteractDef2.btnName))
				{
					data2.SetCustomBtnName(homeBuildingCustomInteractDef2.btnName);
				}
			}
		}
	}

	private void OnPageShowed(EUIStatus id, VarList args)
	{
		string item = args.GetString(0);
		if (m_carePages.Contains(item))
		{
			ShowBlockLight = false;
		}
	}

	private void OnPageHide(EUIStatus id, VarList args)
	{
		string item = args.GetString(0);
		if (m_carePages.Contains(item))
		{
			ShowBlockLight = true;
		}
	}

	private void OnHomeBuildPosChange(EHomeStoreEvent id, VarList args)
	{
		if (!AzurWorld.HomeMgr.BlockModule.OnIsEditorState())
		{
			uint num = args.GetUint(0);
			if (num == currInteractBuildGuid)
			{
				RefreshHomeBuildingWorldInteract(num);
			}
		}
	}

	private void RefreshAllHomeBuildingWorldInteractOnEnterHome()
	{
		List<BaseHomeBuild> list = AzurWorld.HomeMgr.BuildModule.OnGetBuildList();
		if (list == null)
		{
			return;
		}
		foreach (BaseHomeBuild item in list)
		{
			if (item.guid == currInteractBuildGuid)
			{
				if (item.buildEntityHandle == null)
				{
					break;
				}
				RefreshHomeBuildingWorldInteract(item.guid);
			}
		}
	}

	private void RemoveAllHomeBuildingWorldInteract()
	{
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		foreach (KeyValuePair<uint, List<BaseInteractInfo>> item in buildGuid2InteractInfoListDic)
		{
			List<BaseInteractInfo> value = item.Value;
			foreach (BaseInteractInfo item2 in value)
			{
				hashSet.Add(item2.interactGo);
			}
			value.Clear();
			foreach (GameObject item3 in hashSet)
			{
				AzurWorld.InteractMgr.RemoveMonoInteractComponent(item3);
			}
			hashSet.Clear();
		}
		buildGuid2InteractInfoListDic.Clear();
	}

	private void RemoveHomeBuildWorldInteract(uint buildGuid)
	{
		if (!buildGuid2InteractInfoListDic.ContainsKey(buildGuid))
		{
			return;
		}
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		List<BaseInteractInfo> list = buildGuid2InteractInfoListDic.get_Item(buildGuid);
		foreach (BaseInteractInfo item in list)
		{
			hashSet.Add(item.interactGo);
		}
		list.Clear();
		buildGuid2InteractInfoListDic.TryRemove(buildGuid);
		foreach (GameObject item2 in hashSet)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractComponent(item2);
		}
		hashSet.Clear();
	}

	private void OnBaseHomeBuildCreated(EHomeEvents eHomeEvents, VarList varList)
	{
		uint guid = (varList.GetObject(0) as BaseHomeBuild).guid;
		if (guid == currInteractBuildGuid)
		{
			RefreshHomeBuildingWorldInteract(guid);
		}
	}

	private void OnBeforeBaseHomeBuildRemoved(EHomeEvents eHomeEvents, VarList varList)
	{
	}

	private void OnCurInteractHomeBuildingChange(EHomeEvents eHomeEvents, VarList varList)
	{
		if (AzurWorld.HomeMgr.BlockModule.currEditBuild == null)
		{
			_ = m_lastInteractBuildGuid;
			uint buildingGuid = currInteractBuildGuid;
			RefreshHomeBuildingWorldInteract(buildingGuid);
			if (!IsCurInteractShowPetBuilding())
			{
				AzurWorld.HomeMgr.Dispatch(EHomeEvents.HomeShowPet, VarList.Get() < 0u);
			}
		}
	}

	private void OnEditBuildChange(EHomeEvents eHomeEvents, VarList varList)
	{
		if (AzurWorld.HomeMgr.BlockModule.OnIsEditorState() && buildGuid2InteractInfoListDic.Count > 0)
		{
			RemoveAllHomeBuildingWorldInteract();
		}
	}

	private bool IsCurInteractShowPetBuilding()
	{
		if (currInteractIsPet || currInteractBuildGuid == 0)
		{
			return false;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(currInteractBuildGuid);
		if (buildData == null || buildData.GetBuildType() != WorldMapBuildType.WmbtPetShow)
		{
			return false;
		}
		BaseHomeBuild homeBuild = AzurWorld.HomeMgr.GetHomeBuild(currInteractBuildGuid);
		if (homeBuild != null)
		{
			return !homeBuild.isEditing;
		}
		return true;
	}

	private void OnEditBuildChangeRefreshShowPet(EHomeEvents eHomeEvents, VarList varList)
	{
		if (IsCurInteractShowPetBuilding())
		{
			AzurWorld.HomeMgr.Dispatch(EHomeEvents.HomeShowPet, VarList.Get() < currInteractBuildGuid);
		}
		else
		{
			AzurWorld.HomeMgr.Dispatch(EHomeEvents.HomeShowPet, VarList.Get() < 0u);
		}
	}

	private void RefreshHomeBuildingWorldInteractByDataChangedGuidList(List<uint> dataChangedHomeBuildGuidList)
	{
		if (dataChangedHomeBuildGuidList == null || currInteractBuildGuid == 0)
		{
			return;
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData buildData = store.GetBuildData(currInteractBuildGuid);
		for (int i = 0; i < dataChangedHomeBuildGuidList.Count; i++)
		{
			uint num = dataChangedHomeBuildGuidList.get_Item(i);
			HomeBuildData buildData2 = store.GetBuildData(num);
			if (buildData2 == null || buildData.GetBuildType() != buildData2.GetBuildType())
			{
				continue;
			}
			if (buildData2.IsFieldBuild())
			{
				uint cropBuildMainGuid = buildData2.GetCropBuildMainGuid();
				uint cropBuildMainGuid2 = buildData.GetCropBuildMainGuid();
				if (cropBuildMainGuid != cropBuildMainGuid2)
				{
					continue;
				}
			}
			else if (num != currInteractBuildGuid)
			{
				continue;
			}
			RefreshHomeBuildingWorldInteract(num);
			break;
		}
	}

	private void RefreshHomeBuildingWorldInteract(uint buildingGuid)
	{
		foreach (uint item in buildGuid2InteractInfoListDic.Keys.ToList())
		{
			if (item != buildingGuid)
			{
				RemoveHomeBuildWorldInteract(item);
			}
		}
		if (buildingGuid == 0)
		{
			return;
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData buildData = store.GetBuildData(buildingGuid);
		BaseHomeBuild homeBuild = AzurWorld.HomeMgr.GetHomeBuild(buildingGuid);
		if (buildData != null && homeBuild != null)
		{
			uint? num = buildData.crop?.homeBuildCropNxNData?.mainBuildGuid;
			if (num > 0)
			{
				buildingGuid = num.Value;
			}
			buildData = store.GetBuildData(buildingGuid);
			homeBuild = AzurWorld.HomeMgr.GetHomeBuild(buildingGuid);
			if (!buildGuid2InteractInfoListDic.ContainsKey(buildingGuid))
			{
				buildGuid2InteractInfoListDic.set_Item(buildingGuid, new List<BaseInteractInfo>());
			}
			List<BaseInteractInfo> interactInfoList = buildGuid2InteractInfoListDic.get_Item(buildingGuid);
			HomeBuildingWorldInteractParams homeBuildingWorldInteractParams = new HomeBuildingWorldInteractParams
			{
				BuildingGuid = (int)buildingGuid,
				HomeBuildData = buildData,
				baseHomeBuild = homeBuild,
				interactInfoList = interactInfoList
			};
			HomeUtil.LogInfo("[家园建筑交互] " + buildData.GetBuildConfig().name.value + "刷新交互");
			RefreshHomeBuildingReceiveProductsWorldInteract(homeBuildingWorldInteractParams);
			RefreshHomeBuildingOpenMainWindowWorldInteract(homeBuildingWorldInteractParams);
			RefreshHomeBuildingCustomWorldInteract(homeBuildingWorldInteractParams);
			RefreshHomeBuildingMoveWorldInteract(homeBuildingWorldInteractParams);
			RefreshHomeBuildingUpgradeWorldInteract(homeBuildingWorldInteractParams);
			RefreshNewHomeBuildingUpgradeWorldInteract(homeBuildingWorldInteractParams);
			RefreshHomeBuildingCropWorldInteract(homeBuildingWorldInteractParams);
			RefreshHomeBuildingWaterWorldInteract(homeBuildingWorldInteractParams);
			RefreshHomeBuildingHarvestWorldInteract(homeBuildingWorldInteractParams);
			RefreshHomeBuildingVisitDormRoleWorldInteract(homeBuildingWorldInteractParams);
			RefreshHomeFruitTreeRelocateWorldInteract(homeBuildingWorldInteractParams);
			RefreshHomeShowPetWorldInteract(homeBuildingWorldInteractParams);
		}
	}

	private void RefreshHomeBuildingReceiveProductsWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		if (!homeBuildData.CanReward())
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5000);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5000);
		}
		else if (Enumerable.Count(interactInfoList, (BaseInteractInfo item) => item.interactConfigId == 5000) <= 0)
		{
			interactInfoList.Add(new BaseInteractInfo
			{
				interactConfigId = 5000,
				interactGo = baseHomeBuild.buildNode.gameObject
			});
			WorldInteractData data = AzurWorld.InteractMgr.AddMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5000, (IClass)null, buildingGuid.ToString(), false).GetData();
			TDHomeBuildingGroup data2 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(homeBuildData.GetBuildGroupId());
			if (data2 != null && data2.interactIconQuickClaim != null && data2.interactIconQuickClaim.Length != 0)
			{
				data.OverrideBtnIcon = data2.interactIconQuickClaim[0];
			}
			data.SetCustomBtnName(TDWordsTable.GetValue("ui_home_building_quickclaim"));
		}
	}

	private void RefreshHomeBuildingOpenMainWindowWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		if (HomeBuildingCustomInteractRegistry.ReplaceOpenMainWindow(homeBuildData.GetBuildType()) || !HomeConst.BuildingType2PageName.ContainsKey((int)homeBuildData.GetBuildType()))
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5001);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5001);
		}
		else
		{
			if (Enumerable.Count(interactInfoList, (BaseInteractInfo item) => item.interactConfigId == 5001) > 0)
			{
				return;
			}
			interactInfoList.Add(new BaseInteractInfo
			{
				interactConfigId = 5001,
				interactGo = baseHomeBuild.buildNode.gameObject
			});
			WorldInteractData data = AzurWorld.InteractMgr.AddMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5001, (IClass)null, buildingGuid.ToString(), false).GetData();
			TDHomeBuildingGroup data2 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(homeBuildData.GetBuildGroupId());
			if (data2 != null && data2.interactIconInterface != null && data2.interactIconInterface.Length != 0)
			{
				data.OverrideBtnIcon = data2.interactIconInterface[0];
			}
			if (data2 != null)
			{
				if (homeBuildData.GetBuildType() == WorldMapBuildType.WmbtDorm)
				{
					string homeDormName = homeBuildData.GetHomeDormName();
					string customBtnName = (string.IsNullOrEmpty(homeDormName) ? data2.name.value : homeDormName);
					data.SetCustomBtnName(customBtnName);
				}
				else
				{
					data.SetCustomBtnName(data2.name.value);
				}
			}
		}
	}

	private void RefreshHomeBuildingMoveWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		if (homeBuildData.IsFieldBuild())
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5002);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5002);
		}
		else if (Enumerable.Count(interactInfoList, (BaseInteractInfo item) => item.interactConfigId == 5002) <= 0)
		{
			interactInfoList.Add(new BaseInteractInfo
			{
				interactConfigId = 5002,
				interactGo = baseHomeBuild.buildNode.gameObject
			});
			WorldInteractData data = AzurWorld.InteractMgr.AddMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5002, (IClass)null, buildingGuid.ToString(), false).GetData();
			data.press = true;
			data.OverrideBtnIcon = "UI/Atlas/HomeBuildingInteract/tex_time_icon_yidong.png";
			data.SetCustomBtnName(TDWordsTable.GetValue("ui_interactiveManager_02"));
		}
	}

	private void RefreshHomeShowPetWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		if (TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)homeBuildData.buildId) == null)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5010);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5010);
			AzurWorld.HomeMgr.Dispatch(EHomeEvents.HomeShowPet, VarList.Get() < 0u);
		}
		else if (homeBuildData.GetBuildType() == WorldMapBuildType.WmbtPetShow)
		{
			if (Enumerable.Count(interactInfoList, (BaseInteractInfo item) => item.interactConfigId == 5010) > 0)
			{
				AzurWorld.HomeMgr.Dispatch(EHomeEvents.HomeShowPet, VarList.Get() < buildingGuid);
				return;
			}
			interactInfoList.Add(new BaseInteractInfo
			{
				interactConfigId = 5010,
				interactGo = baseHomeBuild.buildNode.gameObject
			});
			WorldInteractData data = AzurWorld.InteractMgr.AddMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5010, (IClass)null, buildingGuid.ToString(), false).GetData();
			data.OverrideBtnIcon = "UI/Atlas/HomeBuildingInteract/tex_icon_homebuildinginteract_zhanshitai.png";
			data.SetCustomBtnName((homeBuildData.showPetGuid != 0) ? TDWordsTable.GetValue("change_show_pet_key") : TDWordsTable.GetValue("add_show_pet_key"));
			AzurWorld.HomeMgr.Dispatch(EHomeEvents.HomeShowPet, VarList.Get() < buildingGuid);
		}
	}

	private void RefreshNewHomeBuildingUpgradeWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		if (TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)homeBuildData.buildId) == null)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5008);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5008);
		}
		else
		{
			if (!TDHomeTotemTable.GetTotemCfg(homeBuildData.buildId, 1, out var _))
			{
				return;
			}
			if (Enumerable.Count(interactInfoList, (BaseInteractInfo item) => item.interactConfigId == 5008) > 0)
			{
				AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5008);
				interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5008);
			}
			interactInfoList.Add(new BaseInteractInfo
			{
				interactConfigId = 5008,
				interactGo = baseHomeBuild.buildNode.gameObject
			});
			WorldInteractData data = AzurWorld.InteractMgr.AddMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5008, (IClass)null, buildingGuid.ToString(), false).GetData();
			int buildLevel = (int)homeBuildData.buildLevel;
			buildLevel = ((buildLevel <= 0) ? 1 : buildLevel);
			bool flag = !TDHomeTotemTable.GetTotemCfg(homeBuildData.buildId, buildLevel + 1, out var _);
			string text = (flag ? "tex_homebuilding_icon_homeupgrade_max" : "tex_homebuilding_icon_homeupgrade");
			data.OverrideBtnIcon = "UI/Atlas/Interact/" + text + ".png";
			data.SetCustomBtnName(flag ? TDWordsTable.GetValue("home_building_level_max_totem") : TDWordsTable.GetValue("ui_home_manage_8"));
		}
	}

	private void RefreshHomeBuildingUpgradeWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)homeBuildData.buildId);
		if (data == null || data.nextLevel == 0)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5003);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5003);
			return;
		}
		bool showReddot = true;
		foreach (List<int> materialInfo in data.GetMaterialInfoList())
		{
			if (materialInfo.Count != 3)
			{
				MJLog.LogError("RefreshHomeBuildingUpgradeWorldInteract home_building.xlsx material配置有误");
				showReddot = false;
				break;
			}
			int t = materialInfo.get_Item(0);
			int t2 = materialInfo.get_Item(1);
			int num = materialInfo.get_Item(2);
			if (LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", t, t2) < num)
			{
				showReddot = false;
				break;
			}
		}
		if (!WorldAdapter.CheckConditionIsComplete(data.upgradeCondition, isGroup: true))
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5003);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5003);
		}
		else if (Enumerable.Count(interactInfoList, (BaseInteractInfo item) => item.interactConfigId == 5003) <= 0)
		{
			interactInfoList.Add(new BaseInteractInfo
			{
				interactConfigId = 5003,
				interactGo = baseHomeBuild.buildNode.gameObject
			});
			WorldInteractData data2 = AzurWorld.InteractMgr.AddMonoInteractByConfigId(baseHomeBuild.buildNode.gameObject, 5003, (IClass)null, buildingGuid.ToString(), false).GetData();
			data2.showReddot = showReddot;
			data2.OverrideBtnIcon = "UI/Atlas/HomeBuildingInteract/tex_homebuilding_icon_homeupgrade.png";
			data2.SetCustomBtnName(TDWordsTable.GetValue("ui_home_manage_8"));
		}
	}

	private void RefreshHomeBuildingCropWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		if (!(baseHomeBuild is HomeCropBuild homeCropBuild))
		{
			return;
		}
		HomeBuildCropData crop = homeBuildData.crop;
		if (crop == null)
		{
			MJLog.LogError("[家园种植] buildingGuid:{0} 田地建筑播种交互添加失败。 原因: homeBuildCropData is null", buildingGuid);
		}
		else if (crop.GetStateInt() != 0)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject, 5004);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5004);
		}
		else if (Enumerable.Count(interactInfoList, (BaseInteractInfo item) => item.interactConfigId == 5004) <= 0)
		{
			interactInfoList.Add(new BaseInteractInfo
			{
				interactConfigId = 5004,
				interactGo = homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject
			});
			WorldInteractData data = AzurWorld.InteractMgr.AddMonoInteractByConfigId(homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject, 5004, (IClass)null, buildingGuid.ToString(), false).GetData();
			TDHomeBuildingGroup data2 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(homeBuildData.GetBuildGroupId());
			if (data2 != null && data2.interactIconInterface != null && data2.interactIconInterface.Length != 0)
			{
				data.OverrideBtnIcon = data2.interactIconInterface[0];
			}
			data.SetCustomBtnName(TDWordsTable.GetValue("ui_interactiveManager_06"));
		}
	}

	private void RefreshHomeBuildingWaterWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		if (!(baseHomeBuild is HomeCropBuild homeCropBuild))
		{
			return;
		}
		HomeBuildCropData crop = homeBuildData.crop;
		if (crop == null)
		{
			MJLog.LogError("RefreshHomeBuildingWaterWorldInteract buildingGuid:{0}, homeBuildCropData is null", buildingGuid);
		}
		else if (crop.GetState() != HomeCropState.SEED && (crop.homeBuildCropTreeData == null || !crop.homeBuildCropTreeData.IsNeedWater()))
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject, 5005);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5005);
		}
		else if (Enumerable.Count(interactInfoList, (BaseInteractInfo item) => item.interactConfigId == 5005) <= 0)
		{
			interactInfoList.Add(new BaseInteractInfo
			{
				interactConfigId = 5005,
				interactGo = homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject
			});
			WorldInteractData data = AzurWorld.InteractMgr.AddMonoInteractByConfigId(homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject, 5005, (IClass)null, buildingGuid.ToString(), false).GetData();
			TDHomeBuildingGroup data2 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(homeBuildData.GetBuildGroupId());
			if (data2 != null && data2.interactIconInterface != null && data2.interactIconInterface.Length != 0)
			{
				data.OverrideBtnIcon = data2.interactIconInterface[0];
			}
			data.SetCustomBtnName(TDWordsTable.GetValue("ui_interactiveManager_04"));
		}
	}

	private void RefreshHomeBuildingHarvestWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		if (!(baseHomeBuild is HomeCropBuild homeCropBuild))
		{
			return;
		}
		HomeBuildCropData crop = homeBuildData.crop;
		if (crop == null)
		{
			MJLog.LogError("RefreshHomeBuildingWaterWorldInteract buildingGuid:{0}, homeBuildCropData is null", buildingGuid);
		}
		else if (crop.GetStateInt() != 4)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject, 5006);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5006);
		}
		else if (Enumerable.Count(interactInfoList, (BaseInteractInfo item) => item.interactConfigId == 5006) <= 0)
		{
			interactInfoList.Add(new BaseInteractInfo
			{
				interactConfigId = 5006,
				interactGo = homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject
			});
			WorldInteractData data = AzurWorld.InteractMgr.AddMonoInteractByConfigId(homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject, 5006, (IClass)null, buildingGuid.ToString(), false).GetData();
			TDHomeBuildingGroup data2 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(homeBuildData.GetBuildGroupId());
			if (data2 != null && data2.interactIconInterface != null && data2.interactIconInterface.Length != 0)
			{
				data.OverrideBtnIcon = data2.interactIconInterface[0];
			}
			data.SetCustomBtnName(TDWordsTable.GetValue("ui_interactiveManager_03"));
		}
	}

	private void RemoveAllVisitDormWorldInteract(GameObject interactGo, List<BaseInteractInfo> interactInfoList)
	{
		interactGo.GetComponent<WorldInteractMonoComponent>()?.RemoveAllInteractByConfigId(117);
		interactInfoList.RemoveAll((BaseInteractInfo item) => item is VisitDormInteractInfo);
	}

	private void RefreshHomeBuildingVisitDormRoleWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		GameObject gameObject = baseHomeBuild.buildNode.gameObject;
		if (homeBuildData.GetBuildType() != WorldMapBuildType.WmbtDorm)
		{
			RemoveAllVisitDormWorldInteract(gameObject, interactInfoList);
			return;
		}
		List<ulong> homeDormHeroGuidList = homeBuildData.GetHomeDormHeroGuidList();
		List<VisitDormInteractInfo> list = interactInfoList.OfType<VisitDormInteractInfo>().ToList();
		bool flag = true;
		for (int i = 0; i < homeDormHeroGuidList.Count; i++)
		{
			ulong heroGuid = homeDormHeroGuidList.get_Item(i);
			if (Enumerable.Count(list, (VisitDormInteractInfo item) => item.heroGuid == heroGuid) <= 0)
			{
				flag = false;
				break;
			}
		}
		if (flag && list.Count == homeDormHeroGuidList.Count)
		{
			return;
		}
		RemoveAllVisitDormWorldInteract(gameObject, interactInfoList);
		foreach (ulong item in homeDormHeroGuidList)
		{
			interactInfoList.Add(new VisitDormInteractInfo
			{
				interactConfigId = 117,
				interactGo = gameObject,
				heroGuid = item
			});
			string param = $"{buildingGuid}#{item}";
			WorldInteractData data = AzurWorld.InteractMgr.AddMonoInteractByConfigId(gameObject, 117, (IClass)null, param, false).GetData();
			LangString name = TDBaseTable<TDHeroTable, TDHero, int>.GetData(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(item).configId).name;
			TDWords data2 = TDWordsTable.GetData("ui_home_dorm_visit");
			if (data2 != null)
			{
				data.SetLangString(data2.words, name);
			}
		}
	}

	private void RefreshHomeFruitTreeRelocateWorldInteract(HomeBuildingWorldInteractParams homeBuildingWorldInteractParams)
	{
		uint buildingGuid = (uint)homeBuildingWorldInteractParams.BuildingGuid;
		HomeBuildData homeBuildData = homeBuildingWorldInteractParams.HomeBuildData;
		BaseHomeBuild baseHomeBuild = homeBuildingWorldInteractParams.baseHomeBuild;
		List<BaseInteractInfo> interactInfoList = homeBuildingWorldInteractParams.interactInfoList;
		if (!(baseHomeBuild is HomeCropBuild homeCropBuild))
		{
			return;
		}
		if (homeBuildData.crop == null || homeBuildData.crop.seedId == 0)
		{
			if (homeBuildData.crop == null)
			{
				MJLog.LogError("[家园建筑交互] 果树移植交互 crop == null", ELogModule.Home);
			}
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject, 5007);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5007);
		}
		else if (TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)homeBuildData.crop.seedId).cropType != 3)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject, 5007);
			interactInfoList.RemoveAll((BaseInteractInfo item) => item.interactConfigId == 5007);
		}
		else if (Enumerable.Count(interactInfoList, (BaseInteractInfo item) => item.interactConfigId == 5007) <= 0)
		{
			interactInfoList.Add(new BaseInteractInfo
			{
				interactConfigId = 5007,
				interactGo = homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject
			});
			WorldInteractData data = AzurWorld.InteractMgr.AddMonoInteractByConfigId(homeCropBuild.GetBaseHomeCrop().GetCropRoot().gameObject, 5007, (IClass)null, buildingGuid.ToString(), false).GetData();
			TDHomeBuildingGroup data2 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(homeBuildData.GetBuildGroupId());
			if (data2 != null && data2.interactIconInterface != null && data2.interactIconInterface.Length != 0)
			{
				data.OverrideBtnIcon = data2.interactIconInterface[0];
			}
			data.press = true;
			data.SetCustomBtnName(TDWordsTable.GetValue("ui_interactiveManager_08"));
		}
	}
}
