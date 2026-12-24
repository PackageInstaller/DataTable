namespace Game.Base.Debug
{
	public static class GraphNodeDisplayName
	{
		private static readonly ConcurrentDictionary<Type, string> names = new ConcurrentDictionary<Type, string>();

		private static readonly Func<Type, string> format = Format;

		public static string Get(Type type)
		{
			return names.GetOrAdd(type, format);
		}

		private static string Format(Type type)
		{
			int num = 10;
			object obj4 = default;
			NameAttribute nameAttribute = default;
			int num2 = default;
			Type[] array = default;
			string text = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text2;
				switch (num)
				{
				case 4:
					obj3 = obj4;
					text2 = ", ";
					goto IL_01aa;
				case 7:
					return nameAttribute.name;
				case 6:
					num = (((Type)(type)).RTIsGenericType() ? 8 : 7);
					break;
				case 2:
					return ((string)(((Type)(type)).FriendlyName((((byte)(0))) != 0))).SplitCamelCase();
				case 3:
					num = ((num2 < array.Length) ? 0 : 9);
					break;
				case 0:
				{
					string text3 = text;
					if (num2 != 0)
					{
						obj4 = text3;
						num = 4;
					}
					else
					{
						obj4 = text3;
						num = 1;
					}
					break;
				}
				default:
					nameAttribute = ((Type)(type)).RTGetAttribute<NameAttribute>((((byte)(1))) != 0);
					num = ((nameAttribute != null) ? 6 : 2);
					break;
				case 1:
					obj3 = obj4;
					text2 = "";
					goto IL_01aa;
				case 8:
					array = ((Type)(type)).RTGetGenericArguments();
					text = nameAttribute.name + " (";
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013d;
				case 5:
					text = (string)obj + ZString.Concat((string)(obj2), (string)(((Type)(array[num2])).FriendlyName((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
					num2 += 1;
					goto IL_013d;
				case 9:
					{
						return text + ")";
					}
					IL_013d:
					num = 3;
					break;
					IL_01aa:
					obj2 = text2;
					obj = obj3;
					num = 5;
					break;
				}
			}
		}
	}
}
