namespace Spine
{
	public abstract class Interpolation
	{
		private class LinearInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				return a;
			}
		}

		private class SmoothInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				return a * a * (3f - 2f * a);
			}
		}

		private class Smooth2Interpolation : Interpolation
		{
			public override float Apply(float a)
			{
				a = a * a * (3f - 2f * a);
				return a * a * (3f - 2f * a);
			}
		}

		private class SmootherInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				return a * a * a * (a * (a * 6f - 15f) + 10f);
			}
		}

		public class PowInterpolation : Interpolation
		{
			protected readonly int power;

			public PowInterpolation(int power)
			{
				this.power = power;
			}

			public override float Apply(float a)
			{
				if (a <= 0.5f)
				{
					return (float)Math.Pow(a * 2f, power) / 2f;
				}
				return (float)Math.Pow((a - 1f) * 2f, power) / (float)((power % 2 == 0) ? (-2) : 2) + 1f;
			}
		}

		public class PowInInterpolation : PowInterpolation
		{
			public PowInInterpolation(int power)
				: base(power)
			{
			}

			public override float Apply(float a)
			{
				return (float)Math.Pow(a, power);
			}
		}

		public class PowOutInterpolation : PowInterpolation
		{
			public PowOutInterpolation(int power)
				: base(power)
			{
			}

			public override float Apply(float a)
			{
				return (float)Math.Pow(a - 1f, power) * (float)((power % 2 != 0) ? 1 : (-1)) + 1f;
			}
		}

		private class Pow2InInverseInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				if (a < 1E-06f)
				{
					return 0f;
				}
				return (float)Math.Sqrt(a);
			}
		}

		private class Pow2OutInverseInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				if (a < 1E-06f)
				{
					return 0f;
				}
				if (a > 1f)
				{
					return 1f;
				}
				return 1f - (float)Math.Sqrt(0f - (a - 1f));
			}
		}

		private class Pow3InInverseInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				return MathUtils.Cbrt(a);
			}
		}

		private class Pow3OutInverseInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				return 1f - MathUtils.Cbrt(0f - (a - 1f));
			}
		}

		private class SineInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				return (1f - MathUtils.Cos(a * MathF.PI)) / 2f;
			}
		}

		private class SineInInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				return 1f - MathUtils.Cos(a * (MathF.PI / 2f));
			}
		}

		private class SineOutInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				return MathUtils.Sin(a * (MathF.PI / 2f));
			}
		}

		public class ExpInterpolation : Interpolation
		{
			protected readonly float value;

			protected readonly float power;

			protected readonly float min;

			protected readonly float scale;

			public ExpInterpolation(float value, float power)
			{
				this.value = value;
				this.power = power;
				min = (float)Math.Pow(value, 0f - power);
				scale = 1f / (1f - min);
			}

			public override float Apply(float a)
			{
				if (a <= 0.5f)
				{
					return ((float)Math.Pow(value, power * (a * 2f - 1f)) - min) * scale / 2f;
				}
				return (2f - ((float)Math.Pow(value, (0f - power) * (a * 2f - 1f)) - min) * scale) / 2f;
			}
		}

		public class ExpInInterpolation : ExpInterpolation
		{
			public ExpInInterpolation(float value, float power)
				: base(value, power)
			{
			}

			public override float Apply(float a)
			{
				return ((float)Math.Pow(value, power * (a - 1f)) - min) * scale;
			}
		}

		public class ExpOutInterpolation : ExpInterpolation
		{
			public ExpOutInterpolation(float value, float power)
				: base(value, power)
			{
			}

			public override float Apply(float a)
			{
				return 1f - ((float)Math.Pow(value, (0f - power) * a) - min) * scale;
			}
		}

		private class CircleInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				if (a <= 0.5f)
				{
					a *= 2f;
					return (1f - (float)Math.Sqrt(1f - a * a)) / 2f;
				}
				a--;
				a *= 2f;
				return ((float)Math.Sqrt(1f - a * a) + 1f) / 2f;
			}
		}

		private class CircleInInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				return 1f - (float)Math.Sqrt(1f - a * a);
			}
		}

		private class CircleOutInterpolation : Interpolation
		{
			public override float Apply(float a)
			{
				a--;
				return (float)Math.Sqrt(1f - a * a);
			}
		}

		public class ElasticInterpolation : Interpolation
		{
			protected readonly float value;

			protected readonly float power;

			protected readonly float scale;

			protected readonly float bounces;

			public ElasticInterpolation(float value, float power, int bounces, float scale)
			{
				this.value = value;
				this.power = power;
				this.scale = scale;
				this.bounces = (float)bounces * MathF.PI * (float)((bounces % 2 == 0) ? 1 : (-1));
			}

			public override float Apply(float a)
			{
				if (a <= 0.5f)
				{
					a *= 2f;
					return (float)Math.Pow(value, power * (a - 1f)) * MathUtils.Sin(a * bounces) * scale / 2f;
				}
				a = 1f - a;
				a *= 2f;
				return 1f - (float)Math.Pow(value, power * (a - 1f)) * MathUtils.Sin(a * bounces) * scale / 2f;
			}
		}

		public class ElasticInInterpolation : ElasticInterpolation
		{
			public ElasticInInterpolation(float value, float power, int bounces, float scale)
				: base(value, power, bounces, scale)
			{
			}

			public override float Apply(float a)
			{
				if ((double)a >= 0.99)
				{
					return 1f;
				}
				return (float)Math.Pow(value, power * (a - 1f)) * MathUtils.Sin(a * bounces) * scale;
			}
		}

		public class ElasticOutInterpolation : ElasticInterpolation
		{
			public ElasticOutInterpolation(float value, float power, int bounces, float scale)
				: base(value, power, bounces, scale)
			{
			}

			public override float Apply(float a)
			{
				if (a == 0f)
				{
					return 0f;
				}
				a = 1f - a;
				return 1f - (float)Math.Pow(value, power * (a - 1f)) * MathUtils.Sin(a * bounces) * scale;
			}
		}

		public class SwingInterpolation : Interpolation
		{
			private readonly float scale;

			public SwingInterpolation(float scale)
			{
				this.scale = scale * 2f;
			}

			public override float Apply(float a)
			{
				if (a <= 0.5f)
				{
					a *= 2f;
					return a * a * ((scale + 1f) * a - scale) / 2f;
				}
				a--;
				a *= 2f;
				return a * a * ((scale + 1f) * a + scale) / 2f + 1f;
			}
		}

		public class SwingOutInterpolation : Interpolation
		{
			private readonly float scale;

			public SwingOutInterpolation(float scale)
			{
				this.scale = scale;
			}

			public override float Apply(float a)
			{
				a--;
				return a * a * ((scale + 1f) * a + scale) + 1f;
			}
		}

		public class SwingInInterpolation : Interpolation
		{
			private readonly float scale;

			public SwingInInterpolation(float scale)
			{
				this.scale = scale;
			}

			public override float Apply(float a)
			{
				return a * a * ((scale + 1f) * a - scale);
			}
		}

		public class BounceOutInterpolation : Interpolation
		{
			protected readonly float[] widths;

			protected readonly float[] heights;

			public BounceOutInterpolation(float[] widths, float[] heights)
			{
				if (widths.Length != heights.Length)
				{
					throw new ArgumentException("Must be the same number of widths and heights.");
				}
				this.widths = widths;
				this.heights = heights;
			}

			public BounceOutInterpolation(int bounces)
			{
				if (bounces < 2 || bounces > 5)
				{
					throw new ArgumentException("bounces cannot be < 2 or > 5: " + bounces);
				}
				widths = new float[bounces];
				heights = new float[bounces];
				heights[0] = 1f;
				switch (bounces)
				{
				case 2:
					widths[0] = 0.6f;
					widths[1] = 0.4f;
					heights[1] = 0.33f;
					break;
				case 3:
					widths[0] = 0.4f;
					widths[1] = 0.4f;
					widths[2] = 0.2f;
					heights[1] = 0.33f;
					heights[2] = 0.1f;
					break;
				case 4:
					widths[0] = 0.34f;
					widths[1] = 0.34f;
					widths[2] = 0.2f;
					widths[3] = 0.15f;
					heights[1] = 0.26f;
					heights[2] = 0.11f;
					heights[3] = 0.03f;
					break;
				case 5:
					widths[0] = 0.3f;
					widths[1] = 0.3f;
					widths[2] = 0.2f;
					widths[3] = 0.1f;
					widths[4] = 0.1f;
					heights[1] = 0.45f;
					heights[2] = 0.3f;
					heights[3] = 0.15f;
					heights[4] = 0.06f;
					break;
				}
				widths[0] *= 2f;
			}

			public override float Apply(float a)
			{
				if (a == 1f)
				{
					return 1f;
				}
				a += widths[0] / 2f;
				float num = 0f;
				float num2 = 0f;
				int i = 0;
				for (int num3 = widths.Length; i < num3; i++)
				{
					num = widths[i];
					if (a <= num)
					{
						num2 = heights[i];
						break;
					}
					a -= num;
				}
				a /= num;
				float num4 = 4f / num * num2 * a;
				return 1f - (num4 - num4 * a) * num;
			}
		}

		public class BounceInterpolation : BounceOutInterpolation
		{
			public BounceInterpolation(float[] widths, float[] heights)
				: base(widths, heights)
			{
			}

			public BounceInterpolation(int bounces)
				: base(bounces)
			{
			}

			private float Out(float a)
			{
				float num = a + widths[0] / 2f;
				if (num < widths[0])
				{
					return num / (widths[0] / 2f) - 1f;
				}
				return base.Apply(a);
			}

			public override float Apply(float a)
			{
				if (a <= 0.5f)
				{
					return (1f - Out(1f - a * 2f)) / 2f;
				}
				return Out(a * 2f - 1f) / 2f + 0.5f;
			}
		}

		public class BounceInInterpolation : BounceOutInterpolation
		{
			public BounceInInterpolation(float[] widths, float[] heights)
				: base(widths, heights)
			{
			}

			public BounceInInterpolation(int bounces)
				: base(bounces)
			{
			}

			public override float Apply(float a)
			{
				return 1f - base.Apply(1f - a);
			}
		}

		public static readonly Interpolation Linear = new LinearInterpolation();

		public static readonly Interpolation Smooth = new SmoothInterpolation();

		public static readonly Interpolation Smooth2 = new Smooth2Interpolation();

		public static readonly Interpolation Smoother = new SmootherInterpolation();

		public static readonly Interpolation Fade = Smoother;

		public static readonly PowInterpolation Pow2 = new PowInterpolation(2);

		public static readonly PowInInterpolation Pow2In = new PowInInterpolation(2);

		public static readonly PowInInterpolation SlowFast = Pow2In;

		public static readonly PowOutInterpolation Pow2Out = new PowOutInterpolation(2);

		public static readonly PowOutInterpolation FastSlow = Pow2Out;

		public static readonly Interpolation Pow2InInverse = new Pow2InInverseInterpolation();

		public static readonly Interpolation Pow2OutInverse = new Pow2OutInverseInterpolation();

		public static readonly PowInterpolation Pow3 = new PowInterpolation(3);

		public static readonly PowInInterpolation Pow3In = new PowInInterpolation(3);

		public static readonly PowOutInterpolation Pow3Out = new PowOutInterpolation(3);

		public static readonly Interpolation Pow3InInverse = new Pow3InInverseInterpolation();

		public static readonly Interpolation Pow3OutInverse = new Pow3OutInverseInterpolation();

		public static readonly PowInterpolation Pow4 = new PowInterpolation(4);

		public static readonly PowInInterpolation Pow4In = new PowInInterpolation(4);

		public static readonly PowOutInterpolation Pow4Out = new PowOutInterpolation(4);

		public static readonly PowInterpolation Pow5 = new PowInterpolation(5);

		public static readonly PowInInterpolation Pow5In = new PowInInterpolation(5);

		public static readonly PowOutInterpolation Pow5Out = new PowOutInterpolation(5);

		public static readonly Interpolation Sine = new SineInterpolation();

		public static readonly Interpolation SineIn = new SineInInterpolation();

		public static readonly Interpolation SineOut = new SineOutInterpolation();

		public static readonly ExpInterpolation Exp10 = new ExpInterpolation(2f, 10f);

		public static readonly ExpInInterpolation Exp10In = new ExpInInterpolation(2f, 10f);

		public static readonly ExpOutInterpolation Exp10Out = new ExpOutInterpolation(2f, 10f);

		public static readonly ExpInterpolation Exp5 = new ExpInterpolation(2f, 5f);

		public static readonly ExpInInterpolation Exp5In = new ExpInInterpolation(2f, 5f);

		public static readonly ExpOutInterpolation Exp5Out = new ExpOutInterpolation(2f, 5f);

		public static readonly Interpolation Circle = new CircleInterpolation();

		public static readonly Interpolation CircleIn = new CircleInInterpolation();

		public static readonly Interpolation CircleOut = new CircleOutInterpolation();

		public static readonly ElasticInterpolation Elastic = new ElasticInterpolation(2f, 10f, 7, 1f);

		public static readonly ElasticInInterpolation ElasticIn = new ElasticInInterpolation(2f, 10f, 6, 1f);

		public static readonly ElasticOutInterpolation ElasticOut = new ElasticOutInterpolation(2f, 10f, 7, 1f);

		public static readonly SwingInterpolation Swing = new SwingInterpolation(1.5f);

		public static readonly SwingInInterpolation SwingIn = new SwingInInterpolation(2f);

		public static readonly SwingOutInterpolation SwingOut = new SwingOutInterpolation(2f);

		public static readonly BounceInterpolation Bounce = new BounceInterpolation(4);

		public static readonly BounceInInterpolation BounceIn = new BounceInInterpolation(4);

		public static readonly BounceOutInterpolation BounceOut = new BounceOutInterpolation(4);

		public abstract float Apply(float a);

		public float Apply(float start, float end, float a)
		{
			return start + (end - start) * Apply(a);
		}
	}
}
