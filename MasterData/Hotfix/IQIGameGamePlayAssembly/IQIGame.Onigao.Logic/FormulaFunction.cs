using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public abstract class FormulaFunction
{
	public abstract EFormulaFunctionType funcType { get; }

	public abstract void Calculate(Stack<IFormulaOperand> calopd, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFromFormula);
}
