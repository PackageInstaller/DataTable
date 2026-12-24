namespace Game.Base.UniScript.CanvasCore
{
	public static class OperationTools
	{
		public static string GetOperationString(OperationMethod om)
		{
			if (om == OperationMethod.Set)
			{
				return " = ";
			}
						goto __obf_state_193_default;
			__obf_state_193_3:
				if (om == (OperationMethod)3)
				{
					return " *= ";
				}
				goto __obf_state_193_0;
			__obf_state_193_default:
				if (om == (OperationMethod)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return " += ";
				}
				goto __obf_state_193_2;
			__obf_state_193_2:
				if (om != (OperationMethod)2)
				{
					goto __obf_state_193_3;
				}
				return " -= ";
			__obf_state_193_0:
				if (om == (OperationMethod)ExprUtility.Add((2018297415), (-2018297411)))
				{
					return " /= ";
				}
				return string.Empty;


		}

		public static FP Operate(FP a, FP b, OperationMethod om, FP delta)
		{
			if (om != OperationMethod.Set)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((om == (OperationMethod)(1)) ? 3 : 7);
						break;
					case 0:
						return (a) * ((b) * (delta));
					case 3:
						return (a) + ((b) * (delta));
					case 4:
						if (om == (OperationMethod)(4))
						{
							num = 1;
							break;
						}
						return a;
					case 6:
						num = ((om != (OperationMethod)3) ? 4 : 0);
						break;
					case 5:
						return (a) - ((b) * (delta));
					case 7:
						num = ((om != (OperationMethod)2) ? 6 : 5);
						break;
					case 1:
						return (a) / ((b) * (delta));
					}
				}
			}
			return b;
		}

		public static int Operate(int a, int b, OperationMethod om)
		{
			if (om == OperationMethod.Set)
			{
				return b;
			}
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((om != (OperationMethod)3) ? 6 : 3);
					break;
				case 5:
					return a - b;
				default:
					num = ((om != (OperationMethod)(1)) ? 4 : 0);
					break;
				case 2:
					return a / b;
				case 0:
					return a + b;
				case 3:
					return ExprUtility.Multiply((a), (b));
				case 6:
					if (om == (OperationMethod)(4))
					{
						num = 2;
						break;
					}
					return a;
				case 4:
					num = ((om == (OperationMethod)2) ? 5 : 1);
					break;
				}
			}
		}

		public static FP Operate(FP a, FP b, OperationMethod om)
		{
			if (om != OperationMethod.Set)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((om == (OperationMethod)(1)) ? 2 : 3);
						break;
					case 4:
						return (a) / (b);
					case 1:
						return (a) - (b);
					case 3:
						num = ((om != (OperationMethod)2) ? 6 : 1);
						break;
					case 2:
						return (a) + (b);
					case 5:
						if (om == (OperationMethod)(4))
						{
							num = 4;
							break;
						}
						return a;
					case 6:
						num = ((om == (OperationMethod)3) ? 7 : 5);
						break;
					case 7:
						return (a) * (b);
					}
				}
			}
			return b;
		}

		public static TSVector Operate(TSVector a, TSVector b, OperationMethod om, float delta = 1f)
		{
			if (om != OperationMethod.Set)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						return (a) - ((b) * ((FP)(delta)));
					case 5:
						return TSVector.Scale((a), ((b) * ((FP)(delta))));
					case 0:
						num = ((om != (OperationMethod)2) ? 7 : 3);
						break;
					default:
						num = ((om != (OperationMethod)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 2);
						break;
					case 2:
						return (a) + ((b) * ((FP)(delta)));
					case 7:
						num = ((om != (OperationMethod)3) ? 4 : 5);
						break;
					case 4:
						if (om == (OperationMethod)(4))
						{
							num = 6;
							break;
						}
						return a;
					case 6:
						b = (b) * ((FP)(delta));
						return new TSVector((a.x) / (b.x), (a.y) / (b.y), (a.z) / (b.z));
					}
				}
			}
			return b;
		}

		public static string GetCompareString(CompareMethod cm)
		{
			if (cm == CompareMethod.EqualTo)
			{
				return " == ";
			}
						goto __obf_state_194_default;
			__obf_state_194_default:
				if (cm == (CompareMethod)(1))
				{
					return " > ";
				}
				goto __obf_state_194_2;
			__obf_state_194_0:
				if (cm == (CompareMethod)(4))
				{
					return " <= ";
				}
				return string.Empty;
			__obf_state_194_2:
				if (cm != (CompareMethod)2)
				{
					goto __obf_state_194_3;
				}
				return " < ";
			__obf_state_194_3:
				if (cm == (CompareMethod)3)
				{
					return " >= ";
				}
				goto __obf_state_194_0;


		}

		public static bool Compare(FP a, FP b, CompareMethod cm, FP floatingPoint)
		{
			int num = ((cm != CompareMethod.EqualTo) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((cm == (CompareMethod)2) ? 4 : 5);
					break;
				case 9:
					return (a) <= (b);
				case 1:
					return (a) > (b);
				case 0:
					num = ((cm != (CompareMethod)ExprUtility.Add((2018297415), (-2018297411))) ? 3 : 9);
					break;
				case 4:
					return (a) < (b);
				default:
					return (TSMath.Abs(((a) - (b)))) <= (floatingPoint);
				case 7:
					return (a) >= (b);
				case 6:
					num = ((cm == (CompareMethod)(1)) ? 1 : 8);
					break;
				case 5:
					num = ((cm == (CompareMethod)3) ? 7 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				}
			}
		}

		public static bool Compare(int a, int b, CompareMethod cm)
		{
			int num = ((cm == CompareMethod.EqualTo) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((cm != (CompareMethod)ExprUtility.Add((2018297415), (-2018297411))) ? 5 : 9);
					break;
				case 4:
					num = ((cm != (CompareMethod)2) ? 8 : 6);
					break;
				case 6:
					return a < b;
				default:
					return a == b;
				case 9:
					return ((a > b) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 2:
					num = ((cm != (CompareMethod)(1)) ? 4 : 7);
					break;
				case 3:
					return ((a < b) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 8:
					num = ((cm == (CompareMethod)3) ? 3 : 0);
					break;
				case 7:
					return a > b;
				case 5:
					return (byte)(1) != 0;
				}
			}
		}
	}
}
