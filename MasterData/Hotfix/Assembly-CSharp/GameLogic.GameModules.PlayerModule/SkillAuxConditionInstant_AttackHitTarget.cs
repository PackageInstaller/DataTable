using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_AttackHitTarget : SkillAuxConditionInstant
{
	private int _paramInt;

	private string _paramString = "";

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 2)
		{
			_paramInt = in_listConditionParam.get_Item(1).ToInt();
			return true;
		}
		if (_paramCount == 3)
		{
			_paramString = in_listConditionParam.get_Item(2);
			return true;
		}
		return true;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_extraParamLong != null && in_extraParamLong.Length > 1)
		{
			if (_paramCount == 2 && _paramInt != in_extraParamLong[1])
			{
				return false;
			}
			if (_paramCount == 3)
			{
				if (in_extraParamString.IsNullOrEmpty())
				{
					return false;
				}
				if (!in_extraParamString.LineSpliteContain_and(_paramString))
				{
					return false;
				}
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
