#define LOG_WARNING
#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

public class CombatActorMonster : CombatBasePawnActor, ITeamAgentGetter
{
	public delegate void DestroyDelegate();

	private MonsterInfoComponent m_InfoComponent;

	public DestroyDelegate OnDestroyEventHandler;

	private bool m_DelayDestroying;

	protected float OnCombatingSendEventInterval = 5f;

	protected float OnCombatingSendEventTime;

	protected float m_DestroyDelay = 4f;

	protected int BrainRecoverCount;

	private Dictionary<string, int> ColliderNameToIdMap;

	private AIPerceptionListenerHandler _listenerHandler;

	private StatusEffectHandler _statusEffectHandler;

	private NamedIDUint<AISenseIDCounter> m_HearingSenseID;

	private NamedIDUint<AISenseIDCounter> m_DamageSenseID;

	private NamedIDUint<AISenseIDCounter> m_SightSenseID;

	public MonsterInfoComponent InfoComponent => m_InfoComponent;

	public IController? Controller => AttachedEntityActor as IController;

	public INavigationAgent? Agent => AttachedEntityActor as INavigationAgent;

	public IAISkillCaster? SkillCaster => AttachedEntityActor as IAISkillCaster;

	public IBrain? Brain => (AttachedEntityActor as IBrainGetter)?.GetIBrain();

	protected ICharacterControllerProxy controllerProxy => AttachedWorld.GetEntityActor<IEntityActor>(AttachedEntity) as ICharacterControllerProxy;

	private void OnCombatStateChange(AICombatSate oldState, AICombatSate newState)
	{
		_ = AttachedEntityActor;
		if ((uint)newState > 2u)
		{
			_ = newState - 3;
			_ = 2;
		}
	}

	public void DefaultUpdateCombatStateFunc()
	{
		AICombatComponent component = AttachedEntity.GetComponent<AICombatComponent, Game>();
		AIPerceptionListenerComponent component2 = AttachedEntity.GetComponent<AIPerceptionListenerComponent, Game>();
		if (component2 != null && component2.HasGlobalSense())
		{
			component.DesiredCombatState = AICombatSate.Combat;
			return;
		}
		AIReplicationStateComponent component3 = AttachedEntity.GetComponent<AIReplicationStateComponent, Game>();
		if (component3.CurrentTargetEntityId != 0 && component3.CurrentCombatState == AICombatSate.Combat)
		{
			MonsterInfoComponent component4 = AttachedEntity.GetComponent<MonsterInfoComponent, Game>();
			INavigationAgent navigationAgent = AttachedEntity.GetEntityActor<IEntityActor>() as INavigationAgent;
			ITransformView transformView = AttachedEntity.GetEntityActor<IEntityActor>() as ITransformView;
			if (component4 != null && component4.HasInitialized && navigationAgent != null && transformView != null)
			{
				float num = math.distance(transformView.GetPosition(), component4.SpawnInfo.SpawnPos);
				if (component.EnterCombatGuardDistance > 0f && num >= component.EnterCombatGuardDistance)
				{
					component.DesiredCombatState = AICombatSate.Guard;
					AICombatUtility.SetGaugeValue(component, component3, component.CombatGauge - 1f);
					return;
				}
			}
		}
		if (component3.CurrentGauge >= component.CombatGauge)
		{
			component.DesiredCombatState = AICombatSate.Combat;
		}
		else if (component3.CurrentGauge >= component.ReadyGauge)
		{
			switch (component.PreCombatState)
			{
			case AICombatSate.None:
			case AICombatSate.Idle:
			case AICombatSate.Investigation:
			case AICombatSate.Ready:
				component.DesiredCombatState = AICombatSate.Ready;
				break;
			case AICombatSate.Guard:
			case AICombatSate.Combat:
				component.DesiredCombatState = AICombatSate.Guard;
				break;
			}
		}
		else
		{
			switch (component.PreCombatState)
			{
			case AICombatSate.None:
			case AICombatSate.Idle:
			case AICombatSate.Investigation:
			case AICombatSate.Ready:
				component.DesiredCombatState = ((!component.ShouldInvestigationWhenIdle) ? AICombatSate.Idle : AICombatSate.Investigation);
				break;
			case AICombatSate.Guard:
			case AICombatSate.Combat:
				component.DesiredCombatState = AICombatSate.Guard;
				break;
			}
		}
	}

	private void OnCombatingCall()
	{
		AttachedEntity.GetComponent<AICombatComponent>();
		Brain?.SendEvent(AIEventUtils.GetEventString(EAIEvent.AICombat));
		if (OnCombatingSendEventTime <= 0f)
		{
			OnCombatingSendEventTime = OnCombatingSendEventInterval;
		}
	}

	private void CheckDerivedCombat()
	{
		MonsterInfoComponent component = AttachedEntity.GetComponent<MonsterInfoComponent>();
		AttachedEntity.GetComponent<AICombatComponent>();
		if (!component.SpawnInfo.DeriveCombat)
		{
			return;
		}
		if (component != null && component.HasInitialized)
		{
			float inMaxRange = AIViewUtility.GetEyeHeight(AttachedEntity) + 0.1f;
			List<Entity> allMonsterList = CollectionPool<List<Entity>, Entity>.Get();
			GamePlayStaticUtils.GetAllEnemy(AttachedWorld, ref allMonsterList);
			bool flag = false;
			foreach (Entity item in allMonsterList)
			{
				if (item == null || !AICombatUtility.IsCombatState(AttachedWorld, item.ID))
				{
					continue;
				}
				AIReplicationStateComponent component2 = item.GetComponent<AIReplicationStateComponent>();
				if (component2 != null)
				{
					Entity entity = AttachedWorld.GetEntity(component2.CurrentTargetEntityId);
					if (entity != null)
					{
						AISenseUtility.ReportNoiseEvent(AttachedWorld, entity.ID, GetLogicPos(), entity.ID, 1f, inMaxRange, forceIgnoreHearRange: true);
						flag = true;
						break;
					}
					Log.Warning($"[AI][Monster]EntityId:{AttachedEntity.ID} 怪物继承仇恨时，无法获得合法的目标GameObject,目标EntityId:{component2.CurrentTargetEntityId}");
				}
			}
			if (!flag)
			{
				List<Entity> allPlayerEntity = CollectionPool<List<Entity>, Entity>.Get();
				GamePlayStaticUtils.ServerGetAllPlayerEntity(AttachedWorld, ref allPlayerEntity);
				bool flag2 = false;
				foreach (Entity item2 in allPlayerEntity)
				{
					if (item2 != null)
					{
						PlayerCurrentRoleComponent component3 = item2.GetComponent<PlayerCurrentRoleComponent>();
						AISenseUtility.ReportNoiseEvent(AttachedWorld, component3.CurrentRoleEntityId, GetLogicPos(), component3.CurrentRoleEntityId, 1f, inMaxRange, forceIgnoreHearRange: true);
						flag2 = true;
						break;
					}
				}
				allPlayerEntity.Clear();
				CollectionPool<List<Entity>, Entity>.Release(allPlayerEntity);
			}
			allMonsterList.Clear();
			CollectionPool<List<Entity>, Entity>.Release(allMonsterList);
		}
		else
		{
			Log.Error("[AI][Monster] MonsterInfoComponent为空或者初始化失败，无法继承战斗");
		}
	}

