using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_ReplaceUnitByCid : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bReplaceUnitByCid;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		IFormulaOperand formulaOperand3 = calopd.Pop();
		if (formulaOperand3.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand2.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula) && formulaOperand.TryGet<LFloat>(out var rResult3, rSelf, rTarget, rFromFormula))
		{
			IFormulaObject rSelf2 = rSelf;
			IFormulaObject rTarget2 = rTarget;
			if (rResult > 0)
			{
				rSelf2 = rSelf?.GetUnitByCid(rResult.ToInt());
			}
			if (rResult2 > 0)
			{
				rTarget2 = rTarget?.GetUnitByCid(rResult2.ToInt());
			}
			LFloat value = Formula.CalculateWithInherit<LFloat>(rResult3.ToInt(), rFromFormula, rSelf2, rTarget2);
			IFormulaOperand formulaOperand4 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand4.Set(value);
			calopd.Push(formulaOperand4);
			formulaOperand3.TryFree();
			formulaOperand2.TryFree();
			formulaOperand.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need 3 number");
	}
}
