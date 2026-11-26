using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldAbility;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerEntity : AliveEntity
{
	public new PlayerData data;

	public new PlayerHandler handler;

	public List<Transform> subObjects;

	private int m_entityId;

	private List<BaseManualUpdateSystem> m_kiboDuelOnlySystems = new List<BaseManualUpdateSystem>();

	public override string className => "PlayerEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as PlayerData;
		this.handler = handler as PlayerHandler;
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		m_entityId = data.entityId;
		await base.Initialize(bindHandle, _token);
		forceFrameUpdatePriority = EFrameUpdatePriority.High;
		forceModUpdatePriority = EModUpdatePriority.High;
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(BattleConfigManager.Data.defaultEmptyModelPath.GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: false, _token);
		_token?.ThrowIfCancellationRequested();
		data.SetTransform(ClassManager.Get<RelativeTransform>());
		data.transform.Initialize(model.gameObject);
		data.banishProperty.SetCanBeSelected(b: false);
		data.SetCanBeCollisionChecked(b: false);
		if (BattleManager.IsInKiBoBattle())
		{
			AzurWorld.Instance.SetEntityAttachToNode(BindHandle, "[Node-BattleField]");
		}
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<EntitySoundSystem>(), _token);
		await AddSystem(ClassManager.Get<PlayerSwitchSystem>(), _token);
		await AddSystem(ClassManager.Get<PlayerEntityManageSystem>(), _token);
		if (data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			await AddSystem(ClassManager.Get<PlayerInputSystem>(), _token);
		}
		else if (data.playerNetworkState == EPlayerNetworkState.LocalAIControlled)
		{
			await AddSystem(ClassManager.Get<PlayerRecordSystem>(), _token);
		}
		await AddSystem(ClassManager.Get<ComboSystem>(), _token);
		m_kiboDuelOnlySystems.Add(ClassManager.Get<KiBoSummonSystem>());
		m_kiboDuelOnlySystems.Add(ClassManager.Get<KiBoArenaSummonSystem>());
		m_kiboDuelOnlySystems.Add(ClassManager.Get<PlayerKiBoCostSystem>());
		await AddSystem(m_kiboDuelOnlySystems.get_Item(0), _token);
		await AddSystem(m_kiboDuelOnlySystems.get_Item(1), _token);
		await AddSystem(m_kiboDuelOnlySystems.get_Item(2), _token);
		if (!BattleManager.IsInKiBoBattle() && !Macro.IsKiboDuelSimulator)
		{
			RemoveKiboArenaSystemUpdate();
		}
		await AddSystem(ClassManager.Get<EntityTagAbilitySystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<BattleControlSystem>(), _token);
		await AddSystem(ClassManager.Get<IdleBehaviorSystem>(), _token);
		await AddSystem(ClassManager.Get<PlayerElementSystem>(), _token);
		await AddSystem(ClassManager.Get<PlayerAFKCheckSystem>(), _token);
	}

	protected override void OnChangePlayerNetworkStateHandler()
	{
		switch (data.playerNetworkState)
		{
		case EPlayerNetworkState.LocalControlled:
			if (GetSystem<PlayerInputSystem>() == null)
			{
				AddSystem(ClassManager.Get<PlayerInputSystem>());
			}
			break;
		case EPlayerNetworkState.RemoteControlled:
			RemoveSystem<PlayerInputSystem>();
			break;
		}
	}

	public override void OnBorn()
	{
		base.OnBorn();
	}

	public override void OnUpdate()
	{
		using (new ProfilerScopeName("PlayerEntity::OnUpdate"))
		{
			if (data.controllingEntity?.entity is AliveEntity aliveEntity && (aliveEntity.data.characterControlProperty.IsGrounded() || aliveEntity.state.GetBool(aliveEntity.state.globalData.Swim)))
			{
				data.doubleJump = false;
			}
			base.OnUpdate();
		}
		using (new ProfilerScopeName("SUB_OBJ_TEST"))
		{
			if (Macro.SUB_OBJ_TEST)
			{
				if (subObjects == null)
				{
					subObjects = new List<Transform>();
					for (int i = 0; i < 100; i++)
					{
						GameObject gameObject = new GameObject("subObj_" + i);
						gameObject.transform.SetParent(data.transform.parent);
						subObjects.Add(gameObject.transform);
					}
				}
				for (int j = 0; j < 100; j++)
				{
					subObjects.get_Item(j).position = data.transform.position + (0.1f * (float)j - 4.95f) * Vector3.right + ((float)(j % 10) - 4.5f) * Vector3.forward;
					subObjects.get_Item(j).rotation = Quaternion.Euler(0f, 3.6f * (float)j, 0f) * data.transform.rotation;
				}
			}
			else
			{
				if (subObjects == null)
				{
					return;
				}
				foreach (Transform subObject in subObjects)
				{
					Object.Destroy(subObject.gameObject);
				}
				subObjects.Clear();
				subObjects = null;
			}
		}
	}

	public void AddChild(EntityHandle entity)
	{
		Transmit(ETransmitType.CreateHero, new GenericIntTransmitArgs
		{
			value = entity.entity.data.entityId
		});
	}

	public void RemoveChild(EntityHandle handle)
	{
		Transmit(ETransmitType.RemoveHero, new GenericIntTransmitArgs
		{
			value = handle.entity.data.entityId
		});
	}

	public void AddControllable(EntityHandle handle)
	{
		Transmit(ETransmitType.CreateControllable, new GenericIntTransmitArgs
		{
			value = handle.entity.data.entityId
		});
	}

	public void RemoveControllable(EntityHandle handle)
	{
		Transmit(ETransmitType.RemoveControllable, new GenericIntTransmitArgs
		{
			value = handle.entity.data.entityId
		});
		data.RemoveDecryptPetEntityID(handle.entity.data.entityId);
	}

	public void AddMount(EntityHandle petEntity)
	{
		Transmit(ETransmitType.CreateMount, new GenericIntTransmitArgs
		{
			value = petEntity.entity.data.entityId
		});
	}

	public void SetControllingEntity(EntityHandle handle)
	{
		if (handle == null)
		{
			return;
		}
		AliveEntity aliveEntity = data.controllingEntity?.entity as AliveEntity;
		if (aliveEntity == null || aliveEntity.data.entityId != handle.entity.data.entityId)
		{
			bool onWalk = data.onWalk;
			data.SetControllingEntity(handle);
			data.SetOnWalk(onWalk);
			handler?.onControllingEntitySwitch.Invoke(aliveEntity?.BindHandle, handle);
			handle.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.None);
			handle.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Walk, data.onWalk);
			if (handle.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero && (aliveEntity == null || aliveEntity.data.entityType == EEntityType.Hero))
			{
				SwitchHeroBehaviorArgs switchHeroBehaviorArgs = ClassManager.Get<SwitchHeroBehaviorArgs>();
				switchHeroBehaviorArgs.isOpen = false;
				handle.entity.Transmit(ETransmitType.SwitchHeroBehavior, switchHeroBehaviorArgs);
				switchHeroBehaviorArgs.Free();
			}
			aliveEntity?.Transmit(ETransmitType.UnsetControlEntity, null);
			handle.entity.Transmit(ETransmitType.SetControlEntity, null);
			Transmit(ETransmitType.SetControlEntity, null);
			AliveEntity entity = handle.GetEntity<AliveEntity>();
			entity.data.characterControlProperty.CheckPositionHeight(handle, entity.data.transform.position, force: true);
			entity.UpdateSwimParameter(entity.data.transform.position);
			Transmit(ETransmitType.SwitchTeamShield, null);
			CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
			e.entityId = data.entityId;
			EventManager.Dispatch(EEventType.SwitchControlEntity, e);
			ClassManager.Free(e);
		}
	}

	public bool CanSwitchHero(int lastID, int nextID, bool isTip = false)
	{
		if (lastID == nextID)
		{
			if (isTip)
			{
				Debug.LogErrorFormat("[switchHero] 切人id相同，战斗侧");
			}
			return false;
		}
		if (!(GetAliveEntityByID(lastID)?.entity is AliveEntity aliveEntity))
		{
			if (isTip)
			{
				Debug.LogErrorFormat("[switchHero] 切人需要在单位销毁前进行");
			}
			return false;
		}
		if (!(GetAliveEntityByID(nextID)?.entity is AliveEntity aliveEntity2))
		{
			return false;
		}
		if (EntityManager.IsEntityDead(aliveEntity2.data.entityId))
		{
			return false;
		}
		if (aliveEntity2.data.fluentBehaviorType != EFluentBehaviorType.None)
		{
			if (aliveEntity2.data.fluentBehaviorType != EFluentBehaviorType.SwitchExit)
			{
				return false;
			}
			if (!SkillUtility.IsLeaveSkillInterruptable(aliveEntity2.BindHandle))
			{
				return false;
			}
		}
		if (!EntityManager.IsEntityDead(aliveEntity2.data.entityId) && !data.CanPlayerSkillInput(EPlayerInputType.ignoreSwitchHero))
		{
			return false;
		}
		if (aliveEntity.state.GetCurrentStateType() == EFsmStateType.FlyRideOff || aliveEntity.state.GetCurrentStateType() == EFsmStateType.RideOff)
		{
			return false;
		}
		if (data.isInSwitchCD)
		{
			return false;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics != null && tactics.cameraType == ECameraType.UltimateSkill)
		{
			return false;
		}
		if ((aliveEntity as HeroEntity).data.IsInTimelineBehavior || (aliveEntity2 as HeroEntity).data.IsInTimelineBehavior)
		{
			return false;
		}
		if (!aliveEntity2.data.controlProperty.canSwitchIn)
		{
			return false;
		}
		if (IsInBattleSwitchState() && data.switchEnergyPoint <= 0 && (!(aliveEntity.data is HeroData heroData) || heroData.controlProperty.UnderControl()))
		{
			return false;
		}
		if (!CheckSpatialSwitch(aliveEntity, aliveEntity2))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_fightTeam_07"));
			return false;
		}
		return true;
	}

	public bool CheckIsInSwitchHero()
	{
		return GetSystem<PlayerSwitchSystem>().CheckIsInSwitch();
	}

	public EntityHandle GetAliveEntityByID(int entityID)
	{
		foreach (EntityHandle childEntity in data.childEntities)
		{
			if (childEntity != null && childEntity.entity != null && childEntity.entity.data.entityId == entityID)
			{
				return childEntity;
			}
		}
		return null;
	}

	public override void OnReset()
	{
		List<long> tempAiPathList = data.GetTempAiPathList();
		if (tempAiPathList != null)
		{
			foreach (long item in tempAiPathList)
			{
				GraphManager.UnmarkReference(item, data.entityId);
			}
		}
		base.OnReset();
	}

	public override void Transmit(ETransmitType type, ITransmitArgs args)
	{
		base.Transmit(type, args);
		switch (type)
		{
		case ETransmitType.FightStart:
		{
			PlayerFightStateArgs playerFightStateArgs = ClassManager.Get<PlayerFightStateArgs>();
			playerFightStateArgs.state = EPlayerFightState.Fighting;
			DispatchUIEvent(EUIEventType.FightStateChange, playerFightStateArgs);
			AzurWorld.playerMgr.DispatchEvent(EPlayerEvent.EPlayerFightStateChangeEvent, VarList.Get() < 2 < data.UUID);
			break;
		}
		case ETransmitType.FightExit:
		{
			PlayerFightStateArgs playerFightStateArgs2 = ClassManager.Get<PlayerFightStateArgs>();
			playerFightStateArgs2.state = EPlayerFightState.Idle;
			DispatchUIEvent(EUIEventType.FightStateChange, playerFightStateArgs2);
			AzurWorld.playerMgr.DispatchEvent(EPlayerEvent.EPlayerFightStateChangeEvent, VarList.Get() < 1 < data.UUID);
			break;
		}
		case ETransmitType.HitCollectionStart:
		{
			if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity.entity == null || !(args is VarList varList))
			{
				break;
			}
			TDCollectionToolType tDCollectionToolType = TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetData(varList.GetInt(0));
			int weaponId = varList.GetInt(1);
			Vector3 v = varList.GetV3(2);
			int stoneId = varList.GetInt(3);
			_ = EntityManager.ControllingEntity.entity.transform.position;
			if (!(EntityManager.ControllingEntity.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider == null))
			{
				Vector3 vector = v;
				StartMoveToCutStoneArgs startMoveToCutStoneArgs = ClassManager.Get<StartMoveToCutStoneArgs>();
				float positionHeightIgnoreWaterDepth = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(vector);
				if (positionHeightIgnoreWaterDepth > float.MinValue)
				{
					vector.y = positionHeightIgnoreWaterDepth;
				}
				startMoveToCutStoneArgs.destination = vector;
				startMoveToCutStoneArgs.weaponId = weaponId;
				startMoveToCutStoneArgs.stoneId = stoneId;
				startMoveToCutStoneArgs.collectType = ((tDCollectionToolType.action == 2) ? ECollectType.CutStone : ECollectType.CutTree);
				EntityManager.ControllingEntity?.entity?.Transmit(ETransmitType.StartMoveToCutStone, startMoveToCutStoneArgs);
				startMoveToCutStoneArgs.Free();
			}
			break;
		}
		case ETransmitType.HitCollectionStepChange:
			EntityManager.ControllingEntity?.entity?.Transmit(ETransmitType.HitCollectionStepChange, null);
			break;
		case ETransmitType.HitCollectionEnd:
			EntityManager.ControllingEntity?.entity?.Transmit(ETransmitType.HitCollectionEnd, null);
			break;
		case ETransmitType.CastInput:
			data.controllingEntity?.entity?.Transmit(ETransmitType.CastInput, null);
			break;
		}
	}

	public override void DispatchEventL2C(EL2CType type, BaseEventArgs args)
	{
		switch (type)
		{
		case EL2CType.SwitchHero:
			if (args is SwitchHeroEventArgs e)
			{
				SwitchHeroTransmitArgs switchHeroTransmitArgs = ClassManager.Get<SwitchHeroTransmitArgs>();
				switchHeroTransmitArgs.lastId = e.currentControlHeroId;
				switchHeroTransmitArgs.switchHeroId = e.switchHeroId;
				switchHeroTransmitArgs.freezeEnterSkill = e.freezeEnterSkill;
				switchHeroTransmitArgs.freezeLeaveSkill = e.freezeLeaveSkill;
				switchHeroTransmitArgs.switchSource = e.switchSource;
				if (e.force)
				{
					Transmit(ETransmitType.ForceSwitchHero, switchHeroTransmitArgs);
				}
				else
				{
					Transmit(ETransmitType.SwitchHero, switchHeroTransmitArgs);
				}
				switchHeroTransmitArgs.Free();
				CommonIntEventArgs e2 = ClassManager.Get<CommonIntEventArgs>();
				e2.entityId = data.entityId;
				EventManager.Dispatch(EEventType.SwitchHeroEntity, e2);
				ClassManager.Free(e2);
			}
			break;
		case EL2CType.AddWeapon:
		{
			WeaponAdditionTransmitArgs weaponAdditionTransmitArgs = ClassManager.Get<WeaponAdditionTransmitArgs>();
			WeaponSwitchArgs weaponSwitchArgs = args as WeaponSwitchArgs;
			weaponAdditionTransmitArgs.weaponId = weaponSwitchArgs.weaponId;
			weaponAdditionTransmitArgs.add = weaponSwitchArgs.add;
			weaponAdditionTransmitArgs.callback = weaponSwitchArgs.callback;
			EntityManager.ControllingEntity?.entity.Transmit(ETransmitType.AddWeapon, weaponAdditionTransmitArgs);
			weaponAdditionTransmitArgs.Free();
			break;
		}
		case EL2CType.ChangeWeapon:
		{
			WeaponActiveTransmitArgs weaponActiveTransmitArgs = ClassManager.Get<WeaponActiveTransmitArgs>();
			WeaponChangeArgs weaponChangeArgs = args as WeaponChangeArgs;
			weaponActiveTransmitArgs.weaponIndex = weaponChangeArgs.weaponIndex;
			weaponActiveTransmitArgs.show = weaponChangeArgs.show;
			weaponActiveTransmitArgs.hideEffect = weaponChangeArgs.hideEffect;
			EntityManager.ControllingEntity?.entity?.Transmit(ETransmitType.ChangeWeaponActive, weaponActiveTransmitArgs);
			weaponActiveTransmitArgs.Free();
			break;
		}
		case EL2CType.EnterStory:
			data.SetPlayerInStory(inStory: true);
			break;
		case EL2CType.ExitStory:
			data.SetPlayerInStory(inStory: false);
			break;
		case EL2CType.ResetResonanceRecord:
			Transmit(ETransmitType.ResetResonanceRecord, null);
			break;
		}
	}

	public bool IsInBattleSwitchState()
	{
		if (!BattleRelationUtil.IsInBattle(BindHandle))
		{
			return false;
		}
		return data.isInBattleSwtichState;
	}

	public void RefreshShellNameWithCampType()
	{
		if (BattleManager.IsInKiBoBattle())
		{
			GameObject gameObject = model.gameObject;
			if (gameObject != null)
			{
				gameObject.name = data.campType.ToString() + "-" + $"Player-{data.configId}-{data.entityId}";
			}
		}
	}

	public void RefreshSkillCoolDown()
	{
		for (int i = 0; i < data.childEntities.Count; i++)
		{
			AliveEntity aliveEntity = data.childEntities.get_Item(i).entity as AliveEntity;
			foreach (SkillProperty.Skill skill in aliveEntity.data.skillProperty.skills)
			{
				MyFloat myFloat = (BattleManager.IsInKiBoBattle() ? (skill.config.kiBoVersusCoolDown.ToFloat() / 1000.ToFloat()) : (skill.config.coolDown.ToFloat() / 1000.ToFloat()));
				int v = skill.config.coolDownDefault;
				if (skill.config.coolDownDefault < skill.config.rndCoolDownDefaultMax)
				{
					v = Random.Range(skill.config.coolDownDefault, skill.config.rndCoolDownDefaultMax);
				}
				SkillCDManager.InitSkillCoolDown(aliveEntity.data, skill.id, myFloat, v.ToFloat() / 1000.ToFloat());
			}
		}
	}

	public void RefreshTransformParent()
	{
		if (BattleManager.IsInKiBoBattle())
		{
			AzurWorld.Instance.SetEntityAttachToNode(BindHandle, "[Node-BattleField]");
		}
	}

	public void StopIdleBehavior(bool isOn)
	{
		CommonValueTransmitArgs commonValueTransmitArgs = ClassManager.Get<CommonValueTransmitArgs>();
		commonValueTransmitArgs.SetBool(isOn);
		Transmit(ETransmitType.OperateIdleBehavior, commonValueTransmitArgs);
		commonValueTransmitArgs.Free();
	}

	private bool CheckSpatialSwitch(AliveEntity lastEntity, AliveEntity nextEntity)
	{
		if (!IsInBattleSwitchState())
		{
			CapsuleCollider capsuleCollider = lastEntity.characterMovement.collider as CapsuleCollider;
			CapsuleCollider capsuleCollider2 = nextEntity.characterMovement.collider as CapsuleCollider;
			FindPointCheckParam param = FindPointUtility.CreateFindPointParam(lastEntity.transform.position, lastEntity.transform.position, capsuleCollider, capsuleCollider2.center, capsuleCollider2.height, capsuleCollider.radius, nextEntity.data.characterControlProperty.waterDepth, (EColliderDefinitionType)nextEntity.data.collisionType, 0.1f, 5, lastEntity.transform.rotation, 1f, allowMTD: false);
			param.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
			return FindPointManager.StartFindPoint(param).status == FindPointManager.FindPointStatus.Succeed;
		}
		return true;
	}

	public void AddKiboArenaSystemUpdate()
	{
		foreach (BaseManualUpdateSystem kiboDuelOnlySystem in m_kiboDuelOnlySystems)
		{
			if (kiboDuelOnlySystem != null)
			{
				kiboDuelOnlySystem.IsNeedUpdate = true;
				AddDeltaTimeUpdateRoute(kiboDuelOnlySystem, kiboDuelOnlySystem);
			}
		}
	}

	public void RemoveKiboArenaSystemUpdate()
	{
		foreach (BaseManualUpdateSystem kiboDuelOnlySystem in m_kiboDuelOnlySystems)
		{
			if (kiboDuelOnlySystem != null)
			{
				kiboDuelOnlySystem.IsNeedUpdate = false;
				RemoveDeltaTimeUpdateRoute(kiboDuelOnlySystem);
			}
		}
	}

	public Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		if (iterationCount == 0)
		{
			return param.placePoint;
		}
		Vector3 vector = param.rotation * Vector3.forward * param.capsuleRadius;
		Vector3 vector2 = Quaternion.AngleAxis((float)iterationCount * 90f, Vector3.up) * vector;
		return param.startPoint + vector2;
	}

	protected override void AddService()
	{
	}

	protected override void InitService()
	{
		base.InitService();
	}
}
