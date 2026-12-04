using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_Clamp : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.Clamp;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		IFormulaOperand formulaOperand3 = calopd.Pop();
		if (formulaOperand3.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand2.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula) && formulaOperand.TryGet<LFloat>(out var rResult3, rSelf, rTarget, rFromFormula))
		{
			LFloat min = LMath.Min(rResult3, rResult2);
			LFloat max = LMath.Max(rResult3, rResult2);
			IFormulaOperand formulaOperand4 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			LFloat value = LMath.Clamp(rResult, min, max);
			formulaOperand4.Set(value);
			calopd.Push(formulaOperand4);
			formulaOperand.TryFree();
			formulaOperand2.TryFree();
			formulaOperand3.TryFree();
			return;
		}
		throw new Exception("Clamp need 3 other nums");
	}
}
