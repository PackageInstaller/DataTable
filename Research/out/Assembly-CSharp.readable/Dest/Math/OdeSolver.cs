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

	public OdeSolver(int p1, double p2, OdeFunction p3)
	{
		_dim = p1;
		_step = p2;
		_function = p3;
		_FValue = new double[_dim];
	}

	public abstract void Update(double p1, double[] p2, ref double p3, double[] p4);
}