	public override int GetKillScore()
	{
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(AttachedWorld);
		if (curModeConfigData != null)
		{
			MonsterInfoComponent component = AttachedEntity.GetComponent<MonsterInfoComponent>();
			return (GameModeUtils.IsPVEMode(AttachedWorld) ? component.InstanceInfo.PveTeamScore : component.InstanceInfo.Exp) * curModeConfigData.MatchCampScoreMultiple[1];
		}
		return 0;
	}

	public override int GetKillCoinScore(bool _fullScore = true)
	{
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(AttachedWorld);
		if (curModeConfigData != null)
		{
			int exp = AttachedEntity.GetComponent<MonsterInfoComponent>().InstanceInfo.Exp;
			if (!_fullScore)
			{
				return exp;
			}
			return exp * curModeConfigData.MatchCampScoreMultiple[1];
		}
		return 0;
	}

	public override int GetAssCoinScore()
	{
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(AttachedWorld);
		if (curModeConfigData != null)
		{
			return AttachedEntity.GetComponent<MonsterInfoComponent>().InstanceInfo.Exp * curModeConfigData.MatchCampScoreMultiple[1];
		}
		return 0;
	}

	public override int GetKillBossProgress()
	{
		if (!GameModeUtils.IsPVEMode(AttachedWorld))
		{
			return 0;
		}
		return AttachedEntity.GetComponent<MonsterInfoComponent>().InstanceInfo.BossProgress;
	}

	protected override void ApplyHealthDependentLimbDestruction(World world)
	{
		if (!IsExtraWithNormalModeAvailable(world))
		{
			return;
		}
		MonsterInfoComponent component = AttachedEntity.GetComponent<MonsterInfoComponent>();
		if (component.BaseProperty.HealthThresholds.Count <= 0 || component.HealthThresholdIndex >= component.BaseProperty.HealthThresholds.Count || component.BaseProperty.DestructionProbabilities.Count <= 0)
		{
			return;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, AttachedEntity.ID, EPropertyEnum.MaxHealth);
		float num = GamePlayStaticUtils.GetFinalPropertyValue(world, AttachedEntity.ID, EPropertyEnum.Health) / finalPropertyValue * 1000f;
		bool flag = false;
		for (int num2 = component.BaseProperty.HealthThresholds.Count - 1; num2 >= 0; num2--)
		{
			if (component.HealthThresholdIndex < num2 + 1 && num <= (float)component.BaseProperty.HealthThresholds[num2])
			{
				component.HealthThresholdIndex = num2 + 1;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		int num3 = 0;
		foreach (int value in component.BaseProperty.DestructionProbabilities.Values)
		{
			num3 += value;
		}
		uint seed = (uint)world.CommandFrameTime + (uint)(int)DateTime.Now.Ticks;
		int num4 = new CSnap.Math.Random(seed).NextInt(num3);
		int num5 = 0;
		int num6 = 0;
		List<int> list = component.BaseProperty.DestructionProbabilities.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			int num7 = list[i];
			num6 += component.BaseProperty.DestructionProbabilities[num7];
			if (num4 < num6)
			{
				num5 = num7;
				break;
			}
		}
		if (num5 != 0 && HitTypeMask.TryGetBodyPartStruct((EFireColliderHardness)(1 << num5), out var bodyPartStruct))
		{
			PropertyComponent component2 = AttachedEntity.GetComponent<PropertyComponent, Game>();
			if (component2.PropertyDictionary.ContainsKey(bodyPartStruct.HealthProperty))
			{
				component2.OverridePropertyOriginValue(AttachedWorld, bodyPartStruct.HealthProperty, 0f);
			}
		}
	}

	public bool IsExtraWithNormalModeAvailable(World world)
	{
		PropertyComponent component = AttachedEntity.GetComponent<PropertyComponent, Game>();
		if (component == null)
		{
			return false;
		}
		MonsterInfoComponent component2 = AttachedEntity.GetComponent<MonsterInfoComponent>();
		if (component2 == null)
		{
			return false;
		}
		if (component2.TypeInfo.MonsterFormMask < 0)
		{
			return false;
		}
		if (component.PropertyDictionary.ContainsKey(EPropertyEnum.ExtraHealth) && GamePlayStaticUtils.GetFinalPropertyValue(world, AttachedEntity.ID, EPropertyEnum.ExtraHealth) > 0f)
		{
			return true;
		}
		for (int i = 0; i < HitTypeMask.SpecificParts.Length - 1; i++)
		{
			if (HitTypeMask.TryGetBodyPartStruct(HitTypeMask.SpecificParts[i], out var bodyPartStruct) && component.PropertyDictionary.ContainsKey(bodyPartStruct.HealthProperty) && GamePlayStaticUtils.GetFinalPropertyValue(world, AttachedEntity.ID, bodyPartStruct.HealthProperty) <= 0f)
			{
				return false;
			}
		}
		return true;
	}

	public CombatActorMonster(World world, Entity attachEntity)
		: base(world, attachEntity)
	{
		_listenerHandler = new AIPerceptionListenerHandler();
	}

	public override bool CanBeForceMoved()
	{
		if (PawnUtil.IsMinion(AttachedEntity))
		{
			return false;
		}
		return base.CanBeForceMoved();
	}

	public override void OnBeforeInitialize(params object[] args)
	{
		base.OnBeforeInitialize(args);
		BrainRecoverCount = 0;
		m_DelayDestroying = false;
		InitializeProperty();
		_statusEffectHandler = CommonObjectPool.Instance().GetOneObject<StatusEffectHandler>();
		_statusEffectHandler.Initialize(AttachedWorld, AttachedEntity);
		m_InfoComponent = AttachedEntity.GetComponent<MonsterInfoComponent, Game>();
		InitGameStatis(m_InfoComponent);
		InitBattleFSM();
		OnInitTurret();
	}

	public override void OnInitialize(params object[] args)
	{
		base.OnInitialize(args);
		AttachedEntity.GetComponent<MonsterInstanceIdComponent>();
		AttachedWorld.GetSingletonComponent<MonsterInstanceComponent>().MonsterSet.Add(AttachedEntity.ID);
		if (AttachedWorld.IsRunningClient())
		{
			AttachedEntity.GetComponent<AISpecialNavigationComponent>()?.OnRep_SpecialPathType.AddOnRepListener(OnSpecialPathNotify);
		}
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			InitializePassiveSkill();
			InitAsAIPerceptionSource();
			InitAICombatEvents();
			DefaultUpdateCombatStateFunc();
			InitializeFlowAddPassiveSkill();
			OnDestroyEventHandler = (DestroyDelegate)Delegate.Combine(OnDestroyEventHandler, new DestroyDelegate(OnDestroyCall));
			CheckDerivedCombat();
			BroadcastInitialize();
			if (AttachedEntity.HasTag(1024))
			{
				BindMinionToMaster();
			}
		}
		else
		{
			InitializePassiveSkill_Client();
		}
	}

