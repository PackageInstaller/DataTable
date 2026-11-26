using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.STP;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_Dorm : BaseHomeModule
{
	public const int HOME_DORM_VISIT_HERO_WORLD_INTERACT_CONFIG_ID = 117;

	private Dictionary<int, WorldNpc> m_dormRole = new Dictionary<int, WorldNpc>();

	private Dictionary<ulong, int> m_roleUnit = new Dictionary<ulong, int>();

	private Dictionary<int, IHomeAOI> m_roleAoi = new Dictionary<int, IHomeAOI>();

	private int m_homeStrollRoleNumLimit = TDGameTable.GetDataByDefaultInt("HOME_DORM_OUTDOORHERO_LIMIT", 1);

	public bool IsEnterHomeFromDorm;

	private int m_setPlayerAndCameraTimerId = -1;

	private HomeStore homeStore => StoreManager.GetStore<HomeStore>();

	protected override string MODULE_NAME => "Dorm";

	public Dictionary<int, WorldNpc> HomeStrollRoleDic => m_dormRole;

	public HashSet<int> taskNpcSpawnerIdSet { get; private set; } = new HashSet<int>();

	protected override void OnInitialize()
	{
	}

	protected override void OnInitHomeScene()
	{
		base.OnInitHomeScene();
	}

	protected override void OnEnterHomeScene()
	{
		InitTaskNpcInfo();
		_RefreshAllHomeStrollRole();
		if (IsEnterHomeFromDorm)
		{
			SetPlayerAndCameraOnEnterHomeScene();
		}
	}

	protected override void OnExitHomeScene()
	{
		_DisposeDorm();
		base.OnExitHomeScene();
	}

	protected override void OnUpdate(float deltaTime)
	{
		_ = InHomeScene;
	}

	protected override void OnDispose()
	{
	}

	protected override void OnRegisterEvents()
	{
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNpcOccupyOver, OnTaskNpcOccupyOver);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNpcRemoveOver, OnTaskNpcRemoveOver);
	}

	protected override void OnUnregisterEvents()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNpcOccupyOver, OnTaskNpcOccupyOver);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNpcRemoveOver, OnTaskNpcRemoveOver);
	}

	protected override void OnRegisterSceneEvents()
	{
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnEventMessageBuildSync);
	}

	protected override void OnUnregisterSceneEvents()
	{
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnEventMessageBuildSync);
	}

	public void RequestEnterHomeDorm(uint buildGuid, ulong heroId, bool isInHomeDorm)
	{
		CSHomeDormEnter cSHomeDormEnter = ProtoFactory.Get<CSHomeDormEnter>();
		cSHomeDormEnter.heroId = heroId;
		cSHomeDormEnter.buildGuid = buildGuid;
		cSHomeDormEnter.isChange = isInHomeDorm;
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeDormEnter, cSHomeDormEnter);
	}

	private void _DisposeDorm()
	{
		_DestroyAllHomeStrollRole();
		DisposeTaskNpcInfo();
	}

	public int GetLoadCount()
	{
		return 0;
	}

	private void _OnEventMessageHomeBuildSync(EHomeStoreEvent id, VarList args)
	{
	}

	private void _RefreshAllHomeStrollRole()
	{
		DataConst.tempListInt.Clear();
		Dictionary<ulong, Azur.Gameplay.PlayerModule.HeroData> normalHero = AzurWorld.heroMgr.GetNormalHero();
		HashSet<ulong> allInDormHeroGuidSet = GetAllInDormHeroGuidSet();
		foreach (KeyValuePair<ulong, Azur.Gameplay.PlayerModule.HeroData> item in normalHero)
		{
			Azur.Gameplay.PlayerModule.HeroData value = item.Value;
			TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(value.configId);
			if (!(data == null))
			{
				int heroSpawnerId = data.heroSpawnerId;
				if (value.guid != AzurWorld.heroMgr.GetDefaultHeroGuid() && !allInDormHeroGuidSet.Contains(value.guid) && !taskNpcSpawnerIdSet.Contains(heroSpawnerId))
				{
					DataConst.tempListInt.Add(value.configId);
				}
			}
		}
		if (DataConst.tempListInt.Count == 0)
		{
			return;
		}
		for (int num = DataConst.tempListInt.Count - 1; num > 0; num--)
		{
			int index = Random.Range(0, num + 1);
			int value2 = DataConst.tempListInt.get_Item(num);
			DataConst.tempListInt.set_Item(num, DataConst.tempListInt.get_Item(index));
			DataConst.tempListInt.set_Item(index, value2);
		}
		for (int i = 0; i < DataConst.tempListInt.Count; i++)
		{
			int num2 = DataConst.tempListInt.get_Item(i);
			if (m_dormRole.Count >= m_homeStrollRoleNumLimit)
			{
				break;
			}
			TDHomeDormScene data2 = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(num2);
			if (!(data2 == null))
			{
				int inSquareWeight = data2.inSquareWeight;
				int inDormWeight = data2.inDormWeight;
				int num3 = inSquareWeight + inDormWeight;
				if (Random.Range(0, num3 + 1) <= inDormWeight)
				{
					_CreateHomeStrollRoleByRoleId(num2);
				}
			}
		}
		DataConst.tempListInt.Clear();
		AzurWorld.HomeMgr.Dispatch(EHomeEvents.RefreshAllHomeStrollRole);
	}

	private void _DestroyAllHomeStrollRole()
	{
		if (m_dormRole.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, WorldNpc> item in m_dormRole)
		{
			AzurWorld.worldNpcMgr.RemoveDynamicNpc(item.Value);
			if (m_roleAoi.TryGetValue(item.Key, out var value))
			{
				AzurWorld.HomeMgr.GroupAOIModule.UnregisterObject(value);
			}
		}
		m_dormRole.Clear();
		m_roleUnit.Clear();
		m_roleAoi.Clear();
	}

	private void RemoveSingleHomeStrollRoll(int heroId)
	{
		if (m_dormRole.Count != 0 && m_dormRole.TryGetValue(heroId, out var value))
		{
			AzurWorld.worldUnitMgr.DestroyWorldUnit(value, immediately: true);
			if (m_roleAoi.TryGetValue(heroId, out var value2))
			{
				AzurWorld.HomeMgr.GroupAOIModule.UnregisterObject(value2);
				m_roleAoi.Remove(heroId);
			}
			if (m_roleUnit.TryGetValue(value.id, out var _))
			{
				m_roleUnit.Remove(value.id);
			}
			m_dormRole.Remove(heroId);
		}
	}

	private void _CreateHomeStrollRoleByRoleId(int roleId)
	{
		if (m_dormRole.ContainsKey(roleId))
		{
			return;
		}
		TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(roleId);
		if (data == null)
		{
			return;
		}
		List<STPUnit> list = AzurCollectionPool<List<STPUnit>, STPUnit>.Get();
		list.Clear();
		AzurWorld.STPMgr.GetFilterSTPObjects(data.OnGetCommonSTPTagList(), list);
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.heroSpawnerId);
		if (!(data2 == null))
		{
			WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
			worldUnitCreateData.worldmapId = 0;
			worldUnitCreateData.spawnerId = data2.id;
			int aiId = 0;
			int fsmId = 0;
			if (data.outdoorBehavior.Count > 0)
			{
				int index = Random.Range(0, data.outdoorBehavior.Count);
				List<int> list2 = data.outdoorBehavior.get_Item(index);
				aiId = list2.get_Item(0);
				fsmId = list2.get_Item(1);
			}
			worldUnitCreateData.aiId = aiId;
			worldUnitCreateData.fsmId = fsmId;
			worldUnitCreateData.blueprintId = 0;
			if (list.Count > 0)
			{
				int num = RandomUtility.Range(0, list.Count - 1);
				num = ((num >= list.Count) ? (list.Count - 1) : num);
				STPUnit sTPUnit = list.get_Item(num);
				worldUnitCreateData.pos = sTPUnit.Position;
				worldUnitCreateData.rot = sTPUnit.Rotation;
			}
			else
			{
				float num2 = Random.Range(0, 10);
				float num3 = Random.Range(0, 10);
				worldUnitCreateData.pos = new Vector3(-60.24f + num2, 100.1839f, -5.56f + num3);
			}
			worldUnitCreateData.alwaysShow = true;
			WorldNpc worldNpc = AzurWorld.worldNpcMgr.CreateDynamicNpc(worldUnitCreateData);
			if (worldNpc != null)
			{
				m_roleUnit.Add(worldNpc.id, roleId);
				worldNpc.AddComponent<HomeStrollRoleInteractComponent>().Populate(roleId);
				worldNpc.AddComponent<HomeRoleDailyTopicComponent>().Populate(roleId);
				m_dormRole.Add(roleId, worldNpc);
			}
		}
	}

	private void OnWorldObjChange(EWorldObjectEvent id, VarList args)
	{
		ulong num = args.GetUlong(0);
		args.GetInt(1);
		if (!args.GetBool(2) || !m_roleUnit.TryGetValue(num, out var value))
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(num);
		WorldEntity worldEntity = worldUnit?.GetInstance<WorldEntity>();
		if (worldEntity != null)
		{
			TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(value);
			if (data != null)
			{
				IReadOnlyList<int> value2 = data.OnGetCommonSTPTagList();
				worldEntity.worldData.PropertyVariable.SetRuntimeData("STPCommonTagList", value2);
			}
			m_roleUnit.Remove(num);
			if (m_roleUnit.Count == 0)
			{
				EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
			}
			DormHomeRole<WorldUnit> dormHomeRole = new DormHomeRole<WorldUnit>(worldUnit);
			AzurWorld.HomeMgr.GroupAOIModule.RegisterObject(dormHomeRole);
			m_roleAoi.Add(value, dormHomeRole);
		}
	}

	public bool CheckHeroIsStrollingInHome(ulong heroGuid)
	{
		int configId = AzurWorld.heroMgr.GetHero(heroGuid).configId;
		if (m_dormRole.ContainsKey(configId))
		{
			return true;
		}
		return false;
	}

	public bool CheckHeroIsStrollingInHome(int roleId)
	{
		if (m_dormRole.ContainsKey(roleId))
		{
			return true;
		}
		return false;
	}

	public T GetWorldMapUnit<T>(int objId) where T : WorldUnit
	{
		return m_dormRole.GetValueOrDefault(objId) as T;
	}

	public void OnRefreshAllNPCEntity()
	{
		Dictionary<int, WorldNpc> dormRole = m_dormRole;
		if (dormRole != null && dormRole.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, WorldNpc> item in m_dormRole)
		{
			item.Value.GetInstance<WorldEntity>()?.AsyncGroundCheck();
		}
	}

	public void OnExitDorm()
	{
		IsEnterHomeFromDorm = true;
	}

	private void SetPlayerAndCameraOnEnterHomeScene()
	{
		uint preVisitBuildGuid = AzurWorld.HomeDormMgr.preVisitBuildGuid;
		if (preVisitBuildGuid == 0)
		{
			return;
		}
		m_setPlayerAndCameraTimerId = TimerMgr.instance.Repeat((float deltaTime) =>
		{
			Transform transform = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
			if (!(transform == null))
			{
				HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(preVisitBuildGuid);
				TDHomeDormPlayerStandPos data = TDBaseTable<TDHomeDormPlayerStandPosTable, TDHomeDormPlayerStandPos, int>.GetData(buildData.GetBuildGroupId());
				List<float> playerPosOffset = data.playerPosOffset;
				Vector3 worldPosByGridPos = AzurWorld.HomeMgr.BuildModule.GetWorldPosByGridPos(HomeUtil.GridId2Pos(buildData.gridId), buildData.blockId);
				Vector2 vector = TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData.buildId).objId).homeItemSize.ToVec2() / 2f;
				Vector3 vector2 = worldPosByGridPos + ((buildData.rot % 2 == 0) ? new Vector3(vector.x, 0f, vector.y) : new Vector3(vector.y, 0f, vector.x));
				Vector3 vector3 = worldPosByGridPos + new Vector3(vector.x, 0f, vector.y);
				Vector3 vector4 = new Vector3(worldPosByGridPos.x + playerPosOffset.get_Item(0), transform.position.y, worldPosByGridPos.z + playerPosOffset.get_Item(2)) - vector3;
				vector4 = Quaternion.AngleAxis(buildData.rot * 90, Vector3.up) * vector4;
				Vector3 position = vector2 + vector4;
				transform.position = position;
				Vector3 vector5 = Vector3.up * (buildData.rot * 90);
				List<float> playerEulerOffset = data.playerEulerOffset;
				transform.eulerAngles = vector5 + new Vector3(playerEulerOffset.get_Item(0), playerEulerOffset.get_Item(1), playerEulerOffset.get_Item(2));
				if (CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
				{
					float cameraVerticalPov = data.cameraVerticalPov;
					newBigWorldCameraTacticsManager.ResetCameraDirectionToRevertCharacterOrientation();
					newBigWorldCameraTacticsManager.SetCameraPOVVertical(cameraVerticalPov);
				}
				AfterSetPlayerAndCameraOnEnterHomeScene();
			}
		}, 0f);
	}

	private void AfterSetPlayerAndCameraOnEnterHomeScene()
	{
		IsEnterHomeFromDorm = false;
		TimerMgr.instance.Stop(m_setPlayerAndCameraTimerId);
		m_setPlayerAndCameraTimerId = -1;
	}

	public void OnEventMessageBuildSync(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		bool flag = false;
		foreach (uint item in varList?.GetObject(0) as List<uint>)
		{
			HomeBuildData buildData = homeStore.GetBuildData(item);
			if (buildData != null && buildData.GetBuildType() == WorldMapBuildType.WmbtDorm)
			{
				flag = true;
			}
		}
		if (flag)
		{
			CheckRemoveInDormCharacter();
		}
	}

	public void CheckRemoveInDormCharacter()
	{
		foreach (ulong item in GetAllInDormHeroGuidSet())
		{
			Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(item);
			if (hero != null)
			{
				int configId = hero.configId;
				if (m_dormRole.ContainsKey(configId))
				{
					RemoveSingleHomeStrollRoll(configId);
				}
			}
		}
	}

	public HashSet<ulong> GetAllInDormHeroGuidSet()
	{
		HashSet<ulong> hashSet = new HashSet<ulong>();
		List<int> allBuildGuidByBuildType = homeStore.GetAllBuildGuidByBuildType(WorldMapBuildType.WmbtDorm);
		for (int i = 0; i < allBuildGuidByBuildType.Count; i++)
		{
			int guid = allBuildGuidByBuildType.get_Item(i);
			List<ulong> list = homeStore.GetBuildData((uint)guid)?.GetHomeDormHeroGuidList();
			if (list == null)
			{
				continue;
			}
			foreach (ulong item in list)
			{
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	private void InitTaskNpcInfo()
	{
	}

	private void DisposeTaskNpcInfo()
	{
		taskNpcSpawnerIdSet.Clear();
	}

	private void OnTaskNpcOccupyOver(ETaskEvent eTaskEvent, VarList varList)
	{
		int taskId = varList.GetInt(0);
		long createNpcId = varList.GetLong(1);
		TaskNpcObject taskNpcObject = AzurWorld.TaskMgr.GetTaskCreateNpc(taskId, createNpcId) as TaskNpcObject;
		if (taskNpcObject?.taskNpcData != null)
		{
			int spawnerId = taskNpcObject.taskNpcData.spawnerId;
			taskNpcSpawnerIdSet.TryAdd(spawnerId);
			if (AzurWorld.HomeMgr.isInHome)
			{
				RemoveHomeStrollRoleOnTaskNpcOccupyOver();
			}
		}
	}

	private void RemoveHomeStrollRoleOnTaskNpcOccupyOver()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.Clear();
		foreach (KeyValuePair<int, WorldNpc> item in m_dormRole)
		{
			int key = item.Key;
			WorldNpc value = item.Value;
			if (taskNpcSpawnerIdSet.Contains(value.SpawnerId))
			{
				list.TryAdd(key);
			}
		}
		foreach (int item2 in list)
		{
			RemoveSingleHomeStrollRoll(item2);
		}
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	private void OnTaskNpcRemoveOver(ETaskEvent eTaskEvent, VarList varList)
	{
		int taskId = varList.GetInt(0);
		long createNpcId = varList.GetLong(1);
		TaskNpcObject taskNpcObject = AzurWorld.TaskMgr.GetTaskCreateNpc(taskId, createNpcId) as TaskNpcObject;
		if (taskNpcObject?.taskNpcData != null)
		{
			int spawnerId = taskNpcObject.taskNpcData.spawnerId;
			taskNpcSpawnerIdSet.TryRemove(spawnerId);
		}
	}
}
