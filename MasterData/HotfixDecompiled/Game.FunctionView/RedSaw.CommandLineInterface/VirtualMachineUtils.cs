namespace RedSaw.CommandLineInterface
{
	public static class VirtualMachineUtils
	{
		public static object GetElement(object arrlike, int index)
		{
			int num = 3;
			IList list = default;
			Array array = default;
			MethodInfo methodInfo = default;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					list = arrlike as IList;
					num = ((list == null) ? 11 : 14);
					break;
				case 5:
					throw new CommandExecuteException("cannot index null object");
				case 6:
					array = arrlike as Array;
					num = ((array == null) ? 5 : 13);
					break;
				case 7:
					throw new CommandExecuteException($"index out of range: {index}");
				case 4:
					if (index < array.Length)
					{
						num = 1;
						break;
					}
					goto IL_008a;
				case 13:
					if (index >= 0)
					{
						num = 4;
						break;
					}
					goto IL_008a;
				case 8:
				{
					MethodInfo methodInfo2 = methodInfo;
					object[] array2 = new object[ExprUtility.Xor((-2097817526), (-2097817525))];
					array2[0] = index;
					return methodInfo2.Invoke(arrlike, array2);
				}
				case 1:
					return array.GetValue(index);
				case 10:
					throw new CommandExecuteException($"index out of range: {index}");
				case 0:
					if (index < list.Count)
					{
						num = 2;
						break;
					}
					goto IL_01e8;
				case 14:
					if (index >= 0)
					{
						num = 0;
						break;
					}
					goto IL_01e8;
				default:
					type2 = arrlike.GetType();
					num = ((!type2.IsSZArray) ? 9 : 6);
					break;
				case 2:
					return list[index];
				case 11:
					methodInfo = ((System.Type)(type2)).GetGetterMethod<int>();
					num = ((!(methodInfo != null)) ? 12 : 8);
					break;
				case 12:
					{
						throw new CommandExecuteException($"cannot index object of type {type2}");
					}
					IL_008a:
					num = 10;
					break;
					IL_01e8:
					num = 7;
					break;
				}
			}
		}

		public static object GetElement(object dictlike, object key)
		{
			int num = ((key == null) ? 4 : 5);
			System.Type type2 = default;
			MethodInfo methodInfo2 = default;
			IDictionary dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!type2.GenericTypeArguments[0].IsAssignableFrom(key.GetType())) ? 6 : 3);
					break;
				case 0:
				{
					MethodInfo methodInfo = methodInfo2;
					object[] array = new object[1];
					array[0] = key;
					return methodInfo.Invoke(dictlike, array);
				}
				case 8:
					methodInfo2 = ((System.Type)(type2)).GetGetterMethod((System.Type)(key.GetType()));
					num = ((!(methodInfo2 != null)) ? 2 : 0);
					break;
				case 7:
					if (type2.IsGenericType)
					{
						num = 1;
						break;
					}
					goto IL_00ee;
				case 3:
					return dictionary[key];
				case 6:
					throw new CommandExecuteException($"cannot index object of type {type2} by {key.GetType()}");
				default:
					throw new CommandExecuteException("cannot index object by null");
				case 5:
					type2 = dictlike.GetType();
					dictionary = dictlike as IDictionary;
					if (dictionary != null)
					{
						num = 7;
						break;
					}
					goto IL_00ee;
				case 2:
					{
						throw new CommandExecuteException($"cannot index object of type {type2}");
					}
					IL_00ee:
					num = 8;
					break;
				}
			}
		}

		public static void SetElement(object arrlike, int index, object value)
		{
			int num = 18;
			System.Type type2 = default;
			System.Type type7 = default;
			System.Type type6 = default;
			IList list = default;
			MethodInfo methodInfo = default;
			Array array = default;
			System.Type type5 = default;
			System.Type type3 = default;
			ParameterInfo[] parameters = default;
			System.Type type4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					throw new CommandExecuteException($"cannot set null to element of \"{type2}\" object");
				case 23:
					type7 = type6;
					num = ((value != null) ? 19 : 3);
					break;
				case 33:
					list = arrlike as IList;
					if (list != null)
					{
						num = 17;
						break;
					}
					goto IL_03b9;
				case 29:
					num = (type2.IsGenericType ? 12 : 13);
					break;
				case 1:
					methodInfo = ((System.Type)(type2)).GetGetterMethod<int>();
					num = ((methodInfo != null) ? 9 : 2);
					break;
				case 16:
					throw new CommandExecuteException($"index out of range: {index}");
				case 21:
					if (index >= array.Length)
					{
						goto IL_0137;
					}
					num = 31;
					break;
				case 28:
					array.SetValue(null, index);
					return;
				case 20:
				{
					MethodInfo methodInfo2 = methodInfo;
					object[] array2 = new object[2];
					array2[ExprUtility.Multiply((-1691519837), (0))] = index;
					array2[ExprUtility.Xor((-2097817526), (-2097817525))] = value;
					methodInfo2.Invoke(arrlike, array2);
					return;
				}
				case 27:
					throw new CommandExecuteException($"cannot set null to element of \"{type2}\" object");
				case 31:
				{
					System.Type elementType = type2.GetElementType();
					if ((object)elementType == null)
					{
						type6 = elementType;
						num = 10;
					}
					else
					{
						type6 = elementType;
						num = 23;
					}
					break;
				}
				case 14:
					throw new CommandExecuteException($"cannot set \"{type5}\" to element of \"{type2}\" object");
				case 17:
					if (index >= 0)
					{
						num = 24;
						break;
					}
					goto IL_014f;
				case 5:
					num = (((System.Type)(type3)).IsNullable() ? 15 : 0);
					break;
				case 15:
					list[index] = null;
					return;
				case 24:
					if (index < list.Count)
					{
						num = 29;
						break;
					}
					goto IL_014f;
				case 3:
					num = ((!((System.Type)(type7)).IsNullable()) ? 27 : 28);
					break;
				case 10:
					throw new CommandExecuteException("invalid element type");
				default:
					type2 = arrlike.GetType();
					num = (type2.IsSZArray ? 30 : 33);
					break;
				case 6:
				{
					MethodInfo methodInfo3 = methodInfo;
					object[] array3 = new object[2];
					array3[0] = index;
					methodInfo3.Invoke(arrlike, array3);
					return;
				}
				case 4:
					num = ((!((System.Type)(parameters[ExprUtility.Xor((-2097817526), (-2097817525))].ParameterType)).IsNullable()) ? 8 : 6);
					break;
				case 30:
					array = arrlike as Array;
					num = ((array != null) ? 34 : 32);
					break;
				case 25:
					type5 = value.GetType();
					num = ((!type3.IsAssignableFrom(type5)) ? 14 : 22);
					break;
				case 13:
					list[index] = value;
					goto IL_03b9;
				case 26:
					throw new CommandExecuteException($"cannot set \"{type4}\" to element of \"{type2}\" object");
				case 12:
					type3 = type2.GenericTypeArguments[0];
					num = ((value != null) ? 25 : 5);
					break;
				case 7:
					type4 = value.GetType();
					num = (parameters[1].ParameterType.IsAssignableFrom(type4) ? 20 : 26);
					break;
				case 8:
					throw new CommandExecuteException($"cannot set null to element of \"{type2}\" object");
				case 32:
					throw new CommandExecuteException($"cannot set element of \"{type2}\" object");
				case 22:
					list[index] = value;
					return;
				case 11:
					throw new CommandExecuteException($"index out of range: {index}");
				case 19:
					array.SetValue(value, index);
					return;
				case 34:
					if (index >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 21;
						break;
					}
					goto IL_0137;
				case 9:
					parameters = methodInfo.GetParameters();
					num = ((value != null) ? 7 : 4);
					break;
				case 2:
					{
						throw new CommandExecuteException($"cannot set element of \"{type2}\" object");
					}
					IL_014f:
					num = 11;
					break;
					IL_03b9:
					num = 1;
					break;
					IL_0137:
					num = 16;
					break;
				}
			}
		}

		public static void SetElement(object dictlike, object key, object value)
		{
			int num = 18;
			IDictionary dictionary = default;
			System.Type type4 = default;
			System.Type type2 = default;
			ParameterInfo[] parameters = default;
			MethodInfo methodInfo = default;
			System.Type type3 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					dictionary[key] = null;
					return;
				case 19:
					num = ((!type4.IsAssignableFrom(value.GetType())) ? 6 : 10);
					break;
				case 12:
					throw new CommandExecuteException($"cannot set null to element of \"{type2}\" object");
				case 11:
					parameters = methodInfo.GetParameters();
					num = ((value != null) ? 2 : 17);
					break;
				case 16:
					methodInfo = ((System.Type)(type2)).GetSetterMethod((System.Type)(type3));
					num = ((!(methodInfo != null)) ? 7 : 11);
					break;
				case 6:
					throw new CommandExecuteException($"cannot set \"{value.GetType()}\" to element of \"{type2}\" object");
				case 10:
					dictionary[key] = value;
					return;
				case 9:
					throw new CommandExecuteException($"cannot set null to element of \"{type2}\" object");
				case 1:
					num = ((!type2.GenericTypeArguments[0].IsAssignableFrom(type3)) ? 3 : 0);
					break;
				case 3:
					throw new CommandExecuteException($"\"{type3}\" cannot be index of \"{type2}\" object");
				case 8:
					if (type2.IsGenericType)
					{
						num = 1;
						break;
					}
					goto IL_0100;
				case 14:
				{
					MethodInfo methodInfo3 = methodInfo;
					object[] array2 = new object[2];
					array2[0] = key;
					methodInfo3.Invoke(dictlike, array2);
					return;
				}
				case 5:
					num = (((System.Type)(type4)).IsNullable() ? 13 : 12);
					break;
				case 4:
					throw new CommandExecuteException($"cannot set \"{value.GetType()}\" to element of \"{type2}\" object");
				case 2:
					num = (parameters[1].ParameterType.IsAssignableFrom(value.GetType()) ? 15 : 4);
					break;
				default:
					type2 = dictlike.GetType();
					type3 = key.GetType();
					dictionary = type2 as IDictionary;
					if (dictionary != null)
					{
						num = 8;
						break;
					}
					goto IL_0100;
				case 15:
				{
					MethodInfo methodInfo2 = methodInfo;
					object[] array = new object[2];
					array[ExprUtility.Multiply((-1691519837), (0))] = key;
					array[1] = value;
					methodInfo2.Invoke(dictlike, array);
					return;
				}
				case 0:
					type4 = type2.GenericTypeArguments[ExprUtility.Xor((-2097817526), (-2097817525))];
					num = ((value != null) ? 19 : 5);
					break;
				case 17:
					num = (((System.Type)(parameters[1].ParameterType)).IsNullable() ? 14 : 9);
					break;
				case 7:
					{
						throw new CommandExecuteException($"cannot set element of \"{type2}\" object");
					}
					IL_0100:
					num = 16;
					break;
				}
			}
		}

		public static System.Type GetElementTypeOfArray(object instance)
		{
			int num = 1;
			MethodInfo methodInfo = default;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					methodInfo = ((System.Type)(type2)).GetSetterMethod<int>();
					if (methodInfo != null)
					{
						num = 6;
						break;
					}
					return null;
				case 0:
					if (instance is IList)
					{
						num = 5;
						break;
					}
					goto IL_0063;
				case 5:
					if (type2.IsGenericType)
					{
						num = 4;
						break;
					}
					goto IL_0063;
				case 4:
					return type2.GenericTypeArguments[0];
				default:
					type2 = instance.GetType();
					num = ((!type2.IsSZArray) ? 0 : 2);
					break;
				case 6:
					return methodInfo.GetParameters()[1].ParameterType;
				case 2:
					{
						return type2.GetElementType();
					}
					IL_0063:
					num = 3;
					break;
				}
			}
		}

		public static System.Type GetElementTypeOfDict(object instance, System.Type indexType)
		{
			System.Type type2 = default;
			MethodInfo methodInfo = default;
						goto __obf_state_12_default;
			__obf_state_12_default:
				type2 = instance.GetType();
				if (instance is IDictionary)
				{
					goto __obf_state_12_5;
				}
				goto IL_003f;
			__obf_state_12_5:
				if (type2.IsGenericType)
				{
					goto __obf_state_12_2;
				}
				goto IL_003f;
			__obf_state_12_1:
				return type2.GenericTypeArguments[1];
			__obf_state_12_2:
				if (type2.GenericTypeArguments[0].IsAssignableFrom(indexType))
				{
					goto __obf_state_12_1;
				}
				goto IL_003f;
			__obf_state_12_4:
				return methodInfo.GetParameters()[ExprUtility.Xor((-2097817526), (-2097817525))].ParameterType;
			__obf_state_12_0:
				{
					methodInfo = ((System.Type)(type2)).GetSetterMethod((System.Type)(indexType));
					if (methodInfo != null)
					{
						goto __obf_state_12_4;
					}
					return null;
				}
			IL_003f:
				goto __obf_state_12_0;


		}
	}
}
