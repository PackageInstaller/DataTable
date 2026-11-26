using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using Pathfinding;
using UnityEngine;
using UnityEngine.Rendering;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetEntity : AliveEntity
{
	public new PetData data;

	public new PetHandler handler;

	private Color m_outLineColor = new Color(0f, 0.8773f, 0.8051f, 1f);

	private bool isMainContralRide;

	private long m_PetFlyFallFrameTask = -1L;

	private bool m_IsInBattle;

	private EffectPool.EffectHandleRef m_pOutLineEffect;

	private EntityHandle m_petEntity;

	private bool m_DecryptSuccess;

	public override string className => "PetEntity";

	public EffectPool.EffectHandleRef m_outLineEffect
	{
		get
		{
			return m_pOutLineEffect;
		}
		set
		{
			m_pOutLineEffect = value;
			if (value.IsValid() && data?.heroEntity != null && BattleRelationUtil.IsInBattle(data.heroEntity))
			{
				value.effect.gameObject.SetActive(value: true);
			}
		}
	}

	public bool isDecryptSuccess => m_DecryptSuccess;

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as PetData;
		this.handler = (PetHandler)handler;
		base.Ctor(data, handler);
	}

	public override void OnReset()
	{
		RefreshFlashParam(flashParam: false);
		if (data.entityType == EEntityType.Mount && isMainContralRide)
		{
			isMainContralRide = false;
			if (data.isMainControl && CameraManager.IsCurrentCamera(ECameraType.Rider))
			{
				RiderCameraTacticsManager.RideCameraReset(force: true);
			}
		}
		ServiceProxy.Instance.Get<AttributeService>().UnregisterEntityWatchers(_bindHandle);
		if (m_outLineEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_outLineEffect, -1);
			m_outLineEffect = default;
		}
		(GetPlayer()?.GetEntity<PlayerEntity>())?.RemoveControllable(m_petEntity);
		base.OnReset();
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.RefreshForbidFlyArea, OnFlyForbid);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
		m_IsInBattle = false;
		data = null;
	}

	public override void OnBorn()
	{
		if (data.createPetData.startInBackground)
		{
			SetDisappear(dontSync: true);
		}
		base.OnBorn();
		RefreshBattleState();
	}

	public void OnReborn()
	{
		RefreshBattleState();
		Transmit(ETransmitType.LoadInitialElements, null);
		Transmit(ETransmitType.CheckCastPassiveSkill, null);
		if (data.createPetData.petData != null)
		{
			RefreshFlashParam(data.createPetData.petData.flashParam);
		}
		RefreshOutlineEffect();
	}

	public override void ResetAttr(bool refreshSkillData)
	{
		base.ResetAttr(refreshSkillData);
		PetPropertyInitInfo info = new PetPropertyInitInfo
		{
			playerEntityID = 0,
			pos = data.createPetData.position,
			rot = data.createPetData.rotation,
			configID = data.createPetData.configID,
			level = 0,
			difficulty = 0,
			campType = ECampType.Player,
			injectAttrs = new List<AttrInfo>(),
			skillLevels = new Dictionary<int, Dictionary<int, int>>(),
			skillsFromServer = new Dictionary<int, int>()
		};
		if (data.createPetData.petData != null)
		{
			data.SetLevel(data.createPetData.petData.level);
			data.PetName = data.createPetData.petData.name;
			info.level = data.createPetData.petData.level;
			info.injectAttrs.AddRange(data.createPetData.petData.attrs);
			foreach (InjectData.SkillInfo inherentSkill in data.createPetData.petData.inherentSkills)
			{
				info.skillsFromServer.Add(inherentSkill.skillSlot, inherentSkill.skillId);
				Dictionary<int, int> value = new Dictionary<int, int> { { inherentSkill.skillId, inherentSkill.level } };
				info.skillLevels.Add(inherentSkill.skillSlot, value);
			}
		}
		DataPropertyUtility.ResetPetAttr(data, info);
		if (refreshSkillData)
		{
			Transmit(ETransmitType.RefreshSkillData, null);
		}
	}

	[BlackList]
	public void SetDisappear(bool dontSync = false)
	{
		if (!dontSync)
		{
			AzurWorld.playerMgr.OnPlayerSwitchPetFinish(data.UUID, isEnter: false);
		}
		SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
		SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
	}

	[BlackList]
	public void SetShow(bool dontSync = false)
	{
		if (!CheckWaterToDisappear())
		{
			if (!dontSync && !data.controlProperty.show)
			{
				AzurWorld.playerMgr.OnPlayerSwitchPetFinish(data.UUID, isEnter: true);
			}
			OnSetShow();
		}
	}

	public void SetHeroEntity(EntityHandle heroEntityHandle)
	{
		data.SetHeroEntity(heroEntityHandle);
		RefreshBattleState();
	}

	public bool CheckWaterToDisappear()
	{
		if (data.IsFloatGun())
		{
			return false;
		}
		if (!data.controlProperty.CanAir)
		{
			if (!data.controlProperty.CanWaterSurface && WorldSceneManager.HaveHeightInfoFile())
			{
				Vector3 position = transform.position;
				position.y += characterMovement.height;
				WorldSceneManager.GetPositionHeight(position, out var _, out var waterDepth);
				if (waterDepth > float.MinValue)
				{
					float num = data.characterControlProperty.MinSwimmingDepth();
					if (waterDepth >= num)
					{
						ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
						ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
						SetDisappear();
						if (!GameFlow.inLoading)
						{
							WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_pet_cant_active", data.config.name.value));
						}
						PetDisappearArgs petDisappearArgs = ClassManager.Get<PetDisappearArgs>();
						petDisappearArgs.disappearType = ControlProperty.EMoveType.WaterSurface;
						Transmit(ETransmitType.PetDisappearByMoveType, petDisappearArgs);
						petDisappearArgs.Free();
						return true;
					}
				}
			}
			if (!data.controlProperty.CanGround && WorldSceneManager.HaveHeightInfoFile())
			{
				WorldSceneManager.GetPositionHeight(transform.position, out var height2, out var waterDepth2);
				if (waterDepth2 <= float.MinValue && height2 > float.MinValue)
				{
					SetDisappear();
					if (!GameFlow.inLoading)
					{
						WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_pet_cant_active", data.config.name.value));
					}
					PetDisappearArgs petDisappearArgs2 = ClassManager.Get<PetDisappearArgs>();
					petDisappearArgs2.disappearType = ControlProperty.EMoveType.Ground;
					Transmit(ETransmitType.PetDisappearByMoveType, petDisappearArgs2);
					petDisappearArgs2.Free();
					return true;
				}
			}
		}
		return false;
	}

	public void OnSetShow()
	{
		if (!(model is ICollider) || !AzurWorld.playerMgr.myPlayerData.isMountMainControl || AzurWorld.mountMgr.GetRideMountId() != data.UUID)
		{
			SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
			SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
		}
	}

	public void SetActiveByPos(bool active, bool dontSync = false)
	{
		if (!active)
		{
			SetDisappear(dontSync);
		}
		else
		{
			SetShow();
		}
	}

	public void OpenOutline(bool isOpen)
	{
		using ChararcterOutLineArgs chararcterOutLineArgs = ClassManager.Get<ChararcterOutLineArgs>();
		chararcterOutLineArgs.outlineColor = m_outLineColor;
		chararcterOutLineArgs.outlineWidth = 3f;
		chararcterOutLineArgs.isOpenOutLine = isOpen;
		Transmit(ETransmitType.CharacterOutLine, chararcterOutLineArgs);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		m_petEntity = bindHandle;
		if (data.config.behaviorType == 1)
		{
			if (data.PetType == 1)
			{
				state.SetBool(state.globalData.InBattle, v: true);
			}
			else
			{
				state.SetBool(state.globalData.InBattle, v: false);
			}
		}
		InitMoveType();
		if (data.createPetData.petData != null)
		{
			RefreshFlashParam(data.createPetData.petData.flashParam);
		}
		if (data.IsFloatGun())
		{
			data.controlProperty.SetCanUseGravity(canUseGravity: false);
			characterMovement.constrainToGround = false;
		}
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		ServiceProxy.Instance.Get<AttributeService>().RegisterEntityWatchers(_bindHandle);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
		if (data.entityType == EEntityType.Mount && data.isMainControl)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.RefreshForbidFlyArea, OnFlyForbid);
		}
	}

	public void RefreshFlashParam(bool flashParam)
	{
		if (data.createPetData.petData == null)
		{
			return;
		}
		if (flashParam)
		{
			if (data.flashParamMediaPackId <= 0)
			{
				data.flashParamMediaPackId = MediaPackUtility.MediaPackPlay(TDGameTable.GetData("PET_FLASH_EFFECT_PATH_MUTE").value, m_petEntity, -1f, Vector3.zero, EEffectBindType.Local, null, Vector3.zero);
			}
		}
		else if (data.flashParamMediaPackId > 0)
		{
			MediaPackUtility.MediaPackRemove(m_petEntity, data.flashParamMediaPackId);
			data.flashParamMediaPackId = 0;
		}
	}

	public void RefreshOutlineEffect()
	{
		if (!m_outLineEffect.IsValid())
		{
			bool num = data.createPetData.petData != null && data.createPetData.petData.flashParam;
			string effectPath = BattleConfigManager.Data.kiboBlueCampOutlineEffect;
			if (num && !string.IsNullOrEmpty(BattleConfigManager.Data.kiboBlueCampOutlineEffectFlash))
			{
				effectPath = BattleConfigManager.Data.kiboBlueCampOutlineEffectFlash;
			}
			m_outLineEffect = EffectManager.GetEffectHandleRef(effectPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
			{
				e.transform.SetParent(data.transform.GetRawTransform());
				e.transform.localPosition = Vector3.zero;
				e.transform.localRotation = Quaternion.identity;
				e.transform.localScale = Vector3.one;
				e.Bind(model, data.transform.GetRawTransform(), Vector3.zero, EEffectBindType.Local, EEffectScaleType.Local, -1, Quaternion.identity, Vector3.one, data.campType, data.entityType, effectRef);
				e.Play();
				e.gameObject.SetActive(data.PetType == 1);
			});
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		if (data.entityType == EEntityType.Pet)
		{
			ai?.StartGraph();
		}
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		Vector3 position = (data.createPetData.requirePuzzleGround ? data.createPetData.position : Vector3.zero);
		model = await ModelManager.Get(data.GetModelPath().GetHashCode(), null, position, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		useUnityRootMotion = false;
		await base.InitCom(_token);
		BiologyAvatar obj = model?.Get<BiologyAvatar>();
		_ = string.Empty;
		int priority = (int)AssetLoadPriority.GetPriority(data.isMainControl ? "Battle_Pet_Model" : "Battle_OtherPet_Model");
		obj?.SetAssetLoadPriority(priority);
		InitRVOController();
		for (int i = 0; i < data.config.moveType.Count; i++)
		{
			data.controlProperty.SetAllowMoveType((ControlProperty.EMoveType)data.config.moveType.get_Item(i));
		}
		data.characterControlProperty.IKPropertyInit(_bindHandle);
		ControlProperty.EMoveType defaultMoveType = (ControlProperty.EMoveType)data.config.defaultMoveType;
		data.controlProperty.SetDefaultMoveType(defaultMoveType);
		data.controlProperty.currentMoveType = data.controlProperty.defaultMoveType;
		OnSetStarColor(data.StarColorId);
	}

	public override void SetAnimatorInfo()
	{
		data.animator.cullingMode = AnimatorCullingMode.CullCompletely;
		data.animator.SetOverrideTypeId(0);
		data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
		data.animator.useLod = false;
		if (data.PetType == 1)
		{
			data.animator.SetBool(AnimParamHash.InBattle, value: true);
		}
		else
		{
			data.animator.SetBool(AnimParamHash.InBattle, value: false);
		}
	}

	protected override EntityHandle GetCollierEntityHandle()
	{
		return _bindHandle;
	}

	protected override void InitCollider(ICollider modelCollider)
	{
		if (data.IsFloatGun() && modelCollider != null && modelCollider.HasCollier())
		{
			modelCollider.ActiveAllCollider(isActive: false);
			modelCollider.GetAllCollider((Collider p) =>
			{
				p.enabled = false;
			});
		}
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		if (!data.IsFloatGun())
		{
			await InitNormalPetSystem(_token);
		}
		else
		{
			await FunnelPetSystem(_token);
		}
		if (AzurWorld.HomeMgr.isInHome && m_systems.Find((ISystem x) => x is HudSystem) == null)
		{
			await AddSystem(ClassManager.Get<HudSystem>(), _token);
		}
		await AddSystem(ClassManager.Get<PetVoiceSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionProbeSystem>(), _token);
		await AddSystemInit(fsmSystem, _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
		await base.InitSystem(_token);
	}

	private async UniTask FunnelPetSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<AliveGraphSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<DoMoveSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<PetResponseSkillSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<PreWeakBreakSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<PetUltimateCameraSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSkillSystem(_token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<PetSearchSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<PetFluentBehaviorSystem>(), _token);
		await AddSystem(ClassManager.Get<PetAliveSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveTriggerSystem>(), _token);
		await AddSystem(ClassManager.Get<PetControlSystem>(), _token);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<PetStaySystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<HudSystem>(), _token);
		await AddSystem(ClassManager.Get<SPSystem>(), _token);
		await AddSystem(ClassManager.Get<BNetSyncSystem>(), _token);
	}

	private async UniTask InitNormalPetSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<AliveGraphSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<DoMoveSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<PetHenshinSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<FXRandomSystem>(), _token);
		await AddSkillSystem(_token);
		if (data.PetType == 1 && data.config.petStayType != 3)
		{
			await AddSystem(ClassManager.Get<AliveHitSystem>(), _token);
			await AddSystem(ClassManager.Get<FloatingBarSystem>(), _token);
		}
		if (data.config.petStayType != 3)
		{
			await AddSystem(ClassManager.Get<PetResponseSkillSystem>(), _token);
		}
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<PetSearchSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<PetFluentBehaviorSystem>(), _token);
		await AddSystem(ClassManager.Get<PetAliveSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveTriggerSystem>(), _token);
		await AddSystem(ClassManager.Get<BNetSyncSystem>(), _token);
		await AddSystem(ClassManager.Get<PetControlSystem>(), _token);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<PetUltimateCameraSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<PreWeakBreakSystem>(), _token, data.isMainControl);
		await AddSystem(ClassManager.Get<PetStaySystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<HudSystem>(), _token);
		await AddSystem(ClassManager.Get<SPSystem>(), _token);
		await AddSystem(ClassManager.Get<PetShowSystem>(), _token);
	}

	public override void OnUpdate()
	{
		if (data.isMainControl || !data.controlProperty.background || data.remoteSwitch)
		{
			if (data != null && data.entityType != EEntityType.Mount && !data.isManualAi && data.isMainControl)
			{
				NormalPetAI();
			}
			base.OnUpdate();
		}
	}

	public override void OnLateUpdate()
	{
		if (data.isMainControl || !data.controlProperty.background)
		{
			base.OnLateUpdate();
		}
	}

	public override void Execute(IElement element)
	{
		PrepareElementAttacker(element);
		if (handler.customElementExecuteRuleHandler != null)
		{
			if (!handler.customElementExecuteRuleHandler(element))
			{
				ClassManager.Free(element);
				return;
			}
		}
		else if (element.affectedEntityType != EEntityTypeFilter.NONE && !EntityUtility.CheckAffectedEntityType(data.entityType, element.affectedEntityType))
		{
			ClassManager.Free(element);
			return;
		}
		if (!data.IsFloatGun() || !(element is DamageElement { damageType: not 5 }))
		{
			DispatchExecuteToSystems(element);
		}
	}

	private void NormalPetAI()
	{
		if (ai == null || data.heroEntity == null || !(EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity))
		{
			return;
		}
		if (aliveEntity.data.entityType == EEntityType.Hero && data.heroEntity.entity != aliveEntity)
		{
			ai.StopBehaviour();
		}
		else if (data.IsFloatGun())
		{
			EFsmStateType eFsmStateType = state.GetCurrentStateType();
			if (eFsmStateType == EFsmStateType.Caress || eFsmStateType == EFsmStateType.MoveToPoint)
			{
				if (ai.isRunning)
				{
					ai.StopBehaviour();
				}
			}
			else if (!data.IsPresent() || data.isManualStopBT)
			{
				if (ai.isRunning)
				{
					ai.StopBehaviour();
				}
			}
			else if (!ai.isRunning)
			{
				ai.StartBehaviour();
			}
		}
		else if (data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
		{
			bool flag = aliveEntity.state.GetBool(aliveEntity.state.globalData.Swim);
			if ((!flag && !data.controlProperty.CanWaterSurface && !data.controlProperty.CanAir && (aliveEntity.state.Jump() || aliveEntity.state.currentFsmStateType == EFsmStateType.JumpLoop || aliveEntity.state.currentFsmStateType == EFsmStateType.StartSwim)) || (!data.controlProperty.CanWaterSurface && !data.controlProperty.CanAir && aliveEntity is MountEntity mountEntity && mountEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air) || (!data.controlProperty.CanWaterSurface && !data.controlProperty.CanAir && aliveEntity.data.skillSyncInfo.curSkillId > 0 && TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(aliveEntity.data.skillSyncInfo.curSkillId).GetSkillTag().Contains(9)))
			{
				Vector3 position = aliveEntity.transform.position;
				position.y += aliveEntity.characterMovement.height;
				WorldSceneManager.GetPositionHeight(position, out var _, out var waterDepth);
				if (waterDepth > m_petEntity.GetEntity<PetEntity>().data.characterControlProperty.MinSwimmingDepth())
				{
					flag = true;
				}
			}
			if ((flag && !data.controlProperty.CanWaterSurface && !data.controlProperty.CanAir) || !data.IsPresent() || data.isManualStopBT)
			{
				if (ai.isRunning)
				{
					ai.StopBehaviour();
				}
			}
			else if (!ai.isRunning)
			{
				ai.StartBehaviour();
			}
		}
		else if (data.controlProperty.currentMoveType == ControlProperty.EMoveType.WaterSurface)
		{
			if ((!aliveEntity.state.GetBool(aliveEntity.state.globalData.Swim) && !data.controlProperty.CanGround && !data.controlProperty.CanAir) || !data.IsPresent() || data.isManualStopBT)
			{
				if (ai.isRunning)
				{
					ai.StopBehaviour();
				}
			}
			else if (!ai.isRunning)
			{
				ai.StartBehaviour();
			}
		}
		else if (!data.IsPresent() || data.isManualStopBT)
		{
			if (ai.isRunning)
			{
				ai.StopBehaviour();
			}
		}
		else if (!ai.isRunning)
		{
			ai.StartBehaviour();
		}
	}

	public Vector3 PetUltimateReleasePos(Vector2 rot)
	{
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		zero2 = ((data.GetPetUltimateCfgProperty() != null && data.GetPetUltimateCfgProperty()._isCustomed) ? ((Vector3)data.GetPetUltimateCfgProperty()._petUltimateCastPoint) : ((Vector3)BattleConfigManager.Data.petUltimateCastPoint));
		Vector3 vector = zero2.toXZ();
		if (rot == Vector2.zero)
		{
			zero = data.heroEntity.entity.data.transform.rotation * vector;
			zero.y = zero2.y;
		}
		else
		{
			if (data.GetPetUltimateCfgProperty() != null && data.GetPetUltimateCfgProperty()._isPetCastPointEnemy && data.heroEntity.entity.data.lockTarget != null && data.heroEntity.entity.data.lockTarget.IsValid())
			{
				zero2 = data.GetPetUltimateCfgProperty()._petUltimateCastPointAroundEnemy;
				vector = zero2.toXZ();
				zero = Quaternion.LookRotation(-rot.ToVector3XZ()) * vector;
			}
			else
			{
				zero = Quaternion.LookRotation(rot.ToVector3XZ()) * vector;
			}
			zero.y = zero2.y;
		}
		return zero;
	}

	public float PetUltimateCdTime(out float totalTime)
	{
		SkillProperty.Skill skillBySlot = data.skillProperty.GetSkillBySlot(205);
		SkillProperty.Skill skillBySlot2 = data.skillProperty.GetSkillBySlot(206);
		if (skillBySlot == null && skillBySlot2 == null)
		{
			totalTime = 0f;
			return 0f;
		}
		float a = skillBySlot.coolDown.coolDown;
		float b = skillBySlot2.coolDown.coolDown;
		totalTime = Mathf.Max(a, b);
		_ = (float)skillBySlot.coolDown.coolTime;
		float num = skillBySlot2.coolDown.coolTime;
		if (num == 0f && data.fluentBehaviorType == EFluentBehaviorType.PetUltimate)
		{
			return totalTime;
		}
		return num;
	}

	public float PetHideShowCdTime(out float totalTime, out int state)
	{
		state = 1;
		if (data.config.petStayType != 1 || data.entityType == EEntityType.Mount || data.aliveState != EEntityAliveState.Alive)
		{
			totalTime = 0f;
		}
		else
		{
			if (data.hideShowIsDisable)
			{
				state = 3;
			}
			else
			{
				state = ((!GetPetHideShowIcon()) ? 1 : 2);
			}
			totalTime = BattleConfigManager.Data.petHideShowCdTime;
		}
		return data.hideShowCdTime;
	}

	public override void SetMovementControlType(EMovementDirectionType type)
	{
		data.controlProperty.SetMovementDirectionType(type);
		state.UpdateMovementDirectionType();
		if (data.controlProperty.movementDirectionType == EMovementDirectionType.Rocker || data.controlProperty.movementDirectionType == EMovementDirectionType.NavAgent)
		{
			data.SetIsManualStopBT(isStop: true);
			data.SetIsStay(isStay: true);
		}
		else
		{
			data.SetIsManualStopBT(isStop: false);
		}
	}

	public override void UpdateStateParameter_RemoteControlled()
	{
		if (data.IsFloatGun())
		{
			state.SetBool(state.globalData.OnGround, v: true);
			data.animator.SetBool(AnimParamHash.OnGround, value: true);
			state.SetBool(state.globalData.CanMove, data.controlProperty.canMove);
			return;
		}
		state.SetBool(state.globalData.OnGround, data.characterControlProperty.IsGrounded());
		if (!data.characterControlProperty.IsGrounded())
		{
			data.characterControlProperty.isInCollisionArea = IsInCollisionArea();
		}
		data.animator.SetBool(AnimParamHash.OnGround, data.characterControlProperty.IsGrounded());
		state.SetBool(state.globalData.CanMove, data.controlProperty.canMove);
	}

	public override void UpdateStateParameter_localControlled()
	{
		if (data.controlProperty.movementDirectionType == EMovementDirectionType.RemoteControlled)
		{
			return;
		}
		if (data.controlProperty.movementDirectionType == EMovementDirectionType.Rocker || data.controlProperty.movementDirectionType == EMovementDirectionType.NavAgent)
		{
			if (characterMovement == null)
			{
				return;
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
			state.SetFloat(state.globalData.LastUpVelocity, state.globalData.lastVelocitySpeed);
			data.animator.SetFloat(AnimParamHash.LastUpVelocity, state.globalData.lastVelocitySpeed);
		}
		else if (data.controlProperty.movementDirectionType == EMovementDirectionType.Rail)
		{
			data.moveProperty.OnAnyGround = data.characterControlProperty.IsGrounded();
		}
		if (data.IsFloatGun())
		{
			state.SetBool(state.globalData.OnGround, v: true);
			data.animator.SetBool(AnimParamHash.OnGround, value: true);
		}
		else
		{
			state.SetBool(state.globalData.OnGround, data.characterControlProperty.IsGrounded());
			if (!data.characterControlProperty.IsGrounded())
			{
				data.characterControlProperty.isInCollisionArea = IsInCollisionArea();
			}
			data.animator.SetBool(AnimParamHash.OnGround, data.characterControlProperty.IsGrounded());
		}
		state.SetBool(state.globalData.CanMove, data.controlProperty.canMove);
	}

	public void DecryptRoulette()
	{
		if (AzurWorld.HomeMgr.isInHome || BattleManager.IsInBattle(m_petEntity))
		{
			return;
		}
		if (PuzzleManager.SetTriggerPuzzleData(BindHandle))
		{
			data.petPuzzleStayState = data.IsPresent();
			if (!data.IsPresent())
			{
				data.SetIsTempStay(isTempStay: true);
				data.SetIsManualStopBT(isStop: false);
			}
		}
		else
		{
			data.SetPetState(3);
		}
		data.isManualAi = true;
		if (!ai.isRunning)
		{
			ai.StartBehaviour();
		}
		SetShow();
		using DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
		dissolveArgs.isShow = true;
		dissolveArgs.dissolveTime = 0f;
		Transmit(ETransmitType.DyingDissolve, dissolveArgs);
		dissolveArgs.Free();
	}

	private Vector3 GetPetDecryptBorn()
	{
		return Vector3.zero;
	}

	public void DecryptRouletteEnd(bool isSuccess)
	{
		m_DecryptSuccess = isSuccess;
	}

	private void OnBattleRelationChanged(EBattleEvents id, VarList args)
	{
		if (IsValid() && data != null && data.heroEntity != null && args.GetObject(1) is CommonArgs commonArgs)
		{
			FightSetInfo value = commonArgs.GetValue<FightSetInfo>("SrcFightSet");
			FightSetInfo value2 = commonArgs.GetValue<FightSetInfo>("TargetFightSet");
			FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity(_bindHandle);
			if (!(value != fightSetInfoByEntity) || !(value2 != fightSetInfoByEntity))
			{
				RefreshBattleState();
			}
		}
	}

	private void RefreshBattleState()
	{
		bool flag = BattleRelationUtil.IsInBattle(m_petEntity);
		if (flag != m_IsInBattle)
		{
			if (flag)
			{
				EnterBattle();
			}
			else
			{
				ExitBattle();
			}
		}
	}

	public void ExitBattle()
	{
		if (IsValid() && (data.PetType != 1 || data.config.petStayType == 3) && m_IsInBattle)
		{
			m_IsInBattle = false;
			state.SetBool(state.globalData.InBattle, v: false);
			data.animator.SetBool(AnimParamHash.InBattle, value: false);
			data.animator.blackBoard.isBattle = false;
			RemoveSystem<AliveHitSystem>();
			RemoveSystem<FloatingBarSystem>();
			Transmit(ETransmitType.PetExitBattle, null);
			if (m_outLineEffect.IsValid())
			{
				m_outLineEffect.effectHandle.effectGo?.gameObject.SetActive(value: false);
			}
			data.SetLockTarget(null);
			data.SetLockPosition(Vector3.zero);
		}
	}

	public void EnterBattle()
	{
		if (data.PetType == 1 && data.config.petStayType != 3)
		{
			return;
		}
		m_IsInBattle = true;
		state.SetBool(state.globalData.InBattle, v: true);
		data.animator.blackBoard.isBattle = true;
		data.animator.SetBool(AnimParamHash.InBattle, value: true);
		if (!data.IsFloatGun() && data.entityType != EEntityType.Mount)
		{
			if (!m_systemDict.ContainsKey(typeof(AliveHitSystem)))
			{
				AddSystem(ClassManager.Get<AliveHitSystem>());
			}
			if (!m_systemDict.ContainsKey(typeof(FloatingBarSystem)))
			{
				AddSystem(ClassManager.Get<FloatingBarSystem>());
			}
		}
		if (m_outLineEffect.IsValid())
		{
			m_outLineEffect.effectHandle.effectGo?.gameObject.SetActive(value: true);
		}
	}

	public override void OnSyncServerData(ESyncServerDataType syncServerDataType, BaseServerData serverData)
	{
		if (syncServerDataType == ESyncServerDataType.EntityLevel)
		{
			SyncLevelData syncLevelData = serverData as SyncLevelData;
			data.SetLevel(syncLevelData.level);
			handler.onLevalChangeHandler.Invoke(syncLevelData.level);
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
			EHeroPetStayType.Control => this == EntityManager.ControllingPetEntity.entity, 
			EHeroPetStayType.NotControl => this != EntityManager.ControllingPetEntity.entity, 
			EHeroPetStayType.Stay => data.IsPresent(), 
			EHeroPetStayType.NotStay => !data.IsPresent(), 
			_ => false, 
		};
	}

	public void ResetPosToControl()
	{
		Vector3 position = data.heroEntity.entity.data.transform.position;
		CalculateEnterPosAndMoveType(this, position, BattleConfigManager.Data.petEnterOffset);
	}

	private void OnFlyForbid(EWorldEvent id, VarList args)
	{
		data.characterControlProperty.flyForbid = WorldHelper.IsInFlyForbidArea();
	}

	public void SetPetHideShowIcon(bool show)
	{
		(GetPlayer().GetEntity<PlayerEntity>() ?? AzurWorld.playerMgr.GetPlayerData(data.heroEntity.GetEntity<HeroEntity>().data.PlayerUUID)?.playerEntity?.GetEntity<PlayerEntity>()).data.petIsShow = show;
	}

	public bool GetPetHideShowIcon()
	{
		if (data.heroEntity == null)
		{
			return true;
		}
		return (GetPlayer().GetEntity<PlayerEntity>() ?? AzurWorld.playerMgr.GetPlayerData(data.heroEntity.GetEntity<HeroEntity>().data.PlayerUUID)?.playerEntity?.GetEntity<PlayerEntity>())?.data.petIsShow ?? true;
	}

	public static void CalculateEnterPosAndMoveType(PetEntity petEntity, Vector3 enterPosition, Vector3 enterPosOffest, Action<Vector3> succ = null, Action fail = null)
	{
		int collisionType = petEntity.data.collisionType;
		Quaternion quaternion = Quaternion.identity;
		Vector3 vector = Vector3.zero;
		if (EntityManager.ControllingEntity?.entity is MountEntity mountEntity)
		{
			quaternion = mountEntity.data.transform.rotation;
			vector = mountEntity.data.transform.position;
		}
		else if (EntityManager.ControllingEntity?.entity is HeroEntity heroEntity)
		{
			quaternion = heroEntity.data.transform.rotation;
			vector = heroEntity.data.transform.position;
		}
		else if (petEntity.data.heroEntity == null)
		{
			quaternion = petEntity.data.transform.rotation;
			vector = petEntity.data.transform.position;
		}
		if (petEntity.data.IsFloatGun())
		{
			petEntity.data.SetCollisionType(1024);
			Vector3 position = CalculateFloatGunReScPos(new Vector3(0.3f, 0.35f, 5f));
			Vector3 vector2 = CameraManager.mainCamera.ViewportToWorldPoint(position);
			if (WorldSceneManager.HaveHeightInfoFile())
			{
				WorldSceneManager.GetPositionHeight(vector2, out var height, out var waterDepth);
				if (height > float.MinValue)
				{
					float num = height;
					if (waterDepth > 0f)
					{
						num += waterDepth;
					}
					vector2.y = Mathf.Max(vector2.y, num);
				}
			}
			float num2 = ((petEntity.deltaTime > float.Epsilon) ? petEntity.deltaTime : 0.03f);
			petEntity.Translate((vector2 - vector).toXZ() / num2, num2, accumulatedVelocity: false);
			petEntity.data.SetCollisionType(collisionType);
			return;
		}
		Vector3 targetPos = enterPosition + quaternion * enterPosOffest;
		if (petEntity.data.controlProperty.CanAir && petEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			CanAirTakeOff(petEntity, enterPosition, targetPos, succ, fail);
			return;
		}
		Vector3 vector3 = enterPosition;
		bool flag = false;
		HeroEntity heroEntity2 = petEntity.data.heroEntity?.GetEntity<HeroEntity>();
		if (heroEntity2?.data.mountPetEntity != null)
		{
			MountEntity entity = heroEntity2.data.mountPetEntity.GetEntity<MountEntity>();
			if (entity != null && entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				flag = true;
				WorldSceneManager.GetPositionHeight(vector3, out var height2, out var waterDepth2);
				if (height2 > float.MinValue)
				{
					float num3 = height2;
					if (waterDepth2 > float.MinValue && waterDepth2 > 0f)
					{
						num3 += waterDepth2;
					}
					vector3.y = num3;
				}
			}
		}
		targetPos = vector3 + quaternion * enterPosOffest;
		petEntity.data.SetCollisionType(1024);
		FindPointCheckParam param = FindPointUtility.CreateFindPointParam(vector3, targetPos, petEntity.characterMovement.collider as CapsuleCollider, petEntity.data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)petEntity.data.collisionType);
		float height3 = petEntity.characterMovement.height;
		if (!flag)
		{
			EntityHandle heroEntity3 = petEntity.data.heroEntity;
			float offsetY = 0f;
			if (heroEntity3 != null && heroEntity3.IsValid() && heroEntity3.entity.state.IsSwimming())
			{
				if (petEntity.data.controlProperty.CanWaterSurface)
				{
					param.SetCheckWaterSurfaceInfo(height3);
				}
				if (petEntity.data.controlProperty.CanGround)
				{
					if (heroEntity3.entity is AliveEntity aliveEntity)
					{
						offsetY = aliveEntity.characterMovement.height;
					}
					param.SetCheckGroundInfo(15f, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall, offsetY);
				}
			}
			else
			{
				if (petEntity.data.controlProperty.CanGround)
				{
					if (heroEntity3 != null && heroEntity3.entity is AliveEntity aliveEntity2)
					{
						offsetY = aliveEntity2.characterMovement.height;
					}
					param.SetCheckGroundInfo(15f, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall, offsetY);
				}
				if (petEntity.data.controlProperty.CanWaterSurface)
				{
					param.SetCheckWaterSurfaceInfo(height3);
				}
			}
		}
		else
		{
			if (petEntity.data.controlProperty.CanWaterSurface)
			{
				param.SetCheckWaterSurfaceInfo(height3);
			}
			if (petEntity.data.controlProperty.CanGround)
			{
				param.SetCheckGroundInfo(15f);
			}
		}
		param.SetCheckConnectivityInfo(enterPosition, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall);
		FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
		if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
		{
			Vector3 point = findPointResult.point;
			if (findPointResult.findPoint.checkMoveType == ControlProperty.EMoveType.WaterSurface)
			{
				point.y -= petEntity.data.characterControlProperty.MinSwimmingDepth();
			}
			if (succ != null)
			{
				succ(point);
			}
			else
			{
				petEntity.SetPosition(point, forceMovement: true);
			}
		}
		else if (findPointResult.status == FindPointManager.FindPointStatus.Failed)
		{
			if (petEntity.data.controlProperty.CanAir && petEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
			{
				CanAirTakeOff(petEntity, enterPosition, targetPos, succ, fail);
			}
			else if (fail != null)
			{
				fail();
			}
			else
			{
				petEntity.SetPosition(vector3, forceMovement: true);
			}
		}
		petEntity.data.SetCollisionType(collisionType);
	}

	private static void CanAirTakeOff(PetEntity petEntity, Vector3 enterPosition, Vector3 targetPos, Action<Vector3> succ = null, Action fail = null)
	{
		if (petEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
		{
			petEntity.TakeOff();
		}
		FindPointCheckParam param = FindPointUtility.CreateFindPointParam(enterPosition, targetPos, petEntity.characterMovement.collider as CapsuleCollider, petEntity.data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)petEntity.data.collisionType);
		param.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
		param.SetCheckConnectivityInfo(enterPosition, EColliderDefinitionType.Default | EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall | EColliderDefinitionType.SoftAirWall);
		param.SetCheckAirInfo();
		FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
		if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
		{
			if (succ != null)
			{
				succ(findPointResult.point);
			}
			else
			{
				petEntity.SetPosition(findPointResult.point, forceMovement: true);
			}
		}
		else if (findPointResult.status == FindPointManager.FindPointStatus.Failed)
		{
			if (fail != null)
			{
				fail();
			}
			else
			{
				petEntity.SetPosition(enterPosition, forceMovement: true);
			}
		}
	}

	private static Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		return Quaternion.Euler(0f, iterationCount * 60, 0f) * (param.placePoint - param.startPoint) + param.startPoint + Vector3.up * 0.5f;
	}

	public void TakeOff()
	{
		state.SetTrigger(state.globalData.TakeOff);
		state.SetBool(state.globalData.CanAir, v: true);
		if (data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
		{
			state.SetInteger(state.globalData.CurrentMoveType, 1);
			data.animator.SetInteger(AnimParamHash.CurrentMoveType, 1);
		}
		else if (data.controlProperty.currentMoveType == ControlProperty.EMoveType.WaterSurface)
		{
			state.SetInteger(state.globalData.CurrentMoveType, 3);
			data.animator.SetInteger(AnimParamHash.CurrentMoveType, 3);
		}
	}

	public static Vector3 CalculateFloatGunReScPos(Vector3 relativeScreenPos)
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics != null && tactics.transposer != null)
		{
			float cameraDistance = tactics.transposer.m_CameraDistance;
			float cameraFov = tactics.GetCameraFov();
			float z = relativeScreenPos.z + Mathf.Max(0f, cameraDistance - 5.5f) + Mathf.Max(0f, cameraFov - 60f) / 10f;
			float x = Mathf.Min(relativeScreenPos.x + Mathf.Max(0f, (cameraDistance - 5.5f) * 3f / 140f) + Mathf.Max(0f, (cameraFov - 60f) / 10f * (3f / 140f)), 0.46f);
			float a = relativeScreenPos.y + Mathf.Max(0f, (cameraDistance - 5.5f) * 1f / 70f) + Mathf.Max(0f, (cameraFov - 60f) / 10f * (1f / 70f));
			a = Mathf.Min(a, 0.46f);
			return new Vector3(x, a, z);
		}
		return relativeScreenPos;
	}

	public static Vector3 FindPerfectSkillLocation(PetEntity pet, List<Vector3> points, bool useTarget, out float disSqr)
	{
		HeroEntity heroEntity = pet.data.heroEntity?.GetEntity<HeroEntity>();
		disSqr = -1f;
		if (heroEntity == null)
		{
			return Vector3.zero;
		}
		AliveEntity aliveEntity = heroEntity.data.lockTarget?.GetEntity<AliveEntity>();
		List<Vector3> list = ListPool<Vector3>.Get();
		_ = Vector3.zero;
		Quaternion identity = Quaternion.identity;
		identity = Quaternion.LookRotation(CameraManager.mainCamera.transform.forward.toXZ());
		Vector3 vector = ((useTarget && aliveEntity != null) ? aliveEntity.transform.position : heroEntity.transform.position);
		bool flag = WorldSceneManager.FindNearestNavPoint(vector, out var nearest, 2f, onlyXZ: true, PathFinder.GraphType.World);
		Vector3 vector2 = (flag ? nearest : vector);
		RecastGraph recastGraph = null;
		if (flag && !PathFinder.IsApplying)
		{
			recastGraph = PathFinder.Loader.GetGraphLoader(0)?.Graph;
		}
		foreach (Vector3 point in points)
		{
			if (WorldSceneManager.FindNearestNavPoint(vector + identity * point, out var nearest2, 2f, onlyXZ: true, PathFinder.GraphType.World))
			{
				Vector3 vector3 = nearest2 - vector2;
				float magnitude = vector3.magnitude;
				if ((!(magnitude > 0f) || !CollisionManager.RaycastAny(new LineRaycast
				{
					origin = vector2,
					dir = vector3 / magnitude,
					maxDistance = magnitude
				}, 1024)) && (!flag || recastGraph == null || !recastGraph.Linecast(nearest, nearest2, null, out var _)))
				{
					list.Add(nearest2);
				}
			}
		}
		if (list.Count == 0)
		{
			return Vector3.zero;
		}
		Vector3 result = Vector3.zero;
		float num = float.MaxValue;
		foreach (Vector3 item in list)
		{
			float sqrMagnitude = (pet.transform.position - item).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = item;
			}
		}
		disSqr = num;
		return result;
	}
}