	private void InitBattleFSM()
	{
		AIBattleFsmComponent component = AttachedEntity.GetComponent<AIBattleFsmComponent, Game>();
		OnRepBattleFsmStateChanged(99, component.CurrentState);
		component.OnRep_CurrentState.AddOnRepListener(OnRepBattleFsmStateChanged);
	}

	private void InitAICombatEvents()
	{
		OnCombatingSendEventInterval = 0f;
		AICombatComponent component = AttachedEntity.GetComponent<AICombatComponent, Game>();
		AIReplicationStateComponent component2 = AttachedEntity.GetComponent<AIReplicationStateComponent, Game>();
		component.IsListeningSenseInfo = true;
		component.OnCombatStateChange = (AICombatComponent.OnCombatStateUpdateInfoDelegate)Delegate.Combine(component.OnCombatStateChange, new AICombatComponent.OnCombatStateUpdateInfoDelegate(OnCombatStateChange));
		AIPerceptionComponent component3 = AttachedEntity.GetComponent<AIPerceptionComponent, Game>();
		component3.OnSourcePerceptionInfoUpdatedDelegate = (Action<AIPerceptionComponent, AIPerceptionUpdateInfo>)Delegate.Combine(component3.OnSourcePerceptionInfoUpdatedDelegate, new Action<AIPerceptionComponent, AIPerceptionUpdateInfo>(OnPerceptionInfoUpdate));
		AttachedEntity.GetComponent<StatusEffectComponent>()?.RegisterOnStatusChangeEvent(OnStatusChange);
		AICombatComponent component4 = AttachedEntity.GetComponent<AICombatComponent>();
		AttachedEntity.GetComponent<PropertyComponent>().RegisterOnValueChangeEvent(EPropertyEnum.AISkillCoolDownReductRate, MonsterSkillCoolDownChange);
		if (Brain != null)
		{
			Brain.OnEventReceived += OnBrainEventReceived;
			if (component4 != null)
			{
				component4.UpdateIdle = (AICombatComponent.OnCombatStateUpdateDelegate)Delegate.Combine(component4.UpdateIdle, new AICombatComponent.OnCombatStateUpdateDelegate(UpdateIdle));
				component4.UpdateReady = (AICombatComponent.OnCombatStateUpdateDelegate)Delegate.Combine(component4.UpdateReady, new AICombatComponent.OnCombatStateUpdateDelegate(UpdateReady));
				component4.UpdateCombat = (AICombatComponent.OnCombatStateUpdateDelegate)Delegate.Combine(component4.UpdateCombat, new AICombatComponent.OnCombatStateUpdateDelegate(OnCombatingCall));
				component4.UpdateCombatGuard = (AICombatComponent.OnCombatStateUpdateDelegate)Delegate.Combine(component4.UpdateCombatGuard, new AICombatComponent.OnCombatStateUpdateDelegate(UpdateGuardCall));
				component4.OnEnterCombat = (AICombatComponent.OnCombatStateUpdateInfoDelegate)Delegate.Combine(component4.OnEnterCombat, new AICombatComponent.OnCombatStateUpdateInfoDelegate(OnEnterCombatCall));
				component4.OnExitCombat = (AICombatComponent.OnCombatStateUpdateInfoDelegate)Delegate.Combine(component4.OnExitCombat, new AICombatComponent.OnCombatStateUpdateInfoDelegate(OnExitCombatCall));
				component4.OnEnterCombatGuard = (AICombatComponent.OnCombatStateUpdateInfoDelegate)Delegate.Combine(component4.OnEnterCombatGuard, new AICombatComponent.OnCombatStateUpdateInfoDelegate(OnEnterCombatGuardCall));
			}
		}
		AICombatUtility.SetCombatState(AttachedWorld, component, component2, component.DesiredCombatState);
	}

	private void OnSpecialPathNotify(ENavigationSpecialPathType oldvalue, ENavigationSpecialPathType newvalue)
	{
		AISpecialNavigationComponent component = AttachedEntity.GetComponent<AISpecialNavigationComponent>();
		if (component.Duration != 0f && AttachedEntityActor is INavigationAnimProxy navigationAnimProxy)
		{
			navigationAnimProxy.TraverseSpecialPath(component);
		}
	}

	private void UpdateIdle()
	{
		Brain?.SendEvent(AIEventUtils.GetEventString(EAIEvent.AIIdle));
	}

	private void UpdateReady()
	{
		Brain?.SendEvent(AIEventUtils.GetEventString(EAIEvent.AIReady));
	}

	private void UpdateGuardCall()
	{
		Brain?.SendEvent(AIEventUtils.GetEventString(EAIEvent.AICombatGuard));
	}

	public void UpdateMasterTarget()
	{
		Brain?.SendEvent(AIEventUtils.GetEventString(EAIEvent.AIOwnerTarget));
	}

	private void OnEnterCombatGuardCall(AICombatSate oldState, AICombatSate newState)
	{
		AICombatComponent component = AttachedEntity.GetComponent<AICombatComponent>();
		AIPerceptionUtility.ForgetAll(AttachedEntity);
		_ = component.SenseSourceList;
	}

	private void OnEnterCombatCall(AICombatSate oldState, AICombatSate newState)
	{
		AttachedWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(1015u, AttachedEntity.ID);
	}

	private void OnExitCombatCall(AICombatSate oldState, AICombatSate newState)
	{
		AttachedWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(1016u, AttachedEntity.ID);
	}

	private void BroadcastInitialize()
	{
		MonsterInfoComponent component = AttachedEntity.GetComponent<MonsterInfoComponent>();
		IMessageSystem service = AttachedWorld.GetService<IMessageSystem>("MessageService");
		service.DoBroadCast(1001u, AttachedEntity.ID, component.SpawnInfo.SpawnEventName, component.SpawnInfo.MonsterInstanceId);
		service.DoBroadCast(1002u, AttachedEntity.ID);
	}

	private void TryRecoverBrain()
	{
		BrainRecoverCount = math.max(0, --BrainRecoverCount);
		if (BrainRecoverCount <= 0)
		{
			Brain?.Restart();
		}
	}

	private void OnStatusChange(StatusEffectChangeInfo info)
	{
		Brain?.SendEvent("AICheckBD", new FBTCheckBDEventData
		{
			ChangeType = info.ChangeType,
			Effect = info.StatusType
		}, this);
		if (info.StatusType == EStatusEffectType.Stun)
		{
			if (info.ChangeType == EStatusEffectChangeType.Add)
			{
				BrainRecoverCount++;
				Brain?.Stop();
			}
			else if (info.ChangeType == EStatusEffectChangeType.Remove)
			{
				TryRecoverBrain();
			}
		}
		if (info.StatusType == EStatusEffectType.Freeze)
		{
			if (info.ChangeType == EStatusEffectChangeType.Add)
			{
				BrainRecoverCount++;
				Brain?.Stop();
			}
			else if (info.ChangeType == EStatusEffectChangeType.Remove)
			{
				TryRecoverBrain();
			}
		}
	}

	private void MonsterSkillCoolDownChange(PropertyChangeInfo propertyChangeInfo)
	{
		float newValue = propertyChangeInfo.newValue;
		if (Brain != null)
		{
			Brain.SetBlackboardVariableValue("aiCoolDownReduceRate", newValue);
		}
	}

