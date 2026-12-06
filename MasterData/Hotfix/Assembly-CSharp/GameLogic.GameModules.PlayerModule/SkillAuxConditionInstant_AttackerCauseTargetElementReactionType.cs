using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_AttackerCauseTargetElementReactionType : SkillAuxConditionInstant
{
	private string _alias = "";

	private bool _isSame;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 3)
		{
			_alias = in_listConditionParam.get_Item(2);
			_isSame = in_listConditionParam.get_Item(1).ToBool();
			return true;
		}
		if (_paramCount >= 2)
		{
			_isSame = in_listConditionParam.get_Item(1).ToBool();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_extraParamLong != null && in_extraParamLong.Length == 2)
		{
			GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>((int)in_extraParamLong[0]);
			GameData_Buff data2 = Singleton<DataHub>.Get().GetData<GameData_Buff>((int)in_extraParamLong[1]);
			if (data == null || data2 == null)
			{
				return false;
			}
			bool flag = data.buffAlias == data2.buffAlias;
			bool flag2 = true;
			if (_paramCount == 3)
			{
				string alias = _alias;
				if (in_extraParamString.IsNullOrEmpty())
				{
					return false;
				}
				GameData_Buff data3 = Singleton<DataHub>.Get().GetData<GameData_Buff>(in_extraParamString.ToInt());
				if (data3 == null)
				{
					return false;
				}
				flag2 = data3.buffAlias.LineSpliteContain_and(alias);
			}
			if (flag2 && _paramCount >= 2 && _isSame == flag)
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
