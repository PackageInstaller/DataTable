namespace Lens.Gameplay.Modules.BigWorld;

public class ControlPropertyUtility
{
	public static void AddControlProperty(AliveData data, EControlElementType type)
	{
		SetControlProperty(data, type, isAdd: true);
	}

	public static void RemoveControlProperty(AliveData data, EControlElementType type)
	{
		SetControlProperty(data, type, isAdd: false);
	}

	private static void SetControlProperty(AliveData data, EControlElementType type, bool isAdd)
	{
		if (isAdd)
		{
			data.controlProperty.AddControlElementMask(type);
		}
		else
		{
			data.controlProperty.RemoveControlElementMask(type);
		}
		switch (type)
		{
		case EControlElementType.FreezeSkillSlot1:
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Skill1, !isAdd);
			break;
		case EControlElementType.FreezeSkillSlot2:
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Skill2, !isAdd);
			break;
		case EControlElementType.FreezeSkillSlot3:
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.UltraSkill, !isAdd);
			break;
		case EControlElementType.FreezeJump:
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, !isAdd);
			break;
		case EControlElementType.FreezeDodge:
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, !isAdd);
			break;
		case EControlElementType.Stun:
			data.controlProperty.SetCanMove(!isAdd);
			data.controlProperty.SetCanAttack(!isAdd);
			data.controlProperty.SetCanSkill(!isAdd);
			data.controlProperty.SetCanRotate(!isAdd);
			break;
		case EControlElementType.Frozen:
			data.controlProperty.SetCanMove(!isAdd);
			data.controlProperty.SetCanAttack(!isAdd);
			data.controlProperty.SetCanSkill(!isAdd);
			data.controlProperty.SetCanRotate(!isAdd);
			break;
		case EControlElementType.KnockUp:
			data.controlProperty.SetCanMove(!isAdd);
			data.controlProperty.SetCanAttack(!isAdd);
			data.controlProperty.SetCanSkill(!isAdd);
			data.controlProperty.SetCanRotate(!isAdd);
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, !isAdd);
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, !isAdd);
			break;
		case EControlElementType.Down:
			data.controlProperty.SetCanMove(!isAdd);
			data.controlProperty.SetCanAttack(!isAdd);
			data.controlProperty.SetCanSkill(!isAdd);
			data.controlProperty.SetCanRotate(!isAdd);
			break;
		case EControlElementType.StandUp:
			data.controlProperty.SetCanMove(!isAdd);
			data.controlProperty.SetCanAttack(!isAdd);
			data.controlProperty.SetCanSkill(!isAdd);
			data.controlProperty.SetCanRotate(!isAdd);
			break;
		case EControlElementType.Silence:
			data.controlProperty.SetCanSkill(!isAdd);
			break;
		case EControlElementType.FreezeMove:
			data.controlProperty.SetCanMove(!isAdd);
			break;
		case EControlElementType.FreezeAttack:
			data.controlProperty.SetCanAttack(!isAdd);
			break;
		case EControlElementType.FreezeRotate:
			data.controlProperty.SetCanRotate(!isAdd);
			break;
		case EControlElementType.KnockBack:
			data.controlProperty.SetCanMove(!isAdd);
			data.controlProperty.SetCanAttack(!isAdd);
			data.controlProperty.SetCanSkill(!isAdd);
			data.controlProperty.SetCanRotate(!isAdd);
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, !isAdd);
			break;
		case EControlElementType.Hit:
			data.controlProperty.SetCanMove(!isAdd);
			data.controlProperty.SetCanAttack(!isAdd);
			data.controlProperty.SetCanSkill(!isAdd);
			data.controlProperty.SetCanRotate(!isAdd);
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, !isAdd);
			break;
		case EControlElementType.HeavyHit:
			data.controlProperty.SetCanMove(!isAdd);
			data.controlProperty.SetCanAttack(!isAdd);
			data.controlProperty.SetCanSkill(!isAdd);
			data.controlProperty.SetCanRotate(!isAdd);
			data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, !isAdd);
			break;
		case EControlElementType.WeakBreak:
			data.controlProperty.SetCanMove(!isAdd);
			data.controlProperty.SetCanAttack(!isAdd);
			data.controlProperty.SetCanSkill(!isAdd);
			data.controlProperty.SetCanRotate(!isAdd);
			break;
		case EControlElementType.FreezeSkillMove:
			data.controlProperty.SetCanSkillMove(!isAdd);
			break;
		case EControlElementType.Bond:
		case EControlElementType.Sleep:
		case EControlElementType.MindControl:
			break;
		}
	}
}
