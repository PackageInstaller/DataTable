namespace IQIGame.Onigao.Logic;

public interface IFormulaOperand
{
	EFormulaOperandType opType { get; }

	bool parseByFormula { get; set; }

	void Reset();
}
