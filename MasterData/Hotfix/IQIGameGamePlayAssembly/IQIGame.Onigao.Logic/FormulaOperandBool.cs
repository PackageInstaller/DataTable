using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class FormulaOperandBool : TFormulaOperand<bool>
{
	public override EFormulaOperandType opType => EFormulaOperandType.Bool;

	public override bool GetValue(IFormulaObject rSelf, IFormulaObject rTarget)
	{
		return value;
	}
}
