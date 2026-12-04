using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_SkillVar : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bSkillVar;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		if (formulaOperand2.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula))
		{
			LFloat value = LFloat.zero;
			int num = rResult.ToInt();
			int num2 = rResult2.ToInt() - 1;
			int num3 = 0;
			if (num > 0)
			{
				num3 = rSelf?.GetSkillLevel(num) ?? 0;
			}
			else if (rFromFormula.bindingSkill != null)
			{
				num = rFromFormula.bindingSkill.skillId;
				num3 = rFromFormula.bindingSkill.level;
			}
			if (num > 0 && num3 > 0)
			{
				CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(num, num3);
				if (cfg != null && num2 >= 0 && num2 < cfg.SkillVar.Count)
				{
					value = Formula.Calculate<LFloat, LFloat>(120, rSelf, rTarget, cfg.SkillVar.get_Item(num2).ToLFloat());
				}
			}
			IFormulaOperand formulaOperand3 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand3.Set(value);
			calopd.Push(formulaOperand3);
			formulaOperand2.TryFree();
			formulaOperand.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need 2 number");
	}
}
