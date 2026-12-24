namespace FrameSync.G3Lite
{
	public static class MathUtil
	{
		public const double Deg2Rad = Math.PI / 180.0;

		public const double Rad2Deg = 180.0 / Math.PI;

		public const double TwoPI = Math.PI * 2.0;

		public const double FourPI = Math.PI * 4.0;

		public const double HalfPI = Math.PI / 2.0;

		public const double ZeroTolerance = 1E-08;

		public const double Epsilon = 2.220446049250313E-16;

		public const double SqrtTwo = 1.4142135623730951;

		public const double SqrtTwoInv = 0.7071067811865475;

		public const double SqrtThree = 1.7320508075688772;

		public const float Deg2Radf = MathF.PI / 180f;

		public const float Rad2Degf = 57.29578f;

		public const float PIf = MathF.PI;

		public const float TwoPIf = MathF.PI * 2f;

		public const float HalfPIf = MathF.PI / 2f;

		public const float SqrtTwof = 1.4142135f;

		public const float ZeroTolerancef = 1E-06f;

		public const float Epsilonf = 1.1920929E-07f;

		private static readonly int[] powers_of_10 = new int[10] { 1, 10, 100, 1000, 10000, 100000, 1000000, 10000000, 100000000, 1000000000 };

		public static bool IsFinite(double d)
		{
			return !double.IsInfinity(d) && !double.IsNaN(d);
		}

		public static bool IsFinite(float d)
		{
			return !float.IsInfinity(d) && !float.IsNaN(d);
		}

		public static bool EpsilonEqual(double a, double b, double epsilon = 2.220446049250313E-16)
		{
			return Math.Abs(a - b) <= epsilon;
		}

		public static bool EpsilonEqual(float a, float b, float epsilon = 1.1920929E-07f)
		{
			return Math.Abs(a - b) <= epsilon;
		}

		public static T Clamp<T>(T f, T low, T high) where T : IComparable
		{
			if (f.CompareTo(low) < 0)
			{
				return low;
			}
			if (f.CompareTo(high) > 0)
			{
				return high;
			}
			return f;
		}

		public static float Clamp(float f, float low, float high)
		{
			float result;
			if (f < low)
			{
				result = low;
			}
			else
			{
				result = ((f > high) ? high : f);
			}
			return result;
		}

		public static double Clamp(double f, double low, double high)
		{
			double result;
			if (f < low)
			{
				result = low;
			}
			else
			{
				result = ((f > high) ? high : f);
			}
			return result;
		}

		public static int Clamp(int f, int low, int high)
		{
			int result;
			if (f < low)
			{
				result = low;
			}
			else
			{
				result = ((f > high) ? high : f);
			}
			return result;
		}

		public static int ModuloClamp(int f, int N)
		{
			while (f < 0)
			{
				f += N;
			}
			return f % N;
		}

		public static float RangeClamp(float fValue, float fMinMaxValue)
		{
			return Clamp(fValue, 0f - Math.Abs(fMinMaxValue), Math.Abs(fMinMaxValue));
		}

		public static double RangeClamp(double fValue, double fMinMaxValue)
		{
			return Clamp(fValue, 0.0 - Math.Abs(fMinMaxValue), Math.Abs(fMinMaxValue));
		}

		public static float SignedClamp(float f, float fMax)
		{
			return Clamp(Math.Abs(f), 0f, fMax) * (float)Math.Sign(f);
		}

		public static double SignedClamp(double f, double fMax)
		{
			return Clamp(Math.Abs(f), 0.0, fMax) * (double)Math.Sign(f);
		}

		public static float SignedClamp(float f, float fMin, float fMax)
		{
			return Clamp(Math.Abs(f), fMin, fMax) * (float)Math.Sign(f);
		}

		public static double SignedClamp(double f, double fMin, double fMax)
		{
			return Clamp(Math.Abs(f), fMin, fMax) * (double)Math.Sign(f);
		}

		public static bool InRange(float f, float low, float high)
		{
			return f >= low && f <= high;
		}

		public static bool InRange(double f, double low, double high)
		{
			return f >= low && f <= high;
		}

		public static bool InRange(int f, int low, int high)
		{
			return f >= low && f <= high;
		}

		public static double ClampAngleDeg(double theta, double min, double max)
		{
			double num = (min + max) * 0.5;
			double num2 = max - num;
			theta %= 360.0;
			theta -= num;
			if (theta < -180.0)
			{
				theta += 360.0;
			}
			else if (theta > 180.0)
			{
				theta -= 360.0;
			}
			if (theta < 0.0 - num2)
			{
				theta = 0.0 - num2;
			}
			else if (theta > num2)
			{
				theta = num2;
			}
			return theta + num;
		}

		public static double ClampAngleRad(double theta, double min, double max)
		{
			double num = (min + max) * 0.5;
			double num2 = max - num;
			theta %= Math.PI * 2.0;
			theta -= num;
			if (theta < -Math.PI)
			{
				theta += Math.PI * 2.0;
			}
			else if (theta > Math.PI)
			{
				theta -= Math.PI * 2.0;
			}
			if (theta < 0.0 - num2)
			{
				theta = 0.0 - num2;
			}
			else if (theta > num2)
			{
				theta = num2;
			}
			return theta + num;
		}

		public static int WrapSignedIndex(int val, int mod)
		{
			while (val < 0)
			{
				val += mod;
			}
			return val % mod;
		}

		public static void MinMax(double a, double b, double c, out double min, out double max)
		{
			if (a < b)
			{
				if (a < c)
				{
					min = a;
					max = Math.Max(b, c);
				}
				else
				{
					min = c;
					max = b;
				}
			}
			else if (a > c)
			{
				max = a;
				min = Math.Min(b, c);
			}
			else
			{
				min = b;
				max = c;
			}
		}

		public static double Min(double a, double b, double c)
		{
			return Math.Min(a, Math.Min(b, c));
		}

		public static float Min(float a, float b, float c)
		{
			return Math.Min(a, Math.Min(b, c));
		}

		public static int Min(int a, int b, int c)
		{
			return Math.Min(a, Math.Min(b, c));
		}

		public static double Max(double a, double b, double c)
		{
			return Math.Max(a, Math.Max(b, c));
		}

		public static float Max(float a, float b, float c)
		{
			return Math.Max(a, Math.Max(b, c));
		}

		public static int Max(int a, int b, int c)
		{
			return Math.Max(a, Math.Max(b, c));
		}

		public static double InvSqrt(double f)
		{
			return f / Math.Sqrt(f);
		}

		public static double Atan2Positive(double y, double x)
		{
			double num = Math.Atan2(y, x);
			if (num < 0.0)
			{
				num = Math.PI * 2.0 + num;
			}
			return num;
		}

		public static float PlaneAngleD(Vector3 a, Vector3 b, int nPlaneNormalIdx = 1)
		{
			float value = (b[nPlaneNormalIdx] = 0f);
			a[nPlaneNormalIdx] = value;
			a.Normalize();
			b.Normalize();
			return Vector3.AngleD(a, b);
		}

		public static float PlaneAngleSignedD(Vector3 vFrom, Vector3 vTo, int nPlaneNormalIdx = 1)
		{
			float value = (vTo[nPlaneNormalIdx] = 0f);
			vFrom[nPlaneNormalIdx] = value;
			vFrom.Normalize();
			vTo.Normalize();
			Vector3 vector = vFrom.Cross(vTo);
			if (vector.sqrMagnitude < 1E-06f)
			{
				return (vFrom.Dot(vTo) < 0f) ? 180f : 0f;
			}
			float num2 = Math.Sign(vector[nPlaneNormalIdx]);
			return num2 * Vector3.AngleD(vFrom, vTo);
		}

		public static float PlaneAngleSignedD(Vector3 vFrom, Vector3 vTo, Vector3 planeN)
		{
			vFrom -= Vector3.Dot(vFrom, planeN) * planeN;
			vTo -= Vector3.Dot(vTo, planeN) * planeN;
			vFrom.Normalize();
			vTo.Normalize();
			Vector3 v = Vector3.Cross(vFrom, vTo);
			if (v.sqrMagnitude < 1E-06f)
			{
				return (vFrom.Dot(vTo) < 0f) ? 180f : 0f;
			}
			float num = Math.Sign(Vector3.Dot(v, planeN));
			return num * Vector3.AngleD(vFrom, vTo);
		}

		public static float PlaneAngleSignedD(Vector2 vFrom, Vector2 vTo)
		{
			vFrom.Normalize();
			vTo.Normalize();
			float num = Math.Sign(vFrom.Cross(vTo));
			return num * Vector2.AngleD(vFrom, vTo);
		}

		public static float Lerp(float a, float b, float t)
		{
			return (1f - t) * a + t * b;
		}

		public static double Lerp(double a, double b, double t)
		{
			return (1.0 - t) * a + t * b;
		}

		public static float SmoothStep(float a, float b, float t)
		{
			t = t * t * (3f - 2f * t);
			return (1f - t) * a + t * b;
		}

		public static double SmoothStep(double a, double b, double t)
		{
			t = t * t * (3.0 - 2.0 * t);
			return (1.0 - t) * a + t * b;
		}

		public static float SmoothInterp(float a, float b, float t)
		{
			float num = WyvillRise01(t);
			return (1f - num) * a + num * b;
		}

		public static double SmoothInterp(double a, double b, double t)
		{
			double num = WyvillRise01(t);
			return (1.0 - num) * a + num * b;
		}

		public static float SmoothRise0To1(float fX, float yshift, float xZero, float speed)
		{
			double num = Math.Pow(fX - (xZero - 1f), speed);
			float f = (float)((double)(1f + yshift) + 1.0 / (0.0 - num));
			return Clamp(f, 0f, 1f);
		}

		public static float WyvillRise01(float fX)
		{
			float num = Clamp(1f - fX * fX, 0f, 1f);
			return 1f - num * num * num;
		}

		public static double WyvillRise01(double fX)
		{
			double num = Clamp(1.0 - fX * fX, 0.0, 1.0);
			return 1.0 - num * num * num;
		}

		public static float WyvillFalloff01(float fX)
		{
			float num = 1f - fX * fX;
			return (num >= 0f) ? (num * num * num) : 0f;
		}

		public static double WyvillFalloff01(double fX)
		{
			double num = 1.0 - fX * fX;
			return (num >= 0.0) ? (num * num * num) : 0.0;
		}

		public static float WyvillFalloff(float fD, float fInnerRad, float fOuterRad)
		{
			if (fD > fOuterRad)
			{
				return 0f;
			}
			if (fD > fInnerRad)
			{
				fD -= fInnerRad;
				fD /= fOuterRad - fInnerRad;
				fD = Math.Max(0f, Math.Min(1f, fD));
				float num = 1f - fD * fD;
				return num * num * num;
			}
			return 1f;
		}

		public static double WyvillFalloff(double fD, double fInnerRad, double fOuterRad)
		{
			if (fD > fOuterRad)
			{
				return 0.0;
			}
			if (fD > fInnerRad)
			{
				fD -= fInnerRad;
				fD /= fOuterRad - fInnerRad;
				fD = Math.Max(0.0, Math.Min(1.0, fD));
				double num = 1.0 - fD * fD;
				return num * num * num;
			}
			return 1.0;
		}

		public static float LinearRampT(float R, float deadzoneR, float x)
		{
			float num = Math.Sign(x);
			x = Math.Abs(x);
			if (x < deadzoneR)
			{
				return 0f;
			}
			if (x > R)
			{
				return num * 1f;
			}
			x = Math.Min(x, R);
			float num2 = (x - deadzoneR) / (R - deadzoneR);
			return num * num2;
		}

		public static bool SolveQuadratic(double a, double b, double c, out double minT, out double maxT)
		{
			minT = (maxT = 0.0);
			if (a == 0.0 && b == 0.0)
			{
				return true;
			}
			double num = b * b - 4.0 * a * c;
			if (num < 0.0)
			{
				return false;
			}
			double num2 = -0.5 * (b + (double)Math.Sign(b) * Math.Sqrt(num));
			minT = num2 / a;
			maxT = c / num2;
			if (minT > maxT)
			{
				a = minT;
				minT = maxT;
				maxT = a;
			}
			return true;
		}

		public static int PowerOf10(int n)
		{
			return powers_of_10[n];
		}

		public static IEnumerable<int> ModuloIteration(int nMaxExclusive, int nPrime = 31337)
		{
			int i = 0;
			bool done = false;
			while (!done)
			{
				yield return i;
				i = (i + nPrime) % nMaxExclusive;
				done = i == 0;
			}
		}
	}
}
