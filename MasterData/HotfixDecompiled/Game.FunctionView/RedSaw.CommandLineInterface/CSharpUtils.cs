namespace RedSaw.CommandLineInterface
{
	internal static class CSharpUtils
	{
		public static bool IsNullable(this System.Type type)
		{
			return (type.IsValueType ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		public static MemberInfo GetDefaultMember(this System.Type type, string memberName)
		{
			return ((IEnumerable<MemberInfo>)(type.GetMember(memberName, (BindingFlags)60))).FirstOrDefault();
		}

		public static MethodInfo GetGetterMethod<TKey>(this System.Type type)
		{
			return ((System.Type)(type)).GetGetterMethod((System.Type)(typeof(TKey)));
		}

		public static MethodInfo GetGetterMethod(this System.Type type, System.Type keyType)
		{
			MethodInfo methodInfo = default;
			MethodInfo[] methods = default;
			int num2 = default;
			ParameterInfo[] parameters = default;
						goto __obf_state_13_default;
			__obf_state_13_0:
				methodInfo = methods[num2];
				if (!(methodInfo.Name != "get_Item"))
				{
					goto __obf_state_13_3;
				}
				goto IL_00d5;
			__obf_state_13_default:
				methods = type.GetMethods((BindingFlags)60);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00e1;
			__obf_state_13_4:
				if (parameters[0].ParameterType.IsAssignableFrom(keyType))
				{
					return methodInfo;
				}
				goto IL_00d5;
			__obf_state_13_3:
				parameters = methodInfo.GetParameters();
				if (parameters.Length == (1))
				{
					goto __obf_state_13_4;
				}
				goto IL_00d5;
			__obf_state_13_1:
				if (num2 < methods.Length)
				{
					goto __obf_state_13_0;
				}
				return null;
			__obf_state_13_5:
				{
					num2 += 1;
					goto IL_00e1;
				}
			IL_00e1:
				goto __obf_state_13_1;
			IL_00d5:
				goto __obf_state_13_5;


		}

		public static MethodInfo GetSetterMethod<TKey>(this System.Type type)
		{
			return ((System.Type)(type)).GetSetterMethod((System.Type)(typeof(TKey)));
		}

		public static MethodInfo GetSetterMethod(this System.Type type, System.Type keyType)
		{
			MethodInfo methodInfo = default;
			MethodInfo[] methods = default;
			int num2 = default;
			ParameterInfo[] parameters = default;
						goto __obf_state_14_default;
			__obf_state_14_4:
				methodInfo = methods[num2];
				if (!(methodInfo.Name != "set_Item"))
				{
					goto __obf_state_14_3;
				}
				goto IL_00c3;
			__obf_state_14_1:
				if (parameters[ExprUtility.Multiply((-1691519837), (0))].ParameterType.IsAssignableFrom(keyType))
				{
					return methodInfo;
				}
				goto IL_00c3;
			__obf_state_14_default:
				methods = type.GetMethods((BindingFlags)60);
				num2 = 0;
				goto IL_00df;
			__obf_state_14_0:
				if (num2 < methods.Length)
				{
					goto __obf_state_14_4;
				}
				return null;
			__obf_state_14_3:
				parameters = methodInfo.GetParameters();
				if (parameters.Length == 2)
				{
					goto __obf_state_14_1;
				}
				goto IL_00c3;
			__obf_state_14_5:
				{
					num2 += 1;
					goto IL_00df;
				}
			IL_00c3:
				goto __obf_state_14_5;
			IL_00df:
				goto __obf_state_14_0;


		}

		public static string GetMemberTypeName(this MemberInfo memberInfo)
		{
			int num = 4;
			MemberTypes memberType = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (memberType == (MemberTypes)16)
					{
						num = 2;
						break;
					}
					return string.Empty;
				case 0:
					num = ((memberType == (MemberTypes)8) ? 3 : 1);
					break;
				case 2:
					return ((PropertyInfo)memberInfo).PropertyType.Name;
				case 5:
					return ((FieldInfo)memberInfo).FieldType.Name;
				case 3:
					return "(..) -> " + ((MethodInfo)memberInfo).ReturnType.Name;
				default:
					memberType = memberInfo.MemberType;
					num = ((memberType != (MemberTypes)(4)) ? 0 : 5);
					break;
				}
			}
		}

		public static bool IsStatic(this PropertyInfo propertyInfo)
		{
			int num = 1;
			MethodInfo methodInfo2 = default;
			MethodInfo methodInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					MethodInfo setMethod = propertyInfo.SetMethod;
					if ((object)setMethod == null)
					{
						methodInfo2 = setMethod;
						num = 3;
					}
					else
					{
						methodInfo2 = setMethod;
						num = 4;
					}
					break;
				}
				default:
				{
					MethodInfo getMethod = propertyInfo.GetMethod;
					if ((object)getMethod == null)
					{
						methodInfo = getMethod;
						num = 2;
					}
					else
					{
						methodInfo = getMethod;
						num = 0;
					}
					break;
				}
				case 4:
					return methodInfo2.IsStatic;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return methodInfo.IsStatic;
				}
			}
		}

		public static StackProperty CreateStackProperty(this PropertyInfo propertyInfo, string name)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!(propertyInfo.GetMethod == null))
					{
						num = 2;
						break;
					}
					return null;
				case 5:
					return new StackPropertyPropertyOnlySetter(name, null, propertyInfo);
				case 6:
					if (propertyInfo.GetIndexParameters().Length == 0)
					{
						num = 4;
						break;
					}
					return null;
				default:
					if (CSharpUtils.IsStatic((PropertyInfo)(propertyInfo)))
					{
						num = 6;
						break;
					}
					return null;
				case 4:
					num = ((!(propertyInfo.SetMethod == null)) ? 0 : 3);
					break;
				case 2:
					return new StackPropertyPropertyOnlyGetter(name, null, propertyInfo);
				case 0:
					num = ((propertyInfo.GetMethod == null) ? 5 : 1);
					break;
				case 1:
					return new StackPropertyProperty(name, null, propertyInfo);
				}
			}
		}

		public static StackProperty CreateStackProperty(this PropertyInfo propertyInfo, object instance, string name)
		{
			int num = ((instance != null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					if (propertyInfo.GetIndexParameters().Length == 0)
					{
						num = 2;
						break;
					}
					return null;
				case 4:
					return new StackPropertyPropertyOnlySetter(name, instance, propertyInfo);
				default:
					return ((PropertyInfo)(propertyInfo)).CreateStackProperty((string)(name));
				case 7:
					return new StackPropertyPropertyOnlyGetter(name, instance, propertyInfo);
				case 2:
					num = ((!(propertyInfo.SetMethod == null)) ? 3 : 5);
					break;
				case 3:
					num = ((!(propertyInfo.GetMethod == null)) ? 0 : 4);
					break;
				case 5:
					if (!(propertyInfo.GetMethod == null))
					{
						num = 7;
						break;
					}
					return null;
				case 0:
					return new StackPropertyProperty(name, instance, propertyInfo);
				}
			}
		}

		public static StackProperty CreateStackProperty(this PropertyInfo propertyInfo, string name, string description, string tag)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 4:
					return new StackPropertyPropertyOnlySetter(name, description, tag, null, propertyInfo);
				case 0:
					if (propertyInfo.GetIndexParameters().Length != 0)
					{
						return null;
					}
					num = 1;
					break;
				default:
					if (CSharpUtils.IsStatic((PropertyInfo)(propertyInfo)))
					{
						num = 0;
						break;
					}
					return null;
				case 1:
					num = ((propertyInfo.SetMethod == null) ? 5 : 3);
					break;
				case 3:
					num = ((propertyInfo.GetMethod == null) ? 4 : 2);
					break;
				case 6:
					return new StackPropertyPropertyOnlyGetter(name, description, tag, null, propertyInfo);
				case 5:
					if (!(propertyInfo.GetMethod == null))
					{
						num = 6;
						break;
					}
					return null;
				case 2:
					return new StackPropertyProperty(name, description, tag, null, propertyInfo);
				}
			}
		}

		public static StackProperty CreateStackProperty(this PropertyInfo propertyInfo, object instance, string name, string description, string tag)
		{
			int num = ((instance == null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					return new StackPropertyPropertyOnlySetter(name, description, tag, instance, propertyInfo);
				case 3:
					num = ((propertyInfo.GetMethod == null) ? 4 : 1);
					break;
				case 0:
					num = ((!(propertyInfo.SetMethod == null)) ? 3 : 5);
					break;
				case 6:
					if (propertyInfo.GetIndexParameters().Length == 0)
					{
						num = 0;
						break;
					}
					return null;
				case 5:
					if (!(propertyInfo.GetMethod == null))
					{
						num = 2;
						break;
					}
					return null;
				case 2:
					return new StackPropertyPropertyOnlyGetter(name, description, tag, instance, propertyInfo);
				default:
					return ((PropertyInfo)(propertyInfo)).CreateStackProperty((string)(name), (string)(description), (string)(tag));
				case 1:
					return new StackPropertyProperty(name, description, tag, instance, propertyInfo);
				}
			}
		}

		public static StackProperty CreateStackProperty(this FieldInfo fieldInfo, string name)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return new StackPropertyField(name, null, fieldInfo);
				}
				if (fieldInfo.IsStatic)
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		public static StackProperty CreateStackProperty(this FieldInfo fieldInfo, object instance, string name)
		{
			return ((instance == null) ? 0 : 1) switch
			{
				1 => new StackPropertyField(name, instance, fieldInfo), 
				_ => ((FieldInfo)(fieldInfo)).CreateStackProperty((string)(name)), 
			};
		}

		public static StackProperty CreateStackProperty(this FieldInfo fieldInfo, string name, string description, string tag)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (fieldInfo.IsStatic)
					{
						break;
					}
					return null;
				case 0:
					return new StackPropertyField(name, description, tag, null, fieldInfo);
				}
				num = 0;
			}
		}

		public static StackProperty CreateStackProperty(this FieldInfo fieldInfo, object instance, string name, string description, string tag)
		{
			return ((instance == null) ? 1 : 0) switch
			{
				0 => new StackPropertyField(name, description, tag, instance, fieldInfo), 
				_ => ((FieldInfo)(fieldInfo)).CreateStackProperty((string)(name), (string)(description), (string)(tag)), 
			};
		}

		public static StackCallable CreateStackCallable(this MethodInfo methodInfo)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return new StackMethod(null, methodInfo);
				}
				if (methodInfo.IsStatic)
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		public static StackCallable CreateStackCallable(this MethodInfo methodInfo, object instance)
		{
			return ((instance != null) ? 0 : 1) switch
			{
				0 => new StackMethod(instance, methodInfo), 
				_ => ((MethodInfo)(methodInfo)).CreateStackCallable(), 
			};
		}
	}
}
