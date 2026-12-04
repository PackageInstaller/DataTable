using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class FormulaFunction_Combo : FormulaFunction
{
	public override EFormulaFunctionType funcType => EFormulaFunctionType.bCombo;

	public override void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject self, IFormulaObject target, Formula fromFormula)
	{
		if (self != null)
		{
			IFormulaOperand formulaOperand = FormulaHelper.FetchOperand(EFormulaOperandType.Bool);
			int teamIndex = self.GetTeamIndex();
			if (teamIndex == 1 || self.GetUnitType() != EUnitType.Hero)
			{
				formulaOperand.Set(value: false);
			}
			else
			{
				IEnumerable<IFormulaObject> units = self.GetUnits(teamIndex);
				if (BattleUtil.GetComboTarget(self, units) != null)
				{
					formulaOperand.Set(value: true);
				}
			}
			calopd.Push(formulaOperand);
			return;
		}
		throw new Exception($"{funcType} func need self");
	}
}
