using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SwitchExitBehavior : FluentBehavior
{
	public MyVector3 exitDirection;

	private bool isUnderControlSwitch;

	public bool isSvrSync;

	public override void Initialize(EntityHandle aliveEntity)
	{
		base.Initialize(aliveEntity);
		SkillUtility.InvokeTriggerElementHandle(aliveEntity, aliveEntity, null, EElementTriggerEventType.BeforeHeroSwitchStay);
		m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.SwitchExit);
		isUnderControlSwitch = false;
		if (!m_entity.GetEntity<AliveEntity>().data.canSwapCancel)
		{
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
		}
		Vector3 back = Vector3.back;
		Vector3 vector = new Vector3(BattleConfigManager.Data.heroExitSwitchOffset.x, BattleConfigManager.Data.heroExitSwitchOffset.y, 0f);
		Vector3 vector2 = new Vector3(0f, 0f, BattleConfigManager.Data.heroExitSwitchOffset.z);
		Vector3 forward = Vector3.forward;
		back = m_entity.entity.data.transform.rotation * back;
		vector = m_entity.entity.data.transform.rotation * vector;
		vector2 = m_entity.entity.data.transform.rotation * vector2;
		forward = m_entity.entity.data.transform.rotation * forward;
		EntityTranlate entityTranlate = ClassManager.Get<EntityTranlate>();
		entityTranlate.offset = back;
		m_actions.Enqueue((EntityAction)entityTranlate);
		EntityTranlate entityTranlate2 = ClassManager.Get<EntityTranlate>();
		entityTranlate2.offset = vector;
		m_actions.Enqueue((EntityAction)entityTranlate2);
		EntityTranlate entityTranlate3 = ClassManager.Get<EntityTranlate>();
		entityTranlate3.offset = vector2;
		m_actions.Enqueue((EntityAction)entityTranlate3);
		EntityTranlate entityTranlate4 = ClassManager.Get<EntityTranlate>();
		entityTranlate4.offset = forward;
		m_actions.Enqueue((EntityAction)entityTranlate4);
		if (!isSvrSync)
		{
			HeroLeaveAction heroLeaveAction = ClassManager.Get<HeroLeaveAction>();
			m_actions.Enqueue((EntityAction)heroLeaveAction);
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.canSwapCancel)
		{
			entity.state.ChangeState(EFsmStateType.Leave);
		}
		if (entity.data.controlProperty.CheckShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation))
		{
			entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		}
		if (entity.data.controlProperty.CheckColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation))
		{
			entity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		}
		entity.data.SetFluentBehaviorType(EFluentBehaviorType.None);
		HeroLeaveEventArgs arg = new HeroLeaveEventArgs
		{
			isLeaveStart = false,
			entityId = entity.data.entityId,
			entityType = entity.data.entityType
		};
		ExternalManager.DispatchEvent(EExternalEventType.HeroLeave, arg);
		using SwitchHeroFinishArgs switchHeroFinishArgs = ClassManager.Get<SwitchHeroFinishArgs>();
		switchHeroFinishArgs.isInBattle = true;
		switchHeroFinishArgs.isEnter = false;
		entity.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
		HeroEntity obj = m_entity.entity as HeroEntity;
		obj?.ClearInheritElement();
		obj?.data.SetIsInSwitch(value: false);
		AzurWorld.playerMgr.DispatchEvent(EPlayerEvent.EPlayerSwitchHeroFinish, VarList.Get() < m_entity.entity.data.entityId);
	}
}
