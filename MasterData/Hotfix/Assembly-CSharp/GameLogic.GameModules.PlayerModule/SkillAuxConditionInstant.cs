using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public abstract class SkillAuxConditionInstant
{
	private int _condType;

	protected int _paramCount = 1;

	public int CondType => _condType;

	public abstract bool Init(List<string> in_listConditionParam);

	public abstract bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString);

	public static SkillAuxConditionInstant Create(string in_conditionStr)
	{
		if (in_conditionStr.IsNullOrEmpty())
		{
			return null;
		}
		List<string> list = in_conditionStr.ParseCommonStrFromStr_cache();
		if (list.Count == 0)
		{
			return null;
		}
		int.TryParse(list.get_Item(0), out var result);
		SkillAuxConditionInstant skillAuxConditionInstant = null;
		switch (result)
		{
		case 1:
			skillAuxConditionInstant = new SkillAuxConditionInstant_DungeonStart();
			break;
		case 2:
			skillAuxConditionInstant = new SkillAuxConditionInstant_HpShell();
			break;
		case 3:
			skillAuxConditionInstant = new SkillAuxConditionInstant_BeHit();
			break;
		case 4:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackHitTarget();
			break;
		case 5:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackHitEnemyOfAttackType();
			break;
		case 6:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackHitEnemyOfElement();
			break;
		case 7:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackHitEnemyOfBuffAlias();
			break;
		case 8:
			skillAuxConditionInstant = new SkillAuxConditionInstant_InFightZone();
			break;
		case 9:
			skillAuxConditionInstant = new SkillAuxConditionInstant_HP();
			break;
		case 10:
			skillAuxConditionInstant = new SkillAuxConditionInstant_RP();
			break;
		case 11:
			skillAuxConditionInstant = new SkillAuxConditionInstant_BeCriticaled();
			break;
		case 12:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackCritical();
			break;
		case 15:
			skillAuxConditionInstant = new SkillAuxConditionInstant_Fail();
			break;
		case 13:
			skillAuxConditionInstant = new SkillAuxConditionInstant_SwitchOut();
			break;
		case 14:
			skillAuxConditionInstant = new SkillAuxConditionInstant_SwitchIn();
			break;
		case 16:
			skillAuxConditionInstant = new SkillAuxConditionInstant_Combo();
			break;
		case 17:
			skillAuxConditionInstant = new SkillAuxConditionInstant_ShieldPoint();
			break;
		case 18:
			skillAuxConditionInstant = new SkillAuxConditionInstant_KillbyMeUseBullet();
			break;
		case 19:
			skillAuxConditionInstant = new SkillAuxConditionInstant_KillbyMeUseBuff();
			break;
		case 20:
			skillAuxConditionInstant = new SkillAuxConditionInstant_KillbyMe();
			break;
		case 21:
			skillAuxConditionInstant = new SkillAuxConditionInstant_UseSkillAction();
			break;
		case 36:
			skillAuxConditionInstant = new SkillAuxConditionInstant_TeammateUseSkillType();
			break;
		case 44:
			skillAuxConditionInstant = new SkillAuxConditionInstant_TeamUseSkillAction();
			break;
		case 22:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AddBuff();
			break;
		case 37:
			skillAuxConditionInstant = new SkillAuxConditionInstant_RemoveBuff();
			break;
		case 23:
			skillAuxConditionInstant = new SkillAuxConditionInstant_KillbyMeUseSkillAction();
			break;
		case 24:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackHitTargetLetShieldEmpty();
			break;
		case 25:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackHitTargetLetShieldEmptyUseSkillAction();
			break;
		case 26:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackHitTargetLetShieldEmptyUseBullet();
			break;
		case 27:
			skillAuxConditionInstant = new SkillAuxConditionInstant_CombatRankUp();
			break;
		case 34:
			skillAuxConditionInstant = new SkillAuxConditionInstant_CombatRankDown();
			break;
		case 28:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackHitEnemyUseBullet();
			break;
		case 29:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackerCauseTargetElementReaction();
			break;
		case 35:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackerCauseTargetElementReactionType();
			break;
		case 30:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackerCauseTargetCreateBuffOfAlias();
			break;
		case 31:
			skillAuxConditionInstant = new SkillAuxConditionInstant_MyBuffOfAliasCount();
			break;
		case 32:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AddBuffGroup();
			break;
		case 38:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackerCauseTargetCreateBuffGroup();
			break;
		case 33:
			skillAuxConditionInstant = new SkillAuxConditionInstant_MyHpDecreaseToZeroWhileLockHp();
			break;
		case 39:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackerCauseTargetDamage();
			break;
		case 40:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackerCauseTargetRecover();
			break;
		case 41:
			skillAuxConditionInstant = new SkillAuxConditionInstant_StaminaCost();
			break;
		case 42:
			skillAuxConditionInstant = new SkillAuxConditionInstant_BeHeal();
			break;
		case 43:
			skillAuxConditionInstant = new SkillAuxConditionInstant_Attribute();
			break;
		case 45:
			skillAuxConditionInstant = new SkillAuxConditionInstant_AttackerBulletCauseTargetDamage();
			break;
		case 46:
			skillAuxConditionInstant = new SkillAuxConditionInstant_DamageByBullet();
			break;
		case 47:
			skillAuxConditionInstant = new SkillAuxConditionInstant_SkillActionEnd();
			break;
		case 48:
			skillAuxConditionInstant = new SkillAuxConditionInstant_BulletTerm();
			break;
		case 49:
			skillAuxConditionInstant = new SkillAuxConditionInstant_InstigatorRemoveBuff();
			break;
		case 50:
			skillAuxConditionInstant = new SkillAuxConditionInstant_InstigatorAddBuff();
			break;
		}
		if (skillAuxConditionInstant != null)
		{
			skillAuxConditionInstant._condType = result;
			skillAuxConditionInstant._paramCount = list.Count;
			if (skillAuxConditionInstant.Init(list))
			{
				return skillAuxConditionInstant;
			}
			return null;
		}
		return null;
	}
}
