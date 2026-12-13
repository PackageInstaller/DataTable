using System;
using System.Runtime.InteropServices;

namespace Dest.Math;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct Mathex
{
	public const double Rad2Deg = 57.295780181884766;

	public const double Deg2Rad = 0.017453299835324287;

	public const double ZeroTolerance = 1E-05;

	public const double NegativeZeroTolerance = -1E-05;

	public const double ZeroToleranceSqr = 1.0000000000000002E-10;

	public const double Pi = System.Math.PI;

	public const double HalfPi = System.Math.PI / 2.0;

	public const double TwoPi = System.Math.PI * 2.0;

	public const double Ln9999 = 9.21024036697585;

	private const double Ln99999 = 11.512915465;

	public static double EvalSquared(double _1)
	{
		return _1 * _1;
	}

	public static double EvalInvSquared(double _1)
	{
		return System.Math.Sqrt(_1);
	}

	public static double EvalCubic(double _1)
	{
		return _1 * _1 * _1;
	}

	public static double EvalInvCubic(double _1)
	{
		return System.Math.Pow(_1, 0.3333333432674408);
	}

	public static double EvalQuadratic(double _1, double _1, double _1, double _1)
	{
		return _1 * _1 * _1 + _1 * _1 + _1;
	}

	public static double EvalSigmoid(double _1)
	{
		return _1 * _1 * (3.0 - 2.0 * _1);
	}

	public static double EvalOverlappedStep(double _1, double _1, int _1, int _1)
	{
		double num = (_1 - (1.0 - _1) * (double)_1 / (double)((float)_1 - 1f)) / _1;
		if (num < 0.0)
		{
			num = 0.0;
		}
		else if (num > 1.0)
		{
			num = 1.0;
		}
		return num;
	}

	public static double EvalSmoothOverlappedStep(double _1, double _1, int _1, int _1)
	{
		double num = (_1 - (1.0 - _1) * (double)_1 / (double)((float)_1 - 1f)) / _1;
		if (num < 0.0)
		{
			num = 0.0;
		}
		else if (num > 1.0)
		{
			num = 1.0;
		}
		return num * num * (3.0 - 2.0 * num);
	}

	public static double EvalGaussian(double _1, double _1, double _1, double _1)
	{
		double num = _1 - _1;
		return _1 * System.Math.Exp(num * num / (-2.0 * _1 * _1));
	}

	public static double EvalGaussian2D(double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1)
	{
		double num = _1 - _1;
		double num2 = _1 - _1;
		return _1 * System.Math.Exp(0.0 - (_1 * num * num + 2.0 * _1 * num * num2 + _1 * num2 * num2));
	}

	public static double Lerp(double _1, double _1, double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		return _1 + (_1 - _1) * _1;
	}

	public static double LerpUnclamped(double _1, double _1, double _1)
	{
		return _1 + (_1 - _1) * _1;
	}

	public static double SigmoidInterp(double _1, double _1, double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		if (_1 < 1E-05)
		{
			return _1;
		}
		if (_1 > 0.99999)
		{
			return _1;
		}
		_1 = 23.02583093 * _1 - 11.512915465;
		double num = 1.0 / (1.0 + System.Math.Pow(System.Math.E, 0.0 - _1));
		return _1 + (_1 - _1) * num;
	}

	public static double SinInterp(double _1, double _1, double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		_1 = System.Math.Sin(_1 * (System.Math.PI / 2.0));
		return _1 + (_1 - _1) * _1;
	}

	public static double CosInterp(double _1, double _1, double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		_1 = 1.0 - System.Math.Cos(_1 * (System.Math.PI / 2.0));
		return _1 + (_1 - _1) * _1;
	}

	public static double WobbleInterp(double _1, double _1, double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		_1 = (System.Math.Sin(_1 * System.Math.PI * (0.20000000298023224 + 2.5 * _1 * _1 * _1)) * System.Math.Pow(1.0 - _1, 2.200000047683716) + _1) * (1.0 + 1.2000000476837158 * (1.0 - _1));
		return _1 + (_1 - _1) * _1;
	}

