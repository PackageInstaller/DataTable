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

	public OdeMidpoint(int p1, double p2, OdeFunction p3)
		: base(p1, p2, p3)
	{
		_halfStep = _step * 0.5;
		_yTemp = new double[_dim];
	}

	public override void Update(double p1, double[] p2, ref double p3, double[] p4)
	{
		_function(p1, p2, _FValue);
		for (int i = 0; i < _dim; i++)
		{
			_yTemp[i] = p2[i] + _halfStep * _FValue[i];
		}
		double p5 = p1 + _halfStep;
		_function(p5, _yTemp, _FValue);
		for (int i = 0; i < _dim; i++)
		{
			p4[i] = p2[i] + _step * _FValue[i];
		}
		p3 = p1 + _step;
	}
}
