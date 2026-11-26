using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Scan;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.ScreenUI;
using Azur.Gameplay.World.WorldInteract;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using Runtime.Geometry;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua;

namespace Lens.Gameplay.Modules.Azur;

public class ScanManager : BasePlay<EScanEvent>
{
	public enum EScanSourceModule
	{
		ENone,
		ETask
	}

	public class FScanElement : IClass, ISurfaceEffect
	{
		private static readonly string kSurfaceEffectIndex = "Scan";

		public int entityId { get; private set; }

		public IInteractModel interactModel { get; private set; }

		public bool m_Marked { get; private set; }

		public uint objIndex { get; set; }

		public int version { get; set; }

		public Queue<string> m_Request { get; set; }

		public List<SurfaceEffectAnimation> m_Playing { get; set; }

		public static FScanElement Spawn(WorldEntity _entity)
		{
			FScanElement fScanElement = ClassManager.Get<FScanElement>();
			fScanElement.entityId = _entity.worldData.entityId;
			fScanElement.m_Marked = false;
			fScanElement.interactModel = WorldInteractManager.CollectInteractModel(_entity);
			fScanElement.Register();
			return fScanElement;
		}

		public bool TickTrigger(GSphere _sphere)
		{
			if (m_Marked)
			{
				return false;
			}
			if (!ISDF_Extension.Contains(_sphere, interactModel.center))
			{
				return false;
			}
			this.Play(kSurfaceEffectIndex);
			m_Marked = true;
			return true;
		}

		public void OnReset()
		{
			entityId = -1;
			interactModel?.Dispose();
			interactModel = null;
			this.UnRegister();
		}

		public void GetRenderers(Camera _camera, List<Renderer> _renderers)
		{
			if (!m_Marked || (interactModel is ICheckScan checkScan && !checkScan.CheckScan()))
			{
				return;
			}
			foreach (Renderer interactRenderer in interactModel.GetInteractRenderers())
			{
				if (interactRenderer == null)
				{
					Debug.LogError(string.Format("[{0}] Null renderer found in {1}", "ScanManager", interactModel), interactModel.transform.gameObject);
				}
				else
				{
					_renderers.Add(interactRenderer);
				}
			}
		}
	}

	public struct FScanData
	{
		public float time;

		public float range;

		public float cooldown;

		public List<int> typeList;

		public static FScanData kInvalid = new FScanData
		{
			time = -1f
		};

		public bool Valid => time > 0f;
	}

	private const string ScanPrefabPath = "Effect/Common/pre_common_scenescan.prefab";

	private List<FScanElement> m_ScanElements = new List<FScanElement>();

	private readonly List<int> m_ScanHitEntityIds = new List<int>();

	private SceneScanAddOutline m_ScanCenterObject;

	private Counter m_ScanCounter = new Counter(1f, _startOff: true);

	private Counter m_CooldownCounter = new Counter(1f, _startOff: true);

	private FScanData m_DefaultScanData;

	private FScanData m_OverrideScanData;

	private const float kDestroyTime = 5f;

	private const float kScanVisualBaseRadius = 86f;

	private List<int> m_DefaultFilterSpawnerList;

	private Dictionary<int, int> m_ModuleSpawnerList;

	private List<int> m_DefaultSelectSpawnerList;

	private Dictionary<ulong, EntityHandle> m_tempScanMonster;

	private Dictionary<ulong, CatchPetInfo> m_m_tempScanMonsterNews;

	private Dictionary<int, List<int>> m_scanMonster;

	private Dictionary<int, List<int>> m_scanMonsterEnemyBoss;

	private const string ScanSoundName = "Play_SFX_World_GPO_Puzzle_JZ_Found";

	private readonly VarList m_PuzzleScanFilteredVarList = new VarList();

	private Dictionary<int, int> m_EffectHandleIndexDict;

	public FScanData ActiveScanData
	{
		get
		{
			if (!m_OverrideScanData.Valid)
			{
				return m_DefaultScanData;
			}
			return m_OverrideScanData;
		}
	}

	public bool ScanEffectPlaying
	{
		get
		{
			for (int i = 0; i < m_ScanElements.Count; i++)
			{
				FScanElement fScanElement = m_ScanElements.get_Item(i);
				if (fScanElement.m_Request.Count > 0 || fScanElement.m_Playing.Count > 0)
				{
					return true;
				}
			}
			return false;
		}
	}

	private GSphere DetectionSphere
	{
		get
		{
			if (!(m_ScanCenterObject != null))
			{
				return GSphere.kZero;
			}
			return new GSphere(m_ScanCenterObject.transform.position, m_ScanCenterObject.detectionRadius);
		}
	}

