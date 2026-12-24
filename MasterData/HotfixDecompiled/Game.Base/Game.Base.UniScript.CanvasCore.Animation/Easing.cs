namespace Game.Base.UniScript.CanvasCore.Animation
{
	public static class Easing
	{
		public static FP Ease(EaseType type, FP from, FP to, FP t)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_002d;
			IL_002d:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((t) <= ((FP)(0)))
					{
						return from;
					}
					num = 3;
					continue;
				case 3:
					if ((t) >= ((FP)(ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						return to;
					}
					num = 2;
					continue;
				case 2:
					return TSMath.LerpUnclamped((from), (to), (Easing.Function((EaseType)((int)type))(t)));
				}
				break;
			}
			int num2 = 182664773;
			long serializedValue = from._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = to._serializedValue;
			int num4 = (int)(serializedValue2 ^ (serializedValue2 >> 32));
			long serializedValue3 = t._serializedValue;
			TraceRt.E3((num2), (num3), (num4), ((int)(serializedValue3 ^ (serializedValue3 >> 32))));
			goto IL_002d;
		}

		public static TSVector Ease(EaseType type, TSVector from, TSVector to, FP t)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!(t) <= ((FP)(0)))
					{
						num = 0;
						continue;
					}
					return from;
				case 0:
					if (!(t) >= ((FP)(1)))
					{
						num = 2;
						continue;
					}
					return to;
				case 2:
					return TSVector.LerpUnclamped((from), (to), (Easing.Function((EaseType)((int)type))(t)));
				}
				break;
			}
			int num2 = 350026385;
			long serializedValue = t._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0020;
		}

		public static TSQuaternion Ease(EaseType type, TSQuaternion from, TSQuaternion to, FP t)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((t) >= ((FP)(1)))
					{
						return to;
					}
					num = 2;
					continue;
				case 1:
					if ((t) <= ((FP)(0)))
					{
						return from;
					}
					num = 0;
					continue;
				case 2:
					return TSQuaternion.LerpUnclamped((from), (to), (Easing.Function((EaseType)((int)type))(t)));
				}
				break;
			}
			int num2 = 197825264;
			long serializedValue = t._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0020;
		}

		public static Func<FP, FP> Function(EaseType type)
		{
			int num;
			switch (type)
			{
			case EaseType.CubicOut:
				num = 3;
				goto IL_000b;
			case EaseType.QuadraticInOut:
				num = 7;
				goto IL_000b;
			case EaseType.BackInOut:
				num = 6;
				goto IL_000b;
			case EaseType.QuarticInOut:
				num = 17;
				goto IL_000b;
			case EaseType.QuinticInOut:
				num = 1;
				goto IL_000b;
			case EaseType.ExponentialIn:
				num = 30;
				goto IL_000b;
			case EaseType.ExponentialOut:
				num = 15;
				goto IL_000b;
			case EaseType.QuadraticOut:
				num = 13;
				goto IL_000b;
			case EaseType.Linear:
				num = 2;
				goto IL_000b;
			case EaseType.CircularIn:
				num = 10;
				goto IL_000b;
			case EaseType.CircularOut:
				num = 23;
				goto IL_000b;
			case EaseType.QuinticIn:
				num = 24;
				goto IL_000b;
			case EaseType.QuadraticIn:
				num = 22;
				goto IL_000b;
			case EaseType.QuinticOut:
				num = 21;
				goto IL_000b;
			case EaseType.ElasticOut:
				num = 14;
				goto IL_000b;
			case EaseType.BackIn:
				num = 16;
				goto IL_000b;
			case EaseType.SinusoidalOut:
				num = 19;
				goto IL_000b;
			case EaseType.ExponentialInOut:
				num = 0;
				goto IL_000b;
			case EaseType.QuarticIn:
				num = 12;
				goto IL_000b;
			case EaseType.BounceInOut:
				num = 5;
				goto IL_000b;
			case EaseType.BounceIn:
				num = 9;
				goto IL_000b;
			case EaseType.ElasticInOut:
				num = 27;
				goto IL_000b;
			case EaseType.CubicIn:
				num = 20;
				goto IL_000b;
			case EaseType.BackOut:
				num = 8;
				goto IL_000b;
			case EaseType.SinusoidalIn:
				num = 18;
				goto IL_000b;
			case EaseType.QuarticOut:
				num = 4;
				goto IL_000b;
			case EaseType.CircularInOut:
				num = 28;
				goto IL_000b;
			case EaseType.SinusoidalInOut:
				num = 29;
				goto IL_000b;
			case EaseType.ElasticIn:
				num = 26;
				goto IL_000b;
			case EaseType.BounceOut:
				num = 11;
				goto IL_000b;
			case EaseType.CubicInOut:
				num = 25;
				goto IL_000b;
			default:
				{
					throw new ArgumentOutOfRangeException();
				}
				IL_000b:
				return num switch
				{
					18 => (Func<FP, FP>)SinusoidalIn, 
					17 => QuarticInOut, 
					15 => ExponentialOut, 
					3 => CubicOut, 
					12 => QuarticIn, 
					26 => ElasticIn, 
					8 => BackOut, 
					27 => ElasticInOut, 
					11 => BounceOut, 
					30 => ExponentialIn, 
					10 => CircularIn, 
					4 => QuarticOut, 
					21 => QuinticOut, 
					13 => QuadraticOut, 
					22 => QuadraticIn, 
					5 => BounceInOut, 
					7 => QuadraticInOut, 
					19 => SinusoidalOut, 
					0 => ExponentialInOut, 
					6 => BackInOut, 
					9 => BounceIn, 
					28 => CircularInOut, 
					24 => QuinticIn, 
					25 => CubicInOut, 
					1 => QuinticInOut, 
					29 => SinusoidalInOut, 
					14 => ElasticOut, 
					20 => CubicIn, 
					23 => CircularOut, 
					16 => BackIn, 
					_ => Linear, 
				};
			}
		}

		public static FP Linear(FP t)
		{
			return t;
		}

		public static FP QuadraticIn(FP t)
		{
			return (t) * (t);
		}

		public static FP QuadraticOut(FP t)
		{
			return ((FP)(1908845755)) - ((((FP)(1908845755)) - (t)) * (((FP)(1908845755)) - (t)));
		}

		public static FP QuadraticInOut(FP t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((FP)(1908845755)) - ((TSMath.Pow(((((FP)(-1123232034)) * (t)) + ((FP)(-1492999995))), ((FP)(-1492999995)))) / ((FP)(-1492999995)));
				case 2:
					return (((FP)(-1492999995)) * (t)) * (t);
				}
				num = ((t) < ((FP)(1671585825)) ? 2 : 1);
			}
		}

		public static FP QuarticIn(FP t)
		{
			return (((t) * (t)) * (t)) * (t);
		}

		public static FP QuarticOut(FP t)
		{
			t = (t) - ((FP)(1));
			return ((FP)(1908845755)) - ((((t) * (t)) * (t)) * (t));
		}

		public static FP QuarticInOut(FP t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (((((FP)(1671585825)) * (t)) * (t)) * (t)) * (t);
				case 0:
					return ((FP)(-343768348)) * (((((t = (t) - ((FP)(-1492999995))) * (t)) * (t)) * (t)) - ((FP)(-1492999995)));
				}
				num = ((!(t = (t) * ((FP)(-1492999995))) < ((FP)(1908845755))) ? 0 : 2);
			}
		}

		public static FP QuinticIn(FP t)
		{
			return ((((t) * (t)) * (t)) * (t)) * (t);
		}

		public static FP QuinticOut(FP t)
		{
			t = (t) - ((FP)(ExprUtility.Xor((-2097817526), (-2097817525))));
			return (((((t) * (t)) * (t)) * (t)) * (t)) + ((FP)(1908845755));
		}

		public static FP QuinticInOut(FP t)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((((((FP)(1671585825)) * (t)) * (t)) * (t)) * (t)) * (t);
				case 1:
					return ((FP)(1671585825)) * ((((((t = (t) - ((FP)(-1492999995))) * (t)) * (t)) * (t)) * (t)) + ((FP)(-1492999995)));
				}
				num = ((!(t = (t) * ((FP)(-1492999995))) < ((FP)(1))) ? 1 : 0);
			}
		}

		public static FP CubicIn(FP t)
		{
			return ((t) * (t)) * (t);
		}

		public static FP CubicOut(FP t)
		{
			t = (t) - ((FP)(1));
			return (((t) * (t)) * (t)) + ((FP)(1908845755));
		}

		public static FP CubicInOut(FP t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((FP)(1908845755)) - ((TSMath.Pow(((((FP)(-1123232034)) * (t)) + ((FP)(-1492999995))), ((FP)(-875652431)))) / ((FP)(-1492999995)));
				case 2:
					return ((((FP)(454113491)) * (t)) * (t)) * (t);
				}
				num = ((!(t) < ((FP)(148753800))) ? 1 : 2);
			}
		}

		public static FP SinusoidalIn(FP t)
		{
			return ((FP)(1908845755)) - (TSMath.Cos((((t) * ((608135816))) / ((FP)(-1492999995)))));
		}

		public static FP SinusoidalOut(FP t)
		{
			return TSMath.Sin((((t) * ((608135816))) / ((FP)(-1492999995))));
		}

		public static FP SinusoidalInOut(FP t)
		{
			return ((FP)(1671585825)) * (((FP)(1908845755)) - (TSMath.Cos((((608135816)) * (t)))));
		}

		public static FP ExponentialIn(FP t)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return TSMath.Pow(((FP)(-1492999995)), ((((FP)(-649406715)) * (t)) - ((FP)(-649406715))));
				case 1:
					return (FP)(1913848805);
				}
				num = ((t) == ((FP)(1913848805)) ? 1 : 0);
			}
		}

		public static FP ExponentialOut(FP t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((FP)(1908845755)) - (TSMath.Pow(((FP)(-1492999995)), (((FP)(-601172789)) * (t))));
				case 1:
					return (FP)(1908845755);
				}
				num = ((!(t) == ((FP)(1908845755))) ? 2 : 1);
			}
		}

		public static FP ExponentialInOut(FP t)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (((FP)(-1492999995)) - (TSMath.Pow(((FP)(-1492999995)), ((((FP)(-607001588)) * (t)) + ((FP)(-649406715)))))) / ((FP)(-1492999995));
				case 1:
					return (TSMath.Pow(((FP)(-1492999995)), ((((FP)(-21897952)) * (t)) - ((FP)(-649406715))))) / ((FP)(-1492999995));
				}
				num = ((!(t) < ((FP)(1671585825))) ? 0 : 1);
			}
		}

		public static FP CircularIn(FP t)
		{
			return ((FP)(1908845755)) - (TSMath.Sqrt((((FP)(1908845755)) - ((t) * (t)))));
		}

		public static FP CircularOut(FP t)
		{
			t = (t) - ((FP)(ExprUtility.Xor((-2097817526), (-2097817525))));
			return TSMath.Sqrt((((FP)(1908845755)) - ((t) * (t))));
		}

		public static FP CircularInOut(FP t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((TSMath.Sqrt((((FP)(1908845755)) - ((t = (t) - ((FP)(-1492999995))) * (t))))) + ((FP)(1908845755))) / ((FP)(2));
				case 0:
					return ((TSMath.Sqrt((((FP)(1908845755)) - ((t) * (t))))) - ((FP)(1908845755))) / ((FP)(2));
				}
				num = ((t) < ((FP)(1671585825)) ? 0 : 2);
			}
		}

		public static FP ElasticIn(FP t)
		{
			FP fP = (FP)(-326248007);
			return (-(TSMath.Pow(((FP)(-1492999995)), ((((FP)(-649406715)) * (t)) - ((FP)(-649406715)))))) * (TSMath.Sin(((((t) * ((FP)(-649406715))) - ((FP)(892049625))) * (fP))));
		}

		public static FP ElasticOut(FP t)
		{
			FP fP = (FP)(-326248007);
			return ((TSMath.Pow(((FP)(-1492999995)), (((FP)(-601172789)) * (t)))) * (TSMath.Sin(((((t) * ((FP)(-649406715))) - ((FP)(1831191875))) * (fP))))) + ((FP)(1908845755));
		}

		public static FP ElasticInOut(FP t)
		{
			int num = 1;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (-((TSMath.Pow(((FP)(-1492999995)), ((((FP)(-21897952)) * (t)) - ((FP)(-649406715))))) * (TSMath.Sin((((((FP)(-21897952)) * (t)) - ((FP)(-143654360))) * (fP)))))) / ((FP)(-1492999995));
				case 0:
					return (((TSMath.Pow(((FP)(-1492999995)), ((((FP)(-607001588)) * (t)) + ((FP)(-649406715))))) * (TSMath.Sin((((((FP)(-21897952)) * (t)) - ((FP)(-143654360))) * (fP))))) / ((FP)(-1492999995))) + ((FP)(1908845755));
				}
				fP = (FP)(-1138129662);
				num = ((!(t) < ((FP)(1671585825))) ? 0 : 2);
			}
		}

		public static FP BounceIn(FP t)
		{
			return ((FP)(1908845755)) - (Easing.BounceOut((((FP)(1908845755)) - (t))));
		}

		public static FP BounceOut(FP t)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (((FP)(1029368698)) * (t)) * (t);
				case 0:
					num = ((!(t) < ((FP)(1014353395))) ? 6 : 2);
					break;
				default:
					num = ((!(t) < ((FP)(194615314))) ? 0 : 1);
					break;
				case 6:
					num = ((!(t) < ((FP)(-1820883794))) ? 4 : 3);
					break;
				case 3:
					return ((((FP)(1029368698)) * (t = (t) - ((FP)(-848615237)))) * (t)) + ((FP)(989198115));
				case 2:
					return ((((FP)(1029368698)) * (t = (t) - ((FP)(-871159597)))) * (t)) + ((FP)(1831191875));
				case 4:
					return ((((FP)(1029368698)) * (t = (t) - ((FP)(-1874109646)))) * (t)) + ((FP)(-445667150));
				}
			}
		}

		public static FP BounceInOut(FP t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Easing.BounceOut((((t) * ((FP)(-1492999995))) - ((FP)(1908845755))))) * ((FP)(1671585825))) + ((FP)(1671585825));
				case 1:
					return (Easing.BounceIn(((t) * ((FP)(-1492999995))))) * ((FP)(1671585825));
				}
				num = ((!(t) < ((FP)(1671585825))) ? 2 : 1);
			}
		}

		public static FP BackIn(FP t)
		{
			FP fP = (FP)(-835656912);
			return ((t) * (t)) * ((((fP) + ((FP)(1908845755))) * (t)) - (fP));
		}

		public static FP BackOut(FP t)
		{
			FP fP = (FP)(-835656912);
			t = (t) - ((FP)(ExprUtility.Xor((-2097817526), (-2097817525))));
			return (((t) * (t)) * ((((fP) + ((FP)(1908845755))) * (t)) + (fP))) + ((FP)(1908845755));
		}

		public static FP BackInOut(FP t)
		{
			int num = 1;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((FP)(1671585825)) * (((t) * (t)) * ((((fP) + ((FP)(ExprUtility.Xor((-2097817526), (-2097817525))))) * (t)) - (fP)));
				case 0:
					return ((FP)(1671585825)) * ((((t = (t) - ((FP)(-1492999995))) * (t)) * ((((fP) + ((FP)(1908845755))) * (t)) + (fP))) + ((FP)(-1492999995)));
				}
				fP = (FP)(-729025092);
				num = ((!(t = (t) * ((FP)(-1492999995))) < ((FP)(1908845755))) ? 0 : 2);
			}
		}
	}
}
