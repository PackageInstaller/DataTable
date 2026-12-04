using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_If : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.If;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		IFormulaOperand formulaOperand3 = calopd.Pop();
		if (formulaOperand3.TryGet<bool>(out var rResult, rSelf, rTarget, rFromFormula))
		{
			calopd.Push(rResult ? formulaOperand2 : formulaOperand);
			formulaOperand3.TryFree();
			if (rResult)
			{
				formulaOperand.TryFree();
			}
			else
			{
				formulaOperand2.TryFree();
			}
			return;
		}
		throw new Exception("If func need one bool And two other operand");
	}
}
