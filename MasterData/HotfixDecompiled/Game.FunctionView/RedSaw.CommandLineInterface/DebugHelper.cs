namespace RedSaw.CommandLineInterface
{
	public static class DebugHelper
	{
		private static System.Type[] GetParentTypes(System.Type type)
		{
			int num = 1;
			System.Type baseType = default;
			Stack<System.Type> stack = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((baseType != null) ? 2 : 3);
					break;
				case 2:
					stack.Push(baseType);
					baseType = baseType.BaseType;
					goto IL_001e;
				default:
					stack = new Stack<System.Type>();
					baseType = type.BaseType;
					goto IL_001e;
				case 3:
					{
						return stack.ToArray();
					}
					IL_001e:
					num = 0;
					break;
				}
			}
		}

		public static (string, string)[] GetDebugInfos(this object instance, int depth = 0, int depthLimit = 5, string constraintNamespace = null)
		{
			int num = 4;
			List<(string, string)> list = default;
			System.Type type3 = default;
			HashSet<string> hashSet = default;
			System.Type type2 = default;
			System.Type[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					list.AddRange(DebugHelper.GetDebugInfos((System.Type)(type3), (instance), (HashSet<string>)(hashSet), (depth)));
					goto IL_00f4;
				case 5:
				{
					hashSet = new HashSet<string>();
					type2 = instance.GetType();
					System.Type[] array2 = DebugHelper.GetParentTypes((System.Type)(type2));
					list = new List<(string, string)>();
					array = array2;
					num2 = 0;
					goto IL_0100;
				}
				case 3:
					num = ((num2 >= array.Length) ? 6 : 7);
					break;
				case 2:
					num2 += 1;
					goto IL_0100;
				default:
					if (depth < depthLimit)
					{
						num = 5;
						break;
					}
					return Array.Empty<(string, string)>();
				case 0:
					if (type3.Namespace.StartsWith(constraintNamespace))
					{
						goto IL_0042;
					}
					goto IL_00f4;
				case 7:
					type3 = array[num2];
					if (constraintNamespace != null)
					{
						num = 0;
						break;
					}
					goto IL_0042;
				case 6:
					{
						list.AddRange(DebugHelper.GetDebugInfos((System.Type)(type2), (instance), (HashSet<string>)(hashSet), (depth)));
						return list.ToArray();
					}
					IL_00f4:
					num = 2;
					break;
					IL_0042:
					num = 1;
					break;
					IL_0100:
					num = 3;
					break;
				}
			}
		}

		private static List<(string, string)> GetDebugInfos(System.Type type, object instance, HashSet<string> usedKeys, int depth)
		{
			int num = 6;
			DebugInfoAttribute customAttribute = default;
			int num2 = default;
			FieldInfo[] fields = default;
			List<(string, string)> list2 = default;
			PropertyInfo propertyInfo = default;
			string name = default;
			string text3 = default;
			string text2 = default;
			object obj = default;
			FieldInfo fieldInfo = default;
			DebugInfoAttribute customAttribute2 = default;
			string text4 = default;
			object obj2 = default;
			PropertyInfo[] properties = default;
			while (true)
			{
				string text;
				string text5;
				switch (num)
				{
				case 11:
					text = ((DebugInfoAttribute)(customAttribute)).Key;
					goto IL_0547;
				case 5:
					num = ((num2 >= fields.Length) ? 16 : 10);
					break;
				case 12:
					list2.AddRange((propertyInfo.GetValue(instance)).GetDebugInfos((depth + ExprUtility.Xor((-2097817526), (-2097817525))), (5), (string)(null)));
					goto IL_02b1;
				case 4:
				{
					list2 = new List<(string, string)>();
					name = type.Name;
					text3 = new string((char)32, depth * (4));
					string text6 = new string((char)(45), depth * ExprUtility.Add((2018297415), (-2018297411)));
					List<(string, string)> list3 = list2;
					string[] array2 = new string[5];
					array2[0] = ">";
					array2[1] = text6;
					array2[2] = "[";
					array2[3] = name;
					array2[4] = "]";
					list3.Add((string.Concat(array2), "#ffffff"));
					fields = type.GetFields((BindingFlags)(52));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0229;
				}
				case 14:
					((HashSet<string>)(usedKeys)).Add((string)(text2));
					num = ((CustomAttributeExtensions.GetCustomAttribute<DebugObjectAttribute>(propertyInfo.PropertyType) != null) ? 12 : 0);
					break;
				default:
					if (type == null)
					{
						return new List<(string, string)>();
					}
					num = 4;
					break;
				case 17:
					text2 = (string)obj;
					if (!((HashSet<string>)(usedKeys)).Contains((string)(text2)))
					{
						num = 14;
						break;
					}
					goto IL_02b1;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008d;
				case 10:
					fieldInfo = fields[num2];
					customAttribute = fieldInfo.GetCustomAttribute<DebugInfoAttribute>();
					if (customAttribute != null)
					{
						num = 20;
						break;
					}
					goto IL_0081;
				case 0:
				{
					List<(string, string)> list4 = list2;
					object[] array3 = new object[4];
					array3[0] = text3;
					array3[1] = name;
					array3[2] = text2;
					array3[3] = propertyInfo.GetValue(instance);
					list4.Add((string.Format(">{0}{1}.{2}: {3}", array3), ((DebugInfoAttribute)(customAttribute2)).Color));
					goto IL_02b1;
				}
				case 3:
					text4 = (string)obj2;
					if (!((HashSet<string>)(usedKeys)).Contains((string)(text4)))
					{
						num = 15;
						break;
					}
					goto IL_0081;
				case 9:
					list2.AddRange((fieldInfo.GetValue(instance)).GetDebugInfos((ExprUtility.Add((depth), (1))), (5), (string)(null)));
					goto IL_0081;
				case 15:
					((HashSet<string>)(usedKeys)).Add((string)(text4));
					num = ((CustomAttributeExtensions.GetCustomAttribute<DebugObjectAttribute>(fieldInfo.FieldType) == null) ? 18 : 9);
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0229;
				case 2:
					propertyInfo = properties[num2];
					customAttribute2 = propertyInfo.GetCustomAttribute<DebugInfoAttribute>();
					if (customAttribute2 != null)
					{
						num = 7;
						break;
					}
					goto IL_02b1;
				case 16:
					properties = type.GetProperties((BindingFlags)(52));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008d;
				case 8:
					if (num2 < properties.Length)
					{
						num = 2;
						break;
					}
					return list2;
				case 19:
					text5 = ((DebugInfoAttribute)(customAttribute2)).Key;
					goto IL_0555;
				case 7:
					if (((DebugInfoAttribute)(customAttribute2)).Key == string.Empty)
					{
						text5 = propertyInfo.Name;
						goto IL_0555;
					}
					num = 19;
					break;
				case 18:
				{
					List<(string, string)> list = list2;
					object[] array = new object[ExprUtility.Add((2018297415), (-2018297411))];
					array[ExprUtility.Multiply((-1691519837), (0))] = text3;
					array[1] = name;
					array[2] = text4;
					array[3] = fieldInfo.GetValue(instance);
					list.Add((string.Format(">{0}{1}.{2}: {3}", array), ((DebugInfoAttribute)(customAttribute)).Color));
					goto IL_0081;
				}
				case 20:
					{
						if (((DebugInfoAttribute)(customAttribute)).Key == string.Empty)
						{
							text = fieldInfo.Name;
							goto IL_0547;
						}
						num = 11;
						break;
					}
					IL_008d:
					num = 8;
					break;
					IL_0555:
					obj = text5;
					num = 17;
					break;
					IL_02b1:
					num = 13;
					break;
					IL_0547:
					obj2 = text;
					num = 3;
					break;
					IL_0229:
					num = 5;
					break;
					IL_0081:
					num = 1;
					break;
				}
			}
		}
	}
}
