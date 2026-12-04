using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_AvgAttribute : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bAvgAttribute;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand2.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula))
		{
			int type = rResult.ToInt();
			int nTeamIndex = rResult2.ToInt();
			LFloat zero = LFloat.zero;
			IEnumerable<IFormulaObject> units = rSelf.GetUnits(nTeamIndex);
			if (units != null)
			{
				int num = 0;
				foreach (IFormulaObject item in units)
				{
					AttributeProperty attr = item.GetAttr();
					if (attr != null)
					{
						LFloat lFloat = attr.Get((EAttributeType)type);
						zero += lFloat;
						num++;
					}
				}
				if (num > 0)
				{
					zero /= num;
				}
			}
			IFormulaOperand formulaOperand3 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand3.Set(zero);
			calopd.Push(formulaOperand3);
			formulaOperand.TryFree();
			formulaOperand2.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need two number");
	}
}
