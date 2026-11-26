using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Table;
using DG.Tweening;
using Gameplay.Tools.TimelineSplitTool;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.World;

public class EggTakeupProcessor : IClass
{
	public enum EPlayState
	{
		None,
		Start,
		LoadAssetsEnd,
		MoveToEggEnd,
		EggTakeup,
		End
	}

	private const string PATH_PREFIX = "Timeline/World/EggTakeup/";

	private const string NAME_PREFAB = "pre_egg_takeup_timelineAsset.prefab";

	private static EggTakeupProcessor m_curProcessor = null;

	private EPlayState m_state;

	private GameObject m_prefabGo;

	private EggTakeupData m_eggTakeupData;

	private Vector3 m_eggTakeupHeroPos;

	private EntityHandle m_eggEntityHandle;

	private EntityHandle m_heroEntityHandle;

	private TargetFollower m_eggFollower;

	private Tweener m_tweener1;

	private Tweener m_tweener2;

	private bool m_isHoldEgg;

	private bool m_isAborting;

	private int m_eggEntityId;

	private List<Collider> m_eggColliders = new List<Collider>();

	private bool m_IsEggColliderDisabled;

	private int m_ReconnectingWorldMapId;

	private static List<EForbidModuleType> forbidModules = new List<EForbidModuleType>
	{
		EForbidModuleType.SpecialInteract,
		EForbidModuleType.OpenUI,
		EForbidModuleType.SwitchHero,
		EForbidModuleType.Bag,
		EForbidModuleType.Formation,
		EForbidModuleType.OpenHeroPage,
		EForbidModuleType.Mount,
		EForbidModuleType.MountFly,
		EForbidModuleType.Home,
		EForbidModuleType.MapTransfer,
		EForbidModuleType.Photo,
		EForbidModuleType.Pet,
		EForbidModuleType.PetCatch,
		EForbidModuleType.MoneyShop,
		EForbidModuleType.KiboDuel,
		EForbidModuleType.Dungeon,
		EForbidModuleType.ChangeTaskTrack,
		EForbidModuleType.PlayerToOutStuck,
		EForbidModuleType.CustomizeCharacterImage,
		EForbidModuleType.PetSkill
	};

	public uint objIndex { get; set; }

	public int version { get; set; }

	public static bool IsRunning => m_curProcessor != null;

	public static void Start(EntityHandle eggEntity)
	{
		if (m_curProcessor == null && FunctionJumpManager.Instance.Open(20002))
		{
			m_curProcessor = ClassManager.Get<EggTakeupProcessor>();
			m_curProcessor.OnStart(eggEntity);
		}
	}

	public static void Destroy()
	{
		if (m_curProcessor != null)
		{
			m_curProcessor.Release("Destroy");
		}
	}

	public static void Destroy(int eggEntityId, string reason)
	{
		if (m_curProcessor != null && eggEntityId != 0 && m_curProcessor.m_eggEntityId == eggEntityId)
		{
			if (m_curProcessor.m_state == EPlayState.EggTakeup || m_curProcessor.m_state == EPlayState.End)
			{
				m_curProcessor.Release(reason);
			}
			else
			{
				m_curProcessor.Abort(reason);
			}
		}
	}

	private void OnStart(EntityHandle eggEntity)
	{
		m_isAborting = false;
		m_eggEntityHandle = eggEntity;
		m_eggEntityId = (eggEntity?.entity?.data?.entityId).GetValueOrDefault();
		m_heroEntityHandle = EntityManager.ControllingHeroEntity;
		Forbid(EForbidReasonType.EggTakeUp);
		m_ReconnectingWorldMapId = 0;
		RegisterGameConnectEvent(isRegister: false);
		RegisterGameConnectEvent(isRegister: true);
		ChangeState(EPlayState.Start);
		TransmitGraphParams();
	}

	public static void Forbid(EForbidReasonType forbidReasonType)
	{
		FunctionJumpManager.Instance.Open(20002);
		CheckAndRegisterForbidReason(forbidReasonType);
		foreach (EForbidModuleType forbidModule in forbidModules)
		{
			if (forbidModule > EForbidModuleType.None && forbidModule < EForbidModuleType.MaxValue)
			{
				AzurWorld.FunctionModuleForbidMgr.Forbid(forbidModule, forbidReasonType);
			}
		}
	}

