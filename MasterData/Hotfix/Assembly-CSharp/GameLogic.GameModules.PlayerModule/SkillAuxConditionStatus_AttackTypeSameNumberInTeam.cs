using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_AttackTypeSameNumberInTeam : SkillAuxConditionStatus
{
	private string _op = "";

	private int _number;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 3)
		{
			_op = in_listConditionParam.get_Item(1);
			_number = in_listConditionParam.get_Item(2).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 3)
		{
			int num = 0;
			string text = "";
			DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam != null)
			{
				List<Member> members = manualCombatTeam.Members;
				for (int i = 0; i < members.Count; i++)
				{
					Member member = members.get_Item(i);
					if (member != null && member.bindChar != null && member.bindChar.Data != null)
					{
						if (text.Contains(member.bindChar.Data.attackType.ToString()))
						{
							num++;
						}
						else
						{
							text += member.bindChar.Data.attackType;
						}
					}
				}
			}
			return Misc.IntCompare(_op, num, _number);
		}
		return false;
	}
}
