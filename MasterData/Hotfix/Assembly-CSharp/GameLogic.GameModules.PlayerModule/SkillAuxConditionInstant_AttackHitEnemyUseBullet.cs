using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_AttackHitEnemyUseBullet : SkillAuxConditionInstant
{
	private string _paramString = "";

	private int _type;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 1 || _paramCount == 2 || _paramCount == 3)
		{
			if (_paramCount == 2)
			{
				_paramString = in_listConditionParam.get_Item(1);
				return true;
			}
			if (_paramCount == 3)
			{
				_paramString = in_listConditionParam.get_Item(1);
				_type = in_listConditionParam.get_Item(2).ToInt();
				return true;
			}
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if ((_paramCount == 1 || _paramCount == 2 || _paramCount == 3) && in_extraParamLong != null && in_extraParamLong.Length != 0)
		{
			GameData_Bullet data = Singleton<DataHub>.Get().GetData<GameData_Bullet>((int)in_extraParamLong[0]);
			if (data == null)
			{
				return false;
			}
			if (_paramCount == 2 && !in_extraParamString.LineSpliteContain_and(_paramString))
			{
				return false;
			}
			if (_paramCount == 3)
			{
				string paramString = _paramString;
				int type = _type;
				int num = data.RealDamageType(in_invoker);
				if (data.elementEndureValue <= 0)
				{
					return false;
				}
				if (type != 0 && type != num)
				{
					return false;
				}
				if (!paramString.IsNullOrEmpty(containUnderLine: true) && !in_extraParamString.LineSpliteContain_and(paramString))
				{
					return false;
				}
			}
			return in_selfNotNull.SkillAuxAttackInvincibleCheck(in_suffer, data.supressInvincibleLevel, in_extraParamVector3);
		}
		return false;
	}
}
