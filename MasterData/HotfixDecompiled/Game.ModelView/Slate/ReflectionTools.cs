namespace Slate
{
	public static class ReflectionTools
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public System.Type type;

			public Func<System.Type, bool> <>9__0;

			internal bool <GetImplementationsOf>b__0(System.Type t)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (Slate.ReflectionTools.RTIsAbstract((System.Type)(t)) ? 1 : 0) == 0;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((!Slate.ReflectionTools.RTIsAssignableFrom((System.Type)(type), (System.Type)(t))) ? 0 : 2);
				}
			}
		}

		private const BindingFlags flagsEverything = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		private static List<Assembly> _loadedAssemblies;

		private static Dictionary<string, System.Type> typeMap = new Dictionary<string, System.Type>();

		private static Dictionary<System.Type, System.Type[]> subTypesMap = new Dictionary<System.Type, System.Type[]>();

		private static List<Assembly> loadedAssemblies
		{
			get
			{
				if (_loadedAssemblies == null)
				{
					switch (0)
					{
					}
					_loadedAssemblies = ((IEnumerable<Assembly>)(AppDomain.CurrentDomain.GetAssemblies())).ToList();
				}
				return _loadedAssemblies;
			}
		}

		public static System.Type GetType(string typeName)
		{
			int num = 2;
			System.Type value = default;
			int num2 = default;
			System.Type type4 = default;
			System.Type[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					value = System.Type.GetType(typeName);
					num = ((value != null) ? 3 : 1);
					break;
				case 3:
					return typeMap[typeName] = value;
				default:
					value = null;
					if (typeMap.TryGetValue(typeName, out value))
					{
						return value;
					}
					num = 0;
					break;
				case 1:
				{
					List<Assembly>.Enumerator enumerator = Slate.ReflectionTools.loadedAssemblies.GetEnumerator();
					try
					{
						while (true)
						{
							IL_014c:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										goto end_IL_010b;
									}
									switch (0)
									{
									}
									Assembly current = enumerator.Current;
									try
									{
										value = 0 switch
										{
											_ => current.GetType(typeName), 
										};
									}
									catch
									{
										switch (0)
										{
										}
										break;
									}
									num = 0;
									continue;
								}
								case 2:
									return typeMap[typeName] = value;
								default:
									if (value != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_014c;
								continue;
								end_IL_010b:
								break;
							}
							break;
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
					num = 5;
					while (true)
					{
						switch (num)
						{
						case 3:
							num2 = ExprUtility.Add((num2), (1));
							goto IL_0233;
						case 4:
							type4 = array[num2];
							num = ((!(type4.Name == typeName)) ? 3 : 1);
							break;
						default:
							array = Slate.ReflectionTools.GetAllTypes();
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0233;
						case 1:
							return typeMap[typeName] = type4;
						case 0:
							num = ((num2 >= array.Length) ? 2 : 4);
							break;
						case 2:
							{
								UnityEngine.Debug.LogError(($"Requested Type with name '{typeName}', could not be loaded"));
								return null;
							}
							IL_0233:
							num = 0;
							break;
						}
					}
				}
				}
			}
		}

		public static System.Type[] GetAllTypes()
		{
			switch (0)
			{
			default:
			{
				List<System.Type> list = new List<System.Type>();
				List<Assembly>.Enumerator enumerator = Slate.ReflectionTools.loadedAssemblies.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							switch (0)
							{
							}
							Assembly current = enumerator.Current;
							try
							{
								switch (0)
								{
								}
								list.AddRange(Slate.ReflectionTools.RTGetExportedTypes((Assembly)(current)));
							}
							catch
							{
								switch (0)
								{
								case 0:
									break;
								}
							}
							continue;
						}
						}
						break;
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
				return 0 switch
				{
					_ => list.ToArray(), 
				};
			}
			}
		}

		public static System.Type[] GetImplementationsOf(System.Type type)
		{
			int num = 0;
			<>c__DisplayClass8_0 obj = default;
			Func<System.Type, bool> func = default;
			System.Type[] array = default;
			List<System.Type> list2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					obj = new <>c__DisplayClass8_0();
					obj.type = type;
					System.Type[] value = null;
					if (subTypesMap.TryGetValue(obj.type, out value))
					{
						return value;
					}
					break;
				}
				case 1:
				{
					List<System.Type> list = new List<System.Type>();
					List<Assembly>.Enumerator enumerator = Slate.ReflectionTools.loadedAssemblies.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								Assembly current = enumerator.Current;
								try
								{
									num = 2;
									while (true)
									{
										List<System.Type> list3;
										System.Type[] array2;
										Func<System.Type, bool> func2;
										switch (num)
										{
										default:
											list3 = list;
											array2 = Slate.ReflectionTools.RTGetExportedTypes((Assembly)(current));
											func2 = obj.<>9__0;
											if (func2 == null)
											{
												func = func2;
												array = array2;
												list2 = list3;
												num = 1;
												continue;
											}
											goto IL_0100;
										case 1:
											list3 = list2;
											array2 = array;
											func2 = (obj.<>9__0 = obj.<GetImplementationsOf>b__0);
											goto IL_0100;
										case 0:
											{
												list2.AddRange(((IEnumerable<System.Type>)(array)).Where((Func<System.Type, bool>)(func)));
												break;
											}
											IL_0100:
											func = func2;
											array = array2;
											list2 = list3;
											num = 0;
											continue;
										}
										break;
									}
								}
								catch
								{
									switch (0)
									{
									case 0:
										break;
									}
								}
								continue;
							}
							}
							break;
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
					return 0 switch
					{
						_ => subTypesMap[obj.type] = list.ToArray(), 
					};
				}
				}
				num = 1;
			}
		}

		private static System.Type[] RTGetExportedTypes(this Assembly asm)
		{
			return asm.GetExportedTypes();
		}

		public static string FriendlyName(this System.Type type)
		{
						goto __obf_state_368_default;
			__obf_state_368_default:
				if (type == null)
				{
					return "NULL";
				}
				goto __obf_state_368_1;
			__obf_state_368_1:
				if (type == typeof(float))
				{
					return "Float";
				}
				goto __obf_state_368_3;
			__obf_state_368_3:
				if (type == typeof(int))
				{
					return "Integer";
				}
				goto __obf_state_368_0;
			__obf_state_368_0:
				return type.Name;


		}

		public static bool RTIsStatic(this PropertyInfo propertyInfo)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 5:
					if (!Slate.ReflectionTools.RTGetGetMethod((PropertyInfo)(propertyInfo)).IsStatic)
					{
						goto IL_002e;
					}
					num = 1;
					break;
				default:
					if (propertyInfo.CanRead)
					{
						num = 5;
						break;
					}
					goto IL_002e;
				case 2:
					num = (propertyInfo.CanWrite ? 3 : 0);
					break;
				case 3:
					return Slate.ReflectionTools.RTGetSetMethod((PropertyInfo)(propertyInfo)).IsStatic;
				case 1:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_002e:
					num = 2;
					break;
				}
			}
		}

		public static bool RTIsAbstract(this System.Type type)
		{
			return type.IsAbstract;
		}

		public static bool RTIsSubclassOf(this System.Type type, System.Type other)
		{
			return type.IsSubclassOf(other);
		}

		public static bool RTIsAssignableFrom(this System.Type type, System.Type second)
		{
			return type.IsAssignableFrom(second);
		}

		public static FieldInfo RTGetField(this System.Type type, string name)
		{
			return type.GetField(name, (BindingFlags)60);
		}

		public static PropertyInfo RTGetProperty(this System.Type type, string name)
		{
			return type.GetProperty(name, (BindingFlags)60);
		}

		public static MethodInfo RTGetMethod(this System.Type type, string name)
		{
			return type.GetMethod(name, (BindingFlags)60);
		}

		public static FieldInfo[] RTGetFields(this System.Type type)
		{
			return type.GetFields((BindingFlags)60);
		}

		public static PropertyInfo[] RTGetProperties(this System.Type type)
		{
			return type.GetProperties((BindingFlags)60);
		}

		public static MethodInfo RTGetGetMethod(this PropertyInfo prop)
		{
			return prop.GetGetMethod();
		}

		public static MethodInfo RTGetSetMethod(this PropertyInfo prop)
		{
			return prop.GetSetMethod();
		}

		public static System.Type RTReflectedType(this System.Type type)
		{
			return type.ReflectedType;
		}

		public static System.Type RTReflectedType(this MemberInfo member)
		{
			return member.ReflectedType;
		}

		public static T RTGetAttribute<T>(this System.Type type, bool inherited) where T : Attribute
		{
			return (T)((IEnumerable<object>)(type.GetCustomAttributes(typeof(T), inherited))).FirstOrDefault();
		}

		public static T RTGetAttribute<T>(this MemberInfo member, bool inherited) where T : Attribute
		{
			return (T)((IEnumerable<object>)(member.GetCustomAttributes(typeof(T), inherited))).FirstOrDefault();
		}

		public static bool RTIsDefined<T>(this MemberInfo member, bool inherited) where T : Attribute
		{
			return member.IsDefined(typeof(T), inherited);
		}

		public static T RTCreateDelegate<T>(this MethodInfo method, object instance)
		{
			return (T)(object)Delegate.CreateDelegate(typeof(T), instance, method);
		}

		public static Action<T, TValue> GetFieldOrPropSetter<T, TValue>(MemberInfo info)
		{
			return (T x, TValue v) =>
			{
				Slate.ReflectionTools.RTSetFieldOrPropValue((MemberInfo)(info), (x), (v), (-1));
			};
		}

		public static MemberInfo[] RTGetFieldsAndProps(this System.Type type)
		{
			List<MemberInfo> list = new List<MemberInfo>();
			list.AddRange(Slate.ReflectionTools.RTGetFields((System.Type)(type)));
			list.AddRange(Slate.ReflectionTools.RTGetProperties((System.Type)(type)));
			return list.ToArray();
		}

		public static MemberInfo RTGetFieldOrProp(this System.Type type, string name)
		{
			int num = 1;
			MemberInfo memberInfo;
			while (true)
			{
				switch (num)
				{
				case 0:
					memberInfo = Slate.ReflectionTools.RTGetProperty((System.Type)(type), (string)(name));
					break;
				default:
					memberInfo = ((System.Type)(type)).RTGetField((string)(name));
					if (memberInfo == null)
					{
						goto IL_0045;
					}
					break;
				}
				break;
				IL_0045:
				num = 0;
			}
			return memberInfo;
		}

		public static object RTGetFieldOrPropValue(this MemberInfo member, object instance, int index = -1)
		{
			int num = 4;
			object obj3 = default;
			PropertyInfo propertyInfo3 = default;
			PropertyInfo propertyInfo = default;
			object obj = default;
			object index2 = default;
			while (true)
			{
				PropertyInfo propertyInfo2;
				object obj2;
				object obj4;
				switch (num)
				{
				case 1:
				{
					PropertyInfo obj5 = member as PropertyInfo;
					if (index != -1)
					{
						obj3 = instance;
						propertyInfo3 = obj5;
						num = 0;
					}
					else
					{
						obj3 = instance;
						propertyInfo3 = obj5;
						num = 2;
					}
					continue;
				}
				case 6:
					if (member is PropertyInfo)
					{
						num = 1;
						continue;
					}
					return null;
				default:
					num = ((!(member is FieldInfo)) ? 6 : 3);
					continue;
				case 3:
					return (member as FieldInfo).GetValue(instance);
				case 0:
					propertyInfo2 = propertyInfo3;
					obj2 = obj3;
					obj4 = new object[1];
					((object[])obj4)[0] = index;
					break;
				case 2:
					propertyInfo2 = propertyInfo3;
					obj2 = obj3;
					obj4 = null;
					break;
				case 5:
					return propertyInfo.GetValue(obj, (object[])index2);
				}
				index2 = obj4;
				obj = obj2;
				propertyInfo = propertyInfo2;
				num = 5;
			}
		}

		public static void RTSetFieldOrPropValue(this MemberInfo member, object instance, object value, int index = -1)
		{
			int num = 0;
			object obj5 = default;
			object obj3 = default;
			PropertyInfo propertyInfo3 = default;
			PropertyInfo propertyInfo = default;
			object obj = default;
			object value2 = default;
			object index2 = default;
			while (true)
			{
				PropertyInfo propertyInfo2;
				object obj2;
				object obj4;
				object obj6;
				switch (num)
				{
				case 4:
				{
					PropertyInfo obj7 = member as PropertyInfo;
					if (index != -1)
					{
						obj5 = value;
						obj3 = instance;
						propertyInfo3 = obj7;
						num = 5;
					}
					else
					{
						obj5 = value;
						obj3 = instance;
						propertyInfo3 = obj7;
						num = 3;
					}
					break;
				}
				case 2:
					(member as FieldInfo).SetValue(instance, value);
					goto IL_0082;
				case 5:
					propertyInfo2 = propertyInfo3;
					obj2 = obj3;
					obj4 = obj5;
					obj6 = new object[1];
					((object[])obj6)[ExprUtility.Multiply((-1691519837), (0))] = index;
					goto IL_00f3;
				case 6:
					if (member is PropertyInfo)
					{
						num = 4;
						break;
					}
					return;
				default:
					if (member is FieldInfo)
					{
						num = 2;
						break;
					}
					goto IL_0082;
				case 3:
					propertyInfo2 = propertyInfo3;
					obj2 = obj3;
					obj4 = obj5;
					obj6 = null;
					goto IL_00f3;
				case 1:
					{
						propertyInfo.SetValue(obj, value2, (object[])index2);
						return;
					}
					IL_0082:
					num = 6;
					break;
					IL_00f3:
					index2 = obj6;
					value2 = obj4;
					obj = obj2;
					propertyInfo = propertyInfo2;
					num = 1;
					break;
				}
			}
		}

		public static System.Type RTGetFieldOrPropType(this MemberInfo member)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (member as PropertyInfo).PropertyType;
				case 1:
					if (member is PropertyInfo)
					{
						num = 2;
						break;
					}
					return null;
				default:
					num = ((!(member is FieldInfo)) ? 1 : 3);
					break;
				case 3:
					return (member as FieldInfo).FieldType;
				}
			}
		}

		public static MemberInfo GetRelativeMember(object root, string path)
		{
			if (root != null)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return Slate.ReflectionTools.GetRelativeMember((System.Type)(root.GetType()), (string)(path));
					}
					if (string.IsNullOrEmpty(path))
					{
						break;
					}
					num = 0;
				}
			}
			return null;
		}

		public static MemberInfo GetRelativeMember(System.Type type, string path)
		{
			int num = 2;
			string[] array = default;
			int num2 = default;
			string[] array2 = default;
			MemberInfo memberInfo = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return Slate.ReflectionTools.RTGetFieldOrProp((System.Type)(type), (string)(array[ExprUtility.Multiply((-1691519837), (0))]));
				case 8:
					if (!string.IsNullOrEmpty(path))
					{
						num = 5;
						break;
					}
					goto IL_0046;
				default:
					if (!(type == null))
					{
						num = 8;
						break;
					}
					goto IL_0046;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0074;
				case 1:
					array2 = array;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0074;
				case 3:
					type = Slate.ReflectionTools.RTGetFieldOrPropType((MemberInfo)(memberInfo));
					if (type == null)
					{
						return null;
					}
					num = 0;
					break;
				case 6:
				{
					string text = array2[num2];
					memberInfo = Slate.ReflectionTools.RTGetFieldOrProp((System.Type)(type), (string)(text));
					if (!(memberInfo == null))
					{
						num = 3;
						break;
					}
					return null;
				}
				case 4:
					if (num2 < array2.Length)
					{
						num = 6;
						break;
					}
					return memberInfo;
				case 5:
					{
						memberInfo = null;
						array = path.Split((char)ExprUtility.Xor((-1358065151), (-1358065105)), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
						num = ((array.Length == (1)) ? 7 : 1);
						break;
					}
					IL_0046:
					return null;
					IL_0074:
					num = 4;
					break;
				}
			}
		}

		public static object GetRelativeMemberParent(object root, string path)
		{
			if (root != null)
			{
				int num = 3;
				MemberInfo memberInfo = default;
				string[] array = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						memberInfo = Slate.ReflectionTools.RTGetFieldOrProp((System.Type)(root.GetType()), (string)(array[ExprUtility.Multiply((-1691519837), (0))]));
						if (memberInfo == null)
						{
							return null;
						}
						num = 2;
						continue;
					case 0:
						array = path.Split((char)(46), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
						if (array.Length == (1))
						{
							return root;
						}
						num = 1;
						continue;
					case 2:
						root = Slate.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(memberInfo), (root), (-1));
						return Slate.ReflectionTools.GetRelativeMemberParent((root), (string)(string.Join(".", array, 1, array.Length - (1))));
					}
					if (!string.IsNullOrEmpty(path))
					{
						num = 0;
						continue;
					}
					break;
				}
			}
			return null;
		}

		public static string GetMemberPath<T, TResult>(Expression<Func<T, TResult>> func)
		{
			string text = ((LambdaExpression)(func)).Body.ToString();
			return text.Substring(text.IndexOf((char)(46)) + (1));
		}

		public static string[] GetMemberPaths(System.Type type, Predicate<System.Type> shouldInclude, Predicate<System.Type> shouldContinue, string currentPath = "", List<System.Type> recursionCheck = null)
		{
			int num = 17;
			int num2 = default;
			FieldInfo fieldInfo = default;
			FieldInfo[] fields = default;
			PropertyInfo propertyInfo = default;
			PropertyInfo[] properties = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a6;
				case 8:
					fieldInfo = fields[num2];
					num = (shouldInclude(fieldInfo.FieldType) ? 7 : 18);
					break;
				case 15:
					num = (recursionCheck.Contains(type) ? 3 : 5);
					break;
				case 16:
					num = ((num2 < fields.Length) ? 8 : 19);
					break;
				case 0:
					if (propertyInfo.CanRead)
					{
						num = 12;
						break;
					}
					goto IL_014e;
				case 2:
					if (shouldInclude(propertyInfo.PropertyType))
					{
						num = 11;
						break;
					}
					goto IL_00ca;
				case 4:
					propertyInfo = properties[num2];
					if (propertyInfo.CanRead)
					{
						num = 9;
						break;
					}
					goto IL_00ca;
				case 9:
					if (propertyInfo.CanWrite)
					{
						num = 2;
						break;
					}
					goto IL_00ca;
				case 7:
					list.Add(currentPath + fieldInfo.Name);
					goto IL_0142;
				case 6:
					num2 += 1;
					goto IL_019a;
				case 13:
					list.AddRange(Slate.ReflectionTools.GetMemberPaths((System.Type)(fieldInfo.FieldType), (Predicate<System.Type>)(shouldInclude), (Predicate<System.Type>)(shouldContinue), (string)(currentPath + fieldInfo.Name + "."), (List<System.Type>)(recursionCheck)));
					goto IL_0142;
				case 12:
					if (shouldContinue(propertyInfo.PropertyType))
					{
						num = 10;
						break;
					}
					goto IL_014e;
				case 14:
					num = ((num2 >= properties.Length) ? 1 : 4);
					break;
				case 3:
					return list.ToArray();
				case 5:
					recursionCheck.Add(type);
					properties = type.GetProperties((BindingFlags)(20));
					num2 = 0;
					goto IL_00a6;
				case 10:
					list.AddRange(Slate.ReflectionTools.GetMemberPaths((System.Type)(propertyInfo.PropertyType), (Predicate<System.Type>)(shouldInclude), (Predicate<System.Type>)(shouldContinue), (string)(currentPath + propertyInfo.Name + "."), (List<System.Type>)(recursionCheck)));
					goto IL_014e;
				default:
					list = new List<string>();
					if (recursionCheck == null)
					{
						recursionCheck = new List<System.Type>();
					}
					num = 15;
					break;
				case 18:
					if (shouldContinue(fieldInfo.FieldType))
					{
						num = 13;
						break;
					}
					goto IL_0142;
				case 11:
					list.Add(currentPath + propertyInfo.Name);
					goto IL_014e;
				case 1:
					fields = type.GetFields((BindingFlags)(20));
					num2 = 0;
					goto IL_019a;
				case 19:
					{
						return list.ToArray();
					}
					IL_00ca:
					num = 0;
					break;
					IL_014e:
					num = 20;
					break;
					IL_019a:
					num = 16;
					break;
					IL_0142:
					num = 6;
					break;
					IL_00a6:
					num = 14;
					break;
				}
			}
		}
	}
}