	public static double FuncInterp(double _1, double _1, double _1, Func<double, double> _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		double num = _1(_1);
		return _1 * (1.0 - num) + _1 * num;
	}

	public static double InvSqrt(double _1)
	{
		if (_1 != 0.0)
		{
			return 1.0 / System.Math.Sqrt(_1);
		}
		return 0.0;
	}

	public static bool Near(double _1, double _1, double _1 = 1E-05)
	{
		return System.Math.Abs(_1 - _1) < _1;
	}

	public static bool NearZero(double _1, double _1 = 1E-05)
	{
		return System.Math.Abs(_1) < _1;
	}

	public static Vector2D CartesianToPolar(Vector2D _1)
	{
		double x = _1.x;
		double y = _1.y;
		Vector2D result = new Vector2D
		{
			x = System.Math.Sqrt(x * x + y * y)
		};
		if (x > 0.0)
		{
			if (y >= 0.0)
			{
				result.y = System.Math.Atan(y / x);
			}
			else
			{
				result.y = System.Math.Atan(y / x) + System.Math.PI * 2.0;
			}
		}
		else if (x < 0.0)
		{
			result.y = System.Math.Atan(y / x) + System.Math.PI;
		}
		else if (y > 0.0)
		{
			result.y = System.Math.PI / 2.0;
		}
		else if (y < 0.0)
		{
			result.y = 4.71238898038469;
		}
		else
		{
			result.x = 0.0;
			result.y = 0.0;
		}
		return result;
	}

	public static Vector2D PolarToCartesian(Vector2D _1)
	{
		return new Vector2D
		{
			x = _1.x * System.Math.Cos(_1.y),
			y = _1.x * System.Math.Sin(_1.y)
		};
	}

	public static Vector3D CartesianToSpherical(Vector3D _1)
	{
		double x = _1.x;
		double y = _1.y;
		double z = _1.z;
		double num = System.Math.Sqrt(x * x + y * y + z * z);
		double z2;
		double y2;
		if (num != 0.0)
		{
			z2 = System.Math.Acos(y / num);
			if (x > 0.0)
			{
				y2 = ((!(z >= 0.0)) ? (System.Math.Atan(z / x) + System.Math.PI * 2.0) : System.Math.Atan(z / x));
			}
			else if (x < 0.0)
			{
				y2 = System.Math.Atan(z / x) + System.Math.PI;
			}
			else if (z > 0.0)
			{
				y2 = System.Math.PI / 2.0;
			}
			else
			{
				y2 = ((!(z < 0.0)) ? 0.0 : 4.71238898038469);
			}
		}
		else
		{
			num = 0.0;
			y2 = 0.0;
			z2 = 0.0;
		}
		return new Vector3D
		{
			x = num,
			y = y2,
			z = z2
		};
	}

	public static Vector3D SphericalToCartesian(Vector3D _1)
	{
		double x = _1.x;
		double y = _1.y;
		double z = _1.z;
		double num = System.Math.Sin(z);
		return new Vector3D
		{
			x = x * System.Math.Cos(y) * num,
			y = x * System.Math.Cos(z),
			z = x * System.Math.Sin(y) * num
		};
	}

	public static Vector3D CartesianToCylindrical(Vector3D _1)
	{
		double x = _1.x;
		double z = _1.z;
		double x2 = System.Math.Sqrt(x * x + z * z);
		double y;
		if (x > 0.0)
		{
			y = ((!(z >= 0.0)) ? (System.Math.Atan(z / x) + System.Math.PI * 2.0) : System.Math.Atan(z / x));
		}
		else if (x < 0.0)
		{
			y = System.Math.Atan(z / x) + System.Math.PI;
		}
		else if (z > 0.0)
		{
			y = System.Math.PI / 2.0;
		}
		else
		{
			y = ((!(z < 0.0)) ? 0.0 : 4.71238898038469);
		}
		return new Vector3D
		{
			x = x2,
			y = y,
			z = _1.y
		};
	}

	public static Vector3D CylindricalToCartesian(Vector3D _1)
	{
		return new Vector3D
		{
			x = _1.x * System.Math.Cos(_1.y),
			y = _1.z,
			z = _1.x * System.Math.Sin(_1.y)
		};
	}
}
