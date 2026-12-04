using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public abstract class TFormulaOperand<T> : IFormulaOperand
{
	protected T value;

	public abstract EFormulaOperandType opType { get; }

	public bool parseByFormula { get; set; }

	public bool active { get; set; }

	public virtual void Reset()
	{
		value = default;
	}

	public abstract T GetValue(IFormulaObject rSelf, IFormulaObject rTarget);

	public virtual void SetValue(T value)
	{
		this.value = value;
	}

	public void SetParam(object param1 = null, object param2 = null, object param3 = null)
	{
		Set(param1);
		Set(param2);
		Set(param3);
	}

	protected virtual void Set(object param)
	{
	}

	public override string ToString()
	{
		return value.ToString();
	}
}
