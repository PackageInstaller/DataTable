using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncSkill : TriggerFunc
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
		if (dCombatBulletSkill != null && dCombatBulletSkill.BulletData != null && Singleton<DCombatManager>.Get().GetValidCombater(character) != null)
		{
			dCombatBulletSkill.Hit(character, _col, other);
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
	}

	public override void ColliderEnter(Collider other)
	{
		DCombatBulletSkill dCombatBulletSkill = _param.GetObject<DCombatBulletSkill>(0) ?? _col.GetComponentInParent<DCombatBulletSkill>();
		if (dCombatBulletSkill != null)
		{
			dCombatBulletSkill.Hit(_col, other);
		}
	}

	public override void ColliderExit(Collider other)
	{
	}
}
