namespace RedSaw.CommandLineInterface
{
	public class CommandSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StackCallable, Suggestion> <>9__21_1;

			public static Func<<>f__AnonymousType0<StackCallable, float>, float> <>9__21_5;

			public static Func<<>f__AnonymousType0<StackCallable, float>, Suggestion> <>9__21_6;

			public static Func<<>f__AnonymousType0<StackProperty, float>, float> <>9__22_3;

			public static Func<<>f__AnonymousType0<StackProperty, float>, Suggestion> <>9__22_4;

			public static Func<<>f__AnonymousType0<MemberInfo, float>, float> <>9__23_2;

			public static Func<<>f__AnonymousType0<MemberInfo, float>, Suggestion> <>9__23_3;

			internal Suggestion <QueryCommands>b__21_1(StackCallable s)
			{
				Command command = (Command)s;
				return new Suggestion(((StackCallable)(command)).Name, command.description, command.tag, command.methodInfo);
			}

			internal float <QueryCommands>b__21_5(<>f__AnonymousType0<StackCallable, float> s)
			{
				return ((<>f__AnonymousType0<StackCallable, float>)(s)).score;
			}

			internal Suggestion <QueryCommands>b__21_6(<>f__AnonymousType0<StackCallable, float> s)
			{
				Command command = (Command)((<>f__AnonymousType0<StackCallable, float>)(s)).value;
				return new Suggestion(((StackCallable)(command)).Name, command.description, command.tag, command.methodInfo);
			}

			internal float <QueryVariable>b__22_3(<>f__AnonymousType0<StackProperty, float> s)
			{
				return ((<>f__AnonymousType0<StackProperty, float>)(s)).score;
			}

			internal Suggestion <QueryVariable>b__22_4(<>f__AnonymousType0<StackProperty, float> s)
			{
				return new Suggestion(((StackProperty)(((<>f__AnonymousType0<StackProperty, float>)(s)).value)).Name, ((<>f__AnonymousType0<StackProperty, float>)(s)).value.description);
			}

			internal float <QueryType>b__23_2(<>f__AnonymousType0<MemberInfo, float> s)
			{
				return ((<>f__AnonymousType0<MemberInfo, float>)(s)).score;
			}

