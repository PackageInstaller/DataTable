using System.Collections.Generic;
using System.Threading;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.Plant;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using Protocal.ProtoID;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class SkillUtility
{
	public static class GameModeSkillPreloader
	{
		private static readonly Dictionary<EWorldType, int> s_gameModeHeroIdMap = new Dictionary<EWorldType, int>
		{
			{
				EWorldType.Rogue,
				18001
			},
			{
				EWorldType.Abyss,
				17001
			}
		};

		public static int CurrentGameModeHeroId
		{
			get
			{
				EWorldType key = AzurWorld.proxyCenter.curProxy?.proxyType ?? EWorldType.Invalid;
				if (!s_gameModeHeroIdMap.TryGetValue(key, out var value))
				{
					return 0;
				}
				return value;
			}
		}

		public static bool HasGameModeSkillToPreload => CurrentGameModeHeroId > 0;

		public static async UniTask PreloadCurrentGameModeSkills(EEntityType entityType, int entityId, long controllerHash, bool preloadSkillAnimation, PreloadComponent preloadCom, CancellationToken token = default(CancellationToken))
		{
			int currentGameModeHeroId = CurrentGameModeHeroId;
			if (currentGameModeHeroId <= 0)
			{
				return;
			}
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(currentGameModeHeroId);
			if (data == null)
			{
				return;
			}
			List<int> passiveSkillList = TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetData(data.battleInfo).GetPassiveSkillList();
			if (passiveSkillList == null || passiveSkillList.Count == 0)
			{
				return;
			}
			bool completed = false;
			PreloadSkillComponent preloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
			preloadSkillComponent.InitPriority(entityType, isMainControl: true);
			preloadSkillComponent.PreloadSkills(passiveSkillList, entityId, preloadSkillAnimation, controllerHash, () =>
			{
				completed = true;
			});
			preloadCom.childPreload.childPreload = preloadSkillComponent;
			if (!completed)
			{
				await UniTask.WaitUntil(() => completed, PlayerLoopTiming.Update, token);
			}
		}
	}

	private static readonly string[] kCutGrassParticlePath = new string[9]
	{
		"Effect/World/Object/pre_redboundary_lw_01_gpuskin.prefab",
		"Effect/World/Object/pre_redboundary_lw_02_gpuskin.prefab",
		"Effect/World/Object/pre_redboundary_lw_03_gpuskin.prefab",
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty
	};

	private const int kCutGrassParticleLifetime = 4500;

	public static void CastJointStrikeSkill(EntityHandle hero, EntityHandle pet, EntityHandle lockTarget, EntityHandle playerEntity = null)
	{
		AliveEntity entity = hero.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		EEntityAliveState aliveState = entity.data.aliveState;
		if (aliveState >= EEntityAliveState.OverHurt && aliveState <= EEntityAliveState.Dead)
		{
			return;
		}
		AliveEntity entity2 = pet.GetEntity<AliveEntity>();
		if (entity2 == null || entity2.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		playerEntity?.GetEntity<AliveEntity>().Transmit(ETransmitType.CastInput, null);
		SkillProperty.Skill skillBySlot = hero.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(208);
		SkillProperty.Skill skillBySlot2 = pet.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(601);
		CapsuleCollider capsuleCollider = lockTarget.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider;
		SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		pet.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		skillStopTransmitArgs.Free();
		SkillStopTransmitArgs skillStopTransmitArgs2 = ClassManager.Get<SkillStopTransmitArgs>();
		hero.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs2);
		skillStopTransmitArgs2.Free();
		hero.GetEntity<AliveEntity>().data.SetLockTarget(lockTarget);
		pet.GetEntity<AliveEntity>().data.SetLockTarget(lockTarget);
		hero.GetEntity<AliveEntity>().data.SetLockPosition(lockTarget.GetEntity<AliveEntity>().transform.position);
		pet.GetEntity<AliveEntity>().data.SetLockPosition(lockTarget.GetEntity<AliveEntity>().transform.position);
		pet.GetEntity<AliveEntity>().data.SetJointStrikeSkillLockPosition(lockTarget.GetEntity<AliveEntity>().transform.position);
		hero.GetEntity<AliveEntity>().data.SetJointStrikeSkillLockPosition(lockTarget.GetEntity<AliveEntity>().transform.position);
		SkillCDManager.MakeSkillReady(pet.GetEntity<AliveEntity>().data, skillBySlot2.id);
		using JointStrikeSkillArgs jointStrikeSkillArgs = ClassManager.Get<JointStrikeSkillArgs>();
		jointStrikeSkillArgs.succeed = true;
		jointStrikeSkillArgs.skillId = skillBySlot2.id;
		JointStrikeSkillBehaviorArgs jointStrikeSkillBehaviorArgs = ClassManager.Get<JointStrikeSkillBehaviorArgs>();
		jointStrikeSkillBehaviorArgs.behaviorType = EFluentBehaviorType.JointStrikeSkill;
		jointStrikeSkillBehaviorArgs.monsterEntity = lockTarget;
		jointStrikeSkillBehaviorArgs.targetPos = lockTarget.GetEntity<AliveEntity>().transform.worldPosition;
		jointStrikeSkillBehaviorArgs.targetColliderRadius = capsuleCollider.radius;
		jointStrikeSkillBehaviorArgs.petEntity = pet;
		jointStrikeSkillBehaviorArgs.useDirection = skillBySlot.config.useDirection;
		hero.GetEntity<AliveEntity>().Transmit(ETransmitType.FluentBehavior, jointStrikeSkillBehaviorArgs);
		jointStrikeSkillBehaviorArgs.Free();
		if (hero.GetEntity<AliveEntity>().data.isMainControl)
		{
			ExternalManager.DispatchEvent(EExternalEventType.JointStrikeSkill, jointStrikeSkillArgs);
		}
		pet.GetEntity<PetEntity>().data.existPetBreakTarget = false;
	}

	public static FindPointCheckParam GetSummonPosition(Vector3 startPoint, Vector3 placePoint, Vector3 colliderCenter, float capsuleHeight, float capsuleRadius, EColliderDefinitionType colliderDefinitionType, float iterationRatio, int iterationMaxCount)
	{
		return FindPointUtility.CreateFindPointParam(startPoint, placePoint, colliderCenter, capsuleHeight, capsuleRadius, 0f, colliderDefinitionType, iterationRatio, iterationMaxCount);
	}

	public static void GetSummonPosition(Quaternion rotation, Vector3 position, ESummonPositionType positionType, List<Vector3> pointList, int count, ref List<Vector3> calPoint, bool isGround = false)
	{
		calPoint.Clear();
		for (int i = 0; i < count; i++)
		{
			if (pointList.Count == 0)
			{
				calPoint.Add(position);
				continue;
			}
			switch (positionType)
			{
			case ESummonPositionType.RepeatableRandom:
			{
				int index2 = UnityEngine.Random.Range(0, pointList.Count);
				calPoint.Add(position + rotation * pointList.get_Item(index2));
				break;
			}
			case ESummonPositionType.NonRepeatableRandom:
			{
				int index = UnityEngine.Random.Range(0, pointList.Count);
				Vector3 item = rotation * pointList.get_Item(index) + position;
				if (calPoint.Count < pointList.Count)
				{
					while (calPoint.Contains(item))
					{
						index = UnityEngine.Random.Range(0, pointList.Count);
						item = rotation * pointList.get_Item(index) + position;
					}
				}
				calPoint.Add(item);
				break;
			}
			default:
				if (i >= pointList.Count)
				{
					calPoint.Add(position + rotation * pointList.get_Item(pointList.Count - 1));
				}
				else
				{
					calPoint.Add(position + rotation * pointList.get_Item(i));
				}
				break;
			}
			if (isGround)
			{
				calPoint.set_Item(i, new Vector3(calPoint.get_Item(i).x, PhysicalUtility.GetGroundHeight(calPoint.get_Item(i)), calPoint.get_Item(i).z));
			}
		}
	}

	public static bool CanReleaseSkill(this SkillProperty.Skill skill, AliveData data)
	{
		int num = (BattleManager.IsInKiBoBattle() ? skill.config.kiBoSpMax : skill.config.spCost);
		if (CheckSkillCondition(skill.conditionType, skill.conditionValue, skill.skillDistance, data))
		{
			return data.aliveProperty.sp >= (float)num;
		}
		return false;
	}

	public static bool CheckSkillCondition(ESkillConditionType conditionType, List<int> conditionValue, MyFloat skillDistance, AliveData executor)
	{
		switch (conditionType)
		{
		case ESkillConditionType.SPCheck:
		{
			int num5 = conditionValue.get_Item(0);
			int num6 = conditionValue.get_Item(1);
			switch (num5)
			{
			case 2:
				_ = executor.aliveProperty.sp;
				_ = (float)num6;
				return true;
			case 1:
			{
				float num7 = executor.aliveProperty.sp / executor.aliveProperty.maxSp;
				float num8 = (float)num6 / 10000f;
				return num7 >= num8;
			}
			}
			break;
		}
		case ESkillConditionType.HPCheck:
		{
			int num11 = conditionValue.get_Item(0);
			int num12 = conditionValue.get_Item(1);
			int num13 = conditionValue.get_Item(2);
			switch (num12)
			{
			case 2:
				if (num11 == 1)
				{
					_ = executor.aliveProperty.hp;
					_ = (float)num13;
					return true;
				}
				_ = executor.aliveProperty.hp;
				_ = (float)num13;
				return true;
			case 1:
			{
				float num14 = executor.aliveProperty.hp / executor.aliveProperty.maxHp;
				float num15 = (float)num13 / 10000f;
				if (num11 == 1)
				{
					return num14 >= num15;
				}
				return num14 < num15;
			}
			}
			break;
		}
		case ESkillConditionType.TargetCheck:
		{
			Vector3 position = executor.transform.position;
			List<EntityHandle> allEntities = EntityManager.GetAllEntities();
			for (int i = 0; i < allEntities.Count; i++)
			{
				Entity entity = allEntities.get_Item(i).entity;
				if (entity != null && entity.data.campType != executor.campType && entity.data.entityType != EEntityType.Formation && MyVector3.Distance(position, entity.data.transform.position) <= skillDistance)
				{
					return true;
				}
			}
			return false;
		}
		case ESkillConditionType.ElementCheck:
		{
			int num2 = conditionValue.get_Item(0);
			int num3 = conditionValue.get_Item(1);
			int num4 = 0;
			foreach (BaseElement existElement in executor.elementProperty.existElements)
			{
				if (!existElement.free && existElement.elementId == num2)
				{
					num4 += existElement.numberLayers;
				}
			}
			return num4 >= num3;
		}
		case ESkillConditionType.ElementExistCheck:
		{
			int num10 = conditionValue.get_Item(0);
			foreach (BaseElement existElement2 in executor.elementProperty.existElements)
			{
				if (!existElement2.free && existElement2.elementId == num10)
				{
					return true;
				}
			}
			return false;
		}
		case ESkillConditionType.HeightCheck:
		{
			MyFloat myFloat = conditionValue.get_Item(0) / 1000.ToFloat();
			Vector3 position2;
			Vector3 pos = (position2 = executor.transform.position);
			position2.y -= 100f;
			float groundHeight = PhysicalUtility.GetGroundHeight(pos);
			return Mathf.Abs(pos.y - groundHeight) >= myFloat;
		}
		case ESkillConditionType.ElementNotExistCheck:
		{
			int num9 = conditionValue.get_Item(0);
			foreach (BaseElement existElement3 in executor.elementProperty.existElements)
			{
				if (!existElement3.free && existElement3.elementId == num9)
				{
					return false;
				}
			}
			return true;
		}
		case ESkillConditionType.WaterCheck:
		{
			WorldSceneManager.GetPositionHeight(executor.transform.position, out var _, out var waterDepth);
			float num = executor.characterControlProperty.MinSwimmingDepth();
			if (waterDepth >= num)
			{
				return false;
			}
			return true;
		}
		}
		return true;
	}

	public static T GetElementTriggerData<T>(EntityHandle source, EntityHandle self, EntityHandle target, EElementTriggerEventType type = EElementTriggerEventType.None, ConfigObject element = default(ConfigObject), EntityHandle creator = null) where T : ElementTriggerDataBase
	{
		T val = ClassManager.Get<T>();
		val.source = source;
		val.self = self;
		val.target = target;
		val.elementParams = element;
		val.triggerEventType = type;
		val.creator = creator;
		return val;
	}

	public static void InvokeTriggerElementHandle(ElementTriggerDataBase triggerData)
	{
		AliveEntity entity = triggerData.self.GetEntity<AliveEntity>();
		if (entity != null && entity.data.isMainControl)
		{
			triggerData.self.GetEntity<AliveEntity>()?.handler?.InvokeTriggerEventElementHandler(triggerData);
		}
	}

	public static void InvokeTriggerElementHandle(EntityHandle source, EntityHandle self, EntityHandle target, EElementTriggerEventType type, ConfigObject element = default(ConfigObject))
	{
		using (new ProfilerScopeName("InvokeTriggerElementHandle"))
		{
			using ElementTriggerDataBase triggerData = GetElementTriggerData<ElementTriggerDataBase>(source, self, target, type, element);
			InvokeTriggerElementHandle(triggerData);
		}
	}

	public static void InvokeTriggerElement_ElementHandle(EntityHandle source, EntityHandle self, EntityHandle target, EElementTriggerEventType type, int elementConfigID, ConfigObject element = default(ConfigObject))
	{
		using ElementTriggerData_Element elementTriggerData_Element = GetElementTriggerData<ElementTriggerData_Element>(source, self, target, type, element);
		elementTriggerData_Element.ElementConfigID = elementConfigID;
		InvokeTriggerElementHandle(elementTriggerData_Element);
	}

	public static void InvokeTriggerElement_DamageHandle(EntityHandle source, EntityHandle self, EntityHandle target, EElementTriggerEventType type, DamageElementBase damageElement)
	{
		IConfigTDamageElementParams iConfig = damageElement.iConfig;
		ConfigObject element = ((IAzurConfig)iConfig).AsConfigObject();
		using ElementTriggerData_Damage elementTriggerData_Damage = GetElementTriggerData<ElementTriggerData_Damage>(source, self, target, type, element, damageElement.GetCreator());
		elementTriggerData_Damage.ElementConfigID = iConfig.elementConfigId;
		elementTriggerData_Damage.DamageType = iConfig.damageType;
		elementTriggerData_Damage.DamageElementalType = iConfig.damageElementalType;
		elementTriggerData_Damage.SkillId = damageElement.skillInfo.skillId;
		elementTriggerData_Damage.SkillSlot = damageElement.skillInfo.skillSlot;
		elementTriggerData_Damage.sourceParam = damageElement.skillInfo.sourceParam;
		elementTriggerData_Damage.opTimeMs = damageElement.elementVerifyInfo.opTime;
		InvokeTriggerElementHandle(elementTriggerData_Damage);
	}

	public static void InvokeTriggerElement_DamageHandle(EntityHandle source, EntityHandle self, EntityHandle target, EElementTriggerEventType type, ConfigObject element, IConfigTDamageElementParams config)
	{
		using ElementTriggerData_Damage elementTriggerData_Damage = GetElementTriggerData<ElementTriggerData_Damage>(source, self, target, type, element);
		elementTriggerData_Damage.ElementConfigID = config.elementConfigId;
		elementTriggerData_Damage.DamageType = config.damageType;
		elementTriggerData_Damage.DamageElementalType = config.damageElementalType;
		InvokeTriggerElementHandle(elementTriggerData_Damage);
	}

	public static void InvokeTriggerElement_SkillHandle(EntityHandle source, EntityHandle self, EntityHandle target, EElementTriggerEventType type, int skillSlot, int skillID, ConfigObject element = default(ConfigObject))
	{
		using ElementTriggerData_Skill elementTriggerData_Skill = GetElementTriggerData<ElementTriggerData_Skill>(source, self, target, type, element);
		elementTriggerData_Skill.SkillSlot = skillSlot;
		elementTriggerData_Skill.SkillId = skillID;
		InvokeTriggerElementHandle(elementTriggerData_Skill);
	}

	public static void InvokeTriggerElement_MountMoveType(EntityHandle source, EntityHandle self, EntityHandle target, EElementTriggerEventType type, int preType, int curType, ConfigObject element = default(ConfigObject))
	{
		using ElementTriggerData_Mount elementTriggerData_Mount = GetElementTriggerData<ElementTriggerData_Mount>(source, self, target, type, element);
		elementTriggerData_Mount.PreMountState = preType;
		elementTriggerData_Mount.CurrMountState = curType;
		InvokeTriggerElementHandle(elementTriggerData_Mount);
	}

	public static void DodgeEnterWitchTime(EntityHandle heroEntity, ulong evadeRelatedSkillIndex)
	{
		using (new ProfilerScopeName("DodgeEnterWitchTime"))
		{
			EntityHandle player = heroEntity.GetEntity<HeroEntity>().GetPlayer();
			if (heroEntity.GetEntity<HeroEntity>().data.isMainControl && (player == null || player.GetEntity<PlayerEntity>().IsInBattleSwitchState()))
			{
				heroEntity.GetEntity<HeroEntity>().data.aliveProperty.SetSp(heroEntity.GetEntity<HeroEntity>().data.aliveProperty.sp + BattleConfigManager.Data.switchTimeAttackRevertSp);
				if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
				{
					TimeScaleManager.SetGlobalTimeScaleCurve(BattleConfigManager.Data.dodgeWitchTimeTimeScale, BattleConfigManager.Data.dodgeWitchTimeDuration, TimeScalePriority.Dodge);
				}
				if (BattleConfigManager.Data.dodgeWitchTimeInjectElement > 0)
				{
					ConfigObject element = SkillConfigManager.GetElement(BattleConfigManager.Data.dodgeWitchTimeInjectElement);
					CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
					{
						relatedIndex = evadeRelatedSkillIndex,
						skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
						source_id = 1L,
						opTime = (ulong)TimeUtility.NowMillisecond
					};
					IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
					element2.SetExecutor(heroEntity, heroEntity, heroEntity);
					element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
					heroEntity.GetEntity<HeroEntity>().Execute(element2);
				}
				if (!string.IsNullOrEmpty(BattleConfigManager.Data.dodgeWitchTimeFxPath))
				{
					EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
					effectTransmitArgs.id = EffectManager.GetEffectId();
					effectTransmitArgs.offset = Vector3.zero;
					effectTransmitArgs.euler = Vector3.zero;
					effectTransmitArgs.bindPoint = "vfx_central";
					effectTransmitArgs.bindType = EEffectBindType.Local;
					effectTransmitArgs.duration = 5000;
					effectTransmitArgs.path = BattleConfigManager.Data.dodgeWitchTimeFxPath;
					effectTransmitArgs.resourceId = BattleConfigManager.Data.dodgeWitchTimeFxPath.GetHashCode();
					effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
					effectTransmitArgs.freezeRotX = false;
					effectTransmitArgs.freezeRotY = false;
					effectTransmitArgs.freezeRotZ = false;
					effectTransmitArgs.effectType = EffectType.Normal;
					effectTransmitArgs.scale = Vector3.one;
					effectTransmitArgs.startFrame = 0;
					effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
					effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
					heroEntity.GetEntity<HeroEntity>().Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
					effectTransmitArgs.Free();
				}
				CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
				cSClientBehaviourRecord.key = 13089u;
				cSClientBehaviourRecord.args = new uint[1] { 1u };
				NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord, null, isMask: false);
				heroEntity.GetEntity<HeroEntity>().Transmit(ETransmitType.EnterWitchTime, null);
				MediaPackUtility.CustomMediaPackPlay(heroEntity, EMediaPackBattleEvent.PerfectEvade);
			}
		}
	}

	public static void PetBreakReadyFx(EntityHandle petEntity)
	{
		MediaPackUtility.CustomMediaPackPlay(petEntity, EMediaPackBattleEvent.PetBreakReady);
	}

	public static void EvadeAttackFx(EntityHandle heroEntity)
	{
		if (!string.IsNullOrEmpty(BattleConfigManager.Data.dodgeWitchAttackFxPath))
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = EffectManager.GetEffectId();
			effectTransmitArgs.offset = Vector3.zero;
			effectTransmitArgs.euler = Vector3.zero;
			effectTransmitArgs.bindPoint = "vfx_central";
			effectTransmitArgs.bindType = EEffectBindType.Local;
			effectTransmitArgs.duration = 5000;
			effectTransmitArgs.path = BattleConfigManager.Data.dodgeWitchAttackFxPath;
			effectTransmitArgs.resourceId = BattleConfigManager.Data.dodgeWitchAttackFxPath.GetHashCode();
			effectTransmitArgs.freezeRotX = false;
			effectTransmitArgs.freezeRotY = false;
			effectTransmitArgs.freezeRotZ = false;
			effectTransmitArgs.effectType = EffectType.Normal;
			effectTransmitArgs.scale = Vector3.one;
			effectTransmitArgs.startFrame = 0;
			effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
			effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
			effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
			heroEntity.GetEntity<AliveEntity>().Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
			effectTransmitArgs.Free();
			MediaPackUtility.CustomMediaPackPlay(heroEntity, EMediaPackBattleEvent.CounterAttack);
		}
	}

	public static void SwitchEnterWitchTime(EntityHandle heroEntity, EntityHandle exitEntity)
	{
		EntityHandle player = heroEntity.GetEntity<AliveEntity>().GetPlayer();
		if (player == null || player.GetEntity<PlayerEntity>().IsInBattleSwitchState())
		{
			if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
			{
				TimeScaleManager.SetGlobalTimeScaleCurve(BattleConfigManager.Data.switchWitchTimeTimeScale, BattleConfigManager.Data.switchWitchTimeDuration, TimeScalePriority.PlayerSwitch);
			}
			if (BattleConfigManager.Data.switchWitchTimeInjectElement > 0)
			{
				ConfigObject element = SkillConfigManager.GetElement(BattleConfigManager.Data.switchWitchTimeInjectElement);
				CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
				{
					relatedIndex = 0uL,
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
					source_id = 2L,
					opTime = (ulong)TimeUtility.NowMillisecond
				};
				IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
				element2.SetExecutor(heroEntity, heroEntity, heroEntity);
				element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
				heroEntity.GetEntity<AliveEntity>().Execute(element2);
				CustomBattleVerifyInfo verifyInfo2 = new CustomBattleVerifyInfo
				{
					relatedIndex = 0uL,
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
					source_id = 3L,
					opTime = (ulong)TimeUtility.NowMillisecond
				};
				IElement element3 = ElementRuntimeTypeMap.ParseToElement(element);
				element3.SetExecutor(exitEntity, exitEntity, exitEntity);
				element3?.Parse(element, SkillSourceStruct.s_default, verifyInfo2);
				exitEntity.GetEntity<AliveEntity>().Execute(element3);
			}
			if (!string.IsNullOrEmpty(BattleConfigManager.Data.switchWitchTimeFxPath))
			{
				EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
				effectTransmitArgs.id = EffectManager.GetEffectId();
				effectTransmitArgs.offset = Vector3.zero;
				effectTransmitArgs.euler = Vector3.zero;
				effectTransmitArgs.bindPoint = "vfx_central";
				effectTransmitArgs.bindType = EEffectBindType.Local;
				effectTransmitArgs.duration = 5000;
				effectTransmitArgs.path = BattleConfigManager.Data.switchWitchTimeFxPath;
				effectTransmitArgs.resourceId = BattleConfigManager.Data.switchWitchTimeFxPath.GetHashCode();
				effectTransmitArgs.freezeRotX = false;
				effectTransmitArgs.freezeRotY = false;
				effectTransmitArgs.freezeRotZ = false;
				effectTransmitArgs.effectType = EffectType.Normal;
				effectTransmitArgs.scale = Vector3.one;
				effectTransmitArgs.startFrame = 0;
				effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
				effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
				effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
				heroEntity.GetEntity<AliveEntity>().Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
				effectTransmitArgs.Free();
			}
		}
	}

	public static ConfigSkillControlData LoadSkillConfigWithFallback(SkillProperty skillProperty, int originalSkillId, out int configSkillId)
	{
		configSkillId = skillProperty.GetMappedSkillId(originalSkillId, out var gradeSkillId);
		ConfigSkillControlData byId = SkillConfigManager.GetById(configSkillId);
		if (byId == null)
		{
			if (configSkillId != gradeSkillId)
			{
				configSkillId = gradeSkillId;
				byId = SkillConfigManager.GetById(configSkillId);
			}
			if (byId == null)
			{
				configSkillId = originalSkillId;
				byId = SkillConfigManager.GetById(configSkillId);
			}
		}
		return byId;
	}

	public static SkillProperty.Skill LoadSkill(EntityHandle entity, Dictionary<int, SkillPlayer> m_skills, int skillId, ESkillSlotType slot, int level = 1)
	{
		if (skillId <= 0)
		{
			return null;
		}
		AliveData data = entity.GetEntity<AliveEntity>().data;
		ConfigSkillControlData configSkillControlData = LoadSkillConfigWithFallback(data.skillProperty, skillId, out var configSkillId);
		TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(skillId, level);
		if (skillLevel == null)
		{
			TDSkill data2 = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(configSkillId);
			if (data2 != null && data2.parentSkill > 0)
			{
				skillLevel = TDSkillLevelTable.GetSkillLevel(data2.parentSkill, level);
				if (skillLevel != null)
				{
					level = skillLevel.level;
				}
				else
				{
					skillLevel = TDSkillLevelTable.GetSkillLevel(configSkillId, 1);
					level = 1;
				}
			}
			else
			{
				skillLevel = TDSkillLevelTable.GetSkillLevel(skillId, 1);
			}
		}
		if (configSkillControlData != null && skillLevel != null)
		{
			TDSkill data3 = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillLevel.skillId);
			TDSkillsubLogic data4 = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(configSkillId);
			SkillProperty.Skill skill = GetSkill<SkillProperty.Skill>(entity, configSkillControlData, data3, data4, (int)slot, skillId, skillId);
			skill.SetLevel(level);
			SkillTargetRecord record = ClassManager.Get<SkillTargetRecord>();
			data.skillSyncInfo.AddSkillTargetRecord(skillId, record);
			data.skillProperty.skills.Add(skill);
			if (!m_skills.ContainsKey(skillId))
			{
				SkillPlayer skillPlayer = ClassManager.Get<SkillPlayer>();
				skillPlayer.Initialize(entity, configSkillControlData, SkillUpdateType.NormalSkill, level);
				skill.SetSkillPlayer(skillPlayer);
				m_skills.Add(skillId, skillPlayer);
			}
			return skill;
		}
		_ = skillLevel == null;
		_ = configSkillControlData == null;
		return null;
	}

	public static T GetSkill<T>(EntityHandle entity, ConfigSkillControlData config, TDSkill skillConfig, TDSkillsubLogic logicConfig, int slot, int skillGroupId, int originalSkillId = 0) where T : SkillProperty.Skill
	{
		AliveData data = entity.GetEntity<AliveEntity>().data;
		T val = ClassManager.Get<T>();
		val.id = ((originalSkillId > 0) ? originalSkillId : config.skillId);
		val.SetOwner(entity);
		SkillCDManager.InitSkillCoolDownFromConfig(data, val, logicConfig, slot);
		val.coolDown.SetOwner(val);
		val.coolDown.SetAliveProperty(data.aliveProperty);
		data.aliveProperty.SetSkillMinCdPer(GetMicCdPer(data.entityType));
		val.conditionValue.Clear();
		for (int i = 0; i < logicConfig.GetConditionValue().Count; i++)
		{
			val.conditionValue.Add(logicConfig.GetConditionValue().get_Item(i));
		}
		val.conditionType = (ESkillConditionType)logicConfig.conditionType;
		val.skillDistance = logicConfig.useDirection;
		val.priority = logicConfig.priority;
		val.skillConfig = skillConfig;
		val.config = logicConfig;
		val.isPassive = config.playOnAwake || logicConfig.skillLogicType == 6;
		MyFloat myFloat = 1000;
		val.selfCDGroup = logicConfig.selfCDGroup;
		val.selfCD = logicConfig.selfCD / myFloat;
		val.publicCDGroup = logicConfig.publicCDGroup;
		val.publicCD = logicConfig.publicCD / myFloat;
		val.GCD = logicConfig.gCD / myFloat;
		val.aiCastPriority = logicConfig.castPriority;
		val.aiCastWeight = logicConfig.castPriorityWeight;
		val.attackTokenNeeded = logicConfig.aiToken;
		val.emotionIndex = logicConfig.emotionIndex;
		return val;
	}

	public static int GetMicCdPer(EEntityType entityType)
	{
		int result = 10000;
		IReadOnlyList<int> readOnlyList = TDGameExtend.listVal(TDGameTable.GetData("SKILL_MIN_CD_PER"));
		switch (entityType)
		{
		case EEntityType.Hero:
			result = readOnlyList.get_Item(0);
			break;
		case EEntityType.Pet:
			result = readOnlyList.get_Item(1);
			break;
		case EEntityType.Monster:
			result = readOnlyList.get_Item(2);
			break;
		case EEntityType.KiBo:
			result = readOnlyList.get_Item(2);
			break;
		case EEntityType.KiBoMonster:
			result = readOnlyList.get_Item(1);
			break;
		}
		return result;
	}

	public static TKnockBackSubGroup GetKnockBackConfigById(int id, int force)
	{
		List<TKnockBackGroup> list = BattleConfigManager.KnockData.list;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).id != id)
			{
				continue;
			}
			TKnockBackGroup tKnockBackGroup = list.get_Item(i);
			for (int num = tKnockBackGroup.subGroups.Count - 1; num >= 0; num--)
			{
				if (force >= tKnockBackGroup.subGroups.get_Item(num).force)
				{
					return tKnockBackGroup.subGroups.get_Item(num);
				}
			}
			return tKnockBackGroup.subGroups.get_Item(0);
		}
		return list.get_Item(0).subGroups.get_Item(0);
	}

	public static void UpdateSkillFrame(float deltaTime, ref float remainderTime, out int _updateCount)
	{
		float num = remainderTime + deltaTime;
		remainderTime = num % TimeManager.fixedDeltaTime;
		_updateCount = Mathf.RoundToInt((num - remainderTime) / TimeManager.fixedDeltaTime);
		if (_updateCount > TimeManager.maxFixedUpdateFrame)
		{
			_updateCount--;
			remainderTime += TimeManager.fixedDeltaTime;
		}
	}

	public static void UpdateBullet(float deltaTime, float fixedDeltaTime, ref float remainderTime, out int _updateCount)
	{
		float num = remainderTime + deltaTime;
		remainderTime = num % fixedDeltaTime;
		_updateCount = (int)((num - remainderTime) / fixedDeltaTime);
	}

	public static void EnterFreezeFrame(int frame, bool stopEffect, bool stopHitEffect, BaseData data, MyCurve timescaleCurve, int iFrame = -1, bool ignoreGlobalTimeScale = false)
	{
		FreezeManager.Start(data.entityId, new FreezeManager.FreezeData
		{
			frame = frame,
			stopEffect = stopEffect,
			stopHitEffect = stopHitEffect,
			iFrame = iFrame,
			curve = timescaleCurve,
			ignoreGlobalTimeScale = ignoreGlobalTimeScale
		});
	}

	public static void CastSkill(EntityHandle entity, int skillId, bool isForce)
	{
		SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skillId;
		skillTransmitArgs.isRotateToTarget = false;
		if (entity.GetEntity<AliveEntity>().data.lockTarget != null)
		{
			Vector3 normalized = (entity.GetEntity<AliveEntity>().data.lockTarget.GetEntity<AliveEntity>().data.transform.position - entity.GetEntity<AliveEntity>().data.transform.position).normalized;
			skillTransmitArgs.direction = new MyVector2(normalized.x, normalized.z);
		}
		if (isForce)
		{
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ForceSkillStart, skillTransmitArgs);
		}
		else
		{
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		}
	}

	public static void StopSkill(EntityHandle entity, bool stopNormalAttack = true)
	{
		SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = stopNormalAttack;
		entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		skillStopTransmitArgs.Free();
	}

	public static int GetLeaveSkillInterruptFrame(EntityHandle entityHandle)
	{
		HeroEntity entity = entityHandle.GetEntity<HeroEntity>();
		if (entity == null || entity.IsDataNull())
		{
			return -1;
		}
		SkillProperty skillProperty = entity.data.skillProperty;
		if (skillProperty == null)
		{
			return -1;
		}
		if (skillProperty.GetSkillBySlot(201) == null)
		{
			return -1;
		}
		return entity.data.heroConfig.exitSkillInterruptFrame;
	}

	public static bool IsLeaveSkillInterruptable(EntityHandle entityHandle)
	{
		HeroEntity entity = entityHandle.GetEntity<HeroEntity>();
		if (entity == null || entity.IsDataNull())
		{
			return false;
		}
		HeroData data = entity.data;
		if (data.skillSyncInfo.curSkillSlot != 201)
		{
			return false;
		}
		if (data.skillSyncInfo.curSkillId <= 0)
		{
			return false;
		}
		int leaveSkillInterruptFrame = GetLeaveSkillInterruptFrame(entityHandle);
		if (leaveSkillInterruptFrame <= 0)
		{
			return false;
		}
		return data.skillSyncInfo.curFrame >= leaveSkillInterruptFrame;
	}

	private static bool IsHomeSkill(EntityHandle entity, int skillId)
	{
		if (entity.entity is HeroEntity heroEntity)
		{
			return TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetData(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(heroEntity.data.UUID, heroEntity.data.configId)).battleInfo).GetHomeSkillList()?.Contains(skillId) ?? false;
		}
		return false;
	}

	public static void CastSkill(EntityHandle entity, int skillId)
	{
		if (IsHomeSkill(entity, skillId) && CanInterruptSkill(entity, EInputEventType.HomeSkill, Vector2.zero))
		{
			SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
			skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
			skillEventTransmitArgs.inputControlType = EInputEventType.HomeSkill;
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
			skillEventTransmitArgs.Free();
		}
		CastSkill(entity, skillId, isForce: false);
	}

	public static void SetForceReceiveInput(EntityHandle entity, int type, bool isEnable)
	{
		entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput((EInputEventType)type, isEnable);
	}

	public static void CastNextSkill(EntityHandle entity, int skillId, int skillIndex)
	{
		SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.nextSkillId = skillId;
		skillStopTransmitArgs.nextSkillIndex = skillIndex;
		entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		skillStopTransmitArgs.Free();
	}

	public static bool IsElementReleaseOnSkillStop(int skillId, int elementId)
	{
		TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId);
		if (data == null)
		{
			return false;
		}
		foreach (int item in data.GetCleanupElementsOnSkillEndCache())
		{
			if (elementId == item)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CanInterruptSkill(EntityHandle hero, EInputEventType type, Vector2 dir)
	{
		if (hero == null)
		{
			return false;
		}
		if (!hero.GetEntity<AliveEntity>().data.controlProperty.interruptSkill)
		{
			return false;
		}
		if (type == EInputEventType.Move && dir == Vector2.zero)
		{
			return false;
		}
		switch (type)
		{
		case EInputEventType.Skill1:
			return false;
		case EInputEventType.Attack:
			if (hero.GetEntity<AliveEntity>().data.skillSyncInfo.inContinuousAttack || hero.GetEntity<AliveEntity>().data.skillSyncInfo.eventBridgeInterrupt)
			{
				return false;
			}
			break;
		}
		if (type == EInputEventType.PetPuzzleSkill)
		{
			return false;
		}
		return true;
	}

	public static bool CheckSkillAnimationClipLoaded(EntityHandle entity, int skillId)
	{
		if (entity.GetEntity<AliveEntity>().GetSystem<AliveSkillSystem>().TryGetSkillPlayer(skillId, out var skillPlayer))
		{
			int index = 0;
			index = CalcSkillIndex(entity.GetEntity<AliveEntity>().data, index, skillPlayer);
			return skillPlayer.CheckSkillAnimationClipLoaded(index);
		}
		return false;
	}

	public static bool IsKiboNestCoopScaleChange(int skillId, out float scale, EntityHandle sourceEntity)
	{
		scale = 0f;
		TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId);
		if (data == null)
		{
			return false;
		}
		if (sourceEntity == null || sourceEntity.GetEntity<KiBoBossEntity>() == null)
		{
			return false;
		}
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.NestCoop && data.kiboNestCoopScale > 0f)
		{
			scale = data.kiboNestCoopScale;
			return true;
		}
		return false;
	}

	public static int CalcSkillIndex(AliveData data, int index, SkillPlayer skillPlayer)
	{
		int num = -1;
		if (data.unitConfig != null)
		{
			num = data.unitConfig.skillBodyTag;
		}
		if (num > 0 && index == 0)
		{
			return skillPlayer.GetIndexBySubSkillId(num);
		}
		return index;
	}

	public static void CutGrass(Vector3 src, Vector3 center, Vector3 halfExtents, Quaternion rotation, PlantManager.PlantCutGrassOption option = default(PlantManager.PlantCutGrassOption))
	{
		PerformCutGrass(src, new PlantManager.PlantQueryShape
		{
			type = PlantManager.PlantQueryShapeType.RectXZ,
			rectCenter = center,
			rectExtents = halfExtents,
			rectRotation = rotation
		}, option);
	}

	public static void CutGrass(Vector3 src, Vector3 center, float radius, PlantManager.PlantCutGrassOption option = default(PlantManager.PlantCutGrassOption))
	{
		PerformCutGrass(center, new PlantManager.PlantQueryShape
		{
			type = PlantManager.PlantQueryShapeType.CircleXZ,
			center = center,
			radius = radius
		}, option);
	}

	public static void CutGrass(Vector3 src, Vector3 center, float radius, Vector3 direction, float angle, PlantManager.PlantCutGrassOption option = default(PlantManager.PlantCutGrassOption))
	{
		PerformCutGrass(src, new PlantManager.PlantQueryShape
		{
			type = PlantManager.PlantQueryShapeType.SectorXZ,
			center = center,
			radius = radius,
			direction = direction,
			angle = angle
		}, option);
	}

	private static void PerformCutGrass(float3 src, PlantManager.PlantQueryShape shape, PlantManager.PlantCutGrassOption option = default(PlantManager.PlantCutGrassOption))
	{
		if (!WorldSceneManager.IsSceneCutGrassEnabled())
		{
			return;
		}
		NativeList<PlantCutHitV2> nativeList = WorldSceneManager.CutGrass(shape, option);
		for (int i = 0; i < nativeList.Length; i++)
		{
			PlantCutHitV2 cutHit = nativeList.get_Item(i);
			string text = kCutGrassParticlePath.RandomElement();
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			EffectManager.FreeEffectHandleRef(EffectManager.GetEffectHandleRef(text, isAsync: false, (IEffect effect, EffectPool.EffectHandleRef effectRef) =>
			{
				effect.transform.SetParent(null);
				effect.transform.position = cutHit.position + ULowDiscrepancySequences.Halton3D((uint)i) * 0.1f;
				effect.transform.rotation = quaternion.LookRotation(math.normalize(cutHit.position - src + ULowDiscrepancySequences.Halton3D((uint)(i + 1024)) * 2f), Vector3.up);
				effect.transform.localScale = Vector3.one * math.lerp(0.75f, 0.95f, ULowDiscrepancySequences.Halton((uint)i, kmath.kPrimes128[3]));
				Animator componentInChildren = effect.transform.GetComponentInChildren<Animator>();
				if (componentInChildren != null)
				{
					componentInChildren.speed = math.lerp(1.2f, 1.6f, ULowDiscrepancySequences.Halton((uint)(i + 1024), kmath.kPrimes128[5]));
				}
				effect.Play();
			}, Macro.EffectIgnoreFlag.IgnorePriority), 4500);
		}
	}
}
