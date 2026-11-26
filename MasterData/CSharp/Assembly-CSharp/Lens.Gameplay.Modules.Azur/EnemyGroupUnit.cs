using System;
using System.Collections.Generic;
using Azur.Gameplay.Config;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.DungeonDebug;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur.SimpleFSM;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupUnit : AzurUnit
{
	public const string ForbidLeaveBattle = "ForbidLeaveBattle";

	private bool m_StopFillDisplaySlot;

	private int m_BattlePerformEnemyCount;

	public static int s_GMEnemyMaxCount = 100;

	public readonly EventListHandler<EnemyGroupUnit> EventOnLastEnemyDying = new EventListHandler<EnemyGroupUnit>();

	public readonly EventListHandler<EnemyGroupUnit> EventOnLastEnemyDead = new EventListHandler<EnemyGroupUnit>();

	public readonly EventListHandler<EnemyGroupUnit, int> EventOnEnemyCreated = new EventListHandler<EnemyGroupUnit, int>();

	public readonly EventListHandler<EnemyGroupUnit, int> EventOnEnemyRemoved = new EventListHandler<EnemyGroupUnit, int>();

	public readonly EventListHandler<EnemyGroupUnit> EventOnAllEnemyCreated = new EventListHandler<EnemyGroupUnit>();

	public readonly EventListHandler<EnemyGroupUnit> EventOnAllEnemyRemoved = new EventListHandler<EnemyGroupUnit>();

	public readonly EventListHandler<EnemyGroupUnit, int> EventOnEnemyCountChange = new EventListHandler<EnemyGroupUnit, int>();

	public readonly EventListHandler<EnemyGroupUnit> EventOnNeedUpdateStateChange = new EventListHandler<EnemyGroupUnit>();

	public readonly EventListHandler<EnemyGroupUnit> EventOnAllEnemyDissolved = new EventListHandler<EnemyGroupUnit>();

	private int m_ReplayBattleStoryTimerId = -1;

	private bool m_HasRuntimeCampType;

	private ECampType m_RuntimeCampType;

	private IPropertyVariable m_PropertyVariable;

	private EventListHandler<bool, FightSetInfo> BattleRelationChangeEvent = new EventListHandler<bool, FightSetInfo>();

	public int belongTaskId;

	private SimpleStateMachine m_StateMachine;

	private EnemyGroupBattleContext m_BattleContext;

	private IReadOnlyList<EnemyDisplaySlot> m_DisplaySlotList;

	private List<int> m_DisplayIndexList;

	private List<EnemyUnit> m_EnemyUnitList;

	private List<EnemyUnit> m_RefEnemyUnitList;

	private HashSet<FightSetInfo> m_TempleSetList = new HashSet<FightSetInfo>();

	private int m_SpecialIndex;

	private int m_SpecialTypeParam;

	private int m_SpecialColorParam;

	private int m_ColorfulIdParam;

	private float m_WaitingEnterBattleLeftTime;

	private float m_WaitingLeaveBattleLeftTime;

	private bool m_ForbidEnterBattle;

	private int m_LockFlag;

	private const float MAX_WAIT_REMOVE_LOCK_BATTLE_TIME = 3f;

	private bool m_IsWaitRemove;

	private float m_WaitRemovePassTime;

	private float m_CustomAoiRange;

	internal bool hideViewWhenCreate;

	private readonly Dictionary<ulong, EnemyUnit> m_ServerAgentUnits = new Dictionary<ulong, EnemyUnit>();

	private readonly Dictionary<ulong, ESvrObjPresenceState> m_PendingServerPresenceStates = new Dictionary<ulong, ESvrObjPresenceState>();

	private readonly HashSet<ulong> m_ServerPresenceAgentUids = new HashSet<ulong>();

	private int m_DissolvingCount;

	private bool m_IsFillingEnemy;

	private List<int> m_dynamicEnemyIdList;

	private int m_dynamicAllServerEnemyNum;

	internal bool CanFillDisplaySlot => !m_StopFillDisplaySlot;

	public bool HasAppearanceRebuildPending
	{
		get
		{
			for (int i = 0; i < m_EnemyUnitList.Count; i++)
			{
				if (m_EnemyUnitList.get_Item(i).IsAppearanceRebuildPending)
				{
					return true;
				}
			}
			return false;
		}
	}

	public ulong UUID { get; private set; }

	public FightObjType ObjType { get; private set; }

	public int ObjID { get; private set; }

	public int GroupID { get; private set; }

	public int WorldID { get; private set; }

	public TDWorldEnemyGroup Config { get; private set; }

	public int SpawnerId { get; private set; }

	public bool HasPlayBattleStory { get; set; }

	public bool IsPlayingBattleStory { get; set; }

	public Vector3 GroupCenter { get; private set; }

	public Quaternion GroupRotation { get; private set; }

	public float CorpseTime { get; private set; }

	public EWorldEnemyState CurrentEnemyState
	{
		get
		{
			if (m_StateMachine != null)
			{
				return (EWorldEnemyState)m_StateMachine.CurrentStateID;
			}
			return EWorldEnemyState.World;
		}
	}

	public SimpleStateMachine StateMachine => m_StateMachine;

	public ECampType CampType
	{
		get
		{
			if (!m_HasRuntimeCampType)
			{
				if (Config.campType > 0)
				{
					return (ECampType)Config.campType;
				}
				return ECampType.Monster;
			}
			return m_RuntimeCampType;
		}
	}

	public bool HasRuntimeCampType => m_HasRuntimeCampType;

	public FightSetInfo FightSetInfo
	{
		get
		{
			if (!m_ForbidEnterBattle)
			{
				return new FightSetInfo
				{
					UUID = UUID,
					BattleRelationSetType = EBattleRelationSetType.EnemyGroup,
					CampType = CampType
				};
			}
			return new FightSetInfo
			{
				UUID = UUID,
				BattleRelationSetType = EBattleRelationSetType.Invalid,
				CampType = CampType
			};
		}
	}

	public bool IsForbidEnterBattle
	{
		get
		{
			return m_ForbidEnterBattle;
		}
		set
		{
			m_ForbidEnterBattle = value;
		}
	}

	public bool IsWaitingEnterBattle
	{
		get
		{
			return m_WaitingEnterBattleLeftTime > 0f;
		}
		set
		{
			m_WaitingEnterBattleLeftTime = (value ? 0.5f : 0f);
		}
	}

	public bool IsWaitingLeaveBattle
	{
		get
		{
			return m_WaitingLeaveBattleLeftTime > 0f;
		}
		set
		{
			m_WaitingLeaveBattleLeftTime = (value ? 0.5f : 0f);
		}
	}

	public IPropertyVariable PropertyVariable
	{
		get
		{
			if (m_PropertyVariable == null)
			{
				m_PropertyVariable = ClassManager.Get<DynamicsPropertyData>();
			}
			return m_PropertyVariable;
		}
	}

	public SimpleBlackBoard BlackBoard => m_StateMachine.BlackBoard;

	public EnemyGroupBattleContext BattleContext => m_BattleContext;

	public int CurrentEnemyCount => m_DisplayIndexList.Count;

	public int MaxEnemyCount => m_EnemyUnitList.Count;

	public int NextFillEnemyIndex { get; private set; }

	public bool IsLocked => m_LockFlag > 0;

	public bool NeedUpdate { get; private set; }

	public bool IsObjectControled
	{
		get
		{
			if (AzurWorld.service.map.IsOwningMultiPlayerMode())
			{
				return true;
			}
			if (!AzurWorld.Instance.IsWorldmapObjectNeedSync)
			{
				return true;
			}
			return AzurWorld.service.map.IsObjectControl(ObjID, ObjType);
		}
	}

	public bool IsInMultiPlayerObjectControled
	{
		get
		{
			if (AzurWorld.service.map.IsOwningMultiPlayerMode())
			{
				return false;
			}
			if (!AzurWorld.Instance.IsWorldmapObjectNeedSync)
			{
				return false;
			}
			return AzurWorld.service.map.IsObjectControl(ObjID, ObjType);
		}
	}

	public List<AttScale> attScaleList { get; private set; }

	public List<int> randPropertySkills { get; private set; }

	internal bool IsFromServerSync { get; private set; }

	public bool IsLocalDirectCreate { get; set; }

	public bool isDynamicGroupUnit => ObjType == FightObjType.FOMobMonster;

	protected override void OnCreate(VarList varlist = null)
	{
		if (varlist == null)
		{
			MJLog.LogError("创建怪物组缺少创建参数！");
			return;
		}
		EnemyGroupCreateArgs enemyGroupCreateArgs = (EnemyGroupCreateArgs)varlist.GetObject(0);
		ObjType = enemyGroupCreateArgs.objType;
		ObjID = enemyGroupCreateArgs.objID;
		GroupID = enemyGroupCreateArgs.groupID;
		WorldID = enemyGroupCreateArgs.worldID;
		SpawnerId = enemyGroupCreateArgs.spawnerID;
		GroupCenter = enemyGroupCreateArgs.position;
		GroupRotation = enemyGroupCreateArgs.rotation;
		m_dynamicAllServerEnemyNum = enemyGroupCreateArgs.dyNamicAllServerEnemyNum;
		UUID = EntityManager.GetMonsterUUID(ObjID, 0, ObjType);
		m_CustomAoiRange = enemyGroupCreateArgs.aoiRange;
		belongTaskId = enemyGroupCreateArgs.taskID;
		hideViewWhenCreate = enemyGroupCreateArgs.hideViewWhenCreate;
		CorpseTime = enemyGroupCreateArgs.corpseTime;
		IsFromServerSync = enemyGroupCreateArgs.isFromServerSync;
		IsLocalDirectCreate = !IsFromServerSync && enemyGroupCreateArgs.isLocalDirectCreate;
		if (IsFromServerSync && enemyGroupCreateArgs.isLocalDirectCreate)
		{
			MJLog.LogError("EnemyGroup source conflict. Server sync takes precedence. objType:{0} objId:{1} groupId:{2}", ObjType, ObjID, GroupID, ELogModule.EnemyGroup);
		}
		m_ServerPresenceAgentUids.Clear();
		if (enemyGroupCreateArgs.forceDungeonID > 0)
		{
			SetAttScaleWithForcedDungeonIdAndWorldMapId(enemyGroupCreateArgs.forceDungeonID, enemyGroupCreateArgs.forceWorldMapIdInDungeon);
		}
		else
		{
			attScaleList = EnemyGroupUtil.GetEnemyGroupAttScale(GroupID, UUID, belongTaskId);
		}
		if (enemyGroupCreateArgs.randomPropertySkills != null)
		{
			randPropertySkills = new List<int>();
			randPropertySkills.AddRange(enemyGroupCreateArgs.randomPropertySkills);
		}
		else
		{
			randPropertySkills = null;
		}
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(GroupID);
		if (data == null)
		{
			return;
		}
		if (m_EnemyUnitList == null)
		{
			m_EnemyUnitList = new List<EnemyUnit>();
		}
		if (m_RefEnemyUnitList == null)
		{
			m_RefEnemyUnitList = new List<EnemyUnit>(16);
		}
		if (m_dynamicEnemyIdList == null)
		{
			m_dynamicEnemyIdList = new List<int>();
		}
		Config = data;
		if (!isDynamicGroupUnit)
		{
			List<int> enemyList = GetEnemyList();
			int num = enemyList.Count;
			if (s_GMEnemyMaxCount < 100)
			{
				num = (int)((float)(enemyList.Count * s_GMEnemyMaxCount) / 100f);
			}
			int i = 0;
			for (int num2 = num; i < num2; i++)
			{
				int enemyPackId = enemyList.get_Item(i);
				AddEnemyUnit(i, enemyPackId);
			}
			if (AzurWorld.proxyCenter.TryGetDungeonId(out var _))
			{
				NextFillEnemyIndex = ((Config.maxInstanceLimit > 0) ? Config.maxInstanceLimit : 0);
				if (NextFillEnemyIndex > 0)
				{
					m_IsFillingEnemy = true;
					AzurWorld.visbleMgr.SetEnemyGroupVisible(show: false, UUID, EEntityHideSource.EnemyGroupMaxShow);
					DungeonDebugLogMarker.LogIfDungeon("Disappear", "obj:{0} reason:hide source:EnemyGroupMaxShow", ObjID);
				}
			}
		}
		m_BattleContext = ClassManager.Get<EnemyGroupBattleContext>();
		m_BattleContext.GroupPosition = GroupCenter;
		if (enemyGroupCreateArgs.slots != null && enemyGroupCreateArgs.slots.Count > 0)
		{
			SetDisplaySlots(enemyGroupCreateArgs.slots);
		}
		else
		{
			if (!isDynamicGroupUnit)
			{
				MJLog.LogError("怪物组槽位配置读取不到 ObjId: {0} GroupID ：{1}", ObjID, GroupID, ELogModule.EnemyGroup);
			}
			List<EnemyDisplaySlot> list = new List<EnemyDisplaySlot>();
			list.Add(default);
			SetDisplaySlots(list);
		}
		AddComponent<EnemyGroupNetSyncComponent>();
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(ObjID);
		bool flag = worldMapUnit != null && worldMapUnit.ObjectType == EWorldObjectType.ChestEnemies;
		VarList varList = VarList.Get() < this;
		m_StateMachine = ClassManager.Get<SimpleStateMachine>();
		m_StateMachine.RegisterState<EnemyGroupWorldState>(0, varList);
		m_StateMachine.RegisterState<EnemyGroupBattleState>(1, varList);
		m_StateMachine.RegisterState<EnemyGroupEnteringBattleState>(2, varList);
		m_StateMachine.RegisterState<EnemyGroupLeavingBattleState>(3, varList);
		m_StateMachine.RegisterState<EnemyGroupLosePatienceState>(4, varList);
		if (flag)
		{
			m_StateMachine.RegisterState<EnemyGroupChestEnemyState>(5, varList);
		}
		m_StateMachine.RegisterTransition(SimpleTransition.CreateTransition(2, 1));
		m_StateMachine.RegisterTransition(SimpleTransition.CreateTransition(4, flag ? 5 : 0));
		ChangeState(EWorldEnemyState.World);
		AddComponent<EnemyGroupAIComponent>();
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleRelationChanged, OnEventBattleRelationChange);
		AzurWorld.service.entity.WorldCommonInfo.AddListener(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyGroupState, OnPropertySync);
		AzurWorld.service.entity.WorldCommonInfo.AddListener(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterX, OnPropertySync);
		AzurWorld.service.entity.WorldCommonInfo.AddListener(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterY, OnPropertySync);
		AzurWorld.service.entity.WorldCommonInfo.AddListener(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterZ, OnPropertySync);
		AzurWorld.service.entity.WorldCommonInfo.AddListener(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyGroupRecreate, OnPropertySync);
		OnValid();
	}

	public void SetAttScaleWithForcedDungeonIdAndWorldMapId(int forceDungeonID, int forceWorldMapIDInDungeon)
	{
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(forceDungeonID);
		if (data == null)
		{
			return;
		}
		foreach (var (num2, list2) in data.GetWorldMap2AttScaleDict)
		{
			if (forceWorldMapIDInDungeon > 0 && forceWorldMapIDInDungeon != num2)
			{
				continue;
			}
			attScaleList = list2;
			{
				foreach (AttScale attScale in attScaleList)
				{
					_ = attScale;
				}
				break;
			}
		}
	}

	public void SetAttScaleWithForcedDungeonGroupIdAndOrder(int forceDungeonGroupID, int forcedDungeonOrder)
	{
		int dungeonIdByGroupAndOrder = TDDungeonTable.GetDungeonIdByGroupAndOrder(forceDungeonGroupID, forcedDungeonOrder);
		if (dungeonIdByGroupAndOrder <= 0)
		{
			return;
		}
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonIdByGroupAndOrder);
		if (data == null)
		{
			return;
		}
		using IEnumerator<KeyValuePair<int, List<AttScale>>> enumerator = data.GetWorldMap2AttScaleDict.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return;
		}
		var (_, list2) = enumerator.Current;
		attScaleList = list2;
		foreach (AttScale attScale in attScaleList)
		{
			_ = attScale;
		}
	}

	private void AddEnemyUnit(int idx, int enemyPackId)
	{
		EnemyUnit enemyUnit = AzurWorld.unitMatrix.ProduceAzurUnit<EnemyUnit>();
		enemyUnit.Create(VarList.Get() < this < idx < enemyPackId);
		m_EnemyUnitList.Add(enemyUnit);
		enemyUnit.EventOnEnemyEntityCreate += OnEnemyEntityCreated;
		enemyUnit.EventOnEnemyEntityDestroy += OnEnemyEntityRemoved;
		enemyUnit.EventOnEnemyRemoved += OnEnemyEntityRemoved;
		enemyUnit.EventOnEnemyDying += OnEnemyDying;
		enemyUnit.EventOnEnemyDead += OnEnemyDead;
		enemyUnit.EventOnEnemyRefresh += OnEnemyUnitStateChange;
	}

	protected override void OnDispose(VarList varlist = null)
	{
		CutOutBattle();
		m_LockFlag = 0;
		InternalUnlock();
		if (m_IsFillingEnemy)
		{
			m_IsFillingEnemy = false;
			for (int i = NextFillEnemyIndex; i < m_EnemyUnitList.Count; i++)
			{
				EnemyUnit enemyUnit = m_EnemyUnitList.get_Item(i);
				if (enemyUnit.IsAlive())
				{
					AzurWorld.visbleMgr.SetEntityVisible(show: true, enemyUnit.EntityID, EEntityHideSource.EnemyGroupMaxShow);
				}
			}
			AzurWorld.visbleMgr.SetEnemyGroupVisible(show: true, UUID, EEntityHideSource.EnemyGroupMaxShow);
		}
		foreach (EnemyUnit enemyUnit2 in m_EnemyUnitList)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(enemyUnit2);
		}
		BattleRelationChangeEvent.Clear();
		m_EnemyUnitList.Clear();
		m_dynamicEnemyIdList.Clear();
		if (m_PropertyVariable != null)
		{
			ClassManager.Free(m_PropertyVariable);
			m_PropertyVariable = null;
		}
		ClassManager.Free(m_StateMachine);
		m_StateMachine = null;
		ClassManager.Free(m_BattleContext);
		m_BattleContext = null;
		m_IsWaitRemove = false;
		m_WaitRemovePassTime = 0f;
		m_SpecialIndex = 0;
		m_SpecialColorParam = 0;
		m_SpecialTypeParam = 0;
		m_ColorfulIdParam = 0;
		NeedUpdate = false;
		EventOnLastEnemyDying.Clear();
		EventOnLastEnemyDead.Clear();
		EventOnEnemyCreated.Clear();
		EventOnEnemyRemoved.Clear();
		EventOnAllEnemyCreated.Clear();
		EventOnAllEnemyRemoved.Clear();
		EventOnEnemyCountChange.Clear();
		EventOnNeedUpdateStateChange.Clear();
		EventOnAllEnemyDissolved.Clear();
		HasPlayBattleStory = false;
		IsPlayingBattleStory = false;
		CancelReplayBattleStoryTimer();
		hideViewWhenCreate = false;
		CorpseTime = 0f;
		IsFromServerSync = false;
		IsLocalDirectCreate = false;
		m_ServerAgentUnits.Clear();
		m_PendingServerPresenceStates.Clear();
		m_ServerPresenceAgentUids.Clear();
		m_StopFillDisplaySlot = false;
		NextFillEnemyIndex = 0;
		m_ForbidEnterBattle = false;
		m_DissolvingCount = 0;
		m_BattlePerformEnemyCount = 0;
		m_HasRuntimeCampType = false;
		m_RuntimeCampType = ECampType.None;
		attScaleList = null;
		randPropertySkills = null;
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleRelationChanged, OnEventBattleRelationChange);
		AzurWorld.service.entity.WorldCommonInfo.RemoveListener(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyGroupState, OnPropertySync);
		AzurWorld.service.entity.WorldCommonInfo.RemoveListener(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterX, OnPropertySync);
		AzurWorld.service.entity.WorldCommonInfo.RemoveListener(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterY, OnPropertySync);
		AzurWorld.service.entity.WorldCommonInfo.RemoveListener(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterZ, OnPropertySync);
		AzurWorld.service.entity.WorldCommonInfo.RemoveListener(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyGroupRecreate, OnPropertySync);
		UUID = 0uL;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_WaitingEnterBattleLeftTime > 0f)
		{
			m_WaitingEnterBattleLeftTime -= deltaTime;
		}
		if (m_WaitingLeaveBattleLeftTime > 0f)
		{
			m_WaitingLeaveBattleLeftTime -= deltaTime;
		}
		for (int num = m_RefEnemyUnitList.Count - 1; num >= 0; num--)
		{
			m_RefEnemyUnitList.get_Item(num).Update(deltaTime);
		}
		HandleWaitRemoveCheck(deltaTime);
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		for (int num = m_RefEnemyUnitList.Count - 1; num >= 0; num--)
		{
			m_RefEnemyUnitList.get_Item(num).WorldUpdate(deltaTime);
		}
		m_StateMachine.Update(deltaTime);
	}

	public override string ToString()
	{
		string text = string.Empty;
		if (m_DisplayIndexList != null)
		{
			text = string.Join(",", m_DisplayIndexList);
		}
		return $"EnemyGroupUnit-{ObjType}-{ObjID}-{CurrentEnemyState}-{IsLocked} - displayListStr: {text}";
	}

	public void EnterBattle(List<int> enemyIndexList = null)
	{
		CancelReplayBattleStoryTimer();
		HasPlayBattleStory = false;
		if (CurrentEnemyState != EWorldEnemyState.Battle && CurrentEnemyState != EWorldEnemyState.EnteringBattle && CurrentEnemyState != EWorldEnemyState.LeavingBattle)
		{
			IsWaitingEnterBattle = false;
			BattleContext.InitBattleInfoByEnemyCount(m_EnemyUnitList.Count);
			ChangeState(EWorldEnemyState.EnteringBattle);
			CheckNeedUpdate();
		}
	}

	public void StartReplayBattleStoryTimer()
	{
		CancelReplayBattleStoryTimer();
		m_ReplayBattleStoryTimerId = TimerMgr.instance.Once(OnReplayBattleStoryTimeout, 10f, "ReplayBattleStory");
	}

	public void CancelReplayBattleStoryTimer()
	{
		if (m_ReplayBattleStoryTimerId != -1)
		{
			TimerMgr.instance.Stop(m_ReplayBattleStoryTimerId);
			m_ReplayBattleStoryTimerId = -1;
		}
	}

	private void OnReplayBattleStoryTimeout(float dt)
	{
		m_ReplayBattleStoryTimerId = -1;
		HasPlayBattleStory = false;
	}

	public void LeaveBattle(List<int> enemyIndexList = null)
	{
		if (CurrentEnemyState != EWorldEnemyState.World && CurrentEnemyState != EWorldEnemyState.LeavingBattle && CurrentEnemyState != EWorldEnemyState.LosePatience)
		{
			IsWaitingLeaveBattle = false;
			ChangeState(EWorldEnemyState.LeavingBattle);
			ChangeState(EWorldEnemyState.World);
			CheckNeedUpdate();
		}
	}

	public void ChestEnemyMimic()
	{
		if (CurrentEnemyState == EWorldEnemyState.World)
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(ObjID);
			if (worldMapUnit != null && worldMapUnit.ObjectType == EWorldObjectType.ChestEnemies)
			{
				IsWaitingLeaveBattle = false;
				ChangeState(EWorldEnemyState.ChestEnemy);
				CheckNeedUpdate();
			}
		}
	}

	public bool ChangeState(EWorldEnemyState newState)
	{
		_ = CurrentEnemyState;
		if (newState == CurrentEnemyState)
		{
			return false;
		}
		if (m_StateMachine.ChangeState((int)newState))
		{
			return true;
		}
		return false;
	}

	public void AddRelationChangeListen(Action<bool, FightSetInfo> listener)
	{
		BattleRelationChangeEvent.Remove(listener);
		BattleRelationChangeEvent.Add(listener);
	}

	public void RemoveRelationChangeListen(Action<bool, FightSetInfo> listener)
	{
		BattleRelationChangeEvent.Remove(listener);
	}

	public bool TryEnterBattleWithAround(float overRadius = -1f)
	{
		if (isDynamicGroupUnit)
		{
			return false;
		}
		Vector3 pos = Vector3.zero;
		float num = 0f;
		if (Config.battleRadius > 0)
		{
			pos = BattleContext.GroupPosition;
		}
		else if (CurrentEnemyState == EWorldEnemyState.Battle)
		{
			pos = BattleContext.BattleCenterPos;
		}
		else
		{
			int num2 = 0;
			foreach (EnemyUnit enemyUnit in m_EnemyUnitList)
			{
				EntityHandle monsterEntity = enemyUnit.monsterEntity;
				if (monsterEntity != null && monsterEntity.entity != null && monsterEntity.entity is MonsterEntity { isAlive: not false } monsterEntity2)
				{
					pos += monsterEntity2.transform.position;
					num = Mathf.Max(monsterEntity2.data.worldProperty.GetFloatProperty("chaseRadius"), num);
					num2++;
				}
			}
			if (num2 <= 0)
			{
				return false;
			}
			pos /= (float)num2;
		}
		if (overRadius <= 0f)
		{
			if (Config.battleRadius > 0)
			{
				num = Config.battleRadius;
			}
			else if (CurrentEnemyState == EWorldEnemyState.Battle)
			{
				num = BattleContext.CheckLeaveRadius;
			}
			overRadius = ((!(num <= 0f)) ? num : BattleConfigManager.Data.forceLeaveBattleRadius);
		}
		m_TempleSetList.Clear();
		float x = overRadius / 2f;
		x = math.max(x, 8f);
		BattleRelationUtil.FindAroundOpposite(pos, 0.8f * overRadius, 0.8f * x, CampType, ref m_TempleSetList);
		foreach (FightSetInfo templeSet in m_TempleSetList)
		{
			WorldHelper.RequestEnterBattle(FightSetInfo, templeSet);
		}
		return m_TempleSetList.Count > 0;
	}

	public void SetDisplaySlots(IReadOnlyList<EnemyDisplaySlot> slots)
	{
		m_DisplaySlotList = slots;
		if (m_DisplayIndexList == null)
		{
			m_DisplayIndexList = new List<int>(slots.Count);
		}
		m_DisplayIndexList.Clear();
		for (int i = 0; i < slots.Count; i++)
		{
			m_DisplayIndexList.Add(i);
		}
	}

	public void SetSpecialParam(int specialIndex = -1, int specialType = 0, int specialColor = 0, int colorfulId = 0)
	{
		if (m_SpecialIndex == specialIndex && m_SpecialTypeParam == specialType && m_SpecialColorParam == specialColor)
		{
			_ = m_ColorfulIdParam;
		}
		m_SpecialIndex = specialIndex;
		m_SpecialTypeParam = specialType;
		m_SpecialColorParam = specialColor;
		m_ColorfulIdParam = colorfulId;
	}

	public void SetStopFillDisplaySlot(bool stop)
	{
		m_StopFillDisplaySlot = stop;
	}

	public void IncrementBattlePerformCount()
	{
		m_BattlePerformEnemyCount++;
	}

	public void DecrementBattlePerformCount()
	{
		if (m_BattlePerformEnemyCount > 0)
		{
			m_BattlePerformEnemyCount--;
		}
	}

	public void FillDisplaySlot(List<int> assignOrder = null, bool withEffect = false, EAOIItemCreateSource createSource = EAOIItemCreateSource.Unknown, int createSourceExpandData = 0, EnemyUnit.CreateLoadPriorityData loadPriorityData = default(EnemyUnit.CreateLoadPriorityData))
	{
		if (m_StopFillDisplaySlot)
		{
			return;
		}
		if (!isDynamicGroupUnit)
		{
			if (assignOrder != null)
			{
				m_DisplayIndexList.Clear();
				m_DisplayIndexList.AddRange(assignOrder);
			}
			else
			{
				m_DisplayIndexList.Clear();
				for (int i = 0; i < m_DisplaySlotList.Count; i++)
				{
					m_DisplayIndexList.Add(i);
				}
			}
		}
		for (int j = 0; j < m_EnemyUnitList.Count; j++)
		{
			EnemyUnit enemyUnit = m_EnemyUnitList.get_Item(j);
			if (isDynamicGroupUnit)
			{
				if (AzurWorld.EnemyGroupMgr.TryGetDynamicServerData(enemyUnit.UUID, out var data))
				{
					Vector3 position = GroupRotation * data.slotData.pos;
					Quaternion rotation = GroupRotation * data.slotData.rot;
					bool flag = m_SpecialIndex == j;
					int specialType = (flag ? m_SpecialTypeParam : 0);
					int specialColor = (flag ? m_SpecialColorParam : 0);
					int colorfulId = (flag ? m_ColorfulIdParam : 0);
					enemyUnit.CreateEntity(position, rotation, Lens.Gameplay.Modules.BigWorld.EEntityScene.World, withEffect, specialType, specialColor, colorfulId, isBattleCreate: false, m_CustomAoiRange, createSource, createSourceExpandData, loadPriorityData);
				}
				else
				{
					MJLog.LogError("动态怪物组 因为找不到对应服务器数据，因此 Disappear,  enemyUnit: {enemyUnit}", ELogModule.EnemyGroup);
					enemyUnit.Disappear();
				}
				continue;
			}
			int num = m_DisplayIndexList.IndexOf(j);
			if (num < 0)
			{
				enemyUnit.Disappear();
				continue;
			}
			if (num >= m_DisplaySlotList.Count)
			{
				MJLog.LogError("怪物组显示Index大于了槽位配置数据, 怪物组 ObjID: {0} | GroupId: {1}", ObjID, GroupID, ELogModule.EnemyGroup);
				enemyUnit.Disappear();
				continue;
			}
			EnemyDisplaySlot enemyDisplaySlot = m_DisplaySlotList.get_Item(num);
			Vector3 position2 = GroupCenter + GroupRotation * enemyDisplaySlot.pos;
			Quaternion rotation2 = GroupRotation * enemyDisplaySlot.rot;
			bool flag2 = m_SpecialIndex == j;
			int specialType2 = (flag2 ? m_SpecialTypeParam : 0);
			int specialColor2 = (flag2 ? m_SpecialColorParam : 0);
			int colorfulId2 = (flag2 ? m_ColorfulIdParam : 0);
			enemyUnit.CreateEntity(position2, rotation2, Lens.Gameplay.Modules.BigWorld.EEntityScene.World, withEffect, specialType2, specialColor2, colorfulId2, isBattleCreate: false, m_CustomAoiRange, createSource, createSourceExpandData, loadPriorityData);
		}
	}

	public bool NeedWaitBattleAllDead()
	{
		if (isLock(EEnemyGroupLockSource.Battle) && MaxEnemyCount > 0)
		{
			return IsAllEnemyEntityRemovedOrDead();
		}
		return false;
	}

	public void DissolveAllEnemy()
	{
		m_DissolvingCount = 0;
		for (int i = 0; i < m_EnemyUnitList.Count; i++)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_EnemyUnitList.get_Item(i).EntityID);
			if (aliveEntity != null && aliveEntity.entity != null)
			{
				m_DissolvingCount++;
				aliveEntity.entity.state.ChangeState(EFsmStateType.Dissolve);
			}
		}
	}

	public void OnEnemyDissolveEnd()
	{
		m_DissolvingCount--;
		if (m_DissolvingCount <= 0)
		{
			m_DissolvingCount = 0;
			EventOnAllEnemyDissolved.Invoke(this);
		}
	}

	public bool isLock(EEnemyGroupLockSource lockSource)
	{
		return (m_LockFlag & (1 << (int)lockSource)) != 0;
	}

	public void Lock(EEnemyGroupLockSource lockSource)
	{
		bool isLocked = IsLocked;
		m_LockFlag |= 1 << (int)lockSource;
		if (isLocked != IsLocked)
		{
			InternalLock();
		}
	}

	public void Unlock(EEnemyGroupLockSource lockSource)
	{
		bool isLocked = IsLocked;
		m_LockFlag &= ~(1 << (int)lockSource);
		if (isLocked != IsLocked)
		{
			InternalUnlock();
		}
	}

	public void CheckNeedUpdate()
	{
		bool flag = m_RefEnemyUnitList.Count > 0 || CurrentEnemyState != EWorldEnemyState.World;
		if (flag != NeedUpdate)
		{
			NeedUpdate = flag;
			EventOnNeedUpdateStateChange.Invoke(this);
		}
	}

	public ulong GetAliveEnemyUnitUUID()
	{
		for (int i = 0; i < m_EnemyUnitList.Count; i++)
		{
			if (m_EnemyUnitList.get_Item(i).IsAlive())
			{
				return m_EnemyUnitList.get_Item(i).UUID;
			}
		}
		return UUID;
	}

	public void ClearBattleContextInfoEnterBattle()
	{
		BattleContext.LeaveBattlePassTimeDict.Clear();
		BattleContext.ForceLeaveBattlePassTimeDict.Clear();
	}

	public void CutOutBattle()
	{
		if (CurrentEnemyState == EWorldEnemyState.Battle || CurrentEnemyState == EWorldEnemyState.EnteringBattle)
		{
			WorldHelper.RequestExitBattleWithAll(FightSetInfo);
			ChangeState(EWorldEnemyState.LeavingBattle);
			ChangeState(EWorldEnemyState.World);
			WorldHelper.WorldEnemyReset(this);
		}
		else if (CurrentEnemyState == EWorldEnemyState.LeavingBattle)
		{
			ChangeState(EWorldEnemyState.World);
			WorldHelper.WorldEnemyReset(this);
		}
		else if (CurrentEnemyState == EWorldEnemyState.LosePatience)
		{
			ChangeState(EWorldEnemyState.World);
			WorldHelper.WorldEnemyReset(this);
		}
		CheckNeedUpdate();
	}

	public void ForceResetToSpawnPoint()
	{
		if (CurrentEnemyState == EWorldEnemyState.Battle || CurrentEnemyState == EWorldEnemyState.EnteringBattle)
		{
			WorldHelper.RequestExitBattleWithAll(FightSetInfo);
		}
		if (CurrentEnemyState != EWorldEnemyState.World)
		{
			ChangeState(EWorldEnemyState.LeavingBattle);
			ChangeState(EWorldEnemyState.World);
		}
		for (int i = 0; i < MaxEnemyCount; i++)
		{
			EnemyUnit enemyUnitByEnemyIndex = GetEnemyUnitByEnemyIndex(i);
			if (enemyUnitByEnemyIndex.EntityID != 0)
			{
				Vector3 bornPosition = enemyUnitByEnemyIndex.BornPosition;
				Quaternion bornRotation = enemyUnitByEnemyIndex.BornRotation;
				int specialTypeParam = enemyUnitByEnemyIndex.SpecialTypeParam;
				int specialColorParam = enemyUnitByEnemyIndex.SpecialColorParam;
				int colorfulId = enemyUnitByEnemyIndex.ColorfulId;
				enemyUnitByEnemyIndex.RemoveEnemy();
				enemyUnitByEnemyIndex.CreateEntity(bornPosition, bornRotation, Lens.Gameplay.Modules.BigWorld.EEntityScene.World, withEffect: false, specialTypeParam, specialColorParam, colorfulId);
			}
		}
		WorldHelper.WorldEnemyReset(this);
		CheckNeedUpdate();
	}

	public void ClearCachePos()
	{
		for (int i = 0; i < m_EnemyUnitList.Count; i++)
		{
			m_EnemyUnitList.get_Item(i).ClearCachePos();
		}
	}

	public void SetWaitRemove(bool waitRemove)
	{
		m_IsWaitRemove = waitRemove;
		m_WaitRemovePassTime = 0f;
	}

	public void HandleWaitRemoveCheck(float deltaTime)
	{
		if (m_IsWaitRemove)
		{
			m_WaitRemovePassTime += deltaTime;
			if (m_WaitRemovePassTime >= 3f)
			{
				Unlock(EEnemyGroupLockSource.Battle);
			}
		}
	}

	public void RefreshObjectControlState()
	{
		for (int i = 0; i < m_EnemyUnitList.Count; i++)
		{
			m_EnemyUnitList.get_Item(i).RefreshObjectControlState();
		}
	}

	private void OnEnemyDying(EnemyUnit enemyUnit, bool isHpZeroRemve)
	{
		if (!isHpZeroRemve)
		{
			BattleContext.LastDeadMonsterEntityID = enemyUnit.EntityID;
		}
		if (GetAliveEnemyCount() == 0)
		{
			BattleContext.LeaveBattleReason = ELeaveBattleReason.MonsterAllDie;
			if (CurrentEnemyState == EWorldEnemyState.EnteringBattle)
			{
				ChangeState(EWorldEnemyState.Battle);
				ChangeState(EWorldEnemyState.LeavingBattle);
			}
			else if (CurrentEnemyState == EWorldEnemyState.Battle)
			{
				ChangeState(EWorldEnemyState.LeavingBattle);
			}
			else if (CurrentEnemyState != EWorldEnemyState.LosePatience)
			{
				_ = CurrentEnemyState;
			}
			EventOnLastEnemyDying.Invoke(this);
			CheckNeedUpdate();
		}
		else if (!m_StopFillDisplaySlot && m_BattlePerformEnemyCount <= 0 && !isHpZeroRemve && !isDynamicGroupUnit && 0 < NextFillEnemyIndex && NextFillEnemyIndex < m_EnemyUnitList.Count)
		{
			EnemyUnit enemyUnit2 = m_EnemyUnitList.get_Item(NextFillEnemyIndex);
			if (enemyUnit2.IsAlive())
			{
				AzurWorld.visbleMgr.SetEntityVisible(show: true, enemyUnit2.EntityID, EEntityHideSource.EnemyGroupMaxShow);
				AzurWorld.visbleMgr.SetEntityVisible(show: true, enemyUnit2.EntityID, EEntityHideSource.DungeonPreloadHide);
			}
			NextFillEnemyIndex++;
		}
	}

	private void OnEnemyDead(EnemyUnit enemyUnit)
	{
		if (GetExistEnemyCount() == 0)
		{
			BattleContext.LeaveBattleReason = ELeaveBattleReason.MonsterAllDie;
			if (CurrentEnemyState == EWorldEnemyState.LeavingBattle)
			{
				ChangeState(EWorldEnemyState.World);
			}
			else
			{
				_ = CurrentEnemyState;
				_ = 4;
			}
			EventOnLastEnemyDead.Invoke(this);
			CheckNeedUpdate();
		}
	}

	private void OnEnemyEntityCreated(EnemyUnit enemyUnit)
	{
		EventOnEnemyCreated.Invoke(this, enemyUnit.ObjIndex);
		if (!IsAllEnemyEntityCreated())
		{
			return;
		}
		EventOnAllEnemyCreated.Invoke(this);
		AzurWorld.EnemyGroupMgr.Dispatch(EnemyGroupEvent.EnemyGroupUnitAllCreated, VarList.Get() < (int)ObjType < UUID);
		if (!m_IsFillingEnemy)
		{
			return;
		}
		for (int i = NextFillEnemyIndex; i < m_EnemyUnitList.Count; i++)
		{
			EnemyUnit enemyUnit2 = m_EnemyUnitList.get_Item(i);
			if (enemyUnit2.IsAlive())
			{
				AzurWorld.visbleMgr.SetEntityVisible(show: false, enemyUnit2.EntityID, EEntityHideSource.EnemyGroupMaxShow);
				DungeonDebugLogMarker.LogIfDungeon("Disappear", "obj:{0} reason:hide source:EnemyGroupMaxShow entity:{1} index:{2}", ObjID, enemyUnit2.EntityID, enemyUnit2.ObjIndex);
			}
		}
		AzurWorld.visbleMgr.SetEnemyGroupVisible(show: true, UUID, EEntityHideSource.EnemyGroupMaxShow);
	}

	private void OnEnemyEntityRemoved(EnemyUnit enemyUnit)
	{
		EventOnEnemyRemoved.Invoke(this, enemyUnit.ObjIndex);
		if ((AzurWorld.AOI == null || !AzurWorld.AOI.IsClearingScene) && IsAllEnemyEntityRemoved())
		{
			CheckState();
			EventOnAllEnemyRemoved.Invoke(this);
		}
	}

	public void NotifyEnemyReplacedDuringBattleStory(int objIndex)
	{
		if (IsPlayingBattleStory)
		{
			EventOnEnemyRemoved.Invoke(this, objIndex);
		}
	}

	private void OnEnemyUnitStateChange(EnemyUnit unit)
	{
		if (unit.isCanUpdate)
		{
			if (m_RefEnemyUnitList.Contains(unit))
			{
				return;
			}
			m_RefEnemyUnitList.Add(unit);
		}
		else
		{
			m_RefEnemyUnitList.Remove(unit);
		}
		CheckNeedUpdate();
	}

	private void OnEventBattleRelationChange(EBattleEvents id, VarList args)
	{
		bool value = args.GetBool(0);
		CommonArgs obj = args.GetObject(1) as CommonArgs;
		FightSetInfo value2 = obj.GetValue<FightSetInfo>("SrcFightSet");
		FightSetInfo value3 = obj.GetValue<FightSetInfo>("TargetFightSet");
		bool flag = value2 == FightSetInfo;
		bool flag2 = value3 == FightSetInfo;
		if (!(flag | flag2))
		{
			return;
		}
		FightSetInfo parameter = (flag ? value3 : value2);
		List<FightSetInfo> enemyList = BattleManager.relationGraph.GetEnemyList(FightSetInfo);
		bool flag3 = enemyList != null && enemyList.Count != 0;
		if (flag3)
		{
			if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
			{
				if (CheckBattleRelation())
				{
					EnterBattle();
				}
			}
			else
			{
				EnterBattle();
			}
		}
		else
		{
			LeaveBattle();
		}
		for (int i = 0; i < MaxEnemyCount; i++)
		{
			GetEnemyUnitByEnemyIndex(i).SetInBattle(flag3);
		}
		BattleRelationChangeEvent.Invoke(value, parameter);
	}

	private void OnPropertySync(WorldConst.EWorldSyncCommonInfoKey key, VarList ed)
	{
		SyncWorldCommonInfoBlock block = ed.GetObject(0) as SyncWorldCommonInfoBlock;
		OnPropertySyncInternal(key, block);
	}

	private void OnPropertySyncInternal(WorldConst.EWorldSyncCommonInfoKey key, SyncWorldCommonInfoBlock block)
	{
		switch (key)
		{
		case WorldConst.EWorldSyncCommonInfoKey.EnemyGroupState:
		{
			EWorldEnemyState intValue = (EWorldEnemyState)block.IntValue;
			if (!IsObjectControled && m_StateMachine != null)
			{
				_ = CurrentEnemyState;
			}
			break;
		}
		case WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterX:
		case WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterY:
		case WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterZ:
		{
			SyncWorldCommonInfoBlock syncInfo2 = AzurWorld.service.entity.WorldCommonInfo.GetSyncInfo(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterX);
			SyncWorldCommonInfoBlock syncInfo3 = AzurWorld.service.entity.WorldCommonInfo.GetSyncInfo(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterY);
			SyncWorldCommonInfoBlock syncInfo4 = AzurWorld.service.entity.WorldCommonInfo.GetSyncInfo(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterZ);
			if (syncInfo2 != null && syncInfo3 != null && syncInfo4 != null)
			{
				BattleContext.BattleCenterPos = new Vector3(syncInfo2.FloatValue, syncInfo3.FloatValue, syncInfo4.FloatValue);
			}
			break;
		}
		case WorldConst.EWorldSyncCommonInfoKey.EnemyGroupRecreate:
		{
			SyncWorldCommonInfoBlock syncInfo = AzurWorld.service.entity.WorldCommonInfo.GetSyncInfo(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyGroupRecreate);
			bool flag = false;
			if (syncInfo != null)
			{
				flag = syncInfo.BoolValue;
			}
			if (!flag || m_StopFillDisplaySlot)
			{
				break;
			}
			foreach (EnemyUnit enemyUnit in m_EnemyUnitList)
			{
				enemyUnit.RemoveEnemy();
			}
			FillDisplaySlot();
			break;
		}
		}
	}

	public void OnValid()
	{
		List<FightSetInfo> enemyList = BattleManager.relationGraph.GetEnemyList(FightSetInfo);
		if (enemyList != null && enemyList.Count != 0)
		{
			if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
			{
				if (CheckBattleRelation())
				{
					EnterBattle();
				}
			}
			else
			{
				EnterBattle();
			}
		}
		else
		{
			LeaveBattle();
		}
		SyncWorldCommonInfoBlock syncInfo = AzurWorld.service.entity.WorldCommonInfo.GetSyncInfo(UUID, WorldConst.EWorldSyncCommonInfoKey.EnemyGroupState);
		if (syncInfo != null)
		{
			EWorldEnemyState intValue = (EWorldEnemyState)syncInfo.IntValue;
			if (IsObjectControled && intValue != CurrentEnemyState)
			{
				if (intValue == EWorldEnemyState.LosePatience)
				{
					ChangeState(intValue);
				}
				else if (CurrentEnemyState == EWorldEnemyState.LosePatience)
				{
					ChangeState(intValue);
				}
			}
		}
		OnPropertySyncInternal(WorldConst.EWorldSyncCommonInfoKey.EnemyBattleCenterZ, null);
	}

	private void CheckState()
	{
		if ((CurrentEnemyState == EWorldEnemyState.Battle || CurrentEnemyState == EWorldEnemyState.EnteringBattle || CurrentEnemyState == EWorldEnemyState.LeavingBattle) && GetExistEnemyCount() == 0)
		{
			ChangeState(EWorldEnemyState.LeavingBattle);
			ChangeState(EWorldEnemyState.World);
			CheckNeedUpdate();
		}
	}

	private bool CheckBattleRelation()
	{
		return true;
	}

	private void InternalLock()
	{
		if (ObjType == FightObjType.FOMonster)
		{
			AzurWorld.service.map.LockObjState(ObjID);
			(AzurWorld.service.map.GetServerData(ObjID)?.GetSyncData<RandomEnemyGroupSync>())?.LockGameTimePeriod();
		}
	}

	private void InternalUnlock()
	{
		if (ObjType == FightObjType.FOMonster)
		{
			bool forceRefresh = false;
			ObjectServerData serverData = AzurWorld.service.map.GetServerData(ObjID);
			if (serverData != null && serverData.dirty)
			{
				AzurWorld.service.entity.RemoveUnBattleSyncBlockData(ObjID, force: true);
			}
			RandomEnemyGroupSync randomEnemyGroupSync = serverData?.GetSyncData<RandomEnemyGroupSync>();
			if (randomEnemyGroupSync != null)
			{
				randomEnemyGroupSync.UnlockGameTimePeriod();
				forceRefresh = true;
			}
			AzurWorld.service.map.UnlockObjState(ObjID, forceRefresh);
		}
	}

	public void SetRuntimeCampType(ECampType campType)
	{
		m_HasRuntimeCampType = true;
		m_RuntimeCampType = campType;
		RefreshAliveEnemyCampType(campType);
	}

	public void ClearRuntimeCampType()
	{
		m_HasRuntimeCampType = false;
		m_RuntimeCampType = ECampType.None;
		RefreshAliveEnemyCampType(CampType);
	}

	private void RefreshAliveEnemyCampType(ECampType campType)
	{
		List<EnemyUnit> enemyUnitList = GetEnemyUnitList();
		int num = 0;
		while (enemyUnitList != null && num < enemyUnitList.Count)
		{
			MonsterEntity monsterEntity = enemyUnitList.get_Item(num)?.monsterEntity?.entity as MonsterEntity;
			if (monsterEntity?.data != null)
			{
				monsterEntity.data.SetCampType(campType);
			}
			num++;
		}
	}

	public void SetRunTimeVal<T>(string name, T val)
	{
		PropertyVariable.SetRuntimeData(name, val);
	}

	public bool GetRunTimeVal<T>(string name, out T val)
	{
		return PropertyVariable.GetRuntimeValue<T>(name, out val);
	}

	internal bool HasServerPresence(ulong agentUid)
	{
		if (agentUid != 0L)
		{
			return m_ServerPresenceAgentUids.Contains(agentUid);
		}
		return false;
	}

	internal void BindServerAgentUid(EnemyUnit enemyUnit, ulong oldAgentUid, ulong newAgentUid)
	{
		if (oldAgentUid != 0L && m_ServerAgentUnits.TryGetValue(oldAgentUid, out var value) && value == enemyUnit)
		{
			m_ServerAgentUnits.Remove(oldAgentUid);
		}
		if (newAgentUid != 0L)
		{
			m_ServerAgentUnits.set_Item(newAgentUid, enemyUnit);
			if (m_PendingServerPresenceStates.TryGetValue(newAgentUid, out var value2))
			{
				enemyUnit.SetServerPresenceState(value2);
				m_PendingServerPresenceStates.Remove(newAgentUid);
			}
		}
	}

	internal void SetServerPresenceState(ulong agentUid, ESvrObjPresenceState state, int objIndex = -1)
	{
		if (agentUid == 0L)
		{
			return;
		}
		switch (state)
		{
		case ESvrObjPresenceState.None:
			return;
		case ESvrObjPresenceState.Appear:
			m_ServerPresenceAgentUids.Add(agentUid);
			DungeonDebugLogMarker.LogIfDungeon("Appear", "obj:{0} reason:server agent:{1} index:{2}", ObjID, agentUid, objIndex);
			break;
		case ESvrObjPresenceState.Disappear:
			m_ServerPresenceAgentUids.Remove(agentUid);
			DungeonDebugLogMarker.LogIfDungeon("Disappear", "obj:{0} reason:server agent:{1} index:{2}", ObjID, agentUid, objIndex);
			break;
		}
		if (IsLocalDirectCreate)
		{
			return;
		}
		if (IsFromServerSync)
		{
			if (!m_ServerAgentUnits.TryGetValue(agentUid, out var value) && objIndex >= 0)
			{
				value = GetEnemyUnitByEnemyIndex(objIndex);
			}
			if (value == null)
			{
				MJLog.LogError("[AOI_DEBUG][EnemyGroupUnit][SetServerPresenceState] Cannot map server agent. Agent:{0} State:{1} ObjID:{2} ObjIndex:{3}", agentUid, state, ObjID, objIndex, ELogModule.AOI);
			}
			else
			{
				value.TryApplyServerSyncPresence(agentUid, state);
			}
			return;
		}
		if (m_ServerAgentUnits.TryGetValue(agentUid, out var value2))
		{
			if (state == ESvrObjPresenceState.Appear)
			{
				value2.TryApplyServerAppear(agentUid);
			}
			else
			{
				value2.TryClearServerPresence(agentUid);
			}
			return;
		}
		if (state == ESvrObjPresenceState.Appear && objIndex >= 0)
		{
			EnemyUnit enemyUnitByEnemyIndex = GetEnemyUnitByEnemyIndex(objIndex);
			if (enemyUnitByEnemyIndex != null)
			{
				enemyUnitByEnemyIndex.TryApplyServerAppear(agentUid);
				return;
			}
		}
		if (state == ESvrObjPresenceState.Appear)
		{
			m_PendingServerPresenceStates.set_Item(agentUid, state);
		}
	}

	public List<EnemyUnit> GetEnemyUnitList()
	{
		return m_EnemyUnitList;
	}

	public List<int> GetEnemyList()
	{
		if (isDynamicGroupUnit)
		{
			return m_dynamicEnemyIdList;
		}
		return Config.GetEnemyList();
	}

	public void RemoveDynamicEnemy(ulong uuid)
	{
		FightObjType objType = FightObjType.FONone;
		int containerObjID = 0;
		int index = 0;
		EntityManager.ConvertUUID2WorldObjInfo(uuid, ref objType, ref containerObjID, ref index);
		for (int num = m_EnemyUnitList.Count - 1; num >= 0; num--)
		{
			EnemyUnit enemyUnit = m_EnemyUnitList.get_Item(num);
			if (enemyUnit.UUID == uuid)
			{
				if (m_dynamicEnemyIdList.get_Item(num) != enemyUnit.EnemyPackId)
				{
					MJLog.LogError(StringTool.Format("动态怪物组 m_dynamicEnemyIdList 对应 enemyPackId不一样  i:{0} recordEnemyId:{1} enemyUnit.EnemyPackId:{2}", num, m_dynamicEnemyIdList.get_Item(num), enemyUnit.EnemyPackId), ELogModule.EnemyGroup);
				}
				m_dynamicEnemyIdList.RemoveAt(num);
				AzurWorld.unitMatrix.RecycleAzurUnit(enemyUnit);
				m_EnemyUnitList.RemoveAt(num);
				if (m_EnemyUnitList.Count < 1)
				{
					AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(this);
				}
				break;
			}
		}
	}

	public void CreateDynamicEnemy(BattleEntitySyncInfo serverData, int dataIdx)
	{
		int enemyPack = (int)serverData.monBaseData.enemyPack;
		UpdateDynamicEnemyIdList(enemyPack);
		AddEnemyUnit(dataIdx, enemyPack);
	}

	private void UpdateDynamicEnemyIdList(int enemyPack)
	{
		m_dynamicEnemyIdList.Add(enemyPack);
	}

	public int GetEntityIDBySlotIndex(int slotIndex)
	{
		if (slotIndex >= 0 && slotIndex < m_DisplayIndexList.Count)
		{
			return GetEntityIDByEnemyIndex(m_DisplayIndexList.get_Item(slotIndex));
		}
		return 0;
	}

	public int GetEntityIDByEnemyIndex(int enemyIndex)
	{
		if (enemyIndex >= 0 && enemyIndex < m_EnemyUnitList.Count)
		{
			return m_EnemyUnitList.get_Item(enemyIndex).EntityID;
		}
		return 0;
	}

	public EnemyUnit GetEnemyUnitBySlotIndex(int slotIndex)
	{
		if (slotIndex >= 0 && slotIndex < m_DisplayIndexList.Count)
		{
			return GetEnemyUnitByEnemyIndex(m_DisplayIndexList.get_Item(slotIndex));
		}
		return null;
	}

	public EnemyUnit GetEnemyUnitByEnemyIndex(int enemyIndex)
	{
		if (enemyIndex >= 0 && enemyIndex < m_EnemyUnitList.Count)
		{
			return m_EnemyUnitList.get_Item(enemyIndex);
		}
		return null;
	}

	public int GetAliveEnemyCount()
	{
		int num = 0;
		foreach (EnemyUnit enemyUnit in m_EnemyUnitList)
		{
			if (enemyUnit.IsAlive())
			{
				num++;
			}
		}
		return num;
	}

	public int GetExistEnemyCount()
	{
		int num = 0;
		foreach (EnemyUnit enemyUnit in m_EnemyUnitList)
		{
			if (enemyUnit.IsExist())
			{
				num++;
			}
		}
		return num;
	}

	public bool IsAllEnemyEntityCreated()
	{
		int num = 0;
		foreach (EnemyUnit enemyUnit in m_EnemyUnitList)
		{
			if (enemyUnit.StateType == EEnemyUnitStateType.FindPoint || enemyUnit.StateType == EEnemyUnitStateType.Loading)
			{
				return false;
			}
			num++;
		}
		if (isDynamicGroupUnit && m_dynamicAllServerEnemyNum > 0)
		{
			int num2 = ((EnemyGroupManager.ENEMY_MAX_COUNT > 0) ? math.min(m_dynamicAllServerEnemyNum, EnemyGroupManager.ENEMY_MAX_COUNT) : m_dynamicAllServerEnemyNum);
			return num >= num2;
		}
		return true;
	}

	public bool IsAllEnemyEntityRemoved()
	{
		foreach (EnemyUnit enemyUnit in m_EnemyUnitList)
		{
			if (enemyUnit.StateType != EEnemyUnitStateType.None)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsAllEnemyEntityRemovedOrDead()
	{
		foreach (EnemyUnit enemyUnit in m_EnemyUnitList)
		{
			if (enemyUnit.StateType != EEnemyUnitStateType.None && enemyUnit.StateType != EEnemyUnitStateType.Dead && enemyUnit.StateType != EEnemyUnitStateType.Dying)
			{
				return false;
			}
		}
		return true;
	}

	public bool HasEnemyByEntityID(int entityID)
	{
		foreach (EnemyUnit enemyUnit in m_EnemyUnitList)
		{
			if (enemyUnit.EntityID == entityID)
			{
				return true;
			}
		}
		return false;
	}

	public void GetAllEnemyEntityId(ref List<int> enemyId)
	{
		foreach (EnemyUnit enemyUnit in m_EnemyUnitList)
		{
			enemyId.Add(enemyUnit.EntityID);
		}
	}

	public bool HasMonsterType(EMonsterType type)
	{
		List<int> enemyList = GetEnemyList();
		for (int i = 0; i < enemyList.Count; i++)
		{
			TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyList.get_Item(i));
			if (data.specialCreateType == 0 && TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemyId).enemyType == (int)type)
			{
				return true;
			}
		}
		return false;
	}

	public int GetMostVisibleEnemyCount()
	{
		if (!isDynamicGroupUnit && NextFillEnemyIndex > 0)
		{
			return Math.Min(MaxEnemyCount, NextFillEnemyIndex);
		}
		return MaxEnemyCount;
	}
}