	public static void EndForbid(EForbidReasonType forbidReasonType)
	{
		FunctionJumpManager.Instance.Close(20002);
		foreach (EForbidModuleType forbidModule in forbidModules)
		{
			if (forbidModule > EForbidModuleType.None && forbidModule < EForbidModuleType.MaxValue)
			{
				AzurWorld.FunctionModuleForbidMgr.EndForbid(forbidModule, forbidReasonType);
			}
		}
	}

	private static void CheckAndRegisterForbidReason(EForbidReasonType forbidReasonType)
	{
		if (!AzurWorld.FunctionModuleForbidMgr.TryGetForbidReason(isCustomReason: false, forbidReasonType, null, out var reason))
		{
			ForbidReasonBuilder reasonBuilder = AzurWorld.FunctionModuleForbidMgr.reasonBuilder;
			reasonBuilder.StartBuild(isCustomReason: false, forbidReasonType, null);
			FunctionModuleForbidHelper.AddDefaultFlyMsgForbidActionsToBuildingReason();
			HideShowPetForbidAction action = ClassManager.Get<HideShowPetForbidAction>();
			reasonBuilder.AddForbidAction(EForbidModuleType.Pet, action);
			if (forbidModules.Contains(EForbidModuleType.MountFly))
			{
				HideShowMountFlyBtnAction action2 = ClassManager.Get<HideShowMountFlyBtnAction>();
				reasonBuilder.AddForbidAction(EForbidModuleType.MountFly, action2);
			}
			if (forbidModules.Contains(EForbidModuleType.Mount))
			{
				LeaveMountAction action3 = ClassManager.Get<LeaveMountAction>();
				reasonBuilder.AddForbidAction(EForbidModuleType.Mount, action3);
			}
			reason = reasonBuilder.FinishBuild();
			if (!AzurWorld.FunctionModuleForbidMgr.TryRegisterForbidReason(reason))
			{
				ClassManager.Free(reason);
			}
		}
	}

	private void ChangeState(EPlayState state)
	{
		if (m_state != state)
		{
			m_state = state;
			switch (m_state)
			{
			case EPlayState.Start:
				LoadPrefabAndCreate();
				break;
			case EPlayState.LoadAssetsEnd:
				MoveToEgg();
				break;
			case EPlayState.MoveToEggEnd:
				Play3CEggTakeUpStart();
				break;
			case EPlayState.EggTakeup:
				OnEggTakeup();
				break;
			case EPlayState.End:
				OnEnd();
				break;
			}
		}
	}

	private void LoadPrefabAndCreate()
	{
		string timelineFolderName = GetTimelineFolderName();
		string address = StringTool.Concat("Timeline/World/EggTakeup/", timelineFolderName, "/", "pre_egg_takeup_timelineAsset.prefab");
		m_prefabGo = PrefabManager.Instance.Instantiate(address, EAssetOperationModule.None);
		ChangeState(EPlayState.LoadAssetsEnd);
	}

