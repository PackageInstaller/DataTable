using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_BuffTagStack : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bBuffTagStack;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand2.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula))
		{
			int tag = rResult2.ToInt();
			int buffStack = ((rResult.ToInt() == 1) ? rSelf : rTarget).GetBuffStack(0, tag);
			IFormulaOperand formulaOperand3 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand3.Set(buffStack.ToLFloat());
			calopd.Push(formulaOperand3);
			formulaOperand.TryFree();
			formulaOperand2.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need two number");
	}
}
