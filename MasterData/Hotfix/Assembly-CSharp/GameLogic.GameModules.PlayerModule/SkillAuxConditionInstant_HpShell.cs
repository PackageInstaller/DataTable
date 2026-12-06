using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_HpShell : SkillAuxConditionInstant
{
	private string _op = "";

	private float _ratio;

	private string _buffAlias;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 4)
		{
			_buffAlias = in_listConditionParam.get_Item(1);
			_op = in_listConditionParam.get_Item(2);
			_ratio = in_listConditionParam.get_Item(3).ToInt().ToFloat10000();
			return true;
		}
		if (_paramCount == 2)
		{
			_buffAlias = in_listConditionParam.get_Item(1);
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_extraParamLong == null || in_extraParamString.IsNullOrEmpty())
		{
			return false;
		}
		if (!in_extraParamString.LineSpliteContain_and(_buffAlias))
		{
			return false;
		}
		long num = in_extraParamLong[0];
		long num2 = in_extraParamLong[1];
		long num3 = in_extraParamLong[2];
		long num4 = num2 - num;
		if (_paramCount == 4)
		{
			long in_v = (long)(_ratio * (float)num3);
			if (!Misc.LongCompare(_op, num, in_v))
			{
				return Misc.LongCompare(_op, num2, in_v);
			}
			return false;
		}
		if (_paramCount == 2)
		{
			in_selfNotNull.SetAuxParam(2, num4.ToString());
			return true;
		}
		return false;
	}
}
