namespace Dest.Math;

public class OdeEuler : OdeSolver
{
	public OdeEuler(int _1, double _1, OdeFunction _1)
		: base(_1, _1, _1)
	{
	}

	public override void Update(double _1, double[] _1, ref double _1, double[] _1)
	{
		_function(_1, _1, _FValue);
		for (int i = 0; i < _dim; i++)
		{
			_1[i] += _step * _FValue[i];
		}
		_1 += _step;
	}
}
