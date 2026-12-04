using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_Team : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bTeam;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula)
	{
		IFormulaOperand formulaOperand = calopd.Pop();
		IFormulaOperand formulaOperand2 = calopd.Pop();
		if (formulaOperand.TryGet<LFloat>(out var rResult, rSelf, rTarget, rFromFormula) && formulaOperand2.TryGet<LFloat>(out var rResult2, rSelf, rTarget, rFromFormula))
		{
			int targetTeamIndex = BattleTeam.GetTargetTeamIndex((rResult2.ToInt() == 1) ? rSelf.GetTeamIndex() : rTarget.GetTeamIndex(), (ETargetRelation)(1 << rResult.ToInt()));
			IFormulaOperand formulaOperand3 = FormulaHelper.FetchOperand(EFormulaOperandType.Num);
			formulaOperand3.Set(targetTeamIndex.ToLFloat());
			calopd.Push(formulaOperand3);
			formulaOperand.TryFree();
			formulaOperand2.TryFree();
			return;
		}
		throw new Exception($"{funcType} func need two number");
	}
}
