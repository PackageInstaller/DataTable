using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using cfg;
using cfg.common;

namespace Alux.Runtime;

public class AOETriggerHitDuration : DurationEventNode, IAOETriggerHitDuration, IResetable
{
	[AluxLabel("AOE 无实体的配置表ID")]
	public int DamageCfgID;

	private int TargetFilterCfgID;

	private BDSource BDSource;

	[AluxLabel("发起者ID")]
	public uint OriginEntityID;

	private bool isInit;

	private bool _isWillRemove;

	private bool isDebugInfo;

	private NormalDamageBehavior _normalDamageBehavior = new NormalDamageBehavior();

	private RankFactor RankFactor;

	private float3 effectScale = new float3(1f, 1f, 1f);

	private AOEFromParams _fromParams;

	private bool _isNeedNotify;

	private Action<MovementConfigBase, object> _afterLoadAssetAction;

	public bool isInited
	{
		get
		{
			return isInit;
		}
		set
		{
			isInit = value;
		}
	}

	public bool isWillRemove
	{
		get
		{
			return _isWillRemove;
		}
		set
		{
			_isWillRemove = value;
		}
	}

	public AOETriggerHitDuration()
	{
		_afterLoadAssetAction = AfterLoadAssetAction;
	}

	public void Reset()
	{
		isInit = false;
		_isWillRemove = false;
		DamageCfgID = 0;
		TargetFilterCfgID = 0;
		OriginEntityID = 0u;
		effectScale = new float3(1f, 1f, 1f);
		_isNeedNotify = false;
		BDSource = default;
		_normalDamageBehavior.OnReset();
		_fromParams.OnReset();
	}

	public void OnInitFromOther(AOEFromParams fromParams, int damageCfgID)
	{
		if (DamageCfgID == 0)
		{
			DamageCfgID = damageCfgID;
		}
		RankFactor = new RankFactor(fromParams.dynParams.RankFactorThousand);
		Tables tables = NormalDamageBehavior.CheckAnalysisParam(AttachedWorld, DamageCfgID);
		if (tables != null)
		{
			_normalDamageBehavior.OnReset();
			_normalDamageBehavior.AnalysisParam(AttachedWorld, tables, DamageCfgID);
			_normalDamageBehavior.DamageParams.DamageNum = GamePlayStaticUtils.ApplyPropertyModifier(AttachedWorld, EPropertyEnum.AreaDamageDetailDamageRate, _normalDamageBehavior.DamageParams.DamageNum, fromParams.CasterId, _normalDamageBehavior.GamePlayTagContainer);
			_normalDamageBehavior.DamageEffectParams.DamageRadius = GamePlayStaticUtils.ApplyPropertyModifier(AttachedWorld, EPropertyEnum.AreaDamageDetailRadiusRate, _normalDamageBehavior.DamageEffectParams.DamageRadius, fromParams.CasterId, _normalDamageBehavior.GamePlayTagContainer);
			_normalDamageBehavior.DamageParams.DamageNum = RankFactor.Modify(_normalDamageBehavior.DamageParams.DamageNum);
			TargetFilterCfgID = _normalDamageBehavior.TargetFilterType;
			_fromParams = fromParams;
			InitImpl();
		}
		else
		{
			isInit = false;
		}
	}

	public override void OnInit()
	{
		InitImpl();
	}

	private void InitImpl()
	{
		isInit = true;
		_ = isDebugInfo;
		float damageRadius = _normalDamageBehavior.DamageEffectParams.DamageRadius;
		effectScale = new float3(damageRadius * 2f, damageRadius * 2f, damageRadius * 2f);
		SkillDamageCfg skillDamageCfg = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillDamageCfg.Get(DamageCfgID);
		if (skillDamageCfg != null && skillDamageCfg.EffectBindMode.Count >= 3)
		{
			effectScale.x = ((skillDamageCfg.EffectBindMode.get_Item(0) == 1) ? 1f : effectScale.x);
			effectScale.y = ((skillDamageCfg.EffectBindMode.get_Item(0) == 1) ? 1f : effectScale.y);
			effectScale.z = ((skillDamageCfg.EffectBindMode.get_Item(0) == 1) ? 1f : effectScale.z);
		}
		BDSource = _fromParams.BDSource;
	}

