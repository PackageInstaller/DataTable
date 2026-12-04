using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_FNum : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.FNum;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula))
		{
			LFloat value = Formula.CalculateWithInherit<LFloat>(rResult.ToInt(), rFromFormula, rSelf, rTarget);
			IFormulaOperand formulaOperand2 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand2.Set(value);
			calopd.Push(formulaOperand2);
			formulaOperand.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need one number");
	}
}
