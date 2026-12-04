using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_CustomProperty : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bCustomProperty;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		IFormulaOperand formulaOperand3 = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand2.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula) && formulaOperand3.TryGet<LFloat>(out var rResult3, rSelf, rTarget, rFromFormula))
		{
			bool flag = rResult.ToInt() == 1;
			int propertyType = rResult2.ToInt();
			IFormulaObject formulaObject = (flag ? rSelf : rTarget);
			IFormulaOperand formulaOperand4 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			if (formulaObject != null)
			{
				switch (rResult3.ToInt())
				{
				case 0:
				{
					int customProperty2 = formulaObject.GetCustomProperty<int>((ECustomProperty)propertyType);
					formulaOperand4.Set(customProperty2.ToLFloat());
					break;
				}
				case 1:
				{
					bool customProperty = formulaObject.GetCustomProperty<bool>((ECustomProperty)propertyType);
					formulaOperand4.Set(customProperty ? LFloat.one : LFloat.zero);
					break;
				}
				}
			}
			calopd.Push(formulaOperand4);
			formulaOperand.TryFree();
			formulaOperand2.TryFree();
			formulaOperand3.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need 3 number");
	}
}
