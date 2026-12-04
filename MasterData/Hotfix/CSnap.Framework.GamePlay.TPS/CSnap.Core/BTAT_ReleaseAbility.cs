using CSnap.Math;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("释放技能(Bot)", 0)]
[Category("行为树/Bot")]
public class BTAT_ReleaseAbility : BT_ActionTask
{
	public BBParameter<int> AbilitySlotType;

	private AbilityBase ability;

	private float maxPressTime;

	private bool IsChargeAbility()
	{
		return maxPressTime > 0f;
	}

	protected override void OnExecute()
	{
		ability = AbilityUtils.GetAbilitySlotAbility(Context.AttachedEntityWorld, Context.OwnerEntity.ID, (EAbilitySlotType)AbilitySlotType.value) as AbilityBase;
		if (ability == null || ability.IsActivating())
		{
			EndAction(success: false);
			return;
		}
		maxPressTime = -1f;
		if (AbilitySlotType.value == 2)
		{
			SimulateDashInput(ability);
			EndAction(success: true);
			return;
		}
		EAbilityPhaseInputType inputType = ability.GetCurrentShowAbilityPhase().GetInputType();
		if (inputType == EAbilityPhaseInputType.Prepare || inputType == EAbilityPhaseInputType.Charge)
		{
			SimulateBigSkillInput(ability, isTrigger: true);
			if (inputType == EAbilityPhaseInputType.Charge)
			{
				maxPressTime = ability.GetCurrentShowAbilityPhase().GetPhaseCfg().MaxDurationTime * 0.9f;
			}
			else
			{
				maxPressTime = math.min(RandomUtil.worldRandomFloat(0.2f, 0.5f), ability.GetCurrentShowAbilityPhase().GetPhaseCfg().MaxDurationTime / 2f);
			}
		}
		else
		{
			SimulateBigSkillInput(ability, isTrigger: true);
			EndAction(success: true);
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (ability == null)
		{
			EndAction(success: false);
		}
		else if (maxPressTime - elapsedTime < 0f)
		{
			if (!ability.IsActivating())
			{
				EndAction(success: true);
				return;
			}
			SimulateBigSkillInput(ability, isTrigger: false);
			EndAction(success: true);
		}
	}

	private void SimulateDashInput(AbilityBase ability)
	{
		PlayerInputComponent playerInputComponent = Context.AttachedEntityWorld.GetEntity(Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId)?.GetComponent<PlayerInputComponent, Game>();
		if (playerInputComponent != null)
		{
			float x = RandomUtil.worldRandomFloat(-1f, 1f);
			float y = RandomUtil.worldRandomFloat(-1f, 1f);
			float2 inputAxisMove = new float2(x, y);
			playerInputComponent.InputAxisMove = inputAxisMove;
			SimulateBigSkillInput(this.ability, isTrigger: true);
		}
	}

	private void SimulateBigSkillInput(AbilityBase ability, bool isTrigger)
	{
		PlayerInputComponent playerInputComponent = Context.AttachedEntityWorld.GetEntity(Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId)?.GetComponent<PlayerInputComponent, Game>();
		if (playerInputComponent != null)
		{
			EAbilityPhaseInputType abilityInputType = ability.GetAbilityInputType();
			if (abilityInputType != EAbilityPhaseInputType.CoolDown)
			{
				EAbilityInputAction waitingInputAction = AbilityUtils.GetWaitingInputAction(abilityInputType);
				FPredictionKey fPredictionKey = ability.AllocPredictionKey(waitingInputAction, isTrigger);
				playerInputComponent.SkillFPredictionKeys.Add(fPredictionKey);
			}
		}
	}

	private void SimulateCancelInput(AbilityBase ability)
	{
		PlayerInputComponent playerInputComponent = Context.AttachedEntityWorld.GetEntity(Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId)?.GetComponent<PlayerInputComponent, Game>();
		if (playerInputComponent != null)
		{
			EAbilityInputAction inputAction = EAbilityInputAction.Cancel;
			FPredictionKey fPredictionKey = ability.AllocPredictionKey(inputAction, isTrigger: false);
			playerInputComponent.SkillFPredictionKeys.Add(fPredictionKey);
		}
	}

	protected override void OnStop(bool interrupted)
	{
		base.OnStop(interrupted);
		if (ability != null && interrupted && IsChargeAbility())
		{
			SimulateCancelInput(ability);
		}
	}
}
