using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Gameplay.Modules.Service.BigWorld.AttributeService;

public class RemoteControlStrategyAttribute : IEntityControlStrategy_Attribute
{
	private EntityHandle _mHandleHandle;

	public RemoteControlStrategyAttribute(EntityHandle handle)
	{
		_mHandleHandle = handle;
	}

	public void OnAttributeSync_Int(EAttributeType key, int value)
	{
		AliveEntity entity = _mHandleHandle.GetEntity<AliveEntity>();
		switch (key)
		{
		case EAttributeType.FlyVerticalDir:
			entity.state.globalData.flyVerticalDir = value;
			break;
		case EAttributeType.SlopAngle:
			entity.state.globalData.slopAngle = value;
			break;
		case EAttributeType.ForbiddenGroupMask:
			entity.data.skillSyncInfo.SetForbiddenSkillGroup(value);
			break;
		case EAttributeType.CurrentMoveType:
			entity.data.controlProperty.currentMoveType = (ControlProperty.EMoveType)value;
			break;
		case EAttributeType.WeakState:
			if (Macro.IsBattleSimulator)
			{
				entity.data.controlProperty.SetWeakState((EWeakBreakState)value);
			}
			break;
		case EAttributeType.StealthCounter:
			entity.data.controlProperty.SetStealthCounter(value);
			break;
		case EAttributeType.SpeedRate:
		{
			float num3 = Converter.ToFloat(value);
			entity.data.doMoveProperty.speedRate = num3;
			entity.data.animator.SetFloat(AnimParamHash.SpeedRate, num3);
			break;
		}
		case EAttributeType.MoveDirX:
		{
			float num2 = Converter.ToFloat(value);
			entity.data.doMoveProperty.moveDirX = num2;
			entity.data.animator.SetFloat(AnimParamHash.MoveDirX, num2);
			break;
		}
		case EAttributeType.MoveDirZ:
		{
			float num = Converter.ToFloat(value);
			entity.data.doMoveProperty.moveDirZ = num;
			entity.data.animator.SetFloat(AnimParamHash.MoveDirZ, num);
			break;
		}
		case EAttributeType.WaterDepth:
			entity.data.characterControlProperty.waterDepth = Converter.ToFloat(value);
			break;
		case EAttributeType.WaterLevel:
			entity.data.characterControlProperty.waterLevel = Converter.ToFloat(value);
			break;
		case EAttributeType.LastVelocitySpeed:
			entity.state.globalData.lastVelocitySpeed = Converter.ToFloat(value);
			break;
		case EAttributeType.LocomotionX:
			entity.data.animator.SetFloat(AnimParamHash.LocomotionX, Converter.ToFloat(value));
			break;
		case EAttributeType.LocomotionZ:
			entity.data.animator.SetFloat(AnimParamHash.LocomotionZ, Converter.ToFloat(value));
			break;
		case EAttributeType.CollectWeaponId:
			entity.data.collectProperty?.SetWeaponId(value);
			break;
		case EAttributeType.CollectTargetId:
			entity.data.collectProperty?.SetCollectEntityId(value);
			break;
		case EAttributeType.CollectTargetGuid:
			entity.data.collectProperty?.SetTargetGuid(value);
			break;
		case EAttributeType.CollectType:
			entity.data.collectProperty?.SetCollectType((ECollectType)value);
			break;
		case EAttributeType.Swim:
		case EAttributeType.FlyWaterCheck:
		case EAttributeType.IsEvadeKeyPressOverTime:
		case EAttributeType.MonsterIKTarget:
		case EAttributeType.MonsterIKPoint:
		case EAttributeType.PetBackgroundState:
		case EAttributeType.OnWalk:
		case EAttributeType.RemoteEvadeFastRun:
		case EAttributeType.PopperParty:
		case EAttributeType.AnimStateName:
		case EAttributeType.CollectComplete:
			break;
		}
	}

	public void OnAttributeSync_Float(EAttributeType key, float value)
	{
		MJLog.LogError("OnAttributeSync_Float: 禁止使用Float!");
	}

	public void OnAttributeSync_Bool(EAttributeType key, bool value)
	{
		AliveEntity entity = _mHandleHandle.GetEntity<AliveEntity>();
		switch (key)
		{
		case EAttributeType.IsGrounded:
			entity.data.characterControlProperty.isGroundedFromServer = value;
			break;
		case EAttributeType.IsEvadeBack:
			entity.data.skillSyncInfo.SetEvadeType(value ? EEvadeDirectionType.Back : EEvadeDirectionType.Forward);
			break;
		case EAttributeType.OnWalk:
			entity.data.onWalk = value;
			entity.data.animator.SetBool(AnimParamHash.Walk, value);
			break;
		case EAttributeType.RemoteEvadeFastRun:
			entity.data.characterControlProperty.remoteEvadeFastRun = value;
			entity.state.SetBool(entity.state.globalData.FastRun, value);
			entity.data.animator.SetBool(AnimParamHash.FastRunning, value);
			break;
		case EAttributeType.Swim:
			entity.data.animator.SetBool(AnimParamHash.Swim, value);
			if (!entity.data.characterControlProperty.swim & value)
			{
				entity.data.animator.CrossFade("SwimingStart", 0.1f);
			}
			entity.data.characterControlProperty.swim = value;
			break;
		case EAttributeType.FlyWaterCheck:
			entity.data.characterControlProperty.SetFlyWaterCheck(value);
			break;
		case EAttributeType.IsEvadeKeyPressOverTime:
			entity.data.controlProperty.isEvadeKeyPressOverTime = value;
			break;
		case EAttributeType.PetBackgroundState:
			if (entity is PetEntity petEntity && !petEntity.data.remoteSwitch && petEntity.data.controlProperty.background != value)
			{
				petEntity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
				petEntity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
				if (value)
				{
					petEntity.SetDisappear(dontSync: true);
				}
				else
				{
					petEntity.SetShow(dontSync: true);
				}
			}
			break;
		case EAttributeType.PopperParty:
			entity.data.SetPopperPartyObserveState(_mHandleHandle, value);
			break;
		case EAttributeType.CollectComplete:
			entity.data.collectProperty?.SetCollectComplete(value);
			if (value && entity.state != null && entity.state.GetCurrentStateType() == EFsmStateType.CutStone)
			{
				entity.handler.collectionCompleteHandler?.Invoke();
			}
			break;
		}
	}

	public void OnAttributeSync_String(EAttributeType key, string value)
	{
		AliveEntity entity = _mHandleHandle.GetEntity<AliveEntity>();
		switch (key)
		{
		case EAttributeType.MonsterIKPoint:
			entity.data.characterControlProperty.SetRemoteLookAtPoint(value);
			break;
		case EAttributeType.AnimStateName:
			if (!string.IsNullOrEmpty(value))
			{
				entity.data.remoteSyncAnimStateName = value;
			}
			break;
		}
	}

	public void OnAttributeSync_Long(EAttributeType key, long value)
	{
		AliveEntity entity = _mHandleHandle.GetEntity<AliveEntity>();
		if (key == EAttributeType.MonsterIKTarget)
		{
			entity.data.characterControlProperty.SetRemoteLookAtUuid(value);
		}
	}
}
