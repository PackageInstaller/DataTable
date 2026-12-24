namespace RedSaw.CommandLineInterface
{
	public class StackValue : StackObject, IValueGetter
	{
		public readonly object value;

		public virtual System.Type ValueType
		{
			get
			{
				int num = 3;
				object obj4 = default;
				object result = default;
				object obj3 = default;
				while (true)
				{
					object obj;
					object obj5;
					switch (num)
					{
					case 4:
						obj = obj4;
						if (obj == null)
						{
							result = obj;
							num = 5;
							break;
						}
						goto IL_007e;
					case 0:
						obj5 = null;
						goto IL_006c;
					case 1:
						obj5 = obj3.GetType();
						goto IL_006c;
					default:
					{
						object obj2 = value;
						if (obj2 == null)
						{
							obj3 = obj2;
							num = 0;
						}
						else
						{
							obj3 = obj2;
							num = 1;
						}
						break;
					}
					case 5:
						obj = typeof(void);
						goto IL_007e;
					case 2:
						{
							return (System.Type)result;
						}
						IL_007e:
						result = obj;
						num = 2;
						break;
						IL_006c:
						obj4 = obj5;
						num = 4;
						break;
					}
				}
			}
		}

		public static StackValue Wrap(object value)
		{
			int num = ((value == null) ? 5 : 2);
			string text = default;
			StackBool result = default;
			int num3 = default;
			float num2 = default;
			while (true)
			{
				StackBool stackBool;
				switch (num)
				{
				case 7:
					text = value as string;
					num = ((text == null) ? 3 : 4);
					continue;
				case 10:
					return result;
				case 1:
					num3 = (int)value;
					num = 11;
					continue;
				case 3:
					num = ((!(value is bool)) ? 0 : 6);
					continue;
				case 0:
					return new StackValue(value);
				case 8:
					num2 = (float)value;
					num = 13;
					continue;
				case 4:
					return new StackString(text);
				case 13:
					return new StackFloat(num2);
				case 9:
					num = ((!(value is float)) ? 7 : 8);
					continue;
				case 2:
					num = ((value is int) ? 1 : 9);
					continue;
				case 11:
					return new StackInt(num3);
				case 12:
					stackBool = StackBool.False;
					break;
				case 6:
					if (!(bool)value)
					{
						num = 12;
						continue;
					}
					stackBool = StackBool.True;
					break;
				default:
					return StackNull.Default;
				}
				result = stackBool;
				num = 10;
			}
		}

		public StackValue(object value)
			: base((StackObjectType)ExprUtility.Multiply((-1691519837), (0)))
		{
			this.value = value;
		}

		public object GetValue()
		{
			return value;
		}
	}
}
