using System.Collections.Generic;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public static class BattleUtil
{
	public static Vector2POD ToPOD(this LVector2 pos)
	{
		return new Vector2POD
		{
			x = pos.x.ToFloat(),
			y = pos.y.ToFloat()
		};
	}

	public static LVector2 ToLV2(this Vector2POD pod)
	{
		if (pod == null)
		{
			return LVector2.zero;
		}
		return new LVector2(pod.x.ToLFloat(), pod.y.ToLFloat());
	}

	public static int GetValueToInt(this FormulaConfig formula, IFormulaObject self, IFormulaObject target, LFloat defaultResult)
	{
		return formula.GetValue(self, target, defaultResult, null).ToInt();
	}

	public static LFloat GetValue(this FormulaConfig formula, IFormulaObject self, IFormulaObject target, LFloat defaultResult, IFormulaSkill rSkill)
	{
		if (formula == null)
		{
			return defaultResult;
		}
		if (!formula.isFormula)
		{
			return formula.value.ToLFloat();
		}
		return Formula.Calculate<LFloat>(formula.value, self, target, rSkill);
	}

	public static LFloat GetValue<T>(this FormulaConfig formula, IFormulaObject self, IFormulaObject target, LFloat defaultResult, T param1, IFormulaSkill rSkill)
	{
		if (formula == null)
		{
			return defaultResult;
		}
		if (!formula.isFormula)
		{
			return formula.value.ToLFloat();
		}
		return Formula.Calculate<LFloat, T>(formula.value, self, target, param1, rSkill);
	}

	public static void InitializeBackstabRange(LFloat[] range, IReadOnlyList<int> flankAngle, IReadOnlyList<int> backAngle)
	{
		int v = 45;
		int v2 = 45;
		int v3 = 120;
		int v4 = 120;
		if (flankAngle != null && flankAngle.Count > 1)
		{
			v = flankAngle.get_Item(0);
			v2 = flankAngle.get_Item(1);
		}
		if (backAngle != null && backAngle.Count > 1)
		{
			v3 = backAngle.get_Item(0);
			v4 = backAngle.get_Item(1);
		}
		range[0] = v.ToLFloat() * LMath.Deg2Rad;
		range[1] = v2.ToLFloat() * LMath.Deg2Rad;
		range[2] = v3.ToLFloat() * LMath.Deg2Rad;
		range[3] = v4.ToLFloat() * LMath.Deg2Rad;
	}

	public static EBackstabType CheckBackstab(LVector2 forward, LVector2 aspect, IReadOnlyList<LFloat> range)
	{
		if (forward == LVector2.zero)
		{
			forward = LVector2.right;
		}
		LFloat lFloat = LVector2.Dot(forward, aspect.normalized);
		bool flag = LVector2.Cross(forward, aspect) >= 0;
		LFloat lFloat2 = (flag ? range.get_Item(0) : range.get_Item(1));
		if (lFloat2 > 0 && LMath.Cos(lFloat2) < lFloat)
		{
			return EBackstabType.Front;
		}
		lFloat2 = (flag ? range.get_Item(2) : range.get_Item(3));
		if (lFloat2 > 0 && LMath.Cos(lFloat2) < lFloat)
		{
			return EBackstabType.Flank;
		}
		return EBackstabType.Back;
	}

	public static ETargetRelation CheckRelation(IUnit rSelf, IUnit rTarget)
	{
		ETargetRelation eTargetRelation = ETargetRelation.None;
		if (rSelf.teamIndex != rTarget.teamIndex)
		{
			eTargetRelation |= ETargetRelation.Enemy;
		}
		if (rSelf == rTarget)
		{
			eTargetRelation |= ETargetRelation.Self;
		}
		if (rSelf.summoner == rTarget)
		{
			eTargetRelation |= ETargetRelation.Summoner;
		}
		if (rSelf.teamIndex == rTarget.teamIndex && rSelf != rTarget)
		{
			eTargetRelation |= ETargetRelation.Friend;
		}
		return eTargetRelation;
	}

	public static ETargetRelation CheckTeamRelation(int nSelfTeam, int nTargetTeam)
	{
		if (nSelfTeam != nTargetTeam)
		{
			return ETargetRelation.Enemy;
		}
		return ETargetRelation.Friend;
	}

	public static T GetComboTarget<T>(T self, IEnumerable<T> list) where T : IFormulaObject
	{
		foreach (T item in list)
		{
			if (CheckCombo(self, item))
			{
				return item;
			}
		}
		return default;
	}

	public static bool CheckCombo<T>(T self, T target) where T : IFormulaObject
	{
		LFloat lFloat = new LFloat(isUseRawVal: true, TableCenter.global.MaxComboRange * 100);
		LFloat lFloat2 = lFloat * lFloat;
		object obj = target;
		if (!self.Equals(obj) && !self.IsDead() && !target.IsDead() && self.GetCustomProperty<int>(ECustomProperty.ForbidSkill) <= 0 && target.GetCustomProperty<int>(ECustomProperty.ForbidSkill) <= 0 && self.GetUnitType() == EUnitType.Hero && target.GetUnitType() == EUnitType.Hero)
		{
			return (self.GetPos() - target.GetPos()).sqrMagnitude <= lFloat2;
		}
		return false;
	}

	public static T Get<T>(this T[] arr, int nIndex)
	{
		if (arr == null || arr.Length <= nIndex)
		{
			T val = default;
			if (val == null)
			{
				return default;
			}
			return val;
		}
		return arr[nIndex];
	}
}
