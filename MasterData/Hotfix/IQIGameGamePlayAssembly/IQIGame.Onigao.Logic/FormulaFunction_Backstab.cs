using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_Backstab : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bBackstab;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		if (rSelf != null && rTarget != null)
		{
			EBackstabType v = rTarget.CheckBackstab(rSelf.GetPos() - rTarget.GetPos());
			IFormulaOperand formulaOperand = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand.Set(((int)v).ToLFloat());
			calopd.Push(formulaOperand);
			return;
		}
		throw new Exception($"{funcType} func need two formula objects");
	}
}
