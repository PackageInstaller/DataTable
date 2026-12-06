using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_BulletTerm : SkillAuxConditionInstant
{
	private string _alias;

	private string _op;

	private int _hitCounter;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount >= 4)
		{
			_alias = in_listConditionParam.get_Item(1);
			_op = in_listConditionParam.get_Item(2);
			_hitCounter = in_listConditionParam.get_Item(3).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount >= 4 && in_extraParamLong != null && in_extraParamLong.Length != 0 && !in_extraParamString.IsNullOrEmpty())
		{
			return Misc.LongCompare(_op, in_extraParamLong[0], _hitCounter);
		}
		return false;
	}
}
