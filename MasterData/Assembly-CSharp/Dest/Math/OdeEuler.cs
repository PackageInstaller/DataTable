namespace Dest.Math;

public class OdeEuler : OdeSolver
{
	public OdeEuler(int p1, double p2, OdeFunction p3)
		: base(p1, p2, p3)
	{
	}

	public override void Update(double p1, double[] p2, ref double p3, double[] p4)
	{
		_function(p1, p2, _FValue);
		for (int i = 0; i < _dim; i++)
		{
			p4[i] = p2[i] + _step * _FValue[i];
		}
		p3 = p1 + _step;
	}
}
