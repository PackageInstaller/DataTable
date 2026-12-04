using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class FormulaOperandStr : TFormulaOperand<string>
{
	public override EFormulaOperandType opType => EFormulaOperandType.String;

	public override void Reset()
	{
		value = string.Empty;
	}

	public override string GetValue(IFormulaObject rSelf, IFormulaObject rTarget)
	{
		return value;
	}
}
