using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetFluentBehaviorSystem : FluentBehaviorSystem
{
	private EntityHandle m_petEntity;

	public override async UniTask Initialize(EntityHandle entity)
	{
		await base.Initialize(entity);
		m_petEntity = entity;
	}

	public override void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		switch (type)
		{
		case ETransmitType.ClearFluentBehavior:
		{
			PetData data = m_petEntity.GetEntity<PetEntity>().data;
			data.remoteSwitchInterrupted = false;
			Enumerator<FluentBehavior> enumerator = m_actions.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					FluentBehavior current2 = enumerator.Current;
					if (!current2.IsFinished() && (current2 is PetSwitchEnterBehavior { isSvrSync: not false } || current2 is PetSwitchExitBehavior { isSvrSync: not false }))
					{
						data.remoteSwitchInterrupted = true;
						break;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			ClearBehaviors();
			break;
		}
		case ETransmitType.FluentBehavior:
		{
			PetEntity entity = m_petEntity.GetEntity<PetEntity>();
			FluentBehaviorArgs fluentBehaviorArgs = args as FluentBehaviorArgs;
			if (fluentBehaviorArgs.behaviorType != EFluentBehaviorType.SwitchEnter || !(fluentBehaviorArgs is HeroSwitchBehaviorArgs { isSvrSync: not false }))
			{
				entity.data.remoteSwitchInterrupted = false;
			}
			if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.SwitchEnter)
			{
				int count = m_actions.Count;
				PetEnter(args);
				if (m_actions.Count == count)
				{
					entity.data.remoteSwitchInterrupted = false;
				}
			}
			else if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.SwitchExit)
			{
				PetExit(args);
			}
			else if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.PetUltimate)
			{
				Enumerator<FluentBehavior> enumerator = m_actions.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						FluentBehavior current = enumerator.Current;
						if (current is PetUltimateBehavior || current is PetDeadBehavior)
						{
							return;
						}
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
				ClearBehaviors();
				OnCastPetUltimate(fluentBehaviorArgs as PetUltimateBehaviorArgs);
			}
			else if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.Die)
			{
				InterruptBehaviors();
				ClearBehaviors();
				OnDead(fluentBehaviorArgs);
			}
			else if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.Reborn && entity.data.config.petStayType == 1)
			{
				OnReborn(fluentBehaviorArgs);
			}
			else if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.JointStrikeSkill)
			{
				ClearBehaviors();
			}
			else if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.UnStayExit)
			{
				PetExit(args);
			}
			break;
		}
		}
	}

	private void PetEnter(ITransmitArgs args)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		PetEntity entity = m_petEntity.GetEntity<PetEntity>();
		if (entity.data.puzzleVisibilityOwned)
		{
			return;
		}
		EntityHandle heroEntity = entity.data.heroEntity;
		if (entity.data.aliveState != EEntityAliveState.Alive || (entity.data.config.petStayType != 1 && BattleManager.IsInBattle(m_petEntity)) || !entity.GetPetHideShowIcon() || heroEntity == null || heroEntity.GetEntity<AliveEntity>().data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = args as HeroSwitchBehaviorArgs;
		Enumerator<FluentBehavior> enumerator;
		if (entity.data.fluentBehaviorType == EFluentBehaviorType.SwitchEnter)
		{
			enumerator = m_actions.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					FluentBehavior current = enumerator.Current;
					if (current is PetSwitchExitBehavior)
					{
						current.Abandoned = true;
					}
				}
				return;
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		enumerator = m_actions.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				FluentBehavior current2 = enumerator.Current;
				if (current2 is PetDeadBehavior)
				{
					return;
				}
				if (current2 is PetSwitchEnterBehavior || current2 is PetSwitchExitBehavior)
				{
					current2.Abandoned = true;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (heroSwitchBehaviorArgs.vehicleSilentMode == EVehicleSilentMode.Auto && IsLocalOwnerRidingVehicle(entity))
		{
			heroSwitchBehaviorArgs.vehicleSilentMode = EVehicleSilentMode.ForceSilent;
		}
		OnSwitchEnter(heroSwitchBehaviorArgs);
	}

	private void PetExit(ITransmitArgs args)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		PetEntity entity = m_petEntity.GetEntity<PetEntity>();
		if (entity.data.puzzleVisibilityOwned || entity.data.aliveState != EEntityAliveState.Alive || (entity.data.config.petStayType == 3 && BattleManager.IsInBattle(m_petEntity)))
		{
			return;
		}
		Enumerator<FluentBehavior> enumerator = m_actions.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is PetDeadBehavior)
				{
					return;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = args as HeroSwitchBehaviorArgs;
		if (heroSwitchBehaviorArgs.vehicleSilentMode == EVehicleSilentMode.Auto && IsLocalOwnerRidingVehicle(entity))
		{
			heroSwitchBehaviorArgs.vehicleSilentMode = EVehicleSilentMode.ForceSilent;
		}
		if (heroSwitchBehaviorArgs.vehicleSilentMode == EVehicleSilentMode.ForceSilent)
		{
			enumerator = m_actions.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					FluentBehavior current = enumerator.Current;
					if (current is PetSwitchEnterBehavior)
					{
						current.Abandoned = true;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			m_petEntity.entity.Transmit(ETransmitType.PetStartExit, null);
			entity.data.SetIsManualStopBT(isStop: true);
			entity.data.SetIsStay(isStay: false);
			entity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
			entity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
			entity.SetDisappear(dontSync: true);
			return;
		}
		if (entity.data.fluentBehaviorType == EFluentBehaviorType.SwitchExit)
		{
			enumerator = m_actions.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					FluentBehavior current2 = enumerator.Current;
					if (current2 is PetSwitchEnterBehavior)
					{
						current2.Abandoned = true;
					}
				}
				return;
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		enumerator = m_actions.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				FluentBehavior current3 = enumerator.Current;
				if (current3 is PetSwitchEnterBehavior || current3 is PetSwitchExitBehavior)
				{
					current3.Abandoned = true;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		OnSwitchExit(heroSwitchBehaviorArgs);
	}

	private void OnSwitchEnter(HeroSwitchBehaviorArgs arg)
	{
		HeroEntity heroEntity = m_petEntity.GetEntity<PetEntity>()?.data.heroEntity?.GetEntity<HeroEntity>();
		if (heroEntity?.data == null)
		{
			return;
		}
		Vector3 position = arg.position;
		Vector3 direction = arg.direction;
		Quaternion.LookRotation(direction);
		Vector3 vector = position;
		Vector3 vec = direction;
		HeroEntity heroEntity2 = arg.lastHero?.GetEntity<HeroEntity>();
		Entity entity = heroEntity2?.data.lockTarget?.entity;
		if (entity?.data != null && entity.transform.IsTransformValid())
		{
			vec = entity.transform.position - vector;
		}
		vec = vec.toXZ();
		PetSwitchEnterBehavior petSwitchEnterBehavior = ClassManager.Get<PetSwitchEnterBehavior>();
		petSwitchEnterBehavior.enterPosition = vector;
		Vector3 vector2 = BattleConfigManager.Data.petEnterOffset;
		if (m_petEntity.GetEntity<PetEntity>().data.IsFloatGun())
		{
			Vector3 position2 = vector + heroEntity.data.transform.rotation * vector2;
			if (CameraManager.mainCamera.WorldToViewportPoint(position2).x > 0.5f)
			{
				vector2.x = 0f - vector2.x;
			}
		}
		EntityHandle lockTarget = heroEntity.data.lockTarget;
		if (heroEntity2?.data != null)
		{
			lockTarget = heroEntity2.data.lockTarget;
		}
		petSwitchEnterBehavior.enterPosOffest = vector2;
		petSwitchEnterBehavior.enterDirection = vec;
		petSwitchEnterBehavior.currentTarget = lockTarget;
		petSwitchEnterBehavior.isNotShowEnterEffect = arg.isNotShowEnterEffect;
		petSwitchEnterBehavior.isSwitchHeroEnter = arg.isSwitcHerohEnter;
		petSwitchEnterBehavior.isSvrSync = arg.isSvrSync;
		petSwitchEnterBehavior.isVehicleSilent = arg.vehicleSilentMode == EVehicleSilentMode.ForceSilent;
		PetData data = m_petEntity.GetEntity<PetEntity>().data;
		if (petSwitchEnterBehavior.isVehicleSilent || data.petState == 1 || data.petState == 3)
		{
			data.remoteSwitchInterrupted = false;
		}
		AddBehavior(petSwitchEnterBehavior);
	}

	private void OnSwitchExit(HeroSwitchBehaviorArgs arg)
	{
		PetSwitchExitBehavior petSwitchExitBehavior = ClassManager.Get<PetSwitchExitBehavior>();
		petSwitchExitBehavior.exitDirection = arg.direction;
		petSwitchExitBehavior.isSvrSync = arg.isSvrSync;
		petSwitchExitBehavior.isNotMove = arg.isNotMove;
		AddBehavior(petSwitchExitBehavior);
	}

	private static bool IsLocalOwnerRidingVehicle(PetEntity petEntity)
	{
		if (petEntity.GetPlayer() == AzurWorld.playerMgr.myPlayerData.playerEntity)
		{
			return MountUtil.IsRidingMountOfType(EMountType.Vehicle);
		}
		return false;
	}

	private void OnCastPetUltimate(PetUltimateBehaviorArgs arg)
	{
		PetUltimateBehavior petUltimateBehavior = ClassManager.Get<PetUltimateBehavior>();
		petUltimateBehavior.m_FlashDir = arg.direction;
		AddBehavior(petUltimateBehavior);
	}

	private void OnDead(FluentBehaviorArgs arg)
	{
		PetDeadBehavior behavior = ClassManager.Get<PetDeadBehavior>();
		AddBehavior(behavior);
	}

	private void OnReborn(FluentBehaviorArgs arg)
	{
		PetRebornBehavior behavior = ClassManager.Get<PetRebornBehavior>();
		AddBehavior(behavior);
	}
}
