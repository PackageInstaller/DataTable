using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_MyBuffOfAliasCount : SkillAuxConditionInstant
{
	private string _alias = "";

	private int _needCount;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 3)
		{
			_alias = in_listConditionParam.get_Item(1);
			_needCount = in_listConditionParam.get_Item(2).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 3 && !in_extraParamString.IsNullOrEmpty())
		{
			DCombatBuff oneBuffOfAlias = in_selfNotNull.GetOneBuffOfAlias(_alias);
			if (oneBuffOfAlias != null && in_extraParamString.LineSpliteContain_and(_alias))
			{
				int count = oneBuffOfAlias.Count;
				int needCount = _needCount;
				return count == needCount;
			}
			return false;
		}
		return false;
	}
}
