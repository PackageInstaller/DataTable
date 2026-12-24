namespace RedSaw.CommandLineInterface
{
	public class SyntaxAnalyzer
	{
		private LexerResult lexerResult;

		private int index;

		private bool __command_latch;

		private Token[] Tokens => lexerResult.tokens;

		private string[] TokenValues => lexerResult.sourceBuffer;

		public bool HasMore => index < ((SyntaxAnalyzer)(this)).Tokens.Length;

		public Token CurrentToken => ((SyntaxAnalyzer)(this)).Tokens[index];

		public Token NextToken
		{
			get
			{
				Token[] array = ((SyntaxAnalyzer)(this)).Tokens;
				int num = index;
				index = num + (1);
				return array[num];
			}
		}

		public SyntaxTree Analyze(LexerResult lexerResult)
		{
			this.lexerResult = lexerResult;
			index = 0;
			__command_latch = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			return ((SyntaxAnalyzer)(this)).NextExpr((((byte)(1))) != 0);
		}

		private bool Match(TokenType tokenType)
		{
						goto __obf_state_9_default;
			__obf_state_9_1:
				index += ExprUtility.Xor((-2097817526), (-2097817525));
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_9_2:
				if (((SyntaxAnalyzer)(this)).CurrentToken.type == tokenType)
				{
					goto __obf_state_9_1;
				}
				goto IL_0090;
			__obf_state_9_default:
				if (((SyntaxAnalyzer)(this)).HasMore)
				{
					goto __obf_state_9_2;
				}
				goto IL_0090;
			__obf_state_9_0:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0090:
				goto __obf_state_9_0;


		}

		private bool PeekMatch(TokenType tokenType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((SyntaxAnalyzer)(this)).CurrentToken.type == tokenType;
				case 2:
					return (byte)(0) != 0;
				}
				num = ((!((SyntaxAnalyzer)(this)).HasMore) ? 2 : 1);
			}
		}

		private bool MatchId(out SyntaxTree factor)
		{
			Token token = default;
						goto __obf_state_10_default;
			__obf_state_10_2:
				if (Lexer.IsId((string)(((SyntaxAnalyzer)(this)).TokenValues[token.sourceIdx])))
				{
					goto __obf_state_10_0;
				}
				goto IL_0041;
			__obf_state_10_0:
				factor = new SyntaxTree((SyntaxTreeCode)6, ((SyntaxAnalyzer)(this)).TokenValues[token.sourceIdx]);
				index = ExprUtility.Add((index), (1));
				return (byte)(1) != 0;
			__obf_state_10_default:
				token = ((SyntaxAnalyzer)(this)).CurrentToken;
				if (token.type == (TokenType)3)
				{
					goto __obf_state_10_2;
				}
				goto IL_0041;
			__obf_state_10_3:
				{
					factor = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0041:
				goto __obf_state_10_3;


		}

		private SyntaxTree NextParameterList()
		{
			int num = 5;
			List<SyntaxTree> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((SyntaxAnalyzer)(this)).Match((TokenType)(12));
					goto IL_002d;
				case 0:
					list.Add(((SyntaxAnalyzer)(this)).NextExpr((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					if (!((SyntaxAnalyzer)(this)).Match((TokenType)(17)))
					{
						num = 2;
						break;
					}
					goto IL_0056;
				default:
					num = (((SyntaxAnalyzer)(this)).Match((TokenType)(17)) ? 1 : 6);
					break;
				case 3:
					if (((SyntaxAnalyzer)(this)).HasMore)
					{
						num = 0;
						break;
					}
					goto IL_0056;
				case 1:
					return new SyntaxTree((SyntaxTreeCode)8, string.Empty);
				case 6:
					__command_latch = (byte)(1) != 0;
					list = new List<SyntaxTree>();
					goto IL_002d;
				case 4:
					{
						__command_latch = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return new SyntaxTree((SyntaxTreeCode)8, string.Empty, list.ToArray());
					}
					IL_002d:
					num = 3;
					break;
					IL_0056:
					num = 4;
					break;
				}
			}
		}

		private SyntaxTree NextParameterList_Command()
		{
			List<SyntaxTree> list = default;
						goto __obf_state_11_default;
			__obf_state_11_default:
				__command_latch = (byte)(1) != 0;
				list = new List<SyntaxTree>();
				goto IL_0022;
			__obf_state_11_1:
				if (!((SyntaxAnalyzer)(this)).Match((TokenType)(1)))
				{
					goto __obf_state_11_3;
				}
				goto IL_002a;
			__obf_state_11_2:
				if (!((SyntaxAnalyzer)(this)).HasMore)
				{
					goto IL_002a;
				}
				goto __obf_state_11_1;
			__obf_state_11_3:
				list.Add(((SyntaxAnalyzer)(this)).NextExpr((((byte)(0))) != 0));
				goto IL_0022;
			__obf_state_11_0:
				{
					__command_latch = (byte)(0) != 0;
					return new SyntaxTree((SyntaxTreeCode)8, string.Empty, list.ToArray());
				}
			IL_0022:
				goto __obf_state_11_2;
			IL_002a:
				goto __obf_state_11_0;


		}

		private unsafe SyntaxTree NextFactor()
		{
			int num = 1;
			Token token = default;
			SyntaxTree result = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					throw new CommandSyntaxException("Missing ')' near \".." + ((LexerResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref lexerResult)))->NearInfo((token), (7)) + "\"");
				case 12:
				{
					SyntaxTree l = new SyntaxTree((SyntaxTreeCode)7, ((SyntaxAnalyzer)(this)).TokenValues[token.sourceIdx]);
					return new SyntaxTree((SyntaxTreeCode)(14), string.Empty, l, ((SyntaxAnalyzer)(this)).NextParameterList_Command());
				}
				case 10:
					return new SyntaxTree((SyntaxTreeCode)ExprUtility.Multiply((-1691519837), (0)), ((SyntaxAnalyzer)(this)).TokenValues[token.sourceIdx]);
				case 8:
					num = ((!__command_latch) ? 12 : 14);
					break;
				case 11:
					return new SyntaxTree((SyntaxTreeCode)2, "true");
				case 5:
					return new SyntaxTree((SyntaxTreeCode)3, "false");
				case 3:
				{
					SyntaxTree l2 = new SyntaxTree((SyntaxTreeCode)7, ((SyntaxAnalyzer)(this)).TokenValues[token.sourceIdx]);
					return new SyntaxTree((SyntaxTreeCode)(14), string.Empty, l2, ((SyntaxAnalyzer)(this)).NextParameterList());
				}
				case 6:
					return new SyntaxTree((SyntaxTreeCode)(11), ((SyntaxAnalyzer)(this)).TokenValues[token.sourceIdx]);
				case 14:
					return new SyntaxTree((SyntaxTreeCode)7, ((SyntaxAnalyzer)(this)).TokenValues[token.sourceIdx]);
				case 0:
					num = ((!((SyntaxAnalyzer)(this)).Match((TokenType)(16))) ? 8 : 3);
					break;
				case 16:
					return new SyntaxTree((SyntaxTreeCode)5, ((SyntaxAnalyzer)(this)).TokenValues[token.sourceIdx]);
				case 9:
					return result;
				case 4:
					return new SyntaxTree((SyntaxTreeCode)(4), "null");
				case 7:
					return new SyntaxTree((SyntaxTreeCode)(1), ((SyntaxAnalyzer)(this)).TokenValues[token.sourceIdx]);
				case 2:
				{
					SyntaxTree syntaxTree = ((SyntaxAnalyzer)(this)).NextExpr((((byte)(0))) != 0);
					if (!((SyntaxAnalyzer)(this)).Match((TokenType)(17)))
					{
						result = syntaxTree;
						num = 13;
					}
					else
					{
						result = syntaxTree;
						num = 9;
					}
					break;
				}
				default:
				{
					token = ((SyntaxAnalyzer)(this)).NextToken;
					TokenType tokenType = token.type;
					num = (tokenType - 2) switch
					{
						TokenType.TK_NONE => 6, 
						TokenType.TK_L_BRACKET => 2, 
						TokenType.TK_NULL => 7, 
						TokenType.TK_TRUE => 4, 
						TokenType.TK_STRING => 5, 
						TokenType.TK_EOF => 0, 
						TokenType.TK_INPUT => 11, 
						TokenType.TK_FALSE => 16, 
						TokenType.TK_VAR => 10, 
						_ => 15, 
					};
					break;
				}
				case 15:
					throw new CommandSyntaxException($"Unexpected token {token.type} near \"..{((LexerResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref lexerResult)))->NearInfo((token), (7))}\"");
				}
			}
		}

		private unsafe SyntaxTree NextConverter()
		{
			int num = 0;
			Token token = default;
			SyntaxTree syntaxTree = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					throw new CommandSyntaxException("Unexpected token near \".." + ((LexerResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref lexerResult)))->NearInfo((token), (7)) + "\"");
				default:
					syntaxTree = ((SyntaxAnalyzer)(this)).NextFactor();
					if (((SyntaxAnalyzer)(this)).Match((TokenType)(13)))
					{
						num = 2;
						continue;
					}
					return syntaxTree;
				case 4:
				{
					SyntaxTree r = new SyntaxTree((SyntaxTreeCode)7, ((SyntaxAnalyzer)(this)).TokenValues[token.sourceIdx]);
					return new SyntaxTree((SyntaxTreeCode)(0x7FE0CA88 ^ 2145438343), string.Empty, syntaxTree, r);
				}
				case 1:
					if (token.type != (TokenType)3)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					token = ((SyntaxAnalyzer)(this)).NextToken;
					if (token.type != (TokenType)(4))
					{
						num = 1;
						continue;
					}
					break;
				}
				num = 4;
			}
		}

		private unsafe SyntaxTree NextAccess()
		{
			int num = 11;
			SyntaxTree syntaxTree = default;
			SyntaxTree r2 = default;
			SyntaxTree r = default;
			int startIdx = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					syntaxTree = new SyntaxTree((SyntaxTreeCode)13, string.Empty, syntaxTree, r2);
					goto IL_010b;
				case 3:
					num = (((SyntaxAnalyzer)(this)).MatchId(out *(SyntaxTree*)((UIntPtr)(&r))) ? 0 : 9);
					continue;
				case 0:
					num = ((!((SyntaxAnalyzer)(this)).Match((TokenType)(16))) ? 7 : 6);
					continue;
				case 8:
					r2 = ((SyntaxAnalyzer)(this)).NextExpr((((byte)(0))) != 0);
					num = ((!((SyntaxAnalyzer)(this)).Match((TokenType)(0x7FE0CA88 ^ 2145438343))) ? 10 : 1);
					continue;
				default:
					syntaxTree = ((SyntaxAnalyzer)(this)).NextConverter();
					goto IL_010b;
				case 10:
					throw new CommandSyntaxException("Missing ']' near \".." + ((LexerResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref lexerResult)))->NearInfo((startIdx), (((SyntaxAnalyzer)(this)).CurrentToken.endIdx)) + "\"");
				case 9:
					throw new CommandSyntaxException("Unexpected token near \".." + ((LexerResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref lexerResult)))->NearInfo((startIdx), (((SyntaxAnalyzer)(this)).CurrentToken.endIdx)) + "\"");
				case 4:
					startIdx = ((SyntaxAnalyzer)(this)).CurrentToken.startIdx;
					num = (((SyntaxAnalyzer)(this)).Match((TokenType)(ExprUtility.Multiply((-1698596379), (-1555418321)))) ? 3 : 5);
					continue;
				case 5:
					if (((SyntaxAnalyzer)(this)).Match((TokenType)(14)))
					{
						num = 8;
						continue;
					}
					break;
				case 7:
					syntaxTree = new SyntaxTree((SyntaxTreeCode)16, string.Empty, syntaxTree, r);
					goto IL_010b;
				case 2:
					if (((SyntaxAnalyzer)(this)).HasMore)
					{
						num = 4;
						continue;
					}
					break;
				case 6:
					{
						SyntaxTree l = new SyntaxTree((SyntaxTreeCode)16, string.Empty, syntaxTree, r);
						syntaxTree = new SyntaxTree((SyntaxTreeCode)ExprUtility.Add((1343776737), (-1343776723)), string.Empty, l, ((SyntaxAnalyzer)(this)).NextParameterList());
						goto IL_010b;
					}
					IL_010b:
					num = 2;
					continue;
				}
				break;
			}
			return syntaxTree;
		}

		public unsafe SyntaxTree NextExpr(bool isRoot = false)
		{
			int num = 0;
			SyntaxTree syntaxTree2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					syntaxTree2 = ((SyntaxAnalyzer)(this)).NextAccess();
					if (((SyntaxAnalyzer)(this)).HasMore)
					{
						num = 3;
						break;
					}
					goto IL_028f;
				case 4:
					return new SyntaxTree((SyntaxTreeCode)ExprUtility.Xor((-2121671537), (-2121671549)), string.Empty, syntaxTree2, ((SyntaxAnalyzer)(this)).NextExpr((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
				case 8:
					throw new CommandSyntaxException($"Unexpected token {((SyntaxAnalyzer)(this)).CurrentToken.type} near \"..{((LexerResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref lexerResult)))->NearInfo((((SyntaxAnalyzer)(this)).CurrentToken), (7))}\"");
				case 7:
				{
					SyntaxTree syntaxTree3 = ((SyntaxAnalyzer)(this)).NextExpr((((byte)(0))) != 0);
					int opcode2 = 9;
					string empty2 = string.Empty;
					SyntaxTree[] array2 = new SyntaxTree[3];
					array2[0] = syntaxTree2.children[0];
					array2[1] = syntaxTree2.children[1];
					array2[2] = syntaxTree3;
					return new SyntaxTree((SyntaxTreeCode)opcode2, empty2, array2);
				}
				case 6:
					num = ((syntaxTree2.opcode != (SyntaxTreeCode)16) ? 5 : 2);
					break;
				case 2:
				{
					SyntaxTree syntaxTree = ((SyntaxAnalyzer)(this)).NextExpr((((byte)(0))) != 0);
					int opcode = ExprUtility.Add((-201418147), (201418157));
					string empty = string.Empty;
					SyntaxTree[] array = new SyntaxTree[3];
					array[0] = syntaxTree2.children[0];
					array[1] = syntaxTree2.children[1];
					array[2] = syntaxTree;
					return new SyntaxTree((SyntaxTreeCode)opcode, empty, array);
				}
				case 5:
					num = ((syntaxTree2.opcode != (SyntaxTreeCode)13) ? 4 : 7);
					break;
				case 1:
					if (((SyntaxAnalyzer)(this)).Match((TokenType)(10)))
					{
						num = 6;
						break;
					}
					if (isRoot)
					{
						num = 8;
						break;
					}
					return syntaxTree2;
				case 3:
					{
						if (!((SyntaxAnalyzer)(this)).PeekMatch((TokenType)(1)))
						{
							num = 1;
							break;
						}
						goto IL_028f;
					}
					IL_028f:
					return syntaxTree2;
				}
			}
		}
	}
}
