namespace IQIGame.Onigao.Logic;

public class FormulaOperator
{
	public enum OperatorType
	{
		LB = 10,
		RB = 11,
		FUNC = 15,
		NOT = 20,
		NS = 22,
		POW = 23,
		MUL = 30,
		DIV = 31,
		MOD = 32,
		ADD = 40,
		SUB = 41,
		LT = 50,
		LE = 51,
		GT = 52,
		GE = 53,
		ET = 60,
		UT = 61,
		AND = 70,
		OR = 71,
		CA = 80,
		CO = 100,
		QU = 101
	}

	public OperatorType Type { get; private set; }

	public int FuncType { get; private set; }

	private EFormulaFunctionType _EFuncType => (EFormulaFunctionType)FuncType;

	public FormulaOperator Initialize(OperatorType type)
	{
		Type = type;
		FuncType = 0;
		return this;
	}

	public FormulaOperator Initialize(OperatorType type, int funcType)
	{
		Type = type;
		FuncType = funcType;
		return this;
	}

	public void Reset()
	{
		FuncType = 0;
	}

	public override string ToString()
	{
		if (Type == OperatorType.FUNC)
		{
			return $"Func:{FuncType.ToString()}";
		}
		return Type.ToString();
	}

	public void TryFree()
	{
	}

	public static int ComparePriority(OperatorType optA, OperatorType optB)
	{
		if (optA == optB)
		{
			return 0;
		}
		if (optA >= OperatorType.MUL && optA <= OperatorType.MOD && optB >= OperatorType.MUL && optB <= OperatorType.MOD)
		{
			return 0;
		}
		if (optA >= OperatorType.ADD && optA <= OperatorType.SUB && optB >= OperatorType.ADD && optB <= OperatorType.SUB)
		{
			return 0;
		}
		if (optA >= OperatorType.LT && optA <= OperatorType.GE && optB >= OperatorType.LT && optB <= OperatorType.GE)
		{
			return 0;
		}
		if (optA >= OperatorType.ET && optA <= OperatorType.UT && optB >= OperatorType.ET && optB <= OperatorType.UT)
		{
			return 0;
		}
		if (optA < optB)
		{
			return 1;
		}
		return -1;
	}
}
