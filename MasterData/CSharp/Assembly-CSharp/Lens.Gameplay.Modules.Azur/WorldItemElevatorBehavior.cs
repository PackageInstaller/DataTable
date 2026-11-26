using System;
using System.Collections.Generic;
using System.Globalization;
using AK.Wwise;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.WorldInteract;
using Cysharp.Text;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Protocal.Cs;
using Protocal.ProtoID;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemElevatorBehavior : WorldItemBehaviorBase
{
	private const string C_VEHICLE_PLATFORM_NAME = "vehiclePlatform";

	private const ECollisionMask C_VEHICLE_PLATFORM_COLLISION_MASK = ECollisionMask.Hero;

	private Action<ICollisionProbe> m_OnCollisionProbeEnter;

	private Action<ICollisionProbe> m_OnCollisionProbeExit;

	private bool m_CollisionProbeHandlersRegistered;

	private readonly HashSet<CharacterMovement> m_PlatformCharacters = new HashSet<CharacterMovement>();

	[SerializeField]
	private Rigidbody m_RigidBody;

	public int upperMoveInteractId = 4131;

	public int lowerMoveInteractId = 4132;

	public int singleMoveInteractId = 4130;

	public GameObject repairTransitionEffect;

	public float repairTransitionDuration = 2f;

	public float moveSpeed = 1f;

	public ElevatorState_NotRepaired notRepairedState;

	public ElevatorState_Repaired repairedState;

	private List<int> m_CurrentVirtualPointSIds = new List<int>();

	private int m_RepairTransitionTimerId;

	private string m_CurrentStateName;

	private Dictionary<string, ElevatorStateBase> m_StateDict = new Dictionary<string, ElevatorStateBase>();

	private int m_LastRepairedStep = -1;

	private int m_PendingPlayMoveToStep = -1;

	private ItemModelControl m_ItemModelControl;

	private List<int> m_SortedElevatorFloorIndexList;

	private int m_MaxFloorIndex;

	private int m_MinFloorIndex;

	public bool IsElevatorMoving => m_PendingPlayMoveToStep >= 0;

	public bool TryRequestElevatorStorey(int storey, int worldMapId, bool isCall = false)
	{
		if (IsElevatorMoving)
		{
			return false;
		}
		CSWorldMapTakeElevator cSWorldMapTakeElevator = ProtoFactory.Get<CSWorldMapTakeElevator>();
		cSWorldMapTakeElevator.floor = (uint)storey;
		cSWorldMapTakeElevator.objId = (uint)worldMapId;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapTakeElevator, cSWorldMapTakeElevator);
		if (isCall)
		{
			ControlElevatorCallAnimation(storey, play: true);
		}
		return true;
	}

	public override void Init()
	{
		m_ItemModelControl = GetComponent<ItemModelControl>();
		m_LastRepairedStep = -1;
		m_PendingPlayMoveToStep = -1;
		m_StateDict.set_Item("未修复", (ElevatorStateBase)notRepairedState);
		m_StateDict.set_Item("修复", (ElevatorStateBase)repairedState);
		InitElevatorFloorIndexList();
		AddCollisionProbeHandlers();
	}

	public override void Reset()
	{
		RemoveCollisionProbeHandlers();
		m_ItemModelControl = null;
		m_StateDict.Clear();
		m_CurrentStateName = null;
		m_LastRepairedStep = -1;
		m_PendingPlayMoveToStep = -1;
		RemoveAllRegisteredVirtualPoints();
		if (m_RepairTransitionTimerId != 0)
		{
			TimerMgr.instance.Stop(m_RepairTransitionTimerId);
			m_RepairTransitionTimerId = 0;
		}
		ResetElevatorFloorIndexList();
	}

	public override void Play(string stateName)
	{
		base.Play(stateName);
		if (!TryGetState<ElevatorStateBase>(stateName, out var state))
		{
			MJLog.LogError("[ElevatorBehavior] Unknown stateName={0}", stateName, ELogModule.WorldItem);
			return;
		}
		RemoveAllRegisteredVirtualPoints();
		if (m_CurrentStateName == "未修复" && stateName == "修复" && repairTransitionEffect != null && repairTransitionDuration > 0f)
		{
			repairTransitionEffect.SetActive(value: true);
			if (TryGetState<ElevatorStateBase>(m_CurrentStateName, out var state2) && state2 is ElevatorState_NotRepaired { repairAudioName: var repairAudioName } elevatorState_NotRepaired)
			{
				Vector3 vector = Vector3.zero;
				EntityHandle controllingEntity = EntityManager.ControllingEntity;
				if (controllingEntity != null && controllingEntity.entity != null && controllingEntity.entity.transform != null)
				{
					vector = controllingEntity.entity.transform.position;
				}
				float num = float.MaxValue;
				GameObject gameObject = null;
				for (int i = 0; i < elevatorState_NotRepaired.unrepairedInteractPointList.Count; i++)
				{
					GameObject gameObject2 = elevatorState_NotRepaired.unrepairedInteractPointList.get_Item(i).positionRef.gameObject;
					if (gameObject2 != null)
					{
						float sqrMagnitude = (gameObject2.transform.position - vector).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
							gameObject = gameObject2;
						}
					}
				}
				if (gameObject != null)
				{
					AudioManager.Play(repairAudioName, gameObject);
				}
			}
			if (m_RepairTransitionTimerId != 0)
			{
				TimerMgr.instance.Stop(m_RepairTransitionTimerId);
				m_RepairTransitionTimerId = 0;
			}
			m_RepairTransitionTimerId = TimerMgr.instance.Once(OnRepairTransitionTimerElapsed, repairTransitionDuration, "ElevatorRepairEffect");
		}
		m_CurrentStateName = stateName;
		List<GameObjectActivePair> activeControlList = state.activeControlList;
		for (int j = 0; j < activeControlList.Count; j++)
		{
			GameObjectActivePair gameObjectActivePair = activeControlList.get_Item(j);
			if (gameObjectActivePair.target != null)
			{
				gameObjectActivePair.target.SetActive(gameObjectActivePair.active);
			}
		}
		int step = 0;
		if (stateName == "修复" && TryGetRepairedFloorStep(out step, out var aliveEntity, out var _, out var _) && aliveEntity != null)
		{
			if (m_LastRepairedStep >= 0 && step != m_LastRepairedStep)
			{
				PlayMoveToStep(m_LastRepairedStep, step);
			}
			else
			{
				SetPositionToStep(step);
			}
		}
		RegisterVirtualPointsForState(state, stateName, step);
	}

	public override bool HasState(string stateName)
	{
		if (string.IsNullOrEmpty(stateName))
		{
			return false;
		}
		return m_StateDict.ContainsKey(stateName);
	}

	public override string GetCurrentState()
	{
		return m_CurrentStateName ?? string.Empty;
	}

	public override IEnumerable<string> GetAllStateName()
	{
		foreach (string key in m_StateDict.Keys)
		{
			yield return key;
		}
	}

	private void AddCollisionProbeHandlers()
	{
		if (m_CollisionProbeHandlersRegistered || !isActiveAndEnabled || !m_RigidBody)
		{
			return;
		}
		ICollider itemModelControl = m_ItemModelControl;
		if (itemModelControl == null)
		{
			return;
		}
		Collider collider = itemModelControl.GetCollider("vehiclePlatform");
		if ((bool)collider && collider.isTrigger)
		{
			if (m_OnCollisionProbeEnter == null)
			{
				m_OnCollisionProbeEnter = OnCollisionProbeEnter;
			}
			itemModelControl.AddCollisionProbeEnterHandler("vehiclePlatform", isTrigger: true, ECollisionMask.Hero, m_OnCollisionProbeEnter);
			if (m_OnCollisionProbeExit == null)
			{
				m_OnCollisionProbeExit = OnCollisionProbeExit;
			}
			itemModelControl.AddCollisionProbeExitHandler("vehiclePlatform", isTrigger: true, ECollisionMask.Hero, m_OnCollisionProbeExit);
			m_CollisionProbeHandlersRegistered = true;
		}
	}

	private void RemoveCollisionProbeHandlers()
	{
		bool collisionProbeHandlersRegistered = m_CollisionProbeHandlersRegistered;
		m_CollisionProbeHandlersRegistered = false;
		foreach (CharacterMovement platformCharacter in m_PlatformCharacters)
		{
			ClearCharacterPlatform(platformCharacter);
		}
		m_PlatformCharacters.Clear();
		if (!collisionProbeHandlersRegistered)
		{
			return;
		}
		ICollider itemModelControl = m_ItemModelControl;
		if (itemModelControl != null)
		{
			if (m_OnCollisionProbeEnter != null)
			{
				itemModelControl.RemoveCollisionProbeEnterHandler("vehiclePlatform", ECollisionMask.Hero, m_OnCollisionProbeEnter);
			}
			if (m_OnCollisionProbeExit != null)
			{
				itemModelControl.RemoveCollisionProbeExitHandler("vehiclePlatform", ECollisionMask.Hero, m_OnCollisionProbeExit);
			}
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		if (!m_CollisionProbeHandlersRegistered || !isActiveAndEnabled || !m_RigidBody || (probe.kMask & ECollisionMask.Hero) == 0 || !(probe is IEntityCollisionProbe { entityHandle: var entityHandle }))
		{
			return;
		}
		AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			BindCharacterPlatform(aliveEntity.characterMovement);
			if (aliveEntity is HeroEntity heroEntity && heroEntity.data.OnMount)
			{
				BindCharacterPlatform((heroEntity.data.mountPetEntity?.GetEntity<AliveEntity>())?.characterMovement);
			}
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		if ((probe.kMask & ECollisionMask.Hero) == 0 || !(probe is IEntityCollisionProbe { entityHandle: var entityHandle }))
		{
			return;
		}
		AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			ClearCharacterPlatform(aliveEntity.characterMovement);
			m_PlatformCharacters.Remove(aliveEntity.characterMovement);
			if (aliveEntity is HeroEntity heroEntity && heroEntity.data.OnMount)
			{
				CharacterMovement characterMovement = (heroEntity.data.mountPetEntity?.GetEntity<AliveEntity>())?.characterMovement;
				ClearCharacterPlatform(characterMovement);
				m_PlatformCharacters.Remove(characterMovement);
			}
		}
	}

	private void BindCharacterPlatform(CharacterMovement characterMovement)
	{
		if ((bool)characterMovement)
		{
			characterMovement.SetPlatform(m_RigidBody, CharacterMovement.EMovingPlatformType.Elevator);
			m_PlatformCharacters.Add(characterMovement);
		}
	}

	private void ClearCharacterPlatform(CharacterMovement characterMovement)
	{
		if ((bool)characterMovement && characterMovement.movingPlatform.platform == m_RigidBody)
		{
			characterMovement.SetPlatform(null);
		}
	}

	private bool TryGetState<T>(string stateName, out T state) where T : ElevatorStateBase
	{
		if (m_StateDict.TryGetValue(stateName, out var value))
		{
			state = value as T;
			return state != null;
		}
		state = null;
		return false;
	}

	private bool TryGetRepairedFloorStep(out int step, out AliveEntity aliveEntity, out int worldMapId, out int worldId)
	{
		step = 0;
		aliveEntity = null;
		worldMapId = 0;
		worldId = 0;
		if (m_ItemModelControl == null)
		{
			MJLog.LogError("[ElevatorBehavior] TryGetRepairedFloorStep 获取 ItemModelControl 失败, gameObjectName = {0}", gameObject.name, ELogModule.WorldItem);
			return false;
		}
		EntityHandle entity = EntityManager.GetEntity(m_ItemModelControl.entityId);
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		aliveEntity = entity.GetEntity<AliveEntity>();
		WorldEntity entity2 = entity.GetEntity<WorldEntity>();
		if (entity2 == null || aliveEntity == null)
		{
			return false;
		}
		worldMapId = entity2.worldData.worldMapId;
		worldId = entity2.worldData.worldId;
		ulong worldUnitId = entity2.worldData.worldUnitId;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit == null)
		{
			return false;
		}
		step = worldUnit.GetComponent<WorldUnitStateComponent>()?.StateStep ?? 0;
		step = Mathf.Clamp(step, 0, 5);
		return true;
	}

	private static bool TryParseVector3(string value, out Vector3 result)
	{
		result = Vector3.zero;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		int length = value.Length;
		for (int i = 0; i <= length; i++)
		{
			if (i == length || value.get_Chars(i) == ',')
			{
				string text = value.Substring(num, i - num);
				num = i + 1;
				if (string.IsNullOrWhiteSpace(text))
				{
					return false;
				}
				if (!float.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					return false;
				}
				switch (num2)
				{
				case 0:
					result.x = result2;
					break;
				case 1:
					result.y = result2;
					break;
				case 2:
					result.z = result2;
					break;
				default:
					return false;
				}
				num2++;
			}
		}
		return num2 == 3;
	}

	private static bool GetPositionForStep(ElevatorState_Repaired state, int step, int worldMapId, int worldId, out Vector3 localPos)
	{
		localPos = Vector3.zero;
		if (state == null)
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, worldId);
		string key = ZString.Format("elevator_floor_{0}", step);
		if (data != null && data.expandParams != null && data.expandParams.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value) && TryParseVector3(value, out localPos))
		{
			return true;
		}
		if (!state.TryGetRepairedFloorConfig(step, out var config))
		{
			return false;
		}
		localPos = config.floorPosition;
		return true;
	}

	private void SetPositionToStep(int step)
	{
		if (TryGetState<ElevatorState_Repaired>("修复", out var state) && TryGetRepairedFloorStep(out var _, out var aliveEntity, out var worldMapId, out var worldId) && GetPositionForStep(state, step, worldMapId, worldId, out var localPos))
		{
			float speed = ((moveSpeed > 0f) ? moveSpeed : 1f);
			if (IsElevatorMoving)
			{
				ControlElevatorMoveAnimation(m_PendingPlayMoveToStep, play: false);
			}
			m_PendingPlayMoveToStep = -1;
			SetElevatorPositionViaVehicleSystem(aliveEntity, localPos, speed);
			m_LastRepairedStep = step;
		}
	}

	private void PlayMoveToStep(int fromStep, int toStep)
	{
		if (TryGetState<ElevatorState_Repaired>("修复", out var state) && TryGetRepairedFloorStep(out var _, out var aliveEntity, out var worldMapId, out var worldId) && GetPositionForStep(state, fromStep, worldMapId, worldId, out var localPos) && GetPositionForStep(state, toStep, worldMapId, worldId, out var localPos2))
		{
			float num = ((moveSpeed > 0f) ? moveSpeed : 1f);
			float num2 = Vector3.Distance(localPos, localPos2) / num;
			float elevatorAudioTime = state.elevatorAudioTime;
			float runningAudioTime = Mathf.Max(0f, num2 - elevatorAudioTime * 2f);
			VehicleEventData vehicleEventData = ClassManager.Get<VehicleEventData>();
			vehicleEventData.vehicleEventType = VehicleEventData.EVehicleEventType.EPlay;
			vehicleEventData.startPos = localPos;
			vehicleEventData.endPos = localPos2;
			vehicleEventData.speed = num;
			vehicleEventData.startAudioName = state.elevatorStartAudioName;
			vehicleEventData.runningAudioName = state.elevatorRunningAudioName;
			vehicleEventData.endAudioName = state.elevatorEndAudioName;
			vehicleEventData.startAudioTime = elevatorAudioTime;
			vehicleEventData.runningAudioTime = runningAudioTime;
			vehicleEventData.endCb = OnElevatorMoveEnd;
			m_PendingPlayMoveToStep = toStep;
			aliveEntity.Transmit(ETransmitType.SetVehicleData, vehicleEventData);
			ClassManager.Free(vehicleEventData);
			ControlElevatorMoveAnimation(toStep, play: true);
		}
	}

	private void OnElevatorMoveEnd()
	{
		if (IsElevatorMoving)
		{
			ControlElevatorMoveAnimation(m_PendingPlayMoveToStep, play: false);
			m_LastRepairedStep = m_PendingPlayMoveToStep;
			m_PendingPlayMoveToStep = -1;
			if (isActiveAndEnabled && !(m_CurrentStateName != "修复") && TryGetState<ElevatorState_Repaired>("修复", out var state))
			{
				RemoveAllRegisteredVirtualPoints();
				RegisterVirtualPointsForState(state, m_CurrentStateName, m_LastRepairedStep);
			}
		}
	}

	private void ControlElevatorMoveAnimation(int step, bool play)
	{
		if (repairedState == null || !repairedState.TryGetRepairedFloorConfig(step, out var config))
		{
			return;
		}
		for (int i = 0; i < config.moveAnimationPlayPairList.Count; i++)
		{
			Elevator_AnimationPlayPair elevator_AnimationPlayPair = config.moveAnimationPlayPairList.get_Item(i);
			if (!elevator_AnimationPlayPair.animationPlayer || string.IsNullOrEmpty(elevator_AnimationPlayPair.animationName))
			{
				continue;
			}
			if (play)
			{
				elevator_AnimationPlayPair.animationPlayer.Play(elevator_AnimationPlayPair.animationName);
				if (!string.IsNullOrEmpty(config.moveAudioName))
				{
					AudioManager.Play(config.moveAudioName, config.moveAudioSourcePoint);
				}
			}
			else
			{
				elevator_AnimationPlayPair.animationPlayer.Stop();
			}
		}
	}

	private void ControlElevatorCallAnimation(int step, bool play)
	{
		if (repairedState == null || !repairedState.TryGetRepairedFloorConfig(step, out var config))
		{
			return;
		}
		for (int i = 0; i < config.callAnimationPlayPairList.Count; i++)
		{
			Elevator_AnimationPlayPair elevator_AnimationPlayPair = config.callAnimationPlayPairList.get_Item(i);
			if (!elevator_AnimationPlayPair.animationPlayer || string.IsNullOrEmpty(elevator_AnimationPlayPair.animationName))
			{
				continue;
			}
			if (play)
			{
				elevator_AnimationPlayPair.animationPlayer.Play(elevator_AnimationPlayPair.animationName);
				if (!string.IsNullOrEmpty(config.callAudioName))
				{
					AudioManager.Play(config.callAudioName, elevator_AnimationPlayPair.animationPlayer.gameObject);
				}
			}
			else
			{
				elevator_AnimationPlayPair.animationPlayer.Stop();
			}
		}
	}

	private void SetElevatorPositionViaVehicleSystem(AliveEntity aliveEntity, Vector3 localPos, float speed = 1f)
	{
		VehicleEventData vehicleEventData = ClassManager.Get<VehicleEventData>();
		vehicleEventData.vehicleEventType = VehicleEventData.EVehicleEventType.EInit;
		vehicleEventData.startPos = (vehicleEventData.endPos = localPos);
		vehicleEventData.speed = speed;
		aliveEntity.Transmit(ETransmitType.SetVehicleData, vehicleEventData);
		ClassManager.Free(vehicleEventData);
	}

	private void OnRepairTransitionTimerElapsed(float deltaTime)
	{
		m_RepairTransitionTimerId = 0;
		if (repairTransitionEffect != null)
		{
			repairTransitionEffect.SetActive(value: false);
		}
	}

	private void RemoveAllRegisteredVirtualPoints()
	{
		_ = m_CurrentVirtualPointSIds.Count;
		_ = 0;
		for (int i = 0; i < m_CurrentVirtualPointSIds.Count; i++)
		{
			AzurWorld.InteractMgr.RemoveVirtualPointWorldInteract(m_CurrentVirtualPointSIds.get_Item(i));
		}
		m_CurrentVirtualPointSIds.Clear();
	}

	private void RegisterVirtualPointsForState(ElevatorStateBase state, string stateName, int currentStep)
	{
		if (IsElevatorMoving)
		{
			return;
		}
		if (!TryGetWorldMapIdForParam(out var worldMapId, out var worldId, out var entityId))
		{
			MJLog.LogError("[ElevatorBehavior] RegisterVirtualPointsForState 获取 worldMapId 失败", ELogModule.WorldItem);
		}
		else if (state is ElevatorState_Repaired elevatorState_Repaired)
		{
			if (!elevatorState_Repaired.TryGetRepairedFloorConfig(currentStep, out var config))
			{
				MJLog.LogError("[ElevatorBehavior] RegisterVirtualPointsForState 获取当前层配置失败, worldMapId: {0} currentFloorIndex: {1}", worldMapId, currentStep, ELogModule.WorldItem);
				return;
			}
			for (int i = 0; i < elevatorState_Repaired.repairedFloorConfigList.Count; i++)
			{
				Elevator_RepairedSingleFloorConfig elevator_RepairedSingleFloorConfig = elevatorState_Repaired.repairedFloorConfigList.get_Item(i);
				if (elevator_RepairedSingleFloorConfig.floorIndex != currentStep && !(elevator_RepairedSingleFloorConfig.callInteractPoint == null) && elevator_RepairedSingleFloorConfig.callConfigId != 0)
				{
					Vector3 position = elevator_RepairedSingleFloorConfig.callInteractPoint.transform.position;
					string param = ZString.Format("{0},1,{1},{2},{3},{4}", worldMapId, elevator_RepairedSingleFloorConfig.floorIndex, entityId, m_MaxFloorIndex, m_MinFloorIndex);
					WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddVirtualPointWorldInteract(position, elevator_RepairedSingleFloorConfig.callConfigId, param);
					if (worldInteractObject != null)
					{
						m_CurrentVirtualPointSIds.Add(worldInteractObject.GetSID());
					}
				}
			}
			(int, int) siblingFloorIndex = GetSiblingFloorIndex(currentStep);
			bool flag = siblingFloorIndex.Item1 != -1 && siblingFloorIndex.Item2 != -1;
			int item = siblingFloorIndex.Item2;
			if (item != -1 && elevatorState_Repaired.TryGetRepairedFloorConfig(item, out var _))
			{
				Vector3 position2 = config.moveInteractPoint.transform.position;
				string param2 = ZString.Format("{0},2,{1},{2},{3},{4}", worldMapId, item, entityId, m_MaxFloorIndex, m_MinFloorIndex);
				int configId = (flag ? upperMoveInteractId : singleMoveInteractId);
				WorldInteractObject worldInteractObject2 = AzurWorld.InteractMgr.AddVirtualPointWorldInteract(position2, configId, param2);
				if (worldInteractObject2 != null)
				{
					m_CurrentVirtualPointSIds.Add(worldInteractObject2.GetSID());
				}
			}
			var (num, _) = siblingFloorIndex;
			if (num != -1 && elevatorState_Repaired.TryGetRepairedFloorConfig(num, out var _))
			{
				Vector3 position3 = config.moveInteractPoint.transform.position;
				string param3 = ZString.Format("{0},2,{1},{2},{3},{4}", worldMapId, num, entityId, m_MaxFloorIndex, m_MinFloorIndex);
				int configId2 = (flag ? lowerMoveInteractId : singleMoveInteractId);
				WorldInteractObject worldInteractObject3 = AzurWorld.InteractMgr.AddVirtualPointWorldInteract(position3, configId2, param3);
				if (worldInteractObject3 != null)
				{
					m_CurrentVirtualPointSIds.Add(worldInteractObject3.GetSID());
				}
			}
		}
		else
		{
			if (!(state is ElevatorState_NotRepaired elevatorState_NotRepaired))
			{
				return;
			}
			TDWorldmap data = TDWorldmapTable.GetData(worldMapId, worldId);
			if (elevatorState_NotRepaired.unrepairedInteractPointList == null)
			{
				MJLog.LogError("[ElevatorBehavior] RegisterVirtualPointsForState 未修复交互点列表为空", ELogModule.WorldItem);
				return;
			}
			for (int j = 0; j < elevatorState_NotRepaired.unrepairedInteractPointList.Count; j++)
			{
				Elevator_UnrepairedInteractPoint elevator_UnrepairedInteractPoint = elevatorState_NotRepaired.unrepairedInteractPointList.get_Item(j);
				if (elevator_UnrepairedInteractPoint.configId != 0 && !(elevator_UnrepairedInteractPoint.positionRef == null))
				{
					Vector3 position4 = elevator_UnrepairedInteractPoint.positionRef.transform.position;
					int arg = elevator_UnrepairedInteractPoint.repairConfig;
					if (data != null && data.expandParams != null && data.expandParams.TryGetValue(ZString.Format("repair_config_{0}", j), out var value) && int.TryParse(value, out var result))
					{
						arg = result;
					}
					string param4 = ZString.Format("{0},{1},{2}", worldMapId, arg, entityId);
					WorldInteractObject worldInteractObject4 = AzurWorld.InteractMgr.AddVirtualPointWorldInteract(position4, elevator_UnrepairedInteractPoint.configId, param4);
					if (worldInteractObject4 != null)
					{
						m_CurrentVirtualPointSIds.Add(worldInteractObject4.GetSID());
					}
				}
			}
		}
	}

	private bool TryGetWorldMapIdForParam(out int worldMapId, out int worldId, out int entityId)
	{
		worldMapId = 0;
		worldId = 0;
		entityId = 0;
		if (m_ItemModelControl == null)
		{
			return false;
		}
		EntityHandle entity = EntityManager.GetEntity(m_ItemModelControl.entityId);
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		WorldEntity entity2 = entity.GetEntity<WorldEntity>();
		if (entity2 == null)
		{
			return false;
		}
		worldMapId = entity2.worldData.worldMapId;
		worldId = entity2.worldData.worldId;
		entityId = entity2.data.entityId;
		return true;
	}

	public void SetCertainFloorCallScanLightEnabled(int floorIndex, OpaqueModelCollector _collector)
	{
		if (TryGetState<ElevatorState_Repaired>("修复", out var state) && state.TryGetRepairedFloorConfig(floorIndex, out var config))
		{
			_collector.AddMesh(config.scanLightRendererList);
		}
	}

	public void SetMoveInteractScanLightEnabled(OpaqueModelCollector _collector)
	{
		if (TryGetState<ElevatorState_Repaired>("修复", out var state))
		{
			_collector.AddMesh(state.moveInteractScanLightRendererList);
		}
	}

	private void InitElevatorFloorIndexList()
	{
		m_SortedElevatorFloorIndexList = AzurCollectionPool<List<int>, int>.Get();
		m_MaxFloorIndex = int.MinValue;
		m_MinFloorIndex = int.MaxValue;
		for (int i = 0; i < repairedState.repairedFloorConfigList.Count; i++)
		{
			Elevator_RepairedSingleFloorConfig elevator_RepairedSingleFloorConfig = repairedState.repairedFloorConfigList.get_Item(i);
			if (elevator_RepairedSingleFloorConfig != null && elevator_RepairedSingleFloorConfig.floorIndex != 0)
			{
				m_SortedElevatorFloorIndexList.Add(elevator_RepairedSingleFloorConfig.floorIndex);
				if (elevator_RepairedSingleFloorConfig.floorIndex > m_MaxFloorIndex)
				{
					m_MaxFloorIndex = elevator_RepairedSingleFloorConfig.floorIndex;
				}
				if (elevator_RepairedSingleFloorConfig.floorIndex < m_MinFloorIndex)
				{
					m_MinFloorIndex = elevator_RepairedSingleFloorConfig.floorIndex;
				}
			}
		}
		m_SortedElevatorFloorIndexList.Sort(ElevatorFloorIndexToSortFunc);
	}

	private void ResetElevatorFloorIndexList()
	{
		if (m_SortedElevatorFloorIndexList != null)
		{
			AzurCollectionPool<List<int>, int>.Release(m_SortedElevatorFloorIndexList);
		}
	}

	private int ElevatorFloorIndexToSortFunc(int floorIndexA, int floorIndexB)
	{
		Elevator_RepairedSingleFloorConfig config = null;
		Elevator_RepairedSingleFloorConfig config2 = null;
		if (repairedState.TryGetRepairedFloorConfig(floorIndexA, out config) && repairedState.TryGetRepairedFloorConfig(floorIndexB, out config2))
		{
			return config.floorPosition.y.CompareTo(config2.floorPosition.y);
		}
		return floorIndexA.CompareTo(floorIndexB);
	}

	private (int, int) GetSiblingFloorIndex(int floorIndex)
	{
		if (m_SortedElevatorFloorIndexList == null || m_SortedElevatorFloorIndexList.Count == 0)
		{
			return (-1, -1);
		}
		int item = -1;
		int item2 = -1;
		int num = -1;
		for (int i = 0; i < m_SortedElevatorFloorIndexList.Count; i++)
		{
			if (m_SortedElevatorFloorIndexList.get_Item(i) == floorIndex)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			return (-1, -1);
		}
		if (num > 0)
		{
			item = m_SortedElevatorFloorIndexList.get_Item(num - 1);
		}
		if (num < m_SortedElevatorFloorIndexList.Count - 1)
		{
			item2 = m_SortedElevatorFloorIndexList.get_Item(num + 1);
		}
		return (item, item2);
	}

	private void OnEnable()
	{
		AddCollisionProbeHandlers();
	}

	private void OnDisable()
	{
		RemoveCollisionProbeHandlers();
	}

	private void OnDestroy()
	{
		RemoveCollisionProbeHandlers();
		m_CurrentStateName = null;
		m_PendingPlayMoveToStep = -1;
		RemoveAllRegisteredVirtualPoints();
		if (m_RepairTransitionTimerId != 0)
		{
			TimerMgr.instance.Stop(m_RepairTransitionTimerId);
			m_RepairTransitionTimerId = 0;
		}
	}
}
