namespace GameDevWare.Dynamic.Expressions.CSharp
{
	public class ParseTreeNode : ILineInfo, IEnumerable<ParseTreeNode>, IEnumerable
	{
		[Flags]
		private enum TypeNameOptions
		{
			None = 0,
			Aliases = 1,
			ShortNames = 2,
			Arrays = 4,
			All = Aliases | ShortNames | Arrays
		}

		private struct ParseTreeNodes
		{
			public readonly int Count;

			private readonly ParseTreeNode item0;

			private readonly ParseTreeNode item1;

			private readonly ParseTreeNode item2;

			private readonly List<ParseTreeNode> items;

			public ParseTreeNode this[int index]
			{
				get
				{
					if (index >= Count || index < 0)
					{
						throw new ArgumentOutOfRangeException("index");
					}
					if (items != null)
					{
						return items[index];
					}
					return index switch
					{
						0 => item0, 
						1 => item1, 
						2 => item2, 
						_ => throw new ArgumentOutOfRangeException("index"), 
					};
				}
			}

			private ParseTreeNodes(ParseTreeNode item0, ParseTreeNode item1, ParseTreeNode item2)
			{
				if (item2 != null && item1 == null)
				{
					throw new ArgumentNullException("item1");
				}
				if (item1 != null && item0 == null)
				{
					throw new ArgumentNullException("item0");
				}
				this.item0 = item0;
				this.item1 = item1;
				this.item2 = item2;
				Count = ((item2 != null) ? 3 : ((item1 != null) ? 2 : ((item0 != null) ? 1 : 0)));
				items = null;
			}

			private ParseTreeNodes(List<ParseTreeNode> items)
			{
				if (items == null)
				{
					throw new ArgumentNullException("items");
				}
				item0 = (item1 = (item2 = null));
				this.items = items;
				Count = items.Count;
			}

			public static void Add(ref ParseTreeNodes nodes, ParseTreeNode node)
			{
				if (node == null)
				{
					throw new ArgumentNullException("node");
				}
				List<ParseTreeNode> list = nodes.items;
				if (list != null)
				{
					list.Add(node);
					nodes = new ParseTreeNodes(list);
					return;
				}
				switch (nodes.Count)
				{
				case 0:
					nodes = new ParseTreeNodes(node, null, null);
					break;
				case 1:
					nodes = new ParseTreeNodes(nodes.item0, node, null);
					break;
				case 2:
					nodes = new ParseTreeNodes(nodes.item0, nodes.item1, node);
					break;
				case 3:
					nodes = new ParseTreeNodes(new List<ParseTreeNode> { nodes.item0, nodes.item1, nodes.item2, node });
					break;
				default:
					throw new ArgumentOutOfRangeException("node", "Unable to add new node. Tree is full.");
				}
			}

			public static void Insert(ref ParseTreeNodes nodes, int index, ParseTreeNode node)
			{
				if (node == null)
				{
					throw new ArgumentNullException("node");
				}
				List<ParseTreeNode> list = nodes.items;
				if (list != null)
				{
					list.Insert(index, node);
					nodes = new ParseTreeNodes(list);
					return;
				}
				switch (nodes.Count)
				{
				case 0:
					nodes = new ParseTreeNodes(node, null, null);
					break;
				case 1:
					switch (index)
					{
					case 0:
						nodes = new ParseTreeNodes(node, nodes.item0, null);
						break;
					case 1:
					case 2:
						nodes = new ParseTreeNodes(nodes.item0, node, null);
						break;
					default:
						throw new ArgumentOutOfRangeException("index");
					}
					break;
				case 2:
					switch (index)
					{
					case 0:
						nodes = new ParseTreeNodes(node, nodes.item0, nodes.item1);
						break;
					case 1:
						nodes = new ParseTreeNodes(nodes.item0, node, nodes.item1);
						break;
					case 2:
						nodes = new ParseTreeNodes(nodes.item0, nodes.item1, node);
						break;
					default:
						throw new ArgumentOutOfRangeException("index");
					}
					break;
				case 3:
					list = new List<ParseTreeNode> { nodes.item0, nodes.item1, nodes.item2 };
					list.Insert(index, node);
					nodes = new ParseTreeNodes(list);
					break;
				default:
					throw new ArgumentOutOfRangeException("node", "Unable to add new node. Tree is full.");
				}
			}

