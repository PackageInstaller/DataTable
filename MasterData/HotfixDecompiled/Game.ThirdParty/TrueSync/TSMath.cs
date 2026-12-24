namespace TrueSync
{
	public sealed class TSMath
	{
		public static FP Pi = FP.Pi;

		public static FP PiOver2 = FP.PiOver2;

		public static FP Epsilon = FP.Epsilon;

		public static FP Deg2Rad = FP.Deg2Rad;

		public static FP Rad2Deg = FP.Rad2Deg;

		public static FP Infinity = FP.MaxValue;

		public static FP Sqrt(FP number)
		{
			return FP.Sqrt(number);
		}

		public static FP Max(FP val1, FP val2)
		{
			if (!(val1 > val2))
			{
				return val2;
			}
			return val1;
		}

		public static int Max(int val1, int val2)
		{
			if (val1 <= val2)
			{
				return val2;
			}
			return val1;
		}

		public static FP Min(FP val1, FP val2)
		{
			if (!(val1 < val2))
			{
				return val2;
			}
			return val1;
		}

		public static int Min(int val1, int val2)
		{
			if (val1 >= val2)
			{
				return val2;
			}
			return val1;
		}

		public static FP Max(FP val1, FP val2, FP val3)
		{
			FP fP = ((val1 > val2) ? val1 : val2);
			if (!(fP > val3))
			{
				return val3;
			}
			return fP;
		}

		public static FP Clamp(FP value, FP min, FP max)
		{
			if (value < min)
			{
				value = min;
				return value;
			}
			if (value > max)
			{
				value = max;
			}
			return value;
		}

		public static FP Clamp01(FP value)
		{
			if (value < FP.Zero)
			{
				return FP.Zero;
			}
			if (value > FP.One)
			{
				return FP.One;
			}
			return value;
		}

		public static void Absolute(ref TSMatrix matrix, out TSMatrix result)
		{
			result.M11 = FP.Abs(matrix.M11);
			result.M12 = FP.Abs(matrix.M12);
			result.M13 = FP.Abs(matrix.M13);
			result.M21 = FP.Abs(matrix.M21);
			result.M22 = FP.Abs(matrix.M22);
			result.M23 = FP.Abs(matrix.M23);
			result.M31 = FP.Abs(matrix.M31);
			result.M32 = FP.Abs(matrix.M32);
			result.M33 = FP.Abs(matrix.M33);
		}

		public static FP Sin(FP value)
		{
			return FP.Sin(value);
		}

		public static FP Cos(FP value)
		{
			return FP.Cos(value);
		}

		public static FP Tan(FP value)
		{
			return FP.Tan(value);
		}

		public static FP Asin(FP value)
		{
			return FP.Asin(value);
		}

		public static FP Acos(FP value)
		{
			return FP.Acos(value);
		}

		public static FP Atan(FP value)
		{
			return FP.Atan(value);
		}

		public static FP Atan2(FP y, FP x)
		{
			return FP.Atan2(y, x);
		}

		public static FP Floor(FP value)
		{
			return FP.Floor(value);
		}

		public static FP Ceiling(FP value)
		{
			return value;
		}

		public static FP Round(FP value)
		{
			return FP.Round(value);
		}

		public static int Sign(FP value)
		{
			return FP.Sign(value);
		}

		public static FP Abs(FP value)
		{
			return FP.Abs(value);
		}

		public static FP Barycentric(FP value1, FP value2, FP value3, FP amount1, FP amount2)
		{
			return value1 + (value2 - value1) * amount1 + (value3 - value1) * amount2;
		}

		public static FP CatmullRom(FP value1, FP value2, FP value3, FP value4, FP amount)
		{
			FP fP = amount * amount;
			FP fP2 = fP * amount;
			return 0.5 * (2.0 * value2 + (value3 - value1) * amount + (2.0 * value1 - 5.0 * value2 + 4.0 * value3 - value4) * fP + (3.0 * value2 - value1 - 3.0 * value3 + value4) * fP2);
		}

		public static FP Distance(FP value1, FP value2)
		{
			return FP.Abs(value1 - value2);
		}

		public static FP Hermite(FP value1, FP tangent1, FP value2, FP tangent2, FP amount)
		{
			FP fP = amount * amount * amount;
			FP fP2 = amount * amount;
			if (amount == 0f)
			{
				return value1;
			}
			if (amount == 1f)
			{
				return value2;
			}
			return (2 * value1 - 2 * value2 + tangent2 + tangent1) * fP + (3 * value2 - 3 * value1 - 2 * tangent1 - tangent2) * fP2 + tangent1 * amount + value1;
		}

		public static FP Lerp(FP value1, FP value2, FP amount)
		{
			return value1 + (value2 - value1) * Clamp01(amount);
		}

		public static FP InverseLerp(FP value1, FP value2, FP amount)
		{
			if (value1 != value2)
			{
				return Clamp01((amount - value1) / (value2 - value1));
			}
			return FP.Zero;
		}

		public static FP SmoothStep(FP value1, FP value2, FP amount)
		{
			FP amount2 = Clamp(amount, 0f, 1f);
			return Hermite(value1, 0f, value2, 0f, amount2);
		}

		internal static FP Pow2(FP x)
		{
			if (x.RawValue == 0L)
			{
				return FP.One;
			}
			bool flag = x.RawValue < 0;
			if (flag)
			{
				x = -x;
			}
			if (x == FP.One)
			{
				if (!flag)
				{
					return 2;
				}
				return FP.One / 2;
			}
			if (x >= FP.Log2Max)
			{
				if (!flag)
				{
					return FP.MaxValue;
				}
				return FP.One / FP.MaxValue;
			}
			if (x <= FP.Log2Min)
			{
				if (!flag)
				{
					return FP.Zero;
				}
				return FP.MaxValue;
			}
			int num = (int)(long)Floor(x);
			x = FP.FromRaw(x.RawValue & 0xFFFFFFFFu);
			FP one = FP.One;
			FP fP = FP.One;
			int num2 = 1;
			while (fP.RawValue != 0L)
			{
				fP = FP.FastMul(FP.FastMul(x, fP), FP.Ln2) / num2;
				one += fP;
				num2++;
			}
			one = FP.FromRaw(one.RawValue << num);
			if (flag)
			{
				one = FP.One / one;
			}
			return one;
		}

		internal static FP Log2(FP x)
		{
			if (x.RawValue <= 0)
			{
				throw new ArgumentOutOfRangeException("Non-positive value passed to Ln", "x");
			}
			long num = 2147483648L;
			long num2 = 0L;
			long num3 = x.RawValue;
			while (num3 < 4294967296L)
			{
				num3 <<= 1;
				num2 -= 4294967296L;
			}
			while (num3 >= 8589934592L)
			{
				num3 >>= 1;
				num2 += 4294967296L;
			}
			FP fP = FP.FromRaw(num3);
			for (int i = 0; i < 32; i++)
			{
				fP = FP.FastMul(fP, fP);
				if (fP.RawValue >= 8589934592L)
				{
					fP = FP.FromRaw(fP.RawValue >> 1);
					num2 += num;
				}
				num >>= 1;
			}
			return FP.FromRaw(num2);
		}

		public static FP Ln(FP x)
		{
			return FP.FastMul(Log2(x), FP.Ln2);
		}

		public static FP Pow(FP b, FP exp)
		{
			if (b == FP.One)
			{
				return FP.One;
			}
			if (exp.RawValue == 0L)
			{
				return FP.One;
			}
			if (b.RawValue == 0L)
			{
				if (exp.RawValue < 0)
				{
					return FP.MaxValue;
				}
				return FP.Zero;
			}
			FP fP = Log2(b);
			return Pow2(exp * fP);
		}

		public static FP MoveTowards(FP current, FP target, FP maxDelta)
		{
			if (Abs(target - current) <= maxDelta)
			{
				return target;
			}
			return current + Sign(target - current) * maxDelta;
		}

		public static FP Repeat(FP t, FP length)
		{
			return Clamp(t - Floor(t / length) * length, 0, length);
		}

		public static FP DeltaAngle(FP current, FP target)
		{
			FP fP = Repeat(target - current, 360f);
			if (fP > 180f)
			{
				fP -= (FP)360f;
			}
			return fP;
		}

		public static FP MoveTowardsAngle(FP current, FP target, float maxDelta)
		{
			target = current + DeltaAngle(current, target);
			return MoveTowards(current, target, maxDelta);
		}

		public static FP SmoothDamp(FP current, FP target, ref FP currentVelocity, FP smoothTime, FP maxSpeed)
		{
			FP eN = FP.EN2;
			return SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, eN);
		}

		public static FP SmoothDamp(FP current, FP target, ref FP currentVelocity, FP smoothTime)
		{
			FP eN = FP.EN2;
			FP maxSpeed = -FP.MaxValue;
			return SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, eN);
		}

		public static FP SmoothDamp(FP current, FP target, ref FP currentVelocity, FP smoothTime, FP maxSpeed, FP deltaTime)
		{
			smoothTime = Max(FP.EN4, smoothTime);
			FP fP = 2f / smoothTime;
			FP fP2 = fP * deltaTime;
			FP fP3 = FP.One / (FP.One + fP2 + 0.48f * fP2 * fP2 + 0.235f * fP2 * fP2 * fP2);
			FP value = current - target;
			FP fP4 = target;
			FP fP5 = maxSpeed * smoothTime;
			value = Clamp(value, -fP5, fP5);
			target = current - value;
			FP fP6 = (currentVelocity + fP * value) * deltaTime;
			currentVelocity = (currentVelocity - fP * fP6) * fP3;
			FP fP7 = target + (value + fP6) * fP3;
			if (fP4 - current > FP.Zero == fP7 > fP4)
			{
				fP7 = fP4;
				currentVelocity = (fP7 - fP4) / deltaTime;
			}
			return fP7;
		}

		public static int RoundToInt(FP f)
		{
			return FP.Round(f).AsInt();
		}

		public static int CeilToInt(FP f)
		{
			return FP.Ceiling(f).AsInt();
		}

		public static int FloorToInt(FP f)
		{
			return FP.Floor(f).AsInt();
		}

		public static FP SmoothDampAngle(FP current, FP target, ref FP currentVelocity, FP smoothTime, FP maxSpeed, FP deltaTime)
		{
			target = current + DeltaAngle(current, target);
			return SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, deltaTime);
		}

		public static FP LerpUnclamped(FP a, FP b, FP t)
		{
			return a + (b - a) * t;
		}
	}
}