	private bool ExitProtectionStateChecker(World world, uint requestentityid, uint sender, uint receiver, object[] args)
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, requestentityid, EPropertyEnum.Health);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, requestentityid, EPropertyEnum.MaxHealth);
		if (finalPropertyValue >= finalPropertyValue2)
		{
			Entity entity = world.GetEntity(requestentityid);
			AICombatUtility.ExitSpecialState(world, entity, sender, receiver, args);
			return true;
		}
		return false;
	}

	public virtual void OnRepBattleFsmStateChanged(byte oldstate, byte newstate)
	{
		if (newstate != oldstate)
		{
			AttachedEntity.RemoveTag(38);
			switch (newstate)
			{
			case 0:
				(AttachedEntity.GetEntityActor<IEntityActor>() as IAnimProxy)?.RequestChangeAnimState(EAnimState.Normal);
				break;
			case 1:
				AttachedEntity.AddTag(38);
				(AttachedEntity.GetEntityActor<IEntityActor>() as IAnimProxy)?.RequestChangeAnimState(EAnimState.Stun);
				break;
			}
		}
	}

	private void InitializeFlowAddPassiveSkill()
	{
		MonsterInfoComponent component = AttachedEntity.GetComponent<MonsterInfoComponent>();
		if (component == null || component.InstanceInfo == null || string.IsNullOrEmpty(component.SpawnEventName) || !AttachedWorld.GetSingletonComponent<MonsterLifespanComponent>().MonsterExtraPassiveSkillList.TryGetValue(component.SpawnEventName, out List<int> value))
		{
			return;
		}
		foreach (int item in value)
		{
			PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
			passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
			passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
			passiveGroupFromParams.PassiveGroupID = item;
			PassiveGroupFromParams pParams = passiveGroupFromParams;
			PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams, null, isServerPawnSetup: true);
		}
	}

	private void InitializePassiveSkill()
	{
		MonsterInfoComponent component = AttachedEntity.GetComponent<MonsterInfoComponent>();
		if (component == null || component.InstanceInfo == null)
		{
			return;
		}
		foreach (int passiveSkillGroupId in component.InstanceInfo.PassiveSkillGroupIds)
		{
			PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
			passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
			passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
			passiveGroupFromParams.PassiveGroupID = passiveSkillGroupId;
			PassiveGroupFromParams pParams = passiveGroupFromParams;
			PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams, null, isServerPawnSetup: true);
		}
		if (component.SpecialPassiveSkill.Count > 0)
		{
			foreach (int item in component.SpecialPassiveSkill)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
				passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
				passiveGroupFromParams.PassiveGroupID = item;
				PassiveGroupFromParams pParams2 = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams2, null, isServerPawnSetup: true);
			}
		}
		uint teamGroupId = TeamUtils.GetTeamGroupId(AttachedWorld, AttachedEntity);
		foreach (MonsterLineNextEnhanceBuff item2 in AttachedWorld.GetSingletonComponent<MonsterLineEnhanceComponent>().monsterLineNextEnhanceBuff)
		{
			if (item2.TeamId != (ETeam)teamGroupId)
			{
				continue;
			}
			foreach (MonsterLineEnhanceBuffData lineEnhanceBuffDatum in item2.LineEnhanceBuffData)
			{
				if (lineEnhanceBuffDatum.count >= 0)
				{
					PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
					passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
					passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
					passiveGroupFromParams.PassiveGroupID = lineEnhanceBuffDatum.buffId;
					PassiveGroupFromParams pParams3 = passiveGroupFromParams;
					PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams3, null, isServerPawnSetup: true);
				}
			}
		}
		List<int> globalPassiveRecordUnsafe = LevelUtils.GetGlobalPassiveRecordUnsafe(AttachedWorld, ETeam.TeamMonster);
		if (globalPassiveRecordUnsafe != null)
		{
			foreach (int item3 in globalPassiveRecordUnsafe)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
				passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
				passiveGroupFromParams.PassiveGroupID = item3;
				PassiveGroupFromParams pParams4 = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams4, null, isServerPawnSetup: true);
			}
		}
		Dictionary<int, int> skillGroupItem = component.InstanceInfo.SkillGroupItem;
		int num = 0;
		foreach (KeyValuePair<int, int> item4 in skillGroupItem)
		{
			num += item4.Value;
		}
		int num2 = RandomUtil.worldRandomInt(0, num);
		num = 0;
		int num3 = 0;
		foreach (KeyValuePair<int, int> item5 in skillGroupItem)
		{
			num += item5.Value;
			if (num > num2)
			{
				num3 = item5.Key;
				break;
			}
		}
		if (num3 == 0)
		{
			return;
		}
		MonsterSkillGroupItem monsterSkillGroupItem = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterSkillGroupItem.Get(num3);
		if (monsterSkillGroupItem != null)
		{
			if (monsterSkillGroupItem.SkillGroupId != 0)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
				passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
				passiveGroupFromParams.PassiveGroupID = monsterSkillGroupItem.SkillGroupId;
				PassiveGroupFromParams pParams5 = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams5, null, isServerPawnSetup: true);
			}
			AttachedEntity.GetComponent<AIReplicationStateComponent>()?.AISkillGroupItemIds.Add(num3);
		}
		else
		{
			Log.Error($"[AI][Monster]词条Id错误,怪物实例Id:{component.InstanceInfo.Id}的随机词条Id:{num3}无法读取到词条信息");
		}
	}

	private void InitializeProperty()
	{
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			InitializeProperty_Server();
		}
		else
		{
			InitializeProperty_Client();
		}
	}

	private void InitializeProperty_Server()
	{
		PropertyComponent component = AttachedEntity.GetComponent<PropertyComponent>();
		MonsterInfoComponent component2 = AttachedEntity.GetComponent<MonsterInfoComponent>();
		if (component2 == null || !component2.HasInitialized)
		{
			Log.Error($"[Monster][AI] server 怪物EntityId:{AttachedEntity.ID}运行时属性集初始化失败，因为怪物数据初始化失败");
			return;
		}
		PropertyUtils.RegisterProperty_Common(AttachedWorld, AttachedEntity);
		float num = 1f;
		float num2 = 1f;
		if (component2.SpecialAttrId > 0)
		{
			MonsterAttribute monsterAttribute = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterAttribute.Get(component2.SpecialAttrId);
			if (monsterAttribute != null)
			{
				num = monsterAttribute.HpRate;
				num2 = monsterAttribute.ArmorRate;
			}
		}
		component.RegisterProperty(AttachedWorld, EPropertyEnum.MaxHealth, (float)component2.BaseProperty.Health * num, bIsNeedRep: true);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.MaxArmor, (float)component2.BaseProperty.Armor * num2, bIsNeedRep: true);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.Armor, (float)component2.BaseProperty.Armor * num2, bIsNeedRep: true);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.Health, (float)component2.BaseProperty.Health * num, bIsNeedRep: true);
		int num3 = 9;
		float num4 = 5000f;
		List<float> list = TryGetFireColliderMulti(component2, num3);
		for (int i = 0; i < num3; i++)
		{
			component.RegisterProperty(AttachedWorld, (EPropertyEnum)((float)i + num4), list[i], bIsNeedRep: true, isOverride: true);
		}
		int monsterFormMask = component2.TypeInfo.MonsterFormMask;
		MonsterProperty baseProperty = component2.BaseProperty;
		if ((monsterFormMask & 0x40) != 0)
		{
			RegisterHealthProperty(component, EPropertyEnum.LeftLegHealth, EPropertyEnum.LeftLegMaxHealth, baseProperty.LeftLegHealth);
		}
		if ((monsterFormMask & 0x80) != 0)
		{
			RegisterHealthProperty(component, EPropertyEnum.RightLegHealth, EPropertyEnum.RightLegMaxHealth, baseProperty.RightLegHealth);
		}
		if ((monsterFormMask & 0x10) != 0)
		{
			RegisterHealthProperty(component, EPropertyEnum.LeftArmHealth, EPropertyEnum.LeftArmMaxHealth, baseProperty.LeftArmHealth);
		}
		if ((monsterFormMask & 0x20) != 0)
		{
			RegisterHealthProperty(component, EPropertyEnum.RightArmHealth, EPropertyEnum.RightArmMaxHealth, baseProperty.RightArmHealth);
		}
		if ((monsterFormMask & 0x100) != 0)
		{
			RegisterHealthProperty(component, EPropertyEnum.ExtraHealth, EPropertyEnum.ExtraMaxHealth, baseProperty.ExtraHealth);
		}
		if ((monsterFormMask & 0x400) != 0)
		{
			RegisterNromalPartHealthProperty(component2.TypeInfo, component);
		}
		if ((monsterFormMask & 0x200) != 0)
		{
			RegisterHealthProperty(component, EPropertyEnum.HeadHealth, EPropertyEnum.HeadMaxHealth, baseProperty.HeadHealth);
		}
		uint teamGroupId = TeamUtils.GetTeamGroupId(AttachedWorld, AttachedEntity);
		MonsterLineEnhanceComponent singletonComponent = AttachedWorld.GetSingletonComponent<MonsterLineEnhanceComponent>();
		if (singletonComponent.monsterLineNextEnhanceAttr.TryGetValue((ETeam)teamGroupId, out Dictionary<int, int> value) && singletonComponent.enhanceInterval.TryGetValue((ETeam)teamGroupId, out var value2))
		{
			float num5 = CalcEnhanceAttrTimeRate(AttachedWorld, value2);
			foreach (KeyValuePair<int, int> item in value)
			{
				float originValue = component.GetOriginValue(AttachedWorld, (EPropertyEnum)item.Key);
				component.ChangeOriginValue(AttachedWorld, (EPropertyEnum)item.Key, (originValue + 0.1f) * ((float)item.Value * num5) / 1000f);
			}
		}
		component.RegisterProperty(AttachedWorld, EPropertyEnum.MoveSpeedRate, 0f);
	}

	private void InitializeProperty_Client()
	{
		MonsterInfoComponent component = AttachedEntity.GetComponent<MonsterInfoComponent>();
		if (component == null || !component.HasInitialized)
		{
			Log.Error($"[Monster][AI] Client 怪物EntityId:{AttachedEntity.ID}运行时属性集初始化失败，因为怪物数据初始化失败");
		}
		else
		{
			RegisterColliderNameToIdMap(component.TypeInfo);
		}
	}

	private void InitializePassiveSkill_Client()
	{
		PawnSetupParamComponent component = AttachedEntity.GetComponent<PawnSetupParamComponent>();
		if (component == null)
		{
			Log.Error($"[CombatActorMonster] entity {AttachedEntity.ID} not found PawnSetupParamComponent");
			return;
		}
		foreach (PawnPassiveSetupParam setupPassive in component.SetupPassiveList)
		{
			PassiveSkillUtils.AddPassiveSkill_ClientEntitySetup(AttachedWorld, setupPassive);
		}
		foreach (PawnPassiveTriggerSetupParam setupPassiveTrigger in component.SetupPassiveTriggerList)
		{
			PassiveSkillUtils.TriggerPassiveSkill_ClientEntitySetup(AttachedWorld, setupPassiveTrigger);
		}
		component.SetupPassiveList.Clear();
		component.SetupPassiveTriggerList.Clear();
	}

	public float CalcEnhanceAttrTimeRate(World world, uint interVal)
	{
		if (interVal == 0)
		{
			return 0f;
		}
		MatchPhaseBaseComponent singletonComponent = world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return 0f;
		}
		if (singletonComponent.CurrentMatchPhase != EGameMatchPhase.kMatchPhase3)
		{
			return 0f;
		}
		float num = (float)math.max(0u, world.CommandFrame - singletonComponent.EnterMatchPhaseFrame) / (float)interVal;
		return num * num;
	}

	private void InitGameStatis(MonsterInfoComponent infoComponent)
	{
		AttachedWorld.GetSingletonComponent<GameStaticsDetailComponent>().RegisterMonsterStatisDetail(info: new MonsterStatisDetail
		{
			MonsterConfigId = infoComponent.InstanceInfo.Id,
			MonsterEntityId = AttachedEntity.ID
		}, entityID: AttachedEntity.ID);
	}

	private void RegisterNromalPartHealthProperty(MonsterType TypeInfo, PropertyComponent propertyComp)
	{
		foreach (int normalPart in TypeInfo.NormalPartList)
		{
			BodyPartData bodyPartConfig = GameConfigManager.GetIConfigData<BodyPartTableInterface>(AttachedWorld).GetBodyPartConfig(normalPart);
			if (bodyPartConfig != null)
			{
				propertyComp.RegisterProperty(AttachedWorld, (EPropertyEnum)(7050 + bodyPartConfig.OffsetNum), bodyPartConfig.HurtRate, bIsNeedRep: true, isOverride: true);
				propertyComp.RegisterProperty(AttachedWorld, (EPropertyEnum)(7030 + bodyPartConfig.OffsetNum), bodyPartConfig.HealthNum, bIsNeedRep: true, isOverride: true);
				propertyComp.RegisterProperty(AttachedWorld, (EPropertyEnum)(7010 + bodyPartConfig.OffsetNum), bodyPartConfig.HealthNum, bIsNeedRep: true, isOverride: true);
				if (ColliderNameToIdMap == null)
				{
					ColliderNameToIdMap = new Dictionary<string, int>();
				}
				ColliderNameToIdMap[bodyPartConfig.ColliderName] = normalPart;
			}
		}
	}

	private void RegisterColliderNameToIdMap(MonsterType TypeInfo)
	{
		foreach (int normalPart in TypeInfo.NormalPartList)
		{
			BodyPartData bodyPartConfig = GameConfigManager.GetIConfigData<BodyPartTableInterface>(AttachedWorld).GetBodyPartConfig(normalPart);
			if (bodyPartConfig != null)
			{
				if (ColliderNameToIdMap == null)
				{
					ColliderNameToIdMap = new Dictionary<string, int>();
				}
				ColliderNameToIdMap[bodyPartConfig.ColliderName] = normalPart;
			}
		}
	}

	private void RegisterHealthProperty(PropertyComponent propertyComp, EPropertyEnum health, EPropertyEnum maxHealth, int value)
	{
		propertyComp.RegisterProperty(AttachedWorld, maxHealth, value, bIsNeedRep: true);
		propertyComp.RegisterProperty(AttachedWorld, health, value, bIsNeedRep: true);
	}

	protected override void OnTakeDamage_Server(ApplyDamageInfo damageInfo)
	{
		base.OnTakeDamage_Server(damageInfo);
		Entity entity = AttachedWorld.GetEntity(damageInfo.CasterEntityID);
		if (entity != null && entity.HasComponent<AIPerceptionSourceComponent, Game>())
		{
			AISenseUtility.ReportDamageEvent(AttachedWorld, damageInfo, inInCrosshair: false, damageInfo.DamageNum);
		}
		if (!AttachedEntity.HasTag(1018))
		{
			return;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Health);
		MonsterUtility.ProcessTurretHealthThreshold(AttachedWorld, AttachedEntity, finalPropertyValue, (uint)damageInfo.CasterCamp);
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			if (entity != null && entity.HasTag(1001) && !entity.HasTag(35))
			{
				MonsterUtility.ProcessListenTurretAttackedWhileBuffed(AttachedWorld, AttachedEntity, entity);
			}
			if (entity != null && entity.HasTag(1001))
			{
				ARAMGameModeComponent singletonComponent = AttachedWorld.GetSingletonComponent<ARAMGameModeComponent>();
				uint index = TeamUtils.GetTeamGroupId(AttachedWorld, AttachedEntity) - 1;
				singletonComponent.TurretBeAtackedFrame.set_Item((int)index, AttachedWorld.CommandFrame);
			}
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.MaxHealth);
			if (finalPropertyValue2 > 0f)
			{
				MonsterUtility.ProcessListenTurretHealthRate(AttachedWorld, AttachedEntity, finalPropertyValue / finalPropertyValue2);
			}
			float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.MaxArmor);
			if (finalPropertyValue3 > 0f)
			{
				float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(AttachedWorld, AttachedEntity.ID, EPropertyEnum.Armor);
				MonsterUtility.ProcessListenTurretArmorRate(AttachedWorld, AttachedEntity, finalPropertyValue4 / finalPropertyValue3);
			}
			ReportTurretUnderAttack(damageInfo);
		}
	}

	public override void OnKilled_Server(EntityDeathBroadData _broadData, BattleKillNotifyKeyMsg msg)
	{
		LevelUtils.UnRegisterLogicLevelUnitBindInfo(AttachedWorld, AttachedEntity.ID);
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			base.OnKilled_Server(_broadData, msg);
			ClearHateTarget();
		}
		RemoveAIPerception();
		Agent?.StopMovement();
		Brain?.Stop();
		AttachedWorld.GetSingletonComponent<SingletonMonsDeadNotifyComponent>(createNew: false)?.KillNotifyInfos.Add(msg.KillNotifyInfo);
		AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(1003u, _broadData);
	}

	public override void DestroyImmediately()
	{
		AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(1014u, AttachedEntity.ID);
		OnDestroyEventHandler?.Invoke();
	}

	private void OnDestroyCall()
	{
		if (AttachedWorld.IsStandalone)
		{
			AttachedWorld.GetSingletonComponent<MonsterLifespanComponent>().WaitingDeSpawnStandaloneEntity.Enqueue(AttachedEntity.ID);
		}
		else
		{
			AttachedWorld.GetSingletonComponent<MonsterLifespanComponent>().WaitingDeSpawnEntity.Enqueue(AttachedEntity.ID);
		}
		m_DelayDestroying = true;
		AttachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(1009u, AttachedEntity.ID);
	}

	public override void OnExecute()
	{
		base.OnExecute();
		if (AttachedEntity == null || AttachedWorld == null)
		{
			return;
		}
		float currentFrameCommandFrameInterval = AttachedWorld.CurrentFrameCommandFrameInterval;
		if (!AttachedWorld.IsRunningDedicatedServer() && !AttachedWorld.IsStandalone)
		{
			return;
		}
		OnCombatingSendEventTime -= currentFrameCommandFrameInterval;
		if (!PawnUtil.IsAlive(AttachedEntity))
		{
			if (m_DestroyDelay <= 0f && !m_DelayDestroying)
			{
				DestroyImmediately();
			}
			else
			{
				m_DestroyDelay -= currentFrameCommandFrameInterval;
			}
		}
	}

	public override void OnMonoUpdate(float deltaTime)
	{
	}

	public override void OnShutDown()
	{
		RemoveAIPerception();
		OnShutDownTurret();
		if (_statusEffectHandler != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref _statusEffectHandler);
		}
		Controller?.ResetController();
		OnDestroyEventHandler = null;
		OnCombatingSendEventTime = 0f;
		ColliderNameToIdMap = null;
		if (AttachedWorld != null)
		{
			MonsterInstanceComponent singletonComponent = AttachedWorld.GetSingletonComponent<MonsterInstanceComponent>();
			if (singletonComponent != null && singletonComponent.MonsterSet != null && AttachedEntity != null)
			{
				singletonComponent.MonsterSet.Remove(AttachedEntity.ID);
			}
		}
		if (AttachedWorld.IsRunningClient())
		{
			AttachedEntity.GetComponent<AISpecialNavigationComponent>()?.OnRep_SpecialPathType.RemoveOnRepListener(OnSpecialPathNotify);
		}
		else if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			AICombatComponent component = AttachedEntity.GetComponent<AICombatComponent, Game>();
			if (component.IsListeningSenseInfo)
			{
				component.IsListeningSenseInfo = false;
				component.OnReset();
				AIPerceptionComponent component2 = AttachedEntity.GetComponent<AIPerceptionComponent, Game>();
				component2.OnSourcePerceptionInfoUpdatedDelegate = (Action<AIPerceptionComponent, AIPerceptionUpdateInfo>)Delegate.Remove(component2.OnSourcePerceptionInfoUpdatedDelegate, new Action<AIPerceptionComponent, AIPerceptionUpdateInfo>(OnPerceptionInfoUpdate));
			}
			if (Brain != null && component != null)
			{
				component.UpdateIdle = (AICombatComponent.OnCombatStateUpdateDelegate)Delegate.Remove(component.UpdateIdle, new AICombatComponent.OnCombatStateUpdateDelegate(UpdateIdle));
				component.UpdateReady = (AICombatComponent.OnCombatStateUpdateDelegate)Delegate.Remove(component.UpdateReady, new AICombatComponent.OnCombatStateUpdateDelegate(UpdateReady));
				component.UpdateCombat = (AICombatComponent.OnCombatStateUpdateDelegate)Delegate.Remove(component.UpdateCombat, new AICombatComponent.OnCombatStateUpdateDelegate(OnCombatingCall));
				component.UpdateCombatGuard = (AICombatComponent.OnCombatStateUpdateDelegate)Delegate.Remove(component.UpdateCombatGuard, new AICombatComponent.OnCombatStateUpdateDelegate(UpdateGuardCall));
				component.OnEnterCombat = (AICombatComponent.OnCombatStateUpdateInfoDelegate)Delegate.Remove(component.OnEnterCombat, new AICombatComponent.OnCombatStateUpdateInfoDelegate(OnEnterCombatCall));
				component.OnExitCombat = (AICombatComponent.OnCombatStateUpdateInfoDelegate)Delegate.Remove(component.OnExitCombat, new AICombatComponent.OnCombatStateUpdateInfoDelegate(OnExitCombatCall));
				component.OnEnterCombatGuard = (AICombatComponent.OnCombatStateUpdateInfoDelegate)Delegate.Remove(component.OnEnterCombatGuard, new AICombatComponent.OnCombatStateUpdateInfoDelegate(OnEnterCombatGuardCall));
			}
			ClearHateTarget();
		}
		if ((AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone) && AttachedEntity.HasTag(1024))
		{
			UnbindMinionToMaster();
		}
		m_InfoComponent = null;
		_listenerHandler = null;
		base.OnShutDown();
	}

	private List<float> TryGetFireColliderMulti(MonsterInfoComponent infoComp, int ePropertyEnumHurtRateCount)
	{
		if (infoComp.BodyPartConfig.FireColliderMulti.Count >= ePropertyEnumHurtRateCount)
		{
			return infoComp.BodyPartConfig.FireColliderMulti;
		}
		Log.Error("[Monster] BodyPartConfigMonster.xlsx  error. FireColliderMultiCount less  ePropertyEnumHurtRateCount");
		return Enumerable.Repeat(1f, ePropertyEnumHurtRateCount).ToList();
	}

	private void OnBrainEventReceived(string name, object value, object sender)
	{
		if (!string.IsNullOrEmpty(name))
		{
			if (name.Equals("Normal"))
			{
				AIBattleFsmComponent component = AttachedEntity.GetComponent<AIBattleFsmComponent, Game>();
				OnRepBattleFsmStateChanged(component.CurrentState, 0);
				component.CurrentState = 0;
			}
			else if (name.Equals("Stun"))
			{
				AIBattleFsmComponent component2 = AttachedEntity.GetComponent<AIBattleFsmComponent, Game>();
				OnRepBattleFsmStateChanged(component2.CurrentState, 1);
				component2.CurrentState = 1;
			}
		}
	}

	public override bool TryGetFireBodyPartID(string colliderName, out int bodyPartID)
	{
		bodyPartID = 0;
		if (ColliderNameToIdMap != null)
		{
			return ColliderNameToIdMap.TryGetValue(colliderName, out bodyPartID);
		}
		return false;
	}

	private void BindMinionToMaster()
	{
		MinionContextComponent component = AttachedEntity.GetComponent<MinionContextComponent>();
		if (component == null)
		{
			return;
		}
		Entity entity = AttachedWorld.GetEntity(component.MasterId);
		if (entity != null)
		{
			RoleDerivativeBindComponent component2 = entity.GetComponent<RoleDerivativeBindComponent>();
			if (component2 != null && !component2.MinionEntityIdList.Contains(AttachedEntity.ID))
			{
				component2.MinionEntityIdList.Add(AttachedEntity.ID);
				entity.ModifyComponent<RoleDerivativeBindComponent, Game>(1);
			}
		}
	}

	private void UnbindMinionToMaster()
	{
		MinionContextComponent component = AttachedEntity.GetComponent<MinionContextComponent>();
		if (component == null)
		{
			return;
		}
		Entity entity = AttachedWorld.GetEntity(component.MasterId);
		if (entity == null)
		{
			return;
		}
		RoleDerivativeBindComponent component2 = entity.GetComponent<RoleDerivativeBindComponent>();
		if (component2 != null)
		{
			int num = component2.MinionEntityIdList.IndexOf(AttachedEntity.ID);
			if (num >= 0)
			{
				component2.MinionEntityIdList.RemoveAt(num);
				entity.ModifyComponent<RoleDerivativeBindComponent, Game>(1);
			}
		}
	}

	public uint GetTeamGroupID()
	{
		return (AttachedEntity?.GetComponent<AINetDataComponent, Game>())?.TeamGroupID ?? 253;
	}

	public ECamp GetCampEnum()
	{
		return (AttachedEntity?.GetComponent<AINetDataComponent, Game>())?.Camp ?? ECamp.Monster;
	}

	public void SetCampEnum(ECamp value)
	{
	}

	private void InitAsAIPerceptionSource()
	{
		MonsterUtility.IsGuardNPCType(AttachedEntity);
		if (AttachedEntity.GetComponent<MonsterInfoComponent, Game>().SpawnInfo.camp != ECamp.kObserver)
		{
			AttachedEntity.AddComponent<AIPerceptionSourceComponent, Game>(1).SourceType = PerceptionSourceType.kSenseSight;
			AttachedEntity.ModifyComponent<AIPerceptionSourceComponent, Game>(1);
			_listenerHandler.InitAIPerceptionListener(AttachedWorld, AttachedEntity);
		}
	}

	private void RemoveAIPerception()
	{
		if (!AttachedWorld.IsRunningDedicatedServer() && !AttachedWorld.IsStandalone)
		{
			return;
		}
		if (AttachedEntity.HasComponent<AIPerceptionSourceComponent, Game>())
		{
			AIPerceptionSourceComponent component = AttachedEntity.GetComponent<AIPerceptionSourceComponent, Game>();
			if (component.SourceType != PerceptionSourceType.kSenseNone)
			{
				component.SourceType = PerceptionSourceType.kSenseNone;
				AttachedEntity.ModifyComponent<AIPerceptionSourceComponent, Game>(1);
			}
		}
		_listenerHandler.RemoveAIPerceptionListener(AttachedWorld, AttachedEntity);
	}

	private void OnPerceptionInfoUpdate(AIPerceptionComponent perceptionComponent, AIPerceptionUpdateInfo updateInfo)
	{
		AICombatComponent component = AttachedEntity.GetComponent<AICombatComponent, Game>();
		AIReplicationStateComponent component2 = AttachedEntity.GetComponent<AIReplicationStateComponent, Game>();
		OnSourceInfoUpdate(component, component2, updateInfo);
	}

	private void OnSourceInfoUpdate(AICombatComponent combatComponent, AIReplicationStateComponent replicationStateComponent, AIPerceptionUpdateInfo updateInfo)
	{
		if (updateInfo.SourceId == FAISenseSourceId.InvalidSource)
		{
			return;
		}
		if (InfoComponent != null)
		{
			float refreshThreatTargetThrshold = InfoComponent.BaseProperty.RefreshThreatTargetThrshold;
			if (refreshThreatTargetThrshold > 0f && updateInfo.Stimulus.ThreatValue >= refreshThreatTargetThrshold)
			{
				AICombatUtility.MarkCurrentRoleTarget(AttachedWorld, ESelectRoleDirtyType.EOrderByThreatAngry, AttachedEntity.ID);
			}
		}
		if (updateInfo.Stimulus.SenseSourceType == PerceptionSourceType.kSenseDamage)
		{
			(AttachedEntity.GetEntityActor<IEntityActor>() as IBrainGetter)?.GetIBrain()?.SendEvent(AIEventUtils.GetEventString(EAIEvent.AIBeenDamaged), updateInfo.SourceId.EntityId, updateInfo.SourceId.EntityId);
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < combatComponent.SenseSourceList.Count; i++)
		{
			if (combatComponent.SenseSourceList[i].IsInvalid || !(combatComponent.SenseSourceList[i].SourceId == updateInfo.SourceId))
			{
				continue;
			}
			AISenseSourceInfo value = new AISenseSourceInfo
			{
				LastUpdateInfo = updateInfo,
				SourceId = updateInfo.SourceId,
				EntityID = AttachedEntity.ID,
				World = AttachedWorld
			};
			combatComponent.SenseSourceList[i] = value;
			if (updateInfo.Stimulus.SenseSourceType == PerceptionSourceType.kSenseSight)
			{
				for (int j = 0; j < combatComponent.SightSenseSourceList.Count; j++)
				{
					if (combatComponent.SightSenseSourceList[j].SourceId == updateInfo.SourceId)
					{
						combatComponent.SightSenseSourceList[j] = value;
						flag2 = true;
					}
				}
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			AISenseSourceInfo item = new AISenseSourceInfo
			{
				LastUpdateInfo = updateInfo,
				SourceId = updateInfo.SourceId,
				World = AttachedWorld,
				EntityID = AttachedEntity.ID
			};
			combatComponent.SenseSourceList.Add(item);
		}
		if (!flag2 && updateInfo.Stimulus.SenseSourceType == PerceptionSourceType.kSenseSight)
		{
			AISenseSourceInfo item2 = new AISenseSourceInfo
			{
				LastUpdateInfo = updateInfo,
				SourceId = updateInfo.SourceId,
				World = AttachedWorld,
				EntityID = AttachedEntity.ID
			};
			combatComponent.SightSenseSourceList.Add(item2);
		}
		if (replicationStateComponent.CurrentCombatState != AICombatSate.Combat)
		{
			if (updateInfo.Stimulus.SenseSourceType == PerceptionSourceType.kSenseHearing)
			{
				AICombatUtility.ForceEnterCombat(AttachedWorld, combatComponent, replicationStateComponent);
			}
			else if (updateInfo.Stimulus.SenseSourceType == PerceptionSourceType.kSenseDamage)
			{
				AICombatUtility.ForceEnterCombat(AttachedWorld, combatComponent, replicationStateComponent);
			}
		}
	}

	public bool HasAnySeenCloseTarget()
	{
		AICombatComponent component = AttachedEntity.GetComponent<AICombatComponent, Game>();
		if (!PreCheckValidTarget(component))
		{
			return false;
		}
		for (int i = 0; i < component.SightSenseSourceList.Count; i++)
		{
			AISenseSourceInfo aISenseSourceInfo = component.SightSenseSourceList[i];
			if (aISenseSourceInfo.AnySuccessfullySensedExceptTeamHearing && aISenseSourceInfo.LastUpdateInfo.Stimulus.CloseSightTag)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyValidTargetExceptTeamHearing()
	{
		AICombatComponent component = AttachedEntity.GetComponent<AICombatComponent, Game>();
		if (!PreCheckValidTarget(component))
		{
			return false;
		}
		for (int i = 0; i < component.SenseSourceList.Count; i++)
		{
			if (component.SenseSourceList[i].AnySuccessfullySensedExceptTeamHearing)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyValidTarget()
	{
		AICombatComponent component = AttachedEntity.GetComponent<AICombatComponent, Game>();
		if (!PreCheckValidTarget(component))
		{
			return false;
		}
		for (int i = 0; i < component.SenseSourceList.Count; i++)
		{
			if (component.SenseSourceList[i].AnySuccessfullySensed)
			{
				return true;
			}
		}
		return false;
	}

	private bool PreCheckValidTarget(AICombatComponent combatComponent)
	{
		return true;
	}

	private void OnInitTurret()
	{
		if (AttachedWorld.IsStandalone || AttachedWorld.IsRunningClient())
		{
			AttachedEntity.GetComponent<PropertyComponent>()?.RegisterOnValueChangeEvent(EPropertyEnum.Health, OnHealthChange);
		}
	}

	private void OnShutDownTurret()
	{
		if (AttachedWorld.IsStandalone || AttachedWorld.IsRunningClient())
		{
			AttachedEntity.GetComponent<PropertyComponent>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnHealthChange);
		}
	}

	private void OnHealthChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		if (AttachedEntity.HasTag(1018) && oldValue != newValue)
		{
			MonsterUtility.ProcessTurretHealthThreshold(AttachedWorld, AttachedEntity, newValue);
		}
	}

	public bool IsPreviousTowerExists(World world, Entity entity)
	{
		List<int> linkIndexLst = entity.GetComponent<TurretAvatarInfoComponent, Game>().LinkIndexLst;
		if (linkIndexLst.Count == 0)
		{
			return false;
		}
		foreach (int item in linkIndexLst)
		{
			ARAMGameModeComponent singletonComponent = world.GetSingletonComponent<ARAMGameModeComponent>();
			uint num = TeamUtils.GetTeamGroupId(world, entity) - 1;
			if (num < 0 || num >= singletonComponent.TeamTurretList.Count)
			{
				Log.Error($"[Turret] IsPreviousTowerExists groupID error. entityID:{entity.ID}");
			}
			else if (!singletonComponent.TeamTurretList.get_Item((int)num).TurretEntityDic.ContainsValue(item))
			{
				return false;
			}
		}
		return true;
	}

	public void ClearHateTarget()
	{
		if (!AttachedWorld.IsRunningDedicatedServer())
		{
			return;
		}
		HateTargetComponent component = AttachedEntity.GetComponent<HateTargetComponent, Game>();
		if (component == null)
		{
			return;
		}
		uint hateTargetID = component.HateTargetID;
		if (hateTargetID != 0)
		{
			int uniqueID = AttachedEntity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
			Turret turretConfig = GameConfigManager.GetIConfigData<TurretTableInterface>(AttachedWorld).GetTurretConfig(uniqueID);
			if (turretConfig != null)
			{
				PassiveSkillUtils.RemovePassiveSKill(AttachedWorld, hateTargetID, AttachedEntity.ID, turretConfig.AttackBD);
			}
		}
		component.HateTargetID = 0u;
		component.TurretTauntSequences.Clear();
		AttachedEntity.ModifyComponent<HateTargetComponent, Game>(1);
	}

	private void ReportTurretUnderAttack(ApplyDamageInfo damageInfo)
	{
		IAnyOfMatcher matcher = Matcher.AllOf(ComponentIndex<Game, BotTagComponent>.value).AnyOfTags(46);
		Entity[] entities = AttachedWorld.GetContexts().GetContext<Game>().GetEntities(matcher);
		for (int i = 0; i < entities.Length; i++)
		{
			if (AIUtility.ValidateAlly(AttachedWorld, AttachedEntity, entities[i], 100f))
			{
				TransformPositionComponent component = AttachedEntity.GetComponent<TransformPositionComponent, Game>();
				BotTagComponent component2 = entities[i].GetComponent<BotTagComponent, Game>();
				float3 logicPosition = component.LogicPosition;
				Entity entity = AttachedWorld.GetEntity(damageInfo.CasterEntityID);
				if (entity != null)
				{
					logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
				}
				component2?.AddBotEvent(new AIBotEvent
				{
					type = AIBotEventType.TurretUnderAttack,
					sender = AttachedEntity.ID,
					position = logicPosition,
					commandFrame = AttachedWorld.CommandFrame
				});
			}
		}
	}
}
