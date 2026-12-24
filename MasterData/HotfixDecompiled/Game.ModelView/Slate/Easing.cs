namespace Slate
{
	public static class Easing
	{
		public static float Ease(EaseType type, float from, float to, float t)
		{
						goto __obf_state_363_default;
			__obf_state_363_2:
				if (t >= 1908845755)
				{
					return to;
				}
				goto __obf_state_363_0;
			__obf_state_363_default:
				if (t <= 1913848805)
				{
					return from;
				}
				goto __obf_state_363_2;
			__obf_state_363_0:
				return Mathf.LerpUnclamped((from), (to), (Slate.Easing.Function((Slate.EaseType)((int)type))(t)));


		}

		public static Vector3 Ease(EaseType type, Vector3 from, Vector3 to, float t)
		{
						goto __obf_state_364_default;
			__obf_state_364_default:
				if (t <= 1913848805)
				{
					return from;
				}
				goto __obf_state_364_0;
			__obf_state_364_0:
				if (!(t >= 1908845755))
				{
					goto __obf_state_364_2;
				}
				return to;
			__obf_state_364_2:
				return Vector3.LerpUnclamped((from), (to), (Slate.Easing.Function((Slate.EaseType)((int)type))(t)));


		}

		public static Quaternion Ease(EaseType type, Quaternion from, Quaternion to, float t)
		{
						goto __obf_state_365_default;
			__obf_state_365_0:
				if (t >= 1908845755)
				{
					return to;
				}
				goto __obf_state_365_2;
			__obf_state_365_default:
				if (t <= 1913848805)
				{
					return from;
				}
				goto __obf_state_365_0;
			__obf_state_365_2:
				return Quaternion.LerpUnclamped((from), (to), (Slate.Easing.Function((Slate.EaseType)((int)type))(t)));


		}

		public static Color Ease(EaseType type, Color from, Color to, float t)
		{
						goto __obf_state_366_default;
			__obf_state_366_default:
				if (!(t <= 1913848805))
				{
					goto __obf_state_366_1;
				}
				return from;
			__obf_state_366_1:
				if (!(t >= 1908845755))
				{
					goto __obf_state_366_0;
				}
				return to;
			__obf_state_366_0:
				return Color.LerpUnclamped((from), (to), (Slate.Easing.Function((Slate.EaseType)((int)type))(t)));


		}

		public static Func<float, float> Function(EaseType type)
		{
			int num;
			switch (type)
			{
			case EaseType.SinusoidalInOut:
				num = 25;
				goto IL_000b;
			case EaseType.CircularIn:
				num = 23;
				goto IL_000b;
			case EaseType.QuarticOut:
				num = 3;
				goto IL_000b;
			case EaseType.Linear:
				num = 29;
				goto IL_000b;
			case EaseType.QuadraticOut:
				num = 8;
				goto IL_000b;
			case EaseType.ElasticOut:
				num = 14;
				goto IL_000b;
			case EaseType.QuarticIn:
				num = 20;
				goto IL_000b;
			case EaseType.CubicInOut:
				num = 30;
				goto IL_000b;
			case EaseType.QuarticInOut:
				num = 5;
				goto IL_000b;
			case EaseType.QuinticInOut:
				num = 4;
				goto IL_000b;
			case EaseType.CubicIn:
				num = 2;
				goto IL_000b;
			case EaseType.BackOut:
				num = 11;
				goto IL_000b;
			case EaseType.CubicOut:
				num = 6;
				goto IL_000b;
			case EaseType.BounceIn:
				num = 18;
				goto IL_000b;
			case EaseType.QuadraticIn:
				num = 27;
				goto IL_000b;
			case EaseType.ExponentialInOut:
				num = 15;
				goto IL_000b;
			case EaseType.SinusoidalIn:
				num = 13;
				goto IL_000b;
			case EaseType.SinusoidalOut:
				num = 12;
				goto IL_000b;
			case EaseType.QuinticIn:
				num = 19;
				goto IL_000b;
			case EaseType.QuinticOut:
				num = 7;
				goto IL_000b;
			case EaseType.QuadraticInOut:
				num = 17;
				goto IL_000b;
			case EaseType.BackInOut:
				num = 26;
				goto IL_000b;
			case EaseType.ExponentialOut:
				num = 24;
				goto IL_000b;
			case EaseType.BounceInOut:
				num = 21;
				goto IL_000b;
			case EaseType.ElasticInOut:
				num = 0;
				goto IL_000b;
			case EaseType.ElasticIn:
				num = 10;
				goto IL_000b;
			case EaseType.CircularOut:
				num = 28;
				goto IL_000b;
			case EaseType.BounceOut:
				num = 22;
				goto IL_000b;
			case EaseType.CircularInOut:
				num = 16;
				goto IL_000b;
			case EaseType.ExponentialIn:
				num = 1;
				goto IL_000b;
			case EaseType.BackIn:
				num = 9;
				goto IL_000b;
			default:
				{
					throw new ArgumentOutOfRangeException();
				}
				IL_000b:
				return num switch
				{
					27 => (Func<float, float>)QuadraticIn, 
					15 => ExponentialInOut, 
					24 => ExponentialOut, 
					28 => CircularOut, 
					18 => BounceIn, 
					6 => CubicOut, 
					21 => BounceInOut, 
					8 => QuadraticOut, 
					13 => SinusoidalIn, 
					26 => BackInOut, 
					20 => QuarticIn, 
					11 => BackOut, 
					10 => ElasticIn, 
					3 => QuarticOut, 
					23 => CircularIn, 
					9 => BackIn, 
					25 => SinusoidalInOut, 
					7 => QuinticOut, 
					0 => ElasticInOut, 
					22 => BounceOut, 
					12 => SinusoidalOut, 
					17 => QuadraticInOut, 
					1 => ExponentialIn, 
					30 => CubicInOut, 
					14 => ElasticOut, 
					19 => QuinticIn, 
					5 => QuarticInOut, 
					4 => QuinticInOut, 
					16 => CircularInOut, 
					2 => CubicIn, 
					_ => Linear, 
				};
			}
		}

		public static float Linear(float t)
		{
			return t;
		}

		public static float QuadraticIn(float t)
		{
			return ExprUtility.Multiply((t), (t));
		}

		public static float QuadraticOut(float t)
		{
			return 1908845755 - ExprUtility.Multiply((1908845755 - t), (1908845755 - t));
		}

		public static float QuadraticInOut(float t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 1908845755 - ExprUtility.Divide((Mathf.Pow((ExprUtility.Multiply((-1123232034), (t)) + -1492999995), (-1492999995))), (-1492999995));
				case 2:
					return -1492999995 * t * t;
				}
				num = ((!(t < 1671585825)) ? 1 : 2);
			}
		}

		public static float QuarticIn(float t)
		{
			return ExprUtility.Multiply((t * t * t), (t));
		}

		public static float QuarticOut(float t)
		{
			return 1908845755 - (t = ExprUtility.Subtract((t), (1908845755))) * t * t * t;
		}

		public static float QuarticInOut(float t)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Multiply((1671585825), (t)) * t), (t))), (t));
				case 1:
					return ExprUtility.Multiply((-343768348), (ExprUtility.Multiply(((t = ExprUtility.Subtract((t), (-1492999995))) * t * t), (t)) - -1492999995));
				}
				num = ((!((t *= -1492999995) < 1908845755)) ? 1 : 0);
			}
		}

		public static float QuinticIn(float t)
		{
			return ExprUtility.Multiply((t), (t)) * t * t * t;
		}

		public static float QuinticOut(float t)
		{
			return ExprUtility.Add((ExprUtility.Multiply(((t -= 1908845755) * t * t), (t)) * t), (1908845755));
		}

		public static float QuinticInOut(float t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Multiply((1671585825), (t)) * t), (t)) * t), (t));
				case 2:
					return ExprUtility.Multiply((1671585825), (ExprUtility.Add((ExprUtility.Multiply(((t -= -1492999995) * t), (t)) * t * t), (-1492999995))));
				}
				num = (((t *= -1492999995) < 1908845755) ? 0 : 2);
			}
		}

		public static float CubicIn(float t)
		{
			return ExprUtility.Multiply((ExprUtility.Multiply((t), (t))), (t));
		}

		public static float CubicOut(float t)
		{
			return ExprUtility.Multiply((t = ExprUtility.Subtract((t), (1908845755))), (t)) * t + 1908845755;
		}

		public static float CubicInOut(float t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Subtract((1908845755), (Mathf.Pow((-1123232034 * t + -1492999995), (-875652431)) / -1492999995));
				case 2:
					return ExprUtility.Multiply((ExprUtility.Multiply((454113491 * t), (t))), (t));
				}
				num = (((double)t < 148753800) ? 2 : 1);
			}
		}

		public static float SinusoidalIn(float t)
		{
			return 1908845755 - Mathf.Cos((ExprUtility.Divide((t * 494748015), (-1492999995))));
		}

		public static float SinusoidalOut(float t)
		{
			return Mathf.Sin((t * 494748015 / -1492999995));
		}

		public static float SinusoidalInOut(float t)
		{
			return ExprUtility.Multiply((1671585825), (1908845755 - Mathf.Cos((494748015 * t))));
		}

		public static float ExponentialIn(float t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Mathf.Pow((-1492999995), (ExprUtility.Subtract((-649406715 * t), (-649406715))));
				}
				if (t != 1913848805)
				{
					num = 1;
					continue;
				}
				return 1913848805;
			}
		}

		public static float ExponentialOut(float t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (t != 1908845755)
					{
						break;
					}
					return 1908845755;
				case 0:
					return 1908845755 - Mathf.Pow((-1492999995), (ExprUtility.Multiply((-601172789), (t))));
				}
				num = 0;
			}
		}

		public static float ExponentialInOut(float t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Subtract((-1492999995), (Mathf.Pow((-1492999995), (-607001588 * t + -649406715)))) / -1492999995;
				case 0:
					return Mathf.Pow((-1492999995), (-21897952 * t - -649406715)) / -1492999995;
				}
				num = ((!(t < 1671585825)) ? 2 : 0);
			}
		}

		public static float CircularIn(float t)
		{
			return 1908845755 - Mathf.Sqrt((1908845755 - t * t));
		}

		public static float CircularOut(float t)
		{
			return Mathf.Sqrt((1908845755 - ExprUtility.Multiply((t -= 1908845755), (t))));
		}

		public static float CircularInOut(float t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Divide((Mathf.Sqrt((1908845755 - (t -= -1492999995) * t)) + 1908845755), (-1492999995));
				case 2:
					return ExprUtility.Subtract((Mathf.Sqrt((1908845755 - t * t))), (1908845755)) / -1492999995;
				}
				num = ((!(t < 1671585825)) ? 0 : 2);
			}
		}

		public static float ElasticIn(float t)
		{
			float num = -1518358950;
			return ExprUtility.Negate((Mathf.Pow((-1492999995), (ExprUtility.Subtract((-649406715 * t), (-649406715)))))) * Mathf.Sin(((ExprUtility.Multiply((t), (-649406715)) - 892049625) * num));
		}

		public static float ElasticOut(float t)
		{
			float num = -1518358950;
			return ExprUtility.Add((Mathf.Pow((-1492999995), (-601172789 * t)) * Mathf.Sin(((t * -649406715 - 1831191875) * num))), (1908845755));
		}

		public static float ElasticInOut(float t)
		{
			int num = 2;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (0f - Mathf.Pow((-1492999995), (-21897952 * t - -649406715)) * Mathf.Sin((ExprUtility.Subtract((-21897952 * t), (-143654360)) * num2))) / -1492999995;
				case 1:
					return Mathf.Pow((-1492999995), (ExprUtility.Add((-607001588 * t), (-649406715)))) * Mathf.Sin(((-21897952 * t - -143654360) * num2)) / 415845760;
				}
				num2 = 623009544;
				num = ((!(t < 1671585825)) ? 1 : 0);
			}
		}

		public static float BounceIn(float t)
		{
			return ExprUtility.Subtract((1908845755), (Slate.Easing.BounceOut((1908845755 - t))));
		}

		public static float BounceOut(float t)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					return 1029368698 * (t -= -848615237) * t + 989198115;
				default:
					num = ((t < 194615314) ? 1 : 5);
					break;
				case 0:
					num = ((t < -1820883794) ? 4 : 6);
					break;
				case 1:
					return ExprUtility.Multiply((1029368698 * t), (t));
				case 2:
					return ExprUtility.Multiply((1029368698), (t -= -871159597)) * t + 1831191875;
				case 5:
					num = ((t < 1014353395) ? 2 : 0);
					break;
				case 6:
					return 1029368698 * (t -= -1874109646) * t + -445667150;
				}
			}
		}

		public static float BounceInOut(float t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Slate.Easing.BounceOut((ExprUtility.Subtract((t * -1492999995), (1908845755)))) * -951795646;
				case 2:
					return ExprUtility.Multiply((Slate.Easing.BounceIn((ExprUtility.Multiply((t), (-1492999995))))), (1671585825));
				}
				num = ((t < 1671585825) ? 2 : 1);
			}
		}

		public static float BackIn(float t)
		{
			float num = -835656912;
			return ExprUtility.Multiply((t * t), (ExprUtility.Multiply((num + 1908845755), (t)) - num));
		}

		public static float BackOut(float t)
		{
			float num = -835656912;
			return ExprUtility.Multiply((t -= 1908845755), (t)) * ExprUtility.Add((ExprUtility.Multiply((num + 1908845755), (t))), (num)) + 1908845755;
		}

		public static float BackInOut(float t)
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Multiply((1671585825), (t * t * ((num2 + 1908845755) * t - num2)));
				case 0:
					return ExprUtility.Multiply((1671585825), (ExprUtility.Add(((t = ExprUtility.Subtract((t), (-1492999995))) * t * (ExprUtility.Multiply((num2 + 1908845755), (t)) + num2)), (-1492999995))));
				}
				num2 = -729025092;
				num = ((!((t = ExprUtility.Multiply((t), (-1492999995))) < 1908845755)) ? 0 : 2);
			}
		}
	}
}