	public void SetScanConfigOverride(float scanRange, float markTime, float scanCd, List<int> defaultTypes)
	{
		FScanData defaultScanData = m_DefaultScanData;
		float range = ((scanRange > 0f) ? scanRange : defaultScanData.range);
		float time = ((markTime > 0f) ? (markTime / 10000f) : defaultScanData.time);
		float cooldown = ((scanCd > 0f) ? (scanCd / 10000f) : defaultScanData.cooldown);
		List<int> typeList = ((defaultTypes != null && defaultTypes.Count > 0) ? new List<int>(defaultTypes) : defaultScanData.typeList);
		m_OverrideScanData = new FScanData
		{
			time = time,
			range = range,
			cooldown = cooldown,
			typeList = typeList
		};
	}

	public void ClearScanConfigOverride()
	{
		m_OverrideScanData = FScanData.kInvalid;
	}

	public float GetEffectiveScanCd()
	{
		return ActiveScanData.cooldown;
	}

	private float GetEffectiveScanRange()
	{
		return ActiveScanData.range;
	}

	private float GetEffectiveMarkTime()
	{
		return ActiveScanData.time;
	}

	private bool IsDefaultScanType(int type)
	{
		if (ActiveScanData.typeList != null)
		{
			return ActiveScanData.typeList.Contains(type);
		}
		return false;
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		m_DefaultFilterSpawnerList = AzurCollectionPool<List<int>, int>.Get();
		m_DefaultSelectSpawnerList = AzurCollectionPool<List<int>, int>.Get();
		m_ModuleSpawnerList = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		m_tempScanMonster = AzurCollectionPool<Dictionary<ulong, EntityHandle>, KeyValuePair<ulong, EntityHandle>>.Get();
		m_m_tempScanMonsterNews = AzurCollectionPool<Dictionary<ulong, CatchPetInfo>, KeyValuePair<ulong, CatchPetInfo>>.Get();
		m_scanMonster = AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
		m_EffectHandleIndexDict = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		m_scanMonsterEnemyBoss = AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
		LoadCfg();
		EntityManager.entityOnRemoveHandler.Add(OnEntityRemove);
	}

	private void LoadCfg()
	{
		float range = TDGameExtend.floatVal(TDGameTable.GetData("SCAN_RANGE"));
		TDGame data = TDGameTable.GetData("SCAN_DEFAULT_TYPE");
		TDGame data2 = TDGameTable.GetData("SCAN_DEFAULT_FILTER_SPAWNER");
		float time = (float)TDGameExtend.intVal(TDGameTable.GetData("SCAN_SHOW_TIME")) / 10000f;
		m_DefaultFilterSpawnerList.AddRange(TDGameExtend.listVal(data2));
		TDGame data3 = TDGameTable.GetData("SCAN_DEFAULT_SELECT_SPAWNER");
		m_DefaultSelectSpawnerList.AddRange(TDGameExtend.listVal(data3));
		m_DefaultScanData = new FScanData
		{
			time = time,
			range = range,
			cooldown = 0.5f,
			typeList = new List<int>(TDGameExtend.listVal(data))
		};
	}

