using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class FormulaOperandDynamicKey : TFormulaOperand<string>
{
	public override EFormulaOperandType opType => EFormulaOperandType.DynamicKey;

	public override string GetValue(IFormulaObject rSelf, IFormulaObject rTarget)
	{
		return value;
	}
}
