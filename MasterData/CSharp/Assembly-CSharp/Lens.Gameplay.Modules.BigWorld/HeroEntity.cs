using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.Service;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroEntity : AliveEntity, IAOIPosProbeInterface, IAreaUint
{
	[NonSerialized]
	public new HeroData data;

	[NonSerialized]
	public new HeroHandler handler;

	private int ablate_vfx_id;

	private List<BaseElement> m_inheritFreeList = new List<BaseElement>(4);

	public override string className => "HeroEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = (HeroData)data;
		if (handler != null)
		{
			this.handler = handler as HeroHandler;
		}
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		data.SetEntity(BindHandle);
		data.SetCorpseTime(0);
		forceFrameUpdatePriority = EFrameUpdatePriority.High;
		RegisterArea();
		data.gameplayTagContainer.AddTag("Hero");
		data.gameplayTagContainer.AddTag("Player");
		if (!data.isPhantomHero && !data.isPhotoHero && !data.isClientOnly)
		{
			ServiceProxy.Instance.Get<AttributeService>().RegisterEntityWatchers(_bindHandle);
		}
		if (data.IsAIControl)
		{
			GameFlow.flowEvent.Listen(EGameFlowEvent.OnPlayerEntityCreate, OnPlayerEntityCreate);
		}
		IsInPopperPartyCampType();
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroGradeChange, OnHeroGradeChange);
		if (!data.isPhotoHero && !data.isPhantomHero && !data.isClientOnly)
		{
			ServiceProxy.Instance.Get<BuffService>()?.ReqHeroGradeElement(data.UUID);
		}
	}

	private void IsInPopperPartyCampType()
	{
		if (AzurWorld.popperPartyMgr.IsInPopperPary() && !data.isMainControl)
		{
			data.SetCampType(ECampType.OtherPlayer);
		}
	}

	private void OnPlayerEntityCreate(EGameFlowEvent id, VarList args)
	{
		EntityHandle playerEntity = AzurWorld.playerMgr.myPlayerData.playerEntity;
		if (playerEntity != null)
		{
			data.SetPlayerId(playerEntity.entity.data.entityId);
		}
		GameFlow.flowEvent.Cancel(EGameFlowEvent.OnPlayerEntityCreate, OnPlayerEntityCreate);
	}

	private void OnHeroGradeChange(EWorldEvent id, VarList args)
	{
		if (args.GetUlong(0) != data.UUID)
		{
			return;
		}
		global::Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(data.UUID);
		if (hero != null)
		{
			if (data.skillSyncInfo.curSkillId != 0)
			{
				SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				skillStopTransmitArgs.stopNormalAttack = true;
				Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
				skillStopTransmitArgs.Free();
			}
			Transmit(ETransmitType.FreeHeroElement, null);
			data.SetStar(hero.heroGrade);
			Transmit(ETransmitType.SetHeroGrade, null);
			handler.BoardHeroGradeHandler(BindHandle);
			if (!data.isPhotoHero && !data.isPhantomHero)
			{
				ServiceProxy.Instance.Get<BuffService>()?.ReqHeroGradeElement(data.UUID);
			}
		}
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		long modelId = 0L;
		if (data.isAvatorEntity)
		{
			int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
			int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
			if (data.heroConfig.id == num)
			{
				modelId = MyPlayerHelper.GetHeroModelConstId(2);
			}
			else if (data.heroConfig.id == num2)
			{
				modelId = MyPlayerHelper.GetHeroModelConstId(1);
			}
			string modelPath = data.avatarData.GetModelPath(data.heroConfig.id);
			if (!string.IsNullOrEmpty(modelPath))
			{
				modelId = modelPath.GetHashCode();
			}
		}
		else
		{
			modelId = data.unitConfig.model[0].GetHashCode();
		}
		data.SetConfigModelId(modelId);
		model = await ModelManager.Get(modelId, null, Vector3.zero, Quaternion.identity, autoActive: true, _token, isHighPriority: true);
		if (model == null)
		{
			MJLog.LogError("模型未加载到，模型ID为：{0}", modelId, ELogModule.Entity);
		}
		data.transform.Initialize(model.gameObject);
		TransformUtility.SetLayerRecursively(model.transform, LayerMask.NameToLayer("Character"));
		useUnityRootMotion = false;
		data.isAvatarController = data.isAvatorEntity;
		model.transform.localPosition = Vector3.zero;
		model.transform.localRotation = Quaternion.identity;
		await base.InitCom(_token);
		BiologyAvatar biologyAvatar = model?.Get<BiologyAvatar>();
		int priority = (int)AssetLoadPriority.GetPriority(data.isMainControl ? "Battle_Hero_Model" : "Battle_OtherHero_Model");
		if (biologyAvatar != null)
		{
			biologyAvatar.SetAssetLoadPriority(priority);
			biologyAvatar.isSync = ACF.HasFlag(Macro.forceSyncLoadAssetMask, 2);
		}
		if (data.isPhotoHero)
		{
			biologyAvatar?.UsePreviewLodLevelByInt(0);
		}
		InitRVOController();
		handler.onCommonDamageRecordHandler.Add(OnTakenDmg);
		data.characterControlProperty.IKPropertyInit(_bindHandle);
		BiologyAvatar biologyAvatar2 = model.Get<BiologyAvatar>();
		if ((bool)biologyAvatar2)
		{
			biologyAvatar2.AddAllPartUpdateListener(UpdatePartCallback);
		}
	}

	public void UpdatePartCallback()
	{
		data.characterControlProperty.UpdateLookIK(_bindHandle);
	}

	public override void SetAnimatorInfo()
	{
		data.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		data.animator.SetOverrideTypeId(0);
		data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
		data.animator.applyRootMotion = true;
		data.animator.useLod = false;
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>());
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<HeroFluentBehaviorSystem>(), _token);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<HeroPetControlSystem>(), _token);
		await AddSkillSystem(_token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveSearchSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<FXRandomSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveHitSystem>(), _token);
		await AddSystem(ClassManager.Get<WeaponSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveGraphSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<BNetSyncSystem>(), _token);
		await AddSystem(ClassManager.Get<CharacterControlSystem>(), _token);
		await AddSystem(ClassManager.Get<HeroVoiceSystem>(), _token);
		await AddSystem(ClassManager.Get<NormalIKSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<SwimSystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<HeroHomeWorkSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveTriggerSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollectSystem>(), _token);
		await AddSystem(ClassManager.Get<AIControlSystem>(), _token);
		await AddSystem(ClassManager.Get<AvatarSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<HudSystem>(), _token);
		await AddSystem(ClassManager.Get<CapsuleAOSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<SPSystem>(), _token);
		await AddSystem(ClassManager.Get<LookAtSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<AliveBoneShakerSystem>(), _token);
		await AddSystem(ClassManager.Get<RailMoveSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionProbeSystem>());
		await AddSystem(ClassManager.Get<KiboCatchAimSystem_Hero>());
		await AddSystemInit(fsmSystem, _token);
		await AddSystem(ClassManager.Get<AirWallRepatriateSystem>(), _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
		await base.InitSystem(_token);
	}

	public Vector3 GetPos()
	{
		if (IsValid())
		{
			return data.transform.position;
		}
		return Vector3.zero;
	}

	public override void OnUpdate()
	{
		if (!data.isMainControl && data.controlProperty.background && !data.IsInSwitch)
		{
			return;
		}
		using (new ProfilerScopeName(data.configName))
		{
			using (new ProfilerScopeName("HeroEntity.OnUpdate"))
			{
				base.OnUpdate();
			}
		}
	}

	public override void OnLateUpdate()
	{
		if (!data.isMainControl && data.controlProperty.background && !data.IsInSwitch)
		{
			return;
		}
		using (new ProfilerScopeName(data.configName))
		{
			using (new ProfilerScopeName("HeroEntity.OnLateUpdate"))
			{
				base.OnLateUpdate();
			}
		}
	}

	public override void OnDying()
	{
		base.OnDying();
	}

	public override void OnDead()
	{
		base.OnDead();
	}

	public override void OnBorn()
	{
		base.OnBorn();
		if (data.isMainControl)
		{
			using (TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>())
			{
				transmitTriggerParams.UUID = data.UUID;
				SmartTriggerManager.Trigger(ETriggerType.EnterTeam, transmitTriggerParams);
			}
		}
	}

	public override bool SafeSetPosition(Vector3 pos, bool forceMovement = false, bool forceToGround = false)
	{
		bool flag = base.SafeSetPosition(pos, forceMovement, forceToGround);
		if (!flag)
		{
			MJLog.LogError("要设置的坐标{0}位置不存在可站立的地表, 向外部发送事件，传送至附近传送点", pos.ToString(), ELogModule.PlayerUnit);
			AzurWorld.playerMgr.Dispatch(EPlayerEvent.ETranferToClosestEvent, VarList.Get() < transform.position < data.entityId);
		}
		return flag;
	}

	public Vector3 GetRidePos(bool force)
	{
		if (Macro.IsBattleSimulator | force)
		{
			return transform.position;
		}
		return GetPlayer().GetEntity<PlayerEntity>().data.GetRidePos();
	}

	public void ClearInheritElement()
	{
		for (int i = 0; i < data.elementProperty.existElements.Count; i++)
		{
			BaseElement baseElement = data.elementProperty.existElements.get_Item(i);
			if (baseElement.inheritType != EElementInheritType.None)
			{
				m_inheritFreeList.Add(baseElement);
			}
		}
		foreach (BaseElement inheritFree in m_inheritFreeList)
		{
			using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
			filterElementTransmitArgs.uniqueId = inheritFree.uniqueId;
			Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
			data.elementProperty.existElements.Remove(inheritFree);
		}
		m_inheritFreeList.Clear();
	}

	public void FreshInheritElement(EntityHandle last)
	{
		AliveEntity entity = last.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		for (int i = 0; i < entity.data.elementProperty.existElements.Count; i++)
		{
			BaseElement baseElement = entity.data.elementProperty.existElements.get_Item(i);
			if (baseElement.inheritType != EElementInheritType.None && baseElement.attacker != null)
			{
				IElement element = ClassManager.Get(baseElement.GetType()) as IElement;
				baseElement.CopyTo(ref element);
				switch (baseElement.inheritType)
				{
				case EElementInheritType.Self:
					element.SetExecutor(_bindHandle, _bindHandle);
					break;
				case EElementInheritType.Source:
					element.SetExecutor(baseElement.attacker, _bindHandle, baseElement.source, baseElement.creator);
					break;
				}
				BaseElement baseElement2 = element as BaseElement;
				baseElement2.inheritType = EElementInheritType.None;
				Execute(baseElement2);
				baseElement2.inheritType = baseElement.inheritType;
				baseElement2.RefreshTotalTime(baseElement.totalTime);
				baseElement2.RefreshDuration(baseElement.duration);
			}
		}
	}

	public void AddPet(EntityHandle entityHandle)
	{
		data.SetPetEntity(entityHandle);
		PetEntity entity = entityHandle.GetEntity<PetEntity>();
		if (entity != null)
		{
			BehaviourTreeOwner behaviourTreeOwner = entity.ai;
			if ((object)behaviourTreeOwner != null && behaviourTreeOwner.elapsedTime > 0f)
			{
				entity.ai.RestartBehaviour();
			}
			entity.SetHeroEntity(_bindHandle);
			Entity entity2 = GetPlayer()?.entity;
			if (entity2 != null)
			{
				entity.data.SetPlayerId(entity2.data.entityId);
			}
			entity.Transmit(ETransmitType.PetAdd, null);
			using TriggerElementTargetUpdateArgs triggerElementTargetUpdateArgs = ClassManager.Get<TriggerElementTargetUpdateArgs>();
			triggerElementTargetUpdateArgs.heroEntityId = data.entityId;
			triggerElementTargetUpdateArgs.petEntityId = entity.data.entityId;
			EventManager.Dispatch(EEventType.TriggerElementPetAdd, triggerElementTargetUpdateArgs);
		}
	}

	public void RemovePet(EntityHandle entityHandle)
	{
		if (data.petEntity != null)
		{
			PetEntity entity = data.petEntity.GetEntity<PetEntity>();
			if (entity != null)
			{
				entity.Transmit(ETransmitType.PetRemove, null);
				entity.SetHeroEntity(null);
				using TriggerElementTargetUpdateArgs triggerElementTargetUpdateArgs = ClassManager.Get<TriggerElementTargetUpdateArgs>();
				triggerElementTargetUpdateArgs.heroEntityId = data.entityId;
				triggerElementTargetUpdateArgs.petEntityId = entity.data.entityId;
				EventManager.Dispatch(EEventType.TriggerElementPetRemove, triggerElementTargetUpdateArgs);
			}
		}
		data.SetPetEntity(null);
	}

	public override void OnReset()
	{
		BiologyAvatar biologyAvatar = model.Get<BiologyAvatar>();
		if ((bool)biologyAvatar)
		{
			biologyAvatar.RemoveAllPartUpdateListener(UpdatePartCallback);
		}
		UnRegisterArea();
		if (!data.isPhantomHero && !data.isPhotoHero && !data.isClientOnly)
		{
			ServiceProxy.Instance.Get<AttributeService>().UnregisterEntityWatchers(_bindHandle);
		}
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroGradeChange, OnHeroGradeChange);
		GetPlayer()?.GetEntity<PlayerEntity>().RemoveChild(_bindHandle);
		if (data.IsAIControl)
		{
			GameFlow.flowEvent.Cancel(EGameFlowEvent.OnPlayerEntityCreate, OnPlayerEntityCreate);
		}
		base.OnReset();
	}

	public override void ResetAttr(bool refreshSkillData)
	{
		base.ResetAttr(refreshSkillData);
		HeroPropertyInitInfo info = new HeroPropertyInitInfo
		{
			level = data.championData.championLv,
			difficulty = 0,
			campType = ECampType.Player,
			guid = data.championData.guid,
			star = data.championData.championStar,
			weaponID = ((data.championData.weaponData != null) ? data.championData.weaponData.weaponId : 0),
			attrs = null,
			championRank = data.championData.championRank,
			hp = data.championData.hp,
			sp = data.championData.sp,
			accessorySetSkill = new List<int>(),
			weaponSkill = new Dictionary<int, int>(),
			skillLevels = new Dictionary<int, int>(),
			skillSlots = new Dictionary<int, int>(),
			animatorConfig = data.championData.championAnimatorConfig
		};
		if (data.championData.skillLevel != null)
		{
			foreach (InjectData.SkillInfo item in data.championData.skillLevel)
			{
				if (info.skillLevels.ContainsKey(item.skillId))
				{
					info.skillLevels.set_Item(item.skillId, item.level);
					info.skillSlots.set_Item(item.skillId, item.skillSlot);
				}
				else
				{
					info.skillLevels.Add(item.skillId, item.level);
					info.skillSlots.Add(item.skillId, item.skillSlot);
				}
			}
		}
		if (data.championData.ornamentSkills != null)
		{
			foreach (int ornamentSkill in data.championData.ornamentSkills)
			{
				info.accessorySetSkill.Add(ornamentSkill);
			}
		}
		if (data.championData.weaponData != null)
		{
			foreach (KeyValuePair<int, int> weaponSkill in data.championData.weaponData.weaponSkills)
			{
				info.weaponSkill.Add(weaponSkill.Key, weaponSkill.Value);
			}
		}
		if (data.championData.attrs != null && data.championData.attrs.Count > 0)
		{
			Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
			foreach (AttrInfo attr in data.championData.attrs)
			{
				dictionary.Add(attr.id, attr);
			}
			info.attrs = dictionary;
		}
		DataPropertyUtility.ResetHeroAttr(data, info);
		if (refreshSkillData)
		{
			Transmit(ETransmitType.RefreshSkillData, null);
		}
	}

	public override void HandlePlayerInput_RemoteControlled()
	{
		data.inputVector = new Vector2(state.globalData.movementDirection.x, state.globalData.movementDirection.z);
		Vector3 vector = transform.InverseTransformDirection(state.globalData.movementDirection);
		if (data.controlProperty.canMove)
		{
			data.animator.SetFloat(AnimParamHash.InputDir_X, vector.x);
			data.animator.SetFloat(AnimParamHash.InputDir_Y, vector.z);
			data.animator.SetFloat(AnimParamHash.InputDirectionMagnitude, data.inputVector.magnitude);
		}
		data.characterControlProperty.SetMovementDirection(state.globalData.movementDirection);
		data.moveProperty.SetMoveDirection(state.globalData.movementDirection);
		state.SetBool(state.globalData.CanMove, data.controlProperty.canMove);
		if (characterMovement == null)
		{
			return;
		}
		Vector3 movementDirection = data.characterControlProperty.GetMovementDirection();
		if (movementDirection != Vector3.zero)
		{
			state.SetBool(state.globalData.Run, v: true);
			data.animator.SetBool(AnimParamHash.Running, value: true);
		}
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = data.animator.GetCurrentAnimatorStateInfo(0);
		data.animator.SetFloat(AnimParamHash.RunTimeProperty, (float)currentAnimatorStateInfo.normalizedTime);
		float magnitude = data.characterControlProperty.GetMovementDirection().magnitude;
		state.globalData.inputDirEaseX = Mathf.Lerp(state.globalData.inputDirEaseX, vector.x, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * data.deltaTime));
		state.globalData.inputDirEaseY = Mathf.Lerp(state.globalData.inputDirEaseY, vector.z, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * data.deltaTime));
		state.globalData.speedRate = Mathf.Lerp(state.globalData.speedRate, magnitude, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * data.deltaTime));
		state.globalData.fastRunSpeedRate = Mathf.SmoothStep(state.globalData.fastRunSpeedRate, magnitude, data.characterControlProperty.runningSpeedDelta * data.deltaTime);
		if (state.currentFsmStateType == EFsmStateType.Run || state.currentFsmStateType == EFsmStateType.FastRun)
		{
			state.globalData.rotationAngle = Mathf.Lerp(state.globalData.rotationAngle, state.globalData.targetRotationAngle, data.characterControlProperty.animRotationAngleRate * data.deltaTime);
		}
		else
		{
			state.globalData.rotationAngle = Mathf.Lerp(state.globalData.rotationAngle, 0f, data.characterControlProperty.animRotationAngleRate * data.deltaTime);
		}
		if (movementDirection == Vector3.zero)
		{
			if (state.globalData.speedRate <= 0.5f)
			{
				state.SetBool(state.globalData.Run, v: false);
				data.animator.SetBool(AnimParamHash.Running, value: false);
			}
			if (state.globalData.fastRunSpeedRate <= 0.5f)
			{
				state.SetBool(state.globalData.FastRun, v: false);
				data.animator.SetBool(AnimParamHash.FastRunning, value: false);
			}
		}
		state.globalData.slopAngleEase = Mathf.Lerp(state.globalData.slopAngleEase, state.globalData.slopAngle, data.characterControlProperty.slopRotationAngle * data.deltaTime);
		data.animator.SetFloat(AnimParamHash.SlopAngle, state.globalData.slopAngleEase);
		data.animator.SetFloat(AnimParamHash.RotationRate, Mathf.Clamp(state.globalData.rotationAngle / data.characterControlProperty.animRotationLimitAngle, -1f, 1f));
		if (data.controlProperty.canMove)
		{
			data.animator.SetFloat(AnimParamHash.InputDirEase_X, state.globalData.inputDirEaseX);
			data.animator.SetFloat(AnimParamHash.InputDirEase_Y, state.globalData.inputDirEaseY);
		}
		data.animator.SetFloat(AnimParamHash.SpeedRate, Mathf.Abs(state.globalData.speedRate));
		data.animator.SetBool(AnimParamHash.OnGround, data.characterControlProperty.IsGrounded());
		data.animator.SetFloat(AnimParamHash.RunSpeedRate, data.aliveProperty.SpeedReviseRatio);
		data.animator.SetFloat(AnimParamHash.LastUpVelocity, state.globalData.lastVelocitySpeed);
	}

	public override Vector3 GetRootMotionVelocity(float deltaTime)
	{
		Vector3 rootMotionVelocity = base.GetRootMotionVelocity(deltaTime);
		if (data.controlProperty.movementDirectionType != EMovementDirectionType.NavAgent)
		{
			return rootMotionVelocity;
		}
		AIControlSystem system = GetSystem<AIControlSystem>();
		if (system == null || !system.TryGetTypedRouteMoveSpeed(out var speed))
		{
			return rootMotionVelocity;
		}
		if (speed <= 0f)
		{
			return Vector3.zero;
		}
		float num = Mathf.Sqrt(rootMotionVelocity.x * rootMotionVelocity.x + rootMotionVelocity.z * rootMotionVelocity.z);
		if (num > Mathf.Epsilon)
		{
			float num2 = speed / num;
			rootMotionVelocity.x *= num2;
			rootMotionVelocity.z *= num2;
		}
		return rootMotionVelocity;
	}

	public override void HandlePlayerInput()
	{
		if (data.controlProperty.movementDirectionType == EMovementDirectionType.RemoteControlled)
		{
			return;
		}
		state.globalData.movementDirection = Vector3.zero;
		if (data.controlProperty.movementDirectionType == EMovementDirectionType.LocalControlled)
		{
			Vector3 targetDir = state.globalData.airWallRepatriateFsmArgs.targetDir;
			state.globalData.movementDirection += Vector3.right * 0f;
			state.globalData.movementDirection += Vector3.forward * 1f;
			state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(targetDir);
		}
		else if (data.controlProperty.movementDirectionType == EMovementDirectionType.NavAgent)
		{
			NavMeshAgent navmeshAgent = data.characterControlProperty.navmeshAgent;
			INavigator navigator = data.characterControlProperty.navigator;
			AIControlSystem system = GetSystem<AIControlSystem>();
			if (system != null && system.IsTypedRouteActive)
			{
				if (system.TryGetTypedRouteTarget(out var target))
				{
					state.globalData.movementDirection = Vector3.forward.relativeTo(target - transform.position);
				}
			}
			else if (navmeshAgent != null && navmeshAgent.InPathing)
			{
				state.globalData.movementDirection += Vector3.right * 0f;
				state.globalData.movementDirection += Vector3.forward * 1f;
				state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(navmeshAgent.nextPathPoint - transform.position);
			}
			else if (navigator != null && navigator.IsRunning() && navigator.StateCheckAndChange(_bindHandle))
			{
				state.globalData.movementDirection = Vector3.forward;
				if (state.globalData.overrideInputRelativeForward)
				{
					state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(state.globalData.inputRelativeForward);
				}
				else if (navigator.GetVelocity() <= 0f)
				{
					state.globalData.movementDirection = Vector3.zero;
				}
				else
				{
					state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(navigator.GetDirection(), state.globalData.limitInputPlanar);
				}
			}
		}
		else
		{
			state.globalData.movementDirection += Vector3.right * state.globalData.movementInput.x;
			state.globalData.movementDirection += Vector3.forward * state.globalData.movementInput.y;
			if (data.controlProperty.movementDirectionType == EMovementDirectionType.OperaReplay)
			{
				state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(state.globalData.recordCameraValue);
			}
			else
			{
				state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(CameraManager.mainCamera.transform);
			}
		}
		data.inputVector = new Vector2(state.globalData.movementDirection.x, state.globalData.movementDirection.z);
		Vector3 vector = transform.InverseTransformDirection(state.globalData.movementDirection);
		if (data.controlProperty.canMove)
		{
			data.animator.SetFloat(AnimParamHash.InputDir_X, vector.x);
			data.animator.SetFloat(AnimParamHash.InputDir_Y, vector.z);
			data.animator.SetFloat(AnimParamHash.InputDirectionMagnitude, data.inputVector.magnitude);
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
		data.characterControlProperty.SetMovementDirection(state.globalData.movementDirection);
		data.moveProperty.SetMoveDirection(state.globalData.movementDirection);
		state.SetBool(state.globalData.CanMove, data.controlProperty.canMove);
		if (characterMovement == null)
		{
			return;
		}
		Vector3 movementDirection = data.characterControlProperty.GetMovementDirection();
		if (movementDirection != Vector3.zero)
		{
			state.SetBool(state.globalData.Run, v: true);
			data.animator.SetBool(AnimParamHash.Running, value: true);
		}
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = data.animator.GetCurrentAnimatorStateInfo(0);
		data.animator.SetFloat(AnimParamHash.RunTimeProperty, (float)currentAnimatorStateInfo.normalizedTime);
		float magnitude = data.characterControlProperty.GetMovementDirection().magnitude;
		state.globalData.inputDirEaseX = Mathf.Lerp(state.globalData.inputDirEaseX, vector.x, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * data.deltaTime));
		state.globalData.inputDirEaseY = Mathf.Lerp(state.globalData.inputDirEaseY, vector.z, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * data.deltaTime));
		state.globalData.speedRate = Mathf.Lerp(state.globalData.speedRate, magnitude, 1f - Mathf.Exp((0f - state.globalData.forwardAxisSharpness) * data.deltaTime));
		state.globalData.fastRunSpeedRate = Mathf.SmoothStep(state.globalData.fastRunSpeedRate, magnitude, data.characterControlProperty.runningSpeedDelta * data.deltaTime);
		if (state.currentFsmStateType == EFsmStateType.Run || state.currentFsmStateType == EFsmStateType.FastRun)
		{
			state.globalData.rotationAngle = Mathf.Lerp(state.globalData.rotationAngle, state.globalData.targetRotationAngle, data.characterControlProperty.animRotationAngleRate * data.deltaTime);
		}
		else
		{
			state.globalData.rotationAngle = Mathf.Lerp(state.globalData.rotationAngle, 0f, data.characterControlProperty.animRotationAngleRate * data.deltaTime);
		}
		if (movementDirection == Vector3.zero)
		{
			if (state.globalData.speedRate <= 0.5f)
			{
				state.SetBool(state.globalData.Run, v: false);
				data.animator.SetBool(AnimParamHash.Running, value: false);
			}
			if (state.globalData.fastRunSpeedRate <= 0.5f)
			{
				state.SetBool(state.globalData.FastRun, v: false);
				data.animator.SetBool(AnimParamHash.FastRunning, value: false);
			}
		}
		state.globalData.slopAngleEase = Mathf.Lerp(state.globalData.slopAngleEase, state.globalData.slopAngle, data.characterControlProperty.slopRotationAngle * data.deltaTime);
		data.animator.SetFloat(AnimParamHash.SlopAngle, state.globalData.slopAngleEase);
		data.animator.SetFloat(AnimParamHash.RotationRate, Mathf.Clamp(state.globalData.rotationAngle / data.characterControlProperty.animRotationLimitAngle, -1f, 1f));
		if (data.controlProperty.canMove)
		{
			data.animator.SetFloat(AnimParamHash.InputDirEase_X, state.globalData.inputDirEaseX);
			data.animator.SetFloat(AnimParamHash.InputDirEase_Y, state.globalData.inputDirEaseY);
		}
		data.animator.SetFloat(AnimParamHash.SpeedRate, Mathf.Abs(state.globalData.speedRate));
		data.moveProperty.OnAnyGround = data.characterControlProperty.IsGrounded();
		state.SetBool(state.globalData.OnGround, data.characterControlProperty.IsGrounded());
		data.animator.SetBool(AnimParamHash.OnGround, data.characterControlProperty.IsGrounded());
		if (data.characterControlProperty.IsGrounded())
		{
			state.SetBool(state.globalData.ObstacleCrossing, v: false);
		}
		data.animator.SetFloat(AnimParamHash.RunSpeedRate, data.aliveProperty.SpeedReviseRatio);
		state.SetFloat(state.globalData.LastUpVelocity, state.globalData.lastVelocitySpeed);
		data.animator.SetFloat(AnimParamHash.LastUpVelocity, state.globalData.lastVelocitySpeed);
	}

	public override void OnSyncServerData(ESyncServerDataType syncServerDataType, BaseServerData serverData)
	{
		data.OnSyncServerData(syncServerDataType, serverData);
		if (syncServerDataType == ESyncServerDataType.EntityLevel)
		{
			SyncLevelData syncLevelData = serverData as SyncLevelData;
			data.SetLevel(syncLevelData.level);
		}
	}

	public void PlaySolveEffectEx(float solveTime, float delaySolveTime, bool show)
	{
		PlaySolveEffect(solveTime, delaySolveTime, show: false, PlayDissolveStartMediaEffect, PlayDissolveEndMediaEffect);
	}

	private void PlayDissolveStartMediaEffect()
	{
		if (transform != null && !(transform.GetRawTransform() == null))
		{
			ablate_vfx_id = MediaPackUtility.MediaPackPlay("pre_rideoff_g_diss", _bindHandle, 1f);
		}
	}

	private void PlayDissolveEndMediaEffect()
	{
		if (transform != null && !(transform.GetRawTransform() == null) && ablate_vfx_id > 0)
		{
			MediaPackUtility.MediaPackExit(_bindHandle, ablate_vfx_id);
		}
	}

	private void OnTakenDmg(DamageRecord record)
	{
		if (record.type != EDamageType.Dot && (record.tags == null || !record.tags.Contains(312)))
		{
			FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity(record.attacker);
			WorldHelper.RequestEnterBattle(BattleRelationUtil.GetFightSetInfoByEntity(_bindHandle), fightSetInfoByEntity);
		}
	}

	public bool IsStayType(EHeroPetStayType entityStateType)
	{
		if (data.aliveProperty.hp <= 0f)
		{
			return false;
		}
		return entityStateType switch
		{
			EHeroPetStayType.Control => _bindHandle == EntityManager.ControllingHeroEntity, 
			EHeroPetStayType.NotControl => _bindHandle != EntityManager.ControllingHeroEntity, 
			EHeroPetStayType.Stay => state.GetCurrentStateType() != EFsmStateType.Leave, 
			EHeroPetStayType.NotStay => state.GetCurrentStateType() == EFsmStateType.Leave, 
			_ => false, 
		};
	}

	public void MoveToPoint(List<Vector3> wayPoints, Action arriveCallback)
	{
		data.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
		using SetAIDestinationAutoRunTestArgs setAIDestinationAutoRunTestArgs = ClassManager.Get<SetAIDestinationAutoRunTestArgs>();
		setAIDestinationAutoRunTestArgs.waypoints = wayPoints;
		setAIDestinationAutoRunTestArgs.slidingMove = false;
		setAIDestinationAutoRunTestArgs.arriveCallback = arriveCallback;
		Transmit(ETransmitType.SetAIDestinationAutoRunTest, setAIDestinationAutoRunTestArgs);
	}

	public void RegisterArea()
	{
		AzurWorld.areaManager.RegisterAreaUint(this);
	}

	public void UnRegisterArea()
	{
		AzurWorld.areaManager.UnregisterAreaUint(this);
	}

	public bool CheckPassGamePlayTagCheck(string tag)
	{
		if (data.entityId <= 0)
		{
			return false;
		}
		EntityHandle entity = EntityManager.GetEntity(data.entityId);
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		return entity.entity.data.gameplayTagContainer.HasTag(tag);
	}

	public Vector3 GetPosition()
	{
		Vector3 zero = Vector3.zero;
		EntityHandle entity = EntityManager.GetEntity(data.entityId);
		if (entity == null || !entity.IsValid())
		{
			return zero;
		}
		return entity.entity.data.GetPosition();
	}

	public string GetDebugMonoShowName()
	{
		EntityHandle entity = EntityManager.GetEntity(data.entityId);
		if (entity != null && entity.IsValid())
		{
			HeroEntity entity2 = entity.GetEntity<HeroEntity>();
			if (entity2 != null && entity2.model != null && entity2.model.gameObject != null)
			{
				return entity2.model.gameObject.name;
			}
		}
		return $"heroEntity-{data.entityId}";
	}

	public int GetLogShowId()
	{
		return data.entityId;
	}

	public bool CanCheckAreaPre()
	{
		EntityHandle entity = EntityManager.GetEntity(data.entityId);
		if (entity != null && entity.IsValid())
		{
			return entity == EntityManager.ControllingHeroEntity;
		}
		return false;
	}

	protected override void AddService()
	{
		if (!data.isPhotoHero && !data.isPhantomHero)
		{
			if (data.isClientOnly)
			{
				AddNetHitWork();
				return;
			}
			base.AddService();
			m_aliveNetworks.Add(new MainCityNetwork());
		}
	}
}
