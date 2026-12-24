namespace Game.Base.Utils.Text
{
	public class StringReplacer
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<MethodInfo, bool> <>9__3_0;

			internal bool <.ctor>b__3_0(MethodInfo m)
			{
				return ((IEnumerable<object>)(m.GetCustomAttributes(typeof(PlaceholderAttribute), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0))).Any();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public object replacementMethodsInstance;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_1
		{
			public MethodInfo method;

			public <>c__DisplayClass3_0 CS$<>8__locals1;

			internal string <.ctor>b__2(string p)
			{
				MethodInfo methodInfo = method;
				object obj = CS$<>8__locals1.replacementMethodsInstance;
				object[] array = new object[1];
				array[0] = p;
				return (string)methodInfo.Invoke(obj, array);
			}

			internal string <.ctor>b__1()
			{
				return (string)method.Invoke(CS$<>8__locals1.replacementMethodsInstance, null);
			}
		}

		private readonly Dictionary<string, Func<string>> _fixedRules;

		private readonly Dictionary<string, Func<string, string>> _wildcardRules;

		public object ReplacementMethodsInstance;

		public StringReplacer(object replacementMethodsInstance)
		{
			int num = 0;
			MethodInfo[] array = default;
			<>c__DisplayClass3_0 obj2 = default;
			Func<MethodInfo, bool> func = default;
			string text = default;
			<>c__DisplayClass3_1 obj = default;
			while (true)
			{
				MethodInfo[] array2;
				Func<MethodInfo, bool> func2;
				switch (num)
				{
				case 2:
					array2 = array;
					func2 = (<>c.<>9__3_0 = (MethodInfo m) => ((IEnumerable<object>)(m.GetCustomAttributes(typeof(PlaceholderAttribute), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0))).Any());
					goto IL_00ac;
				default:
					_fixedRules = new Dictionary<string, Func<string>>();
					_wildcardRules = new Dictionary<string, Func<string, string>>();
					obj2 = new <>c__DisplayClass3_0();
					obj2.replacementMethodsInstance = replacementMethodsInstance;
					base..ctor();
					ReplacementMethodsInstance = obj2.replacementMethodsInstance;
					array2 = obj2.replacementMethodsInstance.GetType().GetMethods((BindingFlags)(20));
					func2 = <>c.<>9__3_0;
					if (func2 == null)
					{
						func = func2;
						array = array2;
						num = 2;
						break;
					}
					goto IL_00ac;
				case 1:
					{
						using IEnumerator<MethodInfo> enumerator = ((IEnumerable<MethodInfo>)(array)).Where((Func<MethodInfo, bool>)(func)).GetEnumerator();
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 3:
									_fixedRules[text] = obj.<.ctor>b__1;
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								case 0:
								{
									string key = text.Substring(ExprUtility.Multiply((-1691519837), (0)), text.IndexOf(":"));
									_wildcardRules[key] = obj.<.ctor>b__2;
									break;
								}
								default:
									obj = new <>c__DisplayClass3_1();
									obj.CS$<>8__locals1 = obj2;
									obj.method = enumerator.Current;
									text = ((PlaceholderAttribute)((PlaceholderAttribute)((IEnumerable<object>)(obj.method.GetCustomAttributes(typeof(PlaceholderAttribute), (byte)(0) != 0))).First())).Placeholder.ToLower();
									num = ((!text.EndsWith("*")) ? 3 : 0);
									continue;
								}
								break;
							}
						}
					}
					IL_00ac:
					func = func2;
					array = array2;
					num = 1;
					break;
				}
			}
		}

		public string ReplacePlaceholders(string input)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(input))
					{
						return input;
					}
					break;
				case 1:
					return ((Regex)(new Regex("\\{(\\w+)(?::([^}]+))?\\}"))).Replace((string)(input), (MatchEvaluator)((MatchEvaluator)((Match match) =>
					{
						int num2 = 2;
						string key = default;
						Func<string, string> value2 = default;
						Func<string> value = default;
						string text = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								((Capture)(((GroupCollection)(((Match)(match)).Groups))[(2)])).Value.ToLower();
								if (_wildcardRules.TryGetValue(key, out value2))
								{
									num2 = 5;
									break;
								}
								goto IL_0067;
							case 0:
								return value();
							default:
								key = ((Capture)(((GroupCollection)(((Match)(match)).Groups))[(ExprUtility.Xor((-2097817526), (-2097817525)))])).Value.ToLower();
								text = ((Capture)(match)).Value.Substring(1, ((Capture)(match)).Value.Length - 2).ToLower();
								num2 = (_fixedRules.TryGetValue(text, out value) ? 0 : 3);
								break;
							case 5:
								return value2(text);
							case 3:
								if (((Group)(((GroupCollection)(((Match)(match)).Groups))[(2)])).Success)
								{
									num2 = 4;
									break;
								}
								goto IL_0067;
							case 1:
								{
									return ((Capture)(match)).Value;
								}
								IL_0067:
								num2 = 1;
								break;
							}
						}
					})));
				}
				num = 1;
			}
		}
	}
}
