using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_BulletHitStrikeTrigger : SkillAuxConditionStatus
{
	private int _paramInt;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 2)
		{
			_paramInt = in_listConditionParam.get_Item(1).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_suffer != null && _paramCount == 2 && in_extraParamLong != null && in_extraParamLong.Length != 0)
		{
			GameData_Bullet data = Singleton<DataHub>.Get().GetData<GameData_Bullet>((int)in_extraParamLong[0]);
			if (data == null)
			{
				return false;
			}
			if (_paramInt == 1)
			{
				if (data.hitStrikeTrigger != 0)
				{
					return data.hitStrikeTrigger == 2;
				}
				return true;
			}
			return data.hitStrikeTrigger == 1;
		}
		return false;
	}
}
