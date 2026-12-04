using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_Ceil : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.Ceil;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula))
		{
			IFormulaOperand formulaOperand2 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand2.Set(rResult.Ceil().ToLFloat());
			calopd.Push(formulaOperand2);
			formulaOperand.TryFree();
			return;
		}
		throw new Exception("ceil func need one number");
	}
}
