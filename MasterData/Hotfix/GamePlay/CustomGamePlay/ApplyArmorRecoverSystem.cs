using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class ApplyArmorRecoverSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	private bool isConfigValid;

	protected GameModeLogicSystemBase _modeLogicSystemBase;

	public HashSet<uint> inForbiddenEntities = new HashSet<uint>();

	public HashSet<uint> inRoleShowVisualTag = new HashSet<uint>();

	public HashSet<uint> inRoleHideVisualTag = new HashSet<uint>();

	public HashSet<uint> NormalEntities = new HashSet<uint>();

	private Dictionary<uint, float> forbiddenTimers = new Dictionary<uint, float>();

	private Dictionary<uint, float> lastRecoverTimes = new Dictionary<uint, float>();

	private Dictionary<uint, float> RecoverTimersRole = new Dictionary<uint, float>();

	private Dictionary<uint, GameModeLogicSystemCfg.EAdditionalParamsOperationType> RecoverTimersTypeRole = new Dictionary<uint, GameModeLogicSystemCfg.EAdditionalParamsOperationType>();

	private List<int> applyHealTag = new List<int>();

	private float forbiddenRecoverTimeBase;

	private float normalRecoverTimeBase;

	private float recoverNumBase;

	private float forbiddenRecoverTimeRole;

	private float normalRecoverTimeRole;

	private float recoverNumRole;

	private float forbiddenRecoverTimeFinal;

	private float normalRecoverTimeFinal;

	private float recoverNumFinal;

	public ApplyArmorRecoverSystem()
		: base((IMatcher)Matcher.AllOfTags(1001))
	{
	}

	public void Initialize()
	{
		World world = GetWorld();
		_modeLogicSystemBase = GameModeLogicSystemUtrl.SpawnNew(world, EGameModeLogicSystemType.ApplyArmorRecoverSystem);
		if (_modeLogicSystemBase != null)
		{
			GameModeLogicSystemCfg systemCfg = _modeLogicSystemBase.SystemCfg;
			forbiddenRecoverTimeBase = ((systemCfg.ParamA.Count > 0) ? ((float)systemCfg.ParamA[0] / 1000f) : 0f);
			normalRecoverTimeBase = ((systemCfg.ParamB.Count > 0) ? ((float)systemCfg.ParamB[0] / 1000f) : 0f);
			recoverNumBase = ((systemCfg.ParamC.Count > 0) ? ((float)systemCfg.ParamC[0] / 1000f) : 0f);
			isConfigValid = true;
		}
	}

	protected override void Execute(Entity entity)
	{
		if (!isConfigValid)
		{
			return;
		}
		World world = GetWorld();
		if (!world.IsRunningClient() || world.IsStandalone)
		{
			uint iD = entity.ID;
			UpdateRoleVisibilityState(entity);
			if (IsForegroundRole(iD))
			{
				ProcessRecoveryLogic(world, iD);
			}
		}
	}

	private void UpdateRoleVisibilityState(Entity entity)
	{
		uint iD = entity.ID;
		bool num = entity.HasTag(46) && PawnUtil.IsAlive(entity);
		HashSet<uint> hashSet = inRoleShowVisualTag;
		HashSet<uint> hashSet2 = inRoleHideVisualTag;
		if (num)
		{
			if (!hashSet.Contains(iD))
			{
				hashSet.Add(iD);
				OnBecomeForeground(iD);
			}
			hashSet2.Remove(iD);
		}
		else
		{
			if (!hashSet2.Contains(iD))
			{
				hashSet2.Add(iD);
				OnBecomeBackground(iD);
			}
			hashSet.Remove(iD);
		}
	}

	private bool IsForegroundRole(uint entityId)
	{
		return inRoleShowVisualTag.Contains(entityId);
	}

	private void OnBecomeForeground(uint entityId)
	{
		if (!NormalEntities.Contains(entityId) && !inForbiddenEntities.Contains(entityId))
		{
			NormalEntities.Add(entityId);
			if (lastRecoverTimes.ContainsKey(entityId))
			{
				lastRecoverTimes[entityId] = 0f;
			}
			inForbiddenEntities.Remove(entityId);
			if (lastRecoverTimes.ContainsKey(entityId))
			{
				forbiddenTimers[entityId] = 0f;
			}
		}
	}

	private void OnBecomeBackground(uint entityId)
	{
		NormalEntities.Remove(entityId);
		inForbiddenEntities.Remove(entityId);
		if (lastRecoverTimes.ContainsKey(entityId))
		{
			lastRecoverTimes[entityId] = 0f;
		}
		if (lastRecoverTimes.ContainsKey(entityId))
		{
			forbiddenTimers[entityId] = 0f;
		}
	}

	private void ProcessRecoveryLogic(World world, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity != null)
		{
			CheckDamageEnterState(world, entityId, entity);
			if (inForbiddenEntities.Contains(entityId))
			{
				ProcessForbiddenState(entityId);
			}
			else if (NormalEntities.Contains(entityId))
			{
				ProcessNormalRecovery(world, entityId);
			}
		}
	}

	private void CheckDamageEnterState(World world, uint entityId, Entity roleEntity)
	{
		RoleAvatarStateComponent component = roleEntity.GetComponent<RoleAvatarStateComponent, Game>();
		if (component.LastTakeDamageFrame == 0 || component.LastApplyTakeDamageFrame >= component.LastTakeDamageFrame)
		{
			return;
		}
		component.LastApplyTakeDamageFrame = component.LastTakeDamageFrame;
		if (!(forbiddenRecoverTimeBase + GamePlayStaticUtils.GetFinalPropertyValue(world, roleEntity.ID, EPropertyEnum.ShieldRecoveryCooldownAfterDamage) < 0.001f))
		{
			if (!roleEntity.HasTag(56))
			{
				roleEntity.AddTag(56);
			}
			OnEntityDamaged(world, entityId);
		}
	}

	private void ProcessForbiddenState(uint entityId)
	{
		if (forbiddenTimers.TryGetValue(entityId, out var value))
		{
			value -= DeltaTime;
			forbiddenTimers[entityId] = value;
			if (value <= 0f)
			{
				TransitionToNormalState(entityId);
			}
		}
	}

	private void ProcessNormalRecovery(World world, uint entityId)
	{
		if (!lastRecoverTimes.ContainsKey(entityId))
		{
			lastRecoverTimes.Add(entityId, 0f);
		}
		if (!RecoverTimersRole.ContainsKey(entityId))
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, entityId, EPropertyEnum.ShieldRecoveryInterval);
			RecoverTimersRole.Add(entityId, finalPropertyValue);
		}
		lastRecoverTimes[entityId] += DeltaTime;
		if (lastRecoverTimes[entityId] >= normalRecoverTimeBase + RecoverTimersRole[entityId])
		{
			RealApplyHealEffect(world, entityId);
			lastRecoverTimes[entityId] = 0f;
		}
	}

	private void TransitionToNormalState(uint entityId)
	{
		Entity entity = GetWorld().GetEntity(entityId);
		if (entity != null && entity.HasTag(56))
		{
			entity.RemoveTag(56);
		}
		inForbiddenEntities.Remove(entityId);
		forbiddenTimers.Remove(entityId);
		NormalEntities.Add(entityId);
		lastRecoverTimes[entityId] = 0f;
	}

	public void OnEntityDamaged(World world, uint entityId)
	{
		if (NormalEntities.Contains(entityId))
		{
			NormalEntities.Remove(entityId);
			inForbiddenEntities.Add(entityId);
			forbiddenTimers[entityId] = forbiddenRecoverTimeBase + GamePlayStaticUtils.GetFinalPropertyValue(world, entityId, EPropertyEnum.ShieldRecoveryCooldownAfterDamage);
		}
		else if (inForbiddenEntities.Contains(entityId))
		{
			forbiddenTimers[entityId] = forbiddenRecoverTimeBase + GamePlayStaticUtils.GetFinalPropertyValue(world, entityId, EPropertyEnum.ShieldRecoveryCooldownAfterDamage);
		}
	}

	private void RealApplyHealEffect(World world, uint entityId)
	{
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, entityId, EPropertyEnum.Armor);
		if (!(GamePlayStaticUtils.GetFinalPropertyValue(world, entityId, EPropertyEnum.MaxArmor) - finalPropertyValue <= 0.001f))
		{
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, entityId, EPropertyEnum.ShieldRecoveryAmount);
			float num = 0f;
			switch (_modeLogicSystemBase.SystemCfg.OperationType)
			{
			default:
				return;
			case GameModeLogicSystemCfg.EAdditionalParamsOperationType.Add:
				num = finalPropertyValue2 + recoverNumBase;
				break;
			case GameModeLogicSystemCfg.EAdditionalParamsOperationType.Replace:
				num = finalPropertyValue2;
				break;
			}
			if (!(num <= 0f))
			{
				ApplyHealInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyHealInfo>();
				oneObject.HealNum.ArmorNum = num;
				oneObject.TargetEntityId = entityId;
				oneObject.CasterEntityId = entityId;
				oneObject.HealWay = EHealWay.Auto;
				oneObject.SetGamePlayTagContainer(world, applyHealTag);
				GamePlayStaticUtils.ApplyHealEffectTo(world, oneObject);
			}
		}
	}
}
