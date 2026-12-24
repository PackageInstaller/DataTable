namespace RedSaw.CommandLineInterface
{
	public readonly struct Suggestion(string primary, string description, string tag = null, MethodInfo methodInfo = null)
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ParameterInfo, string> <>9__5_0;

			internal string <ToString>b__5_0(ParameterInfo p)
			{
				return p.ParameterType.Name + " " + p.Name;
			}
		}

		public readonly string primary = primary;

		public readonly string description = description;

		public readonly MethodInfo methodInfo = methodInfo;

		public readonly string tag = tag;

		public override string ToString()
		{
			int num = 4;
			Func<ParameterInfo, string> func2 = default;
			ParameterInfo[] array2 = default;
			object obj2 = default;
			string text = default;
			while (true)
			{
				object obj;
				ParameterInfo[] array;
				Func<ParameterInfo, string> func;
				switch (num)
				{
				case 5:
					if (tag.Length > 0)
					{
						num = 8;
						break;
					}
					goto IL_00de;
				case 10:
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					obj = ", ";
					array = parameters;
					func = <>c.<>9__5_0;
					if (func == null)
					{
						func2 = func;
						array2 = array;
						obj2 = obj;
						num = 9;
						break;
					}
					goto IL_01bc;
				}
				case 0:
					text = ZString.Concat((string)(text), (string)(":"), (string)(description));
					goto IL_00d3;
				case 6:
					if (description.Length > 0)
					{
						num = 0;
						break;
					}
					goto IL_00d3;
				case 7:
					num = ((methodInfo != null) ? 10 : 2);
					break;
				default:
					text = string.Empty;
					if (tag != null)
					{
						num = 5;
						break;
					}
					goto IL_00de;
				case 1:
				{
					string text2 = ZString.Join((string)(obj2), (IEnumerable<string>)(((IEnumerable<ParameterInfo>)(array2)).Select((Func<ParameterInfo, string>)(func2))));
					return ZString.Format((string)("{0}({1})  {2}"), (string)(primary), (string)(text2), (string)(text));
				}
				case 9:
					obj = obj2;
					array = array2;
					func = (<>c.<>9__5_0 = (ParameterInfo p) => p.ParameterType.Name + " " + p.Name);
					goto IL_01bc;
				case 8:
					text = ZString.Concat((string)(text), (string)(tag));
					goto IL_00de;
				case 3:
					if (description != null)
					{
						num = 6;
						break;
					}
					goto IL_00d3;
				case 2:
					{
						return ZString.Format((string)("{0}  {1}"), (string)(primary), (string)(text));
					}
					IL_00d3:
					num = 7;
					break;
					IL_00de:
					num = 3;
					break;
					IL_01bc:
					func2 = func;
					array2 = array;
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}
	}
}
