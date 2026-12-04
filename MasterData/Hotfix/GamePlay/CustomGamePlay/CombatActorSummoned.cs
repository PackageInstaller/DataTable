using System;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class CombatActorSummoned(World world, Entity attachEntity) : CombatBasePawnActor(world, attachEntity), ITeamAgentGetter
{
	public delegate void DeathDelegate();

	public delegate void DestroyDelegate();

	public DeathDelegate OnDeath;

	public DestroyDelegate OnDestroy;

	private bool m_HasDead;

	private float m_DestoryDelay = 0.1f;

	private ECamp _camp;

	private uint GroupId;

	public IController? Controller => AttachedEntityActor as IController;

	public INavigationAgent? Agent => AttachedEntityActor as INavigationAgent;

	public override void OnInitialize(params object[] args)
	{
		PreBaseInitialize();
		base.OnInitialize(args);
		AfterInitialize();
	}

	private void PreBaseInitialize()
	{
		InitConfig();
		InitProperty();
		InitFSM();
		InitTeam();
	}

	private void InitConfig()
	{
	}

	private void InitProperty()
	{
		PropertyComponent component = AttachedEntity.GetComponent<PropertyComponent>();
		component.OwnerId = AttachedEntity.ID;
		SummonedInfoComponent component2 = AttachedEntity.GetComponent<SummonedInfoComponent>();
		PropertyUtils.RegisterProperty_Common(AttachedWorld, AttachedEntity);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.MaxHealth, component2.BaseProperty.Health, bIsNeedRep: true);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.Health, component2.BaseProperty.Health, bIsNeedRep: true);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.MaxArmor, component2.BaseProperty.Armor, bIsNeedRep: true);
		component.RegisterProperty(AttachedWorld, EPropertyEnum.Armor, component2.BaseProperty.Armor, bIsNeedRep: true);
		if (component2.BodyPartConfig.FireColliderMulti.Count >= 3)
		{
			component.RegisterProperty(AttachedWorld, EPropertyEnum.FireColliderNormalHurtRate, component2.BodyPartConfig.FireColliderMulti[0], bIsNeedRep: true, isOverride: true);
			component.RegisterProperty(AttachedWorld, EPropertyEnum.FireColliderWeakHurtRate, component2.BodyPartConfig.FireColliderMulti[1], bIsNeedRep: true, isOverride: true);
			component.RegisterProperty(AttachedWorld, EPropertyEnum.FireColliderHardHurtRate, component2.BodyPartConfig.FireColliderMulti[2], bIsNeedRep: true, isOverride: true);
		}
	}

	private void InitFSM()
	{
		MovementFSMComponent component = AttachedEntity.GetComponent<MovementFSMComponent>();
		if (component.CustomFSM == null)
		{
			component.CustomFSM = new MovementFSM();
			component.CustomFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, AttachedEntity.ID);
		}
	}

	private void AfterInitialize()
	{
		RegisterRefCallBacks();
		RegisterCommonCallBacks();
	}

	private void RegisterRefCallBacks()
	{
		AttachedEntity.GetComponent<PropertyComponent>().RegisterOnValueChangeEvent(EPropertyEnum.Health, OnHpChange);
	}

	private void RegisterCommonCallBacks()
	{
		OnDeath = (DeathDelegate)Delegate.Combine(OnDeath, new DeathDelegate(OnDeathCall));
		OnDestroy = (DestroyDelegate)Delegate.Combine(OnDestroy, new DestroyDelegate(OnDestroyCall));
	}

	public override void OnExecute()
	{
		base.OnExecute();
		float currentFrameCommandFrameInterval = AttachedWorld.CurrentFrameCommandFrameInterval;
		if (!PawnUtil.IsAlive(AttachedEntity))
		{
			if (m_DestoryDelay <= 0f && !m_HasDead)
			{
				m_HasDead = true;
				OnDestroy?.Invoke();
			}
			else
			{
				m_DestoryDelay -= currentFrameCommandFrameInterval;
			}
		}
	}

	public override void OnMonoUpdate(float deltaTime)
	{
		base.OnMonoUpdate(deltaTime);
	}

	public override void OnShutDown()
	{
		Controller?.ResetController();
		base.OnShutDown();
	}

	protected override void OnTakeDamage_Server(ApplyDamageInfo damageInfo)
	{
		base.OnTakeDamage_Server(damageInfo);
	}

	protected override void OnTakeDamage_Client(ApplyDamageInfo damageInfo)
	{
		base.OnTakeDamage_Client(damageInfo);
	}

	private void OnHpChange(PropertyChangeInfo propertyChangeInfo)
	{
		if (propertyChangeInfo.newValue <= 0f && !PawnUtil.IsAlive(AttachedEntity))
		{
			AttachedEntity.AddTag(17);
		}
	}

	private void OnDeathCall()
	{
		AttachedEntity.GetComponent<PropertyComponent>().UnRegisterOnValueChangeEvent(EPropertyEnum.Health, OnHpChange);
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			Agent.StopMovement();
		}
	}

	private void OnDestroyCall()
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			AttachedWorld.GetSingletonComponent<SummonedLifespanComponent>().WaitingDeSpawnEntity.Enqueue(AttachedEntity.ID);
		}
	}

	private void OnRequestRepostAOE(VersionList<AoeCreateNetInfo> oldValue, VersionList<AoeCreateNetInfo> newValue)
	{
		if (newValue.Count != 0)
		{
			for (int i = 0; i < newValue.Count; i++)
			{
				AoeCreateNetInfo aoeCreateNetInfo = newValue.get_Item(i);
				AttachedWorld.GetEntity(aoeCreateNetInfo.OwnerEntityId);
				_ = AttachedWorld.CommandFrame;
				FAoeDynSpawnParameter dynParams = new FAoeDynSpawnParameter
				{
					RankFactorThousand = 1000
				};
				AOEFromParams aoeFromParams = new AOEFromParams
				{
					AOEId = aoeCreateNetInfo.AoeId,
					OwnerId = aoeCreateNetInfo.OwnerEntityId,
					CasterId = aoeCreateNetInfo.CasterEntityId,
					ReferId = aoeCreateNetInfo.ReferEntityId,
					CreateType = AOECreateType.Normal,
					CreateFromType = AOECreateFromType.ERepostAOE,
					spawnPosition = aoeCreateNetInfo.SpawnPosition,
					spawnRotation = aoeCreateNetInfo.SpawnRotation,
					forwardVector = aoeCreateNetInfo.ForwardVector,
					dynParams = dynParams
				};
				EntitySpawnUtil.SpawnAoeEntity(AttachedWorld, aoeFromParams, aoeCreateNetInfo.DelayCreateTime);
			}
		}
	}

	private void OnSummonedNotify(VersionList<BulletSpawnParameterStruct> _oldValue, VersionList<BulletSpawnParameterStruct> _newValue)
	{
		if (_newValue.Count > 0 && !AttachedEntity.IsAutonomousEntity(AttachedWorld))
		{
			for (int i = 0; i < _newValue.Count; i++)
			{
				BulletSpawnParameterStruct bulletSpawnParameterStruct = _newValue.get_Item(i);
				FBulletDynamicParam dynamicParam = new FBulletDynamicParam
				{
					RankFactorThousand = 1000
				};
				BulletFromParams bulletFromParams = new BulletFromParams
				{
					spawnPosition = bulletSpawnParameterStruct.SpawnPosition,
					spawnRotation = bulletSpawnParameterStruct.SpawnRotation,
					forwardVector = bulletSpawnParameterStruct.ForwardVector,
					casterId = bulletSpawnParameterStruct.CasterEntityId,
					ownerId = bulletSpawnParameterStruct.OwnerEntityId,
					bulletId = bulletSpawnParameterStruct.BulletId,
					bIsClientEntity = true,
					dynamicParam = dynamicParam
				};
				EntitySpawnUtil.SpawnBulletEntity(AttachedWorld, bulletFromParams);
			}
		}
	}

	private void InitTeam()
	{
		uint summonerEntityId = AttachedEntity.GetComponent<SummonedInstanceIdComponent, Game>().SummonerEntityId;
		if (PawnUtil.GetCombatActor(AttachedWorld.GetEntity(summonerEntityId)) is ITeamAgentGetter teamAgentGetter)
		{
			GroupId = teamAgentGetter.GetTeamGroupID();
			_camp = teamAgentGetter.GetCampEnum();
		}
	}

	public uint GetTeamGroupID()
	{
		return GroupId;
	}

	public ECamp GetCampEnum()
	{
		return _camp;
	}

	public void SetCampEnum(ECamp value)
	{
	}
}
