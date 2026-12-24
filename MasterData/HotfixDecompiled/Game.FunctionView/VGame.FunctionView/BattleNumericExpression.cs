namespace VGame.FunctionView
{
	internal sealed class BattleNumericExpression
	{
		private enum Op
		{
			Constant,
			Reference,
			Negate,
			Add,
			Subtract,
			Multiply,
			Divide
		}

		private readonly struct Instruction
		{
			internal readonly Op Operation;

			internal readonly FP Value;

			internal readonly string Address;

			internal readonly int Position;

			internal readonly int Length;

			internal Instruction(Op operation, int position, int length, FP value = default(FP), string address = null)
			{
				Operation = operation;
				Position = position;
				Length = length;
				Value = value;
				Address = address;
			}
		}

		private sealed class ParseFailure : Exception
		{
			internal readonly BattleTextReplaceError Error;

			internal ParseFailure(BattleTextReplaceError error)
			{
				Error = error;
			}
		}

		private sealed class Parser
		{
			private readonly string _source;

			private readonly int _offset;

			private readonly List<Instruction> _code = new List<Instruction>();

			private int _position;

			internal Parser(string source, int offset)
			{
				_source = source;
				_offset = offset;
			}

			internal Instruction[] Compile()
			{
								goto __obf_state_379_default;
				__obf_state_379_default:
					((BattleNumericExpression.Parser)(this)).Expression((0));
					((BattleNumericExpression.Parser)(this)).Space();
					if (_position != _source.Length)
					{
						goto __obf_state_379_2;
					}
					goto IL_0050;
				__obf_state_379_2:
					((BattleNumericExpression.Parser)(this)).Fail((string)("公式含有不支持的符号或多余内容。"), (_position), (BattleTextErrorCode)(11));
					goto IL_0050;
				__obf_state_379_1:
					{
						return _code.ToArray();
					}
				IL_0050:
					goto __obf_state_379_1;


			}

			private void Expression(int depth)
			{
				int num = 0;
				int position = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)ExprUtility.Multiply((-2142949513), (1299177083))))))
						{
							num = 2;
							break;
						}
						return;
					case 2:
						((BattleNumericExpression.Parser)(this)).Product((depth));
						((BattleNumericExpression.Parser)(this)).Emit((BattleNumericExpression.Op)(4), (position), (1), (default), (string)(null));
						goto IL_00c4;
					case 4:
						((BattleNumericExpression.Parser)(this)).Product((depth));
						((BattleNumericExpression.Parser)(this)).Emit((BattleNumericExpression.Op)(3), (position), (1), (default), (string)(null));
						goto IL_00c4;
					default:
						((BattleNumericExpression.Parser)(this)).Product((depth));
						goto IL_00c4;
					case 1:
						{
							((BattleNumericExpression.Parser)(this)).Space();
							position = _position;
							num = ((!((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)ExprUtility.Xor((-239410172), (-239410129)))))) ? 3 : 4);
							break;
						}
						IL_00c4:
						num = 1;
						break;
					}
				}
			}

			private void Product(int depth)
			{
				int num = 3;
				int position = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						((BattleNumericExpression.Parser)(this)).Space();
						position = _position;
						num = ((!((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)(42))))) ? 4 : 2);
						break;
					case 1:
						((BattleNumericExpression.Parser)(this)).Operand((depth));
						((BattleNumericExpression.Parser)(this)).Emit((BattleNumericExpression.Op)(6), (position), (ExprUtility.Xor((-2097817526), (-2097817525))), (default), (string)(null));
						goto IL_0111;
					case 4:
						if (((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)47))))
						{
							num = 1;
							break;
						}
						return;
					case 2:
						((BattleNumericExpression.Parser)(this)).Operand((depth));
						((BattleNumericExpression.Parser)(this)).Emit((BattleNumericExpression.Op)(5), (position), (ExprUtility.Xor((-2097817526), (-2097817525))), (default), (string)(null));
						goto IL_0111;
					default:
						{
							((BattleNumericExpression.Parser)(this)).Operand((depth));
							goto IL_0111;
						}
						IL_0111:
						num = 0;
						break;
					}
				}
			}

			private void Operand(int depth)
			{
				int position = default;
				object obj = default;
				decimal result = default;
				FP fP = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					default:
						((BattleNumericExpression.Parser)(this)).Space();
						position = _position;
						if (depth >= 16)
						{
							num = 7;
							continue;
						}
						goto IL_0414;
					case 21:
						((BattleNumericExpression.Parser)(this)).Fail((string)("公式常量超出数值范围。"), (position), (BattleTextErrorCode)(ExprUtility.Add((-201418147), (201418157))));
						goto IL_04f6;
					case 1:
						obj2 = _source.Substring(position, _position - position);
						if ((string)obj2 == ".")
						{
							obj = obj2;
							num = 16;
							continue;
						}
						goto IL_04e8;
					case 6:
						if (!BattleNumericExpression.Parser.Digit((char)((_source[_position]))))
						{
							goto IL_03d3;
						}
						num = 5;
						continue;
					case 17:
						num = ((!((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)(40))))) ? 15 : 4);
						continue;
					case 7:
						((BattleNumericExpression.Parser)(this)).Fail((string)("公式嵌套深度超出限制。"), (position), (BattleTextErrorCode)(11));
						goto IL_0414;
					case 20:
						if (_position < _source.Length)
						{
							num = 0;
							continue;
						}
						goto IL_009c;
					case 10:
						if (((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)ExprUtility.Xor((-1358065151), (-1358065105))))))
						{
							goto IL_038d;
						}
						goto IL_03d3;
					case 18:
						((BattleNumericExpression.Parser)(this)).Operand((depth + (1)));
						((BattleNumericExpression.Parser)(this)).Emit((BattleNumericExpression.Op)(2), (position), (ExprUtility.Xor((-2097817526), (-2097817525))), (default), (string)(null));
						return;
					case 19:
						if (_position < _source.Length)
						{
							num = 6;
							continue;
						}
						goto IL_03d3;
					case 0:
						if (!BattleNumericExpression.Parser.Digit((char)((_source[_position]))))
						{
							goto IL_009c;
						}
						num = 2;
						continue;
					case 15:
						if (_position < _source.Length)
						{
							num = 12;
							continue;
						}
						goto IL_0884;
					case 8:
						((BattleNumericExpression.Parser)(this)).Fail((string)("公式缺少右括号。"), (_position), (BattleTextErrorCode)(11));
						return;
					case 14:
						num = (((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)ExprUtility.Xor((-239410172), (-239410129))))) ? 3 : 22);
						continue;
					case 2:
						_position = ExprUtility.Add((_position), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0239;
					case 5:
						_position += 1;
						goto IL_038d;
					case 9:
						if (_source[_position] == (46))
						{
							goto IL_0239;
						}
						goto IL_0884;
					case 16:
						obj2 = obj;
						((BattleNumericExpression.Parser)(this)).Fail((string)("小数必须含有数字。"), (position), (BattleTextErrorCode)(ExprUtility.Multiply((-1698596379), (-1555418321))));
						goto IL_04e8;
					case 12:
						if (!BattleNumericExpression.Parser.Digit((char)((_source[_position]))))
						{
							num = 9;
							continue;
						}
						goto IL_0239;
					case 11:
						if (!decimal.TryParse((string)obj, (NumberStyles)32, CultureInfo.InvariantCulture, out result))
						{
							num = 21;
							continue;
						}
						goto IL_04f6;
					case 3:
						((BattleNumericExpression.Parser)(this)).Operand((depth + (1)));
						return;
					case 4:
						((BattleNumericExpression.Parser)(this)).Expression((depth + (1)));
						((BattleNumericExpression.Parser)(this)).Space();
						if (((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)(41)))))
						{
							return;
						}
						num = 8;
						continue;
					case 22:
						{
							num = ((!((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)ExprUtility.Multiply((-2142949513), (1299177083)))))) ? 17 : 18);
							continue;
						}
						IL_009c:
						num = 10;
						continue;
						IL_04f6:
						fP = default;
						try
						{
							fP = 0 switch
							{
								_ => BattleNumericExpression.ToFixedPoint((result)), 
							};
						}
						catch (OverflowException)
						{
							switch (0)
							{
							default:
								((BattleNumericExpression.Parser)(this)).Fail((string)("公式常量超出 FP 有限范围。"), (position), (BattleTextErrorCode)(10));
								break;
							}
						}
						num = 21;
						break;
						IL_0239:
						num = 20;
						continue;
						IL_03d3:
						num = 1;
						continue;
						IL_0414:
						num = 14;
						continue;
						IL_0884:
						num = 17;
						break;
						IL_038d:
						num = 19;
						continue;
						IL_04e8:
						obj = obj2;
						num = 11;
						continue;
					}
					break;
				}
				int position2 = default;
				string text3 = default;
				string text2 = default;
				int num5 = default;
								goto __obf_state_380_13;
				__obf_state_380_20:
					if (((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)ExprUtility.Add((878968331), (-878968291))))))
					{
						goto __obf_state_380_5;
					}
					goto IL_08a8;
				__obf_state_380_8:
					position2 = _position;
					goto IL_07b3;
				__obf_state_380_3:
					if (!BattleNumericExpression.Parser.IdentifierStart((char)((_source[_position]))))
					{
						goto IL_06d7;
					}
					goto IL_08c9;
				__obf_state_380_10:
					if (BattleNumericExpression.Parser.Digit((char)((_source[_position]))))
					{
						goto IL_0707;
					}
					goto IL_0890;
				__obf_state_380_default:
					((BattleNumericExpression.Parser)(this)).Emit((BattleNumericExpression.Op)(0), (position), (_position - position), (fP), (string)(null));
					return;
				__obf_state_380_22:
					_position += 1;
					goto IL_063f;
				__obf_state_380_11:
					text3 = _source.Substring(position2, ExprUtility.Subtract((_position), (position2)));
					if (((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)34))))
					{
						goto __obf_state_380_0;
					}
					goto IL_0633;
				__obf_state_380_17:
					if (_position < _source.Length)
					{
						goto __obf_state_380_3;
					}
					goto IL_06d7;
				__obf_state_380_6:
					((BattleNumericExpression.Parser)(this)).Fail((string)("此处需要数值、参数名、ref(\"地址\") 或括号表达式。"), (position), (BattleTextErrorCode)(11));
					goto IL_08c9;
				__obf_state_380_13:
					((BattleNumericExpression.Parser)(this)).Fail((string)("ref 地址不支持转义或控制字符。"), (_position), (BattleTextErrorCode)(11));
					goto IL_061b;
				__obf_state_380_12:
					if (!char.IsControl(_source[_position]))
					{
						goto IL_061b;
					}
					goto IL_0713;
				__obf_state_380_2:
					((BattleNumericExpression.Parser)(this)).Fail((string)("ref 地址必须使用英文双引号。"), (_position), (BattleTextErrorCode)(11));
					goto IL_06ef;
				__obf_state_380_15:
					{
						int num6 = 1;
						int num7 = position;
						int num8 = ExprUtility.Subtract((_position), (position));
						string text = text3;
						((BattleNumericExpression.Parser)(this)).Emit((BattleNumericExpression.Op)(num6), (num7), (num8), (default), (string)(text));
						return;
					}
				__obf_state_380_23:
					if (_position < _source.Length)
					{
						goto __obf_state_380_26;
					}
					goto IL_0890;
				__obf_state_380_7:
					if (_source[_position] != 34)
					{
						goto __obf_state_380_16;
					}
					goto IL_0627;
				__obf_state_380_4:
					_position += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_063f;
				__obf_state_380_18:
					text2 = _source.Substring(position, _position - position);
					num5 = ExprUtility.Subtract((_position), (position));
					((BattleNumericExpression.Parser)(this)).Space();
					if (text2 == "ref")
					{
						goto __obf_state_380_20;
					}
					goto IL_08a8;
				__obf_state_380_0:
					if (string.IsNullOrWhiteSpace(text3))
					{
						goto IL_0633;
					}
					goto IL_0748;
				__obf_state_380_26:
					if (!BattleNumericExpression.Parser.IdentifierStart((char)((_source[_position]))))
					{
						goto __obf_state_380_10;
					}
					goto IL_0707;
				__obf_state_380_14:
					((BattleNumericExpression.Parser)(this)).Space();
					if (!((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)(41)))))
					{
						goto __obf_state_380_19;
					}
					goto IL_08d5;
				__obf_state_380_9:
					((BattleNumericExpression.Parser)(this)).Fail((string)("ref 需要完整的非空地址。"), (position2), (BattleTextErrorCode)(11));
					goto IL_0748;
				__obf_state_380_5:
					((BattleNumericExpression.Parser)(this)).Space();
					if (!((BattleNumericExpression.Parser)(this)).Take((char)(((ushort)34))))
					{
						goto __obf_state_380_2;
					}
					goto IL_06ef;
				__obf_state_380_1:
					if (_position < _source.Length)
					{
						goto __obf_state_380_7;
					}
					goto IL_0627;
				__obf_state_380_16:
					if (_source[_position] != 92)
					{
						goto __obf_state_380_12;
					}
					goto IL_0713;
				__obf_state_380_19:
					((BattleNumericExpression.Parser)(this)).Fail((string)("ref 只接受一个地址参数。"), (_position), (BattleTextErrorCode)(11));
					goto IL_08d5;
				__obf_state_380_25:
					_position += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_07b3;
				__obf_state_380_24:
					{
						int num2 = 1;
						int num3 = position;
						int num4 = num5;
						string text = text2;
						((BattleNumericExpression.Parser)(this)).Emit((BattleNumericExpression.Op)(num2), (num3), (num4), (default), (string)(text));
						return;
					}
				IL_0890:
					goto __obf_state_380_18;
				IL_0707:
					goto __obf_state_380_22;
				IL_08d5:
					goto __obf_state_380_15;
				IL_06d7:
					goto __obf_state_380_6;
				IL_0748:
					goto __obf_state_380_14;
				IL_08c9:
					goto __obf_state_380_4;
				IL_0627:
					goto __obf_state_380_11;
				IL_07b3:
					goto __obf_state_380_1;
				IL_06ef:
					goto __obf_state_380_8;
				IL_0713:
					goto __obf_state_380_13;
				IL_061b:
					goto __obf_state_380_25;
				IL_08a8:
					goto __obf_state_380_24;
				IL_0633:
					goto __obf_state_380_9;
				IL_063f:
					goto __obf_state_380_23;


			}

			private void Emit(Op operation, int position, int length, FP value = default(FP), string address = null)
			{
								goto __obf_state_381_default;
				__obf_state_381_1:
					((BattleNumericExpression.Parser)(this)).Fail((string)("公式运算量超出限制。"), (position), (BattleTextErrorCode)(11));
					goto IL_001a;
				__obf_state_381_default:
					if (_code.Count >= 256)
					{
						goto __obf_state_381_1;
					}
					goto IL_001a;
				__obf_state_381_0:
					{
						_code.Add(new Instruction(operation, _offset + position, length, value, address));
						return;
					}
				IL_001a:
					goto __obf_state_381_0;


			}

			private void Fail(string message, int position, BattleTextErrorCode code = BattleTextErrorCode.InvalidExpression)
			{
				throw new ParseFailure(new BattleTextReplaceError(code, message, _offset + position, Math.Min(ExprUtility.Xor((-2097817526), (-2097817525)), _source.Length - position)));
			}

			private void Space()
			{
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (_position < _source.Length)
							{
								num = 2;
								continue;
							}
							return;
						case 2:
							if (char.IsWhiteSpace(_source[_position]))
							{
								num = 1;
								continue;
							}
							return;
						}
						break;
					}
					_position += 1;
				}
			}

			private bool Take(char c)
			{
								goto __obf_state_382_default;
				__obf_state_382_default:
					if (_position < _source.Length)
					{
						goto __obf_state_382_0;
					}
					goto IL_0065;
				__obf_state_382_2:
					return (byte)(0) != 0;
				__obf_state_382_0:
					if (_source[_position] != c)
					{
						goto IL_0065;
					}
					goto __obf_state_382_3;
				__obf_state_382_3:
					{
						_position = ExprUtility.Add((_position), (ExprUtility.Xor((-2097817526), (-2097817525))));
						return (byte)(1) != 0;
					}
				IL_0065:
					goto __obf_state_382_2;


			}

			private static bool Digit(char c)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((c > 57) ? 1 : 0) == 0;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((c >= (2107430259 ^ 0x7D9CD543)) ? 2 : 1);
				}
			}

			private static bool IdentifierStart(char c)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return char.IsLetter(c);
					case 1:
						return (byte)(1) != 0;
					}
					num = ((c == 95) ? 1 : 2);
				}
			}
		}

		internal const int MaxInstructions = 256;

		internal const int MaxDepth = 16;

		private readonly Instruction[] _instructions;

		private BattleNumericExpression(Instruction[] instructions)
		{
			_instructions = instructions;
		}

		internal static bool TryCompile(string source, int offset, out BattleNumericExpression expression, out BattleTextReplaceError error)
		{
			switch (0)
			{
			default:
				expression = null;
				error = null;
				try
				{
					switch (0)
					{
					default:
						expression = new BattleNumericExpression(((BattleNumericExpression.Parser)(new Parser(source, offset))).Compile());
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
				catch (ParseFailure parseFailure)
				{
					switch (0)
					{
					default:
					{
						ParseFailure parseFailure2 = parseFailure;
						error = parseFailure2.Error;
						return (byte)(0) != 0;
					}
					}
				}
			}
		}

		internal unsafe bool TryEvaluate(IBattleTextArgs args, out BattleTextValue value, out BattleTextReplaceError error)
		{
			int num = 1;
			FP[] array2 = default;
			int num4 = default;
			Instruction[] instructions = default;
			int num2 = default;
			decimal num6 = default;
			decimal num8 = default;
			BattleTextValueResult battleTextValueResult = default;
			decimal num7 = default;
			BattleTextValueResult battleTextValueResult2 = default;
			FP fP = default;
			FP fP3 = default;
			FP fP2 = default;
			FP fP6 = default;
			FP fP4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					value = default;
					error = null;
					array2 = new FP[_instructions.Length];
					num4 = ExprUtility.Multiply((-1691519837), (0));
					instructions = _instructions;
					num2 = 0;
					goto IL_06b8;
				case 0:
					{
						Instruction instruction = instructions[num2];
						try
						{
							num = 7;
							while (true)
							{
								FP fP9;
								BattleTextValue battleTextValue;
								FP fP8;
								BattleTextValueResult battleTextValueResult3;
								switch (num)
								{
								case 8:
									if (instruction.Operation != (Op)(1))
									{
										num = 23;
									}
									else
									{
										num = ((args == null) ? 17 : 12);
									}
									continue;
								case 29:
								{
									BattleNumericExpression.CheckRange((num6));
									Op operation = instruction.Operation;
									num = (operation - 2) switch
									{
										Op.Reference => 3, 
										Op.Constant => 2, 
										Op.Add => 28, 
										Op.Negate => 4, 
										_ => 15, 
									};
									continue;
								}
								case 20:
									num6 = -num8;
									goto IL_027b;
								case 14:
									error = BattleNumericExpression.Error((instruction), (BattleTextErrorCode)((int)((BattleTextValueResult*)((nint)(&battleTextValueResult)))->ErrorCode), (string)(((BattleTextValueResult*)((nint)(&battleTextValueResult)))->Message));
									return (byte)(0) != 0;
								case 19:
									fP9 = array2[num4 = ExprUtility.Subtract((num4), (1))];
									goto IL_0612;
								case 5:
									num6 = num7 / num8;
									goto IL_027b;
								case 6:
									battleTextValueResult = battleTextValueResult2;
									num = (((BattleTextValueResult*)((nint)(&battleTextValueResult)))->Success ? 22 : 14);
									continue;
								case 4:
									fP = (fP3) - (fP2);
									goto IL_0389;
								case 2:
									fP = -(fP2);
									goto IL_0389;
								case 11:
									num6 = num7 + num8;
									goto IL_027b;
								case 1:
									num6 = num7 * num8;
									goto IL_027b;
								case 21:
								{
									FP[] array4 = array2;
									int num9 = num4;
									num4 = num9 + (1);
									array4[num9] = instruction.Value;
									break;
								}
								case 25:
								{
									num7 = ((FP*)((nint)(&fP3)))->AsDecimal();
									num8 = ((FP*)((nint)(&fP2)))->AsDecimal();
									Op operation = instruction.Operation;
									num = (operation - 2) switch
									{
										Op.Reference => 11, 
										Op.Add => 1, 
										Op.Constant => 20, 
										Op.Negate => 18, 
										_ => 5, 
									};
									continue;
								}
								case 23:
									fP2 = array2[num4 -= 1];
									if (instruction.Operation != (Op)2)
									{
										num = 19;
										continue;
									}
									fP9 = FP.Zero;
									goto IL_0612;
								case 27:
									battleTextValue = ((BattleTextValueResult*)((nint)(&battleTextValueResult)))->Value;
									fP8 = BattleNumericExpression.ToFixedPoint((((BattleTextValue*)((nint)(&battleTextValue)))->Number));
									goto IL_0604;
								case 22:
									battleTextValue = ((BattleTextValueResult*)((nint)(&battleTextValueResult)))->Value;
									num = ((((BattleTextValue*)((nint)(&battleTextValue)))->Kind != (BattleTextValueKind)(1)) ? 10 : 24);
									continue;
								default:
									num = ((instruction.Operation != Op.Constant) ? 8 : 21);
									continue;
								case 18:
									num6 = num7 - num8;
									goto IL_027b;
								case 12:
									battleTextValueResult3 = ((IBattleTextArgs)(args)).Read((string)(instruction.Address));
									goto IL_05f6;
								case 17:
									battleTextValueResult3 = BattleTextValueResult.Fail((BattleTextErrorCode)(2), (string)("未提供描述 args。"));
									goto IL_05f6;
								case 24:
								{
									battleTextValue = ((BattleTextValueResult*)((nint)(&battleTextValueResult)))->Value;
									FP? fP7 = ((BattleTextValue*)((nint)(&battleTextValue)))->FixedPoint;
									if (!fP7.HasValue)
									{
										num = 27;
										continue;
									}
									fP8 = fP7.GetValueOrDefault();
									goto IL_0604;
								}
								case 10:
									error = BattleNumericExpression.Error((instruction), (BattleTextErrorCode)(7), (string)("公式只能引用数值参数。"));
									return (byte)(0) != 0;
								case 28:
									fP = (fP3) * (fP2);
									goto IL_0389;
								case 9:
								{
									FP fP5 = fP6;
									BattleNumericExpression.CheckFinite((fP5));
									FP[] array3 = array2;
									int num5 = num4;
									num4 = num5 + (1);
									array3[num5] = fP5;
									break;
								}
								case 3:
									fP = (fP3) + (fP2);
									goto IL_0389;
								case 13:
									fP3 = fP4;
									if (instruction.Operation == (Op)6)
									{
										num = 0;
										continue;
									}
									goto IL_05c6;
								case 15:
									fP = (fP3) / (fP2);
									goto IL_0389;
								case 16:
									error = BattleNumericExpression.Error((instruction), (BattleTextErrorCode)(12), (string)("公式除数为零（含转换为 FP 后的零）。"));
									return (byte)(0) != 0;
								case 0:
									if ((fP2) == (FP.Zero))
									{
										num = 16;
										continue;
									}
									goto IL_05c6;
								case 26:
									{
										BattleNumericExpression.CheckFinite((fP));
										FP[] array = array2;
										int num3 = num4;
										num4 = num3 + (1);
										array[num3] = fP;
										break;
									}
									IL_0389:
									num = 26;
									continue;
									IL_05c6:
									num = 25;
									continue;
									IL_05f6:
									battleTextValueResult2 = battleTextValueResult3;
									num = 6;
									continue;
									IL_0612:
									fP4 = fP9;
									num = 13;
									continue;
									IL_0604:
									fP6 = fP8;
									num = 9;
									continue;
									IL_027b:
									num = 29;
									continue;
								}
								break;
							}
						}
						catch (OverflowException)
						{
							switch (0)
							{
							default:
								error = BattleNumericExpression.Error((instruction), (BattleTextErrorCode)(10), (string)("公式数值或中间结果超出 FP 有限范围。"));
								return (byte)(0) != 0;
							}
						}
						num = 1;
						goto IL_06a3;
					}
					IL_06c1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_06b8;
					IL_06b8:
					num = 2;
					goto IL_06a3;
					IL_06a3:
					while (true)
					{
						switch (num)
						{
						case 2:
							if (num2 >= instructions.Length)
							{
								goto IL_0725;
							}
							goto end_IL_06a3;
						case 0:
							value = BattleTextValue.FromFixedPoint((array2[0]), (string)(null));
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						goto IL_06c1;
						IL_0725:
						num = 0;
						continue;
						end_IL_06a3:
						break;
					}
					num = 0;
					break;
				}
			}
		}

		private unsafe static void CheckRange(decimal value)
		{
			int num = 1;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 0:
					fP = FP.MaxValue;
					if (value > ((FP*)((nint)(&fP)))->AsDecimal())
					{
						goto IL_001e;
					}
					return;
				default:
					{
						fP = FP.MinValue;
						if (!(value < ((FP*)((nint)(&fP)))->AsDecimal()))
						{
							break;
						}
						goto IL_001e;
					}
					IL_001e:
					throw new OverflowException();
				}
				num = 0;
			}
		}

		private static void CheckFinite(FP value)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(value) < (FP.MinValue))
					{
						break;
					}
					goto IL_001e;
				case 1:
					{
						if ((value) > (FP.MaxValue))
						{
							goto IL_001e;
						}
						return;
					}
					IL_001e:
					throw new OverflowException();
				}
				num = 1;
			}
		}

		private static FP ToFixedPoint(decimal value)
		{
			BattleNumericExpression.CheckRange((value));
			FP fP = (FP)(value);
			BattleNumericExpression.CheckFinite((fP));
			return fP;
		}

		private static BattleTextReplaceError Error(Instruction instruction, BattleTextErrorCode code, string message)
		{
			return new BattleTextReplaceError(code, message, instruction.Position, instruction.Length, instruction.Address);
		}
	}
}
