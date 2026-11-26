using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.Units.World;

public class WorldEnemyGroup : WorldUnit, IServerPresenceStateHandler
{
	private EnemyGroupSync m_SyncData;

	private int m_EnemyGroupId;

	private int m_DynamicRefreshPosId;

	private bool m_isDataDirty;

	private bool m_IsFlashKiboPause;

	private IReadOnlyList<IReadOnlyList<int>> m_AppearCondParamList;

	private IReadOnlyList<IReadOnlyList<int>> m_DisappearCondParamList;

	private bool m_HasAppearCond;

	private bool m_HasDisappearCond;

	private bool m_StopRefreshByAppearCond;

	private int m_CondId;

	private readonly Dictionary<ulong, ServerPresenceData> m_PendingServerPresenceStates = new Dictionary<ulong, ServerPresenceData>();

	public override string ClassName => "WorldEnemyGroup";

	public EnemyGroupUnit Group { get; private set; }

	public bool Random { get; private set; }

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
		ClearPendingServerPresenceStates();
		Random = ObjectType == EWorldObjectType.RandomEnemies;
		if (Random)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerTimePeriodChange, OnTimePeriodChange);
		}
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnResumeWorld);
		MapObjSyncComponent component = GetComponent<MapObjSyncComponent>();
		if (component != null)
		{
			component.onRefresh = OnGroupDataRefresh;
			component.onObjectControlRefresh = OnObjectControlChange;
		}
		m_SyncData = component?.GetSyncData<EnemyGroupSync>();
		if (Random)
		{
			m_EnemyGroupId = RandomEnemyGroupId();
		}
		else
		{
			m_EnemyGroupId = m_CreateDataCache.expandId;
		}
		m_DynamicRefreshPosId = m_CreateDataCache.dynamicRefreshPosId;
		PreloadDynamicDisplaySlots();
		InitCondition();
		if (RefreshConditionGroupState() && m_EnemyGroupId != 0)
		{
			CreateEnemyGroup();
		}
	}

	private void OnResumeWorld(EWorldEvent eWorldEvent, VarList args)
	{
		if (m_IsFlashKiboPause && !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Monster))
		{
			m_IsFlashKiboPause = false;
			if (AzurWorld.service.map.GetServerData(WorldMapId) != null)
			{
				RefreshStateDataInternal();
			}
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		_ = m_EnemyGroupId;
		_ = m_DynamicRefreshPosId;
		_ = Group;
		if (Random)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerTimePeriodChange, OnTimePeriodChange);
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnResumeWorld);
		ClearConditionListen();
		base.OnDispose(varlist);
		DisposeCurGroup();
		Random = false;
		m_SyncData = null;
		m_DynamicRefreshPosId = 0;
		m_AppearCondParamList = null;
		m_DisappearCondParamList = null;
		_ = 0;
		ClearPendingServerPresenceStates();
	}

	public void SetServerPresenceState(ulong agentUid, ESvrObjPresenceState state, int objIndex = -1)
	{
		if (agentUid == 0L)
		{
			return;
		}
		switch (state)
		{
		case ESvrObjPresenceState.None:
			return;
		case ESvrObjPresenceState.Disappear:
			if (Group != null && Group.CanFillDisplaySlot)
			{
				m_PendingServerPresenceStates.Remove(agentUid);
				Group.SetServerPresenceState(agentUid, state, objIndex);
				return;
			}
			break;
		}
		if (!m_PendingServerPresenceStates.TryGetValue(agentUid, out var value))
		{
			value = default;
		}
		value.state = state;
		value.svrObjIndex = objIndex;
		m_PendingServerPresenceStates.set_Item(agentUid, value);
	}

	private void ClearPendingServerPresenceStates()
	{
		m_PendingServerPresenceStates.Clear();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
	}

	private void CreateEnemyGroup()
	{
		if (Group != null || !IsCanCreateByCondition())
		{
			return;
		}
		EnsureEnemyGroupId();
		if (m_EnemyGroupId == 0)
		{
			return;
		}
		EnemyGroupCreateArgs enemyGroupCreateArgs = ClassManager.Get<EnemyGroupCreateArgs>();
		enemyGroupCreateArgs.objType = FightObjType.FOMonster;
		enemyGroupCreateArgs.objID = WorldMapId;
		enemyGroupCreateArgs.worldID = AzurWorld.Instance.CurWorldId;
		enemyGroupCreateArgs.groupID = m_EnemyGroupId;
		enemyGroupCreateArgs.position = BornPos;
		enemyGroupCreateArgs.rotation = BornRot;
		enemyGroupCreateArgs.isFromServerSync = IsFromServerSync;
		int displayCount = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(m_EnemyGroupId).displayCount;
		enemyGroupCreateArgs.slots = AzurWorld.EnemyGroupMgr.DataManager.GetWorldEnemyGroupSlots(AzurWorld.Instance.CurWorldId, WorldMapId, displayCount);
		DynamicEnemyGroupSlotResolveResult dynamicEnemyGroupSlotResolveResult = DynamicEnemyGroupSlotResolveResult.NotConfigured;
		if (m_DynamicRefreshPosId > 0)
		{
			dynamicEnemyGroupSlotResolveResult = DynamicEnemyGroupSlotsResolver.Resolve(m_DynamicRefreshPosId, WorldMapId, m_SyncData?.VisibleEnemies, displayCount, out var selection);
			if (dynamicEnemyGroupSlotResolveResult == DynamicEnemyGroupSlotResolveResult.Success)
			{
				enemyGroupCreateArgs.slots = selection.Slots;
			}
		}
		AzurWorld.EnemyGroupMgr.DataManager.GetWorldEnemyRandomPropertySkills(AzurWorld.Instance.CurWorldId, WorldMapId, out enemyGroupCreateArgs.randomPropertySkills);
		Group = AzurWorld.EnemyGroupMgr.CreateEnemyGroupUnit(enemyGroupCreateArgs);
		ClassManager.Free(enemyGroupCreateArgs);
		if (Group == null && m_DynamicRefreshPosId > 0)
		{
			DynamicEnemyGroupSlotsResolver.Release(WorldMapId);
			MJLog.LogError("[KiboArea][EnemyGroup] 怪物组创建失败，objectId:{0} enemyGroupId:{1} refreshPosId:{2} resolveResult:{3}", WorldMapId, m_EnemyGroupId, m_DynamicRefreshPosId, dynamicEnemyGroupSlotResolveResult, ELogModule.EnemyGroup);
			return;
		}
		if (m_DynamicRefreshPosId > 0)
		{
			Group.GetEnemyUnitList();
		}
		ListenDynamicEnemySlotRelease();
		SetStopRefreshByAppearCond(stop: false);
		FillGroupDisplaySlot();
		Group?.RefreshObjectControlState();
		Group?.OnValid();
		ResetConditionListen();
	}

	private void PreloadDynamicDisplaySlots()
	{
		if (m_DynamicRefreshPosId > 0)
		{
			DynamicEnemyGroupSlotsResolver.TryGetSlotGroups(m_DynamicRefreshPosId, out var _);
		}
	}

	private void ListenDynamicEnemySlotRelease()
	{
		if (m_DynamicRefreshPosId <= 0 || Group == null)
		{
			return;
		}
		List<EnemyUnit> enemyUnitList = Group.GetEnemyUnitList();
		int num = 0;
		while (enemyUnitList != null && num < enemyUnitList.Count)
		{
			EnemyUnit enemyUnit = enemyUnitList.get_Item(num);
			if (enemyUnit != null)
			{
				enemyUnit.EventOnEnemyDead += OnDynamicEnemyDead;
				enemyUnit.EventOnEnemyRemoved += OnDynamicEnemyRemoved;
			}
			num++;
		}
	}

	private void CancelDynamicEnemySlotRelease()
	{
		if (m_DynamicRefreshPosId <= 0 || Group == null)
		{
			return;
		}
		List<EnemyUnit> enemyUnitList = Group.GetEnemyUnitList();
		int num = 0;
		while (enemyUnitList != null && num < enemyUnitList.Count)
		{
			EnemyUnit enemyUnit = enemyUnitList.get_Item(num);
			if (enemyUnit != null)
			{
				enemyUnit.EventOnEnemyDead -= OnDynamicEnemyDead;
				enemyUnit.EventOnEnemyRemoved -= OnDynamicEnemyRemoved;
			}
			num++;
		}
	}

	private void OnDynamicEnemyRemoved(EnemyUnit enemyUnit)
	{
		if (m_DynamicRefreshPosId > 0 && enemyUnit != null)
		{
			DynamicEnemyGroupSlotsResolver.ReleaseEnemySlot(WorldMapId, enemyUnit.ObjIndex);
		}
	}

	private void OnDynamicEnemyDead(EnemyUnit enemyUnit)
	{
		OnDynamicEnemyRemoved(enemyUnit);
		if (m_DynamicRefreshPosId > 0)
		{
			ulong valueOrDefault = (enemyUnit?.Entity?.GetEntity<AliveEntity>()?.data.UUID).GetValueOrDefault();
			AzurWorld.KiboAreaManager?.OnAreaEnemyKilled(m_DynamicRefreshPosId, valueOrDefault);
		}
	}

	private void DisposeCurGroup(bool clearWorldEntityCache = false)
	{
		SetStopRefreshByAppearCond(stop: false);
		if (Group != null)
		{
			CancelDynamicEnemySlotRelease();
			EnemyGroupUnit groupUnit = Group;
			Group = null;
			AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(groupUnit, force: true);
		}
		if (clearWorldEntityCache)
		{
			AzurWorld.ScanMgr.OnRemoveScanEntity(WorldMapId, 0, isAll: true);
			AzurWorld.service.entity.RemoveUnBattleSyncBlockData(WorldMapId);
		}
		if (m_DynamicRefreshPosId > 0)
		{
			DynamicEnemyGroupSlotsResolver.Release(WorldMapId);
		}
		m_EnemyGroupId = 0;
	}

	private void InitCondition()
	{
		m_AppearCondParamList = null;
		m_DisappearCondParamList = null;
		m_HasAppearCond = false;
		m_HasDisappearCond = false;
		m_StopRefreshByAppearCond = false;
		if (!Dynamic)
		{
			TDWorldmap data = TDWorldmapTable.GetData(WorldMapId, AzurWorld.Instance.CurWorldId);
			if (!(data == null))
			{
				m_AppearCondParamList = data.AppearCondList;
				m_HasAppearCond = m_AppearCondParamList != null && m_AppearCondParamList.Count > 0;
				m_DisappearCondParamList = data.DisappearCondList;
				m_HasDisappearCond = m_DisappearCondParamList != null && m_DisappearCondParamList.Count > 0;
				ResetConditionListen();
			}
		}
	}

	private bool RefreshConditionGroupState(bool fillExisting = true)
	{
		ResetConditionListen();
		if (!IsCanCreateByCondition())
		{
			if (TryStopRefreshByAppearCond())
			{
				return false;
			}
			DisposeCurGroup(clearWorldEntityCache: true);
			return false;
		}
		SetStopRefreshByAppearCond(stop: false);
		EnsureEnemyGroupId();
		if (Group == null)
		{
			CreateEnemyGroup();
		}
		else if (fillExisting)
		{
			FillGroupDisplaySlot();
		}
		return true;
	}

	private bool IsCanCreateByCondition()
	{
		if (!m_HasAppearCond && !m_HasDisappearCond)
		{
			return true;
		}
		bool flag = ConditionHelper.CheckAllConditions(m_AppearCondParamList, out var failedIds);
		bool flag2 = ConditionHelper.CheckAllConditions(m_DisappearCondParamList, out failedIds, defaultValue: false);
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	private void EnsureEnemyGroupId()
	{
		if (m_EnemyGroupId == 0)
		{
			m_EnemyGroupId = (Random ? RandomEnemyGroupId() : m_CreateDataCache.expandId);
		}
	}

	private void ResetConditionListen()
	{
		ClearConditionListen();
		if (!m_HasAppearCond && !m_HasDisappearCond)
		{
			return;
		}
		if (m_HasAppearCond)
		{
			foreach (IReadOnlyList<int> appearCondParam in m_AppearCondParamList)
			{
				List<int> list = new List<int>(appearCondParam);
				if (!AzurWorld.ConditionMgr.SafeQuickCheck(list) || ShouldListenSatisfiedAppearCond(list))
				{
					m_CondId = AzurWorld.ConditionMgr.CreateCond(list, OnConditionChanged);
					return;
				}
			}
		}
		if (!m_HasDisappearCond)
		{
			return;
		}
		foreach (IReadOnlyList<int> disappearCondParam in m_DisappearCondParamList)
		{
			List<int> cond = new List<int>(disappearCondParam);
			if (!AzurWorld.ConditionMgr.SafeQuickCheck(cond))
			{
				m_CondId = AzurWorld.ConditionMgr.CreateCond(cond, OnConditionChanged);
				break;
			}
		}
	}

	private bool ShouldListenSatisfiedAppearCond(List<int> conditionList)
	{
		if (!m_HasDisappearCond && Group != null && conditionList != null)
		{
			return conditionList.Count > 0;
		}
		return false;
	}

	private void ClearConditionListen()
	{
		if (m_CondId > 0)
		{
			AzurWorld.ConditionMgr.Free(m_CondId);
			m_CondId = 0;
		}
	}

	private void OnConditionChanged(int conditionId)
	{
		RefreshConditionGroupState();
	}

	private void FillGroupDisplaySlot(bool alternate = false)
	{
		if (m_StopRefreshByAppearCond)
		{
			return;
		}
		List<int> list = null;
		int specialIndex = -1;
		int specialType = 0;
		int specialColor = 0;
		int colorfulId = 0;
		EnemyGroupCustomAppearanceData customData;
		if (m_SyncData != null)
		{
			list = m_SyncData.VisibleEnemies;
			specialIndex = m_SyncData.SpecialIndex;
			specialType = m_SyncData.SpecialType;
			specialColor = m_SyncData.SpecialValue;
			colorfulId = m_SyncData.ColorfulId;
		}
		else if (!Random && m_EnemyGroupId > 0 && EnemyCustomizationUtility.GetGroupCustomAppearanceData(m_EnemyGroupId, out customData))
		{
			specialIndex = customData.specialIndex;
			specialType = customData.specialType;
			specialColor = customData.color;
			colorfulId = customData.colorful;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialMonsterDataAdd, VarList.Get() < WorldMapId);
		}
		if (Group != null && Group.CanFillDisplaySlot && m_PendingServerPresenceStates.Count > 0)
		{
			foreach (KeyValuePair<ulong, ServerPresenceData> pendingServerPresenceState in m_PendingServerPresenceStates)
			{
				Group.SetServerPresenceState(pendingServerPresenceState.Key, pendingServerPresenceState.Value.state, pendingServerPresenceState.Value.svrObjIndex);
			}
			m_PendingServerPresenceStates.Clear();
		}
		Group?.SetSpecialParam(specialIndex, specialType, specialColor, colorfulId);
		List<int> assignOrder = ((m_DynamicRefreshPosId > 0) ? DynamicEnemyGroupSlotsResolver.SyncVisibleEnemies(WorldMapId, list) : list);
		Group?.FillDisplaySlot(assignOrder, alternate);
	}

	private int RandomEnemyGroupId()
	{
		if (m_SyncData == null)
		{
			_ = EntityManager.ControllingEntity?.entity.transform?.position;
			return 0;
		}
		if (!(m_SyncData is RandomEnemyGroupSync randomEnemyGroupSync))
		{
			MJLog.LogError("数据冲突！随机怪物组数据变成了固定怪物组，请检查前后端配置是否一致, id {0}", WorldMapId);
			return 0;
		}
		if (randomEnemyGroupSync.RandomResults == null)
		{
			return 0;
		}
		return randomEnemyGroupSync.RandomEnemyGroupId();
	}

	private void OnTimePeriodChange(EWorldEvent eWorldEvent, VarList args)
	{
		if (!AzurWorld.service.map.IsObjStateLocked(WorldMapId))
		{
			RefreshRandomGroup();
		}
	}

	private void RefreshRandomGroup()
	{
		if (!Random)
		{
			return;
		}
		if (!IsCanCreateByCondition())
		{
			ResetConditionListen();
			if (!TryStopRefreshByAppearCond())
			{
				DisposeCurGroup(clearWorldEntityCache: true);
			}
			return;
		}
		SetStopRefreshByAppearCond(stop: false);
		int num = RandomEnemyGroupId();
		if (num != m_EnemyGroupId)
		{
			if (m_EnemyGroupId > 0 && Group != null)
			{
				CancelDynamicEnemySlotRelease();
				AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(Group);
				Group = null;
				m_EnemyGroupId = 0;
			}
			AzurWorld.ScanMgr.OnRemoveScanEntity(WorldMapId, 0, isAll: true);
			AzurWorld.service.entity.RemoveUnBattleSyncBlockData(WorldMapId);
			m_EnemyGroupId = num;
			if (m_EnemyGroupId != 0)
			{
				CreateEnemyGroup();
			}
		}
		else
		{
			FillGroupDisplaySlot();
		}
	}

	private void OnGroupDataRefresh(ObjectServerData serverData)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Monster))
		{
			m_IsFlashKiboPause = true;
		}
		else
		{
			RefreshStateDataInternal();
		}
	}

	private void RefreshStateDataInternal()
	{
		MapObjSyncComponent component = GetComponent<MapObjSyncComponent>();
		m_SyncData = component.GetSyncData<EnemyGroupSync>();
		if (RefreshConditionGroupState(fillExisting: false))
		{
			if (Random)
			{
				RefreshRandomGroup();
			}
			else
			{
				FillGroupDisplaySlot(alternate: true);
			}
		}
	}

	private bool TryStopRefreshByAppearCond()
	{
		if (!m_HasAppearCond || m_HasDisappearCond || Group == null)
		{
			return false;
		}
		SetStopRefreshByAppearCond(stop: true);
		return true;
	}

	private void SetStopRefreshByAppearCond(bool stop)
	{
		m_StopRefreshByAppearCond = stop;
		Group?.SetStopFillDisplaySlot(stop);
	}

	private void OnObjectControlChange(bool isControl)
	{
		Group?.RefreshObjectControlState();
		Group?.OnValid();
	}

	public override string ToString()
	{
		string text = ((Group != null) ? Group.ToString() : "group is null");
		string text2 = ((m_SyncData != null && m_SyncData.VisibleEnemies != null) ? string.Join(",", m_SyncData.VisibleEnemies) : string.Empty);
		return $"worldEnemyGroup ObjectType: {ObjectType} m_EnemyGroupId: {m_EnemyGroupId} groupInfo: {text} syncInfo: {text2} worldmapId: {WorldMapId}";
	}
}
