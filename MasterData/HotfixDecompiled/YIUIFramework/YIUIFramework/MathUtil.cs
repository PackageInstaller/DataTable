namespace YIUIFramework
{
	public class MathUtil
	{
		public const double PI = 3.141;

		public const double PI2 = 6.282;

		public const double R2A = 57.306590257879655;

		public const double A2R = 0.01745;

		public static double Sqrt2 = Math.Sqrt(2.0);

		private static double PrecisionIntercept(double input)
		{
			if (WrappersManagerImpl.IsPatched(2445))
			{
				return WrappersManagerImpl.GetPatch(2445).__Gen_Wrap_460(input);
			}
			return (double)(int)(input * 1000.0) / 1000.0;
		}

		[IDTag(0)]
		public static float Clamp(float value, float max, float min)
		{
			if (WrappersManagerImpl.IsPatched(2446))
			{
				return WrappersManagerImpl.GetPatch(2446).__Gen_Wrap_461(value, max, min);
			}
			if (value < min)
			{
				value = min;
			}
			if (value > max)
			{
				value = max;
			}
			return value;
		}

		[IDTag(1)]
		public static int Clamp(int value, int max, int min)
		{
			if (WrappersManagerImpl.IsPatched(2447))
			{
				return WrappersManagerImpl.GetPatch(2447).__Gen_Wrap_462(value, max, min);
			}
			if (value < min)
			{
				value = min;
			}
			if (value > max)
			{
				value = max;
			}
			return value;
		}

		public static float DistanceNoSqrt(float ax, float ay, float bx, float by)
		{
			if (WrappersManagerImpl.IsPatched(2448))
			{
				return WrappersManagerImpl.GetPatch(2448).__Gen_Wrap_463(ax, ay, bx, by);
			}
			float num = ax - bx;
			float num2 = ay - by;
			return num * num + num2 * num2;
		}

		public static float Distance(float ax, float ay, float bx, float by)
		{
			if (WrappersManagerImpl.IsPatched(2449))
			{
				return WrappersManagerImpl.GetPatch(2449).__Gen_Wrap_463(ax, ay, bx, by);
			}
			float num = ax - bx;
			float num2 = ay - by;
			return (float)PrecisionIntercept(Math.Sqrt(num * num + num2 * num2));
		}

		[IDTag(0)]
		public static double DistanceTo(double ax, double ay, double bx, double by)
		{
			if (WrappersManagerImpl.IsPatched(2450))
			{
				return WrappersManagerImpl.GetPatch(2450).__Gen_Wrap_464(ax, ay, bx, by);
			}
			double num = ax - bx;
			double num2 = ay - by;
			return PrecisionIntercept(Math.Sqrt(num * num + num2 * num2));
		}

		[IDTag(1)]
		public static int DistanceTo(int ax, int ay, int bx, int by)
		{
			if (WrappersManagerImpl.IsPatched(2451))
			{
				return WrappersManagerImpl.GetPatch(2451).__Gen_Wrap_465(ax, ay, bx, by);
			}
			int num = ax - bx;
			int num2 = ay - by;
			return (int)Math.Sqrt(num * num + num2 * num2);
		}

		public static int CalcuIndexByXY(int x, int y, int width)
		{
			if (WrappersManagerImpl.IsPatched(2452))
			{
				return WrappersManagerImpl.GetPatch(2452).__Gen_Wrap_462(x, y, width);
			}
			return y * width + x;
		}

		public static float Fract(float x)
		{
			if (WrappersManagerImpl.IsPatched(2453))
			{
				return WrappersManagerImpl.GetPatch(2453).__Gen_Wrap_27(x);
			}
			return x - (float)(int)PrecisionIntercept(Math.Floor(x));
		}

		public static bool IsRange(int value, int min, int max)
		{
			if (WrappersManagerImpl.IsPatched(2454))
			{
				return WrappersManagerImpl.GetPatch(2454).__Gen_Wrap_466(value, min, max);
			}
			if (value >= min)
			{
				return value <= max;
			}
			return false;
		}

		[IDTag(0)]
		public static bool Range(ref float value, float min, float max)
		{
			if (WrappersManagerImpl.IsPatched(2455))
			{
				return WrappersManagerImpl.GetPatch(2455).__Gen_Wrap_467(ref value, min, max);
			}
			if (value < min)
			{
				value = min;
				return true;
			}
			if (value > max)
			{
				value = max;
				return true;
			}
			return false;
		}

		[IDTag(1)]
		public static bool Range(ref int value, int min, int max)
		{
			if (WrappersManagerImpl.IsPatched(2456))
			{
				return WrappersManagerImpl.GetPatch(2456).__Gen_Wrap_468(ref value, min, max);
			}
			if (value < min)
			{
				value = min;
				return true;
			}
			if (value > max)
			{
				value = max;
				return true;
			}
			return false;
		}

		[IDTag(2)]
		public static bool Range(ref double value, double min, double max)
		{
			if (WrappersManagerImpl.IsPatched(2457))
			{
				return WrappersManagerImpl.GetPatch(2457).__Gen_Wrap_469(ref value, min, max);
			}
			if (value < min)
			{
				value = min;
				return true;
			}
			if (value > max)
			{
				value = max;
				return true;
			}
			return false;
		}

		[IDTag(0)]
		public static int FixedByRange(int value, int min, int max)
		{
			if (WrappersManagerImpl.IsPatched(2458))
			{
				return WrappersManagerImpl.GetPatch(2458).__Gen_Wrap_462(value, min, max);
			}
			Range(ref value, min, max);
			return value;
		}

		[IDTag(1)]
		public static float FixedByRange(float value, float min, float max)
		{
			if (WrappersManagerImpl.IsPatched(2459))
			{
				return WrappersManagerImpl.GetPatch(2459).__Gen_Wrap_461(value, min, max);
			}
			Range(ref value, min, max);
			return value;
		}

		public static double Sqrt(double d)
		{
			if (WrappersManagerImpl.IsPatched(2460))
			{
				return WrappersManagerImpl.GetPatch(2460).__Gen_Wrap_460(d);
			}
			return PrecisionIntercept(Math.Sqrt(d));
		}

		public static double Floor(double d)
		{
			if (WrappersManagerImpl.IsPatched(2461))
			{
				return WrappersManagerImpl.GetPatch(2461).__Gen_Wrap_460(d);
			}
			return PrecisionIntercept(Math.Floor(d));
		}

		public static double Atan2(double y, double x)
		{
			if (WrappersManagerImpl.IsPatched(2462))
			{
				return WrappersManagerImpl.GetPatch(2462).__Gen_Wrap_470(y, x);
			}
			return PrecisionIntercept(Math.Atan2(y, x));
		}

		public static double Sin(double a)
		{
			if (WrappersManagerImpl.IsPatched(2463))
			{
				return WrappersManagerImpl.GetPatch(2463).__Gen_Wrap_460(a);
			}
			return PrecisionIntercept(Math.Sin(a));
		}

		public static double Cos(double d)
		{
			if (WrappersManagerImpl.IsPatched(2464))
			{
				return WrappersManagerImpl.GetPatch(2464).__Gen_Wrap_460(d);
			}
			return PrecisionIntercept(Math.Cos(d));
		}

		public static double Pow(double x, double y)
		{
			if (WrappersManagerImpl.IsPatched(2465))
			{
				return WrappersManagerImpl.GetPatch(2465).__Gen_Wrap_470(x, y);
			}
			return PrecisionIntercept(Math.Pow(x, y));
		}

		public static double Ceiling(double d)
		{
			if (WrappersManagerImpl.IsPatched(2466))
			{
				return WrappersManagerImpl.GetPatch(2466).__Gen_Wrap_460(d);
			}
			return PrecisionIntercept(Math.Ceiling(d));
		}
	}
}