			public static void RemoveAt(ref ParseTreeNodes nodes, int index)
			{
				List<ParseTreeNode> list = nodes.items;
				if (list != null)
				{
					list.RemoveAt(index);
					nodes = new ParseTreeNodes(list);
					return;
				}
				switch (index)
				{
				case 0:
					nodes = new ParseTreeNodes(nodes.item1, nodes.item2, null);
					break;
				case 1:
					nodes = new ParseTreeNodes(nodes.item0, nodes.item2, null);
					break;
				case 2:
					nodes = new ParseTreeNodes(nodes.item0, nodes.item1, null);
					break;
				default:
					throw new ArgumentOutOfRangeException("index");
				}
			}

			public static bool Remove(ref ParseTreeNodes nodes, ParseTreeNode node)
			{
				if (node == null)
				{
					throw new ArgumentNullException("node");
				}
				List<ParseTreeNode> list = nodes.items;
				if (list != null)
				{
					if (!list.Remove(node))
					{
						return false;
					}
					nodes = new ParseTreeNodes(list);
					return true;
				}
				if (nodes.item2 == node)
				{
					nodes = new ParseTreeNodes(nodes.item0, nodes.item1, null);
				}
				else if (nodes.item1 == node)
				{
					nodes = new ParseTreeNodes(nodes.item0, nodes.item2, null);
				}
				else
				{
					if (nodes.item0 != node)
					{
						return false;
					}
					nodes = new ParseTreeNodes(nodes.item1, nodes.item2, null);
				}
				return true;
			}

			public override string ToString()
			{
				int count = Count;
				return count.ToString();
			}
		}

		private static readonly Dictionary<int, string> ExpressionTypeByToken;

		private static readonly Dictionary<string, string> TypeAliases;

		private ParseTreeNodes nodes;

		public readonly TokenType Type;

		public readonly Token Lexeme;

		public readonly string Value;

		public ParseTreeNode this[int index] => nodes[index];

		public int Count => nodes.Count;

		int ILineInfo.GetLineNumber()
		{
			return Lexeme.LineNumber;
		}

		int ILineInfo.GetColumnNumber()
		{
			return Lexeme.ColumnNumber;
		}

		int ILineInfo.GetTokenLength()
		{
			return Lexeme.TokenLength;
		}

		static ParseTreeNode()
		{
			ExpressionTypeByToken = new Dictionary<int, string>
			{
				{ 34, "PropertyOrField" },
				{ 35, "PropertyOrField" },
				{ 3, "PropertyOrField" },
				{ 2, "Constant" },
				{ 1, "Constant" },
				{ 44, "Convert" },
				{ 47, "Group" },
				{ 49, "UncheckedScope" },
				{ 48, "CheckedScope" },
				{ 5, "UnaryPlus" },
				{ 7, "Negate" },
				{ 20, "Not" },
				{ 15, "Complement" },
				{ 8, "Divide" },
				{ 9, "Multiply" },
				{ 10, "Power" },
				{ 11, "Modulo" },
				{ 4, "Add" },
				{ 6, "Subtract" },
				{ 16, "LeftShift" },
				{ 17, "RightShift" },
				{ 21, "GreaterThan" },
				{ 22, "GreaterThanOrEqual" },
				{ 23, "LessThan" },
				{ 24, "LessThanOrEqual" },
				{ 28, "TypeIs" },
				{ 29, "TypeAs" },
				{ 25, "Equal" },
				{ 26, "NotEqual" },
				{ 12, "And" },
				{ 13, "Or" },
				{ 14, "ExclusiveOr" },
				{ 18, "AndAlso" },
				{ 19, "OrElse" },
				{ 32, "Coalesce" },
				{ 27, "Condition" },
				{ 42, "Invoke" },
				{ 45, "TypeOf" },
				{ 46, "Default" },
				{ 33, "New" },
				{ 38, "Index" },
				{ 41, "Lambda" }
			};
			TypeAliases = new Dictionary<string, string>
			{
				{
					"void",
					typeof(void).FullName
				},
				{
					"char",
					typeof(char).FullName
				},
				{
					"bool",
					typeof(bool).FullName
				},
				{
					"byte",
					typeof(byte).FullName
				},
				{
					"sbyte",
					typeof(sbyte).FullName
				},
				{
					"decimal",
					typeof(decimal).FullName
				},
				{
					"double",
					typeof(double).FullName
				},
				{
					"float",
					typeof(float).FullName
				},
				{
					"int",
					typeof(int).FullName
				},
				{
					"uint",
					typeof(uint).FullName
				},
				{
					"long",
					typeof(long).FullName
				},
				{
					"ulong",
					typeof(ulong).FullName
				},
				{
					"object",
					typeof(object).FullName
				},
				{
					"short",
					typeof(short).FullName
				},
				{
					"ushort",
					typeof(ushort).FullName
				},
				{
					"string",
					typeof(string).FullName
				}
			};
		}

