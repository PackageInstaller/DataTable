using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_IsLastHitTarget : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bIsLastHitTarget;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = FormulaHelper.FetchOperand(EFormulaOperandType.Bool);
		int customProperty = rSelf.GetCustomProperty<int>(ECustomProperty.LastHitTarget);
		formulaOperand.Set(customProperty == rTarget.guid);
		calopd.Push(formulaOperand);
	}
}