	public override void OnEnter(Action action, LineTrack lineTrack)
	{
		if (!isInit)
		{
			return;
		}
		base.OnEnter(action, lineTrack);
		if (AttachedWorld?.GetEntity(OriginEntityID) == null || !(ReliableMsgManager.Alloc(ReliableEventIndex<AreaDamageDetailEffectNotifyReliable>.Index) is AreaDamageDetailEffectNotifyReliable areaDamageDetailEffectNotifyReliable))
		{
			return;
		}
		areaDamageDetailEffectNotifyReliable.ConfigID = DamageCfgID;
		areaDamageDetailEffectNotifyReliable.OwnerEntityId = _fromParams.OwnerId;
		areaDamageDetailEffectNotifyReliable.WorldPosition = _fromParams.spawnPosition;
		_isNeedNotify = false;
		SpawnWorldPositionEffect(_normalDamageBehavior.DamageEffectParams.EffectIndex, areaDamageDetailEffectNotifyReliable);
		SpawnWorldPositionAudioEffect(_normalDamageBehavior.AudioEventName, areaDamageDetailEffectNotifyReliable);
		SpawnWorldPositionCameraShakeEffect(_normalDamageBehavior.CreateCameraShake, areaDamageDetailEffectNotifyReliable);
		if (TargetFilterCfgID != 0)
		{
			List<uint> targetEntityList = CollectionPool<List<uint>, uint>.Get();
			ApplyCheckTargetFilter(ref targetEntityList);
			if (targetEntityList != null && targetEntityList.Count > 0)
			{
				RealApplyDamageInRange(targetEntityList, areaDamageDetailEffectNotifyReliable);
				RealApplyPassiveGroupInRange(targetEntityList);
				RealApplyPassiveInRange(targetEntityList);
				RealApplyMoveInRange(targetEntityList);
			}
			else
			{
				_ = isDebugInfo;
			}
			targetEntityList?.Clear();
			CollectionPool<List<uint>, uint>.Release(targetEntityList);
		}
		else
		{
			_ = _normalDamageBehavior.DamageEffectParams;
		}
		if (_isNeedNotify)
		{
			ReliableEventUtil.ServerSendReliableEvent(AttachedWorld, areaDamageDetailEffectNotifyReliable);
		}
		else
		{
			ReliableEventUtil.ReleaseReliableEvent(areaDamageDetailEffectNotifyReliable);
		}
	}

