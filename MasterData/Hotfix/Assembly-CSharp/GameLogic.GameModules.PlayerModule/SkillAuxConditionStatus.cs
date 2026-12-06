using System.Collections.Generic;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public abstract class SkillAuxConditionStatus
{
	private int _condType;

	protected int _paramCount = 1;

	public int CondType => _condType;

	public abstract bool Init(List<string> in_listConditionParam);

	public abstract bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString);

	public static SkillAuxConditionStatus Create(List<string> listConditionParam)
	{
		if (listConditionParam.Count == 0)
		{
			return null;
		}
		int.TryParse(listConditionParam.get_Item(0), out var result);
		SkillAuxConditionStatus skillAuxConditionStatus = null;
		switch (result)
		{
		case 1:
			skillAuxConditionStatus = new SkillAuxConditionStatus_InvokerUsingSkillAction();
			break;
		case 2:
			skillAuxConditionStatus = new SkillAuxConditionStatus_InvokerHaveBuff();
			break;
		case 3:
			skillAuxConditionStatus = new SkillAuxConditionStatus_TeamHasType();
			break;
		case 4:
			skillAuxConditionStatus = new SkillAuxConditionStatus_TeamHasElement();
			break;
		case 5:
			skillAuxConditionStatus = new SkillAuxConditionStatus_NotInCombatTimeScale();
			break;
		case 6:
			skillAuxConditionStatus = new SkillAuxConditionStatus_AttackerHostileToDefender();
			break;
		case 7:
			skillAuxConditionStatus = new SkillAuxConditionStatus_SufferUsingSkillAction();
			break;
		case 8:
			skillAuxConditionStatus = new SkillAuxConditionStatus_SufferInAttackState();
			break;
		case 9:
			skillAuxConditionStatus = new SkillAuxConditionStatus_InvokerRpValue();
			break;
		case 10:
			skillAuxConditionStatus = new SkillAuxConditionStatus_InvokerHpValue();
			break;
		case 11:
			skillAuxConditionStatus = new SkillAuxConditionStatus_InvokerShieldValue();
			break;
		case 12:
			skillAuxConditionStatus = new SkillAuxConditionStatus_TargetHpValue();
			break;
		case 13:
			skillAuxConditionStatus = new SkillAuxConditionStatus_TargetShieldValue();
			break;
		case 14:
			skillAuxConditionStatus = new SkillAuxConditionStatus_TargetCharacterHasAlias();
			break;
		case 15:
			skillAuxConditionStatus = new SkillAuxConditionStatus_EnemyNumberNearMe();
			break;
		case 16:
			skillAuxConditionStatus = new SkillAuxConditionStatus_EnemyNumberNearMyTargetEnemy();
			break;
		case 17:
			skillAuxConditionStatus = new SkillAuxConditionStatus_CombatRank();
			break;
		case 18:
			skillAuxConditionStatus = new SkillAuxConditionStatus_SufferHaveBuff();
			break;
		case 19:
			skillAuxConditionStatus = new SkillAuxConditionStatus_BulletResult();
			break;
		case 20:
			skillAuxConditionStatus = new SkillAuxConditionStatus_BulletHitStrikeTrigger();
			break;
		case 21:
			skillAuxConditionStatus = new SkillAuxConditionStatus_MyAttackType();
			break;
		case 22:
			skillAuxConditionStatus = new SkillAuxConditionStatus_MyStaminaValue();
			break;
		case 23:
			skillAuxConditionStatus = new SkillAuxConditionStatus_ElementTypeDifferentNumberInTeam();
			break;
		case 24:
			skillAuxConditionStatus = new SkillAuxConditionStatus_ElementTypeNumberInTeam();
			break;
		case 25:
			skillAuxConditionStatus = new SkillAuxConditionStatus_ElementTypeSameNumberInTeam();
			break;
		case 26:
			skillAuxConditionStatus = new SkillAuxConditionStatus_Valid();
			break;
		case 27:
			skillAuxConditionStatus = new SkillAuxConditionStatus_InvokerUsingSkillActionByType();
			break;
		case 28:
			skillAuxConditionStatus = new SkillAuxConditionStatus_InvokerBuffLayers();
			break;
		case 29:
			skillAuxConditionStatus = new SkillAuxConditionStatus_HpLost();
			break;
		case 30:
			skillAuxConditionStatus = new SkillAuxConditionStatus_MyElementType();
			break;
		case 31:
			skillAuxConditionStatus = new SkillAuxConditionStatus_InvokerCharacterHasAlias();
			break;
		case 32:
			skillAuxConditionStatus = new SkillAuxConditionStatus_Attribute();
			break;
		case 33:
			skillAuxConditionStatus = new SkillAuxConditionStatus_InvokerSlpValue();
			break;
		case 34:
			skillAuxConditionStatus = new SkillAuxConditionStatus_SameElementInTeam();
			break;
		case 35:
			skillAuxConditionStatus = new SkillAuxConditionStatus_SufferBuffLayers();
			break;
		case 36:
			skillAuxConditionStatus = new SkillAuxConditionStatus_AttackTypeSameNumberInTeam();
			break;
		}
		if (skillAuxConditionStatus != null)
		{
			skillAuxConditionStatus._condType = result;
			skillAuxConditionStatus._paramCount = listConditionParam.Count;
			if (skillAuxConditionStatus.Init(listConditionParam))
			{
				return skillAuxConditionStatus;
			}
			return null;
		}
		return null;
	}
}