		private ParseTreeNode(TokenType type, ParseTreeNode otherNode)
		{
			if (otherNode == null)
			{
				throw new ArgumentNullException("otherNode");
			}
			Type = type;
			Lexeme = otherNode.Lexeme;
			Value = otherNode.Value;
			nodes = otherNode.nodes;
		}

		internal ParseTreeNode(TokenType type, Token lexeme, string value)
		{
			Type = type;
			Lexeme = lexeme;
			Value = value ?? lexeme.Value;
			nodes = default;
		}

		internal ParseTreeNode(Token lexeme)
			: this(lexeme.Type, lexeme, lexeme.Value)
		{
		}

		internal void Add(ParseTreeNode node)
		{
			ParseTreeNodes.Add(ref nodes, node);
		}

		internal void Insert(int index, ParseTreeNode node)
		{
			ParseTreeNodes.Insert(ref nodes, index, node);
		}

		internal void RemoveAt(int index)
		{
			ParseTreeNodes.RemoveAt(ref nodes, index);
		}

		internal bool Remove(ParseTreeNode node)
		{
			return ParseTreeNodes.Remove(ref nodes, node);
		}

		internal ParseTreeNode ChangeType(TokenType newType)
		{
			return new ParseTreeNode(newType, this);
		}

		public SyntaxTreeNode ToSyntaxTree(bool checkedScope = true)
		{
			try
			{
				string value = null;
				if (!ExpressionTypeByToken.TryGetValue((int)Type, out value))
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_UNEXPECTEDTOKENTYPE, Type), this);
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					{ "$lineNum", Lexeme.LineNumber },
					{ "$columnNum", Lexeme.ColumnNumber },
					{ "$tokenLength", Lexeme.TokenLength },
					{ "expressionType", value }
				};
				switch (Type)
				{
				case TokenType.Resolve:
				case TokenType.NullResolve:
					Ensure(this, 2, TokenType.None, TokenType.Identifier);
					dictionary["expression"] = nodes[0].ToSyntaxTree(checkedScope);
					dictionary["propertyOrFieldName"] = nodes[1].Value;
					dictionary["arguments"] = PrepareTypeArguments(nodes[1], 0);
					dictionary["useNullPropagation"] = ((Type == TokenType.NullResolve) ? Constants.TrueObject : Constants.FalseObject);
					break;
				case TokenType.Identifier:
					if (nodes.Count == 0 && (Value == "true" || Value == "false" || Value == "null"))
					{
						dictionary["expressionType"] = ExpressionTypeByToken[2];
						dictionary["type"] = ((Value == "null") ? typeof(object).FullName : typeof(bool).FullName);
						object value2;
						if (Value == "true")
						{
							value2 = Constants.TrueObject;
						}
						else
						{
							value2 = ((Value == "false") ? Constants.FalseObject : null);
						}
						dictionary["value"] = value2;
					}
					dictionary["expression"] = null;
					dictionary["arguments"] = PrepareTypeArguments(this, 0);
					dictionary["propertyOrFieldName"] = Value;
					break;
				case TokenType.Literal:
					dictionary["type"] = ((!string.IsNullOrEmpty(Value) && Value[0] == '\'') ? typeof(char).FullName : typeof(string).FullName);
					dictionary["value"] = UnescapeAndUnquote(Value);
					break;
				case TokenType.Number:
				{
					bool flag2 = Value.IndexOf('f') >= 0;
					bool flag3 = Value.IndexOf('.') >= 0 || Value.IndexOf('d') >= 0;
					bool flag4 = Value.IndexOf('l') >= 0;
					bool flag5 = Value.IndexOf('u') >= 0;
					if (Value.IndexOf('m') >= 0)
					{
						dictionary["type"] = typeof(decimal).FullName;
					}
					else if (flag2)
					{
						dictionary["type"] = typeof(float).FullName;
					}
					else if (flag3)
					{
						dictionary["type"] = typeof(double).FullName;
					}
					else if (flag4 && !flag5)
					{
						dictionary["type"] = typeof(long).FullName;
					}
					else if (flag4)
					{
						dictionary["type"] = typeof(ulong).FullName;
					}
					else if (flag5)
					{
						dictionary["type"] = typeof(uint).FullName;
					}
					else
					{
						dictionary["type"] = typeof(int).FullName;
					}
					dictionary["value"] = Value.TrimEnd('f', 'F', 'd', 'd', 'l', 'L', 'u', 'U', 'm', 'M');
					break;
				}
				case TokenType.Convert:
					Ensure(this, 2);
					dictionary["type"] = nodes[0].ToTypeName(TypeNameOptions.All);
					dictionary["expression"] = nodes[1].ToSyntaxTree(checkedScope);
					if (checkedScope)
					{
						Dictionary<string, object> dictionary2 = dictionary;
						dictionary2["expressionType"] = dictionary2["expressionType"]?.ToString() + "Checked";
					}
					break;
				case TokenType.CheckedScope:
					Ensure(this, 1);
					dictionary["expression"] = nodes[0].ToSyntaxTree();
					break;
				case TokenType.UncheckedScope:
					Ensure(this, 1);
					dictionary["expression"] = nodes[0].ToSyntaxTree(checkedScope: false);
					break;
				case TokenType.Is:
				case TokenType.As:
					Ensure(this, 2);
					dictionary["expression"] = nodes[0].ToSyntaxTree(checkedScope);
					dictionary["type"] = nodes[1].ToTypeName(TypeNameOptions.All);
					break;
				case TokenType.Typeof:
				case TokenType.Default:
					Ensure(this, 1);
					dictionary["type"] = nodes[0].ToTypeName(TypeNameOptions.All);
					break;
				case TokenType.Plus:
				case TokenType.Minus:
				case TokenType.Compl:
				case TokenType.Not:
				case TokenType.Group:
					Ensure(this, 1);
					dictionary["expression"] = nodes[0].ToSyntaxTree(checkedScope);
					if (checkedScope && Type == TokenType.Minus)
					{
						Dictionary<string, object> dictionary2 = dictionary;
						dictionary2["expressionType"] = dictionary2["expressionType"]?.ToString() + "Checked";
					}
					break;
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
				case TokenType.Coalesce:
					Ensure(this, 2);
					dictionary["left"] = nodes[0].ToSyntaxTree(checkedScope);
					dictionary["right"] = nodes[1].ToSyntaxTree(checkedScope);
					if (checkedScope && (Type == TokenType.Add || Type == TokenType.Mul || Type == TokenType.Subtract))
					{
						Dictionary<string, object> dictionary2 = dictionary;
						dictionary2["expressionType"] = dictionary2["expressionType"]?.ToString() + "Checked";
					}
					break;
				case TokenType.Cond:
					Ensure(this, 3);
					dictionary["test"] = nodes[0].ToSyntaxTree(checkedScope);
					dictionary["ifTrue"] = nodes[1].ToSyntaxTree(checkedScope);
					dictionary["ifFalse"] = nodes[2].ToSyntaxTree(checkedScope);
					break;
				case TokenType.Lambda:
					Ensure(this, 2, TokenType.Arguments);
					dictionary["arguments"] = PrepareArguments(this, 0, checkedScope);
					dictionary["expression"] = nodes[1].ToSyntaxTree(checkedScope);
					break;
				case TokenType.Call:
				{
					Ensure(this, 1);
					bool flag = false;
					if (Value == "[" || Value == "?[")
					{
						dictionary["expressionType"] = ExpressionTypeByToken[38];
						flag = Value == "?[";
					}
					dictionary["expression"] = nodes[0].ToSyntaxTree(checkedScope);
					dictionary["arguments"] = PrepareArguments(this, 1, checkedScope);
					dictionary["useNullPropagation"] = (flag ? Constants.TrueObject : Constants.FalseObject);
					break;
				}
				case TokenType.New:
					Ensure(this, 2, TokenType.None, TokenType.Arguments);
					if (nodes[1].Value == "[")
					{
						dictionary["expressionType"] = "NewArrayBounds";
					}
					dictionary["type"] = nodes[0].ToTypeName(TypeNameOptions.All);
					dictionary["arguments"] = PrepareArguments(this, 1, checkedScope);
					break;
				default:
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEBUILDINGTREE, Type), this);
				}
				return new SyntaxTreeNode(dictionary);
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
				throw new ExpressionParserException(ex3.Message, ex3, this);
			}
		}

		private object ToTypeName(TypeNameOptions options)
		{
			bool flag = (options & TypeNameOptions.ShortNames) != 0;
			bool flag2 = (options & TypeNameOptions.Aliases) != 0;
			bool flag3 = (options & TypeNameOptions.Arrays) != 0;
			if ((Type == TokenType.Identifier && nodes.Count == 0) & flag)
			{
				string value = null;
				if (flag2 && TypeAliases.TryGetValue(Value, out value))
				{
					return value;
				}
				return Value;
			}
			if ((Type == TokenType.Call && nodes.Count == 2 && Value == "[" && nodes[1].Count == 0) & flag3)
			{
				return new ParseTreeNode(TokenType.Identifier, Lexeme, typeof(Array).Name)
				{
					new ParseTreeNode(TokenType.Arguments, Lexeme, "<") { nodes[0] }
				}.ToTypeName(TypeNameOptions.None);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "$lineNum", Lexeme.LineNumber },
				{ "$columnNum", Lexeme.ColumnNumber },
				{ "$tokenLength", Lexeme.TokenLength },
				{ "expressionType", "PropertyOrField" }
			};
			if (Type == TokenType.Resolve)
			{
				Ensure(this, 2, TokenType.None, TokenType.Identifier);
				dictionary["expression"] = nodes[0].ToTypeName(TypeNameOptions.None);
				dictionary["propertyOrFieldName"] = nodes[1].Value;
				dictionary["arguments"] = PrepareTypeArguments(nodes[1], 0);
				dictionary["useNullPropagation"] = Constants.FalseObject;
			}
			else
			{
				if (Type != TokenType.Identifier)
				{
					throw new ExpressionParserException(Resources.EXCEPTION_PARSER_TYPENAMEEXPECTED, this);
				}
				string value2 = Value;
				if (flag2 && !TypeAliases.TryGetValue(Value, out value2))
				{
					value2 = Value;
				}
				dictionary["expression"] = null;
				dictionary["propertyOrFieldName"] = value2;
				dictionary["useNullPropagation"] = Constants.FalseObject;
				dictionary["arguments"] = PrepareTypeArguments(this, 0);
			}
			return new SyntaxTreeNode(dictionary);
		}

		private static Dictionary<string, object> PrepareArguments(ParseTreeNode node, int argumentChildIndex, bool checkedScope)
		{
			Dictionary<string, object> dictionary = null;
			if (argumentChildIndex >= node.Count || node[argumentChildIndex].Count == 0)
			{
				return null;
			}
			int num = 0;
			ParseTreeNode parseTreeNode = node[argumentChildIndex];
			dictionary = new Dictionary<string, object>(parseTreeNode.Count);
			for (int i = 0; i < parseTreeNode.Count; i++)
			{
				ParseTreeNode parseTreeNode2 = parseTreeNode[i];
				if (parseTreeNode2.Type == TokenType.Colon)
				{
					Ensure(parseTreeNode2, 2, TokenType.Identifier);
					string value = parseTreeNode2[0].Value;
					dictionary[value] = parseTreeNode2[1].ToSyntaxTree(checkedScope);
				}
				else
				{
					string indexAsString = Constants.GetIndexAsString(num++);
					dictionary[indexAsString] = parseTreeNode2.ToSyntaxTree(checkedScope);
				}
			}
			return dictionary;
		}

		private static Dictionary<string, object> PrepareTypeArguments(ParseTreeNode node, int argumentChildIndex)
		{
			Dictionary<string, object> dictionary = null;
			if (argumentChildIndex >= node.Count || node[argumentChildIndex].Count == 0)
			{
				return null;
			}
			int num = 0;
			ParseTreeNode parseTreeNode = node[argumentChildIndex];
			dictionary = new Dictionary<string, object>(parseTreeNode.Count);
			for (int i = 0; i < parseTreeNode.Count; i++)
			{
				ParseTreeNode parseTreeNode2 = parseTreeNode[i];
				string indexAsString = Constants.GetIndexAsString(num++);
				dictionary[indexAsString] = parseTreeNode2.ToTypeName(TypeNameOptions.Aliases | TypeNameOptions.Arrays);
			}
			return dictionary;
		}

		private static void Ensure(ParseTreeNode node, int childCount, TokenType childType0 = TokenType.None, TokenType childType1 = TokenType.None, TokenType childType2 = TokenType.None)
		{
			if (node.Count < childCount)
			{
				throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_INVALIDCHILDCOUNTOFNODE, node.Type, node.Count, childCount), node);
			}
			int i = 0;
			for (int num = Math.Min(3, childCount); i < num; i++)
			{
				ParseTreeNode lineInfo = node[i];
				TokenType type = node[i].Type;
				if (i == 0 && childType0 != TokenType.None && childType0 != type)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_INVALIDCHILDTYPESOFNODE, node.Type, type, childType0), lineInfo);
				}
				if (i == 1 && childType1 != TokenType.None && childType1 != type)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_INVALIDCHILDTYPESOFNODE, node.Type, type, childType1), lineInfo);
				}
				if (i == 2 && childType2 != TokenType.None && childType2 != type)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_PARSER_INVALIDCHILDTYPESOFNODE, node.Type, type, childType2), lineInfo);
				}
			}
		}

		private object UnescapeAndUnquote(string value)
		{
			if (value == null)
			{
				return null;
			}
			try
			{
				return StringUtils.UnescapeAndUnquote(value);
			}
			catch (InvalidOperationException ex)
			{
				throw new ExpressionParserException(ex.Message, ex, Lexeme);
			}
		}

		private void Write(StringBuilder sb, int depth)
		{
			sb.Append(' ', depth * 4).Append(Type).Append('\'')
				.Append(Value)
				.Append('\'');
			for (int i = 0; i < nodes.Count; i++)
			{
				sb.Append("\r\n").Append(' ', depth * 4);
				nodes[i].Write(sb, depth + 1);
			}
		}

		IEnumerator<ParseTreeNode> IEnumerable<ParseTreeNode>.GetEnumerator()
		{
			for (int i = 0; i < nodes.Count; i++)
			{
				yield return nodes[i];
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Write(stringBuilder, 0);
			return stringBuilder.ToString();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ParseTreeNode>)this).GetEnumerator();
		}
	}
}
