namespace Dest.Math;

public class OdeMidpoint : OdeSolver
{
	private double _halfStep;

	private double[] _yTemp;

	public override double Step
	{
		get
		{
			return base.Step;
		}
		set
		{
			_step = value;
			_halfStep = _step * 0.5;
		}
	}

	public OdeMidpoint(int _1, double _1, OdeFunction _1)
		: base(_1, _1, _1)
	{
		_halfStep = _step * 0.5;
		_yTemp = new double[_dim];
	}

	public override void Update(double _1, double[] _1, ref double _1, double[] _1)
	{
		_function(_1, _1, _FValue);
		for (int i = 0; i < _dim; i++)
		{
			_yTemp[i] = _1[i] + _halfStep * _FValue[i];
		}
		double num = _1 + _halfStep;
		_function(num, _yTemp, _FValue);
		for (int i = 0; i < _dim; i++)
		{
			_1[i] += _step * _FValue[i];
		}
		_1 += _step;
	}
}