	private void ApplyCheckTargetFilter(ref List<uint> targetEntityList)
	{
		if (targetEntityList == null)
		{
			return;
		}
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		float3 startEntityPos = float3.zero;
		Entity entity = AttachedWorld.GetEntity(_fromParams.OwnerId);
		if (entity != null)
		{
			BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent, Game>();
			CombatActor combatActor = component?.BaseCombatActor;
			if (component != null && combatActor != null)
			{
				startEntityPos = ((math.length(_fromParams.spawnPosition) > 0f) ? _fromParams.spawnPosition : combatActor.GetLogicPos());
			}
		}
		int targetFilterCfgID = TargetFilterCfgID;
		TargetFilterContext targetFilterContext = new TargetFilterContext(AttachedWorld, _fromParams.OwnerId, _fromParams.OwnerId, startEntityPos, math.mul(_fromParams.spawnRotation, float3.forward));
		if (_normalDamageBehavior.IsOverrideFilterRadius)
		{
			targetFilterContext.CustomRadius(_normalDamageBehavior.DamageEffectParams.DamageRadius);
		}
		TargetFilterUtils.GetEntityWithFilterPrefab(AttachedWorld, targetFilterCfgID, targetFilterContext, list);
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (AoeUtils.CheckEntityAttackableToAoe(AttachedWorld, list.get_Item(i)))
				{
					targetEntityList.Add(list.get_Item(i).ID);
				}
			}
		}
		list?.Clear();
		CollectionPool<List<Entity>, Entity>.Release(list);
	}

	private void RealApplyDamageInRange(List<uint> targetEntityList, AreaDamageDetailEffectNotifyReliable notify)
	{
		if (!isInit)
		{
			return;
		}
		for (int i = 0; i < targetEntityList.Count; i++)
		{
			Entity entity = AttachedWorld.GetEntity(targetEntityList.get_Item(i));
			if (entity != null && entity.HasTag(36))
			{
				ApplyRadialDamageInfo.ApplyDamageByID(AttachedWorld, entity.ID, _fromParams.OwnerId, _normalDamageBehavior, 0, _fromParams.spawnPosition, BDSource);
				SpawnHitEffect(entity, _normalDamageBehavior.DamageEffectParams.HitEffectIndex, _normalDamageBehavior.DamageEffectParams.SocketNameIndex, notify);
				_ = isDebugInfo;
			}
		}
	}

	private void RealApplyPassiveGroupInRange(List<uint> targetEntityList)
	{
		if (!isInit || _normalDamageBehavior.TbAddPassiveGroupList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < targetEntityList.Count; i++)
		{
			Entity entity = AttachedWorld.GetEntity(targetEntityList.get_Item(i));
			if (entity == null || !entity.HasTag(36))
			{
				continue;
			}
			for (int j = 0; j < _normalDamageBehavior.TbAddPassiveGroupList.Count; j++)
			{
				int passiveGroupID = _normalDamageBehavior.TbAddPassiveGroupList.get_Item(j);
				float originValue = (float)_normalDamageBehavior.TbAddPassiveGroupProbabilityList_Thousand.GetByIndex(j, 1000) * 0.001f;
				originValue = GamePlayStaticUtils.ApplyPropertyModifier(AttachedWorld, EPropertyEnum.ApplyPassiveGroupRate, originValue, _fromParams.OwnerId, _normalDamageBehavior.GamePlayTagContainer);
				originValue = RankFactor.Modify(originValue);
				if (originValue >= 1f || originValue >= RandomUtil.worldRandomFloat(0f, 1f))
				{
					PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
					passiveGroupFromParams.CasterEntityId = _fromParams.OwnerId;
					passiveGroupFromParams.TargetEntityID = entity.ID;
					passiveGroupFromParams.PassiveGroupID = passiveGroupID;
					passiveGroupFromParams.BDSource = BDSource;
					PassiveGroupFromParams pParams = passiveGroupFromParams;
					PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams);
					_ = isDebugInfo;
				}
			}
		}
	}

	private void RealApplyPassiveInRange(List<uint> targetEntityList)
	{
		if (!isInit || _normalDamageBehavior.TbAddPassiveList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < targetEntityList.Count; i++)
		{
			Entity entity = AttachedWorld.GetEntity(targetEntityList.get_Item(i));
			if (entity == null || !entity.HasTag(36))
			{
				continue;
			}
			for (int j = 0; j < _normalDamageBehavior.TbAddPassiveList.Count; j++)
			{
				int skillId = _normalDamageBehavior.TbAddPassiveList.get_Item(j);
				float originValue = (float)_normalDamageBehavior.TbAddPassiveProbabilityList_Thousand.GetByIndex(j, 1000) * 0.001f;
				originValue = GamePlayStaticUtils.ApplyPropertyModifier(AttachedWorld, EPropertyEnum.ApplyPassiveGroupRate, originValue, _fromParams.OwnerId, _normalDamageBehavior.GamePlayTagContainer);
				originValue = RankFactor.Modify(originValue);
				Entity entity2 = AttachedWorld.GetEntity(_fromParams.OwnerId);
				if (originValue >= 1f || originValue >= RandomUtil.worldRandomFloat(0f, 1f))
				{
					PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
					fromParams.targetEntity = entity;
					fromParams.casterEntity = entity2;
					fromParams.skillId = skillId;
					fromParams.BDSource = BDSource;
					fromParams.RankFactorThousand = RankFactor.RankFactorThousand;
					PassiveSkillUtils.AddPassiveSkill(AttachedWorld, fromParams);
					_ = isDebugInfo;
				}
			}
		}
	}

	private void SpawnHitEffect(Entity targetEntity, int effectIndex, int socketNameIndex, AreaDamageDetailEffectNotifyReliable notify)
	{
		if (AttachedWorld != null && effectIndex != 0)
		{
			AreaDamageDetailHitEffectParam item = new AreaDamageDetailHitEffectParam
			{
				TargetEntityId = targetEntity.ID,
				EffectIndex = effectIndex,
				SocketNameIndex = socketNameIndex,
				Scale = effectScale
			};
			notify.HitEffects.Add(item);
			_isNeedNotify = true;
		}
	}

	private void SpawnWorldPositionEffect(int effectIndex, AreaDamageDetailEffectNotifyReliable notify)
	{
		if (effectIndex != 0)
		{
			notify.SpawnHitEffect.Scale = effectScale;
			_isNeedNotify = true;
		}
	}

	private void SpawnWorldPositionAudioEffect(string audioEvent, AreaDamageDetailEffectNotifyReliable notify)
	{
		if (!string.IsNullOrEmpty(audioEvent))
		{
			_isNeedNotify = true;
		}
	}

	private void SpawnWorldPositionCameraShakeEffect(string CreateCameraShake, AreaDamageDetailEffectNotifyReliable notify)
	{
		if (!string.IsNullOrEmpty(CreateCameraShake))
		{
			_isNeedNotify = true;
		}
	}

	private void RealApplyMoveInRange(List<uint> targetEntityList)
	{
		if (!isInit || _normalDamageBehavior.MoveConfigID == 0 || targetEntityList.Count == 0)
		{
			return;
		}
		int moveConfigID = _normalDamageBehavior.MoveConfigID;
		MoveConfigs moveConfigs = AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMoveConfigs.Get(moveConfigID);
		if (moveConfigs != null)
		{
			string assetPath = "";
			if (AttachedWorld.IsRunningClient() || AttachedWorld.IsStandalone)
			{
				assetPath = moveConfigs.ClientConfigName;
			}
			else if (AttachedWorld.IsRunningDedicatedServer())
			{
				assetPath = moveConfigs.ServerConfigPath;
			}
			AttachedWorld.GetService<IUnityAsioService>(EServiceType.AsioService).LoadAssetAsync(assetPath, _afterLoadAssetAction, targetEntityList);
		}
	}

	private void AfterLoadAssetAction(MovementConfigBase moveConfigs, object param)
	{
		if (isInit && moveConfigs != null && param is List<uint> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				RealApplyMove(list.get_Item(i), _fromParams.OwnerId, moveConfigs);
				_ = isDebugInfo;
			}
		}
	}

	private void RealApplyMove(uint targetEntityId, uint casterEntityId, MovementConfigBase moveConfigs)
	{
		Entity entity = AttachedWorld.GetEntity(targetEntityId);
		if (entity != null)
		{
			int moveDirectionType = _normalDamageBehavior.MoveDirectionType;
			int choseType = ((_normalDamageBehavior.TbMoveParamsB.Count <= 0) ? 1 : _normalDamageBehavior.TbMoveParamsB.get_Item(0));
			float3 realDirection = GetRealDirection(AttachedWorld, targetEntityId, casterEntityId, moveDirectionType, choseType);
			if (moveConfigs != null && moveConfigs is DisplacementCurveMoveConfig movementConfigBase && MoveUtil.GetCustomMovementConfigData(AttachedWorld, entity, moveConfigs) is CustomDisplacementCurveConfig customDisplacementCurveConfig)
			{
				customDisplacementCurveConfig.config.customMoveRotationEuler = math.degrees(quaternion.LookRotation(realDirection, float3.up).ToEular());
				MoveUtil.ChangeMoveState(AttachedWorld, AttachedWorld.GetEntity(targetEntityId), casterEntityId, movementConfigBase);
			}
		}
	}

	private float3 GetRealDirection(World world, uint targetEntityId, uint casterEntityId, int directionType, int choseType)
	{
		float3 float5 = float3.forward;
		Entity entity = world.GetEntity(targetEntityId);
		Entity entity2 = world.GetEntity(casterEntityId);
		if (entity == null || entity2 == null)
		{
			return float5;
		}
		BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent, Game>();
		BaseCombatActorComponent component2 = entity2.GetComponent<BaseCombatActorComponent, Game>();
		if (component != null && component2 != null)
		{
			switch (directionType)
			{
			case 0:
				float5 = component2.BaseCombatActor.GetLogicPos() - component.BaseCombatActor.GetLogicPos();
				BDUtils.DistanceIgnoreSmallY(ref float5, entity);
				float5 = math.normalizesafe(float5);
				break;
			case 1:
				float5 = component.BaseCombatActor.GetLogicPos() - component2.BaseCombatActor.GetLogicPos();
				BDUtils.DistanceIgnoreSmallY(ref float5, entity);
				float5 = math.normalizesafe(float5);
				break;
			case 2:
				float5 = component2.BaseCombatActor.GetLogicForwardVector();
				float5 = math.normalizesafe(float5);
				break;
			}
		}
		if (_normalDamageBehavior.TbMoveParamsB.Count > 0)
		{
			float num = ((_normalDamageBehavior.TbMoveParamsB.Count > 1) ? ((float)_normalDamageBehavior.TbMoveParamsB.get_Item(1) / 1000f) : 0f);
			float num2 = ((_normalDamageBehavior.TbMoveParamsB.Count > 2) ? ((float)_normalDamageBehavior.TbMoveParamsB.get_Item(2) / 1000f) : 0f);
			float num3 = ((_normalDamageBehavior.TbMoveParamsB.Count > 3) ? ((float)_normalDamageBehavior.TbMoveParamsB.get_Item(3) / 1000f) : 0f);
			float3 float6 = float3.up;
			if (choseType == 0 && world.GetEntity(targetEntityId) != null && component != null)
			{
				float6 = component.BaseCombatActor.GetLogicUpVector();
			}
			float3 float7 = math.cross(float5, float6);
			if (directionType == 2)
			{
				bool num4 = _normalDamageBehavior.TbMoveParamsB.Count > 4 && _normalDamageBehavior.TbMoveParamsB.get_Item(4) == 1;
				bool flag = _normalDamageBehavior.TbMoveParamsB.Count > 5 && _normalDamageBehavior.TbMoveParamsB.get_Item(5) == 1;
				float3 logicPos = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
				float3 logicPos2 = entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
				float3 y = math.normalizesafe(logicPos - logicPos2);
				if (num4 && math.dot(float6, y) < 0f)
				{
					float6 *= -1f;
				}
				if (flag && math.dot(float7, y) < 0f)
				{
					float7 *= -1f;
				}
			}
			return float5 * num + float6 * num2 + float7 * num3;
		}
		return float5;
	}

	public void OnInit(AOEFromParams @params, World world)
	{
		AttachedWorld = world;
		OriginEntityID = @params.OwnerId;
		OnInitFromOther(@params, @params.AOEId);
	}

	public void OnCreate()
	{
	}

	public void OnPlay()
	{
		OnEnter(null, null);
		_isWillRemove = true;
	}

	public void OnStop()
	{
	}

	public AOEFromParams GetParams()
	{
		return _fromParams;
	}
}
