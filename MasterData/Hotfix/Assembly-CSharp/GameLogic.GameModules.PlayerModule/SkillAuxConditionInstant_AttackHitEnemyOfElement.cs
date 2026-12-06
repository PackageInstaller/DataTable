using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_AttackHitEnemyOfElement : SkillAuxConditionInstant
{
	private string _elementType = "";

	private int _paramInt;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount >= 2)
		{
			_elementType = in_listConditionParam.get_Item(1);
			if (_paramCount == 3)
			{
				_paramInt = in_listConditionParam.get_Item(2).ToInt();
				return true;
			}
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount >= 2 && in_suffer != null && in_suffer.BindChar != null && in_suffer.BindChar.Data != null && in_suffer.BindChar.Data.element_type.Contains(_elementType) && in_extraParamLong != null && in_extraParamLong.Length > 1)
		{
			if (_paramCount == 3 && _paramInt != in_extraParamLong[1])
			{
				return false;
			}
			GameData_Bullet data = Singleton<DataHub>.Get().GetData<GameData_Bullet>((int)in_extraParamLong[0]);
			if (data == null)
			{
				return false;
			}
			return in_selfNotNull.SkillAuxAttackInvincibleCheck(in_suffer, data.supressInvincibleLevel, in_extraParamVector3);
		}
		return false;
	}
}
