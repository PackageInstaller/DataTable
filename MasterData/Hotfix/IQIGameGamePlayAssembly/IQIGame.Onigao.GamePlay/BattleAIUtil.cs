using System.Collections.Generic;
using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public static class BattleAIUtil
{
	public struct Result
	{
		public int skillId;

		public int targetId;

		public LVector2 castPosition;

		public LVector2 targetPosition;

		public LVector2 moveTarget;
	}

	public static bool CheckAI(IUnit self, LVector2 moveStartPos, IReadOnlyList<int> skills, LFloat maxMove, BattleMapNode[,] map, LVector2 mapStartPos, List<LVector2Int> path, out Result result, TargetSelect.CollisionQuery collision = null)
	{
		bool flag = self.GetCustomProperty<int>(ECustomProperty.Jibe) > 0;
		List<IUnit> list = ListPool<IUnit>.Get();
		List<IUnit> list2 = ListPool<IUnit>.Get();
		List<LVector2Int> list3 = ListPool<LVector2Int>.Get();
		Dictionary<long, LFloat> dictionary = DictionaryPool<long, LFloat>.Get();
		result = new Result
		{
			moveTarget = self.pos,
			targetPosition = self.pos,
			castPosition = self.pos
		};
		LFloat lFloat = LFloat.zero;
		bool flag2 = false;
		try
		{
			foreach (int skill in skills)
			{
				TargetSelect targetSelect = self.GetSkill(skill)?.GetMainTargetSelect();
				if (targetSelect == null)
				{
					continue;
				}
				CfgSkill cfgSkill = TableCenter.skill.Get(skill);
				list.Clear();
				TargetSelectUtil.GetAllTargetsByRelation(self, targetSelect.targetRelation, list);
				bool flag3 = flag && (targetSelect.targetRelation & ETargetRelation.Enemy) > ETargetRelation.None;
				if (flag3)
				{
					List<IUnit> list4 = ListPool<IUnit>.Get();
					list4.AddRange(list);
					list.RemoveAll((IUnit x) => x.GetCustomProperty<int>(ECustomProperty.JibeMaker) <= 0);
					if (list.Count == 0)
					{
						flag3 = false;
						list.AddRange(list4);
					}
					ListPool<IUnit>.Put(list4);
				}
				SortUnit(cfgSkill.AISelectGroup, cfgSkill.AISelectByGroup, self, list, dictionary);
				foreach (IUnit item in list)
				{
					if (item.IsDead())
					{
						continue;
					}
					list3.Clear();
					bool flag4 = false;
					if (targetSelect.selectRange >= LFloat.zero)
					{
						LFloat lFloat2;
						if (flag3)
						{
							lFloat2 = ((targetSelect.centerRange > LFloat.zero) ? targetSelect.centerRange : targetSelect.selectRange);
						}
						else
						{
							lFloat2 = targetSelect.selectRange + item.radius;
						}
						LFloat lFloat3 = maxMove + lFloat2;
						LFloat sqrMagnitude = (item.pos - self.pos).sqrMagnitude;
						if (lFloat3 * lFloat3 < sqrMagnitude && lFloat != LFloat.zero && lFloat <= sqrMagnitude)
						{
							continue;
						}
						if (lFloat2 * lFloat2 < sqrMagnitude)
						{
							BattleMapHelper.FindPath(map, mapStartPos, moveStartPos, item.pos, self.radius, self.guid, list3, maxMove, lFloat2);
							if (list3.Count <= 0)
							{
								list3.Add(BattleMapHelper.WorldToMapPos(moveStartPos, mapStartPos));
							}
							int index = list3.Count - 1;
							result.targetPosition = BattleMapHelper.MapToWorldPos(list3.get_Item(index), mapStartPos);
						}
						else
						{
							result.targetPosition = self.pos;
						}
						if (lFloat == LFloat.zero || lFloat > sqrMagnitude)
						{
							lFloat = sqrMagnitude;
						}
						if (flag3 && (item.pos - result.targetPosition).sqrMagnitude > lFloat2 * lFloat2)
						{
							flag4 = true;
						}
					}
					list2.Clear();
					LVector2 targetPosition = result.targetPosition;
					LVector2 pos = item.pos;
					if (!flag4)
					{
						SelectParam selectParam = ClassPool.Get<SelectParam>();
						try
						{
							selectParam.unit = item;
							selectParam.pos = item.pos;
							selectParam.aspect = item.pos - targetPosition;
							targetSelect.TrySelect(selectParam, targetPosition, list2, selectDead: false, collision);
							pos = selectParam.pos;
						}
						finally
						{
							ClassPool.Put(selectParam);
						}
					}
					if (list2.Count > 0 || result.targetId == 0)
					{
						path.Clear();
						path.AddRange(list3);
						if (list2.Count > 0)
						{
							result.targetId = item.guid;
							result.castPosition = targetPosition;
							result.targetPosition = pos;
							result.skillId = skill;
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					break;
				}
			}
			if (path.Count > 0)
			{
				int index = path.Count - 1;
				result.moveTarget = BattleMapHelper.MapToWorldPos(path.get_Item(index), mapStartPos);
			}
			return flag2;
		}
		finally
		{
			ListPool<IUnit>.Put(list2);
			ListPool<IUnit>.Put(list);
			ListPool<LVector2Int>.Put(list3);
			DictionaryPool<long, LFloat>.Put(dictionary);
		}
	}

	private static void SortUnit(int groupFormula, IReadOnlyList<IReadOnlyList<int>> formulas, IUnit self, List<IUnit> units, Dictionary<long, LFloat> cache)
	{
		if (groupFormula > 0)
		{
			IOrderedEnumerable<IUnit> orderedEnumerable = units.OrderByDescending((IUnit x) => Calculate(x, groupFormula));
			int num = 0;
			for (int num2 = 0; num2 < formulas.Count; num2++)
			{
				if (formulas.get_Item(num2).Count > num)
				{
					num = formulas.get_Item(num2).Count;
				}
			}
			for (int num3 = 0; num3 < num; num3++)
			{
				int index = num3;
				orderedEnumerable = orderedEnumerable.ThenByDescending((IUnit x) =>
				{
					int num4 = Calculate(x, groupFormula).ToInt();
					return (num4 < 0 || formulas.Count <= num4 || formulas.get_Item(num4).Count <= index) ? LFloat.zero : Calculate(x, formulas.get_Item(num4).get_Item(index));
				});
			}
			List<IUnit> list = ListPool<IUnit>.Get();
			try
			{
				list.AddRange(orderedEnumerable);
				units.Clear();
				units.AddRange(list);
			}
			finally
			{
				ListPool<IUnit>.Put(list);
			}
		}
		else
		{
			units.Sort((IUnit x, IUnit y) => (self.pos - x.pos).sqrMagnitude.CompareTo((self.pos - y.pos).sqrMagnitude));
		}
		cache.Clear();
		LFloat Calculate(IUnit target, int formula)
		{
			long key = ((long)target.guid << 32) | (uint)formula;
			if (cache.TryGetValue(key, out var value))
			{
				return value;
			}
			value = Formula.Calculate<LFloat>(formula, self, target);
			cache.set_Item(key, value);
			return value;
		}
	}
}
