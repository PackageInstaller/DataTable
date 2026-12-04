using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_BuffStack : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bBuffStack;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand2.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula))
		{
			int buffID = rResult2.ToInt();
			int num = 0;
			switch (rResult.ToInt())
			{
			case 1:
				num = rSelf.GetBuffStack(buffID, 0);
				break;
			case 2:
				if (rTarget == null)
				{
					throw new Exception("当前公式函数[BuffStack]需要目标，需要检查公式使用情景或公式内容");
				}
				num = rTarget.GetBuffStack(buffID, 0);
				break;
			case 3:
			{
				IEnumerable<IFormulaObject> units = rSelf.GetUnits(rSelf.GetTeamIndex());
				if (units == null)
				{
					break;
				}
				foreach (IFormulaObject item in units)
				{
					num += item.GetBuffStack(buffID, 0);
				}
				break;
			}
			}
			IFormulaOperand formulaOperand3 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand3.Set(num.ToLFloat());
			calopd.Push(formulaOperand3);
			formulaOperand.TryFree();
			formulaOperand2.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need two number");
	}
}
