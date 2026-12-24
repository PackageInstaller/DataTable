namespace RedSaw.CommandLineInterface
{
	internal static class DefaultTypeParserDefination
	{
		public static Dictionary<System.Type, ValueParser> DefaultTypeParser => new Dictionary<System.Type, ValueParser>
		{
			{
				typeof(int),
				TryParseInt
			},
			{
				typeof(float),
				TryParseFloat
			},
			{
				typeof(double),
				TryParseDouble
			},
			{
				typeof(bool),
				TryParseBool
			},
			{
				typeof(string),
				TryParseString
			},
			{
				typeof(char),
				TryParseChar
			},
			{
				typeof(byte),
				TryParseByte
			},
			{
				typeof(sbyte),
				TryParseSByte
			},
			{
				typeof(short),
				TryParseShort
			},
			{
				typeof(ushort),
				TryParseUShort
			},
			{
				typeof(uint),
				TryParseUInt
			},
			{
				typeof(long),
				TryParseLong
			},
			{
				typeof(ulong),
				TryParseULong
			},
			{
				typeof(decimal),
				TryParseDecimal
			}
		};

		public static Dictionary<string, System.Type> DefaultTypeAlias => new Dictionary<string, System.Type>
		{
			{
				"int",
				typeof(int)
			},
			{
				"float",
				typeof(float)
			},
			{
				"double",
				typeof(double)
			},
			{
				"bool",
				typeof(bool)
			},
			{
				"string",
				typeof(string)
			},
			{
				"char",
				typeof(char)
			},
			{
				"byte",
				typeof(byte)
			},
			{
				"sbyte",
				typeof(sbyte)
			},
			{
				"short",
				typeof(short)
			},
			{
				"ushort",
				typeof(ushort)
			},
			{
				"uint",
				typeof(uint)
			},
			{
				"long",
				typeof(long)
			},
			{
				"ulong",
				typeof(ulong)
			},
			{
				"decimal",
				typeof(decimal)
			}
		};

		private static bool TryParseInt(string input, out object result)
		{
			int num = 0;
			int result2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					result = result2;
					return (byte)(1) != 0;
				default:
					num = ((!int.TryParse(input, out result2)) ? 2 : 1);
					break;
				case 2:
					result = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryParseFloat(string input, out object result)
		{
			int num = 1;
			float result2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					result = result2;
					return (byte)(1) != 0;
				default:
					num = ((!float.TryParse(input, out result2)) ? 0 : 2);
					break;
				case 0:
					result = null;
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryParseDouble(string input, out object result)
		{
			int num = 0;
			double result2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (double.TryParse(input, out result2) ? 2 : 1);
					break;
				case 2:
					result = result2;
					return (byte)(1) != 0;
				case 1:
					result = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryParseBool(string input, out object result)
		{
			int num = 1;
			bool result2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					result = result2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = (bool.TryParse(input, out result2) ? 2 : 0);
					break;
				case 0:
					result = null;
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryParseString(string input, out object result)
		{
			result = input;
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		private static bool TryParseChar(string input, out object result)
		{
			int num = 1;
			char result2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (char.TryParse(input, out result2) ? 0 : 2);
					break;
				case 0:
					result = result2;
					return (byte)(1) != 0;
				case 2:
					result = null;
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryParseByte(string input, out object result)
		{
			int num = 2;
			byte result2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					result = result2;
					return (byte)(1) != 0;
				default:
					num = ((!byte.TryParse(input, out result2)) ? 1 : 0);
					break;
				case 1:
					result = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryParseSByte(string input, out object result)
		{
			int num = 0;
			sbyte result2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (sbyte.TryParse(input, out result2) ? 2 : 1);
					break;
				case 2:
					result = result2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					result = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryParseShort(string input, out object result)
		{
			int num = 1;
			short result2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!short.TryParse(input, out result2)) ? 0 : 2);
					break;
				case 2:
					result = result2;
					return (byte)(1) != 0;
				case 0:
					result = null;
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryParseUShort(string input, out object result)
		{
			int num = 0;
			ushort result2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					result = result2;
					return (byte)(1) != 0;
				default:
					num = (ushort.TryParse(input, out result2) ? 2 : 1);
					break;
				case 1:
					result = null;
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryParseUInt(string input, out object result)
		{
			int num = 1;
			uint result2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!uint.TryParse(input, out result2)) ? 2 : 0);
					break;
				case 0:
					result = result2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					result = null;
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryParseLong(string input, out object result)
		{
			int num = 2;
			long result2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					result = result2;
					return (byte)(1) != 0;
				default:
					num = ((!long.TryParse(input, out result2)) ? 1 : 0);
					break;
				case 1:
					result = null;
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryParseULong(string input, out object result)
		{
			int num = 2;
			ulong result2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					result = result2;
					return (byte)(1) != 0;
				default:
					num = (ulong.TryParse(input, out result2) ? 1 : 0);
					break;
				case 0:
					result = null;
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryParseDecimal(string input, out object result)
		{
			int num = 2;
			decimal result2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!decimal.TryParse(input, out result2)) ? 0 : 1);
					break;
				case 1:
					result = result2;
					return (byte)(1) != 0;
				case 0:
					result = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}
	}
}
