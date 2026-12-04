using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_IsExtraTurn : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bIsExtraTurn;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = FormulaHelper.FetchOperand(EFormulaOperandType.Bool);
		if (rSelf is Unit unit)
		{
			formulaOperand.Set(unit.battle.playCtrl?.queueCtrl.current?.isExtraTurn == true);
		}
		calopd.Push(formulaOperand);
	}
}
