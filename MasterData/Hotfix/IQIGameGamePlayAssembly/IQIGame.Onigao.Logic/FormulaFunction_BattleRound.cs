using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_BattleRound : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bRound;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		int v = rSelf?.GetBattleRound() ?? 0;
		IFormulaOperand formulaOperand = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
		formulaOperand.Set(v.ToLFloat());
		calopd.Push(formulaOperand);
	}
}
