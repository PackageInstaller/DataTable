using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_Distance : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bDistance;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		if (rSelf != null && rTarget != null)
		{
			LFloat magnitude = (rSelf.GetPos() - rTarget.GetPos()).magnitude;
			IFormulaOperand formulaOperand = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand.Set(magnitude);
			calopd.Push(formulaOperand);
			return;
		}
		throw new Exception($"{funcType} func need two battleUnit");
	}
}
