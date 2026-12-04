using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_WeaknessPoint : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bWeaknessPoint;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand2.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula))
		{
			EWeaknessType weaknessType = (EWeaknessType)rResult2.ToInt();
			int v = 0;
			switch (rResult.ToInt())
			{
			case 1:
				v = rSelf.GetWeaknessPoint(weaknessType);
				break;
			case 2:
				v = rTarget.GetWeaknessPoint(weaknessType);
				break;
			}
			IFormulaOperand formulaOperand3 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand3.Set(v.ToLFloat());
			calopd.Push(formulaOperand3);
			formulaOperand.TryFree();
			formulaOperand2.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need two number");
	}
}
