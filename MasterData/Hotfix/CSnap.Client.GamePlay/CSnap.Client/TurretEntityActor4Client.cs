using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using UnityEngine.Rendering;
using cfg.common;

namespace CSnap.Client;

public class TurretEntityActor4Client : TPSBasePawnEntityActor, IPassiveSkillVisualEffectHandler, IShaderEffectHolder, IViewExtend
{
	private FShaderEffectHandle m_TurretShaderEffectHandle;

	private FShaderEffectHandle m_TurretEffectHandle;

	private VFXBindingChaineEffect HitTargetLaserVfx;

	private Dictionary<int, FShaderEffectHandle> passiveSkillShaderEffectsDict;

	private List<FMaterialLerpSetData> shaderPendingData;

	private List<FShaderEffectHandle> removalData;

	private Dictionary<FShaderEffectHandle, LerpEffectCtrl> currentShaderEffectDic;

	private bool m_ShaderEffectEnabled;

	private uint m_EffectHandleCounter;

	private IShaderEffectHolder _shaderEffectHolderImplementation;

	private CombatActorTurret CombatActor => OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor as CombatActorTurret;

	public override Entity AttackAbleEntity => OwnerEntity;

	public Action<IShaderEffectHolder> RemoveHolderShaderEffectDelegate { get; set; }

	protected override void OnInit(World world, Entity ownerEntity)
	{
		base.OnInit(world, ownerEntity);
		uint entityID = ownerEntity?.ID ?? 0;
		FindLogicSocket<TurretAvatarLoaderLogicSocket>().BeginLoadMesh(entityID);
		InitShaderEffectHolder();
		ComponentEventHandler.RegisterComponentAddEvent(ComponentIndex<Game, HateTargetComponent>.value, OnAddHateTargetComponentData);
		ComponentEventHandler.RegisterComponentModifyEvent(ComponentIndex<Game, HateTargetComponent>.value, OnModifyHateTargetComponentData);
		(world?.GetService<IMessageSystem>("MessageService"))?.DoBroadCast(7100u, ownerEntity.ID);
	}

	protected override void OnShutdown()
	{
		ShutdownUnregisterBDChange();
		OnShutDown_PassiveSkillVisualEffectHandler();
		ShutdownShaderEffectHolder();
		ComponentEventHandlerForShutDown.UnRegisterComponentAddEvent(ComponentIndex<Game, HateTargetComponent>.value, OnAddHateTargetComponentData);
		ComponentEventHandlerForShutDown.UnRegisterComponentModifyEvent(ComponentIndex<Game, HateTargetComponent>.value, OnModifyHateTargetComponentData);
		if (LevelUtils.ChecKWorldValid(World))
		{
			World.GetService<IMessageSystem>("MessageService")?.DoBroadCast(7101u, OwnerEntity.ID);
		}
		base.OnShutdown();
	}

	protected void OnAddHateTargetComponentData(Entity entity, BaseComponent data)
	{
		if (data is HateTargetComponent { HateTargetID: >0u } hateTargetComponent)
		{
			PlayHitTargetVfx(hateTargetComponent.HateTargetID);
		}
	}

	protected void OnModifyHateTargetComponentData(Entity entity, BaseComponent data)
	{
		if (data is HateTargetComponent hateTargetComponent)
		{
			PlayHitTargetVfx(hateTargetComponent.HateTargetID);
		}
	}

	public void InitRegisterBDChange()
	{
		StatusEffectComponent component = OwnerEntity.GetComponent<StatusEffectComponent, Game>();
		if (component != null)
		{
			component.RegisterOnStatusChangeEvent(OnStatusChange);
			SetTurretInvincibleEffect();
		}
	}

	public void ShutdownUnregisterBDChange()
	{
		OwnerEntity.GetComponent<StatusEffectComponent, Game>()?.UnRegisterOnStatusChangeEvent(OnStatusChange);
		m_TurretShaderEffectHandle = default;
		m_TurretEffectHandle = default;
	}

	private void OnStatusChange(StatusEffectChangeInfo info)
	{
		if (info.ChangeType == EStatusEffectChangeType.Add)
		{
			if (info.StatusType == EStatusEffectType.TurretInvincible)
			{
				SetTurretInvincibleEffect();
			}
		}
		else if (info.ChangeType != EStatusEffectChangeType.Refresh && info.ChangeType == EStatusEffectChangeType.Remove && info.StatusType == EStatusEffectType.TurretInvincible)
		{
			AddRemovalShaderEffect(m_TurretShaderEffectHandle);
		}
	}

