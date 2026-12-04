using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_GetSkill : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bGetSkill;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		IFormulaOperand formulaOperand3 = calopd.Pop();
		IFormulaOperand formulaOperand4 = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand2.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula) && formulaOperand3.TryGet<LFloat>(out var rResult3, rSelf, rTarget, rFromFormula) && formulaOperand4.TryGet<LFloat>(out var rResult4, rSelf, rTarget, rFromFormula))
		{
			int v = 0;
			int num = rResult4.ToInt();
			int num2 = rResult3.ToInt();
			int skillId = rResult2.ToInt();
			int num3 = rResult.ToInt();
			IFormulaObject formulaObject = ((num == 1) ? rSelf : rTarget);
			if (formulaObject != null && num3 == 1)
			{
				v = formulaObject.GetSkillLevel(skillId, (ESkillType)(1 << num2));
			}
			IFormulaOperand formulaOperand5 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand5.Set(v.ToLFloat());
			calopd.Push(formulaOperand5);
			formulaOperand.TryFree();
			formulaOperand2.TryFree();
			formulaOperand3.TryFree();
			formulaOperand4.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need 4 number");
	}
}
