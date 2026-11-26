using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Gameplay.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

internal sealed class MyPlayerPositionComponent
{
	private MyPlayerUnit m_BoundMyPlayerUnit;

	private Vector3 m_lastReportedPos = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);

	private readonly PlayerManager m_PlayerMgr;

	private readonly PositionLedgerComponent m_Ledger;

	private bool m_check = true;

	internal static bool PendingFirstEntryGrounding { get; private set; }

	private MyPlayerData MyPlayerData => m_PlayerMgr.myPlayerData;

	internal MyPlayerPositionComponent(PlayerManager playerMgr, PositionLedgerComponent ledger)
	{
		m_PlayerMgr = playerMgr;
		m_Ledger = ledger;
		m_check = true;
	}

	internal void OnCreate()
	{
		RegisterMyPlayerEvents();
	}

	internal void OnDestroy()
	{
		UnbindMyPlayerUnit();
		UnregisterMyPlayerEvents();
	}

	internal void OnUpdate(float deltaTime)
	{
		OnMyPlayerLiveTick(deltaTime);
	}

	internal void BindMyPlayerUnit(MyPlayerUnit unit)
	{
		UnbindMyPlayerUnit();
		m_BoundMyPlayerUnit = unit;
		if (unit != null)
		{
			unit.AttachEvent(EPlayerInternalEvent.CheckPos, OnCheckPos);
			unit.AttachEvent(EPlayerInternalEvent.SyncPlayerMove, OnSyncPlayerMove);
			unit.AttachEvent(EPlayerInternalEvent.PlayerToOutStuck, OnPlayerToOutStuck);
			m_check = true;
		}
	}

	internal void UnbindMyPlayerUnit()
	{
		if (m_BoundMyPlayerUnit != null)
		{
			m_check = false;
			m_BoundMyPlayerUnit.RemoveEvent(EPlayerInternalEvent.CheckPos, OnCheckPos);
			m_BoundMyPlayerUnit.RemoveEvent(EPlayerInternalEvent.SyncPlayerMove, OnSyncPlayerMove);
			m_BoundMyPlayerUnit.RemoveEvent(EPlayerInternalEvent.PlayerToOutStuck, OnPlayerToOutStuck);
			m_BoundMyPlayerUnit = null;
		}
	}

	private void RegisterMyPlayerEvents()
	{
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.LateCutWorldStart, OnLateCutWorldStart);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		m_PlayerMgr.RegisterEvent(EPlayerEvent.ETranferToClosestEvent, OnTransferToClosestEvent);
		m_PlayerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		m_check = true;
	}

	private void UnregisterMyPlayerEvents()
	{
		m_check = false;
		m_PlayerMgr.UnregisterEvent(EPlayerEvent.ETranferToClosestEvent, OnTransferToClosestEvent);
		m_PlayerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.LateCutWorldStart, OnLateCutWorldStart);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		PendingFirstEntryGrounding = false;
	}

	private void OnCutWorldStart(EGameFlowEvent eve, VarList args)
	{
		PendingFirstEntryGrounding = true;
		InvalidateWorldEntryPositions();
	}

	private void OnLateCutWorldStart(EGameFlowEvent eve, VarList args)
	{
		EFlowType curRunningFlow = GameFlow.CurRunningFlow;
		if (curRunningFlow == EFlowType.ToSimulate || curRunningFlow == EFlowType.ToLevelSimulate || curRunningFlow == EFlowType.ToPurifySimulate)
		{
			PendingFirstEntryGrounding = true;
			InvalidateWorldEntryPositions();
		}
	}

	private void OnCutWorldComplete(EGameFlowEvent eve, VarList args)
	{
		EFlowType curRunningFlow = GameFlow.CurRunningFlow;
		if (curRunningFlow == EFlowType.ToSimulate || curRunningFlow == EFlowType.ToLevelSimulate || curRunningFlow == EFlowType.ToPurifySimulate)
		{
			PendingFirstEntryGrounding = false;
			m_check = true;
		}
	}

	private void InvalidateWorldEntryPositions()
	{
		m_Ledger.Invalidate(EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth | EPosLedgerSource.ClientPostTransfer | EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling);
	}

	private void OnCutWorldEnd(EGameFlowEvent eve, VarList args)
	{
		try
		{
			if (GameFlow.HasDeferredSameSceneTransfer())
			{
				return;
			}
			bool flag = AzurWorld.proxyCenter.ConsumeTaskCrossWorldTransferGuard();
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.IsValid() && AzurWorld.proxyCenter.curWorldType != EWorldType.WhiteBox && AzurWorld.proxyCenter.curWorldType != EWorldType.Photo && IsInvalidGroundPos(controllingEntity.GetEntity<AliveEntity>().data.GetPosition()))
			{
				if (flag)
				{
					return;
				}
				if (IsInvalidGroundPos(MyPlayerData.mapData.GetPlayerPosition()))
				{
					PlayerToOutStuck(useTaskTransPoint: false);
					return;
				}
			}
			m_Ledger.Invalidate(EPosLedgerSource.ClientPostTransfer | EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling);
			Vector3 playerPosition = MyPlayerData.mapData.GetPlayerPosition();
			float playerAngle = MyPlayerData.mapData.GetPlayerAngle();
			Quaternion rotation = Quaternion.Euler(0f, playerAngle, 0f);
			m_Ledger.Set(EPosLedgerSource.ServerSceneBirth, playerPosition, rotation);
			EntityHandle controllingEntity2 = EntityManager.ControllingEntity;
			if (controllingEntity2 != null && controllingEntity2.IsValid() && !Macro.IsBattleSimulator)
			{
				AliveEntity entity = controllingEntity2.GetEntity<AliveEntity>();
				if (entity != null)
				{
					entity.SetSafePosition(playerPosition, EPlayerTeleportPolicy.LoginOrReconnect);
					entity.SetRotation(rotation);
				}
			}
			CheckPosition();
		}
		finally
		{
			PendingFirstEntryGrounding = false;
		}
	}

	private void OnTransferSceneEnd(EGameFlowEvent eve, VarList args)
	{
		foreach (KeyValuePair<int, FormationHero> formationHero in MyPlayerData.formationHeroes)
		{
			FormationHero value = formationHero.Value;
			if (value.GetHeroEntity() != null)
			{
				value.GetHeroEntity().GetEntity<AliveEntity>().Transmit(ETransmitType.TransferEnd, null);
			}
		}
		EntityHandle mountEntity = MyPlayerData.mountData.GetMountEntity();
		if (mountEntity != null && mountEntity.IsValid())
		{
			mountEntity.GetEntity<AliveEntity>()?.Transmit(ETransmitType.TransferEnd, null);
		}
		CheckPosition();
	}

	private static bool IsInvalidGroundPos(Vector3 pos)
	{
		if (WorldSceneManager.IsInCollisionArea(pos))
		{
			return pos.y < -500f;
		}
		return true;
	}

	private void OnCheckPos(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		CheckPosition();
	}

	private void OnTransferToClosestEvent(EPlayerEvent id, VarList args)
	{
		Vector3 v = args.GetV3(0);
		int num = args.GetInt(1);
		if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.IsValid() && EntityManager.ControllingEntity.entity.data.entityId == num && !GameFlow.inLoading)
		{
			int curWorldId = AzurWorld.Instance.CurWorldId;
			int closestPosition = TDWorldBorthposTable.GetClosestPosition(curWorldId, v, out var success);
			if (success)
			{
				AzurWorld.proxyCenter.RequestTransfer(curWorldId, closestPosition);
			}
			else
			{
				MJLog.LogError("传送失败, 当前场景ID{0} 无法找到传送点, 无法传送, 策划未给当前场景配置传送点!!!", curWorldId, ELogModule.PlayerUnit);
			}
		}
	}

	private void OnSyncPlayerMove(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		ulong num = vars.GetUlong(0);
		Vector3 v = vars.GetV3(1);
		float num2 = vars.GetFloat(2);
		if ((uint)DataUtil.GetUuid2PlayerId(num) != MyPlayerData.playerId)
		{
			return;
		}
		using (new ProfilerScopeName("OnSyncPlayerMove"))
		{
			if (m_BoundMyPlayerUnit == null)
			{
				return;
			}
			bool flag = false;
			if (MyPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
			{
				if (num == MyPlayerData.kiBoTransformData.guid)
				{
					flag = true;
				}
			}
			else if (HeroHelper.IsHeroTypeNeedDeal(DataUtil.GetUuid2FightObjType(num)))
			{
				flag = true;
			}
			if (flag)
			{
				MyPlayerData.mapData.PopulatePos(v, num2);
				m_Ledger.Set(EPosLedgerSource.ServerSync, v, Quaternion.Euler(0f, num2, 0f));
				m_PlayerMgr.Dispatch(EPlayerEvent.MyPlayerPosUpdate, VarList.Get() < v < num2);
			}
		}
	}

	private void OnPlayerToOutStuck(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		PlayerToOutStuck();
	}

	private void PlayerToOutStuck(bool useTaskTransPoint = true)
	{
		EventAdapter<EGuideEvents>.instance?.Dispatch(EGuideEvents.PlayerToOutStuck);
		int pointId = 0;
		if (useTaskTransPoint && AzurWorld.TaskMgr.GetTaskTransPoint(ref pointId))
		{
			AzurWorld.proxyCenter.RequestTransfer(AzurWorld.Instance.CurWorldId, pointId, ETranslateLoadingType.Default, isStuck: true);
			return;
		}
		Vector3 playerBirthPos = AzurWorld.playerMgr.myPlayerData.playerBirthPos;
		MapStore store = StoreManager.GetStore<MapStore>();
		if (store.GetClosestUnlockStarPoint(AzurWorld.Instance.CurWorldId, playerBirthPos, float.MaxValue, out pointId))
		{
			AzurWorld.proxyCenter.RequestTransfer(AzurWorld.Instance.CurWorldId, pointId, ETranslateLoadingType.Default, isStuck: true);
		}
		else if (store.GetClosestUnlockPoint(AzurWorld.Instance.CurWorldId, playerBirthPos, 200f, out pointId))
		{
			AzurWorld.proxyCenter.RequestTransfer(AzurWorld.Instance.CurWorldId, pointId, ETranslateLoadingType.Default, isStuck: true);
		}
		else if (TDWorldBorthposTable.QueryCityBirthPos(AzurWorld.Instance.CurWorldId, out pointId))
		{
			AzurWorld.proxyCenter.RequestTransfer(AzurWorld.Instance.CurWorldId, pointId, ETranslateLoadingType.Default, isStuck: true);
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		if (args.GetInt(0) != args.GetInt(1))
		{
			m_Ledger.Invalidate(EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling);
		}
	}

	public void CheckPlayerPos(bool check)
	{
		m_check = check;
	}

	private void OnMyPlayerLiveTick(float deltaTime)
	{
		if (GameFlow.inLoading || PendingFirstEntryGrounding)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return;
		}
		AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
		Vector3 position = entity.data.GetPosition();
		Quaternion rotation = entity.data.GetRotation();
		if (m_check && entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground && !entity.characterMovement.isOnGround && (!PhysicalUtility.CheckPosIsValid(position, out var target) || target.y < position.y - 50f))
		{
			if (WorldSceneManager.FindNearestNavGroundPoint(position, out var nearestPos, 50f))
			{
				entity.characterMovement.SetPosition(nearestPos);
			}
			else
			{
				PlayerToOutStuck();
			}
		}
		m_Ledger.Set(EPosLedgerSource.LiveControlling, position, rotation);
		if (MyPlayerData.mainControlType == EPlayerMainControlType.Mount)
		{
			m_Ledger.Set(EPosLedgerSource.Mount, position, rotation);
		}
	}

	private void CheckPosition(int bevType = 0)
	{
		if (EntityManager.ControllingEntity == null || !EntityManager.ControllingEntity.IsValid())
		{
			return;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			Vector3 position = entity.data.GetPosition();
			if (bevType != 1 && !(Vector3.SqrMagnitude(m_lastReportedPos - position) < 1f))
			{
				Vector3 eulerAngles = entity.data.GetRotation().eulerAngles;
				int areaId = AzurWorld.areaManager.GetAreaId();
				m_lastReportedPos = position;
				float x = position.x * 100f;
				float y = position.y * 100f;
				float z = position.z * 100f;
				float angle = eulerAngles.y * 100f;
				EntityManager.HeroMoveCommand(x, y, z, angle, areaId, bevType);
			}
		}
	}

	internal void PopulateClientSceneBirth(ref Vector3 position, ref Quaternion rotation)
	{
		GetCurSceneBirthPos(ref position, ref rotation);
		m_Ledger.Set(EPosLedgerSource.ClientSceneBirth, position, rotation);
	}

	internal void GetCurSceneBirthPos(ref Vector3 position, ref Quaternion rotation)
	{
		int pointId;
		if (TryGetKiboNestBirthPos(out var position2))
		{
			position = position2;
		}
		else if (TDWorldBorthposTable.QueryCityBirthPos(AzurWorld.Instance.CurWorldId, out pointId) && pointId != 0)
		{
			position = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(pointId).borthPoint.ToVec3();
		}
	}

	internal void GetSceneLoadBirthPosAndRot(out Vector3 position, out Vector3 rotation)
	{
		position = Vector3.zero;
		rotation = Vector3.zero;
		EWorldType proxyType = AzurWorld.proxyCenter.curProxy.proxyType;
		int worldId = AzurWorld.proxyCenter.curProxy.worldId;
		PositionSnapshot snapshot;
		if (Macro.IsKiboDuelSimulator && worldId != 99997)
		{
			ApplyKiboSceneLoadBirth(out position, out rotation);
		}
		else if (IsSimulatorWorld(proxyType))
		{
			Quaternion rotation2 = Quaternion.identity;
			TryResolveBirthFromWorld(ref position, ref rotation2);
			SetServerSceneBirth(position, rotation2);
			rotation = rotation2.eulerAngles;
		}
		else if (TryGetBirthSnapshot(out snapshot))
		{
			position = snapshot.position;
			rotation = snapshot.rotation.eulerAngles;
		}
		else
		{
			Quaternion rotation3 = Quaternion.identity;
			TryResolveBirthFromWorld(ref position, ref rotation3);
			rotation = rotation3.eulerAngles;
		}
	}

	internal void GetTargetBirthPos(ref Vector3 position, ref Quaternion rotation)
	{
		TryResolveBirthFromWorld(ref position, ref rotation);
	}

	private static bool IsSimulatorWorld(EWorldType worldType)
	{
		if (worldType != EWorldType.BigBattleWorld && worldType != EWorldType.LevelSimulator)
		{
			return worldType == EWorldType.PurifySimulator;
		}
		return true;
	}

	private bool TryGetBirthSnapshot(out PositionSnapshot snapshot)
	{
		return m_Ledger.TryGet(EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth, out snapshot);
	}

	private void SetServerSceneBirth(Vector3 position, Quaternion rotation)
	{
		m_Ledger.Set(EPosLedgerSource.ServerSceneBirth, position, rotation);
	}

	private void TryResolveBirthFromWorld(ref Vector3 position, ref Quaternion rotation)
	{
		switch (AzurWorld.proxyCenter.curWorldType)
		{
		case EWorldType.KiboDuelSimulator:
			ResolveKiboBirth(ref position);
			break;
		case EWorldType.BigBattleWorld:
		case EWorldType.LevelSimulator:
		case EWorldType.PurifySimulator:
			ResolveSimulatorTableBirth(ref position, ref rotation);
			break;
		default:
			ResolveMapDataBirth(ref position, ref rotation);
			break;
		}
	}

	private void ApplyKiboSceneLoadBirth(out Vector3 position, out Vector3 rotationEuler)
	{
		Vector3 position2 = Vector3.zero;
		ResolveKiboBirth(ref position2);
		WorldMapPlayer worldMapPlayer = ProtoFactory.Get<WorldMapPlayer>();
		worldMapPlayer.moves.Add(ProtoFactory.Get<MoveInfo>());
		worldMapPlayer.moves.get_Item(0).pos = position2.ToServerPos();
		MyPlayerData.SyncPlayerMapData(worldMapPlayer);
		position = MyPlayerData.mapData.GetPlayerPosition();
		float playerAngle = MyPlayerData.mapData.GetPlayerAngle();
		Quaternion rotation = Quaternion.Euler(0f, playerAngle, 0f);
		SetServerSceneBirth(position, rotation);
		rotationEuler = rotation.eulerAngles;
	}

	private static void ResolveKiboBirth(ref Vector3 position)
	{
		if (TryGetKiboNestBirthPos(out var position2))
		{
			position = position2;
		}
		else
		{
			position = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(KiboDuelSimulatorManager.instance.kiboDuelTeam.sceneId).worldBorthPos).borthPoint.ToVec3();
		}
	}

	private static void ResolveSimulatorTableBirth(ref Vector3 position, ref Quaternion rotation)
	{
		TryResolveTableBirthByWorldId(AzurWorld.Instance.CurWorldId, out position, out rotation);
	}

	private static bool TryResolveTableBirthByWorldId(int worldId, out Vector3 position, out Quaternion rotation)
	{
		position = Vector3.zero;
		rotation = Quaternion.identity;
		if (!TDWorldBorthposTable.QueryCityBirthPos(worldId, out var pointId) || pointId == 0)
		{
			return false;
		}
		TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(pointId);
		if (data == null)
		{
			return false;
		}
		position = data.borthPoint.ToVec3();
		rotation = Quaternion.Euler(data.GetRotation());
		return true;
	}

	private void ResolveMapDataBirth(ref Vector3 position, ref Quaternion rotation)
	{
		position = MyPlayerData.mapData.GetPlayerPosition();
		float playerAngle = MyPlayerData.mapData.GetPlayerAngle();
		rotation = Quaternion.Euler(0f, playerAngle, 0f);
	}

	private static bool TryGetKiboNestBirthPos(out Vector3 position)
	{
		position = default;
		if (!Macro.IsKiboRingSimulator || KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd().worldBorthPos != 0)
		{
			return false;
		}
		TDKiboDuelMap mapTd = KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd();
		TDWorldPosPath data = TDWorldPosPathTable.GetData(mapTd.prefabID, mapTd.nestBorthPos1.get_Item(1), mapTd.nestBorthPos1.get_Item(2));
		if (data == null)
		{
			return false;
		}
		position = data.posPoint.ToVec3();
		return true;
	}
}
