using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using AK.Wwise;
using Azur;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Pathfinding;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class BaseHomeBuild : IFrameUpdateable, IHomeAOI, IFrameUpdate, IComparable<IHomeAOI>, IHiZVisibility
{
	private const string PrefabPath = "Program/Home/pre_building.prefab";

	private const string PreChoiceGridPath = "Program/Home/pre_choice_item_grid.prefab";

	public HomeBuildBlock parent;

	public TDHomeObject TdObjConfig;

	public Vector2 gridPos;

	public uint rotId = uint.MaxValue;

	public HomeBuildLightGrid lightGrid;

	public Transform root;

	public Transform offsetNode;

	public Transform buildNode;

	protected Transform navcutNode;

	public Transform followUpgradeNode;

	public Transform followCenterNode;

	public Transform followMainUINode;

	public HomeBuildingEffect buildEffect;

	public Transform skillHitTarget;

	private int _buildEntityId;

	private GameObject m_BuildModelObject;

	private uint m_BuildInstanceId;

	private List<NavmeshCut> navcuts = new List<NavmeshCut>();

	private bool m_isEditing;

	private bool m_isUpgrade;

	public bool needSmoke;

	public uint guid;

	protected uint m_buildId;

	protected int m_buildLv = -1;

	private int m_plantId = -1;

	public bool IsCustomPosModel;

	private int m_TimerSelected;

	private string currBuildAnimName = "idle";

	private EAOIEntityType m_EntityType;

	private bool m_InEnter;

	private bool m_ExitEnter;

	private bool m_PriorityEnable;

	private HomeHiZBoundsCache m_HiZBoundsCache;

	private bool m_HiZBoundsInitialized;

	private Transform m_TranFx;

	private bool m_InitGetFx;

	private bool m_FxLayerHidden;

	private readonly Dictionary<GameObject, int> m_FxHiddenOriginLayers = new Dictionary<GameObject, int>();

	private readonly List<Light> m_FxHiddenLights = new List<Light>();

	private readonly List<Renderer> m_FxRenderers = new List<Renderer>(16);

	private readonly List<Light> m_FxLights = new List<Light>(8);

	public TDHomeBuilding tdBuildingConfig { get; protected set; }

	public uint gridId => HomeUtil.Pos2GridId(gridPos);

	public uint BlockGroupType { get; private set; }

	public uint BlockId { get; private set; }

	public EntityHandle buildEntityHandle { get; protected set; }

	public bool isValid { get; private set; }

	public int BuildEntityId
	{
		get
		{
			return _buildEntityId;
		}
		private set
		{
			_buildEntityId = value;
		}
	}

	public bool CanShowOutline { get; set; }

	public bool isEditing
	{
		get
		{
			return m_isEditing;
		}
		set
		{
			m_isEditing = value;
			if (!m_isEditing && guid != 0)
			{
				OnRefreshPlayerPos();
			}
			OnRefreshSelect();
		}
	}

	public EHomeBuildGroupType HomeBuildGroupType { get; set; }

	public WorldMapBuildType worldMapBuildType { get; set; }

	public uint buildId
	{
		get
		{
			return m_buildId;
		}
		set
		{
			bool flag = m_buildId != value;
			if (flag)
			{
				m_buildId = value;
				tdBuildingConfig = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId);
				if (tdBuildingConfig == null)
				{
					MJLog.LogError("建筑数据错误{0} 建筑id {1}", guid, (int)buildId);
					return;
				}
				HomeBuildGroupType = (EHomeBuildGroupType)tdBuildingConfig.groupId;
				worldMapBuildType = (WorldMapBuildType)TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(tdBuildingConfig.groupId).type;
			}
			int num = tdBuildingConfig.objId;
			HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(guid);
			bool flag2 = false;
			if (buildData != null && buildData.buildLevel != 0 && TDHomeTotemTable.GetTotemCfg(m_buildId, (int)buildData.buildLevel, out var cfg))
			{
				num = cfg.objId;
				flag2 = m_buildLv > 0 && m_buildLv != buildData.buildLevel;
				m_buildLv = (int)buildData.buildLevel;
			}
			int planBuildingObjectId = GetPlanBuildingObjectId();
			if (planBuildingObjectId > 0)
			{
				num = planBuildingObjectId;
			}
			if (!flag && TdObjConfig != null && TdObjConfig.id == num)
			{
				if ((guid != 0 && buildEffect != null) & flag2)
				{
					buildEffect.PlayUpgrade();
					AudioManager.Play("Play_SFX_System_UI_MyHome_TotemUpgrade");
				}
				if (guid == 0)
				{
					ResetWorkingEffects();
				}
			}
			else
			{
				_SetHomeObjectId((uint)num);
				_RefreshFunctionNodes();
			}
		}
	}

	public bool isVertical => rotId % 2 == 1;

	protected bool IsSelect => OnGetIsSelect();

	public int ObjectId { get; set; }

	public Vector3 Position => OnWorldPos();

	public Vector2Int CellPosition { get; set; }

	public bool IsInAOIRange { get; set; }

	public int LastUpdateFrame { get; set; }

	public IAOIHandler AOIHandler { get; set; }

	public float DistanceToPlayer { get; set; }

	public int MaxDistanceAOI { get; set; }

	public EAOILodLevel LodLevel { get; set; }

	public bool IsShowLog => GetStoreData().GetBuildType() == WorldMapBuildType.WmbtPetCanteen;

	public EAOIGroupType GroupType => OnGetAOIGroupType();

	public EAOIEntityType EntityType => GetEntityType();

	public bool m_HiZVisible { get; set; } = true;

	public bool HiZEnable
	{
		get
		{
			if (isValid && guid != 0 && BuildEntityId > 0 && !isEditing)
			{
				return IsInAOIRange;
			}
			return false;
		}
	}

	public HashSet<EEntityHideSource> VisibleEntities { get; } = new HashSet<EEntityHideSource>();

	public void UpdateCanShowOutline(bool newValue)
	{
		if (CanShowOutline != newValue)
		{
			CanShowOutline = newValue;
			OnRefreshSelect();
		}
	}

	public bool IsFieldBuild()
	{
		if (worldMapBuildType != WorldMapBuildType.WmbtFieldNew)
		{
			return worldMapBuildType == WorldMapBuildType.WmbtFieldNew2;
		}
		return true;
	}

	private int GetPlanBuildingObjectId()
	{
		if (worldMapBuildType != WorldMapBuildType.WmbtHomeCollect)
		{
			return 0;
		}
		uint num = 0u;
		if (guid != 0)
		{
			HomeCollectBuildData dataByBuildGuid = StoreManager.GetStore<HomeStore>().HomeCollectModule.GetDataByBuildGuid(guid);
			if (dataByBuildGuid != null)
			{
				num = dataByBuildGuid.PlanId;
			}
		}
		else
		{
			TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData((int)m_buildId);
			if (data.id != 0 && data.planID != null && data.planID.Count > 0)
			{
				num = (uint)data.planID.get_Item(0);
			}
		}
		if (num == 0)
		{
			return 0;
		}
		TDHomeBuildingCollectionplan data2 = TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetData((int)num);
		if (data2.id == 0)
		{
			return 0;
		}
		return data2.buildingObject;
	}

	public BaseHomeBuild(uint groupType, uint blockId)
	{
		BlockGroupType = groupType;
		BlockId = blockId;
		OnRefreshBuildBlock();
		isValid = true;
	}

	public bool IsExistBuild()
	{
		return guid != 0;
	}

	public bool IsPreBuild()
	{
		return guid == 0;
	}

	public void SetShow(bool state, bool isForce = false)
	{
		if (isEditing | isForce)
		{
			root.gameObject.SetActive(state);
		}
		if (state)
		{
			TrySetUsingBrgRender();
		}
		if (!state)
		{
			lightGrid?.SetState(EHomeBuildLightState.NONE);
		}
		if (buildId != 0)
		{
			OnUpdate();
		}
	}

	public virtual void Init()
	{
		root = PrefabManager.Instance.defaultLoader.Spawn("Program/Home/pre_building.prefab", AzurWorld.HomeMgr.BuildNode).transform;
		root.SetParent(AzurWorld.HomeMgr.BuildNode);
		root.Reset();
		buildEffect = root.GetComponent<HomeBuildingEffect>();
		offsetNode = root.Find("offset");
		buildNode = offsetNode.Find("build");
		skillHitTarget = offsetNode.Find("skillHitTarget");
		navcutNode = buildNode.Find("navcut");
		followUpgradeNode = buildNode.Find("followUpgradeNode");
		followCenterNode = buildNode.Find("followCenterNode");
		followMainUINode = buildNode.Find("followMainUINode");
		CanShowOutline = true;
	}

	public virtual void OnInitLoad()
	{
	}

	public bool IsReady()
	{
		if (BuildEntityId != 0)
		{
			return buildEntityHandle != null;
		}
		return true;
	}

	public virtual void OnUpdate()
	{
	}

	public virtual void OnRefreshSelect(float delay = -1f)
	{
		HomeObjectEntity homeObjectEntity = buildEntityHandle?.GetEntity<HomeObjectEntity>();
		if (homeObjectEntity == null)
		{
			return;
		}
		homeObjectEntity.SetFade(isEditing);
		if (m_TimerSelected <= 0 || !(delay <= 0f))
		{
			TimerMgr.instance.Stop(m_TimerSelected);
			if (delay > 0f && !isEditing && IsSelect)
			{
				m_TimerSelected = TimerMgr.instance.Once(OnCallBackRefreshSelect, delay, "HomeBuild RefreshSelect");
			}
			else
			{
				OnCallBackRefreshSelect(0f);
			}
		}
	}

	private void OnCallBackRefreshSelect(float time)
	{
		m_TimerSelected = 0;
		(buildEntityHandle?.GetEntity<HomeObjectEntity>())?.SetOutLine(IsSelect && !isEditing && !OnIsHadHideReason());
	}

	protected virtual bool OnGetIsSelect()
	{
		if (AzurWorld.HomeMgr.InteractModule.GetIsInteractingBuild(guid) && CanShowOutline)
		{
			return true;
		}
		return false;
	}

	public void Delete()
	{
		DeleteAsync().Forget();
	}

	private async UniTaskVoid DeleteAsync()
	{
		if (buildId == HomeConst.HomeBuildIdOfDryFarmLand)
		{
			PlaySmoke();
			await UniTask.Delay(200);
		}
		Dispose();
	}

	public virtual void Dispose()
	{
		if (!isValid)
		{
			return;
		}
		AzurWorld.HomeMgr.Dispatch(EHomeEvents.BeforeBaseHomeBuildRemoved, VarList.Get() < this);
		TimerMgr.instance.Stop(m_TimerSelected);
		m_TimerSelected = 0;
		PrefabManager.Instance.defaultLoader.Recycle(lightGrid.go);
		lightGrid = null;
		foreach (NavmeshCut navcut in navcuts)
		{
			UnityEngine.Object.Destroy(((Component)(object)navcut).gameObject);
		}
		navcuts.Clear();
		if (BuildEntityId != 0)
		{
			UnregisterHiZ();
			AzurWorld.HomeMgr.BuildModule.OnDelEntityId(BuildEntityId);
			EntityManager.RemoveEntityWithEntityId(BuildEntityId);
		}
		PrefabManager.Instance.defaultLoader.Recycle(root.gameObject);
		OnVisibleDispose();
		CancelBuild();
		BuildEntityId = 0;
		isValid = false;
	}

	public virtual void OnDelBuild(bool needDelay = false)
	{
		if (!needDelay)
		{
			Dispose();
		}
		else if (HomeUtil.IsFieldBuild((int)buildId))
		{
			PlaySmoke();
			TimerMgr.instance.Once((float deltaTime) =>
			{
				Dispose();
			}, 0.3f);
		}
		else
		{
			Dispose();
		}
	}

	public void CancelBuild()
	{
		OnRefreshSelect();
		OnRecoverCullGridPlant();
		TryRemoveBrgFromVisibleControl();
	}

	public virtual void RefreshBuildFromData()
	{
		if (isEditing)
		{
			return;
		}
		HomeBuildData storeData = GetStoreData();
		if (storeData != null)
		{
			uint blockGroupType = BlockGroupType;
			BlockGroupType = storeData.groupType;
			if (blockGroupType != BlockGroupType)
			{
				OnRefreshBuildBlock();
			}
			root.gameObject.name = "[Home-Build]-" + guid;
			buildId = storeData.buildId;
			SetLocate(HomeUtil.GridId2Pos(storeData.gridId), storeData.rot, force: false, isSeverData: true);
			_RefreshEntityState();
		}
	}

	public virtual void OnAddBuild()
	{
		PlayBuildDropVoice();
		if (guid != 0)
		{
			OnRefreshPlayerPos();
		}
	}

	private void PlayBuildDropVoice()
	{
		if (!GetStoreData().IsFieldBuild())
		{
			AudioManager.Play("Play_SFX_System_FB_Home_Building_Drop");
		}
	}

	public virtual void RefreshBuildState()
	{
		HomeBuildData storeData = GetStoreData();
		if (storeData != null)
		{
			SetLocate(HomeUtil.GridId2Pos(storeData.gridId), storeData.rot, force: true, isSeverData: true);
			_RefreshEntityState();
		}
	}

	public HomeBuildData GetStoreData()
	{
		return StoreManager.GetStore<HomeStore>().GetBuildData(guid);
	}

	public HomeBuildData GetHomeBuildData(bool hadDel = false)
	{
		if (hadDel)
		{
			return StoreManager.GetStore<HomeStore>().GetBuildDataWithDel(guid);
		}
		return StoreManager.GetStore<HomeStore>().GetBuildData(guid);
	}

	public int GetHomeBuildId()
	{
		return (int)GetHomeBuildData().buildId;
	}

	public Vector2 GetSize(uint? targetRot = null)
	{
		List<int> homeItemSize = TdObjConfig.homeItemSize;
		if (homeItemSize != null && homeItemSize.Count == 0)
		{
			return new Vector2(1f, 1f);
		}
		Vector2 result = new Vector2(TdObjConfig.homeItemSize.get_Item(0), TdObjConfig.homeItemSize.get_Item(1));
		bool flag = isVertical;
		if (targetRot.HasValue)
		{
			flag = targetRot.Value % 2 == 1;
		}
		if (!flag)
		{
			return result;
		}
		return new Vector2(result.y, result.x);
	}

	public Vector2 GetOffset()
	{
		Vector2 offSetPos = new Vector2(TdObjConfig.objOffset.get_Item(0), TdObjConfig.objOffset.get_Item(1));
		return GetOffsetRotId(offSetPos);
	}

	public Vector2 GetOffsetRotId(Vector2 offSetPos)
	{
		if (rotId == 1)
		{
			offSetPos = new Vector2(offSetPos.y, 0f - offSetPos.x);
		}
		else if (rotId == 2)
		{
			offSetPos = new Vector2(0f - offSetPos.x, 0f - offSetPos.y);
		}
		else if (rotId == 3)
		{
			offSetPos = new Vector2(0f - offSetPos.y, offSetPos.x);
		}
		return offSetPos;
	}

	public void GetGridInfo(out Vector2 gridPos, out Vector2 gridSize)
	{
		gridPos = this.gridPos;
		gridSize = GetSize();
	}

	public List<uint> GetGridIdList(ref List<uint> list, uint targetGridId = 0u, uint? targetRot = null)
	{
		Vector2 size = GetSize(targetRot);
		Vector2 vector = ((targetGridId == 0) ? gridPos : HomeUtil.GridId2Pos(targetGridId));
		int num = (int)vector.x;
		int num2 = (int)(vector.x + size.x);
		int num3 = (int)vector.y;
		int num4 = (int)(vector.y + size.y);
		for (int i = num; i < num2; i++)
		{
			for (int j = num3; j < num4; j++)
			{
				uint item = HomeUtil.Pos2GridId(i, j);
				list.Add(item);
			}
		}
		return list;
	}

	public List<uint> GetNearGridIdList(ref List<uint> list)
	{
		Vector2 size = GetSize();
		Vector2 vector = gridPos;
		int num = (int)vector.x - 1;
		int num2 = (int)(vector.x + size.x);
		int num3 = (int)vector.y - 1;
		int num4 = (int)(vector.y + size.y);
		for (int i = num; i <= num2; i++)
		{
			uint element = HomeUtil.Pos2GridId(i, num3);
			list.TryAdd(element);
			element = HomeUtil.Pos2GridId(i, num4);
			list.TryAdd(element);
		}
		for (int j = num3; j <= num4; j++)
		{
			uint element2 = HomeUtil.Pos2GridId(num, j);
			list.TryAdd(element2);
			element2 = HomeUtil.Pos2GridId(num2, j);
			list.TryAdd(element2);
		}
		return list;
	}

	public void GetGridFullInfo(out Vector2 gridPos, out Vector2 gridSize, out Vector2 petPos, out Vector2 petSize, out float rotY)
	{
		GetGridInfo(out gridPos, out gridSize);
		petPos = Vector2.zero;
		petSize = Vector2.zero;
		rotY = 0f;
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId);
		if (!(data != null))
		{
			return;
		}
		List<int> petAreaSize = TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(data.objId).petAreaSize;
		if (petAreaSize.Count >= 5)
		{
			rotY = petAreaSize.get_Item(4) + 90 * rotId;
			petSize = new Vector2(petAreaSize.get_Item(isVertical ? 1 : 0), petAreaSize.get_Item((!isVertical) ? 1 : 0));
			if (rotId == 0)
			{
				petPos = new Vector2(petAreaSize.get_Item(2), petAreaSize.get_Item(3));
			}
			else if (rotId == 1)
			{
				petPos = new Vector2(petAreaSize.get_Item(3), gridSize.y - (float)petAreaSize.get_Item(2) - (float)petAreaSize.get_Item(0));
			}
			else if (rotId == 2)
			{
				petPos = new Vector2(gridSize.x - (float)petAreaSize.get_Item(2) - (float)petAreaSize.get_Item(0), gridSize.y - (float)petAreaSize.get_Item(3) - (float)petAreaSize.get_Item(1));
			}
			else if (rotId == 3)
			{
				petPos = new Vector2(gridSize.x - (float)petAreaSize.get_Item(3) - (float)petAreaSize.get_Item(1), petAreaSize.get_Item(2));
			}
		}
	}

	public void SetLocate(Vector2 gridPos, uint rot, bool force = false, bool isSeverData = false)
	{
		try
		{
			BeforeSetLocate(gridPos, rot);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			MJLog.LogError("[家园建筑] BeforeSetLocate报错 程序继续进行", ELogModule.Home);
		}
		try
		{
			Vector2 vector = this.gridPos;
			uint lastRotId = rotId;
			this.gridPos = gridPos;
			root.position = AzurWorld.HomeMgr.BuildModule.GetWorldPosByGridPos(gridPos, BlockId);
			bool flag = rotId != rot || vector != this.gridPos;
			if (rotId != rot)
			{
				rotId = rot;
				_RefreshRotation();
			}
			if (force | flag)
			{
				OnSetBgrResource();
			}
			if (flag)
			{
				OnCullGridPlant();
				RefreshHomeModuleBuildGridInfo(HomeUtil.Pos2GridId(vector), lastRotId);
			}
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
			MJLog.LogError("[家园建筑] SetLocate报错 程序继续进行", ELogModule.Home);
		}
		try
		{
			AfterSetLocate();
		}
		catch (Exception exception3)
		{
			Debug.LogException(exception3);
			MJLog.LogError("[家园建筑] AfterSetLocate报错 程序继续进行", ELogModule.Home);
		}
	}

	protected virtual void BeforeSetLocate(Vector2 gridPos, uint rot)
	{
	}

	private void RefreshHomeModuleBuildGridInfo(uint lastGridId, uint lastRotId)
	{
		VarList varList = VarList.Get();
		varList.AddUint(guid);
		varList.AddUint(gridId);
		varList.AddUint(lastGridId);
		varList.AddUint(lastRotId);
		varList.AddUint(rotId);
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.BuildPosChange, varList);
	}

	protected virtual void AfterSetLocate()
	{
	}

	public void OnSetBgrResource()
	{
		if (buildEntityHandle?.GetEntity<HomeObjectEntity>() != null)
		{
			HomeObjectEntityBrgComponent addComponent = buildEntityHandle.GetEntity<HomeObjectEntity>().GetAddComponent<HomeObjectEntityBrgComponent>(buildEntityHandle);
			if (addComponent.HasBrgRenderer && addComponent.HasAdded2Brg)
			{
				addComponent.UpdateBrgPositionMatrix();
			}
		}
	}

	public virtual HomeBuildPutState GetPutState()
	{
		if (StoreManager.GetStore<HomeStore>().IsBuildingCountOutLimit(guid))
		{
			return HomeBuildPutState.COUNT_OUT_LIMIT;
		}
		GetGridInfo(out var vector, out var gridSize);
		for (int i = 0; (float)i < gridSize.x; i++)
		{
			for (int j = 0; (float)j < gridSize.y; j++)
			{
				uint num = HomeUtil.Pos2GridId(new Vector2(vector.x + (float)i, vector.y + (float)j));
				if (AzurWorld.HomeMgr.BuildModule.OnIsHadBuildByGridId(num, guid, GetStoreData()?.crop?.homeBuildCropNxNData.followedBuildGuidList))
				{
					return HomeBuildPutState.OVERLAP_BUILD;
				}
				if (AzurWorld.HomeMgr.BuildModule.OnCheckHasMine(num))
				{
					return HomeBuildPutState.OVERLAP_MINE;
				}
				if (!AzurWorld.HomeMgr.BuildModule.OnCheckIsCanEditGrid(num))
				{
					return HomeBuildPutState.OUT_OF_AREA;
				}
			}
		}
		return HomeBuildPutState.SUCCESS;
	}

	public void GetPetWorkPoint(HomePet petObj, out Vector3 resPos, out float resRotY)
	{
		if (TdObjConfig.GetSkillWorkParams().Count > 0 && petObj.handle != null)
		{
			HomePetEntity homePetEntity = petObj.handle.entity as HomePetEntity;
			Lens.Gameplay.UI.PetData storeData = petObj.storeData;
			uint capacityId = storeData.capacityId;
			Dictionary<int, int> homeSkillList = TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(storeData.configId).GetHomeSkillList();
			TDSkillsubLogic value = default;
			StateBakeAnimationConfig stateBakeAnimationConfig = null;
			if (homeSkillList.TryGetValue((int)capacityId, out var value2))
			{
				value = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(value2);
				if (value == null)
				{
					MJLog.LogError("技能 {0} 缺少 skillsublogic 配置", value2);
				}
				stateBakeAnimationConfig = homePetEntity.data.characterControlProperty.bakeAnimationConfig;
			}
			if (stateBakeAnimationConfig != null)
			{
				homePetEntity.data.characterControlProperty.bakeAnimationConfig.GetHomePetSKillInfo(value.petWorkPos, out var offset, out var rotY);
				resPos = skillHitTarget.localToWorldMatrix.MultiplyPoint3x4(offset);
				resRotY = skillHitTarget.eulerAngles.y + 180f + rotY;
				return;
			}
		}
		Vector3 position = root.position;
		GetGridFullInfo(out var _, out var _, out var petPos, out var petSize, out var rotY2);
		position.x = position.x + petPos.x + petSize.x / 2f;
		position.z = position.z + petPos.y + petSize.y / 2f;
		resPos = position;
		resRotY = rotY2;
	}

	public void OnUpdateGridShow()
	{
	}

	public void RefreshEditingLightGrid()
	{
		lightGrid.SetState((GetPutState() == HomeBuildPutState.SUCCESS) ? EHomeBuildLightState.GTEEN : EHomeBuildLightState.RED);
		if (lightGrid.go.activeSelf)
		{
			lightGrid.RefreshGridSize();
		}
	}

	public void RefreshSelectedCropBuildLightGrid()
	{
		if (IsFieldBuild())
		{
			lightGrid.RefreshNormalBuildGridSize();
			lightGrid.SetState(EHomeBuildLightState.YELLOW);
		}
	}

	public void RefreshOverlapWithEditingBuildLightGrid()
	{
		if (!IsFieldBuild())
		{
			lightGrid.RefreshGridSize();
			lightGrid.SetState(EHomeBuildLightState.RED);
		}
	}

	public void HideLightGrid()
	{
		lightGrid?.SetState(EHomeBuildLightState.NONE);
	}

	private void _RefreshRotation()
	{
		if (!(TdObjConfig == null))
		{
			Vector2 size = GetSize();
			offsetNode.localPosition = size.ToVector3XZ() / 2f;
			offsetNode.eulerAngles = Vector3.up * (rotId * 90);
		}
	}

	private void _RefreshNavcuts()
	{
		foreach (NavmeshCut navcut in navcuts)
		{
			((Behaviour)(object)navcut).enabled = false;
		}
		List<float> boxParams = TdObjConfig.GetBoxParams();
		for (int i = 0; i < boxParams.Count / 6; i++)
		{
			if (navcuts.Count < i + 1)
			{
				GameObject gameObject = new GameObject($"navcut_{i}");
				gameObject.transform.parent = navcutNode;
				gameObject.transform.Reset();
				NavmeshCut navmeshCut = gameObject.AddComponent<NavmeshCut>();
				navmeshCut.useRotationAndScale = true;
				navcuts.Add(navmeshCut);
			}
			((Behaviour)(object)navcuts.get_Item(i)).enabled = true;
			navcuts.get_Item(i).rectangleSize = new Vector2(boxParams.get_Item(i * 6), boxParams.get_Item(i * 6 + 2));
			Vector3 center = new Vector3(boxParams.get_Item(i * 6 + 3), 0f, boxParams.get_Item(i * 6 + 5));
			navcuts.get_Item(i).center = center;
		}
	}

	private void _RefreshFunctionNodes()
	{
		List<float> boxParams = TdObjConfig.GetBoxParams();
		List<float> lensParams = TdObjConfig.GetLensParams();
		List<float> mainUIFocusTransParams = TdObjConfig.GetMainUIFocusTransParams();
		if (lensParams.Count >= 3)
		{
			followUpgradeNode.localPosition = new Vector3(lensParams.get_Item(0), lensParams.get_Item(1), lensParams.get_Item(2));
		}
		else if (boxParams.Count >= 6)
		{
			followUpgradeNode.localPosition = new Vector3(boxParams.get_Item(3), boxParams.get_Item(4), boxParams.get_Item(2) / 2f + boxParams.get_Item(5));
		}
		if (boxParams.Count >= 6)
		{
			followCenterNode.localPosition = new Vector3(boxParams.get_Item(3), boxParams.get_Item(4), boxParams.get_Item(2) / 2f + boxParams.get_Item(5));
		}
		if (lensParams.Count >= 6)
		{
			followUpgradeNode.localEulerAngles = new Vector3(lensParams.get_Item(4), lensParams.get_Item(5), 0f);
		}
		if (mainUIFocusTransParams.Count >= 3)
		{
			followMainUINode.localPosition = new Vector3(mainUIFocusTransParams.get_Item(0), mainUIFocusTransParams.get_Item(1), mainUIFocusTransParams.get_Item(2));
		}
		if (mainUIFocusTransParams.Count >= 6)
		{
			followMainUINode.localEulerAngles = new Vector3(mainUIFocusTransParams.get_Item(4), mainUIFocusTransParams.get_Item(5), mainUIFocusTransParams.get_Item(3));
		}
		List<float> skillWorkParams = TdObjConfig.GetSkillWorkParams();
		if (skillWorkParams.Count > 0)
		{
			skillHitTarget.localPosition = new Vector3(skillWorkParams.get_Item(0), 0f, skillWorkParams.get_Item(1));
			skillHitTarget.localEulerAngles = new Vector3(0f, skillWorkParams.get_Item(2), 0f);
		}
	}

	private void _SetHomeObjectId(uint objConfigId)
	{
		TdObjConfig = TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData((int)objConfigId);
		_RefreshRotation();
		m_isUpgrade = false;
		if (BuildEntityId != 0)
		{
			UnregisterHiZ();
			if (guid != 0)
			{
				m_isUpgrade = true;
			}
			AzurWorld.HomeMgr.BuildModule.OnDelEntityId(BuildEntityId);
			EntityManager.RemoveEntityWithEntityId(BuildEntityId);
			BuildEntityId = 0;
			buildEntityHandle = null;
		}
		Vector2 vector = new Vector2(TdObjConfig.objOffset.get_Item(0), TdObjConfig.objOffset.get_Item(1));
		buildNode.localPosition = new Vector3(vector.x, 0f, vector.y);
		EntityManager.CreateHomeObjectEntity((int)objConfigId, (int entityId) =>
		{
			BuildEntityId = entityId;
			AzurWorld.HomeMgr.BuildModule.OnAddEntityIdWithBuildGuid(BuildEntityId, guid);
		}, _OnEntityCreate);
	}

	protected virtual void _OnEntityCreate(EntityHandle handle)
	{
		if (BuildEntityId > 0)
		{
			buildEntityHandle = handle;
			HomeObjectEntity entity = buildEntityHandle.GetEntity<HomeObjectEntity>();
			entity.AddComponent<HomeObjectEntityBrgComponent>(buildEntityHandle);
			buildEntityHandle.entity.transform.SetParent(buildNode);
			buildEntityHandle.entity.transform.GetRawTransform().Reset();
			entity.homeObjectData.SetHomeBuildGuid(guid);
			HomeObjectEntityBrgComponent addComponent = entity.GetAddComponent<HomeObjectEntityBrgComponent>(buildEntityHandle);
			_AddCustomComponent(buildEntityHandle, entity);
			entity.GetAddComponent<HomeObjectEntityEffectComponent>(buildEntityHandle);
			OnBuildLodLevelChanged(EAOILodLevel.None, LodLevel);
			addComponent.SetUsingBrgRenderer(immediately: true);
			if (guid == 0)
			{
				buildEntityHandle.GetEntity<HomeObjectEntity>().Transmit(ETransmitType.HideAllHud, null);
			}
			ResetWorkingEffects();
			if (needSmoke)
			{
				PlaySmoke();
				needSmoke = false;
			}
			if (m_isUpgrade)
			{
				buildEffect.PlayUpgrade();
				AudioManager.Play("Play_SFX_System_UI_MyHome_TotemUpgrade");
			}
			_RefreshEntityState();
			OnRefreshSelect(addComponent.HasAdded2Brg ? 0.4f : 0f);
			BuildEntityId = buildEntityHandle.entity.data.entityId;
			RegisterHiZ();
			OnSetHomeEntityVisible(isEditing || IsInAOIRange, EEntityHideSource.HomeNineAOI, immediately: true);
		}
	}

	private void ResetWorkingEffects()
	{
		if (guid != 0)
		{
			HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(guid);
			if (buildData != null && buildData.petGuid != 0L && buildData.IsProducting())
			{
				return;
			}
		}
		HideFxChildren();
	}

	protected virtual void _AddCustomComponent(EntityHandle handle, HomeObjectEntity entity)
	{
	}

	public void SetCurrBuildAnim(string animName)
	{
		currBuildAnimName = animName;
	}

	public void _RefreshEntityState()
	{
		if (buildEntityHandle?.entity != null && !(currBuildAnimName == "idle"))
		{
			HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(guid);
			if (buildData == null || buildData.petGuid == 0L || !buildData.IsProducting())
			{
				PlayMontageTransmitArgs playMontageTransmitArgs = ClassManager.Get<PlayMontageTransmitArgs>();
				playMontageTransmitArgs.stopAll = true;
				playMontageTransmitArgs.animName = "idle";
				SetCurrBuildAnim(playMontageTransmitArgs.animName);
				buildEntityHandle.entity.Transmit(ETransmitType.PlayMontage, playMontageTransmitArgs);
				playMontageTransmitArgs.Free();
			}
		}
	}

	public void PlaySmoke()
	{
		Vector2 size = GetSize();
		buildEffect.PlaySmoke((int)size.x, (int)size.y);
	}

	protected void OnCullGridPlant(bool isFore = true)
	{
		if (isFore || m_plantId <= 0)
		{
			OnRecoverCullGridPlant();
			List<float> grassEraseSize = TdObjConfig.grassEraseSize;
			float x = 0f;
			float z = 0f;
			float x2 = 0f;
			float y = 0f;
			if (grassEraseSize != null && grassEraseSize.Count >= 4)
			{
				x = grassEraseSize.get_Item(isVertical ? 1 : 0);
				z = grassEraseSize.get_Item((!isVertical) ? 1 : 0);
				x2 = grassEraseSize.get_Item(2);
				y = grassEraseSize.get_Item(3);
			}
			Vector2 size = GetSize();
			Vector2 offsetRotId = GetOffsetRotId(new Vector2(x2, y));
			Vector3 center = new Vector3(gridPos.x + size.x / 2f + offsetRotId.x, offsetNode.position.y, gridPos.y + size.y / 2f + offsetRotId.y);
			Bounds bounds = new Bounds
			{
				center = center,
				size = new Vector3(x, 1f, z)
			};
			m_plantId = WorldSceneManager.RegisterPlantCullingBounds(bounds);
		}
	}

	protected void OnRecoverCullGridPlant()
	{
		if (m_plantId >= 0)
		{
			WorldSceneManager.UnRegisterPlantCullingBounds(m_plantId);
			m_plantId = -1;
		}
	}

	public void TrySetUsingBrgRender(bool immediately = true)
	{
		if (AzurShell.openBRG && buildEntityHandle?.GetEntity<HomeObjectEntity>() != null)
		{
			HomeObjectEntityBrgComponent homeObjectEntityBrgComponent = buildEntityHandle?.GetEntity<HomeObjectEntity>()?.GetAddComponent<HomeObjectEntityBrgComponent>(buildEntityHandle);
			if (homeObjectEntityBrgComponent != null && homeObjectEntityBrgComponent.HasBrgRenderer)
			{
				homeObjectEntityBrgComponent.SetUsingBrgRenderer(immediately);
			}
		}
	}

	public void TryRemoveBrgFromVisibleControl(bool immediately = true)
	{
		HomeObjectEntityBrgComponent homeObjectEntityBrgComponent = buildEntityHandle?.GetEntity<HomeObjectEntity>()?.GetComponent<HomeObjectEntityBrgComponent>();
		if (homeObjectEntityBrgComponent != null && homeObjectEntityBrgComponent.HasAdded2Brg)
		{
			homeObjectEntityBrgComponent.TryRemoveBrgFromVisibleControl(immediately);
		}
	}

	public void OnSetEditorBuildEntityActive(bool active)
	{
		buildEntityHandle?.entity?.transform.gameObject.SetActive(active);
	}

	public void OnUpdateSingle()
	{
		OnUpdate();
	}

	private void OnRefreshPlayerPos()
	{
		if (tdBuildingConfig == null || !tdBuildingConfig.isPopout)
		{
			return;
		}
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			int num = (isVertical ? tdBuildingConfig.popoutSize.SafeGetData(1) : tdBuildingConfig.popoutSize.SafeGetData(0));
			int num2 = (isVertical ? tdBuildingConfig.popoutSize.SafeGetData(0) : tdBuildingConfig.popoutSize.SafeGetData(1));
			Vector2 offset = GetOffset();
			Vector2 size = GetSize();
			Vector2 vector = new Vector2(gridPos.x + size.x / 2f + offset.x, gridPos.y + size.y / 2f + offset.y);
			if (HomeUtil.TryFindRectExitPosition(new Rect(vector.x - (float)num * 0.5f, vector.y - (float)num2 * 0.5f, num, num2), out var targetPosition))
			{
				aliveEntity.SetPosition(targetPosition);
			}
		}
	}

	public virtual EHomeBuildType OnGetHomeBuildType()
	{
		WorldMapBuildType? worldMapBuildType = GetStoreData()?.GetBuildType();
		if (!worldMapBuildType.HasValue || worldMapBuildType != WorldMapBuildType.WmbtDecorate)
		{
			return EHomeBuildType.PRODUCT;
		}
		return EHomeBuildType.DECORATE;
	}

	public void OnRefreshBuildBlock()
	{
		HomeBuildBlock homeBuildBlock = AzurWorld.HomeMgr.BlockModule.OnGetBlockByType(BlockGroupType, BlockId);
		if (parent == null || homeBuildBlock.blockId != parent.blockId)
		{
			parent = homeBuildBlock;
			if (lightGrid != null)
			{
				PrefabManager.Instance.defaultLoader.Recycle(lightGrid.go);
				lightGrid = null;
			}
			GameObject go = PrefabManager.Instance.defaultLoader.Spawn("Program/Home/pre_choice_item_grid.prefab", parent.gridViewRoot);
			lightGrid = new HomeBuildLightGrid(go, this);
			lightGrid.go.transform.SetParent(parent.gridViewRoot);
			lightGrid.go.transform.Reset();
		}
	}

	public Vector3 OnWorldPos()
	{
		return AzurWorld.HomeMgr.BuildModule.GetWorldPosByGridId(gridId, BlockId);
	}

	public bool OnIsHadBuild()
	{
		return buildNode != null;
	}

	public Vector3 OnGetBuildPos()
	{
		return buildNode?.position ?? Vector3.zero;
	}

	public GameObject OnGetBuildNode()
	{
		return buildNode?.gameObject;
	}

	public GameObject OnGetInteractionNode()
	{
		return buildNode?.gameObject;
	}

	protected virtual void OnSetEntityUpdatePriority(bool priorityEnable)
	{
		buildEntityHandle?.GetEntity<HomeObjectEntity>()?.SetUpdatePriority(priorityEnable);
	}

	public virtual void OnSetHomeEntityVisible(bool visible, EEntityHideSource hideSource, bool immediately)
	{
		if (isEditing || BuildEntityId <= 0 || buildEntityHandle?.GetEntity<HomeObjectEntity>() == null)
		{
			return;
		}
		if (HomeBuildGroupType == EHomeBuildGroupType.Order)
		{
			AzurWorld.HomeMgr.BuildingNPCModule.SetVisible(visible, hideSource);
		}
		HomeObjectEntityBrgComponent component = buildEntityHandle.GetEntity<HomeObjectEntity>().GetComponent<HomeObjectEntityBrgComponent>();
		if (component != null && component.HasBrgRenderer)
		{
			if (component.HasAdded2Brg)
			{
				component.OnSetBrgVisible(visible, immediately, hideSource);
			}
			return;
		}
		AzurWorld.visbleMgr.SetHomeEntityVisible(visible, BuildEntityId, hideSource);
		OnReasonOfSetter(visible, hideSource);
		if (IsSelect)
		{
			OnRefreshSelect();
		}
		OnSetModelFxEnable();
	}

	public virtual void OnRefreshEffect()
	{
		(buildEntityHandle?.GetEntity<HomeObjectEntity>()?.GetComponent<HomeObjectEntityEffectComponent>())?.OnRefreshEffectModel();
	}

	public virtual EAOIGroupType OnGetAOIGroupType()
	{
		return EAOIGroupType.Building;
	}

	private EAOIEntityType GetEntityType()
	{
		if (m_EntityType != EAOIEntityType.NONE)
		{
			return m_EntityType;
		}
		switch (OnGetHomeBuildType())
		{
		case EHomeBuildType.PRODUCT:
			m_EntityType = EAOIEntityType.ProductionBuilding;
			break;
		case EHomeBuildType.DECORATE:
			m_EntityType = EAOIEntityType.DecorationBuilding;
			break;
		case EHomeBuildType.CROP:
			m_EntityType = EAOIEntityType.Plant;
			break;
		}
		return m_EntityType;
	}

	public void OnInitAOIRange()
	{
	}

	public void OnEnterAOIRange()
	{
		if (BuildEntityId >= 0 && !m_InEnter)
		{
			m_InEnter = true;
			m_ExitEnter = false;
			OnSetHomeEntityVisible(visible: true, EEntityHideSource.HomeNineAOI, immediately: false);
			OnCullGridPlant(isFore: false);
		}
	}

	public void OnExitAOIRange()
	{
		if (BuildEntityId >= 0 && !m_ExitEnter)
		{
			m_ExitEnter = true;
			m_InEnter = false;
			OnSetHomeEntityVisible(visible: false, EEntityHideSource.HomeNineAOI, immediately: false);
			OnSetUpdatePriority(priorityEnable: false);
			OnRecoverCullGridPlant();
		}
	}

	public void OnCellChanged(Vector2Int oldCell, Vector2Int newCell)
	{
	}

	public void OnLodLevelChanged(EAOILodLevel oldLod, EAOILodLevel newLod)
	{
		OnBuildLodLevelChanged(oldLod, newLod);
	}

	protected virtual void OnBuildLodLevelChanged(EAOILodLevel oldLod, EAOILodLevel newLod)
	{
		if (buildEntityHandle != null)
		{
			buildEntityHandle.GetEntity<HomeObjectEntity>()?.GetComponent<HomeObjectEntityEffectComponent>()?.OnChangeEffectModel(newLod);
		}
	}

	public void UpdateFrame(int frameIndex)
	{
		if (m_InEnter && AOIHandler != null)
		{
			Vector2Int playerCellPosition = AOIHandler.GetPlayerCellPosition();
			int a = Mathf.Abs(CellPosition.x - playerCellPosition.x);
			int b = Mathf.Abs(CellPosition.y - playerCellPosition.y);
			int num = Mathf.Max(a, b);
			bool flag = false;
			OnSetUpdatePriority(LodLevel switch
			{
				EAOILodLevel.High => true, 
				EAOILodLevel.Medium => num <= 5, 
				EAOILodLevel.Low => false, 
				_ => false, 
			}, forceUpdate: false);
		}
	}

	protected void OnSetUpdatePriority(bool priorityEnable, bool forceUpdate = true)
	{
		if ((priorityEnable != m_PriorityEnable) | forceUpdate)
		{
			m_PriorityEnable = priorityEnable;
			OnSetEntityUpdatePriority(priorityEnable);
		}
	}

	public int CompareTo(IHomeAOI other)
	{
		return DistanceToPlayer.CompareTo(other.DistanceToPlayer);
	}

	public string GetAOIDebugInfo()
	{
		return $"[Build AOI] ObjectId={ObjectId}, EntityId={BuildEntityId}\n" + $"  GroupType={GroupType}, EntityType={EntityType}\n" + $"  Position={Position}, Cell={CellPosition}\n" + $"  InAOI={IsInAOIRange}, LOD={LodLevel}\n" + $"  Distance={Mathf.Sqrt(DistanceToPlayer):F2}m\n" + $"  Priority={m_PriorityEnable}";
	}

	public void ForceRefreshAOIStatus()
	{
		if (AOIHandler != null && IsInAOIRange)
		{
			Vector2Int playerCellPosition = AOIHandler.GetPlayerCellPosition();
			int num = CellPosition.x - playerCellPosition.x;
			int num2 = CellPosition.y - playerCellPosition.y;
			DistanceToPlayer = num * num + num2 * num2;
		}
	}

	private void RegisterHiZ()
	{
		if (BuildEntityId > 0 && !(TdObjConfig == null) && guid != 0)
		{
			InitHiZBounds();
			AzurWorld.HomeMgr.HiZModule.Register(BuildEntityId, this);
		}
	}

	private void UnregisterHiZ()
	{
		((IHiZVisibility)this).UpdateHiZVisibility(true, true);
		if (BuildEntityId > 0)
		{
			AzurWorld.HomeMgr?.HiZModule?.Unregister(BuildEntityId);
		}
		ResetHiZ();
	}

	private void ResetHiZ()
	{
		m_HiZBoundsCache.Reset();
		m_HiZBoundsInitialized = false;
		m_HiZVisible = true;
	}

	private void InitHiZBounds()
	{
		m_HiZBoundsCache.BoundsOS = HomeObjectHiZBoundsUtil.BuildBoundsOS(TdObjConfig);
		m_HiZBoundsCache.Invalidate();
		m_HiZBoundsInitialized = true;
	}

	public Bounds GetBoundsWS()
	{
		if (!m_HiZBoundsInitialized)
		{
			InitHiZBounds();
		}
		Transform transform = buildEntityHandle?.entity?.transform?.GetRawTransform();
		if (!(transform != null))
		{
			return default;
		}
		return m_HiZBoundsCache.GetBoundsWS(transform);
	}

	public void OnHiZVisibilityChanged(bool visible)
	{
		OnSetHomeEntityVisible(visible, EEntityHideSource.HomeHiZ, immediately: true);
	}

	protected void OnReasonOfSetter(bool isShow, EEntityHideSource reason)
	{
		if (isShow)
		{
			VisibleEntities.Remove(reason);
		}
		else
		{
			VisibleEntities.Add(reason);
		}
	}

	protected bool OnIsHadHideReason()
	{
		return VisibleEntities.Count > 0;
	}

	protected void OnVisibleDispose()
	{
		VisibleEntities.Clear();
		m_TranFx = null;
		m_InitGetFx = false;
		m_FxLayerHidden = false;
		m_FxHiddenOriginLayers.Clear();
		m_FxHiddenLights.Clear();
		m_FxRenderers.Clear();
		m_FxLights.Clear();
	}

	private void OnSetModelFxEnable()
	{
		if (buildEntityHandle != null && (!m_InitGetFx || m_TranFx == null))
		{
			m_InitGetFx = true;
			m_TranFx = buildEntityHandle.entity.transform.GetRawTransform().Find("fx")?.transform;
			m_FxLayerHidden = false;
			m_FxHiddenOriginLayers.Clear();
			m_FxHiddenLights.Clear();
		}
		if (m_TranFx == null)
		{
			return;
		}
		bool flag = OnIsHadHideReason();
		if (flag)
		{
			m_TranFx.GetComponentsInChildren(includeInactive: true, m_FxRenderers);
			for (int i = 0; i < m_FxRenderers.Count; i++)
			{
				GameObject gameObject = m_FxRenderers.get_Item(i).gameObject;
				if (gameObject.layer != 13)
				{
					m_FxHiddenOriginLayers.set_Item(gameObject, gameObject.layer);
					gameObject.layer = 13;
				}
			}
			m_FxRenderers.Clear();
			m_TranFx.GetComponentsInChildren(includeInactive: true, m_FxLights);
			for (int j = 0; j < m_FxLights.Count; j++)
			{
				if (m_FxLights.get_Item(j).enabled)
				{
					m_FxLights.get_Item(j).enabled = false;
					m_FxHiddenLights.Add(m_FxLights.get_Item(j));
				}
			}
			m_FxLights.Clear();
		}
		else if (m_FxLayerHidden)
		{
			foreach (KeyValuePair<GameObject, int> fxHiddenOriginLayer in m_FxHiddenOriginLayers)
			{
				GameObject key = fxHiddenOriginLayer.Key;
				if (key != null && key.layer == 13)
				{
					key.layer = fxHiddenOriginLayer.Value;
				}
			}
			m_FxHiddenOriginLayers.Clear();
			for (int k = 0; k < m_FxHiddenLights.Count; k++)
			{
				if (m_FxHiddenLights.get_Item(k) != null)
				{
					m_FxHiddenLights.get_Item(k).enabled = true;
				}
			}
			m_FxHiddenLights.Clear();
		}
		m_FxLayerHidden = flag;
	}

	private void HideFxChildren()
	{
		if (buildEntityHandle?.entity == null)
		{
			return;
		}
		Transform transform = buildEntityHandle.entity.transform.GetRawTransform().Find("fx");
		if ((bool)transform)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
	}
}
