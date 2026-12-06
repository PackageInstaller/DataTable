using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_SameElementInTeam : SkillAuxConditionStatus
{
	private bool _isSame;

	private string _op = "";

	private int _count;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 4)
		{
			_isSame = in_listConditionParam.get_Item(1).ToBool();
			_op = in_listConditionParam.get_Item(2);
			_count = in_listConditionParam.get_Item(3).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_invoker?.BindChar?.Data != null && _paramCount == 4)
		{
			int num = 0;
			DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam == null)
			{
				return false;
			}
			List<Member> members = manualCombatTeam.Members;
			for (int i = 0; i < members.Count; i++)
			{
				Member member = members.get_Item(i);
				if (member != null && member.bindChar != null && member.bindChar.Data != null)
				{
					bool flag = member.bindChar.Data.element_type == in_invoker.BindChar.Data.element_type;
					if (_isSame == flag)
					{
						num++;
					}
				}
			}
			return Misc.IntCompare(_op, num, _count);
		}
		return false;
	}
}
