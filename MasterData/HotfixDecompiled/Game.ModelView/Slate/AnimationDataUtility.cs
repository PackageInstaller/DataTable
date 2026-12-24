namespace Slate
{
	public static class AnimationDataUtility
	{
		public static string[] GetAnimatableMemberPaths(object root)
		{
			return AnimationDataUtility.Internal_GetAnimatableMemberPaths((System.Type)(root.GetType()), (string)(string.Empty));
		}

		private static string[] Internal_GetAnimatableMemberPaths(System.Type type, string path)
		{
			int num = 3;
			PropertyInfo[] array = default;
			int num2 = default;
			PropertyInfo propertyInfo = default;
			List<string> list = default;
			FieldInfo[] array2 = default;
			string text = default;
			FieldInfo fieldInfo = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					array = Slate.ReflectionTools.RTGetProperties((System.Type)(type));
					num2 = 0;
					goto IL_00c7;
				case 9:
					if (Slate.ReflectionTools.RTIsDefined<ParseAnimatableParametersAttribute>((MemberInfo)(propertyInfo.PropertyType), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						num = 6;
						break;
					}
					goto IL_02db;
				default:
					list = new List<string>();
					array2 = Slate.ReflectionTools.RTGetFields((System.Type)(type));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0245;
				case 15:
					propertyInfo = array[num2];
					text = path + propertyInfo.Name;
					if (Slate.ReflectionTools.RTIsDefined<Slate.AnimatableParameterAttribute>((MemberInfo)(propertyInfo), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						num = 8;
						break;
					}
					goto IL_029a;
				case 6:
					text += ".";
					list.AddRange(AnimationDataUtility.Internal_GetAnimatableMemberPaths((System.Type)(propertyInfo.PropertyType), (string)(text)));
					goto IL_02db;
				case 1:
					fieldInfo = array2[num2];
					text2 = path + fieldInfo.Name;
					if (Slate.ReflectionTools.RTIsDefined<Slate.AnimatableParameterAttribute>((MemberInfo)(fieldInfo), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						num = 12;
						break;
					}
					goto IL_006e;
				case 13:
					if (Slate.ReflectionTools.RTIsDefined<ParseAnimatableParametersAttribute>((MemberInfo)(fieldInfo.FieldType), (((byte)(1))) != 0))
					{
						num = 10;
						break;
					}
					goto IL_025a;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c7;
				case 12:
					list.Add(text2);
					goto IL_006e;
				case 7:
					num2 += 1;
					goto IL_0245;
				case 4:
					num = ((num2 < array.Length) ? 15 : 2);
					break;
				case 10:
					text2 += ".";
					list.AddRange(AnimationDataUtility.Internal_GetAnimatableMemberPaths((System.Type)(fieldInfo.FieldType), (string)(text2)));
					goto IL_025a;
				case 5:
					list.Add(text);
					goto IL_029a;
				case 14:
					num = ((num2 >= array2.Length) ? 11 : 1);
					break;
				case 8:
					if (((IEnumerable<System.Type>)(AnimatedParameter.supportedTypes)).Contains((System.Type)(propertyInfo.PropertyType)))
					{
						num = 5;
						break;
					}
					goto IL_029a;
				case 2:
					{
						return list.ToArray();
					}
					IL_029a:
					num = 9;
					break;
					IL_0245:
					num = 14;
					break;
					IL_00c7:
					num = 4;
					break;
					IL_025a:
					num = 7;
					break;
					IL_02db:
					num = 0;
					break;
					IL_006e:
					num = 13;
					break;
				}
			}
		}
	}
}
