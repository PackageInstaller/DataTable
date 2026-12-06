using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncBuff : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		DCombatBulletSkill dCombatBulletSkill = _param.GetObject<DCombatBulletSkill>(0) ?? _col.GetComponentInParent<DCombatBulletSkill>();
		float num = _param.GetFloat(1);
		int effectAngle = _param.GetInt(3);
		if (num > 0f && !CheckInRing(num, effectAngle, other))
		{
			return false;
		}
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(character);
		if (validCombater != null)
		{
			if (dCombatBulletSkill != null && dCombatBulletSkill.BulletData != null)
			{
				if (validCombater.GhostInvincible > dCombatBulletSkill.BulletData.supressInvincibleLevel)
				{
					return false;
				}
				if (validCombater.Core.GetInvincibleLevel(dCombatBulletSkill.transform.position) > dCombatBulletSkill.BulletData.supressInvincibleLevel)
				{
					return false;
				}
				if (!dCombatBulletSkill.TargetFilter(dCombatBulletSkill.BulletData.target, validCombater))
				{
					return false;
				}
				dCombatBulletSkill.HitCounter++;
			}
			int num2 = _param.GetInt(0);
			bool flag = _param.GetInt(1) == 1;
			bool flag2 = _param.GetInt(2) == 1;
			if (flag)
			{
				if (flag2 && dCombatBulletSkill != null && dCombatBulletSkill.Skill != null)
				{
					num2 += dCombatBulletSkill.Skill.RawLevelWithAwake;
				}
				float in_lifeTime = _param.GetFloat(0);
				DCombatDefine.CombatContext in_instigator = _param.GetObject<DCombatDefine.CombatContext>(1);
				validCombater.CreateBuffGroup(num2, in_lifeTime, in_instigator, in_allowNegativeGroup: false, in_allowNegativeBuff: false);
			}
			else
			{
				float life = _param.GetFloat(0);
				if (flag2 && dCombatBulletSkill != null && dCombatBulletSkill.Skill != null)
				{
					num2 += dCombatBulletSkill.Skill.RawLevelWithAwake;
				}
				DCombatDefine.CombatContext instigator = _param.GetObject<DCombatDefine.CombatContext>(1);
				validCombater.CreateBuff(num2, life, instigator);
			}
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}
}