	private void SetTurretInvincibleEffect()
	{
		m_TurretShaderEffectHandle = OuterSetShaderEffect(new FOuterSetShaderEffectData
		{
			AutoRelease = false,
			Delay = 0f,
			Duration = float.MaxValue,
			EffectType = EffectType.Elite
		});
	}

	public Transform GetTransformSocket(string socketName)
	{
		return null;
	}

	public override void OnTakenDamageActor(ApplyDamageInfo damageInfo)
	{
	}

	public override void OnTakenDamageActor_Client(ApplyDamageInfo damageInfo)
	{
		FindLogicSocket<HudLogicSocket>()?.ShowAllHud();
		FindLogicSocket<DamageDisplaySocket>()?.DisplayDamage(damageInfo, transform.position);
		OnTakenDamage?.Invoke(damageInfo);
		(World?.GetService<IMessageSystem>("MessageService"))?.DoBroadCast(7102u, OwnerEntity.ID);
	}

	public override void OnTakenPointDamageActor(ApplyPointDamageInfo pointDamageInfo)
	{
	}

	public override void OnTakenRadialDamageActor(ApplyRadialDamageInfo radialDamageInfo)
	{
	}

	public override void OnKilled(BattleKillNotifyKeyMsg msg)
	{
		FindLogicSocket<HudLogicSocket>()?.HideAllHud();
		Entity entity = World.GetEntity(World.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId);
		if (entity != null)
		{
			if (TeamUtils.IsTeamMate(AttackAbleEntity, entity))
			{
				MonoSingleton<UIViewManager>.Instance.ShowBroadCast(1801);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.ShowBroadCast(1800);
			}
		}
		OuterSetShaderEffect(new FOuterSetShaderEffectData
		{
			AutoRelease = true,
			Delay = 0.5f,
			Duration = Mathf.Max(3.5f, 0f),
			EffectType = EffectType.Dissolve
		});
		(World?.GetService<IMessageSystem>("MessageService"))?.DoBroadCast(7101u, OwnerEntity.ID);
	}

	public override long AttachEffectTo(VFXBaseSpawnParam attachVFXInfo)
	{
		return -1L;
	}

	protected virtual void OnArmorChange(float oldValue, float newValue)
	{
		if (oldValue > 0f && newValue <= 0f)
		{
			OnArmorDestroyCall(newValue);
		}
	}

	protected virtual void OnArmorDestroyCall(float oldValue)
	{
		VFXBaseSpawnParam vFXBaseSpawnParam = CreateVFXSpawnParam();
		SetVFXParentAndPosition(vFXBaseSpawnParam);
		vFXBaseSpawnParam.DebugInfo = new VFXBaseSpawnDebugInfo
		{
			Source = EVFXSpawnSource.Turret
		};
		VFXUtils.SpawnVFX(World, vFXBaseSpawnParam);
	}

	private VFXBaseSpawnParam CreateVFXSpawnParam()
	{
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 3u;
		oneObject.Scale = new float3(1f, 1f, 1f);
		oneObject.Position = GetPosition();
		oneObject.Rotation = GetRotation();
		oneObject.ReceiverEntityId = OwnerEntity.ID;
		oneObject.SpawnerEntityId = OwnerEntity.ID;
		return oneObject;
	}

	private void SetVFXParentAndPosition(VFXBaseSpawnParam vfxSpawnParam)
	{
	}

	public void PlayHitTargetVfx(uint entityId)
	{
	}

	public override bool SingleLineCheckDetails(World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo)
	{
		ValidateStartTrace(startTrace, detailEntityID);
		SocketAvatarColliderLogicSocket socketAvatarColliderLogicSocket = FindLogicSocket<SocketAvatarColliderLogicSocket>();
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		if (!ValidateComponents(service, socketAvatarColliderLogicSocket, detailEntityID))
		{
			return false;
		}
		List<Collider> fireColliderList = socketAvatarColliderLogicSocket.GetFireColliderList();
		if (fireColliderList.Count == 0)
		{
			return false;
		}
		return (service as UnityPhysicsService).SingleLineCheckDetailNoPhysics(fireColliderList, socketAvatarColliderLogicSocket.GetFireColliderResolvers(), world, detailEntityID, startTrace, direction, distance, traceFlag, ref impactInfo);
	}

