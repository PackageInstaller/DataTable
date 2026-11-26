using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Cysharp.Text;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class CollectionBuilding : WorldBuildBase, IWorldBuildState
{
	private const int INTERACT_COLLECT_BUILD_UP_LEVEL_BRANCH_ID = 171;

	private const string WORKINGEFFECT_NODE_NAME = "workEffectNode";

	private const string C_DEFAULT_CUSTOM_BUILDING_COVER_PREFAB_NAME = "pre_home_build_collect_common_building";

	private const string C_PREVIEW_PREFAB_NAME_FORMAT = "{0}_pre";

	private const string C_FINAL_PREFAB_NAME_FORMAT = "{0}_final";

	private StageBase currentStage;

	private StageBase lastStage;

	private EntityHandle m_EntityHandle;

	public WorldCollectBuildData CurData;

	private Transform m_WorkEffectNode;

	private GameObject m_BuildEffectObj;

	private HomePet homePet;

	private EWorkingPointType workingPointType;

	private WorldInteractObject m_InteractBuildUp;

	public uint m_EffectBuildInstanceId;

	private uint m_EffectWorkInstanceId;

	private int curElement = -1;

	private bool m_HadListion;

	private bool m_InAOI;

	private WorldCollectInfo m_WorldCollectInfo;

	private WorldNpc cacheNpcWorldUnit;

	private TDWorldmap cacheWorldMapData;

	private bool hasCheckCreateNpc;

	public EntityHandle GetWorldEntity()
	{
		return m_EntityHandle;
	}

	protected override void OnDispose(VarList varlist = null)
	{
		OnClearStateResource();
		OnRefreshCollectBuildInternal(isAdd: false);
		m_EntityHandle = null;
		m_WorldCollectInfo.HadInfo = false;
		base.OnDispose(varlist);
	}

	protected override void OnLogicActive()
	{
		base.OnLogicActive();
		currentStage?.SetActive(LogicActive);
		HomePet homePet = this.homePet;
		if (homePet != null && homePet.EntityId > 0)
		{
			AzurWorld.visbleMgr.SetHomeEntityVisible(LogicActive, this.homePet.EntityId, EEntityHideSource.HideAllPet);
		}
		m_BuildEffectObj?.SetActive(LogicActive);
	}

	protected override void OnViewActive()
	{
		base.OnViewActive();
	}

	public int GetCollectBuidId()
	{
		if (CurData == null)
		{
			return 0;
		}
		return CurData.CollectionWorldId;
	}

	public WorldCollectInfo GetWorldCollectInfo()
	{
		return m_WorldCollectInfo;
	}

	public void SetWorldCollectInfo(WorldCollectInfo worldCollectInfo)
	{
		m_WorldCollectInfo = worldCollectInfo;
		m_WorldCollectInfo.UseCustomBuildingCover = TryGetCustomBuildingCoverPrefabName(out var _);
	}

	protected override void OnAOIEntityCreated(IAOIItem aoiItem)
	{
		base.OnAOIEntityCreated(aoiItem);
		OnInitCrateDynaModel();
	}

	public override bool AutoGenAOIObjectData()
	{
		int buildingId;
		return TDHomeCollectionWorldTable.GetWorkingPointBuildId(WorldMapId, out buildingId);
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		WorldEntity worldEntity = worldInstance as WorldEntity;
		m_EntityHandle = EntityManager.GetEntity(worldEntity.data.entityId);
		OnInitCrateDynaModel();
	}

	private void OnInitCrateDynaModel()
	{
		if (currentStage == null && m_EntityHandle != null)
		{
			if (!m_HadListion)
			{
				EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCollectBuildSync, OnServerSync);
				m_HadListion = true;
			}
			WorldCollectBuildData worldCollectBuildData = StoreManager.GetStore<HomeStore>().WorldCollectModule.OnGetDataByWorldMapId(WorldMapId);
			ChangeToState(worldCollectBuildData, init: true);
			CurData = worldCollectBuildData;
		}
	}

	private string OnGetResourcePath(EStage stage)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		if (data == null)
		{
			return string.Empty;
		}
		TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
		if (data2 == null)
		{
			return string.Empty;
		}
		string text = data2.resPath[0];
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
		switch (stage)
		{
		case EStage.Preview:
			text = text.Replace(fileNameWithoutExtension, ZString.Format("{0}_pre", fileNameWithoutExtension));
			break;
		case EStage.Building:
		{
			string newValue = "pre_home_build_collect_common_building";
			if (TryGetCustomBuildingCoverPrefabName(out var prefabName))
			{
				newValue = prefabName;
			}
			text = text.Replace(fileNameWithoutExtension, newValue);
			break;
		}
		case EStage.Final:
			text = text.Replace(fileNameWithoutExtension, ZString.Format("{0}_final", fileNameWithoutExtension));
			break;
		}
		return text;
	}

	protected override void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		if (isCanRef)
		{
			if (m_HadListion)
			{
				EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCollectBuildSync, OnServerSync);
				m_HadListion = false;
			}
			OnClearStateResource();
			base.OnAOIItemGoOutOfRange(aoiItem);
		}
	}

	private void OnServerSync(EWorldEvent ev, VarList args)
	{
		int num = args.GetInt(0);
		if (num == WorldMapId)
		{
			WorldCollectBuildData worldCollectBuildData = StoreManager.GetStore<HomeStore>().WorldCollectModule.OnGetDataByWorldMapId(num);
			ChangeToState(worldCollectBuildData);
			CurData = worldCollectBuildData;
		}
	}

	private void OnRefreshCollectBuildInternal(bool isAdd)
	{
		EntityHandle worldEntity = GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		if (isAdd)
		{
			bool flag = StoreManager.GetStore<HomeStore>().WorldCollectModule.OnIsHadCollectBuildByWorldMapId(WorldMapId);
			bool flag2 = StoreManager.GetStore<HomeStore>().WorldCollectModule.OnIsMaxLevelByCollectBuildId(WorldMapId);
			if (flag)
			{
				if (flag2)
				{
					AzurWorld.InteractMgr.RemoveInteractByConfigId(worldEntity, 171);
					m_InteractBuildUp = null;
				}
				else if (m_InteractBuildUp == null)
				{
					string param = StoreManager.GetStore<HomeStore>().WorldCollectModule.OnGetDataByWorldMapId(WorldMapId).CollectionWorldId.ToString();
					m_InteractBuildUp = AzurWorld.InteractMgr.AddInteractByConfigId(worldEntity, 171, param);
				}
			}
		}
		else if (m_InteractBuildUp != null)
		{
			AzurWorld.InteractMgr.RemoveInteractByConfigId(worldEntity, 171);
			m_InteractBuildUp = null;
		}
	}

	private void ChangeToState(WorldCollectBuildData sData, bool init = false)
	{
		if (m_EntityHandle?.entity == null)
		{
			return;
		}
		CurData = sData;
		if (sData != null)
		{
			TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(sData.BuildCollectionId);
			if (data == null)
			{
				return;
			}
			StageBase stageBase = currentStage;
			if (stageBase != null && stageBase.StageType == EStage.Preview && data.level > 0)
			{
				SetStage(EStage.Building);
			}
			else
			{
				StageBase stageBase2 = currentStage;
				if (stageBase2 == null || stageBase2.StageType != EStage.Building)
				{
					SetStage(EStage.Final);
				}
			}
		}
		else
		{
			SetStage(EStage.Preview);
		}
		_RefreshWildPet(sData?.PetGuid ?? 0);
		StageBase stageBase3 = currentStage;
		if (stageBase3 != null && stageBase3.StageType == EStage.Final)
		{
			TDHomeBuildingCollection data2 = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(CurData.BuildCollectionId);
			if (data2 == null)
			{
				return;
			}
			workingPointType = (EWorkingPointType)Enum.ToObject(typeof(EWorkingPointType), data2.type);
			if (workingPointType == EWorkingPointType.ElementAltar)
			{
				RefreshWorkingEffectNode(sData);
			}
			CheckCreateNpc();
		}
		OnRefreshCollectBuildInternal(isAdd: true);
		if (m_EntityHandle?.entity != null)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshInteract, VarList.Get() < (m_EntityHandle.entity as WorldEntity)?.worldData.entityId);
		}
		OnRefreshBuildEffect();
	}

	public void SetStage(EStage stage)
	{
		if (currentStage == null || currentStage.StageType != stage)
		{
			lastStage = currentStage;
			currentStage = CreateStage(stage);
			string path = OnGetResourcePath(currentStage.StageType);
			currentStage.Enter(this, path);
			if (currentStage.StageType == EStage.Final && currentStage.Root != null)
			{
				m_WorkEffectNode = currentStage.Root.transform.Find("workEffectNode");
			}
		}
	}

	public void ReleaseLastStage()
	{
		lastStage.Exit();
		lastStage.Destroy();
	}

	private StageBase CreateStage(EStage stage)
	{
		return stage switch
		{
			EStage.Preview => (StageBase)new PreviewStage(), 
			EStage.Building => new BuildingStage(), 
			EStage.Final => new FinalStage(), 
			_ => throw new ArgumentOutOfRangeException("stage", stage, null), 
		};
	}

	private void RefreshWorkingEffectNode(WorldCollectBuildData sData)
	{
		if (sData == null || m_WorkEffectNode == null)
		{
			return;
		}
		if (sData.IsWorking)
		{
			int num = TDBaseTable<TDPetTable, TDPet, int>.GetData(StoreManager.GetStore<PetStore>().GetPet(sData.PetGuid).configId).element.SafeGetDataSlient(0, 0);
			if (curElement != num)
			{
				_ClearWorkingEffect();
				curElement = num;
				string prefabPath = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(num).elementalaltarEffect[0];
				_SetEffectPrefab(prefabPath);
			}
		}
		else
		{
			_ClearWorkingEffect();
		}
	}

	private void _SetEffectPrefab(string prefabPath, Action callback = null)
	{
		_ClearWorkingEffect();
		if (!string.IsNullOrEmpty(prefabPath) && !(m_WorkEffectNode == null))
		{
			m_EffectWorkInstanceId = PrefabManager.Instance.InstantiateAsync(prefabPath, EAssetOperationModule.None, (uint id, GameObject go) =>
			{
				go.transform.SetParent(m_WorkEffectNode, worldPositionStays: false);
				go.transform.localPosition = Vector3.zero;
				go.transform.localRotation = Quaternion.identity;
				go.transform.localScale = Vector3.one;
				callback?.Invoke();
			}, m_WorkEffectNode);
		}
	}

	private void _ClearWorkingEffect()
	{
		curElement = -1;
		if (m_EffectWorkInstanceId != 0)
		{
			PrefabManager.Instance.Destroy(m_EffectWorkInstanceId);
			m_EffectWorkInstanceId = 0u;
		}
	}

	private void _RefreshWildPet(ulong petGuid)
	{
		if ((homePet != null && homePet.storeData.guid == petGuid) || m_EntityHandle == null)
		{
			return;
		}
		_ClearWildPet();
		if (petGuid != 0L)
		{
			if (StoreManager.GetStore<PetStore>().GetPet(petGuid) == null)
			{
				MJLog.LogError("CollectionBuildingNew: 刷新野外采集宠物失败，petGuid: {0} 无对应 PetStore 数据", petGuid);
				return;
			}
			homePet = AzurWorld.HomeMgr.PetModule?.GetWildPet();
			homePet?.Init(petGuid, this);
		}
	}

	private void OnClearStateResource()
	{
		CheckClearNpc();
		OnRefreshCollectBuildInternal(isAdd: false);
		currentStage?.Exit();
		currentStage?.Destroy();
		lastStage?.Exit();
		lastStage?.Destroy();
		currentStage = null;
		lastStage = null;
		_ClearWorkingEffect();
		_ClearWildPet();
		OnClearBuildEffect();
		m_WorkEffectNode = null;
		CurData = null;
	}

	private void _ClearWildPet()
	{
		AzurWorld.HomeMgr.PetModule?.ReturnWildPet(homePet);
		homePet = null;
	}

	public override void GetWorkPetPos(out Vector3 outPos, out Vector3 outRot)
	{
		if (currentStage == null || m_EntityHandle == null || m_EntityHandle.entity == null)
		{
			outPos = Vector3.zero;
			outRot = Vector3.zero;
			return;
		}
		outPos = m_EntityHandle.entity.transform.position;
		outRot = m_EntityHandle.entity.transform.rotation.eulerAngles;
		Transform transform = ((currentStage != null && currentStage.StageType == EStage.Final && currentStage.Root != null) ? currentStage.Root.transform : null);
		Transform transform2 = ((transform != null) ? transform.Find("qiboNode") : null);
		Transform transform3 = ((transform != null) ? transform.Find("skillHitTarget") : null);
		if (transform2 != null)
		{
			outPos = transform2.position;
			outRot = transform2.eulerAngles;
		}
		PetEntity petEntity = homePet?.handle?.GetEntity<PetEntity>();
		if (petEntity == null || transform3 == null)
		{
			return;
		}
		Lens.Gameplay.UI.PetData storeData = homePet.storeData;
		uint capacityId = storeData.capacityId;
		if (!TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(storeData.configId).homeSkillList.TryGetValue((int)capacityId, out var value))
		{
			return;
		}
		TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(value);
		if (data.skillId == 0)
		{
			MJLog.LogError("目标宠物 configId:{0} 该宠物技能 id:{1} 缺少 skillsublogic 配置", storeData.configId, value);
			return;
		}
		StateBakeAnimationConfig bakeAnimationConfig = petEntity.data.characterControlProperty.bakeAnimationConfig;
		if (bakeAnimationConfig != null)
		{
			bakeAnimationConfig.GetHomePetSKillInfo(data.petWorkPos, out var offset, out var rotY);
			outPos = transform3.localToWorldMatrix.MultiplyPoint3x4(offset);
			float y = transform3.eulerAngles.y + 180f + rotY;
			outRot = new Vector3(0f, y, 0f);
		}
	}

	private void OnRefreshBuildEffect()
	{
		if (CurData == null || CurData.CollectionWorldId <= 0)
		{
			return;
		}
		if (CurData.IsWorking)
		{
			if (m_EffectBuildInstanceId != 0)
			{
				return;
			}
			TDHomeCollectionWorld tdCfg = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(CurData.CollectionWorldId);
			string[] elementalaltarEffect = tdCfg.elementalaltarEffect;
			if (elementalaltarEffect != null && elementalaltarEffect.Length == 0)
			{
				return;
			}
			string address = tdCfg.elementalaltarEffect[0];
			m_EffectBuildInstanceId = PrefabManager.Instance.InstantiateAsync(address, EAssetOperationModule.None, (uint instanceId, GameObject obj) =>
			{
				m_BuildEffectObj = obj;
				if (instanceId != m_EffectBuildInstanceId)
				{
					PrefabManager.Instance.Destroy(obj);
					m_BuildEffectObj = null;
				}
				else
				{
					Vector3 localPosition = new Vector3(tdCfg.effectPos.get_Item(0), tdCfg.effectPos.get_Item(1), tdCfg.effectPos.get_Item(2));
					Vector3 euler = new Vector3(tdCfg.effectPos.get_Item(3), tdCfg.effectPos.get_Item(4), tdCfg.effectPos.get_Item(5));
					obj.transform.localPosition = localPosition;
					obj.transform.localRotation = Quaternion.Euler(euler);
					obj.transform.localScale = Vector3.one;
				}
			}, GetWorldEntity()?.GetEntity<WorldEntity>()?.GetTransform());
		}
		else
		{
			OnClearBuildEffect();
		}
	}

	private void OnClearBuildEffect()
	{
		if (m_EffectBuildInstanceId != 0)
		{
			PrefabManager.Instance.Destroy(m_EffectBuildInstanceId);
			m_EffectBuildInstanceId = 0u;
			m_BuildEffectObj = null;
		}
	}

	private bool TryGetCustomBuildingCoverPrefabName(out string prefabName)
	{
		prefabName = string.Empty;
		if (!TDHomeCollectionWorldTable.GetWorkingPointBuildId(WorldMapId, out var buildingId))
		{
			return false;
		}
		TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(buildingId);
		if (data == null)
		{
			return false;
		}
		prefabName = data.customBuildingCover;
		return !string.IsNullOrEmpty(prefabName);
	}

	private void CheckCreateNpc()
	{
		if (hasCheckCreateNpc || !TDHomeCollectionWorldTable.GetDataByWorldMapId(WorldMapId, out var info))
		{
			return;
		}
		List<int> worldMapId = info.worldMapId;
		if (worldMapId == null || worldMapId.Count == 0)
		{
			hasCheckCreateNpc = true;
			return;
		}
		int intVal = TDGameTable.GetData("COLLECTION_NPC_PROBABILITY").intVal;
		System.Random random = new System.Random();
		if (random.Next(1000) < intVal)
		{
			int index = random.Next(worldMapId.Count);
			int num = worldMapId.get_Item(index);
			int curWorldId = AzurWorld.Instance.CurWorldId;
			TDWorldmap data = TDWorldmapTable.GetData(num, curWorldId);
			if (data.id != 0)
			{
				WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
				worldUnitCreateData.worldmapId = 0;
				worldUnitCreateData.spawnerId = data.spawnerId;
				worldUnitCreateData.aiId = data.aiTree;
				worldUnitCreateData.fsmId = data.fsm;
				worldUnitCreateData.blueprintId = data.blueprint;
				worldUnitCreateData.pos = data.Position;
				worldUnitCreateData.rot = data.Rotation;
				worldUnitCreateData.alwaysShow = false;
				WorldNpc worldNpc = AzurWorld.worldNpcMgr.CreateDynamicNpc(worldUnitCreateData);
				if (worldNpc == null)
				{
					MJLog.LogError("野外采集建筑创建NPC失败:野外建筑WorldMapId {0}  NPCWorldMapId {1}", WorldMapId, num, ELogModule.Home);
					return;
				}
				EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
				cacheNpcWorldUnit = worldNpc;
				cacheWorldMapData = data;
				hasCheckCreateNpc = true;
			}
		}
		else
		{
			hasCheckCreateNpc = true;
		}
	}

	private void CheckClearNpc()
	{
		if (hasCheckCreateNpc)
		{
			if (cacheNpcWorldUnit != null)
			{
				EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
				AzurWorld.worldNpcMgr.RemoveDynamicNpc(cacheNpcWorldUnit);
			}
			hasCheckCreateNpc = false;
		}
	}

	private void OnWorldObjChange(EWorldObjectEvent id, VarList args)
	{
		if (hasCheckCreateNpc && cacheNpcWorldUnit != null)
		{
			ulong num = args.GetUlong(0);
			args.GetInt(1);
			bool flag = args.GetBool(2);
			if ((num == cacheNpcWorldUnit.id) & flag)
			{
				HandleAfterEntityCreated();
			}
		}
	}

	private void HandleAfterEntityCreated()
	{
		WorldEntity instance = cacheNpcWorldUnit.GetInstance<WorldEntity>();
		if (instance == null)
		{
			return;
		}
		IReadOnlyList<int> commonTag = cacheWorldMapData.commonTag;
		instance.worldData.PropertyVariable.SetRuntimeData("STPCommonTagList", commonTag);
		IReadOnlyList<int> getInteractList = cacheWorldMapData.GetInteractList;
		if (getInteractList == null || getInteractList.Count <= 0)
		{
			return;
		}
		List<List<string>> retList = new List<List<string>>();
		cacheWorldMapData.interactOverrideParams.ToListList(ref retList);
		for (int i = 0; i < getInteractList.Count; i++)
		{
			int num = getInteractList.get_Item(i);
			TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(num);
			List<string> list = ((i < retList.Count) ? retList.get_Item(i) : null);
			int num2 = 0;
			if (data.interactAction < 10000 && list != null && list.Count > 1)
			{
				num2 = 1;
			}
			string param = ((list != null && list.Count > num2) ? list.get_Item(num2) : string.Empty);
			AzurWorld.InteractMgr.AddInteractByConfigId(instance.BindHandle, num, param);
		}
	}
}
