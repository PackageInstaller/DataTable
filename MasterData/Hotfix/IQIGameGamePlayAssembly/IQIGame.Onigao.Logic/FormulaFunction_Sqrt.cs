using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_Sqrt : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.Sqrt;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula))
		{
			IFormulaOperand formulaOperand2 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand2.Set(LMath.Sqrt(rResult));
			calopd.Push(formulaOperand2);
			formulaOperand.TryFree();
			return;
		}
		throw new Exception("Sqrt func need one number");
	}
}
