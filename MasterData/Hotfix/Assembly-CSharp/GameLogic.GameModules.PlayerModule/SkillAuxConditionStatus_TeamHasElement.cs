using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_TeamHasElement : SkillAuxConditionStatus
{
	private List<int> _listParam = new List<int>();

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 2)
		{
			_listParam = in_listConditionParam.get_Item(1).ParseIntFromStr_cache('_');
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 2 && Singleton<PlayerManager>.Get().Master != null)
		{
			DCombatTeam combatTeamByID = Singleton<DCombatManager>.Get().GetCombatTeamByID(Singleton<PlayerManager>.Get().Master.UserID);
			if (combatTeamByID != null)
			{
				for (int i = 0; i < _listParam.Count; i++)
				{
					int num = _listParam.get_Item(i);
					bool flag = false;
					List<Member> members = combatTeamByID.Members;
					for (int j = 0; j < members.Count; j++)
					{
						Member member = members.get_Item(j);
						if (member != null && member.bindChar != null && member.bindChar.Data != null && member.bindChar.Data.element_type.Contains(num.ToString()))
						{
							flag = true;
						}
					}
					if (!flag)
					{
						return false;
					}
				}
				return true;
			}
		}
		return false;
	}
}
