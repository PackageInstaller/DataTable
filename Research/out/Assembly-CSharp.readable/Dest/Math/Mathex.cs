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

	public static double EvalSquared(double p1)
	{
		return p1 * p1;
	}

	public static double EvalInvSquared(double p1)
	{
		return System.Math.Sqrt(p1);
	}

	public static double EvalCubic(double p1)
	{
		return p1 * p1 * p1;
	}

	public static double EvalInvCubic(double p1)
	{
		return System.Math.Pow(p1, 0.3333333432674408);
	}

	public static double EvalQuadratic(double p1, double p2, double p3, double p4)
	{
		return p2 * p1 * p1 + p3 * p1 + p4;
	}

	public static double EvalSigmoid(double p1)
	{
		return p1 * p1 * (3.0 - 2.0 * p1);
	}

	public static double EvalOverlappedStep(double p1, double p2, int p3, int p4)
	{
		double num = (p1 - (1.0 - p2) * (double)p3 / (double)((float)p4 - 1f)) / p2;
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

	public static double EvalSmoothOverlappedStep(double p1, double p2, int p3, int p4)
	{
		double num = (p1 - (1.0 - p2) * (double)p3 / (double)((float)p4 - 1f)) / p2;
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

	public static double EvalGaussian(double p1, double p2, double p3, double p4)
	{
		double num = p1 - p3;
		return p2 * System.Math.Exp(num * num / (-2.0 * p4 * p4));
	}

	public static double EvalGaussian2D(double p1, double p2, double p3, double p4, double p5, double p6, double p7, double p8)
	{
		double num = p1 - p3;
		double num2 = p2 - p4;
		return p5 * System.Math.Exp(0.0 - (p6 * num * num + 2.0 * p7 * num * num2 + p8 * num2 * num2));
	}

	public static double Lerp(double p1, double p2, double p3)
	{
		if (p3 < 0.0)
		{
			p3 = 0.0;
		}
		else if (p3 > 1.0)
		{
			p3 = 1.0;
		}
		return p1 + (p2 - p1) * p3;
	}

	public static double LerpUnclamped(double p1, double p2, double p3)
	{
		return p1 + (p2 - p1) * p3;
	}

	public static double SigmoidInterp(double p1, double p2, double p3)
	{
		if (p3 < 0.0)
		{
			p3 = 0.0;
		}
		else if (p3 > 1.0)
		{
			p3 = 1.0;
		}
		if (p3 < 1E-05)
		{
			return p1;
		}
		if (p3 > 0.99999)
		{
			return p2;
		}
		p3 = 23.02583093 * p3 - 11.512915465;
		double num = 1.0 / (1.0 + System.Math.Pow(System.Math.E, 0.0 - p3));
		return p1 + (p2 - p1) * num;
	}

	public static double SinInterp(double p1, double p2, double p3)
	{
		if (p3 < 0.0)
		{
			p3 = 0.0;
		}
		else if (p3 > 1.0)
		{
			p3 = 1.0;
		}
		p3 = System.Math.Sin(p3 * (System.Math.PI / 2.0));
		return p1 + (p2 - p1) * p3;
	}

	public static double CosInterp(double p1, double p2, double p3)
	{
		if (p3 < 0.0)
		{
			p3 = 0.0;
		}
		else if (p3 > 1.0)
		{
			p3 = 1.0;
		}
		p3 = 1.0 - System.Math.Cos(p3 * (System.Math.PI / 2.0));
		return p1 + (p2 - p1) * p3;
	}

	public static double WobbleInterp(double p1, double p2, double p3)
	{
		if (p3 < 0.0)
		{
			p3 = 0.0;
		}
		else if (p3 > 1.0)
		{
			p3 = 1.0;
		}
		p3 = (System.Math.Sin(p3 * System.Math.PI * (0.20000000298023224 + 2.5 * p3 * p3 * p3)) * System.Math.Pow(1.0 - p3, 2.200000047683716) + p3) * (1.0 + 1.2000000476837158 * (1.0 - p3));
		return p1 + (p2 - p1) * p3;
	}

	public static double FuncInterp(double p1, double p2, double p3, Func<double, double> p4)
	{
		if (p3 < 0.0)
		{
			p3 = 0.0;
		}
		else if (p3 > 1.0)
		{
			p3 = 1.0;
		}
		double num = p4(p3);
		return p1 * (1.0 - num) + p2 * num;
	}

	public static double InvSqrt(double p1)
	{
		if (p1 != 0.0)
		{
			return 1.0 / System.Math.Sqrt(p1);
		}
		return 0.0;
	}

	public static bool Near(double p1, double p2, double p3 = 1E-05)
	{
		return System.Math.Abs(p1 - p2) < p3;
	}

	public static bool NearZero(double p1, double p2 = 1E-05)
	{
		return System.Math.Abs(p1) < p2;
	}

	public static Vector2D CartesianToPolar(Vector2D p1)
	{
		double x = p1.x;
		double y = p1.y;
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

	public static Vector2D PolarToCartesian(Vector2D p1)
	{
		return new Vector2D
		{
			x = p1.x * System.Math.Cos(p1.y),
			y = p1.x * System.Math.Sin(p1.y)
		};
	}

	public static Vector3D CartesianToSpherical(Vector3D p1)
	{
		double x = p1.x;
		double y = p1.y;
		double z = p1.z;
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

	public static Vector3D SphericalToCartesian(Vector3D p1)
	{
		double x = p1.x;
		double y = p1.y;
		double z = p1.z;
		double num = System.Math.Sin(z);
		return new Vector3D
		{
			x = x * System.Math.Cos(y) * num,
			y = x * System.Math.Cos(z),
			z = x * System.Math.Sin(y) * num
		};
	}

	public static Vector3D CartesianToCylindrical(Vector3D p1)
	{
		double x = p1.x;
		double z = p1.z;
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
			z = p1.y
		};
	}

	public static Vector3D CylindricalToCartesian(Vector3D p1)
	{
		return new Vector3D
		{
			x = p1.x * System.Math.Cos(p1.y),
			y = p1.z,
			z = p1.x * System.Math.Sin(p1.y)
		};
	}
}