	protected override void OnDispose()
	{
		ResetScan();
		AzurCollectionPool<List<int>, int>.Release(m_DefaultFilterSpawnerList);
		AzurCollectionPool<List<int>, int>.Release(m_DefaultSelectSpawnerList);
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_EffectHandleIndexDict);
		AzurCollectionPool<Dictionary<ulong, EntityHandle>, KeyValuePair<ulong, EntityHandle>>.Release(m_tempScanMonster);
		AzurCollectionPool<Dictionary<ulong, CatchPetInfo>, KeyValuePair<ulong, CatchPetInfo>>.Release(m_m_tempScanMonsterNews);
		AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Release(m_scanMonster);
		AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Release(m_scanMonsterEnemyBoss);
		EntityManager.entityOnRemoveHandler.Remove(OnEntityRemove);
	}

	public void StartScan()
	{
		if (m_CooldownCounter.Playing)
		{
			return;
		}
		ResetScan();
		AliveEntity aliveEntity = EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		float3 origin = aliveEntity.data.GetPosition();
		GameObject gameObject = PrefabManager.Instance.Instantiate("Effect/Common/pre_common_scenescan.prefab", EAssetOperationModule.World);
		gameObject.transform.position = origin;
		m_ScanCenterObject = gameObject.GetComponent<SceneScanAddOutline>();
		m_ScanCenterObject.enabled = true;
		m_ScanCenterObject.detectionRadius = 0f;
		FScanData activeScanData = ActiveScanData;
		m_ScanCenterObject.rangeMutli = ((activeScanData.range > 0f) ? (activeScanData.range / 86f) : 1f);
		float num = activeScanData.range * activeScanData.range;
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		for (int i = 0; i < allAliveEntity.Count; i++)
		{
			EntityHandle entityHandle = allAliveEntity.get_Item(i);
			if (entityHandle == null)
			{
				continue;
			}
			Entity entity = entityHandle.entity;
			if (!CheckCanScan(entityHandle) || entityHandle.entity == null)
			{
				continue;
			}
			float3 float5 = entity.data.GetPosition();
			if ((origin - float5).sqrMagnitude() <= num)
			{
				ShowEntityTips(allAliveEntity.get_Item(i));
				bool flag = CheckModuleSpawner(entity.data.entityId);
				bool flag2 = CheckDefault(entity.data.entityId);
				if (flag | flag2)
				{
					ScanActionByEntityId(entity.data.entityId);
				}
			}
		}
		m_PuzzleScanFilteredVarList.Clear();
		if (m_OverrideScanData.Valid)
		{
			m_PuzzleScanFilteredVarList.AddObject(m_ScanElements);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleScanFiltered, m_PuzzleScanFilteredVarList);
		}
		m_ScanCounter.Set(activeScanData.time + 5f);
		m_CooldownCounter.Set(activeScanData.cooldown);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnStartScan);
		m_ScanElements.Sort((FScanElement a, FScanElement b) => (a.interactModel.center - origin).sqrMagnitude().CompareTo((b.interactModel.center - origin).sqrMagnitude()));
	}

	public void StopScan()
	{
		ResetScan();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		m_CooldownCounter.Tick(deltaTime);
		if (!m_ScanCounter.Playing)
		{
			return;
		}
		m_ScanCounter.Tick(deltaTime);
		if (!m_ScanCounter.Playing)
		{
			ResetScan();
			return;
		}
		FScanData activeScanData = ActiveScanData;
		float num = math.saturate(m_ScanCounter.timeElapsed / activeScanData.time);
		m_ScanCenterObject.detectionRadius = num * activeScanData.range;
		GSphere detectionSphere = DetectionSphere;
		m_ScanHitEntityIds.Clear();
		for (int i = 0; i < m_ScanElements.Count; i++)
		{
			FScanElement fScanElement = m_ScanElements.get_Item(i);
			if (fScanElement.TickTrigger(detectionSphere))
			{
				m_ScanHitEntityIds.Add(fScanElement.entityId);
			}
		}
		for (int j = 0; j < m_ScanHitEntityIds.Count; j++)
		{
			if (!m_ScanCounter.Playing)
			{
				break;
			}
			if (EntityManager.GetAliveEntity(m_ScanHitEntityIds.get_Item(j))?.entity is WorldEntity worldEntity)
			{
				AudioManager.Play("Play_SFX_World_GPO_Puzzle_JZ_Found", worldEntity.transform.gameObject);
				NotifyScanEvent(worldEntity);
			}
		}
		m_ScanHitEntityIds.Clear();
	}

	private static void NotifyScanEvent(WorldEntity worldEntity)
	{
		AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId)?.GetComponent<ScanEventComponent>()?.NotifyScanned(worldEntity.worldData.entityId);
	}

	private void ResetScan()
	{
		m_ScanCounter.Stop();
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.AddRange(m_ScanElements.Select((FScanElement p) => p.entityId));
		for (int num = 0; num < list.Count; num++)
		{
			ScanUnActionByEntityId(list.get_Item(num));
		}
		AzurCollectionPool<List<int>, int>.Release(list);
		m_ScanElements.Clear();
		m_tempScanMonster.Clear();
		m_m_tempScanMonsterNews.Clear();
		if (m_ScanCenterObject != null)
		{
			Object.DestroyImmediate(m_ScanCenterObject.gameObject);
		}
		m_ScanCenterObject = null;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnStopScan);
	}

	private void OnEntityRemove(EntityHandle entityHandle)
	{
		if (entityHandle?.entity != null)
		{
			int entityId = entityHandle.entity.data.entityId;
			ScanUnActionByEntityId(entityId);
		}
	}

	public void AddModuleSpawner(EScanSourceModule module, int spawnerId)
	{
		int num = 1 << (int)module;
		if (!m_ModuleSpawnerList.TryGetValue(spawnerId, out var value))
		{
			value = 0;
		}
		value |= num;
		m_ModuleSpawnerList.set_Item(spawnerId, value);
	}

	public void RemoveModuleSpawner(EScanSourceModule module, int spawnerId)
	{
		int num = 1 << (int)module;
		if (m_ModuleSpawnerList.TryGetValue(spawnerId, out var value))
		{
			value &= ~num;
			if (value == 0)
			{
				m_ModuleSpawnerList.Remove(spawnerId);
			}
			else
			{
				m_ModuleSpawnerList.set_Item(spawnerId, value);
			}
		}
	}

	private bool CheckCanScan(EntityHandle entityHandle)
	{
		if (entityHandle == null)
		{
			return false;
		}
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		if (entity == null)
		{
			return true;
		}
		if (!AzurWorld.visbleMgr.IsEntityVisible(entityHandle))
		{
			return false;
		}
		int worldMapId = entity.worldData.worldMapId;
		ICheckScan worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId);
		if (worldMapUnit != null && !worldMapUnit.CheckScan())
		{
			return false;
		}
		if (CheckPlayableInvalid(entity))
		{
			return false;
		}
		int value = 0;
		if (entity.worldData.PropertyVariable.GetRuntimeValue<int>("EntityParentID", out value) && value != 0)
		{
			EntityHandle entity2 = EntityManager.GetEntity(value);
			if (entity2 == null || entity2.GetEntity<WorldEntity>() == null)
			{
				return false;
			}
			WorldEntity entity3 = entity2.GetEntity<WorldEntity>();
			if (!AzurWorld.visbleMgr.IsEntityVisible(entity2))
			{
				return false;
			}
			int worldMapId2 = entity3.worldData.worldMapId;
			WorldUnit worldMapUnit2 = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId2);
			if (AzurWorld.service.map.IsObjectComplete(worldMapId2))
			{
				return false;
			}
			if (worldMapUnit2 != null)
			{
				WorldUnitStateComponent component = worldMapUnit2.GetComponent<WorldUnitStateComponent>();
				if (component != null && component.StateComplete)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool CheckPlayableInvalid(WorldEntity worldEntity)
	{
		if (PlayableObjectHelper.TryGetEntityPlayableObject(worldEntity, out var iPlayableObject))
		{
			ICheckScan checkScan = iPlayableObject;
			if (checkScan != null)
			{
				return !checkScan.CheckScan();
			}
		}
		return false;
	}

	private PlayableScanOverrideConfig GetPlayableObjectScanConfig(WorldEntity worldEntity)
	{
		if (PlayableObjectHelper.TryGetEntityPlayableObject(worldEntity, out var iPlayableObject))
		{
			if (iPlayableObject is PlayableObjectBase { Cfg: var cfg })
			{
				return cfg?.scanOverrideConfig;
			}
			if (iPlayableObject is PlayableObject { Cfg: var cfg2 })
			{
				return cfg2?.scanOverrideConfig;
			}
		}
		return null;
	}

	private void ShowEntityTips(EntityHandle entity)
	{
		WorldEntity entity2 = entity.GetEntity<WorldEntity>();
		if (entity2 == null)
		{
			return;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(entity2.worldData.spawnerId);
		if (!(data != null))
		{
			return;
		}
		int num = data.entityTip;
		int num2 = 0;
		PlayableScanOverrideConfig playableObjectScanConfig = GetPlayableObjectScanConfig(entity2);
		if (playableObjectScanConfig != null && playableObjectScanConfig.screenTipMode != EPlayableParamOverrideMode.Default)
		{
			if (playableObjectScanConfig.screenTipMode == EPlayableParamOverrideMode.Override)
			{
				num = playableObjectScanConfig.screenTipReplaceCfgId;
			}
			else if (playableObjectScanConfig.screenTipMode == EPlayableParamOverrideMode.Coexist)
			{
				num2 = playableObjectScanConfig.screenTipReplaceCfgId;
			}
		}
		float duration = TDGameExtend.floatVal(TDGameTable.GetData("SCAN_ENTITY_TIP_DURATION"));
		if (num > 0)
		{
			AzurWorld.ScreenUIMgr.CreateScreenUI(entity, ScreenUIDefine.EHideType.Time, duration, num);
		}
		if (num2 > 0)
		{
			AzurWorld.ScreenUIMgr.CreateScreenUI(entity, ScreenUIDefine.EHideType.Time, duration, num2);
		}
	}

	private bool CheckModuleSpawner(int entityId)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null || entity.entity == null)
		{
			return false;
		}
		if (!(entity.entity is WorldEntity worldEntity))
		{
			return false;
		}
		if (entity.entity is MonsterEntity)
		{
			return true;
		}
		int spawnerId = worldEntity.worldData.spawnerId;
		if (spawnerId == 0)
		{
			return false;
		}
		if (!m_ModuleSpawnerList.TryGetValue(spawnerId, out var value))
		{
			return false;
		}
		if (value > 0)
		{
			return true;
		}
		return false;
	}

	private bool CheckDefault(int entityId)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null || entity.entity == null)
		{
			return false;
		}
		if (!(entity.entity is WorldEntity worldEntity))
		{
			return false;
		}
		int spawnerId = worldEntity.worldData.spawnerId;
		if (spawnerId == 0)
		{
			return false;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return false;
		}
		if (data.expandParams != null && data.expandParams.ContainsKey("needScan"))
		{
			return true;
		}
		if (m_DefaultSelectSpawnerList.Contains(spawnerId))
		{
			return true;
		}
		if (!ActiveScanData.typeList.Contains(data.type))
		{
			return false;
		}
		if (m_DefaultFilterSpawnerList.Contains(spawnerId))
		{
			return false;
		}
		return true;
	}

	public void ScanAction(int entityId)
	{
		ScanUnActionByEntityId(entityId);
	}

	private bool ValidScanEntity(bool _entering, int entityId, out WorldEntity _worldEntity, out TDWorldSpawner spawnerConfig)
	{
		_worldEntity = null;
		spawnerConfig = default;
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null || entity.entity == null)
		{
			return false;
		}
		if (!(entity.entity is WorldEntity worldEntity))
		{
			return false;
		}
		if (entity.entity is MonsterEntity monsterEntity)
		{
			if (_entering)
			{
				m_tempScanMonster.set_Item(monsterEntity.data.UUID, entity);
			}
			else
			{
				m_tempScanMonster.Remove(monsterEntity.data.UUID);
				HidePetRankFx(entity.entity);
			}
			return false;
		}
		_worldEntity = worldEntity;
		int spawnerId = worldEntity.worldData.spawnerId;
		if (spawnerId == 0)
		{
			return false;
		}
		spawnerConfig = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (spawnerConfig == null)
		{
			return false;
		}
		return true;
	}

	private void ScanActionByEntityId(int entityId)
	{
		if (ValidScanEntity(_entering: true, entityId, out var _worldEntity, out var spawnerConfig) && !m_ScanElements.Any((FScanElement p) => p.entityId == entityId))
		{
			m_ScanElements.Add(FScanElement.Spawn(_worldEntity));
			SetScanHud(_worldEntity, spawnerConfig.scanIcon, spawnerConfig.scanEleType);
			NestcoopSiteScan(_worldEntity);
		}
	}

	private void ScanUnActionByEntityId(int entityId)
	{
		int num = m_ScanElements.FindIndex((FScanElement p) => p.entityId == entityId);
		bool flag = ValidScanEntity(_entering: false, entityId, out var _worldEntity, out var spawnerConfig);
		if (num == -1)
		{
			return;
		}
		if (flag)
		{
			bool flag2 = false;
			PlayableScanOverrideConfig playableObjectScanConfig = GetPlayableObjectScanConfig(_worldEntity);
			if (playableObjectScanConfig != null && playableObjectScanConfig.scanHudOverride)
			{
				if (playableObjectScanConfig.NeedHudOverride)
				{
					HideScanHud(_worldEntity);
				}
				flag2 = true;
			}
			if (!flag2 && (!string.IsNullOrEmpty(spawnerConfig.scanIcon) || spawnerConfig.scanEleType > 0))
			{
				HideScanHud(_worldEntity);
			}
		}
		ClassManager.Free(m_ScanElements.get_Item(num));
		m_ScanElements.RemoveAt(num);
	}

	private void SetScanHud(WorldEntity worldEntity, string spawnerConfigScanIcon, int spawnerConfigScanEleType)
	{
		PlayableScanOverrideConfig playableObjectScanConfig = GetPlayableObjectScanConfig(worldEntity);
		bool num = playableObjectScanConfig?.scanHudOverride ?? false;
		string text = spawnerConfigScanIcon;
		int num2 = spawnerConfigScanEleType;
		if (num)
		{
			if (!playableObjectScanConfig.NeedHudOverride || CheckWorldObjectComplete(worldEntity))
			{
				return;
			}
			text = playableObjectScanConfig.scanIconOverride;
			num2 = playableObjectScanConfig.scanEleTypeOverride;
		}
		else if ((string.IsNullOrEmpty(text) && num2 <= 0) || CheckWorldObjectComplete(worldEntity))
		{
			return;
		}
		ShowScanHud(worldEntity.BindHandle, text, num2);
	}

	private void NestcoopSiteScan(WorldEntity entity)
	{
		AliveEntity aliveEntity = EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			Vector3 position = aliveEntity.data.GetPosition();
			Vector3 position2 = entity.data.GetPosition();
			int intVal = TDGameTable.GetData("NESTCOOP_SCAN_TIPS_DISTANCE").intVal;
			if (!((position - position2).sqrMagnitude > (float)(intVal * intVal)) && TDNestcoopSiteTable.TryGetDataByMapAreaID(entity.worldData.worldMapId, out var _))
			{
				AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(2001, 3f);
			}
		}
	}

	private bool CheckWorldObjectComplete(WorldEntity worldEntity)
	{
		int worldMapId = worldEntity.worldData.worldMapId;
		if (AzurWorld.service.map.IsObjectComplete(worldMapId))
		{
			return true;
		}
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId);
		if (worldMapUnit == null)
		{
			return false;
		}
		WorldUnitStateComponent component = worldMapUnit.GetComponent<WorldUnitStateComponent>();
		if (component != null)
		{
			if (!component.StateComplete)
			{
				return component.StateStep > 0;
			}
			return true;
		}
		return false;
	}

	private void ShowScanHud(EntityHandle entityHandle, string path, int scanEleType)
	{
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.ScanModule);
		ScanToken scanToken = ClassManager.Get<ScanToken>();
		scanToken.OnReset();
		scanToken.owner = entityHandle;
		scanToken.path = path;
		if (scanEleType > 0)
		{
			TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(scanEleType);
			if (data == null)
			{
				MJLog.LogError("elementType表 找不到id:{0}的字段！！", scanEleType);
			}
			else
			{
				scanToken.path = data.petPuzzleIcon[1];
				ColorUtility.TryParseHtmlString(data.professionRectangleColor, out scanToken.iconColor);
			}
		}
		commonArgs.SetValue("userToken", (WorldHudDefine.IUserTokenData)scanToken);
		entityHandle.entity?.Transmit(ETransmitType.RegisterHud, commonArgs);
		commonArgs.Free();
	}

	public void ParseScanCatchPetInfo(List<CatchPetInfo> pets)
	{
		if (m_tempScanMonster.Count == 0)
		{
			return;
		}
		foreach (CatchPetInfo pet in pets)
		{
			if (m_tempScanMonster.get_Item(pet.uuid) != null)
			{
				ShowScanPetInfoHud(m_tempScanMonster.get_Item(pet.uuid), pet);
				if (!m_m_tempScanMonsterNews.ContainsKey(pet.uuid))
				{
					m_m_tempScanMonsterNews.Add(pet.uuid, pet);
				}
				else
				{
					m_m_tempScanMonsterNews.set_Item(pet.uuid, pet);
				}
			}
		}
	}

	public CatchPetInfo OnGetScanMonsterNews(ulong uuid)
	{
		if (m_m_tempScanMonsterNews.TryGetValue(uuid, out var value))
		{
			return value;
		}
		return null;
	}

	private void ShowScanPetInfoHud(EntityHandle entityHandle, CatchPetInfo petInfo)
	{
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.ScanPetInfo);
		ScanPetInfoToken scanPetInfoToken = ClassManager.Get<ScanPetInfoToken>();
		scanPetInfoToken.OnReset();
		scanPetInfoToken.owner = entityHandle;
		scanPetInfoToken.grade = petInfo.grade;
		scanPetInfoToken.geneSize = petInfo.geneSize;
		scanPetInfoToken.gene = petInfo.geneInfos;
		scanPetInfoToken.rank = petInfo.rank;
		commonArgs.SetValue("userToken", (WorldHudDefine.IUserTokenData)scanPetInfoToken);
		entityHandle.entity?.Transmit(ETransmitType.RegisterHud, commonArgs);
		CreatePetRankFx(entityHandle.entity, petInfo.rank);
		commonArgs.Free();
	}

	private void HideScanHud(WorldEntity entity)
	{
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.ScanModule);
		entity.Transmit(ETransmitType.UnRegisterHud, commonArgs);
		commonArgs.Free();
	}

	private void HideScanPetInfoHud(WorldEntity entity)
	{
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.ScanPetInfo);
		entity.Transmit(ETransmitType.UnRegisterHud, commonArgs);
		commonArgs.Free();
	}

	public void SendScanPetInfo()
	{
		if (m_tempScanMonster.Count == 0 || !WorldAdapter.CheckCanScanPet() || !WorldAdapter.CheckShowScanPet())
		{
			return;
		}
		CSGetCatchPetInfo cSGetCatchPetInfo = ProtoFactory.Get<CSGetCatchPetInfo>();
		ulong[] array = new ulong[m_tempScanMonster.Count];
		int num = 0;
		foreach (ulong key in m_tempScanMonster.Keys)
		{
			MonsterData monsterData = m_tempScanMonster.get_Item(key).entity.data as MonsterData;
			int playableCreateWorldmapId = EntityLevelUtility.GetPlayableCreateWorldmapId(monsterData.BelongUnit.BelongGroup);
			EntityLevelUtility.GetEnemyLevel(monsterData.EnemyPackId, monsterData.BelongUnit.ObjID, monsterData.BelongUnit.ObjIndex, monsterData.BelongUnit.BelongGroup.belongTaskId, playableCreateWorldmapId);
			array[num++] = key;
		}
		cSGetCatchPetInfo.tarIds = array;
		cSGetCatchPetInfo.dayWeather = (uint)GameTime.GetServerPeriod();
		cSGetCatchPetInfo.reason = 1u;
		cSGetCatchPetInfo.petLenId = 0u;
		NetManager.SendMessage(CSProtoIDType.CSProtoGetCatchPetInfo, cSGetCatchPetInfo);
	}

	public void CreatePetRankFx(Entity entity, uint rank)
	{
		if (entity == null || LuaShitManager.PetManager.DoFunc<int>("judgeShowScanPet") < 1)
		{
			return;
		}
		string text = "";
		IReadOnlyList<int> readOnlyList = TDGameExtend.listVal(TDGameTable.GetData("STARLINK_LENS_LV1_EFFECT"));
		if (rank < readOnlyList.get_Item(0))
		{
			return;
		}
		text = ((rank >= readOnlyList.get_Item(1)) ? "Effect/Timeline/Zhuachong2/pre_choose_lv3.prefab" : "Effect/Timeline/Zhuachong2/pre_choose_lv2.prefab");
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
		effectTransmitArgs.bindType = EEffectBindType.Local;
		effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
		effectTransmitArgs.path = text;
		effectTransmitArgs.resourceId = text.GetHashCode();
		effectTransmitArgs.bindPoint = "Spine";
		effectTransmitArgs.duration = -1;
		effectTransmitArgs.offset = Vector3.zero;
		effectTransmitArgs.euler = Vector3.zero;
		effectTransmitArgs.freezeRotX = false;
		effectTransmitArgs.freezeRotY = false;
		effectTransmitArgs.freezeRotZ = false;
		effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
		effectTransmitArgs.scale = Vector3.one;
		entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
		int entityId = entity.data.entityId;
		m_EffectHandleIndexDict.set_Item(entityId, effectTransmitArgs.effectHandleRef.handleIndex);
	}

	public void HidePetRankFx(Entity entity)
	{
		if (entity == null)
		{
			return;
		}
		int entityId = entity.data.entityId;
		if (!m_EffectHandleIndexDict.TryGetValue(entityId, out var value))
		{
			return;
		}
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = value;
		entity.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
		m_EffectHandleIndexDict.Remove(entityId);
	}

	public void OnAddScanEntity(int objId, int level, int index)
	{
		if (!m_scanMonster.ContainsKey(objId))
		{
			m_scanMonster.Add(objId, new List<int>());
		}
		if (m_scanMonster.get_Item(objId).Count - 1 < index)
		{
			for (int i = 0; i <= index; i++)
			{
				if (m_scanMonster.get_Item(objId).Count - 1 < i)
				{
					if (i == index)
					{
						m_scanMonster.get_Item(objId).Add(level);
					}
					else
					{
						m_scanMonster.get_Item(objId).Add(0);
					}
				}
			}
		}
		else
		{
			m_scanMonster.get_Item(objId).set_Item(index, level);
		}
	}

	public void OnRemoveScanEntity(int objId, int index, bool isAll = false)
	{
		if (!m_scanMonster.ContainsKey(objId))
		{
			return;
		}
		if (isAll)
		{
			m_scanMonster.Remove(objId);
		}
		else
		{
			if (m_scanMonster.get_Item(objId).Count - 1 < index || m_scanMonster.get_Item(objId).get_Item(index) == 0)
			{
				return;
			}
			m_scanMonster.get_Item(objId).set_Item(index, 0);
			bool flag = true;
			foreach (int item in m_scanMonster.get_Item(objId))
			{
				if (item != 0)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				m_scanMonster.Remove(objId);
			}
		}
	}

	public void OnAddScanEntityBoss(int enemyPackId, int level, int index)
	{
		if (!m_scanMonsterEnemyBoss.ContainsKey(enemyPackId))
		{
			m_scanMonsterEnemyBoss.Add(enemyPackId, new List<int>());
		}
		if (m_scanMonsterEnemyBoss.get_Item(enemyPackId).Count - 1 < index)
		{
			for (int i = 0; i <= index; i++)
			{
				if (m_scanMonsterEnemyBoss.get_Item(enemyPackId).Count - 1 < i)
				{
					if (i == index)
					{
						m_scanMonsterEnemyBoss.get_Item(enemyPackId).Add(level);
					}
					else
					{
						m_scanMonsterEnemyBoss.get_Item(enemyPackId).Add(0);
					}
				}
			}
		}
		else
		{
			m_scanMonsterEnemyBoss.get_Item(enemyPackId).set_Item(index, level);
		}
	}

	public void OnRemoveScanEntityBoss(int enemyPackId, int index)
	{
		if (!m_scanMonsterEnemyBoss.ContainsKey(enemyPackId) || m_scanMonsterEnemyBoss.get_Item(enemyPackId).Count - 1 < index || m_scanMonsterEnemyBoss.get_Item(enemyPackId).get_Item(index) == 0)
		{
			return;
		}
		m_scanMonsterEnemyBoss.get_Item(enemyPackId).set_Item(index, 0);
		bool flag = true;
		foreach (int item in m_scanMonsterEnemyBoss.get_Item(enemyPackId))
		{
			if (item != 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			m_scanMonsterEnemyBoss.Remove(enemyPackId);
		}
	}

	public void OnRemoveScanEntityAll()
	{
		m_scanMonster.Clear();
		m_scanMonsterEnemyBoss.Clear();
	}

	public int OnGetScanEntityBoss(int enemyPackId, int index)
	{
		if (m_scanMonsterEnemyBoss == null || m_scanMonsterEnemyBoss.Count == 0)
		{
			return 0;
		}
		if (m_scanMonsterEnemyBoss.ContainsKey(enemyPackId) && index < m_scanMonsterEnemyBoss.get_Item(enemyPackId).Count)
		{
			return m_scanMonsterEnemyBoss.get_Item(enemyPackId).get_Item(index);
		}
		return 0;
	}

	public int OnGetScanEntity(int objId, int index)
	{
		if (m_scanMonster == null || m_scanMonster.Count == 0)
		{
			return 0;
		}
		if (m_scanMonster.ContainsKey(objId) && index < m_scanMonster.get_Item(objId).Count)
		{
			return m_scanMonster.get_Item(objId).get_Item(index);
		}
		return 0;
	}

	public bool OnCheckScanBoss(int objId)
	{
		foreach (int key in m_scanMonsterEnemyBoss.Keys)
		{
			if (key == objId)
			{
				return true;
			}
		}
		return false;
	}

	public int OnGetScanPetLevel(EnemyUnit unit)
	{
		int playableCreateWorldmapId = EntityLevelUtility.GetPlayableCreateWorldmapId(unit.BelongGroup);
		return EntityLevelUtility.GetEnemyLevel(unit.EnemyPackId, unit.ObjID, unit.ObjIndex, unit.BelongGroup.belongTaskId, playableCreateWorldmapId);
	}

	public void OnSenCatchScanProtoLua(object datas)
	{
		if (datas is LuaTable luaTable)
		{
			CSGetCatchPetInfo cSGetCatchPetInfo = ProtoFactory.Get<CSGetCatchPetInfo>();
			cSGetCatchPetInfo.tarIds = luaTable.Get<List<ulong>>("tar_id").ToArray();
			cSGetCatchPetInfo.dayWeather = (uint)GameTime.GetServerPeriod();
			cSGetCatchPetInfo.reason = 1u;
			cSGetCatchPetInfo.petLenId = luaTable.Get<uint>("pet_len_id");
			int objId = luaTable.Get<int>("ObjID");
			int level = luaTable.Get<int>("Level");
			int index = luaTable.Get<int>("Index");
			OnAddScanEntity(objId, level, index);
			NetManager.SendMessage(CSProtoIDType.CSProtoGetCatchPetInfo, cSGetCatchPetInfo);
		}
	}
}