			internal Suggestion <QueryType>b__23_3(<>f__AnonymousType0<MemberInfo, float> s)
			{
				return new Suggestion(((<>f__AnonymousType0<MemberInfo, float>)(s)).value.Name, ((MemberInfo)(((<>f__AnonymousType0<MemberInfo, float>)(s)).value)).GetMemberTypeName());
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public string query;

			public string tag;

			public Func<string, string, float> scoreFunc;

			public CommandSystem <>4__this;

			internal bool <QueryCommands>b__0(StackCallable s)
			{
				int num = 1;
				Command command = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return command.tag == query;
					case 2:
						return (byte)(0) != 0;
					}
					command = s as Command;
					num = ((command != null) ? 0 : 2);
				}
			}

			internal bool <QueryCommands>b__2(StackCallable s)
			{
				int num = 1;
				Command command = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Command)(command)).CompareTag((string)(tag));
					case 0:
						return (byte)(0) != 0;
					}
					command = s as Command;
					num = ((command == null) ? 0 : 2);
				}
			}

			internal <>f__AnonymousType0<StackCallable, float> <QueryCommands>b__3(StackCallable s)
			{
				return new
				{
					value = s,
					score = scoreFunc(query, ((StackCallable)(s)).Name)
				};
			}

			internal bool <QueryCommands>b__4(<>f__AnonymousType0<StackCallable, float> s)
			{
				return ((<>f__AnonymousType0<StackCallable, float>)(s)).score > <>4__this.scoreThresholdCommand;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			public string tag;

			public Func<string, string, float> scoreFunc;

			public string query;

			public CommandSystem <>4__this;

			internal bool <QueryVariable>b__0(StackProperty s)
			{
				return ((StackProperty)(s)).CompareTag((string)(tag));
			}

			internal <>f__AnonymousType0<StackProperty, float> <QueryVariable>b__1(StackProperty s)
			{
				return new
				{
					value = s,
					score = scoreFunc(query, ((StackProperty)(s)).Name)
				};
			}

			internal bool <QueryVariable>b__2(<>f__AnonymousType0<StackProperty, float> s)
			{
				return ((<>f__AnonymousType0<StackProperty, float>)(s)).score > <>4__this.scoreThresholdVariable;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			public Func<string, string, float> scoreFunc;

			public string query;

			public CommandSystem <>4__this;

			internal <>f__AnonymousType0<MemberInfo, float> <QueryType>b__0(MemberInfo s)
			{
				return new
				{
					value = s,
					score = scoreFunc(query, s.Name)
				};
			}

			internal bool <QueryType>b__1(<>f__AnonymousType0<MemberInfo, float> s)
			{
				return ((<>f__AnonymousType0<MemberInfo, float>)(s)).score > <>4__this.scoreThresholdType;
			}
		}

		private readonly Lexer lexer;

		private readonly SyntaxAnalyzer syntaxAnalyzer;

		private readonly float scoreThresholdCommand;

		private readonly float scoreThresholdVariable;

		private readonly float scoreThresholdType;

		private readonly QueryCache<Suggestion> QC_command;

		private readonly QueryCache<Suggestion> QC_variable;

		private readonly QueryCache<Suggestion> QC_type;

		private readonly VirtualMachine vm;

		private readonly CharAutomaton charAutomaton;

		private string lastQueryStr;

		public CommandSystem(float scoreThresholdCommand = 0f, float scoreThresholdVariable = 0.1f, float scoreThresholdType = 0.1f, int typeReflectionQueryCache = 20, int commandQueryCacheCapacity = 20, int variableQueryCacheCapacity = 20, bool IgnoreInvalidSetBehaviour = true, bool ReceiveValueFromNonStringType = true, bool TreatVoidAsNull = true)
		{
			switch (0)
			{
			default:
			{
				lastQueryStr = string.Empty;
				base..ctor();
				lexer = new Lexer();
				syntaxAnalyzer = new SyntaxAnalyzer();
				vm = new VirtualMachine(IgnoreInvalidSetBehaviour, ReceiveValueFromNonStringType, TreatVoidAsNull);
				charAutomaton = new CharAutomaton(vm.GetPropertyType, vm.GetCallableType);
				this.scoreThresholdCommand = Math.Clamp(scoreThresholdCommand, 1913848805, 1908845755);
				this.scoreThresholdVariable = Math.Clamp(scoreThresholdVariable, 1913848805, 1908845755);
				this.scoreThresholdType = Math.Clamp(scoreThresholdType, 1913848805, 1908845755);
				QC_command = new QueryCache<Suggestion>(commandQueryCacheCapacity);
				QC_variable = new QueryCache<Suggestion>(variableQueryCacheCapacity);
				QC_type = new QueryCache<Suggestion>(typeReflectionQueryCache);
				using IEnumerator<(ValueParser, System.Type, string)> enumerator = CommandCreator.CollectValueParsers<CommandValueParserAttribute>().GetEnumerator();
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						}
						break;
					}
					(ValueParser, System.Type, string) current = enumerator.Current;
					((VirtualMachine)(vm)).RegisterValueParser((System.Type)(current.Item2), (ValueParser)(current.Item1), (string)(current.Item3));
				}
			}
			}
		}

		public void RegisterCommand(Command command)
		{
			((VirtualMachine)(vm)).RegisterCallable((StackCallable)(command), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void RegisterProperty(StackProperty property)
		{
			((VirtualMachine)(vm)).RegisterProperty((StackProperty)(property), (((byte)(1))) != 0);
		}

		public void RegisterValueParser(System.Type type, ValueParser parser, string alias = null)
		{
			((VirtualMachine)(vm)).RegisterValueParser((System.Type)(type), (ValueParser)(parser), (string)(alias));
		}

		public void RegisterValueParser<TType>(ValueParser parser, string alias = null)
		{
			((VirtualMachine)(vm)).RegisterValueParser((System.Type)(typeof(TType)), (ValueParser)(parser), (string)(alias));
		}

		public object GetLocalVariable(string name)
		{
			return ((VirtualMachine)(vm)).GetLocalVariable((string)(name));
		}

		public void SetLocalVariable(string name, object value)
		{
			((VirtualMachine)(vm)).SetLocalVariable((string)(name), (value));
		}

		public Suggestion[] GetCurrentSuggestions(string currentText, int count, Func<string, string, float> scoreFunc)
		{
			int num = 3;
			SuggestionQuery suggestionQuery = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((CommandSystem)(this)).QueryType((string)(suggestionQuery.queryStr), (System.Type)(suggestionQuery.queryType), (count), (Func<string, string, float>)(scoreFunc));
				case 1:
					return ((CommandSystem)(this)).QueryVariable((string)(suggestionQuery.queryStr), (count), (Func<string, string, float>)(scoreFunc), (string)(null));
				case 2:
					return ((CommandSystem)(this)).QueryCommands((string)(suggestionQuery.queryStr), (count), (Func<string, string, float>)(scoreFunc), (string)(null));
				}
				suggestionQuery = ((CharAutomaton)(charAutomaton)).Input((string)(currentText));
				lastQueryStr = suggestionQuery.queryStr;
				SuggestionType suggestionType = suggestionQuery.suggestionType;
				switch (suggestionType - (1))
				{
				case SuggestionType.None:
					num = 1;
					break;
				default:
					return Array.Empty<Suggestion>();
				case SuggestionType.Variable:
					num = 0;
					break;
				case SuggestionType.Member:
					num = 2;
					break;
				}
			}
		}

		public string TakeSuggestion(string currentInput, string primary)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Concat((string)(currentInput), (string)(primary));
				default:
					num = ((lastQueryStr == string.Empty) ? 1 : 0);
					break;
				case 0:
				{
					int length = lastQueryStr.Length;
					return ZString.Concat((string)(currentInput.Substring(0, ExprUtility.Subtract((currentInput.Length), (length)))), (string)(primary));
				}
				}
			}
		}

		public Exception Execute(string commandInput, out object executeResult)
		{
			try
			{
				StackCallable stackCallable = default;
								goto __obf_state_4_default;
				__obf_state_4_1:
					commandInput = ((StackCallable)(stackCallable)).TransInputTxt((string)(commandInput));
					goto IL_0055;
				__obf_state_4_default:
					stackCallable = ((VirtualMachine)(vm)).GetCallable((string)(commandInput));
					if (stackCallable != null)
					{
						goto __obf_state_4_1;
					}
					goto IL_0055;
				__obf_state_4_0:
					{
						LexerResult lexerResult = ((Lexer)(lexer)).Parse((string)(commandInput));
						SyntaxTree syntaxTree = ((SyntaxAnalyzer)(syntaxAnalyzer)).Analyze((lexerResult));
						executeResult = ((VirtualMachine)(vm)).ExecuteRoot((SyntaxTree)(syntaxTree));
						return null;
					}
				IL_0055:
					goto __obf_state_4_0;


			}
			catch (CommandSystemException result)
			{
				switch (0)
				{
				default:
					executeResult = null;
					return result;
				}
			}
			catch (Exception ex)
			{
				int num = 1;
				Exception ex3 = default;
				Exception result2 = default;
				while (true)
				{
					Exception ex2;
					switch (num)
					{
					default:
						ex3 = ex;
						executeResult = null;
						ex2 = ex3.InnerException;
						if (ex2 == null)
						{
							result2 = ex2;
							num = 0;
							break;
						}
						goto IL_0113;
					case 0:
						ex2 = ex3;
						goto IL_0113;
					case 2:
						{
							return result2;
						}
						IL_0113:
						result2 = ex2;
						num = 2;
						break;
					}
				}
			}
		}

		public unsafe Suggestion[] QueryCommands(string query, int count, Func<string, string, float> scoreFunc, string tag = null)
		{
			int num = 6;
			string text2 = default;
			object obj2 = default;
			Suggestion[] array = default;
			<>c__DisplayClass21_0 obj = default;
			IEnumerable<StackCallable> enumerable = default;
			IEnumerable<StackCallable> enumerable7 = default;
			Func<StackCallable, Suggestion> func = default;
			IEnumerable<<>f__AnonymousType0<StackCallable, float>> enumerable5 = default;
			Func<<>f__AnonymousType0<StackCallable, float>, Suggestion> func5 = default;
			IEnumerable<<>f__AnonymousType0<StackCallable, float>> enumerable3 = default;
			Func<<>f__AnonymousType0<StackCallable, float>, float> func3 = default;
			while (true)
			{
				string text;
				IEnumerable<StackCallable> enumerable6;
				Func<StackCallable, Suggestion> func6;
				IEnumerable<<>f__AnonymousType0<StackCallable, float>> enumerable4;
				Func<<>f__AnonymousType0<StackCallable, float>, Suggestion> func4;
				IEnumerable<<>f__AnonymousType0<StackCallable, float>> enumerable2;
				Func<<>f__AnonymousType0<StackCallable, float>, float> func2;
				switch (num)
				{
				case 10:
					text = string.Empty;
					goto IL_02e9;
				case 5:
					text2 = (string)obj2;
					if (!((QueryCache<Suggestion>)(QC_command)).GetCache((string)(text2), out *(Suggestion[]*)((UIntPtr)(&array))))
					{
						num = 4;
						continue;
					}
					return array;
				default:
					obj = new <>c__DisplayClass21_0();
					obj.query = query;
					obj.tag = tag;
					obj.scoreFunc = scoreFunc;
					obj.<>4__this = this;
					if (obj.query == null)
					{
						num = 8;
						continue;
					}
					goto IL_00b2;
				case 0:
					text = ZString.Concat((string)(obj.query), (string)(":"), (string)(obj.tag));
					if (text == null)
					{
						obj2 = text;
						num = 10;
						continue;
					}
					goto IL_02e9;
				case 14:
					enumerable6 = enumerable;
					func6 = (<>c.<>9__21_1 = (StackCallable s) =>
					{
						Command command = (Command)s;
						return new Suggestion(((StackCallable)(command)).Name, command.description, command.tag, command.methodInfo);
					});
					goto IL_0307;
				case 4:
					enumerable7 = ((IEnumerable<StackCallable>)(((VirtualMachine)(vm)).AllCallables)).Where((Func<StackCallable, bool>)(new Func<StackCallable, bool>(obj.<QueryCommands>b__0)));
					num = ((((IEnumerable<StackCallable>)(enumerable7)).Count() > 0) ? 11 : 7);
					continue;
				case 11:
					enumerable6 = enumerable7;
					func6 = <>c.<>9__21_1;
					if (func6 == null)
					{
						func = func6;
						enumerable = enumerable6;
						num = 14;
						continue;
					}
					goto IL_0307;
				case 9:
					array = ((IEnumerable<Suggestion>)(((IEnumerable<<>f__AnonymousType0<StackCallable, float>>)(enumerable5)).Select((Func<<>f__AnonymousType0<StackCallable, float>, Suggestion>)(func5)))).ToArray();
					if (((IEnumerable<Suggestion>)(array)).Count() > 0)
					{
						num = 12;
						continue;
					}
					break;
				case 2:
					enumerable4 = ((IEnumerable<<>f__AnonymousType0<StackCallable, float>>)(((IEnumerable<<>f__AnonymousType0<StackCallable, float>>)(enumerable3)).OrderByDescending((Func<<>f__AnonymousType0<StackCallable, float>, float>)(func3)))).Take((Math.Max(1, count)));
					func4 = <>c.<>9__21_6;
					if (func4 == null)
					{
						func5 = func4;
						enumerable5 = enumerable4;
						num = 3;
						continue;
					}
					goto IL_0347;
				case 12:
					((QueryCache<Suggestion>)(QC_command)).Cache((string)(text2), (array));
					break;
				case 8:
					obj.query = string.Empty;
					goto IL_00b2;
				case 3:
					enumerable4 = enumerable5;
					func4 = (<>c.<>9__21_6 = s =>
					{
						Command command = (Command)((<>f__AnonymousType0<StackCallable, float>)(s)).value;
						return new Suggestion(((StackCallable)(command)).Name, command.description, command.tag, command.methodInfo);
					});
					goto IL_0347;
				case 7:
					enumerable2 = ((IEnumerable<<>f__AnonymousType0<StackCallable, float>>)(((IEnumerable<StackCallable>)(((IEnumerable<StackCallable>)(((VirtualMachine)(vm)).AllCallables)).Where((Func<StackCallable, bool>)(new Func<StackCallable, bool>(obj.<QueryCommands>b__2))))).Select((Func<StackCallable, <>f__AnonymousType0<StackCallable, float>>)(new Func<StackCallable, <>f__AnonymousType0<StackCallable, float>>(obj.<QueryCommands>b__3))))).Where((Func<<>f__AnonymousType0<StackCallable, float>, bool>)(new Func<<>f__AnonymousType0<StackCallable, float>, bool>(obj.<QueryCommands>b__4)));
					func2 = <>c.<>9__21_5;
					if (func2 == null)
					{
						func3 = func2;
						enumerable3 = enumerable2;
						num = 13;
						continue;
					}
					goto IL_0327;
				case 13:
					enumerable2 = enumerable3;
					func2 = (<>c.<>9__21_5 = s => ((<>f__AnonymousType0<StackCallable, float>)(s)).score);
					goto IL_0327;
				case 1:
					{
						array = ((IEnumerable<Suggestion>)(((IEnumerable<StackCallable>)(enumerable)).Select((Func<StackCallable, Suggestion>)(func)))).ToArray();
						return array;
					}
					IL_0327:
					func3 = func2;
					enumerable3 = enumerable2;
					num = 2;
					continue;
					IL_0347:
					func5 = func4;
					enumerable5 = enumerable4;
					num = 9;
					continue;
					IL_02e9:
					obj2 = text;
					num = 5;
					continue;
					IL_00b2:
					num = 0;
					continue;
					IL_0307:
					func = func6;
					enumerable = enumerable6;
					num = 1;
					continue;
				}
				break;
			}
			return array;
		}

		public unsafe Suggestion[] QueryVariable(string query, int count, Func<string, string, float> scoreFunc, string tag = null)
		{
			int num = 2;
			IEnumerable<<>f__AnonymousType0<StackProperty, float>> enumerable3 = default;
			<>c__DisplayClass22_0 obj = default;
			object obj2 = default;
			Func<<>f__AnonymousType0<StackProperty, float>, float> func3 = default;
			Func<<>f__AnonymousType0<StackProperty, float>, Suggestion> func = default;
			IEnumerable<<>f__AnonymousType0<StackProperty, float>> enumerable = default;
			string text = default;
			Suggestion[] array = default;
			while (true)
			{
				IEnumerable<<>f__AnonymousType0<StackProperty, float>> enumerable2;
				Func<<>f__AnonymousType0<StackProperty, float>, float> func2;
				string text2;
				IEnumerable<<>f__AnonymousType0<StackProperty, float>> enumerable4;
				Func<<>f__AnonymousType0<StackProperty, float>, Suggestion> func4;
				switch (num)
				{
				case 4:
					enumerable2 = enumerable3;
					func2 = (<>c.<>9__22_3 = s => ((<>f__AnonymousType0<StackProperty, float>)(s)).score);
					goto IL_01f5;
				case 6:
					obj.query = string.Empty;
					goto IL_01c1;
				case 0:
					text2 = ZString.Concat((string)(obj.query), (string)(":"), (string)(obj.tag));
					if (text2 == null)
					{
						obj2 = text2;
						num = 3;
						break;
					}
					goto IL_01d9;
				case 7:
					enumerable4 = ((IEnumerable<<>f__AnonymousType0<StackProperty, float>>)(((IEnumerable<<>f__AnonymousType0<StackProperty, float>>)(enumerable3)).OrderByDescending((Func<<>f__AnonymousType0<StackProperty, float>, float>)(func3)))).Take((Math.Max(1, count)));
					func4 = <>c.<>9__22_4;
					if (func4 == null)
					{
						func = func4;
						enumerable = enumerable4;
						num = 5;
						break;
					}
					goto IL_0213;
				case 3:
					text2 = string.Empty;
					goto IL_01d9;
				default:
					obj = new <>c__DisplayClass22_0();
					obj.tag = tag;
					obj.scoreFunc = scoreFunc;
					obj.query = query;
					obj.<>4__this = this;
					if (obj.query == null)
					{
						num = 6;
						break;
					}
					goto IL_01c1;
				case 8:
					text = (string)obj2;
					if (!((QueryCache<Suggestion>)(QC_variable)).GetCache((string)(text), out *(Suggestion[]*)((UIntPtr)(&array))))
					{
						num = 9;
						break;
					}
					return array;
				case 5:
					enumerable4 = enumerable;
					func4 = (<>c.<>9__22_4 = s => new Suggestion(((StackProperty)(((<>f__AnonymousType0<StackProperty, float>)(s)).value)).Name, ((<>f__AnonymousType0<StackProperty, float>)(s)).value.description));
					goto IL_0213;
				case 9:
					enumerable2 = ((IEnumerable<<>f__AnonymousType0<StackProperty, float>>)(((IEnumerable<StackProperty>)(((IEnumerable<StackProperty>)(((VirtualMachine)(vm)).AllProperties)).Where((Func<StackProperty, bool>)(new Func<StackProperty, bool>(obj.<QueryVariable>b__0))))).Select((Func<StackProperty, <>f__AnonymousType0<StackProperty, float>>)(new Func<StackProperty, <>f__AnonymousType0<StackProperty, float>>(obj.<QueryVariable>b__1))))).Where((Func<<>f__AnonymousType0<StackProperty, float>, bool>)(new Func<<>f__AnonymousType0<StackProperty, float>, bool>(obj.<QueryVariable>b__2)));
					func2 = <>c.<>9__22_3;
					if (func2 == null)
					{
						func3 = func2;
						enumerable3 = enumerable2;
						num = 4;
						break;
					}
					goto IL_01f5;
				case 1:
					{
						array = ((IEnumerable<Suggestion>)(((IEnumerable<<>f__AnonymousType0<StackProperty, float>>)(enumerable)).Select((Func<<>f__AnonymousType0<StackProperty, float>, Suggestion>)(func)))).ToArray();
						((QueryCache<Suggestion>)(QC_variable)).Cache((string)(text), (array));
						return array;
					}
					IL_01f5:
					func3 = func2;
					enumerable3 = enumerable2;
					num = 7;
					break;
					IL_01d9:
					obj2 = text2;
					num = 8;
					break;
					IL_01c1:
					num = 0;
					break;
					IL_0213:
					func = func4;
					enumerable = enumerable4;
					num = 1;
					break;
				}
			}
		}

		public unsafe Suggestion[] QueryType(string query, System.Type type, int count, Func<string, string, float> scoreFunc)
		{
			int num = 5;
			<>c__DisplayClass23_0 obj = default;
			IEnumerable<<>f__AnonymousType0<MemberInfo, float>> enumerable = default;
			IEnumerable<<>f__AnonymousType0<MemberInfo, float>> enumerable3 = default;
			Func<<>f__AnonymousType0<MemberInfo, float>, float> func3 = default;
			Func<<>f__AnonymousType0<MemberInfo, float>, Suggestion> func = default;
			string text = default;
			Suggestion[] array = default;
			while (true)
			{
				IEnumerable<<>f__AnonymousType0<MemberInfo, float>> enumerable2;
				Func<<>f__AnonymousType0<MemberInfo, float>, Suggestion> func2;
				IEnumerable<<>f__AnonymousType0<MemberInfo, float>> enumerable4;
				Func<<>f__AnonymousType0<MemberInfo, float>, float> func4;
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass23_0();
					obj.scoreFunc = scoreFunc;
					obj.query = query;
					obj.<>4__this = this;
					if (obj.query == null)
					{
						num = 1;
						break;
					}
					goto IL_0054;
				case 0:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__23_3 = s => new Suggestion(((<>f__AnonymousType0<MemberInfo, float>)(s)).value.Name, ((MemberInfo)(((<>f__AnonymousType0<MemberInfo, float>)(s)).value)).GetMemberTypeName()));
					goto IL_01aa;
				case 1:
					obj.query = string.Empty;
					goto IL_0054;
				case 6:
					enumerable4 = enumerable3;
					func4 = (<>c.<>9__23_2 = s => ((<>f__AnonymousType0<MemberInfo, float>)(s)).score);
					goto IL_018c;
				case 7:
					enumerable4 = ((IEnumerable<<>f__AnonymousType0<MemberInfo, float>>)(((IEnumerable<MemberInfo>)(type.GetMembers())).Select((Func<MemberInfo, <>f__AnonymousType0<MemberInfo, float>>)(new Func<MemberInfo, <>f__AnonymousType0<MemberInfo, float>>(obj.<QueryType>b__0))))).Where((Func<<>f__AnonymousType0<MemberInfo, float>, bool>)(new Func<<>f__AnonymousType0<MemberInfo, float>, bool>(obj.<QueryType>b__1)));
					func4 = <>c.<>9__23_2;
					if (func4 == null)
					{
						func3 = func4;
						enumerable3 = enumerable4;
						num = 6;
						break;
					}
					goto IL_018c;
				case 3:
					enumerable2 = ((IEnumerable<<>f__AnonymousType0<MemberInfo, float>>)(((IEnumerable<<>f__AnonymousType0<MemberInfo, float>>)(enumerable3)).OrderByDescending((Func<<>f__AnonymousType0<MemberInfo, float>, float>)(func3)))).Take((Math.Max(ExprUtility.Xor((-2097817526), (-2097817525)), count)));
					func2 = <>c.<>9__23_3;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 0;
						break;
					}
					goto IL_01aa;
				case 4:
					text = ZString.Format((string)("{0}.{1}"), (string)(type.Name), (string)(obj.query));
					if (((QueryCache<Suggestion>)(QC_type)).GetCache((string)(text), out *(Suggestion[]*)((UIntPtr)(&array))))
					{
						return array;
					}
					num = 7;
					break;
				case 2:
					{
						array = ((IEnumerable<Suggestion>)(((IEnumerable<<>f__AnonymousType0<MemberInfo, float>>)(enumerable)).Select((Func<<>f__AnonymousType0<MemberInfo, float>, Suggestion>)(func)))).ToArray();
						((QueryCache<Suggestion>)(QC_type)).Cache((string)(text), (array));
						return array;
					}
					IL_01aa:
					func = func2;
					enumerable = enumerable2;
					num = 2;
					break;
					IL_0054:
					num = 4;
					break;
					IL_018c:
					func3 = func4;
					enumerable3 = enumerable4;
					num = 3;
					break;
				}
			}
		}
	}
}
