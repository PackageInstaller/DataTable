using System.Collections.Generic;
using System.Linq;
using Azur.Core.Collection;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableUnit : AzurUnit, IGraphTarget
{
	private struct ObjectAoiRange
	{
		public Vector3 pos;

		public float aoiRange;
	}

	private HashSet<EEntityHideSource> m_HideSource = new HashSet<EEntityHideSource>();

	private List<PlayableObject> m_InitWaitEntity = new List<PlayableObject>();

	private int m_RunningUpdateTimerId;

	private List<IRenderUpdate> m_RenderUpdates = new List<IRenderUpdate>();

	private bool m_IsIgnoreAOI;

	private bool m_IsDistributedAoi;

	private HashSet<int> m_AoiItemInRange = new HashSet<int>();

	private Dictionary<int, int> m_AoiItemSidObjectIdDic = new Dictionary<int, int>();

	private Dictionary<int, ObjectAoiRange> m_ObjectIdAoiRangeDic = new Dictionary<int, ObjectAoiRange>();

	private HashSet<int> m_ItemObjIdAddedAfterInit = new HashSet<int>();

	private List<PlayableObject> m_PlayableObjects = new List<PlayableObject>();

	private Dictionary<int, PlayableObjectBase> m_PlayableObjDic = new Dictionary<int, PlayableObjectBase>();

	private List<PlayableObjectBase> m_NewPlayableObjects = new List<PlayableObjectBase>();

	private Dictionary<int, PlayableObject> m_CachePlayableObjDic = new Dictionary<int, PlayableObject>();

	private Dictionary<int, PlayableObjectBase> m_CachePlayableObjBaseDic = new Dictionary<int, PlayableObjectBase>();

	public int id { get; private set; }

	public int worldmapId { get; private set; }

	public Vector3 Pos { get; private set; }

	public TDPlayable Config => TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(id);

	public TDPlayableType playableTypeConfig => TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetData(Config.type);

	public PlayableUnitNode node { get; private set; }

	public bool initialized { get; private set; }

	public bool isRunning { get; private set; }

	public int stateStep { get; private set; }

	public bool stateComplete { get; private set; }

	internal bool skipForceResetOnStop { get; set; }

	public int CustomDataInt { get; set; }

	public Vector3 FinishRewardPosition { get; private set; }

	public uint FinishResultData { get; private set; }

	public ExtraSyncContext finishExtraContext { get; private set; }

	public (bool visible, EEntityHideSource reason) Visible
	{
		get
		{
			if (m_HideSource.Count > 0)
			{
				return (visible: false, reason: m_HideSource.First());
			}
			return (visible: true, reason: EEntityHideSource.Common);
		}
	}

	internal bool hasInitWaitEntity => m_InitWaitEntity.Count > 0;

	public EPlayableCreateReason createReason { get; private set; }

	public bool isDisableNodeAoiMode { get; private set; }

	public bool alwaysShow { get; private set; }

	public bool useNewPlayableFramework { get; private set; }

	public IReadOnlyDictionary<int, PlayableObjectBase> playableObjectDic => m_PlayableObjDic;

	public ReadOnlyList0GC<PlayableObjectBase> NewPlayableObjects => m_NewPlayableObjects;

	public T GetTarget<T>() where T : class, IGraphTarget
	{
		return this as T;
	}

	protected override void OnCreate(VarList varList = null)
	{
	}

	protected override void OnDispose(VarList varList = null)
	{
		DisposeCachedPlayableObjects();
		ReleaseAoiItems();
		isDisableNodeAoiMode = false;
		FinishRewardPosition = Vector3.zero;
		ClearFinishExtraContext();
		DestroyPlayableObjects();
		ReleaseUpdateTimer();
		m_IsIgnoreAOI = false;
		id = 0;
		worldmapId = 0;
		Pos.Set(0f, 0f, 0f);
		isRunning = false;
		stateStep = 0;
		stateComplete = false;
		skipForceResetOnStop = false;
		CustomDataInt = 0;
		m_RenderUpdates.Clear();
		if (node != null)
		{
			node.Dispose();
			node = null;
		}
		m_InitWaitEntity.Clear();
		m_HideSource.Clear();
		useNewPlayableFramework = false;
		initialized = false;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (node == null || node.isPause)
		{
			return;
		}
		if (m_RunningUpdateTimerId == 0)
		{
			OnRenderUpdate(deltaTime);
		}
		if (useNewPlayableFramework)
		{
			foreach (PlayableObjectBase newPlayableObject in m_NewPlayableObjects)
			{
				newPlayableObject.Update(deltaTime);
			}
			return;
		}
		foreach (PlayableObject playableObject in m_PlayableObjects)
		{
			playableObject.Update(deltaTime);
		}
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (node != null && !node.isPause && !useNewPlayableFramework)
		{
			for (int i = 0; i < m_PlayableObjects.Count; i++)
			{
				m_PlayableObjects.get_Item(i).WorldUpdate(deltaTime);
			}
		}
	}

	public override T AddComponent<T>()
	{
		T val = base.AddComponent<T>();
		if (initialized && val is PlayableUnitComponent playableUnitComponent)
		{
			playableUnitComponent.OnPlayableInit();
		}
		if (val is IRenderUpdate item && !m_RenderUpdates.Contains(item))
		{
			m_RenderUpdates.Add(item);
		}
		return val;
	}

	public override bool RemoveComponent<T>()
	{
		if (base.RemoveComponent<T>())
		{
			for (int num = m_RenderUpdates.Count - 1; num >= 0; num--)
			{
				if (m_RenderUpdates.get_Item(num) is T)
				{
					m_RenderUpdates.RemoveAt(num);
					break;
				}
			}
			return true;
		}
		return false;
	}

	public override bool RemoveComponent<T>(T component)
	{
		if (component == null)
		{
			return false;
		}
		if (base.RemoveComponent(component))
		{
			if (component is IRenderUpdate item)
			{
				m_RenderUpdates.Remove(item);
			}
			return true;
		}
		return false;
	}

	internal void Init(int id, Vector3 pos, int worldmapId = 0, bool isDisableNodeAoiMode = false, EPlayableCreateReason createReason = EPlayableCreateReason.None, bool alwaysShow = false)
	{
		this.id = id;
		this.worldmapId = worldmapId;
		TDPlayable config = Config;
		Pos = ((pos == Vector3.zero) ? config.position.ToVec3() : pos);
		this.alwaysShow = alwaysShow;
		this.createReason = createReason;
		SyncNetData();
		AddInitialPlayableUnitComponents();
		this.isDisableNodeAoiMode = isDisableNodeAoiMode;
		InitAoiItems();
		initialized = true;
		DoPlayableUnitComponentsOnPlayableInit();
	}

	private void AddInitialPlayableUnitComponents()
	{
		AddComponent<PlayableConditionComponent>();
		AddComponent<PlayablePreloadComponent>();
		AddComponent<PlayableRangeCheckComponent>();
		AddComponent<PlayableResetComponent>();
		AddComponent<PlayableReviveComponent>();
		AddComponent<PlayableStageController>();
		AddComponent<PlayableModuleComponent>();
		AddComponent<PlayableAoiDisableController>();
		AddComponent<PlayableArchiveController>();
		AddComponent<PlayableGuideTriggerComponent>();
		AddComponent<PlayableIndicatorComponent>();
		AddComponent<PlayableUI_IndicatorComponent>();
		AddComponent<PlayableChallengeToolComponent>();
		AddComponent<RewardPresentationComponent>();
		if (playableTypeConfig.functionMutexId != 0)
		{
			AddComponent<PlayableFunctionJumpComponent>();
		}
	}

	internal void DoPlayableUnitComponentsOnPlayableInit()
	{
		List<AzurUnitComponent> list = AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Get();
		list.Clear();
		list.AddRange(m_Components);
		foreach (AzurUnitComponent item in list)
		{
			if (item is PlayableUnitComponent playableUnitComponent)
			{
				playableUnitComponent.OnPlayableInit();
			}
		}
		AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Release(list);
	}

	internal void DoPlayableUnitComponentsStart()
	{
		List<AzurUnitComponent> list = AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Get();
		list.Clear();
		list.AddRange(m_Components);
		foreach (AzurUnitComponent item in list)
		{
			if (item is PlayableUnitComponent playableUnitComponent)
			{
				playableUnitComponent.OnPlayableStart();
			}
		}
		AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Release(list);
	}

	internal void DoPlayableUnitComponentsStop()
	{
		List<AzurUnitComponent> list = AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Get();
		list.Clear();
		list.AddRange(m_Components);
		foreach (AzurUnitComponent item in list)
		{
			if (item is PlayableUnitComponent playableUnitComponent)
			{
				playableUnitComponent.OnPlayableStop();
			}
		}
		AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Release(list);
	}

	internal void DoPlayableUnitComponentsStopped()
	{
		List<AzurUnitComponent> list = AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Get();
		list.Clear();
		list.AddRange(m_Components);
		foreach (AzurUnitComponent item in list)
		{
			if (item is PlayableUnitComponent playableUnitComponent)
			{
				playableUnitComponent.OnPlayableStopped();
			}
		}
		list.Clear();
		list.AddRange(m_Components);
		foreach (AzurUnitComponent item2 in list)
		{
			if (item2 is PlayableUnitComponent { removeWhenPlayableStopped: not false } playableUnitComponent2)
			{
				RemoveComponent(playableUnitComponent2);
			}
		}
		AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Release(list);
	}

	internal void DoPlayableUnitComponentNodeStartInit(PlayableConfig playableConfig)
	{
		List<AzurUnitComponent> list = AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Get();
		list.Clear();
		list.AddRange(m_Components);
		foreach (AzurUnitComponent item in list)
		{
			if (item is PlayableUnitComponent playableUnitComponent)
			{
				playableUnitComponent.OnPlayableNodeStartInit(playableConfig);
			}
		}
		AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Release(list);
	}

	internal void CollectPlayableUnitComponentNodeAsyncInit(List<INodeAsyncInitJob> asyncInitComponents)
	{
		if (asyncInitComponents == null)
		{
			return;
		}
		List<AzurUnitComponent> list = AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Get();
		list.Clear();
		list.AddRange(m_Components);
		foreach (AzurUnitComponent item2 in list)
		{
			if (item2 is INodeAsyncInitJob item)
			{
				asyncInitComponents.Add(item);
			}
		}
		AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Release(list);
	}

	internal void DoPlayableUnitComponentsNodeInitialized()
	{
		List<AzurUnitComponent> list = AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Get();
		list.Clear();
		list.AddRange(m_Components);
		foreach (AzurUnitComponent item in list)
		{
			if (item is PlayableUnitComponent playableUnitComponent)
			{
				playableUnitComponent.OnPlayableNodeInitialized();
			}
		}
		AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Release(list);
	}

	internal void DoPlayableUnitComponentsOnNodeDispose()
	{
		List<AzurUnitComponent> list = AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Get();
		list.Clear();
		list.AddRange(m_Components);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list.get_Item(num) is PlayableUnitComponent playableUnitComponent)
			{
				if (playableUnitComponent.removeWhenPlayableNodeDispose)
				{
					m_Components.RemoveAt(num);
					playableUnitComponent.Dispose();
				}
				else
				{
					playableUnitComponent.OnPlayableNodeDispose();
				}
			}
		}
		AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Release(list);
	}

	internal void OnPlayableStart()
	{
		isRunning = true;
		FinishRewardPosition = Vector3.zero;
		SetIgnoreAoi(ignore: true);
		node?.OnPlayableStart();
		DoPlayableUnitComponentsStart();
		CheckAndRequestUpdateTimer();
		AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnPlayableStarted, VarList.Get() < id);
	}

	internal void OnPlayableStop()
	{
		ClearFinishExtraContext();
		DoPlayableUnitComponentsStop();
		node?.OnPlayableStop();
		SetIgnoreAoi(ignore: false);
		ReleaseUpdateTimer();
		isRunning = false;
		DoPlayableUnitComponentsStopped();
		AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnPlayableStopped, VarList.Get() < id);
	}

	internal void ForceReset()
	{
		skipForceResetOnStop = false;
		DoPlayableUnitComponentsOnReset();
		DestroyPlayableObjects();
		ReleaseAoiItems();
		ClearFinishExtraContext();
		ReleaseUpdateTimer();
		SyncNetData();
		InitAoiItems();
	}

	internal void DoPlayableUnitComponentsOnReset()
	{
		List<AzurUnitComponent> list = AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Get();
		list.Clear();
		list.AddRange(m_Components);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list.get_Item(num) is PlayableUnitComponent playableUnitComponent)
			{
				playableUnitComponent.OnPlayableReset();
			}
		}
		AzurCollectionPool<List<AzurUnitComponent>, AzurUnitComponent>.Release(list);
	}

	private void CheckAndRequestUpdateTimer()
	{
		if (m_RunningUpdateTimerId == 0)
		{
			m_RunningUpdateTimerId = TimerMgr.instance.Repeat(OnRenderUpdate, 0f);
		}
	}

	private void ReleaseUpdateTimer()
	{
		if (m_RunningUpdateTimerId != 0)
		{
			TimerMgr.instance.Stop(m_RunningUpdateTimerId);
			m_RunningUpdateTimerId = 0;
		}
	}

	private void OnRenderUpdate(float deltaTime)
	{
		if (node == null || node.isPause)
		{
			return;
		}
		foreach (IRenderUpdate renderUpdate in m_RenderUpdates)
		{
			renderUpdate?.RenderUpdate(deltaTime);
		}
		node.UpdateGraphs(deltaTime);
	}

	public PlayableObject FindPlayableObject(int index)
	{
		if (m_PlayableObjects != null && index >= 0 && index < m_PlayableObjects.Count)
		{
			return m_PlayableObjects.get_Item(index);
		}
		return null;
	}

	public List<PlayableObject> FindPlayableObjects(string tag)
	{
		List<PlayableObject> list = new List<PlayableObject>();
		foreach (PlayableObject playableObject in m_PlayableObjects)
		{
			if (playableObject.tag == tag)
			{
				list.Add(playableObject);
			}
		}
		return list;
	}

	public PlayableObject FindFirstPlayableObjectWithTag(string tag)
	{
		if (string.IsNullOrEmpty(tag))
		{
			return null;
		}
		foreach (PlayableObject playableObject in m_PlayableObjects)
		{
			if (playableObject.tag == tag)
			{
				return playableObject;
			}
		}
		return null;
	}

	public int FindPlayableObjectByEntity(Entity entity)
	{
		foreach (PlayableObject playableObject in m_PlayableObjects)
		{
			if (playableObject.entity == entity)
			{
				return playableObject.id;
			}
		}
		return -1;
	}

	public List<PlayableObject> FindAllPlayableObject()
	{
		return m_PlayableObjects.ToList();
	}

	public void SetFinishExtraContext(ExtraSyncContext context)
	{
		if (context != null)
		{
			finishExtraContext = context;
		}
	}

	internal void ClearFinishExtraContext()
	{
		if (finishExtraContext != null)
		{
			ClassManager.Free(finishExtraContext);
			finishExtraContext = null;
		}
	}

	internal void SetStep(int step)
	{
		if (stateStep != step)
		{
			int num = stateStep;
			stateStep = step;
			node?.OnPlayableSetStep(step);
			AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnPlayableStepChanged, VarList.Get() < id < stateStep < num);
		}
	}

	internal void SetStateComplete(bool isComplete)
	{
		if (stateComplete != isComplete)
		{
			stateComplete = isComplete;
		}
	}

	public bool CheckCanStart(bool showFlyMsg = false)
	{
		TDPlayableType value = playableTypeConfig;
		if (value == null)
		{
			return true;
		}
		if (value.condition.Count > 0)
		{
			foreach (List<int> item in value.GetCondition())
			{
				if (!AzurWorld.ConditionMgr.SafeQuickCheck(item))
				{
					return false;
				}
			}
		}
		if (value.isForbidMount > 0)
		{
			BaseData baseData = EntityManager.ControllingEntity?.entity.data;
			if (baseData != null && baseData.entityType == EEntityType.Mount)
			{
				if (showFlyMsg)
				{
					WorldAdapter.ShowFlyMsg("puzzle_rule_iscanmounts_2", isWordsKey: true);
				}
				return false;
			}
		}
		if (value.isForbidFly > 0)
		{
			bool flag = false;
			Fsm fsm = EntityManager.ControllingEntity?.entity.state;
			if (fsm != null && fsm.IsFlying())
			{
				flag = true;
			}
			if (!flag && AzurWorld.playerMgr.myPlayerData.isMountMainControl && MountUtil.CheckCanMountSwitchToStatusByConfigId(AzurWorld.mountMgr.GetRideMountConfigId(), WorldMapPlayerMountStatusType.WmpmstFly))
			{
				flag = true;
			}
			if (flag)
			{
				if (showFlyMsg)
				{
					WorldAdapter.ShowFlyMsg("puzzle_rule_iscanfly_2", isWordsKey: true);
				}
				return false;
			}
		}
		if (PuzzleManager.IsInPetPuzzle() && PuzzleManager.IsInPuzzleBySpawnerId(6021190))
		{
			return false;
		}
		if (AzurWorld.playerMgr.myPlayerData.IsFormationAce())
		{
			return false;
		}
		return true;
	}

	internal void SyncNetData()
	{
		PlayableInfo playableInfo = StoreManager.GetStore<PlayableStore>().GetPlayableInfo((uint)id);
		if (playableInfo != null)
		{
			SetStep((int)playableInfo.finishStep);
			PlayableStatusType status = playableInfo.Status;
			SetStateComplete(status == PlayableStatusType.PstComplete || status == PlayableStatusType.PstFinish);
		}
		else
		{
			stateStep = 0;
			stateComplete = false;
		}
	}

	public void SetRewardPosition(Vector3 pos)
	{
		FinishRewardPosition = pos;
	}

	public void SetFinishResultData(uint data)
	{
		FinishResultData = data;
	}

	public void SetVisible(bool show, EEntityHideSource reason)
	{
		if (show)
		{
			if (!m_HideSource.Remove(reason))
			{
				return;
			}
		}
		else if (!m_HideSource.Add(reason))
		{
			return;
		}
		node?.OnUnitSetVisible(m_HideSource.Count == 0, reason);
		if (useNewPlayableFramework)
		{
			foreach (PlayableObjectBase newPlayableObject in m_NewPlayableObjects)
			{
				if (newPlayableObject is PlayableObjectSpawner { sealedUnit: { } sealedUnit })
				{
					sealedUnit.GetComponent<AzurUnitVisibleComponent>()?.SetVisible(show, reason);
				}
			}
			return;
		}
		foreach (PlayableObject playableObject in m_PlayableObjects)
		{
			playableObject.SetVisible(show, reason);
		}
	}

	public void ForceHideScreenUI()
	{
		if (useNewPlayableFramework)
		{
			foreach (PlayableObjectBase newPlayableObject in m_NewPlayableObjects)
			{
				if (newPlayableObject.TryGetWorldEntity(out var entityHandle))
				{
					AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(entityHandle.entity.data.entityId);
				}
			}
			return;
		}
		foreach (PlayableObject playableObject in m_PlayableObjects)
		{
			if (playableObject.entityId > 0)
			{
				AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(playableObject.entityId);
			}
		}
	}

	public void SetIgnoreAoi(bool ignore)
	{
		if (m_IsIgnoreAOI == ignore)
		{
			return;
		}
		m_IsIgnoreAOI = ignore;
		if (!isDisableNodeAoiMode)
		{
			List<int> list = AzurCollectionPool<List<int>, int>.Get();
			list.Clear();
			list.AddRange(m_AoiItemSidObjectIdDic.Keys);
			foreach (int item in list)
			{
				WorldAOIMgr.SetIgnoreHeight(item, ignore);
				AzurWorld.AOI.SetIgnoreRangeCheck(item, ignore);
			}
			AzurCollectionPool<List<int>, int>.Release(list);
		}
		if (useNewPlayableFramework)
		{
			foreach (PlayableObjectBase newPlayableObject in m_NewPlayableObjects)
			{
				newPlayableObject.SetIgnoreAoi(ignore);
			}
			return;
		}
		foreach (PlayableObject playableObject in m_PlayableObjects)
		{
			playableObject.SetIgnoreAoi(ignore);
		}
	}

	public bool IsAoiItemInRange(int itemSid)
	{
		return m_AoiItemInRange.Contains(itemSid);
	}

	public void AddDistributedAoiItem(PlayableObject playableObject)
	{
		AddDistributedAoiItem(playableObject.Cfg, playableObject.id);
	}

	public void AddDistributedAoiItem(PlayableObjectBase playableObjectBase)
	{
		AddDistributedAoiItem(playableObjectBase.Cfg, playableObjectBase.id);
	}

	private void AddDistributedAoiItem(PlayableObjectConfig objectCfg, int playableObjectId)
	{
		if (!m_IsDistributedAoi || isDisableNodeAoiMode || m_ObjectIdAoiRangeDic.ContainsKey(playableObjectId) || objectCfg == null)
		{
			return;
		}
		int spawnerId = objectCfg.spawnerId;
		if (spawnerId == 0)
		{
			return;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (!(data == null))
		{
			ObjectAoiRange value = new ObjectAoiRange
			{
				pos = objectCfg.bornPos + Pos,
				aoiRange = data.aoiRange
			};
			if (CreateAoiItem(value.pos, playableObjectId, alwaysShow, value.aoiRange) > 0)
			{
				m_ObjectIdAoiRangeDic.set_Item(playableObjectId, value);
				m_ItemObjIdAddedAfterInit.Add(playableObjectId);
			}
		}
	}

	private void InitAoiItems()
	{
		if (isDisableNodeAoiMode)
		{
			return;
		}
		TDPlayable config = Config;
		if (SkipCreateAfterFinished())
		{
			return;
		}
		List<List<float>> objectAoiRanges = config.GetObjectAoiRanges();
		if (objectAoiRanges != null)
		{
			foreach (List<float> item in objectAoiRanges)
			{
				if (item.Count != 5 || item.get_Item(0) < 0f)
				{
					MJLog.LogError("玩法{0}的初始对象Aoi范围配置有误", id, ELogModule.Playable);
					continue;
				}
				int num = (int)item.get_Item(0);
				int num2 = (int)item.get_Item(1);
				if (m_ObjectIdAoiRangeDic.ContainsKey(num))
				{
					MJLog.LogError("玩法{0}的初始对象Aoi范围配置有误,子对象id {1}对应配置重复", id, num, ELogModule.Playable);
					continue;
				}
				TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(num2);
				if (data == null)
				{
					MJLog.LogError("玩法{0}的初始对象Aoi范围配置有误,子对象id {1}对应配置spawner{2}不合法", id, num, num2, ELogModule.Playable);
					continue;
				}
				m_ObjectIdAoiRangeDic.set_Item(num, new ObjectAoiRange
				{
					pos = Pos + new Vector3(item.get_Item(2), item.get_Item(3), item.get_Item(4)),
					aoiRange = data.aoiRange
				});
			}
		}
		m_IsDistributedAoi = m_ObjectIdAoiRangeDic.Count > 0;
		if (m_IsDistributedAoi)
		{
			foreach (System.Collections.Generic.KeyValuePair<int, ObjectAoiRange> item2 in m_ObjectIdAoiRangeDic)
			{
				int key = item2.Key;
				ObjectAoiRange value = item2.Value;
				CreateAoiItem(value.pos, key, alwaysShow, value.aoiRange);
			}
			return;
		}
		int num3 = CreateAoiItem(Pos, -1, alwaysShow, config.aoiRange);
		if (num3 > 0)
		{
			int createHeight = WorldAOIMgr.GetCreateHeight(EAOICheckType.PlayableItem);
			int num4 = (int)(0.5f * config.aoiRange);
			if (createHeight > 0 && num4 > createHeight && AzurWorld.AOI.GetRangeCheckDict().TryGetValue(num3, out var value2))
			{
				value2.SetHeightDist(num4);
			}
		}
	}

	private int CreateAoiItem(Vector3 pos, int objectId, bool isAlways, float aoiRange)
	{
		AOIBaseInfo baseData = new AOIBaseInfo
		{
			isAlways = isAlways,
			pos = pos,
			logicType = EAOILogicType.PlayableUnit,
			createSource = EAOIItemCreateSource.Playable,
			aoiRange = aoiRange
		};
		PlayableUnitNodeCreateData createData = new PlayableUnitNodeCreateData
		{
			id = id,
			playableObjectId = objectId,
			unit = this,
			onItemInRange = OnAoiItemInRange,
			onItemOutOfRange = OnAoiItemOutOfRange
		};
		int num = AzurWorld.AOI.CreatePlayableNode(baseData, createData);
		if (num > 0)
		{
			m_AoiItemSidObjectIdDic.set_Item(num, objectId);
		}
		else
		{
			MJLog.LogError("玩法创建aoi item失败!玩法id:{0},是否是分布式aoi:{1},对应子对象id:{2}", id, m_IsDistributedAoi, objectId, ELogModule.Playable);
		}
		return num;
	}

	private void ReleaseAoiItems()
	{
		SetIgnoreAoi(ignore: false);
		if (isDisableNodeAoiMode)
		{
			return;
		}
		if (m_AoiItemSidObjectIdDic.Count > 0)
		{
			List<int> list = AzurCollectionPool<List<int>, int>.Get();
			list.Clear();
			list.AddRange(m_AoiItemSidObjectIdDic.Keys);
			foreach (int item in list)
			{
				AzurWorld.AOI.RemoveItem(item);
			}
			AzurCollectionPool<List<int>, int>.Release(list);
			m_AoiItemSidObjectIdDic.Clear();
		}
		m_AoiItemInRange.Clear();
		m_ObjectIdAoiRangeDic.Clear();
		m_ItemObjIdAddedAfterInit.Clear();
		m_IsDistributedAoi = false;
	}

	private void ReleaseAoiItemsAddAfterInit()
	{
		if (isDisableNodeAoiMode)
		{
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.Clear();
		foreach (System.Collections.Generic.KeyValuePair<int, int> item in m_AoiItemSidObjectIdDic)
		{
			if (m_ItemObjIdAddedAfterInit.Contains(item.Value))
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			AzurWorld.AOI.RemoveItem(item2);
			m_AoiItemSidObjectIdDic.Remove(item2, out var _);
			m_AoiItemInRange.Remove(item2);
		}
		AzurCollectionPool<List<int>, int>.Release(list);
		foreach (int item3 in m_ItemObjIdAddedAfterInit)
		{
			m_ObjectIdAoiRangeDic.Remove(item3);
		}
		m_ItemObjIdAddedAfterInit.Clear();
	}

	private void OnAoiItemInRange(int itemSid)
	{
		if (m_AoiItemSidObjectIdDic.ContainsKey(itemSid) && m_AoiItemInRange.Add(itemSid))
		{
			CreatePlayableNodeInternal();
		}
	}

	private void OnAoiItemOutOfRange(int itemSid)
	{
		if (m_AoiItemSidObjectIdDic.TryGetValue(itemSid, out var _) && m_AoiItemInRange.Remove(itemSid))
		{
			CheckAndDisposePlayableNode();
		}
	}

	public void CreatePlayableNode()
	{
		if (isDisableNodeAoiMode)
		{
			CreatePlayableNodeInternal();
		}
	}

	private void CreatePlayableNodeInternal()
	{
		if (node == null && !SkipCreateAfterFinished())
		{
			node = PoolManager.Instance.FastGet<PlayableUnitNode>();
			node.OnCreate(this);
		}
	}

	private bool SkipCreateAfterFinished()
	{
		if (Config.canRestart == 0 && StoreManager.GetStore<PlayableStore>().CheckAllRewardClaimed((uint)id))
		{
			return true;
		}
		return false;
	}

	public void DestroyPlayableNode()
	{
		if (isDisableNodeAoiMode)
		{
			CheckAndDisposePlayableNode();
		}
	}

	private void CheckAndDisposePlayableNode()
	{
		if (node != null && m_AoiItemInRange.Count <= 0)
		{
			node.OnReset();
			PoolManager.Instance.FastRecycle(node);
			ReleaseAoiItemsAddAfterInit();
			node = null;
		}
	}

	internal void CreatePlayableObjects(PlayableConfig configAsset)
	{
		if (configAsset == null)
		{
			return;
		}
		useNewPlayableFramework = configAsset.isNewFramework;
		if (useNewPlayableFramework)
		{
			CreatePlayableObjects_New(configAsset);
			return;
		}
		PlayableInfo playableInfo = StoreManager.GetStore<PlayableStore>().GetPlayableInfo((uint)id);
		for (int i = 0; i < configAsset.objects.Count; i++)
		{
			PlayableObjectConfig playableObjectConfig = configAsset.objects.get_Item(i);
			PlayableObject obj = null;
			if (!playableObjectConfig.forceReset && TryGetCachedPlayableObjectsForReset(i, out obj))
			{
				WorldEntity entity = obj.entity;
				if (entity != null && entity.IsValid())
				{
					RelativeTransform transform = entity.data.transform;
					if (transform?.transform != null)
					{
						transform.SetParent(node.RootTrans);
						transform.transform.gameObject.GetComponent<FlowScriptController>()?.RestartBehaviour();
						transform.transform.gameObject.GetComponent<BehaviourTreeOwner>()?.RestartBehaviour();
					}
				}
				else
				{
					obj = null;
				}
			}
			if (obj == null)
			{
				obj = AzurWorld.unitMatrix.ProduceAzurUnit<PlayableObject>();
			}
			obj.OnEntityCreated -= OnEntityCreate;
			obj.OnEntityCreated += OnEntityCreate;
			if (playableObjectConfig.autoGenerate)
			{
				m_InitWaitEntity.Add(obj);
			}
			obj.Create(VarList.Get() < i < this < playableObjectConfig < playableInfo?.GetSubInfo(i));
			m_PlayableObjects.Add(obj);
			obj.SetIgnoreAoi(m_IsIgnoreAOI);
		}
		for (int j = 0; j < m_PlayableObjects.Count; j++)
		{
			m_PlayableObjects.get_Item(j).GetComponent<PlayableObjectCreateDependencyComponent>()?.OnPlayableObjectsCreated();
		}
		DisposeCachedPlayableObjects();
	}

	internal void CreatePlayableObjects_New(PlayableConfig configAsset)
	{
		PlayableInfo playableInfo = StoreManager.GetStore<PlayableStore>().GetPlayableInfo((uint)id);
		for (int i = 0; i < configAsset.objects.Count; i++)
		{
			PlayableObjectConfig playableObjectConfig = configAsset.objects.get_Item(i);
			PlayableObjectBase playableObjectBase = null;
			playableObjectBase = AzurWorld.unitMatrix.ProduceAzurUnit<PlayableObjectSpawner>();
			playableObjectBase.Create(VarList.Get() < playableObjectConfig.id < this < playableObjectConfig < playableInfo?.GetSubInfo(i));
			m_NewPlayableObjects.Add(playableObjectBase);
			m_PlayableObjDic.Add(playableObjectBase.id, playableObjectBase);
			playableObjectBase.SetIgnoreAoi(m_IsIgnoreAOI);
		}
		m_NewPlayableObjects.Sort((PlayableObjectBase a, PlayableObjectBase b) => a.id.CompareTo(b.id));
		for (int num = 0; num < m_NewPlayableObjects.Count; num++)
		{
			m_NewPlayableObjects.get_Item(num).GetComponent<PlayableObjectCreateDependencyComponent>()?.OnPlayableObjectsCreated();
		}
		DisposeCachedPlayableObjects();
	}

	internal void DestroyPlayableObjects()
	{
		if (useNewPlayableFramework)
		{
			if (m_NewPlayableObjects.Count == 0)
			{
				return;
			}
			for (int i = 0; i < m_NewPlayableObjects.Count; i++)
			{
				m_NewPlayableObjects.get_Item(i).GetComponent<PlayableObjectCreateDependencyComponent>()?.OnPlayableObjectsDestroying();
			}
			foreach (PlayableObjectBase newPlayableObject in m_NewPlayableObjects)
			{
				AzurWorld.unitMatrix.RecycleAzurUnit(newPlayableObject);
			}
			m_NewPlayableObjects.Clear();
			m_PlayableObjDic.Clear();
		}
		else
		{
			if (m_PlayableObjects.Count <= 0)
			{
				return;
			}
			for (int j = 0; j < m_PlayableObjects.Count; j++)
			{
				m_PlayableObjects.get_Item(j).GetComponent<PlayableObjectCreateDependencyComponent>()?.OnPlayableObjectsDestroying();
			}
			foreach (PlayableObject playableObject in m_PlayableObjects)
			{
				playableObject.OnEntityCreated -= OnEntityCreate;
				AzurWorld.unitMatrix.RecycleAzurUnit(playableObject);
			}
			m_PlayableObjects.Clear();
		}
	}

	private void OnEntityCreate(PlayableObject playable)
	{
		playable.OnEntityCreated -= OnEntityCreate;
		m_InitWaitEntity.Remove(playable);
		if (m_InitWaitEntity.Count == 0)
		{
			OnInitDone();
		}
	}

	private void OnInitDone()
	{
		node?.CheckAndDispatchPendingOtherUnitEvents();
	}

	public bool TryGetPlayableObject(int id, out PlayableObjectBase target)
	{
		target = null;
		if (m_PlayableObjDic.TryGetValue(id, out var value))
		{
			target = value;
			return true;
		}
		return false;
	}

	public bool TryGetFirstPlayableObject(string tag, out PlayableObjectBase target)
	{
		target = null;
		foreach (PlayableObjectBase newPlayableObject in m_NewPlayableObjects)
		{
			if (newPlayableObject.tag == tag)
			{
				target = newPlayableObject;
				return true;
			}
		}
		return false;
	}

	public bool TryGetPlayableObjects(string tag, ref List<PlayableObjectBase> resultList)
	{
		if (resultList == null)
		{
			return false;
		}
		foreach (PlayableObjectBase newPlayableObject in m_NewPlayableObjects)
		{
			if (newPlayableObject.tag == tag)
			{
				resultList.Add(newPlayableObject);
			}
		}
		return resultList.Count > 0;
	}

	public List<PlayableObjectBase> TryGetPlayableObjects(string tag)
	{
		List<PlayableObjectBase> list = new List<PlayableObjectBase>();
		foreach (PlayableObjectBase newPlayableObject in m_NewPlayableObjects)
		{
			if (newPlayableObject.tag == tag)
			{
				list.Add(newPlayableObject);
			}
		}
		return list;
	}

	public int GetFirstPlayableObjectBaseIdx_ByTag(string tag)
	{
		int result = -1;
		foreach (PlayableObjectBase newPlayableObject in m_NewPlayableObjects)
		{
			if (newPlayableObject.tag == tag)
			{
				result = m_NewPlayableObjects.IndexOf(newPlayableObject);
				break;
			}
		}
		return result;
	}

	internal void CachePlayableObjectsForReset()
	{
		if (useNewPlayableFramework)
		{
			List<int> list = AzurCollectionPool<List<int>, int>.Get();
			list.Clear();
			foreach (System.Collections.Generic.KeyValuePair<int, PlayableObjectBase> item in m_PlayableObjDic)
			{
				PlayableObjectBase value = item.Value;
				if (!value.isForceReset)
				{
					value.GetComponent<PlayableObjectCreateDependencyComponent>()?.OnPlayableObjectsDestroying();
					m_CachePlayableObjBaseDic.Add(value.id, value);
					list.Add(item.Key);
					m_NewPlayableObjects.Remove(value);
				}
			}
			foreach (int item2 in list)
			{
				m_PlayableObjDic.Remove(item2);
			}
			AzurCollectionPool<List<int>, int>.Release(list);
			return;
		}
		for (int num = m_PlayableObjects.Count - 1; num >= 0; num--)
		{
			PlayableObject playableObject = m_PlayableObjects.get_Item(num);
			playableObject.OnEntityCreated -= OnEntityCreate;
			RelativeTransform relativeTransform = playableObject.entity?.data?.transform;
			if (!playableObject.IsForceReset() && relativeTransform?.parent != null)
			{
				playableObject.GetComponent<PlayableObjectCreateDependencyComponent>()?.OnPlayableObjectsDestroying();
				playableObject.OnEntityDestroyed += OnCachePlayableObjectEntityDestroyed;
				relativeTransform.SetParent(relativeTransform.parent.parent);
				relativeTransform.gameObject.GetComponent<FlowScriptController>()?.PauseBehaviour();
				relativeTransform.gameObject.GetComponent<BehaviourTreeOwner>()?.PauseBehaviour();
				m_CachePlayableObjDic.Add(playableObject.id, playableObject);
				m_PlayableObjects.RemoveAt(num);
			}
		}
	}

	internal bool TryGetCachedPlayableObjectsForReset(int playableObjectId, out PlayableObject obj)
	{
		if (m_CachePlayableObjDic.TryGetValue(playableObjectId, out obj))
		{
			obj.OnEntityDestroyed -= OnCachePlayableObjectEntityDestroyed;
			m_CachePlayableObjDic.Remove(playableObjectId);
			WorldEntity entity = obj.entity;
			if (entity != null && entity.IsValid())
			{
				return true;
			}
			AzurWorld.unitMatrix.RecycleAzurUnit(obj);
		}
		return false;
	}

	private void OnCachePlayableObjectEntityDestroyed(PlayableObject obj, int _)
	{
		if (obj != null)
		{
			RemoveResetCachedPlayableObject(obj.id, recycleObj: true);
		}
	}

	internal void RemoveResetCachedPlayableObject(int objId, bool recycleObj = false)
	{
		PlayableObject value2;
		if (useNewPlayableFramework)
		{
			if (m_CachePlayableObjBaseDic.TryGetValue(objId, out var value))
			{
				if (recycleObj)
				{
					AzurWorld.unitMatrix.RecycleAzurUnit(value);
				}
				m_CachePlayableObjBaseDic.Remove(objId);
			}
		}
		else if (m_CachePlayableObjDic.TryGetValue(objId, out value2))
		{
			if (recycleObj)
			{
				AzurWorld.unitMatrix.RecycleAzurUnit(value2);
			}
			m_CachePlayableObjDic.Remove(objId);
		}
	}

	internal void DisposeCachedPlayableObjects()
	{
		foreach (PlayableObject value in m_CachePlayableObjDic.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
		}
		m_CachePlayableObjDic.Clear();
		foreach (PlayableObjectBase value2 in m_CachePlayableObjBaseDic.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value2);
		}
		m_CachePlayableObjBaseDic.Clear();
	}
}
