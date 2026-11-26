using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Protocal.ErrCode;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeManager : BasePlay<EHomeEvents>
{
	private List<BaseHomeModule> m_BaseModuleList;

	private Transform _root;

	private Transform _buildNode;

	private Transform _poolNode;

	private Transform _dynaNode;

	public bool isInHome { get; private set; }

	public uint focusBlock { get; set; }

	public bool isLockEffect { get; private set; }

	public bool IsOpenFieldAdsorb { get; set; }

	public bool IsShowEffect { get; private set; }

	public HomeModule_Config ConfigModule { get; private set; }

	public HomeModule_BRG BRGModule { get; private set; }

	public HomeModule_Block BlockModule { get; private set; }

	public HomeModule_RestBlock RestBlockModule { get; private set; }

	public HomeModule_Pet PetModule { get; private set; }

	public HomeModule_Scene SceneModule { get; private set; }

	public HomeModule_Dorm DormModule { get; private set; }

	public HomeModule_Interact InteractModule { get; private set; }

	public HomeModule_Caress CaressModule { get; private set; }

	public HomeModule_Hud HudModule { get; private set; }

	public HomeModule_GroupAOI GroupAOIModule { get; private set; }

	public HomeModule_HiZ HiZModule { get; private set; }

	public HomeModule_Wish WishModule { get; private set; }

	public HomeModule_BuildingNPC BuildingNPCModule { get; private set; }

	public HomeModule_Build BuildModule { get; private set; }

	public HomeModule_ShowPet ShowPetModule { get; private set; }

	public HomeModule_RanchDrop RanchDropModule { get; private set; }

	public HomeModule_Pool PoolModule { get; private set; }

	public HomeModule_Performance PerformanceModule { get; private set; }

	public HomeModule_Crop CropModule { get; private set; }

	public HomeMainMode curHomeMainMode => InteractModule.GetCurrentHomeMainMode();

	public Transform root => OnGetRootNode();

	public Transform BuildNode => OnGetBuildNode();

	public Transform PoolNode => OnGetPoolNode();

	public Transform DynaNode => OnGetDynaNode();

	public void SetFocusBlock(uint v)
	{
		focusBlock = v;
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		OnCreateModule();
		RegisterEvents();
		RegisterDebugGM();
	}

	private void OnCreateModule()
	{
		ConfigModule = new HomeModule_Config();
		SceneModule = new HomeModule_Scene();
		BRGModule = new HomeModule_BRG();
		BlockModule = new HomeModule_Block();
		RestBlockModule = new HomeModule_RestBlock();
		GroupAOIModule = new HomeModule_GroupAOI();
		HiZModule = new HomeModule_HiZ();
		InteractModule = new HomeModule_Interact();
		BuildModule = new HomeModule_Build();
		PetModule = new HomeModule_Pet();
		DormModule = new HomeModule_Dorm();
		CaressModule = new HomeModule_Caress();
		HudModule = new HomeModule_Hud();
		WishModule = new HomeModule_Wish();
		BuildingNPCModule = new HomeModule_BuildingNPC();
		ShowPetModule = new HomeModule_ShowPet();
		RanchDropModule = new HomeModule_RanchDrop();
		PoolModule = new HomeModule_Pool();
		PerformanceModule = new HomeModule_Performance();
		CropModule = new HomeModule_Crop();
		m_BaseModuleList = new List<BaseHomeModule>
		{
			ConfigModule, SceneModule, BRGModule, BlockModule, RestBlockModule, GroupAOIModule, InteractModule, BuildModule, PetModule, DormModule,
			CaressModule, HudModule, WishModule, BuildingNPCModule, RanchDropModule, ShowPetModule, PoolModule, PerformanceModule, CropModule, HiZModule
		};
		foreach (BaseHomeModule baseModule in m_BaseModuleList)
		{
			baseModule.Initialize();
		}
	}

	public void EnterHome()
	{
		if (isInHome)
		{
			return;
		}
		isInHome = true;
		foreach (BaseHomeModule baseModule in m_BaseModuleList)
		{
			baseModule.EnterHomeScene();
		}
		GetHomeStore().ParticleStoreModule.OnEnterHomeScene();
	}

	public int InitHome()
	{
		if (isInHome)
		{
			return 0;
		}
		IsShowEffect = true;
		foreach (BaseHomeModule baseModule in m_BaseModuleList)
		{
			baseModule.InitHomePreScene();
		}
		int num = 0;
		foreach (BaseHomeModule baseModule2 in m_BaseModuleList)
		{
			baseModule2.InitHomeScene();
			num += baseModule2.GetInitSceneResourceNumber();
		}
		return num;
	}

	public int GetLoadCount()
	{
		int num = 0;
		for (int i = 0; i < m_BaseModuleList.Count; i++)
		{
			num += m_BaseModuleList.get_Item(i).GetLoadSceneResourceNumber();
		}
		return num;
	}

	public void ExitHome()
	{
		if (isInHome)
		{
			InputManager.ExitBuildEditorFixedGamepadKey();
			isInHome = false;
			for (int num = m_BaseModuleList.Count - 1; num >= 0; num--)
			{
				m_BaseModuleList.get_Item(num).ExitHomeScene();
			}
			OnDisposeRootNode();
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		HomeStore homeStore = GetHomeStore();
		homeStore.ParticleStoreModule.OnInit();
		homeStore.ExchangeModule.OnInit();
		homeStore.OrderModule.OnInit();
		homeStore.cropModule.OnInit();
	}

	protected override void OnDispose()
	{
		foreach (BaseHomeModule baseModule in m_BaseModuleList)
		{
			baseModule.Dispose();
		}
		base.OnDispose();
		IsOpenFieldAdsorb = true;
		OnDisposeRootNode();
	}

	public void DisposeAllData()
	{
		OnDispose();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (isInHome)
		{
			for (int i = 0; i < m_BaseModuleList.Count; i++)
			{
				m_BaseModuleList.get_Item(i).Update(deltaTime);
			}
		}
	}

	public void RegisterEvents()
	{
		ListenNetMsg(CSProtoIDType.CSProtoHomeBuildsCheck, OnHomeBuildsCheck);
	}

	public void UnregisterEvents()
	{
		CancelNetMsg(CSProtoIDType.CSProtoHomeBuildsCheck, OnHomeBuildsCheck);
	}

	private Transform OnGetRootNode()
	{
		if (_root == null)
		{
			_root = new GameObject("[Home Root]").transform;
			_root.Reset();
		}
		return _root;
	}

	private Transform OnGetBuildNode()
	{
		if (_buildNode == null)
		{
			_buildNode = new GameObject("[BuildNode]").transform;
			_buildNode.SetParent(root);
			_buildNode.Reset();
		}
		return _buildNode;
	}

	private Transform OnGetPoolNode()
	{
		if (_poolNode == null)
		{
			_poolNode = new GameObject("[PoolNode]").transform;
			_poolNode.gameObject.SetActive(value: false);
			_poolNode.SetParent(root);
			_poolNode.Reset();
		}
		return _poolNode;
	}

	private Transform OnGetDynaNode()
	{
		if (_dynaNode == null)
		{
			_dynaNode = new GameObject("[DynaNode]").transform;
			_dynaNode.SetParent(root);
			_dynaNode.Reset();
		}
		return _dynaNode;
	}

	private void OnDisposeRootNode()
	{
		if (_buildNode != null)
		{
			Object.Destroy(_buildNode.gameObject);
		}
		if (_dynaNode != null)
		{
			Object.Destroy(_dynaNode.gameObject);
		}
		if (_poolNode != null)
		{
			Object.Destroy(_poolNode.gameObject);
		}
		if (_root != null)
		{
			Object.Destroy(_root.gameObject);
		}
	}

	public void LockAllEffect(bool isLock)
	{
		isLockEffect = isLock;
	}

	public void SetAllPetHide(bool isHide, string key)
	{
		PetModule.SetAllPetHide(isHide, key);
	}

	public bool CheckHeroIsStrollingInHome(ulong heroGuid)
	{
		return DormModule.CheckHeroIsStrollingInHome(heroGuid);
	}

	public int OnGetMaxNumFieldNum()
	{
		int num = 0;
		EHomeBuildGroupType eHomeBuildGroupType = EHomeBuildGroupType.DRY_FARMLAND;
		int num2 = 0;
		foreach (KeyValuePair<int, TDHomeBuildingNum> item in TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance())
		{
			_ = item.Key;
			TDHomeBuildingNum value = item.Value;
			if (value.groupId == (int)eHomeBuildGroupType)
			{
				num2++;
				if (AzurWorld.ConditionMgr.CheckCond(value.unlockCondition))
				{
					num += value.addNum;
				}
			}
		}
		if (num <= 0 && num2 == 0)
		{
			MJLog.LogError("最大旱田数量获取失败， Count = {0}", TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().count);
		}
		return num;
	}

	public int GetMaxBuildNumById(int buildId)
	{
		return HomeUtil.GetBuildingCount(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildId).groupId);
	}

	public void LookAtBuild(uint guid, out float dis, out Transform focusTrans, out Transform centerTrans, out Transform mainUIFocusTrans)
	{
		BlockModule.LookAtBuild(guid, out dis, out focusTrans, out centerTrans, out mainUIFocusTrans);
	}

	public void LookAtBuilding(uint guid, out float dis, out Transform focusTrans, out Transform centerTrans, out Transform mainUIFocusTrans)
	{
		BlockModule.LookAtBuilding(guid, out dis, out focusTrans, out centerTrans, out mainUIFocusTrans);
	}

	public void ExitLookAtBuilding()
	{
		BlockModule.ExitLookAtBuilding();
	}

	public void LookAtBlock(uint blockId, out float dis, out Transform focusTrans)
	{
		BlockModule.LookAtBlock(blockId, out dis, out focusTrans);
	}

	public void ReqLocateBuilding(uint guid, uint buildId, uint blockId, uint anchor, uint direction, OnNetMsgCallback callback, uint buildLevel = 0u)
	{
		InteractModule.ReqLocateBuilding(guid, buildId, blockId, anchor, direction, callback, buildLevel);
	}

	public void ReqUnLocateBuilding(uint guid, OnNetMsgCallback callback)
	{
		InteractModule.ReqUnLocateBuilding(guid, callback);
	}

	public void DoHomeWorkEvent(int playerHomeSkillEffectKeyFrameValue)
	{
		InteractModule.DoHomeWorkEvent(playerHomeSkillEffectKeyFrameValue);
	}

	public void TryInvokePlow()
	{
		InteractModule?.TryInvokePlow();
	}

	public void InvokePlow()
	{
		InteractModule?.InvokePlow();
	}

	public void TryInvokeRetireFarmland()
	{
		InteractModule?.TryInvokeRetireFarmland();
	}

	public void InvokeRetireFarmland()
	{
		InteractModule?.InvokeRetireFarmland();
	}

	public void FastPlowForGm()
	{
		InteractModule?.FastPlowForGm();
	}

	public void FastPlantForGm(uint seedId = 310032u)
	{
		InteractModule?.FastPlantForGm(seedId);
	}

	public void SetRootActive(bool isShow)
	{
		if (isInHome)
		{
			BuildModule.OnSetAllBuildVisible(isShow);
			PetModule.OnSetAllPetVisible(isShow);
			BuildingNPCModule.SetVisible(isShow, EEntityHideSource.HomeScene);
		}
	}

	public uint GetCurrentInteractBlockId()
	{
		return InteractModule.GetCurrentInteractBlockId();
	}

	public uint GetCurrentInteractGridId()
	{
		return InteractModule.GetCurrentInteractGridId();
	}

	public uint GetCurrentInteractBuildGuid()
	{
		return InteractModule.GetCurrentInteractBuildGuid();
	}

	public bool IsCurrentInteractPet()
	{
		return InteractModule.IsCurrentInteractPet();
	}

	public void OnHomeBuildsCheck(int errorCode, object rspObject)
	{
		CSHomeBuildsCheck cSHomeBuildsCheck = rspObject as CSHomeBuildsCheck;
		if (errorCode == 0 && cSHomeBuildsCheck != null && cSHomeBuildsCheck.errCode != 0)
		{
			ErrCodeType errCode = (ErrCodeType)cSHomeBuildsCheck.errCode;
			NetManager.ShowErrorCodeTip(CSProtoIDType.CSProtoHomeBuildsCheck, errCode);
		}
	}

	public void GetInteractBlockIdAndGridIdWithPlayerByOffset(out uint blockId, out uint gridId, float offset = 0f, bool needUnLock = true)
	{
		BlockModule.GetInteractBlockIdAndGridIdWithPlayerByOffset(out blockId, out gridId, offset, needUnLock);
	}

	public BaseHomeBlock GetHomeBlock(uint id)
	{
		return BlockModule.GetHomeBlock(id);
	}

	public BaseHomeBuild GetHomeBuild(uint guid)
	{
		return BuildModule.GetHomeBuild(guid);
	}

	public List<BaseHomeBuild> GetHomeBuildsByType(WorldMapBuildType buildType)
	{
		return BuildModule.GetHomeBuildsByType(buildType);
	}

	public BaseHomeBuild GetMaxLevelHomeBuildByGroup(int group)
	{
		return BuildModule.GetMaxLevelHomeBuildByGroup(group);
	}

	public HomeRestBlock GetRestBlock()
	{
		return BlockModule.GetRestBlock();
	}

	public HomeStore GetHomeStore()
	{
		return StoreManager.GetStore<HomeStore>();
	}

	public PetStore GetPetStore()
	{
		return StoreManager.GetStore<PetStore>();
	}

	public WildBuffBuildStore GetWildBuffBuildStore()
	{
		return StoreManager.GetStore<WildBuffBuildStore>();
	}

	public int GetCurWorkingNumOfCollectionBuilding()
	{
		return StoreManager.GetStore<HomeStore>().WorldCollectModule.OnGetWorkingCollectBuildCount();
	}

	public void SetHomeNpcAndKiboVisiable(bool visiable)
	{
		AzurWorld.Instance.SetNodeVisible("[Node-Player]", visiable, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visiable, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		AzurWorld.HomeMgr.PetModule.OnSetAllPetVisible(visiable, EEntityHideSource.PlayableBusinessLogic);
	}

	public int OnGetHomeLevel()
	{
		return SceneModule.OnGetHomeLevel();
	}

	public void OnSetHomeLevel(int homeLv)
	{
		SceneModule.OnSetHomeLevel(homeLv);
	}

	public bool CheckBuildingUnlock(int buildingType)
	{
		if (!HomeConst.BuildingType2SystemId.ContainsKey(buildingType))
		{
			return true;
		}
		int systemId = HomeConst.BuildingType2SystemId.get_Item(buildingType);
		return AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(systemId);
	}

	public bool OnCheckCanOpenBuildView(int buildType, bool showTips = false)
	{
		if (buildType == 18)
		{
			bool flag = BuildingNPCModule.OnIsReadyHomeOrderNpc();
			if (!flag & showTips)
			{
				WorldAdapter.ShowFlyMsg("notic_home_order_move", isWordsKey: true);
			}
			return flag;
		}
		return true;
	}

	public bool IsHomeLevelChanged()
	{
		return StoreManager.GetStore<HomeStore>().LevelModule.IsLevelChanged;
	}

	public void OnSetPlayerIgnoreMoveSlide(bool ignoreMoveSlide)
	{
		(EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.data.animator.SetBool(AnimParamHash.IgnoreMoveSlide, ignoreMoveSlide);
	}

	public void OnEnterBuildEditorModel()
	{
		CameraManager.GetTactics().SetCameraDis(8f);
		CameraManager.GetTactics().SetFreezePinch(s: true);
		InputManager.EnterBuildEditorFixedGamepadKey();
	}

	public void OnExitBuildEditorModel()
	{
		CameraManager.GetTactics().SetCameraDis(3.5f);
		CameraManager.GetTactics().SetFreezePinch(s: false);
		InputManager.ExitBuildEditorFixedGamepadKey();
	}

	public bool OnIsDecorateBuildType(uint buildGuid)
	{
		WorldMapBuildType? worldMapBuildType = GetHomeStore().GetBuildData(buildGuid)?.GetBuildType();
		if (worldMapBuildType.HasValue)
		{
			return worldMapBuildType == WorldMapBuildType.WmbtDecorate;
		}
		return false;
	}

	public bool OnIsNeedHudSystemWithBuild(int entityId)
	{
		uint num = BuildModule.OnGetBuildGuidByEntityId(entityId);
		if (num == 0)
		{
			return false;
		}
		HomeBuildData buildData = GetHomeStore().GetBuildData(num);
		if (buildData == null)
		{
			return false;
		}
		if (buildData.GetBuildType() != WorldMapBuildType.WmbtDecorate)
		{
			return !buildData.IsFieldBuild();
		}
		return false;
	}

	public void OnRefreshHomeEffect()
	{
		AzurWorld.HomeMgr.BuildModule.OnRefreshAllBuildEffect();
		AzurWorld.HomeMgr.PetModule.OnRefreshAllPetEffect();
	}

	private void RegisterDebugGM()
	{
	}
}