	private void MoveToEgg()
	{
		using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
		m_heroEntityHandle.entity.Transmit(ETransmitType.SkillStop, args);
		m_eggTakeupHeroPos = Vector3.zero;
		TimelineHeroState component = m_prefabGo.GetComponent<TimelineHeroState>();
		if (component.mainBindingName != null)
		{
			int length = component.mainBindingName.LastIndexOf("/");
			string n = component.mainBindingName.Substring(0, length);
			Transform transform = m_prefabGo.transform.Find(n);
			if (transform != null)
			{
				m_eggTakeupHeroPos = transform.position;
			}
		}
		m_eggTakeupData = m_prefabGo.GetComponent<EggTakeupData>();
		Transform heroTrans = m_heroEntityHandle.entity.transform.GetRawTransform();
		m_eggEntityHandle.entity.transform.GetRawTransform();
		AliveEntity entity = m_eggEntityHandle.GetEntity<AliveEntity>();
		if (!m_IsEggColliderDisabled)
		{
			m_IsEggColliderDisabled = true;
			entity?.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.EggTakeup);
		}
		Vector3 position = m_heroEntityHandle.entity.transform.position;
		Vector3 position2 = m_eggEntityHandle.entity.transform.position;
		Vector3 vector = position - position2;
		Vector3 lhs = vector.toXZ();
		float num = Vector3.Angle(vector, Vector3.up);
		float num2 = Mathf.Clamp(90f - num, -30f, 30f);
		float num3 = Mathf.Abs(num2);
		float liftStartBindDistance = ((AliveEntity)m_heroEntityHandle.entity).data.characterControlProperty.bakeAnimationConfig.GetLiftStartBindDistance(num2);
		Vector3 vector2 = position2 + Quaternion.AngleAxis(num2, Vector3.Cross(lhs, Vector3.up).normalized) * (liftStartBindDistance / Mathf.Cos(MathF.PI / 180f * num3) * lhs.normalized);
		float num4 = (vector2 - heroTrans.position).magnitude / 2f;
		Vector3 forward = position2 - vector2;
		forward.y = 0f;
		forward.Normalize();
		Quaternion heroRotation = Quaternion.LookRotation(forward);
		m_tweener1 = heroTrans.DOMove(vector2, num4).SetEase(Ease.OutSine).OnStart(() =>
		{
			m_heroEntityHandle.entity.state.SetTrigger(m_heroEntityHandle.entity.state.globalData.HoldEgg);
			m_isHoldEgg = true;
		})
			.OnComplete(() =>
			{
				m_tweener1 = null;
				if (m_tweener2 != null)
				{
					m_tweener2.Kill();
					m_tweener2 = null;
					heroTrans.rotation = heroRotation;
				}
				ChangeState(EPlayState.MoveToEggEnd);
			});
		m_tweener2 = heroTrans.DORotateQuaternion(heroRotation, Mathf.Max(0f, num4 - 0.2f)).SetEase(Ease.OutSine).OnComplete(() =>
		{
			m_tweener2 = null;
		});
	}

	private void TransmitGraphParams()
	{
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		overrideParamsData.boolOverrideParamDict.Add("Interact", value: true);
		m_eggEntityHandle.entity.Transmit(ETransmitType.OverrideFSMParams, overrideParamsData);
		ClassManager.Free(overrideParamsData);
	}

	private void Play3CEggTakeUpStart()
	{
		using EggTakeUpStateArgs eggTakeUpStateArgs = ClassManager.Get<EggTakeUpStateArgs>();
		AliveEntity aliveEntity = (AliveEntity)m_heroEntityHandle.entity;
		AliveEntity aliveEntity2 = (AliveEntity)m_eggEntityHandle.entity;
		eggTakeUpStateArgs.eggEntityId = aliveEntity2.data.entityId;
		aliveEntity.state.globalData.SetEggTakeUpStateArgs(eggTakeUpStateArgs);
		aliveEntity.handler.eggTakeUpHandler.Add(Play3CEggTakeUp);
		aliveEntity.handler.eggTakeUpEndHandler.Add(Play3CEggTakeUpEnd);
		aliveEntity.handler.eggDestroyHandler.Add(Play3CEggDestroy);
		aliveEntity.state.SetTrigger(aliveEntity.state.globalData.EggTakeUpStart);
	}

	private void Play3CEggTakeUp()
	{
		((AliveEntity)m_heroEntityHandle.entity).handler.eggTakeUpHandler.Remove(Play3CEggTakeUp);
		ChangeState(EPlayState.EggTakeup);
	}

	private void Play3CEggTakeUpEnd()
	{
		((AliveEntity)m_heroEntityHandle.entity).handler.eggTakeUpEndHandler.Remove(Play3CEggTakeUpEnd);
		ChangeState(EPlayState.End);
	}

	private void Play3CEggDestroy()
	{
		((AliveEntity)m_heroEntityHandle.entity).handler.eggDestroyHandler.Remove(Play3CEggDestroy);
		if (m_eggEntityHandle != null && m_eggEntityHandle.IsValid())
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: false, m_eggEntityHandle.entity.data.entityId, EEntityHideSource.EggTakeup);
		}
	}

	private string GetTimelineFolderName()
	{
		string text = string.Empty;
		string empty = string.Empty;
		string[] array = ((AliveEntity)m_heroEntityHandle.entity).rootMotionController.gameObject.name.Split('_');
		if (array.Length >= 3)
		{
			text = array[2].ToLower();
		}
		switch (text)
		{
		case "01":
		case "pami":
			return "01";
		case "02":
		case "child":
			return "02";
		case "03":
		case "loli":
			return "03";
		case "04":
		case "girl":
			return "04";
		case "05":
		case "lady":
			return "05";
		case "06":
		case "biggirl":
			return "06";
		case "07":
		case "bigjk":
			return "07";
		case "11":
		case "shouta":
			return "11";
		case "12":
		case "boy":
			return "12";
		case "13":
		case "man":
			return "13";
		case "14":
		case "muscleman":
			return "14";
		case "15":
		case "bigboy":
			return "15";
		case "81":
		case "kibo":
			return "81";
		case "91":
		case "egg":
			return "91";
		default:
			return "06";
		}
	}

	private void OnEggTakeup()
	{
		bool flag = false;
		WorldEntity worldEntity = m_eggEntityHandle.entity as WorldEntity;
		if (!flag)
		{
			flag = AzurWorld.TaskMgr.CheckIsTaskSpecialNpc(worldEntity.data.entityId);
		}
		if (!flag)
		{
			flag = PlayableUnitHelper.GetEntityPlayableObject(worldEntity, out var playableObject);
			if (flag)
			{
				playableObject.SetObjectComplete();
			}
		}
		if (!flag)
		{
			flag = AzurWorld.RandomEvtMgr.TryGetReward((WorldEntity)m_eggEntityHandle.entity);
		}
		if (!flag)
		{
			flag = AzurWorld.EEPMgr.CheckEntityAndNotify(worldEntity.data.entityId);
		}
		if (!flag)
		{
			TryMarkKiboEggPointDiscovered(worldEntity);
			AzurWorld.service.map.TryInteractObject(worldEntity.worldData.worldMapId, worldEntity.data.entityId);
			if (NetManager.IsReconnecting)
			{
				m_ReconnectingWorldMapId = worldEntity.worldData.worldMapId;
				if (m_eggFollower != null)
				{
					UnityEngine.Object.Destroy(m_eggFollower);
					m_eggFollower = null;
				}
			}
		}
		CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
		cSClientBehaviourRecord.key = 13008u;
		Vector3 position = worldEntity.transform.position;
		int num = AzurWorld.areaManager.QueryAreaId(position.x, position.y, position.z);
		if (num < 0)
		{
			num = 0;
		}
		cSClientBehaviourRecord.args = new uint[3]
		{
			(uint)AzurWorld.Instance.CurWorldId,
			(uint)num,
			1u
		};
		NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord, null, isMask: false);
	}

	private void TryMarkKiboEggPointDiscovered(WorldEntity eggEntity)
	{
		int worldMapId = eggEntity.worldData.worldMapId;
		if (!TDWorldmapTable.IsDynamicObject(worldMapId))
		{
			return;
		}
		WorldMapObjCfgData dynamicData = AzurWorld.service.map.GetDynamicData(worldMapId);
		if (dynamicData.spawnerId == 0)
		{
			return;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(dynamicData.spawnerId);
		if (data == null || data.objectType != 31)
		{
			return;
		}
		int dynamicRefreshPosId = dynamicData.dynamicRefreshPosId;
		if (dynamicRefreshPosId > 0)
		{
			int curWorldId = AzurWorld.Instance.CurWorldId;
			if (!WorldAdapter.CheckObjDiscovered(curWorldId, dynamicRefreshPosId))
			{
				CSRepeatedUint32 cSRepeatedUint = ProtoFactory.Get<CSRepeatedUint32>();
				cSRepeatedUint.u32s = new uint[1] { (uint)dynamicRefreshPosId };
				NetManager.SendMessage(CSProtoIDType.CSProtoWorldObjDiscovery, cSRepeatedUint, null, isMask: false);
				StoreManager.GetStore<MapStore>().SetObjDiscovered((uint)curWorldId, (uint)dynamicRefreshPosId);
				EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshByTypeNodes);
			}
		}
	}

	private void RegisterGameConnectEvent(bool isRegister)
	{
		if (isRegister)
		{
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnGameReconnected);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		}
		else
		{
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnGameReconnected);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		}
	}

	private void OnGameReconnected(EGameConnectStatus status, VarList args)
	{
		switch (status)
		{
		case EGameConnectStatus.SimpleReconnected:
			m_ReconnectingWorldMapId = 0;
			break;
		case EGameConnectStatus.FullReconnected:
			if (m_ReconnectingWorldMapId != 0 && !AzurWorld.service.map.IsObjectComplete(m_ReconnectingWorldMapId))
			{
				AzurWorld.service.map.MarkObjectActiveState(m_ReconnectingWorldMapId, isActive: false, immediately: true);
				AzurWorld.service.map.MarkObjectActiveState(m_ReconnectingWorldMapId, isActive: true, immediately: true);
			}
			Abort("FullReconnected");
			break;
		}
	}

	private void OnEnd()
	{
		_ = m_state;
		_ = 5;
		if (m_isHoldEgg)
		{
			m_isHoldEgg = false;
		}
		Release("StateCompleted");
	}

	private void Release(string reason)
	{
		RegisterGameConnectEvent(isRegister: false);
		ClassManager.Free(this);
	}

	private void Abort(string reason)
	{
		if (!m_isAborting)
		{
			m_isAborting = true;
			RegisterGameConnectEvent(isRegister: false);
			RemoveHeroCallbacks();
			TryExitHeroEggTakeupState(reason);
			ClassManager.Free(this);
		}
	}

	private void RemoveHeroCallbacks()
	{
		AliveEntity aliveEntity = m_heroEntityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			aliveEntity.handler.eggTakeUpHandler.Remove(Play3CEggTakeUp);
			aliveEntity.handler.eggTakeUpEndHandler.Remove(Play3CEggTakeUpEnd);
			aliveEntity.handler.eggDestroyHandler.Remove(Play3CEggDestroy);
		}
	}

	private void TryExitHeroEggTakeupState(string reason)
	{
		AliveEntity aliveEntity = m_heroEntityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity?.state == null)
		{
			EndForbid(EForbidReasonType.EggTakeUpState);
			return;
		}
		EFsmStateType currentFsmStateType = aliveEntity.state.currentFsmStateType;
		if (currentFsmStateType == EFsmStateType.HoldEgg || currentFsmStateType == EFsmStateType.EggTakeUpStart || currentFsmStateType == EFsmStateType.EggTakeUpEnd)
		{
			aliveEntity.state.ForceChangeState(EFsmStateType.Idle);
			if (aliveEntity.state.currentFsmStateType != EFsmStateType.Idle)
			{
				RestoreHeroControl(aliveEntity);
				EndForbid(EForbidReasonType.EggTakeUpState);
			}
		}
	}

	private void RestoreHeroControl(AliveEntity entity)
	{
		if (entity.state.GetCurrentState() is EggTakeUpStartState eggTakeUpStartState)
		{
			eggTakeUpStartState.UnLockInput();
			return;
		}
		if (entity.state.GetCurrentState() is EggTakeUpEndState eggTakeUpEndState)
		{
			eggTakeUpEndState.UnLockInput();
			return;
		}
		entity.data.controlProperty.SetCanMove(canMove: true);
		entity.data.controlProperty.SetCanRotate(canRotate: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, canUse: true);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.UltraSkill, canUse: true);
		InputManager.ForbidPreInput(forbid: true);
	}

	private void Clear()
	{
		m_heroEntityHandle?.GetEntity<AliveEntity>();
		_ = m_eggEntityId;
		RegisterGameConnectEvent(isRegister: false);
		RemoveHeroCallbacks();
		EndForbid(EForbidReasonType.EggTakeUp);
		EndForbid(EForbidReasonType.EggTakeUpState);
		if (m_prefabGo != null)
		{
			UnityEngine.Object.Destroy(m_prefabGo);
			m_prefabGo = null;
		}
		if (m_eggFollower != null)
		{
			UnityEngine.Object.Destroy(m_eggFollower);
			m_eggFollower = null;
		}
		m_state = EPlayState.None;
		m_isHoldEgg = false;
		if (m_tweener1 != null)
		{
			if (!m_tweener1.IsComplete())
			{
				m_tweener1.Kill();
			}
			m_tweener1 = null;
		}
		if (m_tweener2 != null)
		{
			if (!m_tweener2.IsComplete())
			{
				m_tweener2.Kill();
			}
			m_tweener2 = null;
		}
		m_eggTakeupData = null;
		if (m_eggEntityHandle != null)
		{
			AliveEntity entity = m_eggEntityHandle.GetEntity<AliveEntity>();
			if (m_IsEggColliderDisabled)
			{
				m_IsEggColliderDisabled = false;
				entity?.SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.EggTakeup);
			}
			if (m_ReconnectingWorldMapId != 0 && m_eggEntityHandle.IsValid())
			{
				AzurWorld.visbleMgr.SetEntityVisible(show: false, m_eggEntityHandle.entity.data.entityId, EEntityHideSource.EggTakeup);
			}
			m_eggEntityHandle = null;
		}
		m_IsEggColliderDisabled = false;
		m_heroEntityHandle = null;
		m_eggEntityId = 0;
		m_ReconnectingWorldMapId = 0;
		m_isAborting = false;
		m_curProcessor = null;
	}

	void IClass.OnReset()
	{
		Clear();
	}
}
