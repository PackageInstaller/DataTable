using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class SpecialMonsterHudManager : BasePlay, IRealTimeCatchLifecycleListener
{
	public enum EMainScreenTipsState
	{
		Outside,
		ScreenUI,
		HeadHud
	}

	private sealed class MainScreenTipsTarget
	{
		public int WorldMapId;

		public int EntityId;

		public EntityHandle EntityHandle;

		public Vector3 RefreshPosition;

		public bool HasRefreshPosition;

		public EMainScreenTipsState State;
	}

	private readonly HashSet<int> inRangeMonsterSet = new HashSet<int>();

	private readonly string kShowHudSound = TDGameTable.GetData("SPECIAL_KIBO_MEET_TIPS_SFX").stringVal;

	private readonly int kShowHudInterval = TDGameTable.GetData("SPECIAL_KIBO_MEET_TIPS_COOLINGTIME").intVal;

	private Counter m_SpecialAlertHUDCounter;

	private int useAreaId;

	private const string MainScreenHudRangeKey = "GAME_MAIN_SCREEN_SPECIAL_KIBO_HUD_RANGE";

	private const float DefaultOuterDistance = 40f;

	private const float DefaultHudDistance = 10f;

	private const float MainScreenGuideHudOffset = 0.5f;

	private readonly Dictionary<int, MainScreenTipsTarget> m_MainScreenTipsTargets = new Dictionary<int, MainScreenTipsTarget>();

	private float m_MainScreenOuterDistanceSqr = 1600f;

	private float m_MainScreenHudDistanceSqr = 100f;

	private bool m_MainScreenTipsInBattle;

	private Dictionary<int, uint> m_worldMap2AreaUid = new Dictionary<int, uint>();

	protected override void OnCreate()
	{
		InitializeMainScreenTips();
		m_SpecialAlertHUDCounter = new Counter(kShowHudInterval, _startOff: true);
		AzurWorld.PetCatchManagerMgr?.RegisterRealTimeCatchLifecycleListener(this);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSpecialMonsterDataAdd, OnSpecialMonsterDataAdd);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSpecialMonsterDataRemove, OnSpecialMonsterDataRemove);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnKibossMonsterRefreshPos, OnKibossMonsterRefreshPos);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSpecialMonsterMeetChange, OnSpecialMonsterMeetChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnMainScreenTipsFightStateChange);
	}

	private void OnMainScreenTipsFightStateChange(EPlayerEvent evt, VarList args)
	{
		if (args != null && args.count != 0)
		{
			switch ((EPlayerFightState)args.GetInt(0))
			{
			case EPlayerFightState.Fighting:
				SetMainScreenTipsBattleActive(inBattle: true);
				break;
			case EPlayerFightState.Idle:
				SetMainScreenTipsBattleActive(inBattle: false);
				break;
			}
		}
	}

	public int GetUseAreaId()
	{
		if (useAreaId <= 0)
		{
			useAreaId = TDGameTable.GetData("SPECIAL_KIBO_MEET_AREA_ID").intVal;
		}
		return useAreaId;
	}

	private void OnSpecialMonsterMeetChange(EWorldEvent evt, VarList varList)
	{
		bool flag = varList.GetBool(0);
		int item = varList.GetInt(1);
		if (flag)
		{
			inRangeMonsterSet.Add(item);
		}
		else
		{
			inRangeMonsterSet.Remove(item);
		}
	}

	void IRealTimeCatchLifecycleListener.OnCatchHit(int entityId, ulong targetUuid)
	{
	}

	void IRealTimeCatchLifecycleListener.OnCatchResult(int entityId, bool success)
	{
		if (success)
		{
			MonsterData monsterData = EntityManager.GetEntity(entityId)?.GetEntity<MonsterEntity>()?.data;
			if (monsterData != null && m_worldMap2AreaUid.ContainsKey(monsterData.worldMapId))
			{
				inRangeMonsterSet.Remove(monsterData.worldMapId);
				m_SpecialAlertHUDCounter.Stop();
			}
		}
	}

	void IRealTimeCatchLifecycleListener.OnCatchNetworkError(int entityId)
	{
	}

	void IRealTimeCatchLifecycleListener.OnPerformEnd(int entityId)
	{
	}

	void IRealTimeCatchLifecycleListener.OnRealTimeDispose()
	{
	}

	void IRealTimeCatchLifecycleListener.OnRealTimeFlowOver()
	{
	}

	private bool CanCheckShowHud()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return false;
		}
		if (StoryManager.GetIsPlaying())
		{
			return false;
		}
		PetCatchManager petCatchManagerMgr = AzurWorld.PetCatchManagerMgr;
		if (petCatchManagerMgr != null && petCatchManagerMgr.IsRealTimePetCatchActive)
		{
			return false;
		}
		return true;
	}

	protected override void OnUpdate(float deltaTime)
	{
		UpdateWorldmapVaildDict();
		UpdateMainScreenTips();
		m_SpecialAlertHUDCounter.Tick(Mathf.Max(0f, deltaTime));
		if (TryGetShowWorldMapId(out var _) && !m_SpecialAlertHUDCounter.Playing && !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld) && CanCheckShowHud())
		{
			TriggerHud();
		}
	}

	private bool TryGetShowWorldMapId(out int worldMapId)
	{
		foreach (int item in inRangeMonsterSet)
		{
			if (m_worldMap2AreaUid.ContainsKey(item) && IsSpecialMonsterHudVisible(item))
			{
				worldMapId = item;
				return true;
			}
		}
		worldMapId = 0;
		return false;
	}

	private bool IsSpecialMonsterHudVisible(int worldMapId)
	{
		if (!m_MainScreenTipsTargets.TryGetValue(worldMapId, out var value) || value.EntityHandle?.entity == null || !value.EntityHandle.IsValid())
		{
			return false;
		}
		return (value.EntityHandle.GetEntity<MonsterEntity>()?.data)?.controlProperty.show ?? false;
	}

	private bool TriggerHud()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			return false;
		}
		PlayerHUDComponent playerHUDComponent = AzurWorld.playerMgr.myPlayerUnit?.GetComponent<PlayerHUDComponent>();
		if (playerHUDComponent == null)
		{
			return false;
		}
		m_SpecialAlertHUDCounter.Replay();
		playerHUDComponent.ShowSpecialMonsterAlert();
		if (!string.IsNullOrWhiteSpace(kShowHudSound))
		{
			AudioManager.Play(kShowHudSound);
		}
		return true;
	}

	protected override void OnDispose()
	{
		DisposeMainScreenTips();
		AzurWorld.PetCatchManagerMgr?.UnregisterRealTimeCatchLifecycleListener(this);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSpecialMonsterMeetChange, OnSpecialMonsterMeetChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnKibossMonsterRefreshPos, OnKibossMonsterRefreshPos);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSpecialMonsterDataAdd, OnSpecialMonsterDataAdd);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSpecialMonsterDataRemove, OnSpecialMonsterDataRemove);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnMainScreenTipsFightStateChange);
		inRangeMonsterSet.Clear();
	}

	private void InitializeMainScreenTips()
	{
		m_MainScreenTipsTargets.Clear();
		m_MainScreenTipsInBattle = false;
		float num = 40f;
		float num2 = 10f;
		TDGame data = TDGameTable.GetData("GAME_MAIN_SCREEN_SPECIAL_KIBO_HUD_RANGE");
		IReadOnlyList<int> readOnlyList = (data.IsEmpty() ? null : data.listVal);
		if (readOnlyList != null && readOnlyList.Count >= 2 && readOnlyList.get_Item(0) > readOnlyList.get_Item(1) && readOnlyList.get_Item(1) > 0)
		{
			num = readOnlyList.get_Item(0);
			num2 = readOnlyList.get_Item(1);
		}
		m_MainScreenOuterDistanceSqr = num * num;
		m_MainScreenHudDistanceSqr = num2 * num2;
	}

	private void DisposeMainScreenTips()
	{
		m_MainScreenTipsInBattle = false;
		foreach (MainScreenTipsTarget value in m_MainScreenTipsTargets.Values)
		{
			if (value.State != EMainScreenTipsState.Outside)
			{
				DispatchExitMainScreenRange(value);
			}
			SetHeadHudVisible(value, visible: true);
		}
		m_MainScreenTipsTargets.Clear();
	}

	private void AddMainScreenTipsTarget(int worldMapId)
	{
		if (worldMapId > 0 && !m_MainScreenTipsTargets.ContainsKey(worldMapId))
		{
			MainScreenTipsTarget mainScreenTipsTarget = new MainScreenTipsTarget
			{
				WorldMapId = worldMapId
			};
			RefreshTargetPosition(mainScreenTipsTarget);
			m_MainScreenTipsTargets.Add(worldMapId, mainScreenTipsTarget);
			TryBindEntity(mainScreenTipsTarget);
			if (m_MainScreenTipsInBattle)
			{
				ApplyMainScreenTipsBattleTarget(mainScreenTipsTarget);
			}
		}
	}

	private void RemoveMainScreenTipsTarget(int worldMapId)
	{
		if (m_MainScreenTipsTargets.Remove(worldMapId, out var value))
		{
			if (value.State != EMainScreenTipsState.Outside)
			{
				DispatchExitMainScreenRange(value);
			}
			SetHeadHudVisible(value, visible: true);
		}
	}

	private void RefreshMainScreenTipsTarget(int worldMapId)
	{
		if (!m_MainScreenTipsTargets.TryGetValue(worldMapId, out var value))
		{
			AddMainScreenTipsTarget(worldMapId);
			return;
		}
		SetHeadHudVisible(value, visible: true);
		value.EntityHandle = null;
		value.EntityId = 0;
		value.HasRefreshPosition = false;
		RefreshTargetPosition(value);
		DispatchStateChanged(value);
	}

	private void UpdateMainScreenTips()
	{
		if (m_MainScreenTipsTargets.Count == 0 || AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			return;
		}
		Entity entity = EntityManager.ControllingEntity?.entity;
		if (entity == null || entity.data == null)
		{
			return;
		}
		Vector3 position = entity.data.GetPosition();
		foreach (MainScreenTipsTarget value in m_MainScreenTipsTargets.Values)
		{
			bool flag = ClearInvalidEntity(value);
			if (m_MainScreenTipsInBattle)
			{
				if (value.EntityHandle == null)
				{
					TryBindEntity(value);
				}
			}
			else
			{
				if (!TryGetTargetPosition(value, out var position2))
				{
					continue;
				}
				EMainScreenTipsState eMainScreenTipsState = CalculateMainScreenTipsState(position, position2);
				if (eMainScreenTipsState != EMainScreenTipsState.Outside && value.EntityHandle == null)
				{
					flag |= TryBindEntity(value);
					if (flag && TryGetTargetPosition(value, out var position3))
					{
						position2 = position3;
						eMainScreenTipsState = CalculateMainScreenTipsState(position, position2);
					}
				}
				if (eMainScreenTipsState != value.State)
				{
					ChangeMainScreenTipsState(value, eMainScreenTipsState);
				}
				else if (flag && eMainScreenTipsState != EMainScreenTipsState.Outside)
				{
					DispatchStateChanged(value);
				}
			}
		}
	}

	private EMainScreenTipsState CalculateMainScreenTipsState(Vector3 playerPosition, Vector3 targetPosition)
	{
		float num = playerPosition.x - targetPosition.x;
		float num2 = playerPosition.z - targetPosition.z;
		return GetMainScreenTipsState(num * num + num2 * num2);
	}

	private EMainScreenTipsState GetMainScreenTipsState(float distanceSqr)
	{
		if (distanceSqr > m_MainScreenOuterDistanceSqr)
		{
			return EMainScreenTipsState.Outside;
		}
		if (distanceSqr <= m_MainScreenHudDistanceSqr)
		{
			return EMainScreenTipsState.HeadHud;
		}
		return EMainScreenTipsState.ScreenUI;
	}

	private void SetMainScreenTipsBattleActive(bool inBattle)
	{
		if (m_MainScreenTipsInBattle == inBattle)
		{
			return;
		}
		m_MainScreenTipsInBattle = inBattle;
		if (inBattle)
		{
			foreach (MainScreenTipsTarget value in m_MainScreenTipsTargets.Values)
			{
				ApplyMainScreenTipsBattleTarget(value);
			}
			return;
		}
		UpdateMainScreenTips();
	}

	private void ApplyMainScreenTipsBattleTarget(MainScreenTipsTarget target)
	{
		ClearInvalidEntity(target);
		if (target.EntityHandle == null)
		{
			TryBindEntity(target);
		}
		if (target.State != EMainScreenTipsState.HeadHud)
		{
			target.State = EMainScreenTipsState.HeadHud;
			DispatchStateChanged(target);
		}
		SetHeadHudVisible(target, visible: true);
	}

	private void ChangeMainScreenTipsState(MainScreenTipsTarget target, EMainScreenTipsState newState)
	{
		EMainScreenTipsState state = target.State;
		target.State = newState;
		if (newState != EMainScreenTipsState.HeadHud)
		{
			SetHeadHudVisible(target, visible: false);
		}
		if (state == EMainScreenTipsState.Outside && newState != EMainScreenTipsState.Outside)
		{
			DispatchEnterMainScreenRange(target);
		}
		else if (state != EMainScreenTipsState.Outside && newState == EMainScreenTipsState.Outside)
		{
			DispatchExitMainScreenRange(target);
		}
		if (newState == EMainScreenTipsState.HeadHud)
		{
			DispatchStateChanged(target);
			SetHeadHudVisible(target, visible: true);
		}
		else
		{
			DispatchStateChanged(target);
		}
	}

	private bool TryBindEntity(MainScreenTipsTarget target)
	{
		if (target.EntityHandle?.entity != null && target.EntityHandle.IsValid())
		{
			return false;
		}
		if (!(AzurWorld.WorldMapMgr.GetWorldMapUnit(target.WorldMapId) is WorldEnemyGroup { Group: not null } worldEnemyGroup))
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(target.WorldMapId, AzurWorld.Instance.CurWorldId);
		bool flag = data != null && data.expandParams.ContainsKey("specialRandomBornPos");
		List<EnemyUnit> enemyUnitList = worldEnemyGroup.Group.GetEnemyUnitList();
		for (int i = 0; i < enemyUnitList.Count; i++)
		{
			EnemyUnit enemyUnit = enemyUnitList.get_Item(i);
			if (enemyUnit != null && (flag || enemyUnit.SpecialTypeParam != 0))
			{
				EntityHandle monsterEntity = enemyUnit.monsterEntity;
				if (monsterEntity?.entity != null && monsterEntity.IsValid())
				{
					target.EntityHandle = monsterEntity;
					target.EntityId = monsterEntity.entity.data.entityId;
					SetHeadHudVisible(target, target.State == EMainScreenTipsState.HeadHud);
					return true;
				}
			}
		}
		return false;
	}

	private static bool ClearInvalidEntity(MainScreenTipsTarget target)
	{
		if (target.EntityHandle == null)
		{
			if (target.EntityId == 0)
			{
				return false;
			}
			target.EntityId = 0;
			return true;
		}
		if (target.EntityHandle.entity != null && target.EntityHandle.IsValid())
		{
			return false;
		}
		target.EntityHandle = null;
		target.EntityId = 0;
		return true;
	}

	private bool TryGetTargetPosition(MainScreenTipsTarget target, out Vector3 position)
	{
		if (target.EntityHandle?.entity != null && target.EntityHandle.IsValid())
		{
			position = target.EntityHandle.entity.data.GetPosition();
			return true;
		}
		if (!target.HasRefreshPosition)
		{
			RefreshTargetPosition(target);
		}
		position = target.RefreshPosition;
		return target.HasRefreshPosition;
	}

	private void RefreshTargetPosition(MainScreenTipsTarget target)
	{
		target.HasRefreshPosition = AzurWorld.WorldMapMgr.GetWorldMapCreatePos(target.WorldMapId, out target.RefreshPosition);
	}

	public bool TryGetMainScreenTipsTarget(int worldMapId, out Vector3 position, out int entityId, out EMainScreenTipsState state)
	{
		position = default;
		entityId = 0;
		state = EMainScreenTipsState.Outside;
		if (!m_MainScreenTipsTargets.TryGetValue(worldMapId, out var value) || !TryGetTargetPosition(value, out position))
		{
			return false;
		}
		entityId = value.EntityId;
		state = value.State;
		return true;
	}

	public bool TryGetMainScreenTipsGuidePosition(int worldMapId, out Vector3 position, out int entityId, out EMainScreenTipsState state)
	{
		if (!TryGetMainScreenTipsTarget(worldMapId, out position, out entityId, out state))
		{
			return false;
		}
		if (entityId != 0 && m_MainScreenTipsTargets.TryGetValue(worldMapId, out var value) && TryGetEntityHudPosition(value, out var position2))
		{
			position = position2;
		}
		position += Vector3.up * 0.5f;
		return true;
	}

	private static bool TryGetEntityHudPosition(MainScreenTipsTarget target, out Vector3 position)
	{
		position = default;
		MonsterEntity monsterEntity = target.EntityHandle?.GetEntity<MonsterEntity>();
		if (monsterEntity == null || monsterEntity.data == null || !target.EntityHandle.IsValid())
		{
			return false;
		}
		position = monsterEntity.data.GetPosition();
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(IdUtility.GetUnitId(monsterEntity.data));
		if (data != null)
		{
			List<float> bloodBarPos = data.GetBloodBarPos();
			Transform transform = monsterEntity.model?.GetTransform(data.bloodBarNode);
			if (transform != null)
			{
				position = transform.position;
			}
			if (bloodBarPos != null && bloodBarPos.Count >= 3)
			{
				position += new Vector3(bloodBarPos.get_Item(0), (bloodBarPos.get_Item(1) > 0f) ? bloodBarPos.get_Item(1) : 1.65f, bloodBarPos.get_Item(2));
				return true;
			}
		}
		Transform transform2 = monsterEntity.model?.GetTransform("TopHud");
		position = ((transform2 != null) ? transform2.position : (position + Vector3.up * 1.65f));
		return true;
	}

	public void CollectActiveMainScreenTipsTargets(List<int> worldMapIds)
	{
		if (worldMapIds == null)
		{
			return;
		}
		foreach (MainScreenTipsTarget value in m_MainScreenTipsTargets.Values)
		{
			if (value.State != EMainScreenTipsState.Outside)
			{
				worldMapIds.Add(value.WorldMapId);
			}
		}
	}

	public bool TryGetMainScreenHudVisible(int worldMapId, out bool visible)
	{
		if (m_MainScreenTipsTargets.TryGetValue(worldMapId, out var value))
		{
			visible = m_MainScreenTipsInBattle || value.State == EMainScreenTipsState.HeadHud;
			return true;
		}
		visible = true;
		return false;
	}

	private static void SetHeadHudVisible(MainScreenTipsTarget target, bool visible)
	{
		if (target == null || target.EntityId == 0)
		{
			return;
		}
		if (target.EntityHandle?.entity != null && target.EntityHandle.IsValid())
		{
			using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.MainScreenSpecialKibo);
			target.EntityHandle.entity.Transmit(visible ? Lens.Gameplay.Modules.BigWorld.ETransmitType.ShowAllHud : Lens.Gameplay.Modules.BigWorld.ETransmitType.HideAllHud, commonArgs);
		}
		(UIManager.GetBlock<BattleHeadInfo3DBlock>() as BattleHeadInfo3DBlock)?.SetMainScreenSpecialKiboHudVisible(target.EntityId, visible);
	}

	private void DispatchEnterMainScreenRange(MainScreenTipsTarget target)
	{
		if (!TryGetTargetPosition(target, out var position))
		{
			position = target.RefreshPosition;
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialKiboEnterMainScreenRange, VarList.Get() < target.WorldMapId < position < target.EntityId);
	}

	private void DispatchExitMainScreenRange(MainScreenTipsTarget target)
	{
		if (!TryGetTargetPosition(target, out var position))
		{
			position = target.RefreshPosition;
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialKiboExitMainScreenRange, VarList.Get() < target.WorldMapId < position < target.EntityId);
	}

	private void DispatchStateChanged(MainScreenTipsTarget target)
	{
		if (!TryGetTargetPosition(target, out var position))
		{
			position = target.RefreshPosition;
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialKiboMainScreenStateChanged, VarList.Get() < target.WorldMapId < (int)target.State < position < target.EntityId);
	}

	private bool hadVaildSpecialMon(int worldMapId, bool allowLocalFallback = true)
	{
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(worldMapId);
		if (serverData != null && !serverData.active)
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (data != null && data.expandParams.ContainsKey("specialRandomBornPos"))
		{
			return serverData != null;
		}
		EnemyGroupSync enemyGroupSync = serverData?.GetSyncData<EnemyGroupSync>();
		if (enemyGroupSync == null)
		{
			if (!allowLocalFallback && serverData == null)
			{
				return false;
			}
			EnemyGroupCustomAppearanceData customData;
			if (data != null && !data.referObject)
			{
				return EnemyCustomizationUtility.GetGroupCustomAppearanceData(data.expandId, out customData);
			}
			return false;
		}
		if (enemyGroupSync.SpecialType <= 0)
		{
			return false;
		}
		if (enemyGroupSync.VisibleEnemies != null)
		{
			return enemyGroupSync.VisibleEnemies.Contains(enemyGroupSync.SpecialIndex);
		}
		return true;
	}

	private void OnKibossMonsterRefreshPos(EWorldEvent evt, VarList varList)
	{
		int worldMapId = varList.GetInt(0);
		InnerRemoveWorldMapArea(worldMapId);
		InnerAddWorldMapArea(worldMapId);
		RefreshMainScreenTipsTarget(worldMapId);
	}

	private void OnSpecialMonsterDataAdd(EWorldEvent evt, VarList varList)
	{
		int worldMapId = varList.GetInt(0);
		InnerAddWorldMapArea(worldMapId);
		AddMainScreenTipsTarget(worldMapId);
	}

	private void OnSpecialMonsterDataRemove(EWorldEvent evt, VarList varList)
	{
		int worldMapId = varList.GetInt(0);
		RemoveMainScreenTipsTarget(worldMapId);
		InnerRemoveWorldMapArea(worldMapId);
	}

	private void InnerAddWorldMapArea(int worldMapId)
	{
		if (m_worldMap2AreaUid.TryGetValue(worldMapId, out var _))
		{
			return;
		}
		int num = GetUseAreaId();
		if (num > 0 && hadVaildSpecialMon(worldMapId) && AzurWorld.WorldMapMgr.GetWorldMapCreatePos(worldMapId, out var pos))
		{
			uint uid = 0u;
			if (AzurWorld.areaManager.AddDynamicAreaCheck(num, null, pos, out uid, (IAreaUint unit, bool isPlayerChange) =>
			{
				InCall(unit, isPlayerChange, worldMapId, uid);
			}, (IAreaUint unit, bool isPlayerChange) =>
			{
				OutCall(unit, isPlayerChange, worldMapId, uid);
			}))
			{
				m_worldMap2AreaUid.Add(worldMapId, uid);
			}
		}
	}

	private void InnerRemoveWorldMapArea(int worldMapId)
	{
		if (m_worldMap2AreaUid.TryGetValue(worldMapId, out var value))
		{
			AzurWorld.areaManager.RemoveAreaCheck(value);
			m_worldMap2AreaUid.Remove(worldMapId);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialMonsterMeetChange, VarList.Get() < value: false < worldMapId);
		}
	}

	private void InCall(IAreaUint unit, bool isPlayerChange, int worldMapId, uint areaUid)
	{
		if (unit != null && m_worldMap2AreaUid.TryGetValue(worldMapId, out var value) && value == areaUid && unit is HeroEntity heroEntity)
		{
			EntityHandle entity = EntityManager.GetEntity(heroEntity.data.entityId);
			if (isPlayerChange || (entity != null && entity == EntityManager.ControllingHeroEntity))
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialMonsterMeetChange, VarList.Get() < value: true < worldMapId);
			}
		}
	}

	private void OutCall(IAreaUint unit, bool isPlayerChange, int worldMapId, uint areaUid)
	{
		if (unit != null && m_worldMap2AreaUid.TryGetValue(worldMapId, out var value) && value == areaUid && unit is HeroEntity heroEntity)
		{
			EntityHandle entity = EntityManager.GetEntity(heroEntity.data.entityId);
			if (isPlayerChange || (entity != null && entity == EntityManager.ControllingHeroEntity))
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialMonsterMeetChange, VarList.Get() < value: false < worldMapId);
			}
		}
	}

	private void UpdateWorldmapVaildDict()
	{
		HashSet<int> hashSet = null;
		foreach (KeyValuePair<int, uint> item in m_worldMap2AreaUid)
		{
			int key = item.Key;
			if (!hadVaildSpecialMon(key, allowLocalFallback: false))
			{
				if (hashSet == null)
				{
					hashSet = new HashSet<int>();
				}
				hashSet.Add(key);
			}
		}
		foreach (MainScreenTipsTarget value in m_MainScreenTipsTargets.Values)
		{
			int worldMapId = value.WorldMapId;
			if (!m_worldMap2AreaUid.ContainsKey(worldMapId) || !hadVaildSpecialMon(worldMapId, allowLocalFallback: false))
			{
				if (hashSet == null)
				{
					hashSet = new HashSet<int>();
				}
				hashSet.Add(worldMapId);
			}
		}
		if (hashSet == null)
		{
			return;
		}
		foreach (int item2 in hashSet)
		{
			RemoveMainScreenTipsTarget(item2);
			InnerRemoveWorldMapArea(item2);
		}
	}
}