	public override bool MultiLineCheckDetails(World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList)
	{
		ValidateStartTrace(startTrace, detailEntityID);
		SocketAvatarColliderLogicSocket socketAvatarColliderLogicSocket = FindLogicSocket<SocketAvatarColliderLogicSocket>();
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		if (!ValidateComponents(service, socketAvatarColliderLogicSocket, detailEntityID))
		{
			return false;
		}
		List<Collider> fireColliderList = socketAvatarColliderLogicSocket.GetFireColliderList();
		if (fireColliderList.Count == 0)
		{
			return false;
		}
		return (service as UnityPhysicsService).MultiLineCheckDetailNoPhysics(fireColliderList, socketAvatarColliderLogicSocket.GetFireColliderResolvers(), world, detailEntityID, startTrace, direction, distance, traceFlag, ref impactList);
	}

	private void ValidateStartTrace(float3 startTrace, uint detailEntityID)
	{
	}

	private bool ValidateComponents(IPhysicsService physicsService, SocketAvatarColliderLogicSocket colliderDetailSocketTS, uint detailEntityID)
	{
		if (physicsService == null || colliderDetailSocketTS == null || colliderDetailSocketTS.GetFireColliderList() == null)
		{
			return false;
		}
		return true;
	}

	public void InitRegisterOnPassiveChange()
	{
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		service.AddListenerCB<PassiveSkillAddMsgArgs>(9013u, OwnerEntity.ID, OnPassiveSkillAdd_VisualEffect);
		service.AddListenerCB<PassiveSkillRemoveMsgArgs>(9008u, OwnerEntity.ID, OnPassiveSkillRemove_VisualEffect);
	}

	public void OnPassiveSkillAdd_VisualEffect(PassiveSkillAddMsgArgs msgArgs)
	{
		if (!msgArgs.IsNew)
		{
			return;
		}
		PassiveSkillBase passiveSkillBase = msgArgs.PassiveSkillBase;
		PassiveSkill cfg = passiveSkillBase.GetCfg();
		if (cfg.SkillShaderEffect != 0)
		{
			if (passiveSkillShaderEffectsDict == null)
			{
				passiveSkillShaderEffectsDict = UnityEngine.Rendering.DictionaryPool<int, FShaderEffectHandle>.Get();
			}
			if (!passiveSkillShaderEffectsDict.ContainsKey(passiveSkillBase.SkillID))
			{
				FShaderEffectHandle value = OuterSetShaderEffect(new FOuterSetShaderEffectData
				{
					AutoRelease = false,
					Delay = 0f,
					Duration = float.MaxValue,
					EffectType = ShaderEffectUtils.GetEffectTypeBySkillPassiveShaderEffect((EPassiveSkillShaderEffectType)cfg.SkillShaderEffect),
					CreateImmediately = true
				});
				passiveSkillShaderEffectsDict.Add(passiveSkillBase.SkillID, value);
			}
		}
	}

	public void OnPassiveSkillRemove_VisualEffect(PassiveSkillRemoveMsgArgs msgArgs)
	{
		PassiveSkillBase passiveSkillBase = msgArgs.PassiveSkillBase;
		if (passiveSkillShaderEffectsDict != null && passiveSkillShaderEffectsDict.TryGetValue(passiveSkillBase.SkillID, out var value))
		{
			AddRemovalShaderEffect(value);
			passiveSkillShaderEffectsDict.Remove(passiveSkillBase.SkillID);
		}
	}

	private void OnShutDown_PassiveSkillVisualEffectHandler()
	{
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		service.RemoveListenerCB<PassiveSkillAddMsgArgs>(9013u, OwnerEntity.ID, OnPassiveSkillAdd_VisualEffect);
		service.RemoveListenerCB<PassiveSkillRemoveMsgArgs>(9008u, OwnerEntity.ID, OnPassiveSkillRemove_VisualEffect);
		if (passiveSkillShaderEffectsDict == null)
		{
			return;
		}
		foreach (var (_, handle) in passiveSkillShaderEffectsDict)
		{
			AddRemovalShaderEffect(handle);
		}
		passiveSkillShaderEffectsDict.Clear();
		UnityEngine.Rendering.DictionaryPool<int, FShaderEffectHandle>.Release(passiveSkillShaderEffectsDict);
		passiveSkillShaderEffectsDict = null;
	}

