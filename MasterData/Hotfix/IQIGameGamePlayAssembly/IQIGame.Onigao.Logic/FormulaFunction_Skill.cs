using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_Skill : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bSkill;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula))
		{
			LFloat value = LFloat.zero;
			int num = rResult.ToInt();
			if (rFromFormula.bindingSkill != null)
			{
				IFormulaSkill bindingSkill = rFromFormula.bindingSkill;
				if (num == 1)
				{
					value = bindingSkill.level;
				}
			}
			IFormulaOperand formulaOperand2 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand2.Set(value);
			calopd.Push(formulaOperand2);
			formulaOperand.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need one number");
	}
}
