using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_Switch5 : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.Switch5;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand item = calopd.Pop();
		IFormulaOperand item2 = calopd.Pop();
		IFormulaOperand item3 = calopd.Pop();
		IFormulaOperand item4 = calopd.Pop();
		IFormulaOperand item5 = calopd.Pop();
		IFormulaOperand formulaOperand = calopd.Pop();
		List<IFormulaOperand> list = ListPool<IFormulaOperand>.Get();
		list.Add(item5);
		list.Add(item4);
		list.Add(item3);
		list.Add(item2);
		list.Add(item);
		int num = -1;
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula))
		{
			num = rResult.ToInt();
			if (num >= 0 && num < list.Count)
			{
				calopd.Push(list.get_Item(num));
			}
			formulaOperand.TryFree();
			for (int i = 0; i < list.Count; i++)
			{
				if (i != num)
				{
					list.get_Item(i).TryFree();
				}
			}
			ListPool<IFormulaOperand>.Put(list);
			return;
		}
		throw new Exception("Switch5 func need one bool And 5 other operand");
	}
}