	public void InitShaderEffectHolder()
	{
		if (shaderPendingData == null)
		{
			shaderPendingData = CollectionPool<List<FMaterialLerpSetData>, FMaterialLerpSetData>.Get();
		}
		if (removalData == null)
		{
			removalData = CollectionPool<List<FShaderEffectHandle>, FShaderEffectHandle>.Get();
		}
		if (currentShaderEffectDic == null)
		{
			CollectionPool<Dictionary<FShaderEffectHandle, LerpEffectCtrl>, KeyValuePair<FShaderEffectHandle, LerpEffectCtrl>>.Get(out currentShaderEffectDic);
		}
		World.GetService<IShaderEffectService>("ClientShaderEffectService").RegisterShaderEffectHandler(this);
		m_ShaderEffectEnabled = true;
	}

	public void PendingShaderEffect(FMaterialLerpSetData setData)
	{
		if (setData.createImmediately)
		{
			World.GetService<IShaderEffectService>("ClientShaderEffectService").OnProcessShaderEffectImmediately(this, setData);
		}
		else
		{
			shaderPendingData.Add(setData);
		}
	}

	public List<FMaterialLerpSetData> GetPendingData()
	{
		return shaderPendingData;
	}

	public void ClearPendingData()
	{
		shaderPendingData.Clear();
	}

	public List<FShaderEffectHandle> GetRemovalData()
	{
		return removalData;
	}

	public Dictionary<FShaderEffectHandle, LerpEffectCtrl> GetCurrentShaderEffectDic()
	{
		return currentShaderEffectDic;
	}

	public bool ShaderEffectEnabled()
	{
		return m_ShaderEffectEnabled;
	}

	public FShaderEffectHandle OuterSetShaderEffect(FOuterSetShaderEffectData outerSetData, Material[] AllMaterialArray = null)
	{
		if (AllMaterialArray == null)
		{
			TurretAvatarLoaderLogicSocket turretAvatarLoaderLogicSocket = FindLogicSocket<TurretAvatarLoaderLogicSocket>();
			if (turretAvatarLoaderLogicSocket == null || turretAvatarLoaderLogicSocket.GetMeshLoader() == null)
			{
				return default;
			}
			AllMaterialArray = turretAvatarLoaderLogicSocket.GetMeshLoader().AllMaterialArray;
		}
		FShaderEffectHandle fShaderEffectHandle = new FShaderEffectHandle
		{
			UniCode = ++m_EffectHandleCounter
		};
		ShaderEffectUtils.SetUberShaderEffect(OwnerEntity, new FMaterialLerpSetData(fShaderEffectHandle, AllMaterialArray, outerSetData.EffectType, outerSetData.CreateImmediately, outerSetData.Delay, outerSetData.Duration, outerSetData.AutoRelease, outerSetData.AnimationCurve));
		return fShaderEffectHandle;
	}

	public void AddRemovalShaderEffect(FShaderEffectHandle handle)
	{
		removalData.Add(handle);
	}

	public uint GetOwner()
	{
		return AttackAbleEntity.ID;
	}

	public void ShutdownShaderEffectHolder()
	{
		m_ShaderEffectEnabled = false;
		World.GetService<IShaderEffectService>("ClientShaderEffectService").UnRegisterShaderEffectHandler(this);
		if (shaderPendingData != null)
		{
			shaderPendingData.Clear();
			CollectionPool<List<FMaterialLerpSetData>, FMaterialLerpSetData>.Release(shaderPendingData);
		}
		shaderPendingData = null;
		foreach (KeyValuePair<FShaderEffectHandle, LerpEffectCtrl> item in currentShaderEffectDic)
		{
			item.Value.Reset();
		}
		RemoveHolderShaderEffectDelegate = null;
		currentShaderEffectDic.Clear();
		removalData.Clear();
	}

	public GameObject GetByName(string name)
	{
		return FindLogicSocket<TurretAvatarLoaderLogicSocket>().FindTransformFromAvatarMesh(name)?.gameObject;
	}

	public GameObject GetLogicGameObject()
	{
		return transform.gameObject;
	}

	public HashSet<uint> GetEnemyEntitiesInFrustum()
	{
		return null;
	}

	public void SetEnemyEntitiesInFrustum(HashSet<uint> entities)
	{
	}

	public void AddEnemyEntitiesInFrustum(uint entityId)
	{
	}

	public bool IsMeshLoadComplete()
	{
		return FindLogicSocket<TurretAvatarLoaderLogicSocket>()?.LoadComplete ?? false;
	}
}
