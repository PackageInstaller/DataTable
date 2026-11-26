using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ControllableEntity : AliveEntity
{
	[NonSerialized]
	public new ControllableData data;

	[NonSerialized]
	public new ControllableHandler handler;

	public override string className => "ControllableEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as ControllableData;
		if (handler != null)
		{
			this.handler = handler as ControllableHandler;
		}
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		data.animator.SetBool(AnimParamHash.InBattle, value: true);
		state.SetBool(state.globalData.InBattle, v: true);
		InitMoveType();
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(data.unitConfig.GetModelPath(data.SpecialParam).GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		useUnityRootMotion = false;
		await base.InitCom(_token);
		SetFlashEffectActive(isActive: true);
		BiologyAvatar assetLoadPriority = model?.Get<BiologyAvatar>();
		SetAssetLoadPriority(assetLoadPriority);
		data.SetCollisionType(data.config.collisionType);
		for (int i = 0; i < data.config.GetMoveType().Count; i++)
		{
			data.controlProperty.SetAllowMoveType((ControlProperty.EMoveType)data.config.GetMoveType().get_Item(i));
		}
		data.characterControlProperty.IKPropertyInit(_bindHandle);
		data.controlProperty.SetDefaultMoveType((ControlProperty.EMoveType)data.config.defaultMoveType);
		data.controlProperty.currentMoveType = data.controlProperty.defaultMoveType;
	}

	private void SetAssetLoadPriority(BiologyAvatar biologyData)
	{
		int priority = (int)AssetLoadPriority.GetPriority("Battle_Monster_Model");
		if (biologyData != null)
		{
			biologyData.SetAssetLoadPriority(priority);
			biologyData.isSync = ACF.HasFlag(Macro.forceSyncLoadAssetMask, 2);
		}
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveSkillSystem>(), _token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<MonsterSearchSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<FXRandomSystem>());
		await AddSystem(ClassManager.Get<AliveHitSystem>(), _token);
		await AddSystem(ClassManager.Get<ControllableControlSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveBoneShakerSystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveTriggerSystem>(), _token);
		await AddSystem(ClassManager.Get<ChangeMaterialParamSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionProbeSystem>(), _token);
		await AddSystem(ClassManager.Get<BNetSyncSystem>(), _token);
		await AddSystemInit(fsmSystem);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
		await base.InitSystem(_token);
	}

	public override void OnReset()
	{
		SetFlashEffectActive(isActive: false);
		(GetPlayer()?.GetEntity<PlayerEntity>())?.RemoveControllable(_bindHandle);
		base.OnReset();
	}

	public override void OnDead()
	{
		if (AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			AzurWorld.playerMgr.ReqEndKiBoTransform();
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnKiboTransferDead);
		}
		base.OnDead();
	}

	public override void OnSyncServerData(ESyncServerDataType syncServerDataType, BaseServerData serverData)
	{
		if (syncServerDataType == ESyncServerDataType.EntityLevel)
		{
			int level = (serverData as SyncLevelData).level;
			level = MyMath.Max(1, level);
			data.SetLevel(level);
			TDEnemyPack value = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData((data.EnemyPackId == 0) ? data.configId : data.EnemyPackId);
			int num = ((null != value) ? value.templateID : data.config.enemyType);
			int key = (3000 + num) * 1000 + level;
			TDTemplateValue baseValue = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data.unitPropertyConfig.baseAttributeId);
			TDTemplateValue extralValue = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
			Dictionary<int, AttrInfo> baseAttritube = FormulaUtility.CalculateAttribute(baseValue, extralValue);
			data.SetAllBasePropertyValue(baseAttritube);
			using RefreshHudTransmitArgs refreshHudTransmitArgs = ClassManager.Get<RefreshHudTransmitArgs>();
			refreshHudTransmitArgs.HudType = WorldHudDefine.EWorldHudType.Level;
			Transmit(ETransmitType.RefreshHUD, refreshHudTransmitArgs);
		}
	}

	public override void HandlePlayerInput()
	{
		switch (data.controlProperty.movementDirectionType)
		{
		case EMovementDirectionType.Rocker:
		case EMovementDirectionType.OperaReplay:
		{
			EntityHandle player = GetPlayer();
			if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity.entity.data.entityId != data.entityId)
			{
				state.globalData.movementInput = Vector2.zero;
			}
			else
			{
				state.globalData.movementInput = player.GetEntity<PlayerEntity>().data.playerMoveAxis;
			}
			state.globalData.movementDirection = Vector3.right * state.globalData.movementInput.x;
			state.globalData.movementDirection += Vector3.forward * state.globalData.movementInput.y;
			if (data.controlProperty.movementDirectionType == EMovementDirectionType.OperaReplay)
			{
				state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(state.globalData.recordCameraValue);
			}
			else
			{
				state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(CameraManager.mainCamera.transform);
			}
			break;
		}
		case EMovementDirectionType.NavAgent:
		{
			NavMeshAgent navmeshAgent = data.characterControlProperty.navmeshAgent;
			if (navmeshAgent != null && navmeshAgent.InPathing)
			{
				state.globalData.movementDirection = Vector3.forward;
				state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(navmeshAgent.nextPathPoint - transform.position);
			}
			else
			{
				state.globalData.movementDirection = Vector3.zero;
			}
			break;
		}
		}
		data.inputVector = state.globalData.movementDirection.ToVector2XZ();
		data.characterControlProperty.SetMovementDirection(state.globalData.movementDirection);
		data.moveProperty.SetMoveDirection(state.globalData.movementDirection);
		if (characterMovement == null)
		{
			return;
		}
		if (data.controlProperty.interruptSkill && data.controlProperty.CanForceReceiveInputType(EInputEventType.Move) && state.globalData.movementDirection.magnitude > 0f)
		{
			using SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
			skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
			skillEventTransmitArgs.inputControlType = EInputEventType.Move;
			Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
		}
		if (!data.controlProperty.canMove)
		{
			state.globalData.movementDirection = Vector3.zero;
		}
		float magnitude = data.characterControlProperty.GetMovementDirection().magnitude;
		state.globalData.speedRate = Mathf.Lerp(state.globalData.speedRate, magnitude, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * Time.deltaTime));
		data.animator.SetFloat(AnimParamHash.SpeedRate, Mathf.Abs(state.globalData.speedRate));
		if (data.characterControlProperty.GetMovementDirection() == Vector3.zero)
		{
			state.SetBool(state.globalData.Run, v: false);
			data.animator.SetBool(AnimParamHash.Running, value: false);
		}
		else
		{
			state.SetBool(state.globalData.Run, v: true);
			data.animator.SetBool(AnimParamHash.Running, value: true);
		}
		data.moveProperty.OnAnyGround = data.characterControlProperty.IsGrounded();
		state.SetBool(state.globalData.OnGround, data.characterControlProperty.IsGrounded() && data.controlProperty.CanGround);
		data.animator.SetBool(AnimParamHash.OnGround, data.characterControlProperty.IsGrounded() && data.controlProperty.CanGround);
		state.SetBool(state.globalData.CanMove, data.controlProperty.canMove);
	}

	public void SetFlashEffectActive(bool isActive)
	{
		if (data.SpecialParam > 0)
		{
			Transform transform = model.transform.FindChildRecursive("Flash");
			if ((bool)transform)
			{
				transform.gameObject.SetActive(isActive);
			}
		}
	}
}
