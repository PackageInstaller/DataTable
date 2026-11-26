using Azur.Gameplay.Table;
using Azur.Gameplay.WorldPlayable;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.BigWorld.Entity.Common.State;
using Gameplay.Modules.BigWorld.Entity.Mount.State;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.CommonKiBo;
using Lens.Gameplay.Modules.BigWorld.Controllable;
using Lens.Gameplay.Modules.BigWorld.Hero;
using Lens.Gameplay.Modules.BigWorld.KiBo;
using Lens.Gameplay.Modules.BigWorld.Mount;
using Lens.Gameplay.Modules.BigWorld.Npc;
using Lens.Gameplay.Modules.BigWorld.PlayerState;
using Lens.Gameplay.Modules.BigWorld.Tower;
using Lens.Gameplay.Modules.BigWorld.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FsmUtility
{
	public static IFsmState GetState(EFsmStateType animationType, EntityHandle entityHandle)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		EWorldObjectType worldType = ((entity is WorldEntity worldEntity) ? worldEntity.worldData.worldType : EWorldObjectType.None);
		EPetCreateType mountPetType = ((entity is MountEntity mountEntity) ? mountEntity.data.petType : EPetCreateType.None);
		EPlayableType playableType = EPlayableType.Undefined;
		if (entity.data.entityType == EEntityType.Monster && entity is MonsterEntity monsterEntity)
		{
			AzurUnitComponentBase azurUnitComponentBase = monsterEntity.data.BelongGroup?.GetComponent<AzurUnitComponentBase>();
			if (azurUnitComponentBase != null)
			{
				playableType = (EPlayableType)azurUnitComponentBase.belongObject.belongUnit.playableTypeConfig.id;
			}
		}
		return GetState(animationType, entity.data.entityType, worldType, mountPetType, playableType);
	}

	private static IFsmState GetState(EFsmStateType animationType, EEntityType entityType, EWorldObjectType worldType = EWorldObjectType.None, EPetCreateType mountPetType = EPetCreateType.None, EPlayableType playableType = EPlayableType.Undefined)
	{
		switch (animationType)
		{
		case EFsmStateType.Dodge:
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.DodgeState>();
		case EFsmStateType.Fall:
			return ClassManager.Get<FallState>();
		case EFsmStateType.JumpLoop:
			return ClassManager.Get<JumpLoop>();
		case EFsmStateType.Ground:
			return ClassManager.Get<GroundState>();
		case EFsmStateType.Idle:
			return entityType switch
			{
				EEntityType.Mount => (IFsmState)ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.IdleState>(), 
				EEntityType.NPC => ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Npc.IdleState>(), 
				_ => ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.IdleState>(), 
			};
		case EFsmStateType.CurveJump:
			if (entityType == EEntityType.Mount)
			{
				return ClassManager.Get<CurveJumpGState>();
			}
			return ClassManager.Get<CurveJumpState>();
		case EFsmStateType.CurveStandJump:
			return ClassManager.Get<CurveStandJumpState>();
		case EFsmStateType.CurveFastJump:
			return ClassManager.Get<FastJumpState>();
		case EFsmStateType.CurveDoubleJump:
			if (entityType == EEntityType.Mount)
			{
				return ClassManager.Get<CurveDoubleJumpGState>();
			}
			return ClassManager.Get<CurveDoubleJumpState>();
		case EFsmStateType.Skill:
			if (entityType == EEntityType.Monster && playableType == EPlayableType.FlightChase)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.FlightTravelSkillState>();
			}
			if (IsKiBo(entityType))
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.SkillState>();
			}
			if (entityType == EEntityType.Mount)
			{
				return mountPetType switch
				{
					EPetCreateType.FlightChase => (IFsmState)ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.FlightTravelSkillState>(), 
					EPetCreateType.CoolRunning => ClassManager.Get<CoolRunningSkill>(), 
					_ => ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.SkillState>(), 
				};
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.SkillState>();
		case EFsmStateType.Down:
			if (IsKiBo(entityType))
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.DownState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.DownState>();
		case EFsmStateType.Stand:
			if (IsKiBo(entityType))
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.StandState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.StandState>();
		case EFsmStateType.KnockUp:
			if (IsKiBo(entityType))
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.KnockUpState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.KnockUpState>();
		case EFsmStateType.HeavyHit:
			if (IsKiBo(entityType))
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.HeavyHitState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.HeavyHitState>();
		case EFsmStateType.Hit:
			if (entityType == EEntityType.Monster && playableType == EPlayableType.FlightChase)
			{
				return ClassManager.Get<FlightTravelHitState>();
			}
			if (IsKiBo(entityType))
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.HitState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.HitState>();
		case EFsmStateType.PartyHit:
			return ClassManager.Get<PartyHitState>();
		case EFsmStateType.Evade:
			return ClassManager.Get<EvadeState>();
		case EFsmStateType.EvadeBackTurnFastRun:
			return ClassManager.Get<EvadeBackTurnFastRun>();
		case EFsmStateType.Dead:
			switch (entityType)
			{
			case EEntityType.Mount:
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.DeadState>();
			case EEntityType.KiBoMonster:
			case EEntityType.KiBo:
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.KiBo.DeadState>();
			case EEntityType.DefenseTower:
			case EEntityType.BaseTower:
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Tower.DeadState>();
			default:
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.DeadState>();
			}
		case EFsmStateType.Dissolve:
			return ClassManager.Get<DissolveState>();
		case EFsmStateType.DeadFallAir:
			return ClassManager.Get<DeadFallAirState>();
		case EFsmStateType.OverHurt:
			return ClassManager.Get<OverHurtState>();
		case EFsmStateType.RescueUp:
			return ClassManager.Get<RescueUpState>();
		case EFsmStateType.RescueEnd:
			return ClassManager.Get<RescueEndState>();
		case EFsmStateType.Engage:
			return ClassManager.Get<EngageState>();
		case EFsmStateType.EngageIdleWater:
			return ClassManager.Get<EngageIdleWaterState>();
		case EFsmStateType.EngageWater:
			return ClassManager.Get<EngageWaterState>();
		case EFsmStateType.Run:
			if (entityType == EEntityType.ControllableEntity)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Controllable.RunState>();
			}
			if (IsKiBo(entityType))
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.RunState>();
			}
			return entityType switch
			{
				EEntityType.KiBoRingNpcEntity => (IFsmState)ClassManager.Get<KiBoRingNpcRunState>(), 
				EEntityType.NPC => ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Npc.RunState>(), 
				EEntityType.Mount => ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.RunState>(), 
				_ => ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.RunState>(), 
			};
		case EFsmStateType.WeakBreak:
			if (IsKiBo(entityType))
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.WeakBreakState>();
			}
			return ClassManager.Get<WeakBreakState>();
		case EFsmStateType.FastRun:
			return ClassManager.Get<FastRunState>();
		case EFsmStateType.EngageIdle:
			return ClassManager.Get<EngageIdleState>();
		case EFsmStateType.Swim:
			if (entityType == EEntityType.Mount)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.SwimState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.SwimState>();
		case EFsmStateType.SprintSwim:
			return ClassManager.Get<SprintSwimState>();
		case EFsmStateType.StartSwim:
			return ClassManager.Get<SwimStartState>();
		case EFsmStateType.SwimTurnBack:
			return ClassManager.Get<SwimTurnBackState>();
		case EFsmStateType.Leave:
			if (entityType == EEntityType.Mount)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.LeaveState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.LeaveState>();
		case EFsmStateType.Entry:
			if (entityType == EEntityType.Mount)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.EntryState>();
			}
			if (IsKiBo(entityType))
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.EntryState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.EntryState>();
		case EFsmStateType.Ride:
			if (entityType == EEntityType.Mount)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.RideState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.RideState>();
		case EFsmStateType.RideOn:
			return ClassManager.Get<RideOnState>();
		case EFsmStateType.RideOff:
			return ClassManager.Get<RideOffState>();
		case EFsmStateType.ForceSwim:
			return ClassManager.Get<ForceSwimState>();
		case EFsmStateType.FlyRideOff:
			return ClassManager.Get<FlyRideOffState>();
		case EFsmStateType.RideAReady:
			if (entityType == EEntityType.Mount)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.RideAReady>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.RideAReady>();
		case EFsmStateType.TankMode:
			return ClassManager.Get<TankModeState>();
		case EFsmStateType.FastRunTurnBack:
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.FastRunTurnBackState>();
		case EFsmStateType.NewFastRunTurnBack:
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.PlayerState.FastRunTurnBackState>();
		case EFsmStateType.Personal:
			return ClassManager.Get<PersonalState>();
		case EFsmStateType.Interact:
			return ClassManager.Get<InteractState>();
		case EFsmStateType.Ghost:
			return ClassManager.Get<GhostState>();
		case EFsmStateType.Fly:
			return ClassManager.Get<FlyState>();
		case EFsmStateType.FlyIdle:
			return ClassManager.Get<FlyIdleState>();
		case EFsmStateType.FlyIdleUp:
			return ClassManager.Get<FlyIdleUpState>();
		case EFsmStateType.FlyIdleDown:
			return ClassManager.Get<FlyIdleDownState>();
		case EFsmStateType.TakeOff:
			if (IsKiBo(entityType) || worldType == EWorldObjectType.GuideNavigator)
			{
				return ClassManager.Get<TakeOffGroundState>();
			}
			return ClassManager.Get<TakeOffState>();
		case EFsmStateType.LandOn:
			if (IsKiBo(entityType) || worldType == EWorldObjectType.GuideNavigator)
			{
				return ClassManager.Get<LandOnGroundState>();
			}
			return ClassManager.Get<LandOnState>();
		case EFsmStateType.FlySprint:
			return ClassManager.Get<FlySprintState>();
		case EFsmStateType.GlideIdle:
			return ClassManager.Get<GlideIdleState>();
		case EFsmStateType.GlideMove:
			return ClassManager.Get<GlideState>();
		case EFsmStateType.GlideSprint:
			return ClassManager.Get<GlideSprintState>();
		case EFsmStateType.GlideDismount:
			return ClassManager.Get<GlideDismountState>();
		case EFsmStateType.Story:
			return ClassManager.Get<StoryState>();
		case EFsmStateType.GroundDismount:
			return ClassManager.Get<GroundDismountState>();
		case EFsmStateType.FlyDismount:
			return ClassManager.Get<FlyDismountState>();
		case EFsmStateType.NewEntry:
			return ClassManager.Get<NewEntryState>();
		case EFsmStateType.NewExit:
			return ClassManager.Get<NewExitState>();
		case EFsmStateType.FallHigh:
			return ClassManager.Get<FallHighState>();
		case EFsmStateType.FastRunFall:
			return ClassManager.Get<FastRunFallState>();
		case EFsmStateType.MountSprint:
			return ClassManager.Get<MountSprintState>();
		case EFsmStateType.PetCatch:
			if (entityType == EEntityType.Hero)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Hero.PetCatchState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.PetCatchState>();
		case EFsmStateType.JointStrikeSkill:
			if (IsKiBo(entityType))
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.JointStrikeSkillState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.PlayerState.JointStrikeSkillState>();
		case EFsmStateType.IdleWater:
			if (entityType == EEntityType.Mount)
			{
				return ClassManager.Get<IdleWState>();
			}
			IsKiBo(entityType);
			return ClassManager.Get<IdleWaterState>();
		case EFsmStateType.RunWater:
			if (entityType == EEntityType.Mount)
			{
				return ClassManager.Get<RunWState>();
			}
			IsKiBo(entityType);
			return ClassManager.Get<RunWaterState>();
		case EFsmStateType.WaterSurfaceDismount:
			return ClassManager.Get<WaterSurfaceDismountState>();
		case EFsmStateType.SprintW:
			return ClassManager.Get<SprintWState>();
		case EFsmStateType.CurveJumpW:
			return ClassManager.Get<CurveJumpWState>();
		case EFsmStateType.JumpLoopW:
			return ClassManager.Get<JumpLoopWState>();
		case EFsmStateType.FallW:
			return ClassManager.Get<FallWState>();
		case EFsmStateType.LandOnW:
			if (IsKiBo(entityType) || worldType == EWorldObjectType.GuideNavigator)
			{
				return ClassManager.Get<LandOnWaterState>();
			}
			return ClassManager.Get<LandOnWState>();
		case EFsmStateType.TakeOffW:
			if (IsKiBo(entityType) || worldType == EWorldObjectType.GuideNavigator)
			{
				return ClassManager.Get<TakeOffWaterState>();
			}
			return ClassManager.Get<TakeOffWState>();
		case EFsmStateType.RideOnW:
			return ClassManager.Get<RideOnWState>();
		case EFsmStateType.CurveDoubleJumpW:
			return ClassManager.Get<CurveDoubleJumpWState>();
		case EFsmStateType.HoldEgg:
			return ClassManager.Get<HoldEggState>();
		case EFsmStateType.Turn:
			if (entityType == EEntityType.NPC)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Npc.TurnState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.TurnState>();
		case EFsmStateType.CutStone:
			return ClassManager.Get<CutStoneState>();
		case EFsmStateType.Caress:
			if (IsKiBo(entityType) || entityType == EEntityType.PhotoEntity || entityType == EEntityType.HomePet)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.CaressState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Common.CaressState>();
		case EFsmStateType.CommonInteract:
			return ClassManager.Get<HeroInteractState>();
		case EFsmStateType.OpenChest:
			return ClassManager.Get<OpenChestState>();
		case EFsmStateType.MoveToPoint:
			return ClassManager.Get<MoveToPointState>();
		case EFsmStateType.Perform:
			return ClassManager.Get<PerformState>();
		case EFsmStateType.IdleAir:
			return ClassManager.Get<IdleAirState>();
		case EFsmStateType.RunAir:
			return ClassManager.Get<RunAirState>();
		case EFsmStateType.EngageAir:
			return ClassManager.Get<EngageAirState>();
		case EFsmStateType.EngageIdleAir:
			return ClassManager.Get<EngageIdleAirState>();
		case EFsmStateType.EggTakeUpStart:
			return ClassManager.Get<EggTakeUpStartState>();
		case EFsmStateType.EggTakeUpEnd:
			return ClassManager.Get<EggTakeUpEndState>();
		case EFsmStateType.NewAnyState:
			return ClassManager.Get<AnyState>();
		case EFsmStateType.SpecialIdle:
			return ClassManager.Get<SpecialIdleState>();
		case EFsmStateType.Social:
			return ClassManager.Get<SocialState>();
		case EFsmStateType.ObstacleCrossing:
			return ClassManager.Get<ObstacleCrossingState>();
		case EFsmStateType.ObstacleCrossingFall:
			return ClassManager.Get<ObstacleCrossingFallState>();
		case EFsmStateType.PopperPartyGetBomb:
			return ClassManager.Get<PopperPartyGetBombState>();
		case EFsmStateType.PopperPartyDeadState:
			return ClassManager.Get<PopperPartyDeadState>();
		case EFsmStateType.PopperPartyBubble:
			return ClassManager.Get<PopperPartyBubbleState>();
		case EFsmStateType.PopperPartyDizziness:
			return ClassManager.Get<PopperPartyDizzinessState>();
		case EFsmStateType.PopperPartyHiding:
			return ClassManager.Get<PopperPartyHidingState>();
		case EFsmStateType.PopperPartySteppingOnBanana:
			return ClassManager.Get<PopperPartySteppingOnBananaState>();
		case EFsmStateType.RailTestMove:
			if (entityType == EEntityType.Mount)
			{
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.FlightTravelMoveState>();
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.RailTestState>();
		case EFsmStateType.PopperPartyWindAir:
			return ClassManager.Get<PopperPartyWindAirState>();
		case EFsmStateType.FlightTravelMove:
			switch (entityType)
			{
			case EEntityType.Mount:
				return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.FlightTravelMoveState>();
			case EEntityType.Monster:
				if (playableType == EPlayableType.FlightChase)
				{
					return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.CommonKiBo.FlightTravelMoveState>();
				}
				break;
			}
			return ClassManager.Get<Lens.Gameplay.Modules.BigWorld.Mount.FlightTravelMoveState>();
		case EFsmStateType.FlightTravelEvade:
			return ClassManager.Get<FlightTravelEvadeState>();
		case EFsmStateType.FlightTravelRush:
			return ClassManager.Get<FlightTravelRushState>();
		case EFsmStateType.PopperPartyBow:
			return ClassManager.Get<PopperPartyBowState>();
		case EFsmStateType.HookFly:
			return ClassManager.Get<HookFlyState>();
		case EFsmStateType.HookFlyDismount:
			return ClassManager.Get<HookFlyDismountState>();
		case EFsmStateType.HookFlyIdle:
			return ClassManager.Get<HookFlyIdleState>();
		case EFsmStateType.HookFlySprint:
			return ClassManager.Get<HookFlySprintState>();
		case EFsmStateType.HookFlyIdleDown:
			return ClassManager.Get<HookFlyIdleDownState>();
		case EFsmStateType.HookFlyIdleUp:
			return ClassManager.Get<HookFlyIdleUpState>();
		case EFsmStateType.CoolRunningMove:
			return ClassManager.Get<CoolRunningMove>();
		case EFsmStateType.CoolRunningJump:
			return ClassManager.Get<CoolRunningJump>();
		case EFsmStateType.CoolRunningSkill:
			return ClassManager.Get<CoolRunningMove>();
		case EFsmStateType.CoolRunningDoubleJump:
			return ClassManager.Get<CoolRunningDoubleJump>();
		case EFsmStateType.CoolRunningJumpLoop:
			return ClassManager.Get<CoolRunningJumpLoop>();
		case EFsmStateType.GuideJump:
			return ClassManager.Get<GuideJumpState>();
		case EFsmStateType.KiboCatchAim:
			return ClassManager.Get<KiboCatchAimState>();
		case EFsmStateType.KiboCatchAimFall:
			return ClassManager.Get<KiboCatchAimFallState>();
		case EFsmStateType.KiboCatchAimCurveJump:
			return ClassManager.Get<KiboCatchAimCurveJumpState>();
		case EFsmStateType.KiboCatchAimJumpLoop:
			return ClassManager.Get<KiboCatchAimJumpLoopState>();
		case EFsmStateType.KiboCatchAimCurveStandJump:
			return ClassManager.Get<KiboCatchAimCurveStandJumpState>();
		case EFsmStateType.BattleSpecialIdle:
			return ClassManager.Get<BattleSpecialIdleState>();
		default:
			Debug.LogError("Fsm状态机缺少状态类型:" + animationType);
			return null;
		}
	}

	public static IFsmState GetStateMachine()
	{
		return ClassManager.Get<BaseStateMachine>();
	}

	private static bool IsKiBo(EEntityType entityType)
	{
		if (entityType != EEntityType.Pet && entityType != EEntityType.Monster && entityType != EEntityType.ControllableEntity && entityType != EEntityType.KiBo && entityType != EEntityType.KiBoMonster)
		{
			return entityType == EEntityType.KiBoBoss;
		}
		return true;
	}

	public static void SetControlEntitySocialState(int id)
	{
		if (EntityManager.ControllingEntity.entity.data.entityType != EEntityType.Hero)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_social_wheel_action_forbidden"));
			return;
		}
		EntityManager.ControllingEntity.GetEntity<AliveEntity>().StartSocialAction(id);
		if (EntityManager.ControllingEntity.GetEntity<AliveEntity>().state.GetCurrentStateType() != EFsmStateType.Social)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_social_wheel_action_forbidden"));
		}
		else
		{
			AzurWorld.AnniversaryManager.Req_AnnivReportSocialAction(id);
		}
	}
}
