using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_MaxAttribute : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bMaxAttribute;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand2.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula))
		{
			LFloat lFloat = LFloat.zero;
			int type = rResult.ToInt();
			int nTeamIndex = rResult2.ToInt();
			IEnumerable<IFormulaObject> units = rSelf.GetUnits(nTeamIndex);
			if (units != null)
			{
				foreach (IFormulaObject item in units)
				{
					AttributeProperty attr = item.GetAttr();
					if (attr != null)
					{
						LFloat lFloat2 = attr.Get((EAttributeType)type);
						if (lFloat2 > lFloat)
						{
							lFloat = lFloat2;
						}
					}
				}
			}
			IFormulaOperand formulaOperand3 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand3.Set(lFloat);
			calopd.Push(formulaOperand3);
			formulaOperand.TryFree();
			formulaOperand2.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need two number");
	}
}
