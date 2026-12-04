using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class FormulaOperandNum : TFormulaOperand<LFloat>
{
	public override EFormulaOperandType opType => EFormulaOperandType.Num;

	public override LFloat GetValue(IFormulaObject rSelf, IFormulaObject rTarget)
	{
		return value;
	}
}
