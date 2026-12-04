using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_CustomInt : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bCustomInt;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand rOpd = calopd.Pop();
		if (formulaOperand.TryGet<string>(out var rResult, rSelf, rTarget, rFromFormula) && rOpd.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula))
		{
			IFormulaObject formulaObject = ((rResult2.ToInt() == 1) ? rSelf : rTarget);
			int v = 0;
			if (formulaObject != null)
			{
				v = formulaObject.GetCustomProperty(rResult);
			}
			IFormulaOperand formulaOperand2 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand2.Set(v.ToLFloat());
			calopd.Push(formulaOperand2);
			formulaOperand.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need one number");
	}
}
