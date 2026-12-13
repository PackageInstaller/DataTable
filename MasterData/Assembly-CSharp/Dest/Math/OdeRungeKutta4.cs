namespace Dest.Math;

public class OdeRungeKutta4 : OdeSolver
{
	private double _halfStep;

	private double _sixthStep;

	private double[] _temp1;

	private double[] _temp2;

	private double[] _temp3;

	private double[] _temp4;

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
			_sixthStep = _step / 6.0;
		}
	}

	public OdeRungeKutta4(int _1, double _1, OdeFunction _1)
		: base(_1, _1, _1)
	{
		_halfStep = 0.5 * _1;
		_sixthStep = _1 / 6.0;
		_temp1 = new double[_dim];
		_temp2 = new double[_dim];
		_temp3 = new double[_dim];
		_temp4 = new double[_dim];
		_yTemp = new double[_dim];
	}

	public override void Update(double _1, double[] _1, ref double _1, double[] _1)
	{
		_function(_1, _1, _temp1);
		for (int i = 0; i < _dim; i++)
		{
			_yTemp[i] = _1[i] + _halfStep * _temp1[i];
		}
		double num = _1 + _halfStep;
		_function(num, _yTemp, _temp2);
		for (int i = 0; i < _dim; i++)
		{
			_yTemp[i] = _1[i] + _halfStep * _temp2[i];
		}
		_function(num, _yTemp, _temp3);
		for (int i = 0; i < _dim; i++)
		{
			_yTemp[i] = _1[i] + _step * _temp3[i];
		}
		_1 += _step;
		_function(_1, _yTemp, _temp4);
		for (int i = 0; i < _dim; i++)
		{
			_1[i] += _sixthStep * (_temp1[i] + 2.0 * (_temp2[i] + _temp3[i]) + _temp4[i]);
		}
	}
}
