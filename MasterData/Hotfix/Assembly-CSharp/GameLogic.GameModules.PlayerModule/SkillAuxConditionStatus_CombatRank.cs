using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_CombatRank : SkillAuxConditionStatus
{
	private string _op = "";

	private int _condValue;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 3)
		{
			_op = in_listConditionParam.get_Item(1);
			_condValue = in_listConditionParam.get_Item(2).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
		if (_paramCount == 3 && dungeonContext != null && !dungeonContext.IsRecordStopped)
		{
			DungeonContext_battleStatisticListener__combatRank combatRankStatistic = dungeonContext.GetCombatRankStatistic();
			if (combatRankStatistic != null)
			{
				int value = combatRankStatistic.GetValue();
				return Misc.IntCompare(_op, value, _condValue);
			}
		}
		return false;
	}
}
