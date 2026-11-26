using System;
using System.Collections.Generic;
using System.Text;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Graph.BevTree;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomePet : IClass, IFrameUpdateable, IHomeAOI, IFrameUpdate, IComparable<IHomeAOI>
{
	public struct FieldBuildFilterInfo
	{
		public uint buildGuid;

		public uint buildId;

		public WorldMapBuildType buildType;

		public float manhattanDistance;

		public List<int> canPlantSeedIdList;

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int canPlantSeedId in canPlantSeedIdList)
			{
				stringBuilder.Append(canPlantSeedId.ToString());
			}
			return $"建筑guid:{buildGuid}, 建筑id:{buildId}, 可以种植的种子id列表:{stringBuilder.ToString()}";
		}
	}

	private int entityId;

	private ulong m_petGuid;

	public Lens.Gameplay.UI.PetData storeData;

	private PetStationedWorkStatusType m_CurWorkStatus;

	private uint currWorkPosId;

	private int currPetConfId;

	private uint currUseGrid;

	private IWorldCollectBuildPet wildPoint;

	private bool _tempHide;

	private bool currPlayerInRange;

	private int m_petHugCd = -1;

	private double m_lastPetHugTime;

	private int m_MaxDistanceAOI;

	private int m_IdleMaxDistance;

	private bool m_PriorityEnable;

	private double m_cropTargetRefreshServerTime;

	public EntityHandle handle { get; set; }

	public uint currLabor { get; private set; }

	public HomePetBehave behave { get; private set; }

	public int EntityId => entityId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int ObjectId { get; set; }

	public Vector3 Position
	{
		get
		{
			if (handle == null)
			{
				return Vector3.zero;
			}
			return handle.entity.transform.position;
		}
	}

	public Vector2Int CellPosition { get; set; }

	public bool IsInAOIRange { get; set; }

	public int LastUpdateFrame { get; set; }

	public IAOIHandler AOIHandler { get; set; }

	public float DistanceToPlayer { get; set; }

	public int MaxDistanceAOI
	{
		get
		{
			return OnGetPetMaxDistanceAOI();
		}
		set
		{
			m_MaxDistanceAOI = value;
		}
	}

	public EAOILodLevel LodLevel { get; set; }

	public EAOIGroupType GroupType => EAOIGroupType.Kipo;

	public EAOIEntityType EntityType
	{
		get
		{
			if (!OnIsIdlePet())
			{
				return EAOIEntityType.WorkingKipo;
			}
			return EAOIEntityType.IdleKipo;
		}
	}

	public bool IsShowLog => false;

	public void Init(ulong petGuid, IWorldCollectBuildPet point = null)
	{
		wildPoint = point;
		m_petGuid = petGuid;
		storeData = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		m_petHugCd = AzurWorld.HomeMgr.PetModule.HugCdPersonal;
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPet, _RefreshPet);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, _RefreshPetHomeBuildSync);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildAdd, _RefreshPetHomeBuildAdd);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.EditBuildChange, _RefreshPet);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.PetHideFlagChange, _RefreshPetShow);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.CropBuildChange, _RefreshCropTarget);
		behave = ClassManager.Get<HomePetBehave>();
		behave.Init(this);
		_RefreshPet();
	}

	public bool IsReady()
	{
		if (entityId > 0)
		{
			return handle != null;
		}
		return false;
	}

	private void _RefreshPetShow(EHomeEvents id, VarList args)
	{
		RefreshPetShow();
	}

	private void _RefreshPet(EHomeStoreEvent id, VarList args)
	{
		_RefreshPet();
	}

	private void _RefreshPetHomeBuildSync(EHomeStoreEvent id, VarList args)
	{
		if (!(args?.GetObject(0) as List<uint>).Contains(currWorkPosId))
		{
			return;
		}
		_RefreshPet();
		if (id == EHomeStoreEvent.BuildPosChange)
		{
			uint num = args.GetUint(0);
			if (storeData.workBuild == num && handle != null && handle.IsValid())
			{
				handle.GetEntity<HomePetEntity>()?.RestartTree();
			}
		}
	}

	private void _RefreshPetHomeBuildAdd(EHomeStoreEvent id, VarList args)
	{
		if (!(args?.GetObject(0) is List<uint> list))
		{
			return;
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		for (int i = 0; i < list.Count; i++)
		{
			HomeBuildData buildData = store.GetBuildData(list.get_Item(i));
			if (buildData != null && buildData.IsFieldBuild())
			{
				_RefreshPet();
				break;
			}
		}
	}

	private void _RefreshPet(EHomeEvents id, VarList args)
	{
		_RefreshPet();
	}

	private void _RefreshPet(EPetStoreEvent id, VarList args)
	{
		_RefreshPet();
	}

	public void RefreshPetShow()
	{
		if (handle == null)
		{
			return;
		}
		if (AzurWorld.HomeMgr.PetModule.hideAllPet)
		{
			AzurWorld.HomeMgr.HudModule.SetHomePetEatVisible(storeData.guid, visible: false);
			AzurWorld.visbleMgr.SetEntityVisible(show: false, handle.entity.data.entityId, EEntityHideSource.HideAllPet);
			return;
		}
		if (storeData.workStatus == PetStationedWorkStatusType.PswstHomeRest || storeData.workStatus == PetStationedWorkStatusType.PswstHomeWork)
		{
			BaseHomeBuild homeBuild = AzurWorld.HomeMgr.GetHomeBuild(storeData.workBuild);
			if (homeBuild != null && homeBuild.isEditing && handle != null)
			{
				AzurWorld.HomeMgr.HudModule.SetHomePetEatVisible(storeData.guid, visible: false);
				AzurWorld.visbleMgr.SetEntityVisible(show: false, handle.entity.data.entityId, EEntityHideSource.BuildEditing);
				return;
			}
		}
		AzurWorld.HomeMgr.HudModule.SetHomePetEatVisible(storeData.guid, visible: true);
		AzurWorld.visbleMgr.SetEntityVisible(show: true, handle.entity.data.entityId, EEntityHideSource.HideAllPet);
		AzurWorld.visbleMgr.SetEntityVisible(show: true, handle.entity.data.entityId, EEntityHideSource.BuildEditing);
	}

	private void _RefreshPet()
	{
		if (storeData == null)
		{
			_ClearCurrPet();
			return;
		}
		if (entityId == 0 || currPetConfId != storeData.configId)
		{
			_ClearCurrPet();
			_CreatePet();
		}
		else if (storeData.workStatus != PetStationedWorkStatusType.PswstNone)
		{
			bool flag = m_CurWorkStatus == PetStationedWorkStatusType.PswstRanchWork;
			bool flag2 = storeData.workStatus == PetStationedWorkStatusType.PswstRanchWork;
			if (flag != flag2)
			{
				_ClearCurrPet();
				_CreatePet();
			}
		}
		_RefreshBevTreeParams();
		RefreshPetShow();
	}

	public void Update()
	{
		if (m_petGuid == 0L)
		{
			MJLog.LogError("HomePet 未执行init 但是发生了update");
			return;
		}
		if (storeData == null)
		{
			MJLog.LogError("HomePet petGuid:{0} 没有petStore数据 但是发生了update", m_petGuid);
			return;
		}
		if (m_cropTargetRefreshServerTime > 0.0 && TimeUtility.NowServer >= m_cropTargetRefreshServerTime)
		{
			m_cropTargetRefreshServerTime = 0.0;
			_RefreshCropTarget();
		}
		if (behave.CurrentBehave == null)
		{
			_RefreshBevTreeParams();
		}
		else if (behave.IsFree)
		{
			_CheckRestWalkToPlayer();
		}
		behave?.Update();
	}

	private void _CheckRestWalkToPlayer()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (handle == null || controllingEntity == null || (storeData.workStatus != PetStationedWorkStatusType.PswstHomeRest && storeData.workStatus != PetStationedWorkStatusType.PswstFieldWork && storeData.workStatus != PetStationedWorkStatusType.PswstCenter))
		{
			return;
		}
		if ((handle.entity.transform.position - controllingEntity.entity.transform.position).sqrMagnitude >= 100f)
		{
			currPlayerInRange = false;
		}
		else if (!currPlayerInRange)
		{
			currPlayerInRange = true;
			if (!(UnityEngine.Random.value >= 0.3f) && CheckIsPetHugOverCd() && AzurWorld.HomeMgr.PetModule.CheckIsPetHugOverGcd())
			{
				double lastPetHugTime = (m_lastPetHugTime = TimeUtility.NowServer);
				AzurWorld.HomeMgr.PetModule.SetLastPetHugTime(lastPetHugTime);
				handle.GetEntity<HomePetEntity>().SetTreeBlackboard("isPlayerRange", value: true);
				AzurWorld.HomeMgr.Dispatch(EHomeEvents.PlayerGetInPetRange);
			}
		}
	}

	private bool CheckIsPetHugOverCd()
	{
		if (m_lastPetHugTime == 0.0)
		{
			return true;
		}
		if (TimeUtility.NowServer - m_lastPetHugTime >= (double)m_petHugCd)
		{
			return true;
		}
		return false;
	}

	public void OnReset()
	{
		AzurWorld.HomeMgr.HudModule.RemoveHomePetEat(m_petGuid);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPet, _RefreshPet);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.EditBuildChange, _RefreshPet);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeBuildSync, _RefreshPetHomeBuildSync);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeBuildAdd, _RefreshPetHomeBuildAdd);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.BuildPosChange, _RefreshPet);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.PetHideFlagChange, _RefreshPetShow);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.CropBuildChange, _RefreshCropTarget);
		AzurWorld.HomeMgr.Dispatch(EHomeEvents.HomePetDispose, VarList.Get() < m_petGuid);
		_ClearCurrPet();
		ClassManager.Free(behave);
	}

	private void _ClearCurrPet()
	{
		if (storeData != null)
		{
			AzurWorld.HomeMgr.HudModule.RemoveHomePetEat(storeData.guid);
		}
		if (entityId != 0)
		{
			if (handle != null)
			{
				_DisposeWorkEvent();
				AzurWorld.HomeMgr.DispatchEvent(EHomeEvents.BeforeHomePetEntityRemovedEvent, VarList.Get() < handle);
			}
			EntityManager.RemoveEntityWithEntityId(entityId);
			entityId = 0;
			handle = null;
		}
		behave?.OnReset();
		currLabor = 0u;
		currWorkPosId = 0u;
		currPetConfId = 0;
	}

	private void _CreatePet()
	{
		currLabor = storeData.capacityId;
		currWorkPosId = storeData.workBuild;
		currPetConfId = storeData.configId;
		m_CurWorkStatus = storeData.workStatus;
		if ((!AzurWorld.HomeMgr.isInHome || (storeData.workStatus != PetStationedWorkStatusType.PswstWildWork && storeData.workStatus != PetStationedWorkStatusType.PswstWildRest)) && (AzurWorld.HomeMgr.isInHome || storeData.workStatus == PetStationedWorkStatusType.PswstWildWork || storeData.workStatus == PetStationedWorkStatusType.PswstWildRest) && storeData.workStatus != PetStationedWorkStatusType.PswstNone)
		{
			_GetBirthInfo(out var outPos, out var outRot);
			EntityManager.CreateHomePetData createData = new EntityManager.CreateHomePetData
			{
				petGuid = m_petGuid,
				configID = currPetConfId,
				specialParam = (int)storeData.color,
				flashParam = storeData.HasFlashGene(),
				wearPetSkinId = (int)storeData.wearSkinId,
				starColorId = (int)storeData.colorMatId
			};
			EntityManager.CreateHomePetEntity(out entityId, createData, _OnEntityCreate, outPos, outRot);
		}
	}

	private void _GetBirthInfo(out Vector3 outPos, out Vector3 outRot)
	{
		outPos = Vector3.zero;
		outRot = Vector3.zero;
		if (storeData.workStatus == PetStationedWorkStatusType.PswstFieldWork && storeData.capacityId == 1002)
		{
			HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(currWorkPosId);
			if (buildData == null)
			{
				MJLog.LogError("1-家园宠物数据错误，workStatus:{0}, capacityId:{1}, currWorkPosId:{2} 无法找到对应建筑数据", storeData.workStatus, storeData.capacityId, currWorkPosId);
				return;
			}
			if (buildData.auto == null)
			{
				MJLog.LogError("2-家园宠物数据错误，workStatus:{0}, capacityId:{1}, currWorkPosId:{2} 不是耕作小屋", storeData.workStatus, storeData.capacityId, currWorkPosId);
			}
			else if (buildData.auto.wateringBuildGuid != 0)
			{
				BaseHomeBuild homeBuild = AzurWorld.HomeMgr.GetHomeBuild(buildData.auto.wateringBuildGuid);
				outPos = homeBuild.buildNode.position;
				return;
			}
		}
		if (storeData.workStatus == PetStationedWorkStatusType.PswstHomeWork)
		{
			if (storeData.canteenId != 0)
			{
				if (AzurWorld.HomeMgr.BuildModule.GetCanteenHomeBuild() is HomeCanteenBuild homeCanteenBuild)
				{
					outPos = homeCanteenBuild.OnGetRandomPos();
					outRot = Vector3.zero;
					return;
				}
				MJLog.LogError("4-家园宠物数据错误，workStatus:{0}，不存在的食堂canteenId ：{1}", storeData.workStatus, storeData.canteenId);
			}
			else
			{
				HomeBuildData buildData2 = StoreManager.GetStore<HomeStore>().GetBuildData(storeData.workBuild);
				if ((buildData2 != null && buildData2.IsProducting()) || GetCanTransport())
				{
					BaseHomeBuild homeBuild2 = AzurWorld.HomeMgr.GetHomeBuild(storeData.workBuild);
					if (homeBuild2 != null)
					{
						homeBuild2.GetPetWorkPoint(this, out var resPos, out var resRotY);
						outPos = resPos;
						outRot = new Vector3(0f, resRotY, 0f);
						return;
					}
					MJLog.LogError("5-家园宠物数据错误，workStatus:{0}，不存在的建筑workBuild ：{1}", storeData.workStatus, storeData.workBuild);
				}
			}
		}
		else
		{
			if (storeData.workStatus == PetStationedWorkStatusType.PswstRanchWork)
			{
				BaseHomeBlock homeBlock = AzurWorld.HomeMgr.GetHomeBlock(currWorkPosId);
				if (homeBlock == null)
				{
					MJLog.LogError("6-家园宠物数据错误，workStatus: {0}, currWorkPosId:{1}, block is null", storeData.workStatus, currWorkPosId);
				}
				else
				{
					homeBlock.GetBlockPetBirthInfo(out outPos, out outRot, storeData.guid);
				}
				return;
			}
			if (storeData.workStatus == PetStationedWorkStatusType.PswstWildRest || storeData.workStatus == PetStationedWorkStatusType.PswstWildWork)
			{
				if (wildPoint == null)
				{
					MJLog.LogError("7-家园宠物数据错误，workStatus: {0}, wildPoint is null", storeData.workStatus);
				}
				else
				{
					wildPoint.GetWorkPetPos(out outPos, out outRot);
				}
				return;
			}
		}
		HomeModule_RestBlock restBlockModule = AzurWorld.HomeMgr.RestBlockModule;
		if (AzurWorld.HomeMgr.isInHome)
		{
			restBlockModule.GetBlockPetBirthInfo(out outPos, out outRot, storeData.guid);
			if (AzurWorld.HomeMgr.PetModule.OnIsSpecialIdlePet(storeData.guid))
			{
				Vector2 vector = AzurWorld.HomeMgr.BlockModule.OnGetPlayBackPosition(3f, 20f);
				outPos = new Vector3(vector.x, outPos.y, vector.y);
				if (WorldSceneManager.FindNearestNavGroundPoint(outPos, out var nearestPos, 20f))
				{
					outPos = nearestPos;
				}
			}
		}
		else
		{
			MJLog.LogError("8-家园宠物数据错误，not in home, workStatus = {0}", storeData.workStatus);
		}
	}

	private void _OnEntityCreate(EntityHandle handle)
	{
		if (entityId > 0)
		{
			this.handle = handle;
			HomePetEntity entity = handle.GetEntity<HomePetEntity>();
			entity.transform.SetParent(AzurWorld.HomeMgr.root);
			entity.Transmit(ETransmitType.SkillUpdateNoPause, null);
			currWorkPosId = storeData.workBuild;
			_GetBirthInfo(out var outPos, out var _);
			entity.SetPosition(outPos);
			entity.homePetData.SetPetObject(this);
			_InitAiTree();
			_InitWorkEvent();
			RefreshPetShow();
			AzurWorld.HomeMgr.DispatchEvent(EHomeEvents.HomePetEntityCreatedEvent, VarList.Get() < handle);
		}
	}

	public bool GetCanTransport()
	{
		if (storeData.workStatus != PetStationedWorkStatusType.PswstHomeWork)
		{
			return false;
		}
		if (AzurWorld.HomeMgr.GetHomeBuildsByType(WorldMapBuildType.WmbtStorehouse).Count == 0)
		{
			return false;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(storeData.workBuild);
		if (buildData == null)
		{
			return false;
		}
		if (buildData.GetBuildType() == WorldMapBuildType.WmbtHatch || !buildData.CanReward())
		{
			return false;
		}
		foreach (HomeBuildProductData product in buildData.products)
		{
			if (!product.GetIsTransportByPet())
			{
				return true;
			}
		}
		return false;
	}

	public bool GetIsTransporting()
	{
		if (handle?.GetEntity<PetEntity>()?.ai == null)
		{
			return false;
		}
		if (handle.GetEntity<PetEntity>().ai.graph.blackboard.GetVariable("eatingFood") != null && handle.GetEntity<PetEntity>().ai.graph.blackboard.GetVariable("isTransporting") != null)
		{
			bool flag = (bool)handle.GetEntity<PetEntity>().ai.graph.blackboard.GetVariable("eatingFood").value;
			if ((bool)handle.GetEntity<PetEntity>().ai.graph.blackboard.GetVariable("isTransporting").value)
			{
				return !flag;
			}
			return false;
		}
		return false;
	}

	public void OnUpdateSingle()
	{
		Update();
	}

	public virtual void OnRefreshEffect()
	{
	}

	public virtual void OnRefreshSetStarColor()
	{
		(handle?.GetEntity<HomePetEntity>())?.OnSetStarColor((int)storeData.colorMatId);
	}

	public void OnInitAOIRange()
	{
		m_IdleMaxDistance = 1600;
	}

	public void OnEnterAOIRange()
	{
		OnSetHomeEntityVisible(visible: true, EEntityHideSource.HomeNineAOI);
		OnSetUpdatePriority(priorityEnable: true);
	}

	public void OnExitAOIRange()
	{
		if (OnIsIdlePet())
		{
			AzurWorld.HomeMgr.PetModule.OnIdlePetExitAOIRange(m_petGuid);
		}
		OnSetHomeEntityVisible(visible: false, EEntityHideSource.HomeNineAOI);
		OnSetUpdatePriority(priorityEnable: false);
	}

	public void OnCellChanged(Vector2Int oldCell, Vector2Int newCell)
	{
	}

	public void OnLodLevelChanged(EAOILodLevel oldLod, EAOILodLevel newLod)
	{
	}

	public void UpdateFrame(int frameIndex)
	{
	}

	protected void OnSetUpdatePriority(bool priorityEnable, bool forceUpdate = true)
	{
		if (handle != null && ((priorityEnable != m_PriorityEnable) | forceUpdate))
		{
			m_PriorityEnable = priorityEnable;
			handle?.GetEntity<HomePetEntity>()?.SetUpdatePriority(m_PriorityEnable);
		}
	}

	protected void OnSetPetEntityVisible(bool isShow, int targetEntityId, EEntityHideSource reason)
	{
		if (OnIsIdlePet())
		{
			if (!isShow)
			{
				AzurWorld.HomeMgr.PetModule.OnRemoveHomePet(m_petGuid, addDelQueue: false, addWaitQueue: true);
			}
		}
		else
		{
			OnSetHomeEntityVisible(visible: false, reason);
		}
	}

	public int CompareTo(IHomeAOI other)
	{
		if (EntityType != other.EntityType)
		{
			return EntityType.CompareTo(other.EntityType);
		}
		return DistanceToPlayer.CompareTo(other.DistanceToPlayer);
	}

	public int OnGetPetMaxDistanceAOI()
	{
		if (!OnIsIdlePet())
		{
			return m_MaxDistanceAOI;
		}
		return m_IdleMaxDistance;
	}

	public bool OnIsIdlePet()
	{
		return AzurWorld.HomeMgr.PetModule.IsIdlePetInHome(m_petGuid);
	}

	public virtual void OnSetHomeEntityVisible(bool visible, EEntityHideSource hideSource)
	{
		AzurWorld.visbleMgr.SetHomeEntityVisible(visible, entityId, hideSource, needLogic: false);
	}

	private void _InitAiTree()
	{
		HomePetEntity obj = handle.entity as HomePetEntity;
		obj.SetTreeBlackboard("strikeSkillId", TDGameTable.QueryInt(ConstType.HOME_PET_STRIKE_SKILL));
		obj.SetTreeBlackboard("isPlayerRange", value: false);
		_RefreshBevTreeParams();
	}

	public bool IsWork()
	{
		PetStationedWorkStatusType workStatus = storeData.workStatus;
		if (workStatus == PetStationedWorkStatusType.PswstHomeWork || (uint)(workStatus - 5) <= 1u)
		{
			return true;
		}
		if (!storeData.GetIsStationLock())
		{
			return storeData.IsProducting();
		}
		return true;
	}

	private void _RefreshBevTreeParams()
	{
		if (handle?.GetEntity<HomePetEntity>() == null)
		{
			return;
		}
		if (!IsWork())
		{
			if (behave.CurrentBehave == null)
			{
				behave.AddBehave(HomePetBehaveBase.Get<HomePetBehaveFree>(this));
			}
		}
		else if (!behave.IsWork)
		{
			behave.AddBehave(HomePetBehaveBase.Get<HomePetBehaveWork>(this));
		}
		_RefreshBevTreeDynamicParams();
	}

	private void _RefreshBevTreeDynamicParams()
	{
		HomePetEntity homePetEntity = handle?.GetEntity<HomePetEntity>();
		if (homePetEntity != null)
		{
			m_CurWorkStatus = storeData.workStatus;
			currLabor = storeData.capacityId;
			currWorkPosId = storeData.workBuild;
			homePetEntity.SetTreeBlackboard("petConfId", currPetConfId);
			TDPetHomeTalent data = TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(currPetConfId);
			data.GetHomeSkillList().TryGetValue((int)currLabor, out var value);
			homePetEntity.SetTreeBlackboard("laborSkillId", value);
			homePetEntity.SetTreeBlackboardFloat("patrolSpeed", data.moveSpeed);
			homePetEntity.SetTreeBlackboard("satietyMax", data.satietyScore);
			homePetEntity.SetTreeBlackboard("satiety", (int)storeData.satietyVal);
			_RefreshCropTarget();
		}
	}

	private void _RefreshCropTarget(EHomeEvents id, VarList args)
	{
		_RefreshCropTarget();
	}

	private void _ArmCropTargetRefreshForEradicateCooldown()
	{
		double minEradicateCooldownRemainSec = HomeModule_Crop.GetMinEradicateCooldownRemainSec();
		if (!(minEradicateCooldownRemainSec <= 0.0))
		{
			m_cropTargetRefreshServerTime = TimeUtility.NowServer + minEradicateCooldownRemainSec + 0.1;
		}
	}

	private void _RefreshCropTarget()
	{
		if (storeData.workStatus != PetStationedWorkStatusType.PswstFieldWork)
		{
			SetTargetCropGuid(0);
			return;
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		if (!(handle?.entity is HomePetEntity homePetEntity))
		{
			return;
		}
		_ = homePetEntity.homePetData;
		uint treeBlackboardGeneric = (uint)homePetEntity.GetTreeBlackboardGeneric<int>("targetCropGuid");
		HomeBuildData homeBuildData = ((treeBlackboardGeneric != 0) ? store.GetBuildData(treeBlackboardGeneric) : null);
		HomeBuildData buildData = store.GetBuildData(storeData.workBuild);
		if (buildData == null)
		{
			return;
		}
		if (storeData.capacityId == 1001)
		{
			GetFilteredAutoPlantFieldBuildGuid(out var isCanAutoPlant, out var fieldBuildFilterInfo);
			if (!isCanAutoPlant)
			{
				_ArmCropTargetRefreshForEradicateCooldown();
			}
			if (homeBuildData != null && homeBuildData.crop.state == HomeCropState.NONE)
			{
				if (!isCanAutoPlant)
				{
					SetTargetCropGuid(0);
				}
				return;
			}
			if (isCanAutoPlant)
			{
				SetTargetCropGuid((int)fieldBuildFilterInfo.buildGuid);
				return;
			}
		}
		else
		{
			if (storeData.capacityId == 1002)
			{
				if (homeBuildData != null && homeBuildData.crop.state == HomeCropState.SEED)
				{
					return;
				}
				if (buildData.auto.wateringBuildGuid != 0 && store.GetBuildData(buildData.auto.wateringBuildGuid).crop.GetIsNeedWater())
				{
					SetTargetCropGuid((int)buildData.auto.wateringBuildGuid);
					return;
				}
				GetFilteredAutoWaterFieldBuildGuid(out var isCanAutoWater, out var filteredAutoWaterFieldBuildGuid);
				if (!isCanAutoWater)
				{
					SetTargetCropGuid(0);
				}
				else
				{
					SetTargetCropGuid((int)filteredAutoWaterFieldBuildGuid);
				}
				return;
			}
			if (storeData.capacityId == 1003)
			{
				if (homeBuildData == null || homeBuildData.crop.state != HomeCropState.HARVEST)
				{
					uint filteredFieldBuildGuid = GetFilteredFieldBuildGuid(HomeCropState.HARVEST);
					SetTargetCropGuid((int)filteredFieldBuildGuid);
				}
				return;
			}
		}
		SetTargetCropGuid(0);
	}

	private void SetTargetCropGuid(int targetCropGuid)
	{
		if (handle?.entity != null)
		{
			(handle.entity as HomePetEntity)?.SetTreeBlackboard("targetCropGuid", targetCropGuid);
			HomeModule_Crop.HomePetAutoWorkParams homePetAutoWorkParams = new HomeModule_Crop.HomePetAutoWorkParams
			{
				homeLaborType = (HomeLaborType)storeData.capacityId,
				petGuid = m_petGuid,
				fieldBuildGuid = (uint)targetCropGuid
			};
			AzurWorld.HomeMgr.CropModule.TrySetHomePetAutoWorkData(homePetAutoWorkParams);
		}
	}

	private void GetFilteredAutoPlantFieldBuildGuid(out bool isCanAutoPlant, out FieldBuildFilterInfo fieldBuildFilterInfo)
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData buildData = store.GetBuildData(storeData.workBuild);
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (Lens.Gameplay.UI.CommonItem seed in buildData.auto.seeds)
		{
			uint itemId = seed.itemId;
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)itemId);
			if (data == null)
			{
				MJLog.LogError("[家园种植] GetFilteredFieldBuildGuid 种子仓库中 种子itemId:{0} 没有对应common_item配置", itemId, ELogModule.Home);
				continue;
			}
			int subId = data.subId;
			if (subId <= 0)
			{
				MJLog.LogError("[家园种植] GetFilteredFieldBuildGuid 种子仓库中 种子itemId:{0} common_item没有配置seedId", itemId, ELogModule.Home);
				continue;
			}
			TDHomeSeeds data2 = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(subId);
			List<int> homeItemSize = data2.homeItemSize;
			if (homeItemSize.Count != 2)
			{
				MJLog.LogError("[家园种植] GetFilteredFieldBuildGuid 种子仓库中 种子seedId:{0} home_seeds没有配置正确的homeItemSize", subId, ELogModule.Home);
				continue;
			}
			int num = homeItemSize.SafeGetData(0);
			int num2 = homeItemSize.SafeGetData(1);
			if (num != 2 || num2 != 2)
			{
				continue;
			}
			List<int> fieldType = data2.fieldType;
			if (fieldType.Count == 0)
			{
				MJLog.LogError("[家园种植] GetFilteredFieldBuildGuid 种子仓库中 种子seedId:{0} home_seeds没有配置fieldType", subId, ELogModule.Home);
				continue;
			}
			foreach (int item in fieldType)
			{
				int homeBuildingId = TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>.GetData(item).homeBuildingId;
				if (dictionary.ContainsKey(homeBuildingId))
				{
					dictionary.get_Item(homeBuildingId).Add(subId);
					continue;
				}
				dictionary.TryAdd(homeBuildingId, new List<int> { subId });
			}
		}
		HomePetEntity homePetEntity = handle.entity as HomePetEntity;
		List<FieldBuildFilterInfo> list = AzurCollectionPool<List<FieldBuildFilterInfo>, FieldBuildFilterInfo>.Get();
		HomeModule_Crop cropModule = AzurWorld.HomeMgr.CropModule;
		Dictionary<uint, HomeCropState> dictionary2 = AzurCollectionPool<Dictionary<uint, HomeCropState>, KeyValuePair<uint, HomeCropState>>.Get();
		store.GetAllBuildCropState(dictionary2);
		foreach (KeyValuePair<uint, HomeBuildData> buildData2 in store.GetBuildDatas())
		{
			HomeBuildData value = buildData2.Value;
			uint guid = value.guid;
			if (value.IsFieldBuild() && (!dictionary2.ContainsKey(value.guid) || dictionary2.get_Item(value.guid) == HomeCropState.NONE) && !HomeModule_Crop.GetIsRecentlyEradicated(value.guid) && !cropModule.GetIsAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid(guid, m_petGuid) && dictionary.TryGetValue((int)value.buildId, out var value2) && value2.Count != 0)
			{
				WorldMapBuildType buildType = value.GetBuildType();
				Vector2 vector = HomeUtil.GridId2Pos(value.gridId);
				Vector2 vector2 = homePetEntity.transform.position.ToVector2XZ();
				float manhattanDistance = Mathf.Abs(vector.x - vector2.x) + Mathf.Abs(vector.y - vector2.y);
				list.Add(new FieldBuildFilterInfo
				{
					buildGuid = guid,
					buildId = value.buildId,
					buildType = buildType,
					manhattanDistance = manhattanDistance,
					canPlantSeedIdList = value2
				});
			}
		}
		AzurCollectionPool<Dictionary<uint, HomeCropState>, KeyValuePair<uint, HomeCropState>>.Release(dictionary2);
		list.Sort((FieldBuildFilterInfo left, FieldBuildFilterInfo right) =>
		{
			if (Mathf.Abs(left.manhattanDistance - right.manhattanDistance) > 1E-05f)
			{
				if (left.manhattanDistance < right.manhattanDistance)
				{
					return -1;
				}
				return 1;
			}
			return (left.buildType != right.buildType) ? ((left.buildType != WorldMapBuildType.WmbtFieldNew2) ? 1 : (-1)) : 0;
		});
		if (list.Count == 0)
		{
			isCanAutoPlant = false;
			fieldBuildFilterInfo = default;
		}
		else
		{
			isCanAutoPlant = true;
			list.TryGet(0, out var result);
			fieldBuildFilterInfo = result;
		}
		list.Clear();
		AzurCollectionPool<List<FieldBuildFilterInfo>, FieldBuildFilterInfo>.Release(list);
	}

	private void GetFilteredAutoWaterFieldBuildGuid(out bool isCanAutoWater, out uint filteredAutoWaterFieldBuildGuid)
	{
		HomePetEntity homePetEntity = handle.entity as HomePetEntity;
		List<FieldBuildFilterInfo> list = AzurCollectionPool<List<FieldBuildFilterInfo>, FieldBuildFilterInfo>.Get();
		HomeModule_Crop cropModule = AzurWorld.HomeMgr.CropModule;
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			HomeBuildData value = buildData.Value;
			uint guid = value.guid;
			if (value.IsFieldBuild() && !cropModule.GetIsAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid(guid, m_petGuid) && (value.crop.GetState() == HomeCropState.SEED || (value.crop.homeBuildCropTreeData != null && value.crop.homeBuildCropTreeData.IsNeedWater())))
			{
				WorldMapBuildType buildType = value.GetBuildType();
				Vector2 vector = HomeUtil.GridId2Pos(value.gridId);
				Vector2 vector2 = homePetEntity.transform.position.ToVector2XZ();
				float manhattanDistance = Mathf.Abs(vector.x - vector2.x) + Mathf.Abs(vector.y - vector2.y);
				list.Add(new FieldBuildFilterInfo
				{
					buildGuid = guid,
					buildType = buildType,
					manhattanDistance = manhattanDistance
				});
			}
		}
		list.Sort((FieldBuildFilterInfo left, FieldBuildFilterInfo right) =>
		{
			if (Mathf.Abs(left.manhattanDistance - right.manhattanDistance) > 1E-05f)
			{
				if (left.manhattanDistance < right.manhattanDistance)
				{
					return -1;
				}
				return 1;
			}
			return (left.buildType != right.buildType) ? ((left.buildType != WorldMapBuildType.WmbtFieldNew2) ? 1 : (-1)) : 0;
		});
		isCanAutoWater = list.Count > 0;
		list.TryGet(0, out var result);
		filteredAutoWaterFieldBuildGuid = result.buildGuid;
		list.Clear();
		AzurCollectionPool<List<FieldBuildFilterInfo>, FieldBuildFilterInfo>.Release(list);
	}

	private uint GetFilteredFieldBuildGuid(HomeCropState homeCropState)
	{
		HomePetEntity homePetEntity = handle.entity as HomePetEntity;
		List<FieldBuildFilterInfo> list = AzurCollectionPool<List<FieldBuildFilterInfo>, FieldBuildFilterInfo>.Get();
		HomeModule_Crop cropModule = AzurWorld.HomeMgr.CropModule;
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			HomeBuildData value = buildData.Value;
			uint guid = value.guid;
			if (value.IsFieldBuild() && value.crop.GetState() == homeCropState && !cropModule.GetIsAnyHomePetAutoWorkingOnTargetFieldBuildExcludePetGuid(guid, m_petGuid))
			{
				WorldMapBuildType buildType = value.GetBuildType();
				Vector2 vector = HomeUtil.GridId2Pos(value.gridId);
				Vector2 vector2 = homePetEntity.transform.position.ToVector2XZ();
				float manhattanDistance = Mathf.Abs(vector.x - vector2.x) + Mathf.Abs(vector.y - vector2.y);
				list.Add(new FieldBuildFilterInfo
				{
					buildGuid = guid,
					buildType = buildType,
					manhattanDistance = manhattanDistance
				});
			}
		}
		list.Sort((FieldBuildFilterInfo left, FieldBuildFilterInfo right) =>
		{
			if (Mathf.Abs(left.manhattanDistance - right.manhattanDistance) > 1E-05f)
			{
				if (left.manhattanDistance < right.manhattanDistance)
				{
					return -1;
				}
				return 1;
			}
			return (left.buildType != right.buildType) ? ((left.buildType != WorldMapBuildType.WmbtFieldNew2) ? 1 : (-1)) : 0;
		});
		if (list.Count == 0)
		{
			AzurCollectionPool<List<FieldBuildFilterInfo>, FieldBuildFilterInfo>.Release(list);
			return 0u;
		}
		list.TryGet(0, out var result);
		uint buildGuid = result.buildGuid;
		list.Clear();
		AzurCollectionPool<List<FieldBuildFilterInfo>, FieldBuildFilterInfo>.Release(list);
		return buildGuid;
	}

	public Vector3 GetNextTarget(HomeGetNextTarget.ETargetKind targetKind, out Vector3 resultPetRotation, out bool hasError)
	{
		resultPetRotation = Vector3.zero;
		hasError = false;
		if (handle == null)
		{
			hasError = true;
			return Vector3.zero;
		}
		HomePetEntity homePetEntity = handle.entity as HomePetEntity;
		switch (targetKind)
		{
		case HomeGetNextTarget.ETargetKind.WorkPoint:
		{
			if (storeData.workStatus == PetStationedWorkStatusType.PswstHomeRest || storeData.workStatus == PetStationedWorkStatusType.PswstHomeWork)
			{
				BaseHomeBuild homeBuild = AzurWorld.HomeMgr.GetHomeBuild(storeData.workBuild);
				if (homeBuild != null)
				{
					homeBuild.GetPetWorkPoint(this, out var resPos, out var resRotY);
					resultPetRotation = new Vector3(0f, resRotY, 0f);
					return resPos;
				}
				break;
			}
			if (storeData.workStatus == PetStationedWorkStatusType.PswstRanchWork)
			{
				return _GetRanchRandomPos(out resultPetRotation, out hasError);
			}
			_GetBirthInfo(out var outPos, out resultPetRotation);
			return outPos;
		}
		case HomeGetNextTarget.ETargetKind.RanchRandomPos:
			return _GetRanchRandomPos(out resultPetRotation, out hasError);
		case HomeGetNextTarget.ETargetKind.RestRandom:
		{
			HomeModule_RestBlock restBlockModule = AzurWorld.HomeMgr.RestBlockModule;
			if (restBlockModule != null)
			{
				restBlockModule.GetBlockPetBirthInfo(out var birthPos, out var _, storeData.guid);
				return birthPos;
			}
			return homePetEntity.transform.position + new Vector3(1f, 0f, 1f) * UnityEngine.Random.value * 2f;
		}
		case HomeGetNextTarget.ETargetKind.PlantTargetBuild:
		{
			uint num = (uint)(int)homePetEntity.ai.graph.blackboard.GetVariable("targetCropGuid").value;
			if (num != 0)
			{
				return AzurWorld.HomeMgr.GetHomeBuild(num).buildNode.position;
			}
			break;
		}
		}
		resultPetRotation = Vector3.zero;
		return Vector3.zero;
	}

	private Vector3 _GetRanchRandomPos(out Vector3 resultPetRotation, out bool hasError)
	{
		HomePetEntity homePetEntity = handle.entity as HomePetEntity;
		uint workBuild = storeData.workBuild;
		BaseHomeBlock homeBlock = AzurWorld.HomeMgr.GetHomeBlock(workBuild);
		if (homeBlock != null)
		{
			homeBlock.GetBlockPetBirthInfo(out var birthPos, out var _, storeData.guid);
			hasError = false;
			resultPetRotation = Quaternion.LookRotation((birthPos - homePetEntity.transform.position).toXZ(), Vector3.up).eulerAngles;
			return birthPos;
		}
		MJLog.LogError("_GetRanchRandomPos Error,pet {0} work build {1}", homePetEntity.DebugName, storeData.workBuild);
		resultPetRotation = Vector3.zero;
		hasError = true;
		return Vector3.zero;
	}

	public Vector3 GetCanteenWalkBlock(out Vector3 resultPetRotation, out bool findPosition)
	{
		if (AzurWorld.HomeMgr.BuildModule.GetCanteenHomeBuild() is HomeCanteenBuild homeCanteenBuild)
		{
			Vector3 result = homeCanteenBuild.OnGetRandomPos();
			Vector3 position = homeCanteenBuild.buildNode.position;
			findPosition = true;
			resultPetRotation = Quaternion.LookRotation(position - new Vector3(result.x, position.y, result.z)).eulerAngles;
			return result;
		}
		findPosition = false;
		resultPetRotation = Vector3.zero;
		return Vector3.zero;
	}

	private void _InitWorkEvent()
	{
		(handle.entity as HomePetEntity).handler.boardCastEventPerfectHandler.Add(_OnBoardCast);
	}

	private void _OnBoardCast(EBoardCastEventType eType, ConfigBoardCastBehaviorData data)
	{
		if (eType != EBoardCastEventType.PlayerHomeSkillEffect)
		{
			return;
		}
		HomePetEntity homePetEntity = handle.entity as HomePetEntity;
		HomeWorkEvent value = (HomeWorkEvent)data.value;
		switch (value)
		{
		case HomeWorkEvent.RanchPick:
			return;
		case HomeWorkEvent.DoBuildWork:
		{
			uint workBuild = storeData.workBuild;
			BaseHomeBuild homeBuild = AzurWorld.HomeMgr.GetHomeBuild(workBuild);
			if (homeBuild != null)
			{
				PlayMontageTransmitArgs playMontageTransmitArgs = ClassManager.Get<PlayMontageTransmitArgs>();
				playMontageTransmitArgs.stopAll = true;
				playMontageTransmitArgs.animName = data.stringValue;
				homeBuild.SetCurrBuildAnim(playMontageTransmitArgs.animName);
				homeBuild.buildEntityHandle.entity.Transmit(ETransmitType.PlayMontage, playMontageTransmitArgs);
				playMontageTransmitArgs.Free();
			}
			return;
		}
		}
		uint guid = (uint)(int)homePetEntity.ai.graph.blackboard.GetVariable("targetCropGuid").value;
		if (!(AzurWorld.HomeMgr.GetHomeBuild(guid) is HomeCropBuild homeCropBuild))
		{
			return;
		}
		HomeBuildData homeBuildData = homeCropBuild.GetStoreData();
		switch (value)
		{
		case HomeWorkEvent.Plant:
			if (homeBuildData != null)
			{
				_ = $"[家园种植] 奇波自动工作 奇波发起种植 建筑id:{homeBuildData.buildId}，建筑guid:{homeBuildData.guid}";
				homeBuildData.crop.Req_Plant(0u, isPet: true);
			}
			break;
		case HomeWorkEvent.Water:
			homeCropBuild.OnPlantWater(isPet: true);
			break;
		case HomeWorkEvent.Harvest:
			if (homeBuildData != null)
			{
				homeCropBuild.InvokePetHarvest();
			}
			break;
		}
	}

	private void _DisposeWorkEvent()
	{
		(handle.entity as HomePetEntity).handler.boardCastEventPerfectHandler.Remove(_OnBoardCast);
	}
}
