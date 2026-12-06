using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncKillAllMonsters : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		List<DCombater> combaters = new List<DCombater>();
		Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Blue, ref combaters);
		for (int i = 0; i < combaters.Count; i++)
		{
			DCombater dCombater = combaters.get_Item(i);
			if (dCombater != null && dCombater.Valid && dCombater.Alive)
			{
				dCombater.ClearBuffOfType(DCombatDefine.BuffType.LockHp);
				dCombater.ClearBuffOfType(DCombatDefine.BuffType.LockHpAtRatio);
				dCombater.CreateBuff(DCombatDefine.BuffTerminate, -1f, null);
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
