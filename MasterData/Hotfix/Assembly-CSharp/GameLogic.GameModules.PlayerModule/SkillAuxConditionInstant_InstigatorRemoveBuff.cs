using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_InstigatorRemoveBuff : SkillAuxConditionInstant
{
	private string _alias = "";

	private int _show;

	public override bool Init(List<string> in_listConditionParam)
	{
		int paramCount = _paramCount;
		if (paramCount != 2)
		{
			if (paramCount != 3)
			{
				return false;
			}
			_show = in_listConditionParam.get_Item(2).ToInt();
		}
		_alias = in_listConditionParam.get_Item(1);
		return true;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount >= 2 && in_extraParamLong != null && in_extraParamLong.Length != 0)
		{
			bool flag = _alias.IsNullOrEmpty(containUnderLine: true) || in_extraParamString.LineSpliteContain_and(_alias);
			GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>((int)in_extraParamLong[0]);
			if (flag)
			{
				flag &= _show == 0 || data?.show == _show;
			}
			return flag;
		}
		return false;
	}
}
