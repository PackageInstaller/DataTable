namespace GameDevWare.Dynamic.Expressions.CSharp
{
	public class Parser
	{
		private static readonly Dictionary<int, int> UnaryReplacement;

		private static readonly Dictionary<int, int> TokenPrecedence;

		private static readonly TokenType[] CondTerm;

		private static readonly TokenType[] NewTerm;

		private static readonly TokenType[] GenArgTerm;

		private static readonly TokenType[] DefaultTerm;

		private static readonly TokenType[] NullableTerm;

		private readonly List<Token> tokens;

		private readonly Stack<ParseTreeNode> stack;

		static Parser()
		{
			CondTerm = new TokenType[1] { TokenType.Colon };
			NewTerm = new TokenType[1] { TokenType.Call };
			GenArgTerm = new TokenType[3]
			{
				TokenType.Comma,
				TokenType.Gt,
				TokenType.Rshift
			};
			DefaultTerm = new TokenType[3]
			{
				TokenType.Comma,
				TokenType.Rparen,
				TokenType.Rbracket
			};
			NullableTerm = new TokenType[4]
			{
				TokenType.Comma,
				TokenType.Rparen,
				TokenType.Gt,
				TokenType.Rshift
			};
			UnaryReplacement = new Dictionary<int, int>
			{
				{ 4, 5 },
				{ 6, 7 }
			};
			TokenPrecedence = new Dictionary<int, int>();
			TokenType[][] array = new TokenType[16][]
			{
				new TokenType[5]
				{
					TokenType.Resolve,
					TokenType.NullResolve,
					TokenType.Call,
					TokenType.Typeof,
					TokenType.Default
				},
				new TokenType[1] { TokenType.New },
				new TokenType[5]
				{
					TokenType.Plus,
					TokenType.Minus,
					TokenType.Not,
					TokenType.Compl,
					TokenType.Convert
				},
				new TokenType[4]
				{
					TokenType.Div,
					TokenType.Mul,
					TokenType.Pow,
					TokenType.Mod
				},
				new TokenType[2]
				{
					TokenType.Add,
					TokenType.Subtract
				},
				new TokenType[2]
				{
					TokenType.Lshift,
					TokenType.Rshift
				},
				new TokenType[6]
				{
					TokenType.Gt,
					TokenType.Gte,
					TokenType.Lt,
					TokenType.Lte,
					TokenType.Is,
					TokenType.As
				},
				new TokenType[2]
				{
					TokenType.Eq,
					TokenType.Neq
				},
				new TokenType[1] { TokenType.And },
				new TokenType[1] { TokenType.Xor },
				new TokenType[1] { TokenType.Or },
				new TokenType[1] { TokenType.AndAlso },
				new TokenType[1] { TokenType.OrElse },
				new TokenType[1] { TokenType.Coalesce },
				new TokenType[1] { TokenType.Cond },
				new TokenType[2]
				{
					TokenType.Colon,
					TokenType.Lambda
				}
			};
			for (int i = 0; i < array.Length; i++)
			{
				TokenType[] array2 = array[i];
				foreach (TokenType key in array2)
				{
					TokenPrecedence.Add((int)key, i);
				}
			}
		}

		private Parser(IEnumerable<Token> tokens)
		{
			if (tokens == null)
			{
				throw new ArgumentNullException("tokens");
			}
			this.tokens = new List<Token>((tokens as List<Token>) ?? new List<Token>(tokens));
			stack = new Stack<ParseTreeNode>();
		}

		public static ParseTreeNode Parse(IEnumerable<Token> tokens)
		{
			if (tokens == null)
			{
				throw new ArgumentNullException("tokens");
			}
			Parser parser = new Parser(tokens);
			parser.Expression();
			if (parser.stack.Count == 0)
			{
				throw new ExpressionParserException(Resources.EXCEPTION_PARSER_EXPRESSIONISEMPTY, (ILineInfo)null);
			}
			return parser.stack.Pop();
		}

		private bool Expression(TokenType @operator = TokenType.None, TokenType[] terminator = null)
		{
			int num = 0;
			bool result = false;
			while (tokens.Count > 0)
			{
				Token token = tokens.Dequeue();
				try
				{
					if (num == 0 && UnaryReplacement.ContainsKey((int)token.Type))
					{
						token = new Token((TokenType)UnaryReplacement[(int)token.Type], token.Value, token.LineNumber, token.ColumnNumber, token.TokenLength);
					}
					if ((token.Type == TokenType.Lparen && num > 0) || token.Type == TokenType.Lbracket || token.Type == TokenType.NullIndex)
					{
						Token item = new Token(TokenType.Call, token.Value, token.LineNumber, token.ColumnNumber, token.TokenLength);
						token = new Token(TokenType.Arguments, token.Value, token.LineNumber, token.ColumnNumber, token.TokenLength);
						tokens.Insert(0, token);
						tokens.Insert(0, item);
						continue;
					}
					if (terminator != null && Array.IndexOf(terminator, token.Type) >= 0)
					{
						tokens.Insert(0, token);
						break;
					}
					ParseTreeNode node = new ParseTreeNode(token);
					switch (token.Type)
					{
					case TokenType.Number:
					case TokenType.Literal:
					case TokenType.Identifier:
						stack.Push(node);
						result = true;
						break;
					case TokenType.Plus:
					case TokenType.Minus:
					case TokenType.Compl:
					case TokenType.Not:
					case TokenType.Convert:
						stack.Push(node);
						if (!Expression(node.Type, terminator))
						{
							throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_OPREQUIRESOPERAND, token.Type), token);
						}
						CombineUnary(node.Lexeme);
						result = true;
						break;
					case TokenType.New:
					{
						stack.Push(node);
						if (!Expression(node.Type, UnionTerminators(terminator, NewTerm)))
						{
							throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_OPREQUIRESOPERAND, token.Type), token);
						}
						CombineUnary(node.Lexeme);
						CheckAndConsumeToken(TokenType.Call);
						ParseTreeNode parseTreeNode = new ParseTreeNode(tokens.Dequeue());
						stack.Push(parseTreeNode);
						while (Expression(parseTreeNode.Type, DefaultTerm))
						{
							CombineUnary(parseTreeNode.Lexeme);
							if (tokens.Count == 0 || tokens[0].Type != TokenType.Comma)
							{
								break;
							}
							CheckAndConsumeToken(TokenType.Comma);
						}
						CheckAndConsumeToken(TokenType.Rparen, TokenType.Rbracket);
						CombineUnary(parseTreeNode.Lexeme);
						result = true;
						break;
					}
					case TokenType.Add:
					case TokenType.Subtract:
					case TokenType.Div:
					case TokenType.Mul:
					case TokenType.Pow:
					case TokenType.Mod:
					case TokenType.And:
					case TokenType.Or:
					case TokenType.Xor:
					case TokenType.Lshift:
					case TokenType.Rshift:
					case TokenType.AndAlso:
					case TokenType.OrElse:
					case TokenType.Gt:
					case TokenType.Gte:
					case TokenType.Lt:
					case TokenType.Lte:
					case TokenType.Eq:
					case TokenType.Neq:
					case TokenType.Is:
					case TokenType.As:
					case TokenType.Colon:
					case TokenType.Comma:
					case TokenType.Coalesce:
					case TokenType.Resolve:
					case TokenType.NullResolve:
					case TokenType.Lambda:
					case TokenType.Call:
						if (token.Type == TokenType.Lt && GenericArguments(token))
						{
							result = true;
							continue;
						}
						if (@operator != TokenType.None && ComputePrecedence(node.Type, @operator) <= 0)
						{
							tokens.Insert(0, token);
							return result;
						}
						stack.Push(node);
						if (!Expression(node.Type, terminator))
						{
							throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_OPREQUIRESSECONDOPERAND, token.Type), token);
						}
						CombineBinary(node.Lexeme);
						if (token.Type == TokenType.Call && node.Count == 2 && node[0].Type == TokenType.Identifier && (string.Equals(node[0].Value, "unchecked", StringComparison.Ordinal) || string.Equals(node[0].Value, "checked", StringComparison.Ordinal) || string.Equals(node[0].Value, "typeof", StringComparison.Ordinal) || string.Equals(node[0].Value, "default", StringComparison.Ordinal)) && node[1].Count == 1)
						{
							TokenType newType;
							if (string.Equals(node[0].Value, "unchecked", StringComparison.Ordinal))
							{
								newType = TokenType.UncheckedScope;
							}
							else if (string.Equals(node[0].Value, "checked", StringComparison.Ordinal))
							{
								newType = TokenType.CheckedScope;
							}
							else if (string.Equals(node[0].Value, "typeof", StringComparison.Ordinal))
							{
								newType = TokenType.Typeof;
							}
							else
							{
								newType = (string.Equals(node[0].Value, "default", StringComparison.Ordinal) ? TokenType.Default : TokenType.Call);
							}
							ParseTreeNode item2 = node[1].ChangeType(newType);
							stack.Pop();
							stack.Push(item2);
						}
						else if (token.Type == TokenType.Lambda)
						{
							ParseTreeNode parseTreeNode2 = stack.Pop();
							ParseTreeNode parseTreeNode3 = parseTreeNode2[0];
							switch (parseTreeNode3.Type)
							{
							case TokenType.Identifier:
							{
								parseTreeNode2.RemoveAt(0);
								ParseTreeNode parseTreeNode4 = new ParseTreeNode(TokenType.Arguments, parseTreeNode3.Lexeme, "(");
								parseTreeNode4.Add(parseTreeNode3);
								parseTreeNode2.Insert(0, parseTreeNode4);
								break;
							}
							case TokenType.Convert:
							case TokenType.Group:
							{
								ParseTreeNode node2 = parseTreeNode3.ChangeType(TokenType.Arguments);
								parseTreeNode2.RemoveAt(0);
								parseTreeNode2.Insert(0, node2);
								break;
							}
							default:
								throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_UNEXPECTEDTOKEN, token), token);
							}
							stack.Push(parseTreeNode2);
						}
						result = true;
						break;
					case TokenType.Cond:
						if (@operator != TokenType.None && ComputePrecedence(node.Type, @operator) <= 0)
						{
							tokens.Insert(0, token);
							return result;
						}
						if (NullableType(token))
						{
							result = true;
							continue;
						}
						stack.Push(node);
						if (FindCondClosingToken() < 0)
						{
							throw new ExpressionParserException(Resources.EXCEPTION_PARSER_COLONISEXPRECTED, token);
						}
						Expression(TokenType.None, CondTerm);
						CheckAndConsumeToken(TokenType.Colon);
						Expression(TokenType.None, UnionTerminators(DefaultTerm, terminator).ToArray());
						CombineTernary(node.Lexeme);
						result = true;
						break;
					case TokenType.Lparen:
					case TokenType.Lbracket:
					case TokenType.NullIndex:
					case TokenType.Arguments:
						if (token.Type == TokenType.Lparen)
						{
							node = node.ChangeType(TokenType.Group);
						}
						stack.Push(node);
						while (Expression(node.Type, DefaultTerm))
						{
							CombineUnary(node.Lexeme);
							if (tokens.Count == 0 || tokens[0].Type != TokenType.Comma)
							{
								break;
							}
							CheckAndConsumeToken(TokenType.Comma);
						}
						CheckAndConsumeToken(TokenType.Rparen, TokenType.Rbracket);
						if (token.Type == TokenType.Lparen && num == 0 && node.Count == 1 && (node[0].Type == TokenType.Identifier || node[0].Type == TokenType.Resolve) && Expression(TokenType.Convert, terminator) && stack.Any((ParseTreeNode n) => n == node))
						{
							CombineUnary(node.Lexeme);
							stack.Pop();
							stack.Push(node.ChangeType(TokenType.Convert));
						}
						result = true;
						break;
					default:
						throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_UNEXPECTEDTOKEN, token), token);
					}
					num++;
				}
				catch (ExpressionParserException)
				{
					throw;
				}
				catch (ThreadAbortException)
				{
					throw;
				}
				catch (Exception ex3)
				{
					throw new ExpressionParserException(ex3.Message, ex3, token);
				}
			}
			return result;
		}

		private bool GenericArguments(Token currentToken)
		{
			if (stack.Count == 0 || stack.Peek().Type != TokenType.Identifier)
			{
				return false;
			}
			if (FindGenericArgClosingToken() < 0)
			{
				return false;
			}
			ParseTreeNode parseTreeNode = new ParseTreeNode(TokenType.Arguments, currentToken, currentToken.Value);
			stack.Push(parseTreeNode);
			Token token = default;
			do
			{
				bool flag = false;
				while (Expression(parseTreeNode.Type, GenArgTerm))
				{
					flag = true;
					CombineUnary(currentToken);
					if (tokens.Count == 0 || tokens[0].Type != TokenType.Comma)
					{
						break;
					}
					CheckAndConsumeToken(TokenType.Comma);
					flag = false;
				}
				token = tokens.Dequeue();
				if (token.Type == TokenType.Rshift)
				{
					tokens.Insert(0, new Token(TokenType.Gt, ">", token.LineNumber, token.ColumnNumber + 1, token.TokenLength - 1));
				}
				else if (token.Type != TokenType.Comma && token.Type != TokenType.Gt)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEOTHEREXPECTED, TokenType.Gt), token);
				}
				if (!flag)
				{
					stack.Push(new ParseTreeNode(TokenType.Identifier, token, string.Empty));
					CombineUnary(currentToken);
				}
			}
			while (token.Type != TokenType.Gt && token.Type != TokenType.Rshift);
			CombineUnary(currentToken);
			return true;
		}

		private bool NullableType(Token currentToken)
		{
			if (stack.Count == 0)
			{
				return false;
			}
			ParseTreeNode parseTreeNode = stack.Peek();
			if ((parseTreeNode.Type != TokenType.Identifier && parseTreeNode.Type != TokenType.Resolve) || (tokens.Count != 0 && Array.IndexOf(NullableTerm, tokens[0].Type) < 0))
			{
				return false;
			}
			ParseTreeNode node = stack.Pop();
			ParseTreeNode parseTreeNode2 = new ParseTreeNode(TokenType.Arguments, currentToken, "<");
			ParseTreeNode parseTreeNode3 = new ParseTreeNode(TokenType.Identifier, currentToken, typeof(Nullable).Name);
			parseTreeNode2.Add(node);
			parseTreeNode3.Add(parseTreeNode2);
			stack.Push(parseTreeNode3);
			return true;
		}

		private int FindCondClosingToken()
		{
			int result = -1;
			for (int i = 0; i < tokens.Count; i++)
			{
				if (tokens[i].Type == TokenType.Colon)
				{
					result = i + 1;
				}
				else if (tokens[i].Type == TokenType.Comma)
				{
					break;
				}
			}
			return result;
		}

		private int FindGenericArgClosingToken()
		{
			int num = 0;
			for (int i = 0; i < tokens.Count; i++)
			{
				switch (tokens[i].Type)
				{
				case TokenType.Gt:
					num--;
					if (num < 0)
					{
						return i;
					}
					break;
				case TokenType.Rshift:
					num -= 2;
					if (num < 0)
					{
						return i;
					}
					break;
				case TokenType.Lt:
					num++;
					break;
				default:
					return -1;
				case TokenType.Identifier:
				case TokenType.Cond:
				case TokenType.Comma:
				case TokenType.Resolve:
					break;
				}
			}
			return -1;
		}

		private void CheckAndConsumeToken(TokenType expectedType1, TokenType expectedType2 = TokenType.None)
		{
			Token token = ((tokens.Count > 0) ? tokens.Dequeue() : default(Token));
			TokenType type = token.Type;
			if (type == TokenType.None || (type != expectedType1 && type != expectedType2))
			{
				string arg = ((expectedType2 != TokenType.None) ? (expectedType1.ToString() + ", " + expectedType2) : expectedType1.ToString());
				throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEOTHEREXPECTED, arg), token);
			}
		}

		private void CombineUnary(Token op)
		{
			if (stack.Count < 2)
			{
				throw new ExpressionParserException(Resources.EXCEPTION_PARSER_UNARYOPREQOPERAND, op);
			}
			ParseTreeNode node = stack.Pop();
			ParseTreeNode parseTreeNode = stack.Pop();
			parseTreeNode.Add(node);
			stack.Push(parseTreeNode);
		}

		private void CombineBinary(Token op)
		{
			if (stack.Count < 3)
			{
				throw new ExpressionParserException(Resources.EXCEPTION_PARSER_BINARYOPREQOPERAND, op);
			}
			ParseTreeNode node = stack.Pop();
			ParseTreeNode parseTreeNode = stack.Pop();
			ParseTreeNode node2 = stack.Pop();
			parseTreeNode.Add(node2);
			parseTreeNode.Add(node);
			stack.Push(parseTreeNode);
		}

		private void CombineTernary(Token op)
		{
			if (stack.Count < 4)
			{
				throw new ExpressionParserException(Resources.EXCEPTION_PARSER_TERNARYOPREQOPERAND, op);
			}
			ParseTreeNode node = stack.Pop();
			ParseTreeNode node2 = stack.Pop();
			ParseTreeNode parseTreeNode = stack.Pop();
			ParseTreeNode node3 = stack.Pop();
			parseTreeNode.Add(node3);
			parseTreeNode.Add(node2);
			parseTreeNode.Add(node);
			stack.Push(parseTreeNode);
		}

		private static TokenType[] UnionTerminators(TokenType[] first, TokenType[] second)
		{
			if (first == null)
			{
				return second;
			}
			if (second == null)
			{
				return first;
			}
			if (first == second)
			{
				return first;
			}
			int num = 0;
			TokenType[] array = second;
			foreach (TokenType value in array)
			{
				num += ((Array.IndexOf(first, value) >= 0) ? 1 : 0);
			}
			if (num == second.Length)
			{
				return first;
			}
			int num2 = 0;
			array = first;
			foreach (TokenType value2 in array)
			{
				num2 += ((Array.IndexOf(second, value2) >= 0) ? 1 : 0);
			}
			if (num2 == first.Length)
			{
				return second;
			}
			TokenType[] array2 = new TokenType[first.Length + second.Length];
			first.CopyTo(array2, 0);
			second.CopyTo(array2, first.Length);
			return array2;
		}

		private int ComputePrecedence(TokenType tokenType1, TokenType tokenType2)
		{
			int value = 0;
			if (!TokenPrecedence.TryGetValue((int)tokenType1, out value))
			{
				value = int.MaxValue;
			}
			int value2 = 0;
			if (!TokenPrecedence.TryGetValue((int)tokenType2, out value2))
			{
				value2 = int.MaxValue;
			}
			return value2.CompareTo(value);
		}
	}
}
