using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_InvokerBuffLayers : SkillAuxConditionStatus
{
	private string _alias = "";

	private string _op = "";

	private int _value;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount >= 2)
		{
			_alias = in_listConditionParam.get_Item(1);
			if (_paramCount == 2)
			{
				return true;
			}
			if (_paramCount == 4)
			{
				_op = in_listConditionParam.get_Item(2);
				_value = in_listConditionParam.get_Item(3).ToInt();
				return true;
			}
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_invoker != null && _paramCount >= 2)
		{
			DCombatBuff oneBuffOfAlias = in_invoker.GetOneBuffOfAlias(_alias);
			int num = 0;
			int num2 = 0;
			if (oneBuffOfAlias != null)
			{
				num = oneBuffOfAlias.Count;
				num2 = oneBuffOfAlias.MaxCount;
			}
			if (_paramCount == 2)
			{
				return num == num2;
			}
			if (_paramCount == 4)
			{
				return Misc.IntCompare(_op, num, _value);
			}
		}
		return false;
	}
}
