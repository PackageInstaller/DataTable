#define LOG_PUBLISH
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class CombatActorTurret(World pWorld, Entity attachedEntity) : CombatBasePawnActor(pWorld, attachedEntity), ITeamAgentGetter, IThreatValue
{
	protected float m_DestroyDelay = 4f;

	public override void OnInitialize(params object[] args)
	{
		base.OnInitialize(args);
		InitializePlayerPropertyWithPassiveSkill();
		InitAsAIPerceptionSource();
	}

	public override void OnShutDown()
	{
		m_DestroyDelay = 4f;
		ClearHateTarget();
		base.OnShutDown();
	}

	public override void OnKilled_Server(EntityDeathBroadData _broadData, BattleKillNotifyKeyMsg msg)
	{
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			base.OnKilled_Server(_broadData, msg);
			ClearHateTarget();
		}
		RemoveAIPerceptionSource();
	}

	public override int GetKillScore()
	{
		return 0;
	}

	public override void DestroyImmediately()
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			AttachedWorld.DestroyEntity(AttachedEntity);
		}
	}

	public override void OnExecute()
	{
		base.OnExecute();
		if ((AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone) && AttachedEntity.HasTag(17))
		{
			if (m_DestroyDelay <= 0f)
			{
				DestroyImmediately();
			}
			else
			{
				m_DestroyDelay -= AttachedWorld.CurrentFrameCommandFrameInterval;
			}
		}
	}

	private void InitializePlayerPropertyWithPassiveSkill()
	{
		int uniqueID = AttachedEntity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
		Turret turretConfig = GameConfigManager.GetIConfigData<TurretTableInterface>(AttachedWorld).GetTurretConfig(uniqueID);
		if (turretConfig == null)
		{
			Log.Error($"[CombatActorTurret] InitializePlayerPropertyWithPassiveSkill not turretTab. uniqueID:{uniqueID}");
			return;
		}
		if (AttachedWorld.IsRunningDedicatedServer() || AttachedWorld.IsStandalone)
		{
			if (turretConfig.TalentSkillGroupID.Count > 0)
			{
				foreach (int item in turretConfig.TalentSkillGroupID)
				{
					PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
					passiveGroupFromParams.CasterEntityId = AttachedEntity.ID;
					passiveGroupFromParams.TargetEntityID = AttachedEntity.ID;
					passiveGroupFromParams.PassiveGroupID = item;
					PassiveGroupFromParams pParams = passiveGroupFromParams;
					PassiveSkillUtils.AddPassiveSkillGroup(AttachedWorld, pParams, null, isServerPawnSetup: true);
				}
			}
		}
		else
		{
			InitializePassiveSkill_Client();
		}
		PropertyComponent component = AttachedEntity.GetComponent<PropertyComponent>();
		PropertyUtils.RegisterProperty_Common(AttachedWorld, AttachedEntity);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.MaxHealth, turretConfig.Health, bIsNeedRep: true);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.Health, turretConfig.Health, bIsNeedRep: true);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.MaxArmor, turretConfig.Armor, bIsNeedRep: true);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.Armor, turretConfig.Armor, bIsNeedRep: true);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.TurretInvinciblePropertyLabel, 1f, bIsNeedRep: true);
	}

	public void InitAsAIPerceptionSource()
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			AttachedEntity.GetComponent<AIPerceptionSourceComponent, Game>().SourceType = (PerceptionSourceType)24;
			AttachedEntity.ModifyComponent<AIPerceptionSourceComponent, Game>(1);
		}
	}

	public void RemoveAIPerceptionSource()
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			AttachedEntity.GetComponent<AIPerceptionSourceComponent, Game>().SourceType = PerceptionSourceType.kSenseNone;
			AttachedEntity.ModifyComponent<AIPerceptionSourceComponent, Game>(1);
		}
	}

	public void SetHateTarget(uint oldTargetId, uint newTargetId)
	{
		if (!AttachedWorld.IsRunningDedicatedServer() || oldTargetId == newTargetId)
		{
			return;
		}
		int uniqueID = AttachedEntity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
		Turret turretConfig = GameConfigManager.GetIConfigData<TurretTableInterface>(AttachedWorld).GetTurretConfig(uniqueID);
		if (turretConfig != null)
		{
			if (oldTargetId != 0)
			{
				PassiveSkillUtils.RemovePassiveSKill(AttachedWorld, oldTargetId, AttachedEntity.ID, turretConfig.AttackBD);
			}
			if (newTargetId != 0)
			{
				PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
				fromParams.targetEntity = AttachedWorld.GetEntity(newTargetId);
				fromParams.casterEntity = AttachedEntity;
				fromParams.skillId = turretConfig.AttackBD;
				PassiveSkillUtils.AddPassiveSkill(AttachedWorld, fromParams);
			}
		}
	}

	public void ClearHateTarget()
	{
		if (!AttachedWorld.IsRunningDedicatedServer())
		{
			return;
		}
		HateTargetComponent component = AttachedEntity.GetComponent<HateTargetComponent, Game>();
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

	public override bool CanBeForceMoved()
	{
		return false;
	}

	public override bool ChangeMoveState(EMoveState newMoveState)
	{
		return false;
	}

	public override bool ChangeMoveState(EAdditiveMoveState newMoveState)
	{
		return false;
	}

	public uint GetTeamGroupID()
	{
		return (AttachedEntity?.GetComponent<TurretAvatarInfoComponent, Game>())?.GroupId ?? 0;
	}

	public ECamp GetCampEnum()
	{
		return ECamp.Player;
	}

	public void SetCampEnum(ECamp value)
	{
	}

	public float GetBaseThreatValue()
	{
		int uniqueID = AttachedEntity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
		return GameConfigManager.GetIConfigData<TurretTableInterface>(AttachedWorld).GetTurretConfig(uniqueID)?.BaseThreatValue ?? 0f;
	}
}
