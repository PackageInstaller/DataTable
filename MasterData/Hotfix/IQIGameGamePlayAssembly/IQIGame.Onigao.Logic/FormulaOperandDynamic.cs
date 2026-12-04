using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class FormulaOperandDynamic : TFormulaOperand<int>
{
	public override EFormulaOperandType opType => EFormulaOperandType.DynamicIndex;

	public override int GetValue(IFormulaObject rSelf, IFormulaObject rTarget)
	{
		return value;
	}
}
