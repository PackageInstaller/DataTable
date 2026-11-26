using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service;
using Gameplay.Modules.BigWorld;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Pathfinding.RVO;
using Protocal.Cs;
using SpaceNavigation;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveData : BaseData
{
	public Vector2 inputVector;

	public EventListHandler changePlayerNetworkStateHandler;

	private readonly EventListHandler<EEntityAliveState, EEntityAliveState> m_aliveStateChangeEvent = new EventListHandler<EEntityAliveState, EEntityAliveState>();

	private readonly EventListHandler<EFluentBehaviorType, EFluentBehaviorType> m_fluentBehaviorTypeChangeEvent = new EventListHandler<EFluentBehaviorType, EFluentBehaviorType>();

	private int shieldId;

	public string remoteSyncAnimStateName;

	public ulong UUID;

	public EPlayerNetworkState playerNetworkState;

	public bool IsBeKill;

	public bool isFading;

	protected List<BaseProperty> propertyList = new List<BaseProperty>();

	public virtual ElementProperty elementProperty { get; private set; }

	public SkillSyncInfo skillSyncInfo { get; private set; }

	public AliveProperty aliveProperty { get; private set; }

	public ControlProperty controlProperty { get; private set; }

	public ElementControlTagDecayProperty elementControlTagDecayProperty { get; private set; }

	public CharacterControlProperty characterControlProperty { get; private set; }

	public EEntityAliveState aliveState { get; private set; }

	public AIProperty aiProperty { get; private set; }

	public List<ElementSyncInfo> elementSyncList { get; private set; }

	public SkillProperty skillProperty { get; private set; }

	public KiboCatchProperty kiboCatchProperty { get; private set; }

	public DamageRecordProperty damageRecordProperty { get; private set; }

	public HitRecordProperty hitRecordProperty { get; private set; }

	public ConsumeRecordProperty consumeRecordProperty { get; private set; }

	public BloodDecayRecordProperty bloodDecayRecordProperty { get; private set; }

	public MoveProperty moveProperty { get; private set; }

	public SummonProperty summonProperty { get; private set; }

	public BanishProperty banishProperty { get; private set; }

	public WeaponProperty weaponProperty { get; private set; }

	public AccessoryProperty accessoryProperty { get; private set; }

	public KiBoCardProperty kiBoCardProperty { get; private set; }

	public CollectProperty collectProperty { get; private set; }

	public EFluentBehaviorType fluentBehaviorType { get; private set; }

	public bool OnMount { get; private set; }

	public bool canSwapCancel { get; private set; }

	public bool onWalk { get; set; }

	public virtual TDUnit unitConfig { get; private set; }

	public TDUnitProperty unitPropertyConfig { get; private set; }

	public EntityHandle owner { get; private set; }

	public int ownSkillId { get; private set; }

	public int ownSkillIndex { get; private set; }

	public RVOController RVOCtrl { get; private set; }

	public SpaceRVOAgent SpaceRVOAgent { get; private set; }

	public LoadPriority LoadPriority { get; private set; }

	public ulong source_pet_guid { get; set; }

	public SceneMode onlineMode => AzurWorld.Instance.OnlineMode;

	public bool isMainControl => playerNetworkState == EPlayerNetworkState.LocalControlled;

	public bool isLocalLogic => aliveProperty.isLocalLogic;

	public bool IsMute { get; private set; }

	public DoMoveProperty doMoveProperty { get; private set; }

	public bool IsInPopperPartyObserveState { get; private set; }

	public Dictionary<string, TransformData> positionRecord { get; private set; }

	public bool IsIgnorePause { get; set; }

	public event Action<ElementSyncInfo> elementAddHandler;

	public event Action<ElementSyncInfo> elementRemoveHandler;

	public event Action<string> playAudioHandler;

	public event Action<EElementCountChangedEvent, int> elementCountChangedHandler;

	public void SetPopperPartyObserveState(EntityHandle handle, bool isIn)
	{
		_ = EntityManager.ControllingHeroEntity;
		IsInPopperPartyObserveState = isIn;
	}

	public AliveData()
	{
		elementSyncList = new List<ElementSyncInfo>(1);
		positionRecord = new Dictionary<string, TransformData>(2);
		dataType = EDataType.Persistent;
		accessoryProperty = new AccessoryProperty();
		propertyList.Add(accessoryProperty);
		banishProperty = new BanishProperty();
		propertyList.Add(banishProperty);
		summonProperty = new SummonProperty();
		propertyList.Add(summonProperty);
		skillSyncInfo = new SkillSyncInfo();
		aliveProperty = new AliveProperty();
		propertyList.Add(aliveProperty);
		controlProperty = new ControlProperty();
		propertyList.Add(controlProperty);
		elementControlTagDecayProperty = new ElementControlTagDecayProperty();
		propertyList.Add(elementControlTagDecayProperty);
		characterControlProperty = new CharacterControlProperty();
		propertyList.Add(characterControlProperty);
		aiProperty = new AIProperty();
		propertyList.Add(aiProperty);
		skillProperty = new SkillProperty();
		propertyList.Add(skillProperty);
		damageRecordProperty = new DamageRecordProperty();
		propertyList.Add(damageRecordProperty);
		moveProperty = new MoveProperty();
		propertyList.Add(moveProperty);
		elementProperty = new ElementProperty();
		propertyList.Add(elementProperty);
		weaponProperty = new WeaponProperty();
		propertyList.Add(weaponProperty);
		collectProperty = new CollectProperty();
		propertyList.Add(collectProperty);
		IsBeKill = false;
		isFading = false;
		IsMute = false;
		changePlayerNetworkStateHandler = new EventListHandler();
		doMoveProperty = new DoMoveProperty();
		propertyList.Add(doMoveProperty);
		hitRecordProperty = new HitRecordProperty();
		propertyList.Add(hitRecordProperty);
		consumeRecordProperty = new ConsumeRecordProperty();
		propertyList.Add(consumeRecordProperty);
		bloodDecayRecordProperty = new BloodDecayRecordProperty();
		propertyList.Add(bloodDecayRecordProperty);
		kiBoCardProperty = new KiBoCardProperty();
		propertyList.Add(kiBoCardProperty);
		kiboCatchProperty = new KiboCatchProperty();
		propertyList.Add(kiboCatchProperty);
		canSwapCancel = false;
		LoadPriority = LoadPriority.High;
	}

	public override void SetEntityId(int entityId)
	{
		base.SetEntityId(entityId);
		controlProperty.SetEntityId(entityId);
	}

	public override void Init(int entityId)
	{
		base.Init(entityId);
		if (entityId != -1)
		{
			SetEntityId(entityId);
		}
		for (int i = 0; i < propertyList.Count; i++)
		{
			propertyList.get_Item(i).Initialize(this);
		}
	}

	public virtual void SetPlayerNetworkState(EPlayerNetworkState state)
	{
		EPlayerNetworkState ePlayerNetworkState = playerNetworkState;
		playerNetworkState = state;
		if (ePlayerNetworkState != playerNetworkState)
		{
			changePlayerNetworkStateHandler?.Invoke();
		}
		if (state == EPlayerNetworkState.RemoteControlled)
		{
			controlProperty.SetMovementDirectionType(EMovementDirectionType.RemoteControlled);
		}
	}

	public virtual Vector3 GetModelScale()
	{
		if (entityType == EEntityType.HomePet)
		{
			List<float> homePetModelScale = unitConfig.GetHomePetModelScale();
			return new Vector3(homePetModelScale.get_Item(0), homePetModelScale.get_Item(1), homePetModelScale.get_Item(2));
		}
		if (unitConfig == null)
		{
			return new Vector3(1f, 1f, 1f);
		}
		List<float> modelScale = unitConfig.GetModelScale();
		return new Vector3(modelScale.get_Item(0), modelScale.get_Item(1), modelScale.get_Item(2));
	}

	public void SetOwner(EntityHandle _owner)
	{
		if (_owner.entity is IndependentEntity independentEntity)
		{
			owner = independentEntity.data.owner;
		}
		else
		{
			owner = _owner;
		}
		IsBeKill = false;
	}

	public EntityHandle GetOwner()
	{
		EntityHandle entityHandle = ((owner?.GetEntity<AliveEntity>()?.data?.GetOwner() != null) ? owner.GetEntity<AliveEntity>().data.GetOwner() : owner);
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return null;
		}
		return entityHandle;
	}

	public void SetIsLocalLogic(bool flag)
	{
		aliveProperty.SetIsLocalLogic(flag);
	}

	public void SetOwnSkillId(int _skillId)
	{
		ownSkillId = _skillId;
	}

	public void SetOwnSkillIndex(int _skillIndex)
	{
		ownSkillIndex = _skillIndex;
	}

	public void SetUnitConfig(TDUnit _unitConfig)
	{
		unitConfig = _unitConfig;
	}

	public void SetUnitPropertyConfig(TDUnitProperty _unitPropertyConfig)
	{
		unitPropertyConfig = _unitPropertyConfig;
	}

	public void SetAllPropertyValue(Dictionary<int, BattlePropertyData> battleProperty)
	{
		if (battleProperty != null)
		{
			aliveProperty.SetBaseAttribute(battleProperty);
			aliveProperty.SetHp(aliveProperty.GetBattlePropertyCurrentValue(5), fromServer: true);
			aliveProperty.SetWeaknessPoint(aliveProperty.GetBattlePropertyCurrentValue(201));
		}
	}

	public void SetAllBasePropertyValue(Dictionary<int, AttrInfo> baseAttritube, bool isLocal = false, bool serverSync = false)
	{
		foreach (KeyValuePair<int, TDBattleInfo> item in TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance())
		{
			TDBattleInfo value = item.Value;
			if (!baseAttritube.ContainsKey(value.attrVal) && value.attrDefault != -10000)
			{
				baseAttritube.Add(value.attrVal, new AttrInfo
				{
					id = value.attrVal,
					baseValue = value.attrDefault,
					extraValue = 0f,
					percent = 0f
				});
			}
		}
		if (baseAttritube.ContainsKey(5))
		{
			AttrInfo value2 = baseAttritube.get_Item(5);
			value2.baseValue = (long)value2.baseValue;
			baseAttritube.set_Item(5, value2);
		}
		aliveProperty.SetBaseAttribute(baseAttritube);
		if (serverSync)
		{
			return;
		}
		EntitySyncBlock syncBlock;
		if (Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator || Macro.IsKiboRingSimulator || isLocalLogic)
		{
			aliveProperty.SetHp(aliveProperty.GetBattlePropertyCurrentValue(5), fromServer: true);
		}
		else if (AzurWorld.service.entity.TryGetEntitySyncBlock(UUID, out syncBlock))
		{
			if (syncBlock.GetHp(out var _hp))
			{
				aliveProperty.SetHp(_hp, fromServer: true);
			}
			else
			{
				aliveProperty.SetHp(aliveProperty.maxHp, fromServer: true);
			}
		}
		else
		{
			aliveProperty.SetHp(aliveProperty.maxHp, fromServer: true);
		}
		aiProperty.SetTimerStartPosition(TimeManager.globalTime.ToFloat());
	}

	public void InvokeElementCountChangedHandle(EElementCountChangedEvent type, int cnt)
	{
		elementCountChangedHandler?.Invoke(type, cnt);
	}

	public void AddElementCountChangedHandle(Action<EElementCountChangedEvent, int> handle)
	{
		elementCountChangedHandler += handle;
	}

	public void RemoveElementCountChangedHandle(Action<EElementCountChangedEvent, int> handle)
	{
		elementCountChangedHandler -= handle;
	}

	public void AddElementSyncInfo(ElementSyncInfo data)
	{
		elementSyncList.Add(data);
		elementAddHandler?.Invoke(data);
	}

	public void RemoveElementSyncInfo(ElementSyncInfo data)
	{
		elementRemoveHandler?.Invoke(data);
		for (int i = 0; i < elementSyncList.Count; i++)
		{
			if (elementSyncList.get_Item(i).elementTempId == data.elementTempId)
			{
				elementSyncList.RemoveAt(i);
				i--;
			}
		}
	}

	public void RegisterAliveStateChangeEvent(Action<EEntityAliveState, EEntityAliveState> action)
	{
		m_aliveStateChangeEvent.Add(action);
	}

	public void RemoveAliveStateChangeEvent(Action<EEntityAliveState, EEntityAliveState> action)
	{
		m_aliveStateChangeEvent.Remove(action);
	}

	public void RegisterFluentBehaviorTypeChangeEvent(Action<EFluentBehaviorType, EFluentBehaviorType> action)
	{
		m_fluentBehaviorTypeChangeEvent.Add(action);
	}

	public void RemoveFluentBehaviorTypeChangeEvent(Action<EFluentBehaviorType, EFluentBehaviorType> action)
	{
		m_fluentBehaviorTypeChangeEvent.Remove(action);
	}

	public void SetFluentBehaviorType(EFluentBehaviorType _fluentBehaviorType)
	{
		EFluentBehaviorType eFluentBehaviorType = fluentBehaviorType;
		fluentBehaviorType = _fluentBehaviorType;
		if (eFluentBehaviorType != _fluentBehaviorType)
		{
			m_fluentBehaviorTypeChangeEvent.Invoke(eFluentBehaviorType, _fluentBehaviorType);
		}
	}

	public void SetAliveState(EEntityAliveState state)
	{
		EEntityAliveState eEntityAliveState = aliveState;
		aliveState = state;
		if (eEntityAliveState != state)
		{
			m_aliveStateChangeEvent.Invoke(eEntityAliveState, state);
		}
	}

	public void SetOnMount(bool onMount)
	{
		OnMount = onMount;
	}

	public void SetCanSwapCancel(bool canSwapCancel)
	{
		this.canSwapCancel = canSwapCancel;
	}

	public void SetIsMute(bool isMute)
	{
		IsMute = isMute;
	}

	public int GetShieldId()
	{
		if (shieldId >= int.MaxValue)
		{
			shieldId = 1;
		}
		shieldId++;
		return shieldId;
	}

	public void SetRVOController(RVOController rvoController, SpaceRVOAgent spaceRvoAgent)
	{
		RVOCtrl = rvoController;
		SpaceRVOAgent = spaceRvoAgent;
	}

	public void SetLoadPriority(LoadPriority loadPriority)
	{
		LoadPriority = loadPriority;
	}

	public EEntityBackgroundState GetBackgroundState()
	{
		if (controlProperty.background)
		{
			return EEntityBackgroundState.Background;
		}
		if (entityType == EEntityType.Hero && EntityManager.ControllingEntity?.entity.data.entityId != entityId)
		{
			return EEntityBackgroundState.Uncontrolled;
		}
		return EEntityBackgroundState.Controlling;
	}

	public void InvokePlayAudioHandler(string path)
	{
		playAudioHandler?.Invoke(path);
	}

	public virtual void OnSyncServerData(BaseServerData serverData)
	{
	}

	public virtual void OnSyncServerData(ESyncServerDataType syncServerDataType, BaseServerData serverData)
	{
		if (syncServerDataType == ESyncServerDataType.HP)
		{
			aliveProperty.SetHp(serverData.hp, fromServer: true);
		}
	}

	public override void OnReset()
	{
		skillSyncInfo.OnReset();
		remoteSyncAnimStateName = null;
		for (int i = 0; i < propertyList.Count; i++)
		{
			propertyList.get_Item(i).OnReset();
		}
		elementCountChangedHandler = null;
		elementAddHandler = null;
		elementRemoveHandler = null;
		playAudioHandler = null;
		m_aliveStateChangeEvent.Clear();
		m_fluentBehaviorTypeChangeEvent.Clear();
		base.OnReset();
		fluentBehaviorType = EFluentBehaviorType.None;
		unitPropertyConfig = default;
		onWalk = false;
		unitConfig = default;
		bornPos = Vector3.zero;
		bornRot = Quaternion.identity;
		source_pet_guid = 0uL;
		canSwapCancel = false;
		IsBeKill = false;
		if ((bool)(UnityEngine.Object)(object)RVOCtrl)
		{
			((Component)(object)RVOCtrl).gameObject.SetActive(value: false);
			RVOCtrl = null;
			SpaceRVOAgent = null;
		}
		isFading = false;
		IsMute = false;
		playerNetworkState = EPlayerNetworkState.LocalControlled;
		UUID = 0uL;
		aliveState = EEntityAliveState.Alive;
		IsIgnorePause = false;
		LoadPriority = LoadPriority.High;
		inputVector = Vector2.zero;
		changePlayerNetworkStateHandler.Clear();
		OnMount = false;
		owner = null;
		ownSkillId = 0;
		ownSkillIndex = 0;
		elementSyncList.Clear();
		IsInPopperPartyObserveState = false;
		shieldId = 0;
		positionRecord.Clear();
	}

	public override void OnReborn()
	{
		skillSyncInfo.OnReset();
		for (int i = 0; i < propertyList.Count; i++)
		{
			propertyList.get_Item(i).OnReset();
		}
		elementCountChangedHandler = null;
		elementAddHandler = null;
		elementRemoveHandler = null;
		playAudioHandler = null;
		m_aliveStateChangeEvent.Clear();
		m_fluentBehaviorTypeChangeEvent.Clear();
		base.OnReset();
		fluentBehaviorType = EFluentBehaviorType.None;
		unitPropertyConfig = default;
		onWalk = false;
		unitConfig = default;
		canSwapCancel = false;
		IsBeKill = false;
		if ((bool)(UnityEngine.Object)(object)RVOCtrl)
		{
			((Component)(object)RVOCtrl).gameObject.SetActive(value: false);
			RVOCtrl = null;
			SpaceRVOAgent = null;
		}
		isFading = false;
		playerNetworkState = EPlayerNetworkState.LocalControlled;
	}

	public void SyncServerBaseData(Dictionary<int, AttrInfo> d)
	{
		SetAllBasePropertyValue(d, isLocal: false, serverSync: true);
	}

	private static bool IsMultiDungeonAllTeamDead()
	{
		SceneProxy sceneProxy = AzurWorld.proxyCenter?.curProxy;
		if (sceneProxy == null || sceneProxy.proxyType != EWorldType.MultiDungeon)
		{
			return false;
		}
		if (AzurWorld.MultipleDungeonMgr != null)
		{
			return AzurWorld.MultipleDungeonMgr.isAllTeamDead;
		}
		return false;
	}

	public void SyncServerBaseData(EntitySyncBlock syncBlock)
	{
		using (new ProfilerScopeName("EntitySyncHpSp"))
		{
			if (syncBlock.GetHp(out var _hp))
			{
				aliveProperty.SetHp(_hp, fromServer: true);
			}
			if (syncBlock.GetSp(out var _sp))
			{
				aliveProperty.SetSp(_sp, fromServer: true);
			}
			aliveProperty.RescueVal = syncBlock.rescueVal;
		}
		if (syncBlock.aliveState == AliveStateType.ASTAlive)
		{
			if (aliveState == EEntityAliveState.OverHurt)
			{
				if (IsMultiDungeonAllTeamDead())
				{
					return;
				}
				EntityManager.TriggerRevive(entityId);
				using (new ProfilerScopeName("EntityAliveStateChange"))
				{
					EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.EntityAliveStateChange, VarList.Get() < UUID < (int)syncBlock.aliveState);
				}
			}
			else if (aliveState == EEntityAliveState.Dead || aliveState == EEntityAliveState.Dying)
			{
				if (IsMultiDungeonAllTeamDead())
				{
					return;
				}
				using (new ProfilerScopeName("EntityRecreate"))
				{
					if (entityType == EEntityType.Hero || entityType == EEntityType.Mount || entityType == EEntityType.Pet)
					{
						PlayerEntity playerEntity = EntityManager.GetPlayer(playerId)?.GetEntity<PlayerEntity>();
						if (playerEntity != null)
						{
							if (playerEntity.data.UUID == AzurWorld.playerMgr.myPlayerId)
							{
								Action action = null;
								HeroEntity heroEntity = EntityManager.GetAliveEntityByUUIDFast(UUID)?.GetEntity<HeroEntity>();
								if (heroEntity != null)
								{
									List<int> heroGradeElementIds = heroEntity.data.elementProperty.GetElementIdsByTag(EElementTag.HeroGrade);
									ulong heroGuid = UUID;
									if (heroGradeElementIds != null)
									{
										action = () =>
										{
											EntityHandle aliveEntityByUUIDFast2 = EntityManager.GetAliveEntityByUUIDFast(heroGuid);
											if (aliveEntityByUUIDFast2 == null)
											{
												return;
											}
											foreach (int item in heroGradeElementIds)
											{
												ConfigObject element = SkillConfigManager.GetElement(item);
												CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
												{
													skillVerifyType = SkillVerifyType.SkillVerifyTypeHeroGrade,
													source_id = 15L,
													opTime = (ulong)TimeUtility.NowMillisecond
												};
												IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
												element2?.SetExecutor(aliveEntityByUUIDFast2, aliveEntityByUUIDFast2, aliveEntityByUUIDFast2);
												element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
												aliveEntityByUUIDFast2.entity.Execute(element2);
											}
										};
									}
									Action prevAction = action;
									ulong reviveHeroGuid = UUID;
									action = () =>
									{
										prevAction?.Invoke();
										if (EntityManager.GetAliveEntityByUUIDFast(reviveHeroGuid) != null && BattleManager.IsInBattle(EntityManager.MainPlayer))
										{
											(AzurWorld.playerMgr.myPlayerData.GetFormationHero(reviveHeroGuid)?.GetPetEntity())?.GetEntity<PetEntity>()?.EnterBattle();
										}
									};
								}
								SetAliveState(EEntityAliveState.Reborn);
								AzurWorld.playerMgr.myPlayerUnitAdapter?.RecreateFormationEntity(UUID, 0uL, action);
							}
							else
							{
								SetAliveState(EEntityAliveState.Alive);
							}
						}
					}
				}
				using (new ProfilerScopeName("EntityAliveStateChange"))
				{
					EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.EntityAliveStateChange, VarList.Get() < UUID < (int)syncBlock.aliveState);
				}
			}
			else if (aliveState == EEntityAliveState.Reborn && entityType == EEntityType.Pet)
			{
				SetAliveState(EEntityAliveState.Alive);
				PetEntity petEntity = EntityManager.GetEntity(entityId)?.GetEntity<PetEntity>();
				if (petEntity != null)
				{
					if (petEntity.data.heroEntity == EntityManager.ControllingHeroEntity)
					{
						using FluentBehaviorArgs fluentBehaviorArgs = ClassManager.Get<FluentBehaviorArgs>();
						fluentBehaviorArgs.behaviorType = EFluentBehaviorType.Reborn;
						petEntity.Transmit(ETransmitType.FluentBehavior, fluentBehaviorArgs);
					}
					else
					{
						GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
						graduallyFadeArgs.duration = 0f;
						graduallyFadeArgs.visible = true;
						petEntity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
						ClassManager.Free(graduallyFadeArgs);
					}
					petEntity.OnReborn();
				}
			}
			if (syncBlock.GetHp(out var _hp2) && _hp2 <= 0)
			{
				string name = configName;
				if (transform != null && transform.gameObject != null)
				{
					name = transform.gameObject.name;
				}
				MJLog.LogError("Entity血量为0，但是状态为存活状态  UUID{0} Name{1}", UUID, name, ELogModule.Entity);
			}
		}
		else if (syncBlock.aliveState == AliveStateType.ASTDead)
		{
			if (aliveState != EEntityAliveState.Dying && aliveState != EEntityAliveState.Dead && aliveState != EEntityAliveState.Reborn)
			{
				AliveEntity entity = EntityManager.GetAliveEntity(entityId).GetEntity<AliveEntity>();
				EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(syncBlock.killerUID);
				if (aliveEntityByUUIDFast != null && aliveEntityByUUIDFast.GetEntity<AliveEntity>() != null)
				{
					entity.data.IsBeKill = true;
					entity.data.damageRecordProperty.latestAttacker = aliveEntityByUUIDFast;
				}
				ServiceProxy.Instance.Get<DamageService>().TriggerKillEvent(EntityManager.GetAliveEntity(entityId));
				EntityManager.TriggerDead(entityId);
				using (new ProfilerScopeName("EntityAliveStateChange"))
				{
					EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.EntityAliveStateChange, VarList.Get() < UUID < (int)syncBlock.aliveState);
				}
			}
		}
		else
		{
			if (syncBlock.aliveState != AliveStateType.ASTOverHurt)
			{
				return;
			}
			if (aliveState == EEntityAliveState.Alive)
			{
				EntityManager.TriggerOverHurt(entityId);
				using (new ProfilerScopeName("EntityAliveStateChange"))
				{
					EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.EntityAliveStateChange, VarList.Get() < UUID < (int)syncBlock.aliveState);
				}
			}
			animator.SetBool(AnimParamHash.OverHurt, value: true);
		}
	}

	public void SetPositionRecord(string key, Vector3 pos, Quaternion rot)
	{
		if (positionRecord.TryGetValue(key, out var value))
		{
			value.localPosition = pos;
			value.localRotation = rot;
		}
		else
		{
			positionRecord.Add(key, new TransformData(pos, rot, Vector3.one));
		}
	}

	public void CopyPositionRecord(Dictionary<string, TransformData> record)
	{
		foreach (KeyValuePair<string, TransformData> item in record)
		{
			positionRecord.set_Item(item.Key, item.Value.DeepCopy());
		}
	}
}
