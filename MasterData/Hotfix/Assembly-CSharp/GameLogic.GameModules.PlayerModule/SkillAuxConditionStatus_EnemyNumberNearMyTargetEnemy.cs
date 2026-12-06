using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_EnemyNumberNearMyTargetEnemy : SkillAuxConditionStatus
{
	private int _distance;

	private string _op = "";

	private int _condValue;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 4)
		{
			_distance = in_listConditionParam.get_Item(1).ToInt();
			_op = in_listConditionParam.get_Item(2);
			_condValue = in_listConditionParam.get_Item(3).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 4 && in_selfNotNull.BindChar != null && in_selfNotNull.SkillTarget != null && in_selfNotNull.SkillTarget.BindChar != null)
		{
			int num = 0;
			List<DCombater> hostile = new List<DCombater>();
			hostile.Clear();
			Singleton<DCombatManager>.Get().GetValidHostileCombaters(in_selfNotNull.BindChar, withNeutral: false, ref hostile);
			for (int i = 0; i < hostile.Count; i++)
			{
				if (hostile.get_Item(i) != null && hostile.get_Item(i) != in_selfNotNull.SkillTarget && hostile.get_Item(i).BindChar != null && in_selfNotNull.SkillTarget.GetDistanceToCombater(hostile.get_Item(i), out var _) <= (float)_distance)
				{
					num++;
				}
			}
			return Misc.IntCompare(_op, num, _condValue);
		}
		return false;
	}
}
