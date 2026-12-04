using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_Shield : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bShield;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula))
		{
			int shield = ((rResult.ToInt() == 1) ? rSelf : rTarget).GetShield();
			IFormulaOperand formulaOperand2 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand2.Set(shield.ToLFloat());
			calopd.Push(formulaOperand2);
			formulaOperand.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need one number");
	}
}
