namespace VGame.FunctionView
{
	public static class BlackboardSourceExt
	{
		public static void EnsureVariableValue<T>(this IBlackboard blackboard, string varName, object value)
		{
			if (blackboard.GetVariable<T>(varName) == null)
			{
				TraceRt.ViewEnter((89170644));
				((IBlackboard)(blackboard)).AddVariable((string)(varName), (value));
				TraceRt.ViewExit();
			}
			else
			{
				TraceRt.ViewEnter((531206342));
				((IBlackboard)(blackboard)).SetVariableValue((string)(varName), (value));
				TraceRt.ViewExit();
			}
		}

		public static void Merge(this IBlackboard blackboard, Dictionary<string, Variable> other)
		{
			if (other == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				Dictionary<string, Variable>.Enumerator enumerator = other.GetEnumerator();
				try
				{
					string text2 = default;
					Variable variable2 = default;
					Variable variable = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
								(text2, variable2) = enumerator.Current;
								variable = ((IBlackboard)(blackboard)).GetVariable((string)(text2), (System.Type)(null));
								num = ((variable == null) ? 1 : 0);
								continue;
							case 1:
							{
								string text3 = text2;
								object obj = ((Variable)(variable2)).value;
								TraceRt.ViewEnter((0x3B9B4189 ^ 887698687));
								((IBlackboard)(blackboard)).AddVariable((string)(text3), (obj));
								TraceRt.ViewExit();
								break;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							case 0:
								((Variable)(variable)).value = (((Variable)(variable2)).value);
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
