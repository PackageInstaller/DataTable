using System;

namespace Dest.Math;

public class Polynomial
{
	private int _degree;

	private double[] _coeffs;

	public int Degree
	{
		get
		{
			return _degree;
		}
		set
		{
			_degree = value;
			_coeffs = new double[_degree + 1];
		}
	}

	public double this[int _1]
	{
		get
		{
			return _coeffs[_1];
		}
		set
		{
			_coeffs[_1] = value;
		}
	}

	public Polynomial(int _1)
	{
		Degree = _1;
	}

	public Polynomial DeepCopy()
	{
		Polynomial polynomial = new Polynomial(_degree);
		for (int i = 0; i <= _degree; i++)
		{
			polynomial._coeffs[i] = _coeffs[i];
		}
		return polynomial;
	}

	public Polynomial CalcDerivative()
	{
		if (_degree > 0)
		{
			Polynomial polynomial = new Polynomial(_degree - 1);
			int num = 0;
			int num2 = 1;
			while (num < _degree)
			{
				polynomial._coeffs[num] = (double)num2 * _coeffs[num2];
				num++;
				num2++;
			}
			return polynomial;
		}
		Polynomial polynomial2 = new Polynomial(0);
		polynomial2._coeffs[0] = 0.0;
		return polynomial2;
	}

	public Polynomial CalcInversion()
	{
		Polynomial polynomial = new Polynomial(_degree);
		for (int i = 0; i <= _degree; i++)
		{
			polynomial._coeffs[i] = _coeffs[_degree - i];
		}
		return polynomial;
	}

	public void Compress(double _1 = 1E-05)
	{
		int num = _degree;
		int num2 = num;
		while (num2 >= 0 && System.Math.Abs(_coeffs[num2]) <= _1)
		{
			num--;
			num2--;
		}
		if (num >= 0)
		{
			_degree = num;
			double num3 = 1.0 / _coeffs[_degree];
			_coeffs[_degree] = 1.0;
			for (int i = 0; i < _degree; i++)
			{
				_coeffs[i] *= num3;
			}
		}
	}

	public double Eval(double _1)
	{
		double num = _coeffs[_degree];
		for (int num2 = _degree - 1; num2 >= 0; num2--)
		{
			num *= _1;
			num += _coeffs[num2];
		}
		return num;
	}
}
