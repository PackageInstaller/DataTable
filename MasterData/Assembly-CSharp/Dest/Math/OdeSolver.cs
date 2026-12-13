namespace Dest.Math;

public abstract class OdeSolver
{
	protected int _dim;

	protected double _step;

	protected OdeFunction _function;

	protected double[] _FValue;

	public virtual double Step
	{
		get
		{
			return _step;
		}
		set
		{
			_step = value;
		}
	}

	public OdeSolver(int _1, double _1, OdeFunction _1)
	{
		_dim = _1;
		_step = _1;
		_function = _1;
		_FValue = new double[_dim];
	}

	public abstract void Update(double _1, double[] _1, ref double _1, double[] _1);
}
