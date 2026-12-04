#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AbilitySlot : IResetable
{
	public EAbilitySlotType AbilitySlotType;

	public IAbilityCore? BindingAbility;

	private AbilityInputHandler? _inputHandler;

	public World? OwnerWorld;

	public uint OwnerEntityId;

	public AbilityInputHandler? InputHandler => _inputHandler;

	public void Init(World ownerWorld, uint ownerEntityId, IAbilityCore bindingAbility, EAbilitySlotType abilitySlotType)
	{
		OwnerWorld = ownerWorld;
		OwnerEntityId = ownerEntityId;
		AbilitySlotType = abilitySlotType;
		EquipAbility(bindingAbility);
	}

	public void EquipAbility(IAbilityCore newAbility)
	{
		BindingAbility = newAbility;
		InitAbilityInputHandler(newAbility);
	}

	private void InitAbilityInputHandler(IAbilityCore newAbility)
	{
		AbilityCfg abilityCfg = newAbility?.GetAbilityCfg();
		if (abilityCfg == null)
		{
			Log.Error($"[AbilitySlot] Ability{newAbility?.AbilityID} AbilityCfg is null");
			_inputHandler = new DefaultAbilityInputHandler();
		}
		else if (abilityCfg.InputType == EAbilityInputType.MultiPhase)
		{
			_inputHandler = new MultiPhaseAbilityInputHandler();
		}
		else
		{
			_inputHandler = new DefaultAbilityInputHandler();
		}
	}

	public void UnEquipAbility()
	{
		BindingAbility = null;
	}

	private void ResetAbilityInputHandler()
	{
		_inputHandler = null;
	}

	public EAbilityTriggerResult TryTriggerBindingAbility(FAbilityActiveReasonParam abilityActiveReasonParam)
	{
		if (OwnerWorld != null && BindingAbility != null)
		{
			return BindingAbility.TryActiveAbility(OwnerWorld, abilityActiveReasonParam);
		}
		return EAbilityTriggerResult.SYS_ERROR;
	}

	public void HandleInputAction(EAbilityInputAction inputAction)
	{
		if (OwnerWorld != null && BindingAbility != null)
		{
			(BindingAbility as AbilityBase)?.HandleInput(inputAction);
		}
	}

	public bool IsActivating()
	{
		if (OwnerWorld != null && BindingAbility != null)
		{
			return BindingAbility.IsActivating();
		}
		return false;
	}

	public void Reset()
	{
		AbilitySlotType = EAbilitySlotType.None;
		BindingAbility = null;
	}

	public bool CheckAvailable()
	{
		if (OwnerWorld == null)
		{
			return false;
		}
		if (PawnUtil.EntityIsStun(OwnerWorld, OwnerEntityId) || PawnUtil.EntityIsFrozen(OwnerWorld, OwnerEntityId))
		{
			return false;
		}
		bool flag = false;
		switch (AbilitySlotType)
		{
		case EAbilitySlotType.Dash:
			flag = GamePlayStaticUtils.IsInStatusEffect(OwnerWorld, OwnerEntityId, EStatusEffectType.BlockDash);
			break;
		case EAbilitySlotType.BigSkill:
			flag = GamePlayStaticUtils.IsInStatusEffect(OwnerWorld, OwnerEntityId, EStatusEffectType.BlockBigAbility);
			break;
		case EAbilitySlotType.Fire:
		case EAbilitySlotType.StartFire:
			flag = GamePlayStaticUtils.IsInStatusEffect(OwnerWorld, OwnerEntityId, EStatusEffectType.BlockShoot);
			break;
		case EAbilitySlotType.Reload:
			flag = GamePlayStaticUtils.IsInStatusEffect(OwnerWorld, OwnerEntityId, EStatusEffectType.BlockReload);
			break;
		}
		return !flag;
	}
}
