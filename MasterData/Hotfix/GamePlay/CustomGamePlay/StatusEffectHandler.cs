using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class StatusEffectHandler : IResetable
{
	private Entity _ownerEntity;

	private World _ownerWorld;

	private OnPropertyChange _onFreezeLabelChange;

	private OnPropertyChange _onStunLabelChange;

	private OnPropertyChange _onBurnLabelChange;

	private OnPropertyChange _onImprisonLabelChange;

	private OnPropertyChange _onBlindLabelChange;

	private OnPropertyChange _onMoveSpeedRateChange;

	private OnPropertyChange _onInvincibleStateChange;

	private OnPropertyChange _onHiddenStateChange;

	private OnPropertyChange _onPhysicIgnorePropertyChange;

	private OnPropertyChange _onImmuneControlPropertyChange;

	private OnPropertyChange _onImmuneMovementPropertyChange;

	private OnPropertyChange _onBlockBigAbilityPropertyLabelChange;

	private OnPropertyChange _onBlockDashPropertyLabelChange;

	private OnPropertyChange _onBlockMovePropertyLabelChange;

	private OnPropertyChange _onBlockJumpPropertyLabelChange;

	private OnPropertyChange _onBlockShootPropertyLabelChange;

	private OnPropertyChange _onBlockChangeRolePropertyLabelChange;

	private OnPropertyChange _onTurretInvinciblePropertyLabelChange;

	private OnPropertyChange _onBlockReloadPropertyLabelChange;

	private OnPropertyChange _onImmuneDamagePropertyLabelChange;

	public StatusEffectHandler()
	{
		_onFreezeLabelChange = OnFreezeLabelChange;
		_onStunLabelChange = OnStunLabelChange;
		_onBurnLabelChange = OnBurnLabelChange;
		_onImprisonLabelChange = OnImprisonLabelChange;
		_onBlindLabelChange = OnBlindLabelChange;
		_onMoveSpeedRateChange = OnMoveSpeedRateChange;
		_onInvincibleStateChange = OnInvincibleStateChange;
		_onHiddenStateChange = OnHiddenStateChange;
		_onPhysicIgnorePropertyChange = OnPhysicIgnorePropertyChange;
		_onImmuneControlPropertyChange = OnImmuneControlPropertyChange;
		_onImmuneMovementPropertyChange = OnImmuneMovementPropertyChange;
		_onBlockBigAbilityPropertyLabelChange = OnBlockBigAbilityPropertyLabelChange;
		_onBlockDashPropertyLabelChange = OnBlockDashPropertyLabelChange;
		_onBlockMovePropertyLabelChange = OnBlockMovePropertyLabelChange;
		_onBlockJumpPropertyLabelChange = OnBlockJumpPropertyLabelChange;
		_onBlockShootPropertyLabelChange = OnBlockShootPropertyLabelChange;
		_onBlockChangeRolePropertyLabelChange = OnBlockChangeRolePropertyLabelChange;
		_onTurretInvinciblePropertyLabelChange = OnTurretInvinciblePropertyLabelChange;
		_onBlockReloadPropertyLabelChange = OnBlockReloadPropertyLabelChange;
		_onImmuneDamagePropertyLabelChange = OnImmuneDamagePropertyLabelChange;
	}

	public void Initialize(World world, Entity ownerEntity)
	{
		_ownerWorld = world;
		_ownerEntity = ownerEntity;
		PropertyComponent component = _ownerEntity.GetComponent<PropertyComponent, Game>();
		if (component != null)
		{
			component.RegisterOnValueChangeEvent(EPropertyEnum.FreezePropertyLabel, _onFreezeLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.StunPropertyLabel, _onStunLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.BurnPropertyLabel, _onBurnLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.ImprisonPropertyLabel, _onImprisonLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.BlindPropertyLabel, _onBlindLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.MoveSpeedRate, _onMoveSpeedRateChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.InvinciblePropertyLabel, _onInvincibleStateChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.HiddenPropertyLabel, _onHiddenStateChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.PhysicIgnorePropertyLabel, _onPhysicIgnorePropertyChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.ImmuneControlPropertyLabel, _onImmuneControlPropertyChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.ImmuneMovementLabel, _onImmuneMovementPropertyChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.BlockBigAbilityPropertyLabel, _onBlockBigAbilityPropertyLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.BlockDashPropertyLabel, _onBlockDashPropertyLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.BlockMoveLabel, _onBlockMovePropertyLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.BlockJumpLabel, _onBlockJumpPropertyLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.BlockshootLabel, _onBlockShootPropertyLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.BlockSwapLabel, _onBlockChangeRolePropertyLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.TurretInvinciblePropertyLabel, _onTurretInvinciblePropertyLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.BlockReloadLabel, _onBlockReloadPropertyLabelChange);
			component.RegisterOnValueChangeEvent(EPropertyEnum.ImmuneDamageLable, _onImmuneDamagePropertyLabelChange);
		}
	}

	public static bool IsInStatusState(World world, uint entityId, EStatusEffectType type)
	{
		if (type == EStatusEffectType.ReduceSpeed)
		{
			return GamePlayStaticUtils.GetFinalPropertyValue(world, entityId, EPropertyEnum.MoveSpeedRate) < 1f;
		}
		EPropertyEnum propertyEnumByStatusType = GetPropertyEnumByStatusType(type);
		if (propertyEnumByStatusType == EPropertyEnum.None)
		{
			return false;
		}
		return GamePlayStaticUtils.GetFinalPropertyValue(world, entityId, propertyEnumByStatusType) > 0.0001f;
	}

	public static EPropertyEnum GetPropertyEnumByStatusType(EStatusEffectType type)
	{
		return type switch
		{
			EStatusEffectType.PhysicIgnore => EPropertyEnum.PhysicIgnorePropertyLabel, 
			EStatusEffectType.Stun => EPropertyEnum.StunPropertyLabel, 
			EStatusEffectType.Imprison => EPropertyEnum.ImprisonPropertyLabel, 
			EStatusEffectType.Burn => EPropertyEnum.BurnPropertyLabel, 
			EStatusEffectType.Blind => EPropertyEnum.BlindPropertyLabel, 
			EStatusEffectType.Invincible => EPropertyEnum.InvinciblePropertyLabel, 
			EStatusEffectType.BlockDash => EPropertyEnum.BlockDashPropertyLabel, 
			EStatusEffectType.BlockBigAbility => EPropertyEnum.BlockBigAbilityPropertyLabel, 
			EStatusEffectType.TurretInvincible => EPropertyEnum.TurretInvinciblePropertyLabel, 
			EStatusEffectType.ImmuneMove => EPropertyEnum.ImmuneMovementLabel, 
			EStatusEffectType.BlockMove => EPropertyEnum.BlockMoveLabel, 
			EStatusEffectType.BlockJump => EPropertyEnum.BlockJumpLabel, 
			EStatusEffectType.BlockShoot => EPropertyEnum.BlockshootLabel, 
			EStatusEffectType.BlockChangeRole => EPropertyEnum.BlockSwapLabel, 
			EStatusEffectType.BlockReload => EPropertyEnum.BlockReloadLabel, 
			EStatusEffectType.ImmuneControl => EPropertyEnum.ImmuneControlPropertyLabel, 
			EStatusEffectType.ImmuneDamage => EPropertyEnum.ImmuneDamageLable, 
			EStatusEffectType.Hidden => EPropertyEnum.HiddenPropertyLabel, 
			EStatusEffectType.Freeze => EPropertyEnum.FreezePropertyLabel, 
			EStatusEffectType.ReduceSpeed => EPropertyEnum.MoveSpeedRate, 
			_ => EPropertyEnum.None, 
		};
	}

	private void SendStatusChangeEvent(StatusEffectChangeInfo changeInfo)
	{
		_ownerEntity.GetComponent<StatusEffectComponent, Game>()?.SendStatusChangeEvent(changeInfo);
	}

	private void SendAddStatusEffect(EStatusEffectType type)
	{
		SendStatusChangeEvent(new StatusEffectChangeInfo
		{
			StatusType = type,
			ChangeType = EStatusEffectChangeType.Add
		});
	}

	private void SendRefreshStatusEffect(EStatusEffectType type)
	{
		SendStatusChangeEvent(new StatusEffectChangeInfo
		{
			StatusType = type,
			ChangeType = EStatusEffectChangeType.Refresh
		});
	}

	private void SendRemoveStatusEffect(EStatusEffectType type)
	{
		SendStatusChangeEvent(new StatusEffectChangeInfo
		{
			StatusType = type,
			ChangeType = EStatusEffectChangeType.Remove
		});
	}

	private void CalStatusLabelAndSendEffect(EStatusEffectType type, float oldValue, float newValue)
	{
		if (oldValue < 0.0001f && newValue > 0.0001f)
		{
			SendAddStatusEffect(type);
		}
		else if (oldValue > 0.0001f && newValue > 0.0001f && newValue > oldValue)
		{
			SendRefreshStatusEffect(type);
		}
		else if (oldValue > 0.0001f && newValue < 0.0001f)
		{
			SendRemoveStatusEffect(type);
		}
	}

	private void OnFreezeLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.Freeze, oldValue, newValue);
	}

	private void OnStunLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.Stun, oldValue, newValue);
	}

	private void OnBurnLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.Burn, oldValue, newValue);
	}

	private void OnImprisonLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.Imprison, oldValue, newValue);
	}

	private void OnBlindLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.Blind, oldValue, newValue);
	}

	private void OnInvincibleStateChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.Invincible, oldValue, newValue);
	}

	private void OnHiddenStateChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.Hidden, oldValue, newValue);
	}

	private void OnPhysicIgnorePropertyChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.PhysicIgnore, oldValue, newValue);
	}

	private void OnImmuneControlPropertyChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.ImmuneControl, oldValue, newValue);
	}

	private void OnImmuneMovementPropertyChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.ImmuneMove, oldValue, newValue);
	}

	private void OnBlockBigAbilityPropertyLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.BlockBigAbility, oldValue, newValue);
	}

	private void OnBlockDashPropertyLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.BlockDash, oldValue, newValue);
	}

	private void OnBlockMovePropertyLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.BlockMove, oldValue, newValue);
	}

	private void OnBlockJumpPropertyLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.BlockJump, oldValue, newValue);
	}

	private void OnBlockShootPropertyLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.BlockShoot, oldValue, newValue);
	}

	private void OnBlockChangeRolePropertyLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.BlockChangeRole, oldValue, newValue);
	}

	private void OnTurretInvinciblePropertyLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.TurretInvincible, oldValue, newValue);
	}

	private void OnBlockReloadPropertyLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.BlockReload, oldValue, newValue);
	}

	private void OnImmuneDamagePropertyLabelChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		CalStatusLabelAndSendEffect(EStatusEffectType.ImmuneDamage, oldValue, newValue);
	}

	private void OnMoveSpeedRateChange(PropertyChangeInfo propertyChangeInfo)
	{
		float oldValue = propertyChangeInfo.oldValue;
		float newValue = propertyChangeInfo.newValue;
		EStatusEffectType type = EStatusEffectType.ReduceSpeed;
		if (oldValue >= 1f && newValue < 1f)
		{
			SendAddStatusEffect(type);
		}
		else if (oldValue < 1f && newValue < 1f && newValue < oldValue)
		{
			SendRefreshStatusEffect(type);
		}
		else if (oldValue <= 1f && newValue >= 1f)
		{
			SendRemoveStatusEffect(type);
		}
	}

	public void Reset()
	{
		_ownerWorld = null;
		_ownerEntity = null;
	}
}
