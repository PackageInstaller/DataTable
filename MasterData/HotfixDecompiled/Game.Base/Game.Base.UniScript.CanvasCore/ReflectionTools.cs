namespace Game.Base.UniScript.CanvasCore
{
	public static class ReflectionTools
	{
		private sealed class AssemblyTypeCache
		{
			public readonly Assembly[] Assemblies;

			public readonly Type[] AllTypes;

			public AssemblyTypeCache(Assembly[] assemblies, Type[] allTypes)
			{
				Assemblies = assemblies;
				AllTypes = allTypes;
			}
		}

		public enum MethodType
		{
			Normal,
			PropertyAccessor,
			Event,
			Operator
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<object[]> <>9__31_0;

			public static Func<ParameterInfo, Type> <>9__115_0;

			public static Func<ParameterInfo, Type> <>9__123_0;

			internal object[] <FlushMem>b__31_0()
			{
				return new object[ExprUtility.Xor((-2097817526), (-2097817525))];
			}

			internal Type <RTCreateDelegate>b__115_0(ParameterInfo p)
			{
				return p.ParameterType;
			}

			internal Type <GetBaseDefinition>b__123_0(ParameterInfo p)
			{
				return p.ParameterType;
			}
		}

		[CompilerGenerated]
		private sealed class <RTGetAttributesRecursive>d__112<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : Attribute
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			private Type type;

			public Type <>3__type;

			private Type <current>5__2;

			T IEnumerator<T>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <RTGetAttributesRecursive>d__112(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				if (num != 0)
				{
					if (num != (1))
					{
						return (byte)(0) != 0;
					}
					<>1__state = -1;
					goto IL_0094;
				}
				<>1__state = -1;
				<current>5__2 = type;
				goto IL_00a5;
				IL_0094:
				<current>5__2 = <current>5__2.BaseType;
				goto IL_00a5;
				IL_00a5:
				if (<current>5__2 != null)
				{
					T val = <current>5__2.RTGetAttribute<T>((byte)(0) != 0);
					if (val != null)
					{
						<>2__current = val;
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					goto IL_0094;
				}
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				<RTGetAttributesRecursive>d__112<T> obj;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
				}
				else
				{
					obj = new <RTGetAttributesRecursive>d__112<T>(ExprUtility.Multiply((-1691519837), (0)));
				}
				obj.type = <>3__type;
				return obj;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<T>)this).GetEnumerator();
			}
		}

		public const BindingFlags FLAGS_ALL = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;

		public const BindingFlags FLAGS_ALL_DECLARED = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		private static readonly object _typeCacheLock;

		private static volatile AssemblyTypeCache _typeCache;

		private static ThreadLocal<object[]> _tempArgs;

		private static ConcurrentDictionary<string, Type> _typesMap;

		private static ConcurrentDictionary<Type, Type[]> _subTypesMap;

		private static ConcurrentDictionary<MethodBase, MethodType> _methodSpecialType;

		private static ConcurrentDictionary<Type, string> _typeFriendlyName;

		private static ConcurrentDictionary<Type, string> _typeFriendlyNameCompileSafe;

		private static ConcurrentDictionary<MethodBase, string> _methodSignatures;

		private static ConcurrentDictionary<Type, ConstructorInfo[]> _typeConstructors;

		private static ConcurrentDictionary<Type, MethodInfo[]> _typeMethods;

		private static ConcurrentDictionary<Type, FieldInfo[]> _typeFields;

		private static ConcurrentDictionary<Type, PropertyInfo[]> _typeProperties;

		private static ConcurrentDictionary<Type, EventInfo[]> _typeEvents;

		private static ConcurrentDictionary<(Type, string), MemberInfo> _fieldOrPropByName;

		private static ConcurrentDictionary<Type, object[]> _typeAttributes;

		private static ConcurrentDictionary<MemberInfo, object[]> _memberAttributes;

		private static ConcurrentDictionary<MemberInfo, bool> _obsoleteCache;

		private static ConcurrentDictionary<Type, MethodInfo[]> _typeExtensions;

		private static ConcurrentDictionary<Type, Type[]> _genericArgsTypeCache;

		private static ConcurrentDictionary<MethodInfo, Type[]> _genericArgsMathodCache;

		public static readonly Dictionary<string, string> op_FriendlyNamesLong;

		public static readonly Dictionary<string, string> op_FriendlyNamesShort;

		public static readonly Dictionary<string, string> op_CSharpAliases;

		public const string METHOD_SPECIAL_NAME_GET = "get_";

		public const string METHOD_SPECIAL_NAME_SET = "set_";

		public const string METHOD_SPECIAL_NAME_ADD = "add_";

		public const string METHOD_SPECIAL_NAME_REMOVE = "remove_";

		public const string METHOD_SPECIAL_NAME_OP = "op_";

		private static Assembly[] loadedAssemblies => ReflectionTools.GetTypeCache().Assemblies;

		static ReflectionTools()
		{
			_typeCacheLock = new object();
			op_FriendlyNamesLong = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			{
				{ "op_Equality", "Equal" },
				{ "op_Inequality", "Not Equal" },
				{ "op_GreaterThan", "Greater" },
				{ "op_LessThan", "Less" },
				{ "op_GreaterThanOrEqual", "Greater Or Equal" },
				{ "op_LessThanOrEqual", "Less Or Equal" },
				{ "op_Addition", "Add" },
				{ "op_Subtraction", "Subtract" },
				{ "op_Division", "Divide" },
				{ "op_Multiply", "Multiply" },
				{ "op_UnaryNegation", "Negate" },
				{ "op_UnaryPlus", "Positive" },
				{ "op_Increment", "Increment" },
				{ "op_Decrement", "Decrement" },
				{ "op_LogicalNot", "NOT" },
				{ "op_OnesComplement", "Complements" },
				{ "op_False", "FALSE" },
				{ "op_True", "TRUE" },
				{ "op_Modulus", "MOD" },
				{ "op_BitwiseAnd", "AND" },
				{ "op_BitwiseOR", "OR" },
				{ "op_LeftShift", "Shift Left" },
				{ "op_RightShift", "Shift Right" },
				{ "op_ExclusiveOr", "XOR" },
				{ "op_Implicit", "Convert" },
				{ "op_Explicit", "Convert" }
			};
			op_FriendlyNamesShort = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			{
				{ "op_Equality", "=" },
				{ "op_Inequality", "≠" },
				{ "op_GreaterThan", ">" },
				{ "op_LessThan", "<" },
				{ "op_GreaterThanOrEqual", "≥" },
				{ "op_LessThanOrEqual", "≤" },
				{ "op_Addition", "+" },
				{ "op_Subtraction", "-" },
				{ "op_Division", "÷" },
				{ "op_Multiply", "×" },
				{ "op_UnaryNegation", "Negate" },
				{ "op_UnaryPlus", "Positive" },
				{ "op_Increment", "++" },
				{ "op_Decrement", "--" },
				{ "op_LogicalNot", "NOT" },
				{ "op_OnesComplement", "~" },
				{ "op_False", "FALSE" },
				{ "op_True", "TRUE" },
				{ "op_Modulus", "MOD" },
				{ "op_BitwiseAnd", "AND" },
				{ "op_BitwiseOR", "OR" },
				{ "op_LeftShift", "<<" },
				{ "op_RightShift", ">>" },
				{ "op_ExclusiveOr", "XOR" },
				{ "op_Implicit", "Convert" },
				{ "op_Explicit", "Convert" }
			};
			op_CSharpAliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			{
				{ "!=", "≠" },
				{ ">=", "≥" },
				{ "<=", "≤" },
				{ "/", "÷" },
				{ "*", "×" }
			};
			ReflectionTools.FlushMem();
		}

		public static void CollectAllTypes()
		{
			ReflectionTools.ReplaceTypeCache((AppDomain.CurrentDomain.GetAssemblies()));
		}

		private static AssemblyTypeCache GetTypeCache()
		{
			int num = 1;
			AssemblyTypeCache result = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					AssemblyTypeCache typeCache = _typeCache;
					if (typeCache != null)
					{
						return typeCache;
					}
					break;
				}
				case 0:
				{
					object typeCacheLock = _typeCacheLock;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 0;
						while (true)
						{
							AssemblyTypeCache assemblyTypeCache;
							switch (num)
							{
							default:
								System.Threading.Monitor.Enter(typeCacheLock, ref lockTaken);
								assemblyTypeCache = _typeCache;
								if (assemblyTypeCache == null)
								{
									result = assemblyTypeCache;
									num = 1;
									break;
								}
								goto IL_00a8;
							case 1:
								assemblyTypeCache = ReflectionTools.ReplaceTypeCacheLocked((AppDomain.CurrentDomain.GetAssemblies()));
								goto IL_00a8;
							case 2:
								{
									return result;
								}
								IL_00a8:
								result = assemblyTypeCache;
								num = 2;
								break;
							}
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(typeCacheLock);
						}
					}
				}
				}
				num = 0;
			}
		}

		private static void ReplaceTypeCache(Assembly[] assemblies)
		{
			switch (0)
			{
			}
			object typeCacheLock = _typeCacheLock;
			bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			try
			{
				switch (0)
				{
				}
				System.Threading.Monitor.Enter(typeCacheLock, ref lockTaken);
				ReflectionTools.ReplaceTypeCacheLocked((assemblies));
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(typeCacheLock);
				}
			}
		}

		private static AssemblyTypeCache ReplaceTypeCacheLocked(Assembly[] assemblies)
		{
			AssemblyTypeCache result = (_typeCache = new AssemblyTypeCache(assemblies, ReflectionTools.BuildAllTypes((assemblies))));
			_typesMap = new ConcurrentDictionary<string, Type>();
			_subTypesMap = new ConcurrentDictionary<Type, Type[]>();
			_typeExtensions = new ConcurrentDictionary<Type, MethodInfo[]>();
			return result;
		}

		private static void FlushMem()
		{
			int num = 1;
			Func<object[]> valueFactory = default;
			while (true)
			{
				Func<object[]> func;
				switch (num)
				{
				default:
					_typeCache = null;
					func = <>c.<>9__31_0;
					if (func == null)
					{
						valueFactory = func;
						num = 2;
						break;
					}
					goto IL_0057;
				case 2:
					func = (<>c.<>9__31_0 = () => new object[ExprUtility.Xor((-2097817526), (-2097817525))]);
					goto IL_0057;
				case 0:
					{
						_tempArgs = new ThreadLocal<object[]>(valueFactory);
						_typesMap = new ConcurrentDictionary<string, Type>();
						_subTypesMap = new ConcurrentDictionary<Type, Type[]>();
						_methodSpecialType = new ConcurrentDictionary<MethodBase, MethodType>();
						_typeFriendlyName = new ConcurrentDictionary<Type, string>();
						_typeFriendlyNameCompileSafe = new ConcurrentDictionary<Type, string>();
						_methodSignatures = new ConcurrentDictionary<MethodBase, string>();
						_typeConstructors = new ConcurrentDictionary<Type, ConstructorInfo[]>();
						_typeMethods = new ConcurrentDictionary<Type, MethodInfo[]>();
						_typeFields = new ConcurrentDictionary<Type, FieldInfo[]>();
						_typeProperties = new ConcurrentDictionary<Type, PropertyInfo[]>();
						_typeEvents = new ConcurrentDictionary<Type, EventInfo[]>();
						_fieldOrPropByName = new ConcurrentDictionary<(Type, string), MemberInfo>();
						_typeAttributes = new ConcurrentDictionary<Type, object[]>();
						_memberAttributes = new ConcurrentDictionary<MemberInfo, object[]>();
						_obsoleteCache = new ConcurrentDictionary<MemberInfo, bool>();
						_typeExtensions = new ConcurrentDictionary<Type, MethodInfo[]>();
						_genericArgsTypeCache = new ConcurrentDictionary<Type, Type[]>();
						_genericArgsMathodCache = new ConcurrentDictionary<MethodInfo, Type[]>();
						return;
					}
					IL_0057:
					valueFactory = func;
					num = 0;
					break;
				}
			}
		}

		public static Type GetType(string typeFullName)
		{
			return ReflectionTools.GetType((string)(typeFullName), (((byte)(0))) != 0, (Type)(null));
		}

		public static Type GetType(string typeFullName, Type fallbackAssignable)
		{
			return ReflectionTools.GetType((string)(typeFullName), (((byte)(1))) != 0, (Type)(fallbackAssignable));
		}

		public static Type GetType(string typeFullName, bool fallbackNoNamespace = false, Type fallbackAssignable = null)
		{
			int num = 0;
			Type value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(typeFullName))
					{
						return null;
					}
					num = 1;
					break;
				case 8:
					value = ReflectionTools.TryResolveWithoutNamespace((string)(typeFullName), (Type)(fallbackAssignable));
					if (value != null)
					{
						num = 7;
						break;
					}
					goto IL_0089;
				case 1:
					value = null;
					if (_typesMap.TryGetValue(typeFullName, out value))
					{
						return value;
					}
					num = 5;
					break;
				case 4:
					return _typesMap[typeFullName] = value;
				case 7:
					return _typesMap[typeFullName] = value;
				case 3:
					value = ReflectionTools.TryResolveDeserializeFromAttribute((string)(typeFullName));
					if (value != null)
					{
						num = 4;
						break;
					}
					if (fallbackNoNamespace)
					{
						num = 8;
						break;
					}
					goto IL_0089;
				case 9:
					return _typesMap[typeFullName] = value;
				case 2:
					return _typesMap[typeFullName] = value;
				case 5:
					value = ReflectionTools.TryResolveGenericType((string)(typeFullName), ((fallbackNoNamespace ? ((byte)1) : ((byte)0))) != 0, (Type)(fallbackAssignable));
					num = ((!(value != null)) ? 6 : 2);
					break;
				case 6:
					value = ReflectionTools.GetTypeDirect((string)(typeFullName));
					num = ((!(value != null)) ? 3 : 9);
					break;
				case 10:
					{
						return _typesMap[typeFullName] = null;
					}
					IL_0089:
					num = 10;
					break;
				}
			}
		}

		private static Type GetTypeDirect(string typeFullName)
		{
			int num = 1;
			int num2 = default;
			Type type = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_00d0;
				case 0:
					{
						Assembly assembly = ReflectionTools.loadedAssemblies[num2];
						try
						{
							type = 0 switch
							{
								_ => assembly.GetType(typeFullName), 
							};
						}
						catch
						{
							switch (0)
							{
							}
							goto IL_00c8;
						}
						num = 2;
						goto IL_0091;
					}
					IL_00c8:
					num = 1;
					goto IL_0091;
					IL_00d0:
					num = 0;
					goto IL_0091;
					IL_0091:
					switch (num)
					{
					case 1:
						break;
					default:
						goto IL_00d8;
					case 0:
						goto IL_00e3;
					}
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d0;
					IL_00e3:
					if (num2 < ReflectionTools.loadedAssemblies.Length)
					{
						num = 0;
						break;
					}
					return null;
					IL_00d8:
					if (type != null)
					{
						return type;
					}
					goto IL_00c8;
				}
			}
		}

		private static Type TryResolveGenericType(string typeFullName, bool fallbackNoNamespace = false, Type fallbackAssignable = null)
		{
			int num = 1;
			string[] array3 = default;
			int num2 = default;
			string text2 = default;
			int num3 = default;
			Type[] array = default;
			Type type2 = default;
			int num6 = default;
			Type type = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!typeFullName.Contains((char)(91)))
					{
						goto IL_0036;
					}
					try
					{
						num = 6;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								int num7 = typeFullName.IndexOf((char)(91)) + ExprUtility.Xor((-2097817526), (-2097817525));
								int num8 = typeFullName.LastIndexOf((char)(93));
								string text4 = typeFullName.Substring(num7, num8 - num7);
								char[] array4 = new char[ExprUtility.Xor((-2097817526), (-2097817525))];
								array4[ExprUtility.Multiply((-1691519837), (0))] = (char)(44);
								array3 = text4.Split(array4, num2, (StringSplitOptions)(1));
								goto IL_0305;
							}
							case 2:
								return null;
							case 5:
								if (text2.Contains((char)(44)))
								{
									num = 11;
									break;
								}
								goto IL_0311;
							case 3:
								text2 = array3[num3];
								if (!text2.Contains((char)(537900291 ^ 0x200FB563)))
								{
									num = 5;
									break;
								}
								goto IL_0311;
							case 11:
								text2 = text2.Substring(0, text2.IndexOf((char)ExprUtility.Xor((-1719841873), (-1719841917))));
								goto IL_0311;
							case 12:
								array[num3] = type2;
								num3 = ExprUtility.Add((num3), (1));
								goto IL_01a4;
							case 4:
								type2 = ReflectionTools.GetType((string)(text2), (((byte)(1))) != 0, (Type)(null));
								num = ((type2 == null) ? 8 : 12);
								break;
							case 1:
								num = ((num3 < array3.Length) ? 3 : 10);
								break;
							case 8:
								return null;
							case 9:
							{
								num2 = Convert.ToInt32(typeFullName.Substring(ExprUtility.Add((num6), (1)), 1));
								string text3 = typeFullName.Substring(num6 + 2, ExprUtility.Subtract((ExprUtility.Subtract((typeFullName.Length), (num6))), (2)));
								array3 = null;
								num = ((!text3.StartsWith("[[")) ? 0 : 7);
								break;
							}
							default:
								num6 = typeFullName.IndexOf((char)(537900291 ^ 0x200FB563));
								type = ReflectionTools.GetType((string)(typeFullName.Substring(0, ExprUtility.Add((num6), (2)))), ((fallbackNoNamespace ? ((byte)1) : ((byte)0))) != 0, (Type)(fallbackAssignable));
								num = ((!(type == null)) ? 9 : 2);
								break;
							case 7:
							{
								int num4 = typeFullName.IndexOf("[[") + 2;
								int num5 = typeFullName.LastIndexOf("]]");
								string text = typeFullName.Substring(num4, num5 - num4);
								string[] array2 = new string[1];
								array2[0] = "],[";
								array3 = text.Split(array2, num2, (StringSplitOptions)(1));
								goto IL_0305;
							}
							case 13:
								array = new Type[num2];
								num3 = 0;
								goto IL_01a4;
							case 10:
								{
									return ((Type)(type)).RTMakeGenericType((array));
								}
								IL_01a4:
								num = 1;
								break;
								IL_0305:
								num = 13;
								break;
								IL_0311:
								num = 4;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
							Game.Base.UniScript.CanvasCore.Services.Logger.LogException((Exception)(ex), (string)("Type Request Bug. Please report. :-("), (null));
							return null;
						}
					}
				default:
					{
						if (typeFullName.Contains((char)(537900291 ^ 0x200FB563)))
						{
							break;
						}
						goto IL_0036;
					}
					IL_0036:
					return null;
				}
				num = 0;
			}
		}

		private static Type TryResolveDeserializeFromAttribute(string typeName)
		{
			Type[] array = default;
			int num2 = default;
			Type type = default;
			DeserializeFromAttribute deserializeFromAttribute = default;
						goto __obf_state_195_default;
			__obf_state_195_default:
				array = ReflectionTools.GetAllTypes((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00de;
			__obf_state_195_3:
				type = array[num2];
				deserializeFromAttribute = type.GetCustomAttribute(typeof(DeserializeFromAttribute), (byte)(0) != 0) as DeserializeFromAttribute;
				if (deserializeFromAttribute != null)
				{
					goto __obf_state_195_2;
				}
				goto IL_00c2;
			__obf_state_195_0:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00de;
			__obf_state_195_1:
				if (num2 < array.Length)
				{
					goto __obf_state_195_3;
				}
				return null;
			__obf_state_195_2:
				{
					if (deserializeFromAttribute.previousTypeFullName == typeName)
					{
						return type;
					}
					goto IL_00c2;
				}
			IL_00de:
				goto __obf_state_195_1;
			IL_00c2:
				goto __obf_state_195_0;


		}

		private static Type TryResolveWithoutNamespace(string typeName, Type fallbackAssignable = null)
		{
			int num3 = default;
			Type[] array = default;
			Type type = default;
						goto __obf_state_196_default;
			__obf_state_196_4:
				if (typeName.Contains((char)ExprUtility.Xor((-1719841873), (-1719841917))))
				{
					goto __obf_state_196_10;
				}
				goto IL_0144;
			__obf_state_196_6:
				if (!(fallbackAssignable == null))
				{
					goto __obf_state_196_7;
				}
				goto IL_015c;
			__obf_state_196_1:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0178;
			__obf_state_196_10:
				typeName = typeName.Substring(0, typeName.IndexOf((char)ExprUtility.Xor((-1719841873), (-1719841917))));
				goto IL_0144;
			__obf_state_196_3:
				array = ReflectionTools.GetAllTypes((((byte)(1))) != 0);
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0178;
			__obf_state_196_0:
				type = array[num3];
				if (type.Name == typeName)
				{
					goto __obf_state_196_6;
				}
				goto IL_00cf;
			__obf_state_196_11:
				if (typeName.Contains((char)(46)))
				{
					goto __obf_state_196_9;
				}
				goto IL_0138;
			__obf_state_196_default:
				if (typeName.Contains((char)(537900291 ^ 0x200FB563)))
				{
					goto __obf_state_196_8;
				}
				goto IL_0228;
			__obf_state_196_2:
				if (num3 < array.Length)
				{
					goto __obf_state_196_0;
				}
				return null;
			__obf_state_196_8:
				if (typeName.Contains((char)ExprUtility.Multiply((1411663061), (-10385297))))
				{
					return null;
				}
				goto IL_0228;
			__obf_state_196_9:
				{
					int num2 = ExprUtility.Add((typeName.LastIndexOf((char)(46))), (1));
					typeName = typeName.Substring(num2, typeName.Length - num2);
					goto IL_0138;
				}
			__obf_state_196_7:
				{
					if (!((Type)(fallbackAssignable)).RTIsAssignableFrom((Type)(type)))
					{
						goto IL_00cf;
					}
					goto IL_015c;
				}
			IL_0178:
				goto __obf_state_196_2;
			IL_0144:
				goto __obf_state_196_11;
			IL_0228:
				goto __obf_state_196_4;
			IL_015c:
				return type;
			IL_0138:
				goto __obf_state_196_3;
			IL_00cf:
				goto __obf_state_196_1;


		}

		public static Type[] GetAllTypes(bool includeObsolete)
		{
			return ReflectionTools.GetTypeCache().AllTypes;
		}

		private static Type[] BuildAllTypes(Assembly[] assemblies)
		{
			int num = 0;
			int num2 = default;
			Assembly assembly = default;
			Type[][] array = default;
			int num4 = default;
			Type[] array2 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += 1;
					goto IL_00c3;
				case 8:
					assembly = assemblies[num2];
					num = (ReflectionTools.IsFrameworkOrEngineAssembly((Assembly)(assembly)) ? 5 : 7);
					break;
				case 2:
				{
					Type[] array3 = array[num4];
					Array.Copy(array3, ExprUtility.Multiply((-1691519837), (0)), array2, num5, array3.Length);
					num5 += array3.Length;
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00e7;
				}
				case 3:
					if (num4 < array.Length)
					{
						num = 2;
						break;
					}
					return array2;
				default:
					array = new Type[assemblies.Length][];
					num3 = 0;
					num2 = 0;
					goto IL_00c3;
				case 4:
					num = ((num2 < assemblies.Length) ? 8 : 1);
					break;
				case 7:
					array[num2] = ReflectUtil.GetLoadableTypes((Assembly)(assembly));
					num3 += array[num2].Length;
					goto IL_00cf;
				case 1:
					array2 = new Type[num3];
					num4 = 0;
					num5 = 0;
					goto IL_00e7;
				case 5:
					{
						array[num2] = Type.EmptyTypes;
						goto IL_00cf;
					}
					IL_00cf:
					num = 6;
					break;
					IL_00e7:
					num = 3;
					break;
					IL_00c3:
					num = 4;
					break;
				}
			}
		}

		public static Type[] GetImplementationsOf(Type baseType)
		{
			int num = 5;
			int num3 = default;
			Type type = default;
			List<Type> list = default;
			int num2 = default;
			Assembly[] array2 = default;
			Type[] array3 = default;
			Assembly assembly = default;
			ConcurrentDictionary<Type, Type[]> subTypesMap = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num3 += 1;
					goto IL_009c;
				case 11:
					if (((Type)(baseType)).RTIsAssignableFrom((Type)(type)))
					{
						num = 2;
						continue;
					}
					goto IL_00b4;
				case 10:
					list.Add(type);
					goto IL_00b4;
				case 8:
					num = ((num2 < array2.Length) ? 7 : 1);
					continue;
				case 2:
					if (!((Type)(type)).RTIsDefined<ObsoleteAttribute>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
					{
						num = 10;
						continue;
					}
					goto IL_00b4;
				case 12:
					type = array3[num3];
					if (!(type == null))
					{
						num = 6;
						continue;
					}
					goto IL_00b4;
				case 0:
					num2 += 1;
					goto IL_004b;
				case 6:
					if (!((Type)(type)).RTIsAbstract())
					{
						num = 11;
						continue;
					}
					goto IL_00b4;
				case 13:
					if (num3 >= array3.Length)
					{
						goto IL_0066;
					}
					num = 12;
					continue;
				case 7:
					assembly = array2[num2];
					if (!ReflectionTools.IsFrameworkOrEngineAssembly((Assembly)(assembly)))
					{
						num = 4;
						continue;
					}
					goto IL_0066;
				case 4:
					array3 = ReflectUtil.GetLoadableTypes((Assembly)(assembly));
					num3 = 0;
					goto IL_009c;
				case 3:
					list = new List<Type>();
					array2 = ReflectionTools.loadedAssemblies;
					num2 = 0;
					goto IL_004b;
				case 1:
					{
						return subTypesMap[baseType] = list.ToArray();
					}
					IL_009c:
					num = 13;
					continue;
					IL_0066:
					num = 0;
					continue;
					IL_00b4:
					num = 9;
					continue;
					IL_004b:
					num = 8;
					continue;
				}
				Type[] value = null;
				subTypesMap = _subTypesMap;
				if (!subTypesMap.TryGetValue(baseType, out value))
				{
					num = 3;
					continue;
				}
				return value;
			}
		}

		private static bool IsFrameworkOrEngineAssembly(Assembly asm)
		{
			return ReflectUtil.IsFrameworkOrEngineAssembly((Assembly)(asm));
		}

		public static object[] SingleTempArgsArray(object arg)
		{
			_tempArgs.Value[0] = arg;
			return _tempArgs.Value;
		}

		public static MethodType GetMethodSpecialType(this MethodBase method)
		{
			string name = default;
						goto __obf_state_197_default;
			__obf_state_197_7:
				if (name.StartsWith("remove_"))
				{
					goto IL_00a3;
				}
				goto __obf_state_197_0;
			__obf_state_197_6:
				if (!name.StartsWith("get_"))
				{
					goto __obf_state_197_2;
				}
				goto IL_0107;
			__obf_state_197_0:
				if (name.StartsWith("op_"))
				{
					goto __obf_state_197_8;
				}
				goto IL_00d1;
			__obf_state_197_8:
				return _methodSpecialType[method] = (MethodType)3;
			__obf_state_197_10:
				return _methodSpecialType[method] = (MethodType)2;
			__obf_state_197_default:
				{
					if (!_methodSpecialType.TryGetValue(method, out var value))
					{
						goto __obf_state_197_3;
					}
					return value;
				}
			__obf_state_197_1:
				if (!name.StartsWith("add_"))
				{
					goto __obf_state_197_7;
				}
				goto IL_00a3;
			__obf_state_197_3:
				name = method.Name;
				if (method.IsSpecialName)
				{
					goto __obf_state_197_6;
				}
				goto IL_00d1;
			__obf_state_197_5:
				return _methodSpecialType[method] = (MethodType)(1);
			__obf_state_197_2:
				if (!name.StartsWith("set_"))
				{
					goto __obf_state_197_1;
				}
				goto IL_0107;
			__obf_state_197_4:
				{
					return _methodSpecialType[method] = (MethodType)ExprUtility.Multiply((-1691519837), (0));
				}
			IL_00d1:
				goto __obf_state_197_4;
			IL_00a3:
				goto __obf_state_197_10;
			IL_0107:
				goto __obf_state_197_5;


		}

		public static string FriendlyName(this Type t, bool compileSafe = false)
		{
			int num = 7;
			string value = default;
			object obj14 = default;
			object obj8 = default;
			object obj7 = default;
			object obj12 = default;
			object obj4 = default;
			int num2 = default;
			Type[] array = default;
			object obj10 = default;
			object obj13 = default;
			object obj5 = default;
			object obj6 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				string text4;
				object obj11;
				string text8;
				string text7;
				object obj3;
				string text3;
				object obj9;
				string text5;
				switch (num)
				{
				case 2:
					value = (string)obj14;
					if (!compileSafe)
					{
						num = 21;
						break;
					}
					goto IL_0413;
				case 21:
					if (value == "Single")
					{
						value = "Float";
					}
					num = 9;
					break;
				case 17:
					if (string.IsNullOrEmpty(t.Namespace))
					{
						goto IL_0454;
					}
					num = 4;
					break;
				case 6:
					if (_typeFriendlyName.TryGetValue(t, out value))
					{
						return value;
					}
					goto IL_03ca;
				case 20:
					if (value == "Int32[]")
					{
						value = "Integer[]";
					}
					goto IL_0413;
				case 26:
					value = (string)obj8 + (string)obj7;
					goto IL_0093;
				case 10:
					text4 = t.Name;
					goto IL_046e;
				case 18:
					if (((Type)(t)).RTIsGenericParameter())
					{
						value = "T";
					}
					num = 8;
					break;
				case 0:
					obj11 = obj12;
					text8 = ", ";
					goto IL_04c4;
				case 13:
					text7 = t.Name;
					goto IL_0460;
				case 29:
					obj3 = obj4;
					text3 = ")";
					goto IL_04f0;
				case 4:
					text4 = ZString.Concat((string)(t.Namespace), (string)("."), (string)(t.Name));
					goto IL_046e;
				case 19:
				{
					string text10 = value;
					if (num2 != 0)
					{
						obj12 = text10;
						num = 0;
					}
					else
					{
						obj12 = text10;
						num = 23;
					}
					break;
				}
				case 22:
					t = t.GetElementType();
					goto IL_016b;
				case 3:
				{
					value = value.Replace(ZString.Concat((string)("`"), (string)(array.Length.ToString())), "");
					string text9 = value;
					if (!compileSafe)
					{
						obj10 = text9;
						num = 12;
					}
					else
					{
						obj10 = text9;
						num = 25;
					}
					break;
				}
				default:
					if (t == null)
					{
						return null;
					}
					if (!compileSafe)
					{
						num = 31;
						break;
					}
					goto IL_016b;
				case 31:
					if (t.IsByRef)
					{
						num = 22;
						break;
					}
					goto IL_016b;
				case 27:
					value = (string)obj13;
					array = ((Type)(t)).RTGetGenericArguments();
					if (array.Length != 0)
					{
						num = 3;
						break;
					}
					goto IL_0093;
				case 23:
					obj11 = obj12;
					text8 = "";
					goto IL_04c4;
				case 8:
					if (!((Type)(t)).RTIsGenericType())
					{
						goto IL_0093;
					}
					if (compileSafe)
					{
						num = 17;
						break;
					}
					goto IL_0454;
				case 25:
					obj9 = obj10;
					text5 = "<";
					goto IL_0498;
				case 28:
					obj3 = obj4;
					text3 = ">";
					goto IL_04f0;
				case 16:
					num = ((num2 >= array.Length) ? 5 : 19);
					break;
				case 14:
					if (value == "Int32")
					{
						value = "Integer";
					}
					num = 20;
					break;
				case 5:
				{
					string text6 = value;
					if (!compileSafe)
					{
						obj4 = text6;
						num = 29;
					}
					else
					{
						obj4 = text6;
						num = 28;
					}
					break;
				}
				case 12:
					obj9 = obj10;
					text5 = " (";
					goto IL_0498;
				case 15:
					if (_typeFriendlyNameCompileSafe.TryGetValue(t, out value))
					{
						return value;
					}
					goto IL_00fa;
				case 24:
					value = (string)obj5 + (string)obj6;
					num2 = 0;
					goto IL_0407;
				case 9:
					if (value == "Single[]")
					{
						value = "Float[]";
					}
					num = 14;
					break;
				case 11:
					value = (string)obj + ZString.Concat((string)(obj2), (string)(((Type)(array[num2])).FriendlyName(((compileSafe ? ((byte)1) : ((byte)0))) != 0)));
					num2 += 1;
					goto IL_0407;
				case 1:
					return _typeFriendlyNameCompileSafe[t] = value;
				case 30:
					{
						return _typeFriendlyName[t] = value;
					}
					IL_0407:
					num = 16;
					break;
					IL_04f0:
					obj7 = text3;
					obj8 = obj3;
					num = 26;
					break;
					IL_04c4:
					obj2 = text8;
					obj = obj11;
					num = 11;
					break;
					IL_00fa:
					if (compileSafe)
					{
						text7 = t.FullName;
						goto IL_0460;
					}
					num = 13;
					break;
					IL_0498:
					obj6 = text5;
					obj5 = obj9;
					num = 24;
					break;
					IL_046e:
					obj13 = text4;
					num = 27;
					break;
					IL_0093:
					num = ((!compileSafe) ? 30 : 1);
					break;
					IL_0413:
					num = 18;
					break;
					IL_0460:
					obj14 = text7;
					num = 2;
					break;
					IL_016b:
					if (!compileSafe)
					{
						num = 6;
						break;
					}
					goto IL_03ca;
					IL_0454:
					num = 10;
					break;
					IL_03ca:
					if (compileSafe)
					{
						num = 15;
						break;
					}
					goto IL_00fa;
				}
			}
		}

		public static string FriendlyName(this MemberInfo info)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((Type)((Type)info)).FriendlyName((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				case 0:
					num = ((info is Type) ? 3 : 1);
					continue;
				case 1:
					return ZString.Concat((string)(((Type)(info.ReflectedType)).FriendlyName((((byte)(0))) != 0)), (char)(((ushort)(46))), (string)(info.Name));
				}
				if (info == null)
				{
					return null;
				}
				num = 0;
			}
		}

		public unsafe static string FriendlyName(this MethodBase method)
		{
			MethodType methodType = (MethodType)(0);
			return ((MethodBase)(method)).FriendlyName(out *(ReflectionTools.MethodType*)((UIntPtr)(&methodType)));
		}

		public static string FriendlyName(this MethodBase method, out MethodType specialNameType)
		{
			int num = 8;
			string result = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (result.StartsWith("op_"))
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num = ((!result.StartsWith("get_")) ? 9 : 10);
					continue;
				case 5:
					num = (result.StartsWith("add_") ? 1 : 7);
					continue;
				default:
					specialNameType = (MethodType)ExprUtility.Multiply((-1691519837), (0));
					result = method.Name;
					if (method.IsSpecialName)
					{
						num = 0;
						continue;
					}
					break;
				case 9:
					num = (result.StartsWith("set_") ? 6 : 5);
					continue;
				case 7:
					num = (result.StartsWith("remove_") ? 3 : 4);
					continue;
				case 3:
					result = ZString.Concat((string)(result.Substring("remove_".Length)), (string)(" -="));
					specialNameType = (MethodType)2;
					return result;
				case 10:
					result = ZString.Concat((string)("Get "), (string)(((string)(result.Substring("get_".Length))).CapitalizeFirst()));
					specialNameType = (MethodType)(1);
					return result;
				case 1:
					result = ZString.Concat((string)(result.Substring("add_".Length)), (string)(" +="));
					specialNameType = (MethodType)2;
					return result;
				case 2:
					op_FriendlyNamesLong.TryGetValue(result, out result);
					specialNameType = (MethodType)3;
					return result;
				case 6:
					result = ZString.Concat((string)("Set "), (string)(((string)(result.Substring("set_".Length))).CapitalizeFirst()));
					specialNameType = (MethodType)ExprUtility.Xor((-2097817526), (-2097817525));
					return result;
				}
				break;
			}
			return result;
		}

		public unsafe static string SignatureName(this MethodBase method)
		{
			int num = 1;
			string value = default;
			object obj4 = default;
			object obj6 = default;
			object obj8 = default;
			object obj11 = default;
			object obj12 = default;
			object obj13 = default;
			object obj14 = default;
			int num2 = default;
			object obj18 = default;
			ParameterInfo parameterInfo = default;
			object obj17 = default;
			ParameterInfo[] parameters = default;
			object obj20 = default;
			object obj19 = default;
			MethodType methodType = default;
			string text2 = default;
			object obj10 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj5;
				object obj7;
				string text3;
				object obj16;
				string text5;
				object obj15;
				string text4;
				object obj9;
				switch (num)
				{
				default:
					value = null;
					if (_methodSignatures.TryGetValue(method, out value))
					{
						return value;
					}
					num = 7;
					break;
				case 17:
					obj3 = obj4;
					obj5 = obj6;
					obj7 = obj8;
					text3 = ", ";
					goto IL_0419;
				case 19:
					value = (string)obj11 + ZString.Concat((string)(obj12), (string)(obj13), (string)(obj14));
					num2 += 1;
					goto IL_0334;
				case 21:
					num = ((method is MethodInfo) ? 12 : 22);
					break;
				case 4:
				{
					object obj23 = obj18;
					if (!parameterInfo.IsOut)
					{
						obj17 = obj23;
						num = 10;
					}
					else
					{
						obj17 = obj23;
						num = 2;
					}
					break;
				}
				case 9:
					obj16 = obj18;
					text5 = "";
					goto IL_03e5;
				case 2:
					obj16 = obj17;
					text5 = "out ";
					goto IL_03e5;
				case 24:
				{
					string text7 = value;
					if (!parameterInfo.ParameterType.IsByRef)
					{
						obj18 = text7;
						num = 9;
					}
					else
					{
						obj18 = text7;
						num = 4;
					}
					break;
				}
				case 16:
					num = ((num2 < parameters.Length) ? 15 : 21);
					break;
				case 15:
					parameterInfo = parameters[num2];
					if (((ParameterInfo)(parameterInfo)).IsParams((parameters)))
					{
						num = 23;
						break;
					}
					goto IL_0149;
				case 20:
					value = ZString.Format((string)("new {0} ("), (string)(((Type)(method.DeclaringType)).FriendlyName((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
					goto IL_031c;
				case 13:
				{
					object obj21 = obj20;
					object obj22 = obj19;
					string text6 = ((Type)(parameterInfo.ParameterType)).FriendlyName((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (num2 >= ExprUtility.Subtract((parameters.Length), (1)))
					{
						obj8 = text6;
						obj6 = obj22;
						obj4 = obj21;
						num = 3;
					}
					else
					{
						obj8 = text6;
						obj6 = obj22;
						obj4 = obj21;
						num = 17;
					}
					break;
				}
				case 7:
					methodType = (MethodType)ExprUtility.Multiply((-1691519837), (0));
					text2 = ((MethodBase)(method)).FriendlyName(out *(ReflectionTools.MethodType*)((UIntPtr)(&methodType)));
					parameters = method.GetParameters();
					num = ((!(method is ConstructorInfo)) ? 0 : 20);
					break;
				case 22:
					value += ")";
					goto IL_013d;
				case 14:
					obj15 = obj10;
					text4 = "";
					goto IL_039d;
				case 18:
					obj9 = obj10;
					if (methodType == (MethodType)3)
					{
						goto IL_0381;
					}
					obj10 = obj9;
					num = 5;
					break;
				case 10:
					obj16 = obj17;
					text5 = "ref ";
					goto IL_03e5;
				case 5:
					obj15 = obj10;
					text4 = "static ";
					goto IL_039d;
				case 6:
					num2 = 0;
					goto IL_0334;
				case 0:
					obj9 = "{0}{1} (";
					if (method.IsStatic)
					{
						obj10 = obj9;
						num = 18;
						break;
					}
					goto IL_0381;
				case 12:
					value += ZString.Concat((string)(") : "), (string)(((Type)((method as MethodInfo).ReturnType)).FriendlyName((((byte)(0))) != 0)));
					goto IL_013d;
				case 3:
					obj3 = obj4;
					obj5 = obj6;
					obj7 = obj8;
					text3 = "";
					goto IL_0419;
				case 23:
					value += "params ";
					goto IL_0149;
				case 8:
					value = ZString.Format((string)(obj), (string)(obj2), (string)(text2));
					goto IL_031c;
				case 11:
					{
						return _methodSignatures[method] = value;
					}
					IL_0381:
					obj10 = obj9;
					num = 14;
					break;
					IL_039d:
					obj2 = text4;
					obj = obj15;
					num = 8;
					break;
					IL_013d:
					num = 11;
					break;
					IL_03e5:
					obj19 = text5;
					obj20 = obj16;
					num = 13;
					break;
					IL_0334:
					num = 16;
					break;
					IL_031c:
					num = 6;
					break;
					IL_0149:
					num = 24;
					break;
					IL_0419:
					obj14 = text3;
					obj13 = obj7;
					obj12 = obj5;
					obj11 = obj3;
					num = 19;
					break;
				}
			}
		}

		public static string FriendlyTypeName(string fullName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (fullName.Contains((char)(46)))
					{
						num = 2;
						break;
					}
					return fullName;
				case 3:
				{
					string text = ((string)(fullName)).GetStringWithinInner((char)(((ushort)(91))), (char)(((ushort)ExprUtility.Xor((-1719841873), (-1719841917)))));
					string text2 = ((string)(fullName)).GetStringWithinInner((char)(((ushort)(46))), (char)(((ushort)ExprUtility.Xor((537900291), (537900387)))));
					return ZString.Format((string)("{0}({1})"), (string)(text2), (string)(text));
				}
				default:
					num = ((!fullName.Contains("`1")) ? 1 : 3);
					break;
				case 2:
				{
					int num2 = fullName.LastIndexOf((char)ExprUtility.Xor((-1358065151), (-1358065105))) + (1);
					return fullName.Substring(num2, fullName.Length - num2);
				}
				}
			}
		}

		public static Type RTReflectedOrDeclaredType(this MemberInfo member)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return member.DeclaringType;
				case 1:
					return member.ReflectedType;
				}
				num = ((member.ReflectedType != null) ? 1 : 0);
			}
		}

		public static bool RTIsAssignableFrom(this Type type, Type other)
		{
			return type.IsAssignableFrom(other);
		}

		public static bool RTIsAssignableTo(this Type type, Type other)
		{
			return ((Type)(other)).RTIsAssignableFrom((Type)(type));
		}

		public static bool RTIsAbstract(this Type type)
		{
			return type.IsAbstract;
		}

		public static bool RTIsValueType(this Type type)
		{
			return type.IsValueType;
		}

		public static bool RTIsArray(this Type type)
		{
			return type.IsArray;
		}

		public static bool RTIsInterface(this Type type)
		{
			return type.IsInterface;
		}

		public static bool RTIsSubclassOf(this Type type, Type other)
		{
			return type.IsSubclassOf(other);
		}

		public static bool RTIsGenericParameter(this Type type)
		{
			return type.IsGenericParameter;
		}

		public static bool RTIsGenericType(this Type type)
		{
			return type.IsGenericType;
		}

		public static MethodInfo RTGetGetMethod(this PropertyInfo prop)
		{
			return prop.GetGetMethod();
		}

		public static MethodInfo RTGetSetMethod(this PropertyInfo prop)
		{
			return prop.GetSetMethod();
		}

		public static MethodInfo RTGetDelegateMethodInfo(this Delegate del)
		{
			return del.Method;
		}

		public static Type RTMakeGenericType(this Type type, params Type[] typeArgs)
		{
			return type.MakeGenericType(typeArgs);
		}

		public static Type[] RTGetGenericArguments(this Type type)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Type[] genericArguments = null;
					if (_genericArgsTypeCache.TryGetValue(type, out genericArguments))
					{
						return genericArguments;
					}
					break;
				}
				case 0:
				{
					Type[] genericArguments;
					return _genericArgsTypeCache[type] = (genericArguments = type.GetGenericArguments());
				}
				}
				num = 0;
			}
		}

		public static Type[] RTGetGenericArguments(this MethodInfo method)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Type[] genericArguments = null;
					if (_genericArgsMathodCache.TryGetValue(method, out genericArguments))
					{
						return genericArguments;
					}
					break;
				}
				case 1:
				{
					Type[] genericArguments;
					return _genericArgsMathodCache[method] = (genericArguments = method.GetGenericArguments());
				}
				}
				num = 1;
			}
		}

		public static Type[] RTGetEmptyTypes()
		{
			return Type.EmptyTypes;
		}

		public static Type RTGetElementType(this Type type)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (type == null)
					{
						return null;
					}
					break;
				case 0:
					return type.GetElementType();
				}
				num = 0;
			}
		}

		public static bool RTIsByRef(this Type type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return type.IsByRef;
				}
				num = ((!(type == null)) ? 2 : 1);
			}
		}

		public static object CreateObject(this Type type)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (type == null)
					{
						return null;
					}
					break;
				case 0:
					return Activator.CreateInstance(type);
				}
				num = 0;
			}
		}

		public static object CreateObjectUninitialized(this Type type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (type == null)
					{
						return null;
					}
					break;
				case 1:
					return FormatterServices.GetUninitializedObject(type);
				}
				num = 1;
			}
		}

		public static ConstructorInfo RTGetDefaultConstructor(this Type type)
		{
			int num = 2;
			int num2 = default;
			ConstructorInfo[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 < array.Length)
					{
						num = 4;
						break;
					}
					return null;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_002a;
				case 4:
					num = ((array[num2].GetParameters().Length == 0) ? 0 : 3);
					break;
				case 0:
					return array[num2];
				default:
					{
						array = ((Type)(type)).RTGetConstructors();
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_002a;
					}
					IL_002a:
					num = 1;
					break;
				}
			}
		}

		public static ConstructorInfo RTGetConstructor(this Type type, Type[] paramTypes)
		{
			int num = 3;
			int num3 = default;
			ParameterInfo[] parameters = default;
			int num2 = default;
			bool flag = default;
			ConstructorInfo[] array = default;
			ConstructorInfo constructorInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 >= parameters.Length)
					{
						goto IL_0175;
					}
					num = 6;
					break;
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0098;
				case 5:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0175;
				default:
					array = ((Type)(type)).RTGetConstructors();
					num2 = 0;
					goto IL_0098;
				case 6:
					num = ((parameters[num3].ParameterType != paramTypes[num3]) ? 5 : 0);
					break;
				case 8:
					flag = (byte)(1) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0151;
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0151;
				case 2:
					if (num2 < array.Length)
					{
						num = 4;
						break;
					}
					return null;
				case 4:
					{
						constructorInfo = array[num2];
						parameters = constructorInfo.GetParameters();
						if (parameters.Length == paramTypes.Length)
						{
							num = 8;
							break;
						}
						goto IL_0169;
					}
					IL_0098:
					num = 2;
					break;
					IL_0151:
					num = 1;
					break;
					IL_0175:
					if (flag)
					{
						return constructorInfo;
					}
					goto IL_0169;
					IL_0169:
					num = 7;
					break;
				}
			}
		}

		private static bool MemberResolvedFromDeserializeAttribute(MemberInfo member, string targetName)
		{
			int num = 2;
			DeserializeFromAttribute deserializeFromAttribute = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return deserializeFromAttribute.previousTypeFullName == targetName;
				case 1:
					return (byte)(0) != 0;
				}
				deserializeFromAttribute = ((MemberInfo)(member)).RTGetAttribute<DeserializeFromAttribute>((((byte)(1))) != 0);
				num = ((deserializeFromAttribute != null) ? 0 : 1);
			}
		}

		public static MethodInfo RTGetMethod(this Type type, string name)
		{
			int num2 = default;
			MethodInfo[] array = default;
			MethodInfo methodInfo = default;
						goto __obf_state_198_default;
			__obf_state_198_4:
				if (num2 < array.Length)
				{
					goto __obf_state_198_2;
				}
				return null;
			__obf_state_198_2:
				methodInfo = array[num2];
				if (!(methodInfo.Name == name))
				{
					goto __obf_state_198_3;
				}
				goto IL_0022;
			__obf_state_198_3:
				if (!ReflectionTools.MemberResolvedFromDeserializeAttribute((MemberInfo)(methodInfo), (string)(name)))
				{
					goto __obf_state_198_1;
				}
				goto IL_0022;
			__obf_state_198_default:
				array = ((Type)(type)).RTGetMethods();
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0048;
			__obf_state_198_1:
				{
					num2 += 1;
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_198_4;
			IL_0022:
				return methodInfo;


		}

		public static MethodInfo RTGetMethod(this Type type, string name, Type[] paramTypes, Type returnType = null, Type[] genericArgumentTypes = null)
		{
			int num = 7;
			MethodInfo[] array = default;
			int num3 = default;
			MethodInfo methodInfo = default;
			ParameterInfo[] parameters = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = ((Type)(type)).RTGetMethods();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01dd;
				case 11:
					if (!(methodInfo.ReturnType != returnType))
					{
						goto IL_01ad;
					}
					goto IL_01b9;
				case 1:
					parameters = methodInfo.GetParameters();
					if (parameters.Length == paramTypes.Length)
					{
						if (genericArgumentTypes != null)
						{
							num = 4;
							break;
						}
						goto IL_0177;
					}
					goto IL_01b9;
				case 12:
					num3 += 1;
					goto IL_01dd;
				case 14:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num2 = 0;
					goto IL_020b;
				case 5:
					if (ReflectionTools.MemberResolvedFromDeserializeAttribute((MemberInfo)(methodInfo), (string)(name)))
					{
						goto IL_007e;
					}
					goto IL_01b9;
				case 10:
					if (returnType != null)
					{
						num = 11;
						break;
					}
					goto IL_01ad;
				case 0:
					methodInfo = array[num3];
					if (!(methodInfo.Name == name))
					{
						num = 5;
						break;
					}
					goto IL_007e;
				case 4:
					methodInfo = methodInfo.MakeGenericMethod(genericArgumentTypes);
					parameters = methodInfo.GetParameters();
					goto IL_0177;
				case 6:
					flag = (byte)(0) != 0;
					goto IL_008a;
				case 3:
					if (!methodInfo.IsGenericMethod)
					{
						goto IL_01b9;
					}
					goto IL_01d1;
				case 2:
					if (num2 < parameters.Length)
					{
						num = 13;
						break;
					}
					goto IL_008a;
				case 13:
					num = ((parameters[num2].ParameterType != paramTypes[num2]) ? 6 : 9);
					break;
				case 8:
					if (num3 < array.Length)
					{
						num = 0;
						break;
					}
					return null;
				case 9:
					{
						num2 += 1;
						goto IL_020b;
					}
					IL_020b:
					num = 2;
					break;
					IL_01dd:
					num = 8;
					break;
					IL_008a:
					if (flag)
					{
						return methodInfo;
					}
					goto IL_01b9;
					IL_0177:
					num = 10;
					break;
					IL_01ad:
					num = 14;
					break;
					IL_007e:
					if (genericArgumentTypes != null)
					{
						num = 3;
						break;
					}
					goto IL_01d1;
					IL_01b9:
					num = 12;
					break;
					IL_01d1:
					num = 1;
					break;
				}
			}
		}

		public static FieldInfo RTGetField(this Type type, string name, bool includePrivateBase = false)
		{
			(Type, string) key = default;
			MemberInfo value = default;
			FieldInfo fieldInfo = default;
						goto __obf_state_199_default;
			__obf_state_199_default:
				key = (type, name);
				if (_fieldOrPropByName.TryGetValue(key, out value))
				{
					goto __obf_state_199_1;
				}
				goto IL_0082;
			__obf_state_199_5:
				fieldInfo = ReflectionTools.FindFieldByDeserializeAttribute((Type)(type), (string)(name), ((includePrivateBase ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0052;
			__obf_state_199_1:
				if (value is FieldInfo result)
				{
					return result;
				}
				goto IL_0082;
			__obf_state_199_2:
				fieldInfo = ReflectionTools.TryGetFieldByName((Type)(type), (string)(name), ((includePrivateBase ? ((byte)1) : ((byte)0))) != 0);
				if (fieldInfo == null)
				{
					goto __obf_state_199_5;
				}
				goto IL_0052;
			__obf_state_199_0:
				if (fieldInfo != null)
				{
					goto __obf_state_199_3;
				}
				return null;
			__obf_state_199_3:
				{
					_fieldOrPropByName.TryAdd(key, fieldInfo);
					return fieldInfo;
				}
			IL_0052:
				goto __obf_state_199_0;
			IL_0082:
				goto __obf_state_199_2;


		}

		private static FieldInfo TryGetFieldByName(Type type, string name, bool includePrivateBase)
		{
			int num = 2;
			Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					FieldInfo field = type2.GetField(name, (BindingFlags)ExprUtility.Multiply((1524651679), (868063748)));
					if (!(field != null))
					{
						if (includePrivateBase)
						{
							num = 3;
							continue;
						}
						break;
					}
					return field;
				}
				case 0:
					if (type2 != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					type2 = type;
					goto IL_0064;
				case 3:
					{
						type2 = type2.BaseType;
						goto IL_0064;
					}
					IL_0064:
					num = 0;
					continue;
				}
				break;
			}
			return null;
		}

		private static FieldInfo FindFieldByDeserializeAttribute(Type type, string name, bool includePrivateBase)
		{
			int num = 5;
			FieldInfo[] array = default;
			int num2 = default;
			Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					FieldInfo fieldInfo = array[num2];
					if (ReflectionTools.MemberResolvedFromDeserializeAttribute((MemberInfo)(fieldInfo), (string)(name)))
					{
						return fieldInfo;
					}
					num = 0;
					continue;
				}
				case 2:
					type2 = type2.BaseType;
					goto IL_002c;
				default:
					type2 = type;
					goto IL_002c;
				case 3:
					if (!(type2 != null))
					{
						break;
					}
					num = 6;
					continue;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a9;
				case 6:
					array = ((Type)(type2)).RTGetFields();
					num2 = 0;
					goto IL_00a9;
				case 1:
					{
						if (num2 >= array.Length)
						{
							if (includePrivateBase)
							{
								num = 2;
								continue;
							}
							break;
						}
						num = 4;
						continue;
					}
					IL_002c:
					num = 3;
					continue;
					IL_00a9:
					num = 1;
					continue;
				}
				break;
			}
			return null;
		}

		public static PropertyInfo RTGetProperty(this Type type, string name)
		{
			PropertyInfo propertyInfo = default;
			MemberInfo value = default;
			(Type, string) key = default;
						goto __obf_state_200_default;
			__obf_state_200_1:
				propertyInfo = type.GetProperty(name, (BindingFlags)(124));
				if (propertyInfo == null)
				{
					goto __obf_state_200_5;
				}
				goto IL_006c;
			__obf_state_200_3:
				if (value is PropertyInfo result)
				{
					return result;
				}
				goto IL_0051;
			__obf_state_200_5:
				propertyInfo = ReflectionTools.FindPropertyByDeserializeAttribute((Type)(type), (string)(name));
				goto IL_006c;
			__obf_state_200_default:
				key = (type, name);
				if (_fieldOrPropByName.TryGetValue(key, out value))
				{
					goto __obf_state_200_3;
				}
				goto IL_0051;
			__obf_state_200_0:
				if (propertyInfo != null)
				{
					goto __obf_state_200_2;
				}
				return null;
			__obf_state_200_2:
				{
					_fieldOrPropByName.TryAdd(key, propertyInfo);
					return propertyInfo;
				}
			IL_006c:
				goto __obf_state_200_0;
			IL_0051:
				goto __obf_state_200_1;


		}

		private static PropertyInfo FindPropertyByDeserializeAttribute(Type type, string name)
		{
			int num2 = default;
			PropertyInfo[] array = default;
						goto __obf_state_201_default;
			__obf_state_201_0:
				if (num2 < array.Length)
				{
					goto __obf_state_201_3;
				}
				return null;
			__obf_state_201_2:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_005a;
			__obf_state_201_default:
				array = ((Type)(type)).RTGetProperties();
				num2 = 0;
				goto IL_005a;
			__obf_state_201_3:
				{
					PropertyInfo propertyInfo = array[num2];
					if (ReflectionTools.MemberResolvedFromDeserializeAttribute((MemberInfo)(propertyInfo), (string)(name)))
					{
						return propertyInfo;
					}
					goto __obf_state_201_2;
				}
			IL_005a:
				goto __obf_state_201_0;


		}

		public static MemberInfo RTGetFieldOrProp(this Type type, string name)
		{
			int num = 1;
			MemberInfo memberInfo2 = default;
			(Type, string) key = default;
			MemberInfo memberInfo = default;
			while (true)
			{
				MemberInfo memberInfo3;
				switch (num)
				{
				case 3:
					memberInfo3 = ReflectionTools.TryGetFieldOrPropByName((Type)(type), (string)(name));
					if ((object)memberInfo3 == null)
					{
						memberInfo2 = memberInfo3;
						num = 4;
						continue;
					}
					goto IL_00a5;
				default:
				{
					key = (type, name);
					if (_fieldOrPropByName.TryGetValue(key, out var value))
					{
						return value;
					}
					num = 3;
					continue;
				}
				case 0:
					_fieldOrPropByName.TryAdd(key, memberInfo);
					break;
				case 4:
					memberInfo3 = ReflectionTools.RTGetFieldOrPropByScan((Type)(type), (string)(name));
					goto IL_00a5;
				case 2:
					{
						memberInfo = memberInfo2;
						if (memberInfo != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00a5:
					memberInfo2 = memberInfo3;
					num = 2;
					continue;
				}
				break;
			}
			return memberInfo;
		}

		private static MemberInfo TryGetFieldOrPropByName(Type type, string name)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					FieldInfo field = type.GetField(name, (BindingFlags)(124));
					if (field != null)
					{
						return field;
					}
					break;
				}
				case 1:
					return type.GetProperty(name, (BindingFlags)(124));
				}
				num = 1;
			}
		}

		private static MemberInfo RTGetFieldOrPropByScan(Type type, string name)
		{
			MemberInfo memberInfo = default;
						goto __obf_state_202_default;
			__obf_state_202_1:
				memberInfo = ReflectionTools.FindPropertyByDeserializeAttribute((Type)(type), (string)(name));
				goto IL_001a;
			__obf_state_202_default:
				memberInfo = ReflectionTools.FindFieldByDeserializeAttribute((Type)(type), (string)(name), (((byte)(0))) != 0);
				if (memberInfo == null)
				{
					goto __obf_state_202_1;
				}
				goto IL_001a;
			__obf_state_202_0:
				{
					_ = memberInfo == null;
					return memberInfo;
				}
			IL_001a:
				goto __obf_state_202_0;


		}

		public static EventInfo RTGetEvent(this Type type, string name)
		{
			EventInfo eventInfo = default;
			EventInfo[] array = default;
			int num2 = default;
						goto __obf_state_203_default;
			__obf_state_203_2:
				eventInfo = array[num2];
				if (!(eventInfo.Name == name))
				{
					goto __obf_state_203_1;
				}
				goto IL_0076;
			__obf_state_203_1:
				if (ReflectionTools.MemberResolvedFromDeserializeAttribute((MemberInfo)(eventInfo), (string)(name)))
				{
					goto IL_0076;
				}
				goto __obf_state_203_0;
			__obf_state_203_3:
				if (num2 < array.Length)
				{
					goto __obf_state_203_2;
				}
				return null;
			__obf_state_203_0:
				num2 += 1;
				goto IL_0078;
			__obf_state_203_default:
				{
					array = ((Type)(type)).RTGetEvents();
					num2 = 0;
					goto IL_0078;
				}
			IL_0078:
				goto __obf_state_203_3;
			IL_0076:
				return eventInfo;


		}

		public static object RTGetFieldOrPropValue(this MemberInfo member, object instance, int index = -1)
		{
			int num = 5;
			PropertyInfo propertyInfo = default;
			object obj2 = default;
			PropertyInfo propertyInfo3 = default;
			object obj5 = default;
			object index2 = default;
			while (true)
			{
				PropertyInfo propertyInfo2;
				object obj3;
				object obj4;
				switch (num)
				{
				case 0:
					propertyInfo2 = propertyInfo;
					obj3 = obj2;
					obj4 = ReflectionTools.SingleTempArgsArray((index));
					goto IL_00bd;
				case 2:
					propertyInfo2 = propertyInfo;
					obj3 = obj2;
					obj4 = null;
					goto IL_00bd;
				case 3:
					return (member as FieldInfo).GetValue(instance);
				case 4:
					if (member is PropertyInfo)
					{
						num = 1;
						break;
					}
					return null;
				default:
					num = ((!(member is FieldInfo)) ? 4 : 3);
					break;
				case 6:
					return propertyInfo3.GetValue(obj5, (object[])index2);
				case 1:
					{
						PropertyInfo obj = member as PropertyInfo;
						if (index != -1)
						{
							obj2 = instance;
							propertyInfo = obj;
							num = 0;
						}
						else
						{
							obj2 = instance;
							propertyInfo = obj;
							num = 2;
						}
						break;
					}
					IL_00bd:
					index2 = obj4;
					obj5 = obj3;
					propertyInfo3 = propertyInfo2;
					num = 6;
					break;
				}
			}
		}

		public static void RTSetFieldOrPropValue(this MemberInfo member, object instance, object value, int index = -1)
		{
			int num = 2;
			PropertyInfo propertyInfo2 = default;
			object obj4 = default;
			object value2 = default;
			object index2 = default;
			PropertyInfo propertyInfo = default;
			object obj3 = default;
			object obj2 = default;
			while (true)
			{
				PropertyInfo propertyInfo3;
				object obj5;
				object obj6;
				object obj7;
				switch (num)
				{
				case 1:
					propertyInfo2.SetValue(obj4, value2, (object[])index2);
					return;
				default:
					if (member is FieldInfo)
					{
						num = 4;
						break;
					}
					goto IL_00a7;
				case 5:
					propertyInfo3 = propertyInfo;
					obj5 = obj3;
					obj6 = obj2;
					obj7 = ReflectionTools.SingleTempArgsArray((index));
					goto IL_00ce;
				case 4:
					(member as FieldInfo).SetValue(instance, value);
					goto IL_00a7;
				case 0:
					if (member is PropertyInfo)
					{
						num = 3;
						break;
					}
					return;
				case 6:
					propertyInfo3 = propertyInfo;
					obj5 = obj3;
					obj6 = obj2;
					obj7 = null;
					goto IL_00ce;
				case 3:
					{
						PropertyInfo obj = member as PropertyInfo;
						if (index != -1)
						{
							obj2 = value;
							obj3 = instance;
							propertyInfo = obj;
							num = 5;
						}
						else
						{
							obj2 = value;
							obj3 = instance;
							propertyInfo = obj;
							num = 6;
						}
						break;
					}
					IL_00a7:
					num = 0;
					break;
					IL_00ce:
					index2 = obj7;
					value2 = obj6;
					obj4 = obj5;
					propertyInfo2 = propertyInfo3;
					num = 1;
					break;
				}
			}
		}

		public static ConstructorInfo[] RTGetConstructors(this Type type)
		{
			int num = 0;
			ConstructorInfo[] value;
			while (true)
			{
				switch (num)
				{
				case 1:
					value = type.GetConstructors((BindingFlags)(124));
					_typeConstructors[type] = value;
					break;
				default:
					if (!_typeConstructors.TryGetValue(type, out value))
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return value;
		}

		public static MethodInfo[] RTGetMethods(this Type type)
		{
			int num = 0;
			MethodInfo[] value;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_typeMethods.TryGetValue(type, out value))
					{
						goto IL_0016;
					}
					break;
				case 1:
					value = type.GetMethods((BindingFlags)ExprUtility.Multiply((1524651679), (868063748)));
					_typeMethods[type] = value;
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return value;
		}

		public static FieldInfo[] RTGetFields(this Type type)
		{
			int num = 0;
			FieldInfo[] value;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_typeFields.TryGetValue(type, out value))
					{
						goto IL_0016;
					}
					break;
				case 1:
					value = type.GetFields((BindingFlags)ExprUtility.Multiply((1524651679), (868063748)));
					_typeFields[type] = value;
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return value;
		}

		public static PropertyInfo[] RTGetProperties(this Type type)
		{
			int num = 1;
			PropertyInfo[] value;
			while (true)
			{
				switch (num)
				{
				case 0:
					value = type.GetProperties((BindingFlags)(124));
					_typeProperties[type] = value;
					break;
				default:
					if (!_typeProperties.TryGetValue(type, out value))
					{
						goto IL_004f;
					}
					break;
				}
				break;
				IL_004f:
				num = 0;
			}
			return value;
		}

		public static EventInfo[] RTGetEvents(this Type type)
		{
			int num = 0;
			EventInfo[] value;
			while (true)
			{
				switch (num)
				{
				case 1:
					value = type.GetEvents((BindingFlags)(124));
					_typeEvents[type] = value;
					break;
				default:
					if (!_typeEvents.TryGetValue(type, out value))
					{
						goto IL_003e;
					}
					break;
				}
				break;
				IL_003e:
				num = 1;
			}
			return value;
		}

		public static object[] RTGetAllAttributes(this Type type)
		{
			switch (0)
			{
			default:
			{
				if (!_typeAttributes.TryGetValue(type, out var value))
				{
					try
					{
						switch (0)
						{
						default:
							value = type.GetCustomAttributes((byte)(1) != 0);
							return value;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							_typeAttributes[type] = value;
							break;
						}
					}
				}
				return value;
			}
			}
		}

		public static bool RTIsDefined<T>(this Type type, bool inherited) where T : Attribute
		{
			return ((Type)(type)).RTIsDefined((Type)(typeof(T)), ((inherited ? ((byte)1) : ((byte)0))) != 0);
		}

		public static bool RTIsDefined(this Type type, Type attributeType, bool inherited)
		{
			return ((!inherited) ? 1 : 0) switch
			{
				0 => ((Type)(type)).RTGetAttribute((Type)(attributeType), ((inherited ? ((byte)1) : ((byte)0))) != 0) != null, 
				_ => type.IsDefined(attributeType, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0), 
			};
		}

		public static T RTGetAttribute<T>(this Type type, bool inherited) where T : Attribute
		{
			return (T)((Type)(type)).RTGetAttribute((Type)(typeof(T)), ((inherited ? ((byte)1) : ((byte)0))) != 0);
		}

		public static Attribute RTGetAttribute(this Type type, Type attributeType, bool inherited)
		{
			int num = 4;
			int num2 = default;
			Attribute attribute = default;
			object[] array = default;
			Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004d;
				case 5:
					attribute = (Attribute)array[num2];
					type2 = attribute.GetType();
					if (((Type)(type2)).RTIsAssignableTo((Type)(attributeType)))
					{
						if (!inherited)
						{
							num = 1;
							continue;
						}
						goto IL_002b;
					}
					goto IL_0056;
				case 3:
					if (num2 < array.Length)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					if (type.IsDefined(type2, (byte)(0) != 0))
					{
						goto IL_002b;
					}
					goto IL_0056;
				case 0:
					num2 += 1;
					goto IL_004d;
				default:
					{
						array = ((Type)(type)).RTGetAllAttributes();
						if (array != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_002b:
					return attribute;
					IL_0056:
					num = 0;
					continue;
					IL_004d:
					num = 3;
					continue;
				}
				break;
			}
			return null;
		}

		public static object[] RTGetAllAttributes(this MemberInfo member)
		{
			int num = 1;
			object[] value;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_memberAttributes.TryGetValue(member, out value))
					{
						goto IL_0027;
					}
					break;
				case 0:
					value = member.GetCustomAttributes((byte)(1) != 0);
					_memberAttributes[member] = value;
					break;
				}
				break;
				IL_0027:
				num = 0;
			}
			return value;
		}

		public static bool RTIsDefined<T>(this MemberInfo member, bool inherited) where T : Attribute
		{
			return ((MemberInfo)(member)).RTIsDefined((Type)(typeof(T)), ((inherited ? ((byte)1) : ((byte)0))) != 0);
		}

		public static bool RTIsDefined(this MemberInfo member, Type attributeType, bool inherited)
		{
			return (inherited ? 0 : 1) switch
			{
				0 => ((MemberInfo)(member)).RTGetAttribute((Type)(attributeType), ((inherited ? ((byte)1) : ((byte)0))) != 0) != null, 
				_ => member.IsDefined(attributeType, (byte)(0) != 0), 
			};
		}

		public static T RTGetAttribute<T>(this MemberInfo member, bool inherited) where T : Attribute
		{
			return (T)((MemberInfo)(member)).RTGetAttribute((Type)(typeof(T)), ((inherited ? ((byte)1) : ((byte)0))) != 0);
		}

		public static Attribute RTGetAttribute(this MemberInfo member, Type attributeType, bool inherited)
		{
			int num2 = default;
			Type type = default;
			object[] array = default;
			Attribute attribute = default;
						goto __obf_state_204_default;
			__obf_state_204_4:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_002b;
			__obf_state_204_0:
				if (member.IsDefined(type, (byte)(0) != 0))
				{
					goto IL_0024;
				}
				goto IL_004d;
			__obf_state_204_default:
				array = ((MemberInfo)(member)).RTGetAllAttributes();
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_002b;
			__obf_state_204_1:
				if (num2 < array.Length)
				{
					goto __obf_state_204_2;
				}
				return null;
			__obf_state_204_2:
				{
					attribute = (Attribute)array[num2];
					type = attribute.GetType();
					if (((Type)(type)).RTIsAssignableTo((Type)(attributeType)))
					{
						if (!inherited)
						{
							goto __obf_state_204_0;
						}
						goto IL_0024;
					}
					goto IL_004d;
				}
			IL_0024:
				return attribute;
			IL_004d:
				goto __obf_state_204_4;
			IL_002b:
				goto __obf_state_204_1;


		}

		[IteratorStateMachine(typeof(<RTGetAttributesRecursive>d__112<>))]
		public static IEnumerable<T> RTGetAttributesRecursive<T>(this Type type) where T : Attribute
		{
			return new <RTGetAttributesRecursive>d__112<T>(-2)
			{
				<>3__type = type
			};
		}

		public static ParameterInfo[] RTGetDelegateTypeParameters(this Type delegateType)
		{
						goto __obf_state_205_default;
			__obf_state_205_default:
				if (!(delegateType == null))
				{
					goto __obf_state_205_3;
				}
				goto IL_001e;
			__obf_state_205_3:
				if (!((Type)(delegateType)).RTIsSubclassOf((Type)(typeof(Delegate))))
				{
					goto IL_001e;
				}
				goto __obf_state_205_2;
			__obf_state_205_0:
				return new ParameterInfo[0];
			__obf_state_205_2:
				{
					return ((Type)(delegateType)).RTGetMethod((string)("Invoke")).GetParameters();
				}
			IL_001e:
				goto __obf_state_205_0;


		}

		public static T RTCreateDelegate<T>(this MethodInfo method, object instance) where T : Delegate
		{
			return (T)((MethodInfo)(method)).RTCreateDelegate((Type)(typeof(T)), (instance));
		}

		public static Delegate RTCreateDelegate(this MethodInfo method, Type type, object instance)
		{
			int num;
			if (instance != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 4;
			goto IL_0008;
			IL_0008:
			Type type3 = default;
			object obj = default;
			ParameterInfo[] array = default;
			Func<ParameterInfo, Type> func = default;
			Type type2 = default;
			while (true)
			{
				Type type4;
				object obj2;
				ParameterInfo[] array2;
				Func<ParameterInfo, Type> func2;
				switch (num)
				{
				case 3:
					method = ((Type)(type3)).RTGetMethod((string)(obj), (((IEnumerable<Type>)(((IEnumerable<ParameterInfo>)(array)).Select((Func<ParameterInfo, Type>)(func)))).ToArray()), (Type)(null), (null));
					break;
				case 0:
					type4 = type2;
					obj2 = method.Name;
					array2 = method.GetParameters();
					func2 = <>c.<>9__115_0;
					if (func2 == null)
					{
						func = func2;
						array = array2;
						obj = obj2;
						type3 = type4;
						num = 1;
						continue;
					}
					goto IL_00cf;
				case 1:
					type4 = type3;
					obj2 = obj;
					array2 = array;
					func2 = (<>c.<>9__115_0 = (ParameterInfo p) => p.ParameterType);
					goto IL_00cf;
				default:
					type2 = instance.GetType();
					if (method.DeclaringType != type2)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					{
						return Delegate.CreateDelegate(type, instance, method);
					}
					IL_00cf:
					func = func2;
					array = array2;
					obj = obj2;
					type3 = type4;
					num = 3;
					continue;
				}
				break;
			}
			goto IL_0024;
		}

		public static Delegate ConvertDelegate(Delegate originalDelegate, Type targetDelegateType)
		{
			return Delegate.CreateDelegate(targetDelegateType, originalDelegate.Target, originalDelegate.Method);
		}

		public static bool IsReadOnly(this FieldInfo field)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return field.IsLiteral;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = (field.IsInitOnly ? 2 : 0);
			}
		}

		public static bool IsConstant(this FieldInfo field)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return field.IsStatic;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!((FieldInfo)(field)).IsReadOnly()) ? 0 : 2);
			}
		}

		public static bool IsStatic(this EventInfo info)
		{
			int num = 1;
			MethodInfo addMethod = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return addMethod.IsStatic;
				}
				addMethod = info.GetAddMethod();
				num = ((addMethod != null) ? 2 : 0);
			}
		}

		public static bool IsStatic(this PropertyInfo info)
		{
			int num = 2;
			MethodInfo getMethod = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return getMethod.IsStatic;
				}
				getMethod = info.GetGetMethod();
				num = ((!(getMethod != null)) ? 1 : 0);
			}
		}

		public static bool IsParams(this ParameterInfo parameter, ParameterInfo[] parameters)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return parameter.IsDefined(typeof(ParamArrayAttribute), (byte)(0) != 0);
				case 0:
					return (byte)(0) != 0;
				}
				num = ((parameter.Position != ExprUtility.Subtract((parameters.Length), (1))) ? 0 : 2);
			}
		}

		public static bool IsObsolete(this MemberInfo member, bool inherited = true)
		{
			MemberInfo memberInfo = default;
			MethodInfo methodInfo = default;
						goto __obf_state_206_default;
			__obf_state_206_default:
				{
					if (_obsoleteCache.TryGetValue(member, out var value))
					{
						return value;
					}
					goto __obf_state_206_4;
				}
			__obf_state_206_2:
				memberInfo = ((MethodInfo)(methodInfo)).GetAccessorProperty();
				goto IL_004e;
			__obf_state_206_4:
				memberInfo = member;
				if (member is MethodInfo)
				{
					goto __obf_state_206_3;
				}
				goto IL_004e;
			__obf_state_206_3:
				methodInfo = (MethodInfo)member;
				if (((MethodInfo)(methodInfo)).IsPropertyAccessor())
				{
					goto __obf_state_206_2;
				}
				goto IL_004e;
			__obf_state_206_0:
				{
					bool flag = ((MemberInfo)(memberInfo)).RTIsDefined<ObsoleteAttribute>(((inherited ? ((byte)1) : ((byte)0))) != 0);
					return _obsoleteCache[member] = flag;
				}
			IL_004e:
				goto __obf_state_206_0;


		}

		public static PropertyInfo GetBaseDefinition(this PropertyInfo propertyInfo)
		{
			int num = 2;
			ParameterInfo[] array = default;
			MethodInfo methodInfo = default;
			Func<ParameterInfo, Type> func = default;
			MethodInfo baseDefinition = default;
			while (true)
			{
				ParameterInfo[] array2;
				Func<ParameterInfo, Type> func2;
				switch (num)
				{
				case 3:
					array2 = array;
					func2 = (<>c.<>9__123_0 = (ParameterInfo p) => p.ParameterType);
					goto IL_00b3;
				default:
					methodInfo = ((IEnumerable<MethodInfo>)(propertyInfo.GetAccessors((byte)(1) != 0))).FirstOrDefault();
					if (!(methodInfo == null))
					{
						num = 0;
						break;
					}
					return null;
				case 4:
					array2 = propertyInfo.GetIndexParameters();
					func2 = <>c.<>9__123_0;
					if (func2 == null)
					{
						func = func2;
						array = array2;
						num = 3;
						break;
					}
					goto IL_00b3;
				case 0:
					baseDefinition = methodInfo.GetBaseDefinition();
					if (baseDefinition == methodInfo)
					{
						return propertyInfo;
					}
					num = 4;
					break;
				case 1:
					{
						Type[] types = ((IEnumerable<Type>)(((IEnumerable<ParameterInfo>)(array)).Select((Func<ParameterInfo, Type>)(func)))).ToArray();
						return baseDefinition.DeclaringType.GetProperty(propertyInfo.Name, (BindingFlags)(124), null, propertyInfo.PropertyType, types, null);
					}
					IL_00b3:
					func = func2;
					array = array2;
					num = 1;
					break;
				}
			}
		}

		public static FieldInfo GetBaseDefinition(this FieldInfo fieldInfo)
		{
			return ((Type)(fieldInfo.DeclaringType)).RTGetField((string)(fieldInfo.Name), (((byte)(0))) != 0);
		}

		public static MethodInfo[] GetExtensionMethods(this Type targetType)
		{
			int num = 0;
			List<MethodInfo> list = default;
			Type[] array = default;
			int num2 = default;
			Type type = default;
			MethodInfo methodInfo = default;
			int num3 = default;
			MethodInfo[] array3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					list = new List<MethodInfo>();
					array = ReflectionTools.GetAllTypes((((byte)(0))) != 0);
					num2 = 0;
					goto IL_0240;
				default:
				{
					MethodInfo[] value = null;
					if (!_typeExtensions.TryGetValue(targetType, out value))
					{
						num = 1;
						break;
					}
					return value;
				}
				case 2:
					{
						type = array[num2];
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!((Type)(type)).RTIsDefined<ExtensionAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
									{
										break;
									}
									goto end_IL_007e;
								default:
									if (!type.IsSealed)
									{
										break;
									}
									num = 2;
									continue;
								case 2:
									if (type.IsGenericType)
									{
										break;
									}
									num = 1;
									continue;
								}
								break;
							}
							goto IL_0187;
							end_IL_007e:;
						}
						catch (Exception)
						{
							switch (0)
							{
							case 0:
								break;
							}
						}
						num = 5;
						goto IL_0129;
					}
					IL_0129:
					while (true)
					{
						switch (num)
						{
						case 4:
							list.Add(methodInfo);
							goto IL_01ea;
						case 0:
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0163;
						default:
							array3 = ((Type)(type)).RTGetMethods();
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0163;
						case 7:
							break;
						case 6:
							goto IL_01f6;
						case 3:
							if (((Type)(methodInfo.GetParameters()[0].ParameterType)).RTIsAssignableFrom((Type)(targetType)))
							{
								num = 4;
								continue;
							}
							goto IL_01ea;
						case 2:
							methodInfo = array3[num3];
							if (((MethodInfo)(methodInfo)).IsExtensionMethod())
							{
								num = 3;
								continue;
							}
							goto IL_01ea;
						case 8:
							goto IL_0266;
						case 1:
							{
								return _typeExtensions[targetType] = list.ToArray();
							}
							IL_01ea:
							num = 0;
							continue;
							IL_0163:
							num = 8;
							continue;
						}
						break;
						IL_0266:
						if (num3 < array3.Length)
						{
							num = 2;
							continue;
						}
						goto IL_0187;
						IL_01f6:
						if (num2 >= array.Length)
						{
							num = 1;
							continue;
						}
						goto IL_0054;
					}
					num2 += 1;
					goto IL_0240;
					IL_0187:
					num = 7;
					goto IL_0129;
					IL_0054:
					num = 2;
					break;
					IL_0240:
					num = 6;
					goto IL_0129;
				}
			}
		}

		public static bool IsExtensionMethod(this MethodInfo method)
		{
			return ((MemberInfo)(method)).RTIsDefined<ExtensionAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public static bool IsPropertyAccessor(this MethodInfo method)
		{
			return ((MethodBase)(method)).GetMethodSpecialType() == (MethodType)ExprUtility.Xor((-2097817526), (-2097817525));
		}

		public static bool IsIndexerProperty(this PropertyInfo property)
		{
			return (nuint)property.GetIndexParameters().LongLength > (nuint)(0);
		}

		public static bool IsAutoProperty(this PropertyInfo property)
		{
						goto __obf_state_207_default;
			__obf_state_207_default:
				if (property.CanRead)
				{
					goto __obf_state_207_2;
				}
				goto IL_0026;
			__obf_state_207_0:
				return (byte)(0) != 0;
			__obf_state_207_2:
				if (property.CanWrite)
				{
					goto __obf_state_207_3;
				}
				goto IL_0026;
			__obf_state_207_3:
				{
					string text = ZString.Concat((string)("<"), (string)(property.Name), (string)(">k__BackingField"));
					return ((Type)(property.DeclaringType)).RTGetField((string)(text), (((byte)(0))) != 0) != null;
				}
			IL_0026:
				goto __obf_state_207_0;


		}

		public static PropertyInfo GetAccessorProperty(this MethodInfo method)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((MethodInfo)(method)).IsPropertyAccessor())
					{
						break;
					}
					return null;
				case 1:
					return ((Type)(((MemberInfo)(method)).RTReflectedOrDeclaredType())).RTGetProperty((string)(method.Name.Substring(4)));
				}
				num = 1;
			}
		}

		public static bool IsEnumerableCollection(this Type type)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!((Type)(typeof(IEnumerable))).RTIsAssignableFrom((Type)(type))) ? 5 : 6);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!((Type)(type)).RTIsGenericType()) ? 1 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				default:
					num = ((type == null) ? 3 : 2);
					break;
				case 1:
					return ((Type)(type)).RTIsArray();
				case 5:
					return (byte)(0) != 0;
				}
			}
		}

		public static Type GetEnumerableElementType(this Type type)
		{
			int num = 9;
			Type[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((Type)(typeof(IEnumerable))).RTIsAssignableFrom((Type)(type)))
					{
						return null;
					}
					num = 1;
					continue;
				case 1:
					if (!type.HasElementType)
					{
						num = 5;
						continue;
					}
					goto IL_00d2;
				case 4:
					if (((Type)(type)).RTIsGenericType())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					array = ((Type)(type)).RTGetGenericArguments();
					num = ((array.Length == (1)) ? 2 : 6);
					continue;
				case 8:
					return type.GetElementType();
				case 7:
					if (array.Length == 2)
					{
						num = 10;
						continue;
					}
					break;
				default:
					if (type == null)
					{
						return null;
					}
					num = 0;
					continue;
				case 2:
					return array[0];
				case 10:
					return array[1];
				case 6:
					if (((Type)(typeof(IDictionary))).RTIsAssignableFrom((Type)(type)))
					{
						num = 7;
						continue;
					}
					break;
				case 5:
					{
						if (!((Type)(type)).RTIsArray())
						{
							num = 4;
							continue;
						}
						goto IL_00d2;
					}
					IL_00d2:
					num = 8;
					continue;
				}
				break;
			}
			return null;
		}

		public static Type GetSingleGenericArgument(this Type type)
		{
			Type[] array = default;
						goto __obf_state_208_default;
			__obf_state_208_default:
				if (((Type)(type)).RTIsGenericType())
				{
					goto __obf_state_208_1;
				}
				return null;
			__obf_state_208_1:
				array = ((Type)(type)).RTGetGenericArguments();
				if (array.Length != (1))
				{
					return null;
				}
				goto __obf_state_208_2;
			__obf_state_208_2:
				return array[0];


		}

		public static Type GetFirstGenericParameterConstraintType(this Type type)
		{
						goto __obf_state_209_default;
			__obf_state_209_2:
				{
					type = type.GetGenericTypeDefinition();
					Type type2 = ((IEnumerable<Type>)(((IEnumerable<Type>)(((Type)(type)).RTGetGenericArguments())).First().GetGenericParameterConstraints())).FirstOrDefault();
					if (!(type2 != null))
					{
						goto __obf_state_209_0;
					}
					return type2;
				}
			__obf_state_209_3:
				if (!((Type)(type)).RTIsGenericType())
				{
					goto IL_0056;
				}
				goto __obf_state_209_2;
			__obf_state_209_0:
				return typeof(object);
			__obf_state_209_default:
				{
					if (!(type == null))
					{
						goto __obf_state_209_3;
					}
					goto IL_0056;
				}
			IL_0056:
				return null;


		}

		public static Type GetFirstGenericParameterConstraintType(this MethodInfo method)
		{
						goto __obf_state_210_default;
			__obf_state_210_3:
				{
					method = method.GetGenericMethodDefinition();
					Type type = ((IEnumerable<Type>)(((IEnumerable<Type>)(((MethodInfo)(method)).RTGetGenericArguments())).First().GetGenericParameterConstraints())).FirstOrDefault();
					if (!(type != null))
					{
						goto __obf_state_210_1;
					}
					return type;
				}
			__obf_state_210_1:
				return typeof(object);
			__obf_state_210_2:
				if (method.IsGenericMethod)
				{
					goto __obf_state_210_3;
				}
				goto IL_0026;
			__obf_state_210_default:
				{
					if (!(method == null))
					{
						goto __obf_state_210_2;
					}
					goto IL_0026;
				}
			IL_0026:
				return null;


		}

		public static bool TryMakeGeneric(this Type def, Type argType, out Type result)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!def.IsGenericType)
					{
						goto IL_003b;
					}
					try
					{
						switch (0)
						{
						default:
						{
							Type genericTypeDefinition = def.GetGenericTypeDefinition();
							Type[] array = new Type[ExprUtility.Xor((-2097817526), (-2097817525))];
							array[0] = argType;
							result = genericTypeDefinition.MakeGenericType(array);
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						}
					}
					catch
					{
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
				case 3:
					if (!(argType == null))
					{
						num = 0;
						break;
					}
					goto IL_003b;
				case 1:
					return (byte)(0) != 0;
				default:
					{
						result = null;
						if (!(def == null))
						{
							num = 3;
							break;
						}
						goto IL_003b;
					}
					IL_003b:
					num = 1;
					break;
				}
			}
		}

		public static bool TryMakeGeneric(this MethodInfo def, Type argType, out MethodInfo result)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!def.IsGenericMethod)
					{
						goto IL_0065;
					}
					try
					{
						switch (0)
						{
						default:
						{
							MethodInfo genericMethodDefinition = def.GetGenericMethodDefinition();
							Type[] array = new Type[1];
							array[0] = argType;
							result = genericMethodDefinition.MakeGenericMethod(array);
							return (byte)(1) != 0;
						}
						}
					}
					catch
					{
						return 0 switch
						{
							_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						};
					}
				case 2:
					if (!(argType == null))
					{
						num = 1;
						break;
					}
					goto IL_0065;
				case 3:
					return (byte)(0) != 0;
				default:
					{
						result = null;
						if (!(def == null))
						{
							num = 2;
							break;
						}
						goto IL_0065;
					}
					IL_0065:
					num = 3;
					break;
				}
			}
		}

		public static Array Resize(this Array array, int newSize)
		{
			if (array == null)
			{
				return null;
			}
			int num = 0;
			Array array2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int length = array.Length;
					array2 = Array.CreateInstance(array.GetType().GetElementType(), newSize);
					num2 = TSMath.Min((length), (newSize));
					if (num2 > 0)
					{
						goto IL_0018;
					}
					break;
				}
				case 1:
					Array.Copy(array, array2, num2);
					break;
				}
				break;
				IL_0018:
				num = 1;
			}
			return array2;
		}

		public static bool TryConvert(Type fromType, Type toType, out UnaryExpression exp)
		{
			try
			{
				switch (0)
				{
				default:
					exp = Expression.Convert((Expression)(Expression.Parameter((Type)(fromType), (string)(null))), (Type)(toType));
					return (byte)(1) != 0;
				}
			}
			catch
			{
				switch (0)
				{
				default:
					exp = null;
					return (byte)(0) != 0;
				}
			}
		}

		public static void DigFields(object root, Predicate<FieldInfo> move, Action<object> push, Action<object> pop)
		{
			if (root == null)
			{
				return;
			}
			int num = 0;
			FieldInfo fieldInfo = default;
			Type type = default;
			FieldInfo[] array = default;
			int num2 = default;
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (fieldInfo.FieldType != typeof(string))
					{
						num = 1;
						break;
					}
					goto IL_0345;
				case 5:
					if (type == typeof(string))
					{
						return;
					}
					if (push != null)
					{
						num = 4;
						break;
					}
					goto IL_00e9;
				case 9:
					fieldInfo = array[num2];
					if (!fieldInfo.IsStatic)
					{
						num = 8;
						break;
					}
					goto IL_0345;
				case 2:
					array = ((Type)(type)).RTGetFields();
					num2 = 0;
					goto IL_0375;
				case 4:
					push(root);
					goto IL_00e9;
				case 10:
					value = fieldInfo.GetValue(root);
					if (value != null)
					{
						num = 3;
						break;
					}
					goto IL_0345;
				case 8:
					if (!fieldInfo.FieldType.IsPrimitive)
					{
						num = 6;
						break;
					}
					goto IL_0345;
				case 1:
					if (move(fieldInfo))
					{
						num = 10;
						break;
					}
					goto IL_0345;
				default:
					type = root.GetType();
					if (!type.IsPrimitive)
					{
						num = 5;
						break;
					}
					return;
				case 3:
				{
					if (value is IList)
					{
						num = 7;
						break;
					}
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							goto end_IL_0240;
						}
						if (value is IDictionary)
						{
							num = 1;
							continue;
						}
						goto IL_033c;
						continue;
						end_IL_0240:
						break;
					}
					IEnumerator enumerator = ((IDictionary)value).Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_029e:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_028d;
									}
									num = 1;
									continue;
								}
								ReflectionTools.DigFields((enumerator.Current), (Predicate<FieldInfo>)(move), (Action<object>)(push), (Action<object>)(pop));
								goto IL_029e;
								continue;
								end_IL_028d:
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
							if (enumerator is IDisposable disposable2)
							{
								disposable2.Dispose();
							}
							break;
						}
					}
					goto IL_0345;
				}
				case 7:
					{
						IEnumerator enumerator = ((IList)value).GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ea:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_01b8;
									}
									ReflectionTools.DigFields((enumerator.Current), (Predicate<FieldInfo>)(move), (Action<object>)(push), (Action<object>)(pop));
									goto IL_01ea;
									continue;
									end_IL_01b8:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						goto IL_0345;
					}
					IL_0312:
					while (true)
					{
						switch (num)
						{
						case 3:
							goto IL_0353;
						case 2:
							pop(root);
							return;
						case 0:
							goto IL_0387;
						}
						break;
						IL_0387:
						if (num2 >= array.Length)
						{
							if (pop != null)
							{
								num = 2;
								continue;
							}
							return;
						}
						goto IL_0178;
					}
					ReflectionTools.DigFields((value), (Predicate<FieldInfo>)(move), (Action<object>)(push), (Action<object>)(pop));
					goto IL_0345;
					IL_0178:
					num = 9;
					break;
					IL_0353:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0375;
					IL_033c:
					num = 1;
					goto IL_0312;
					IL_00e9:
					num = 2;
					break;
					IL_0375:
					num = 0;
					goto IL_0312;
					IL_0345:
					num = 3;
					goto IL_0312;
				}
			}
		}

		public static Func<T, TResult> GetFieldGetter<T, TResult>(FieldInfo info)
		{
			return (T instance) => (TResult)info.GetValue(instance);
		}

		public static Action<T, TValue> GetFieldSetter<T, TValue>(FieldInfo info)
		{
			return (T instance, TValue value) =>
			{
				info.SetValue(instance, value);
			};
		}

		public static Action<T, TValue> GetFieldOrPropSetter<T, TValue>(MemberInfo info)
		{
			return (T x, TValue v) =>
			{
				((MemberInfo)(info)).RTSetFieldOrPropValue((x), (v), (-1));
			};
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
						return ReflectionTools.GetRelativeMember((Type)(root.GetType()), (string)(path));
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

		public static MemberInfo GetRelativeMember(Type type, string path)
		{
			int num = 0;
			string[] array = default;
			int num2 = default;
			MemberInfo memberInfo = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((path.IndexOf((char)ExprUtility.Xor((-1358065151), (-1358065105))) >= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 2);
					break;
				case 3:
				{
					string text = array[num2];
					memberInfo = ((Type)(type)).RTGetFieldOrProp((string)(text));
					if (memberInfo == null)
					{
						return null;
					}
					num = 8;
					break;
				}
				case 2:
					return ((Type)(type)).RTGetFieldOrProp((string)(path));
				default:
					if (!(type == null))
					{
						num = 4;
						break;
					}
					goto IL_0037;
				case 4:
					if (!string.IsNullOrEmpty(path))
					{
						num = 5;
						break;
					}
					goto IL_0037;
				case 8:
					type = ((MemberInfo)(memberInfo)).RTGetFieldOrPropType();
					if (!(type == null))
					{
						num = 7;
						break;
					}
					return null;
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0077;
				case 1:
					memberInfo = null;
					array = path.Split((char)(46), (StringSplitOptions)(0));
					num2 = 0;
					goto IL_0077;
				case 6:
					{
						if (num2 < array.Length)
						{
							num = 3;
							break;
						}
						return memberInfo;
					}
					IL_0077:
					num = 6;
					break;
					IL_0037:
					return null;
				}
			}
		}

		public static object GetRelativeMemberParent(object root, string path)
		{
			if (root != null)
			{
				int num = 3;
				string[] array = default;
				MemberInfo memberInfo = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						array = path.Split((char)(46), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
						if (array.Length != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 2;
							continue;
						}
						return root;
					case 2:
						memberInfo = ((Type)(root.GetType())).RTGetFieldOrProp((string)(array[0]));
						if (!(memberInfo == null))
						{
							num = 1;
							continue;
						}
						return null;
					case 1:
						root = ((MemberInfo)(memberInfo)).RTGetFieldOrPropValue((root), (-1));
						return ReflectionTools.GetRelativeMemberParent((root), (string)(string.Join(".", array, 1, array.Length - (1))));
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

		public static void SetRelativeMemberParent(object root, string path, object parent)
		{
			if (root == null)
			{
				return;
			}
			string[] array = default;
						goto __obf_state_211_default;
			__obf_state_211_1:
				array = path.Split((char)(46), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
				if (array.Length < 2)
				{
					return;
				}
				goto __obf_state_211_0;
			__obf_state_211_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_211_1;
				}
				return;
			__obf_state_211_0:
				ReflectionTools.SetRelativeMemberParent((root), (array), (0), (parent));
				return;


		}

		private static void SetRelativeMemberParent(object owner, string[] parts, int index, object parent)
		{
			int num = 1;
			MemberInfo memberInfo = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((MemberInfo)(memberInfo)).RTSetFieldOrPropValue((owner), (obj), (-1));
					return;
				case 5:
					obj = ((MemberInfo)(memberInfo)).RTGetFieldOrPropValue((owner), (-1));
					if (obj == null)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					((MemberInfo)(memberInfo)).RTSetFieldOrPropValue((owner), (parent), (-1));
					return;
				case 4:
					ReflectionTools.SetRelativeMemberParent((obj), (parts), (index + ExprUtility.Xor((-2097817526), (-2097817525))), (parent));
					if (obj.GetType().IsValueType)
					{
						num = 3;
						break;
					}
					return;
				default:
					memberInfo = ((Type)(owner.GetType())).RTGetFieldOrProp((string)(parts[index]));
					if (memberInfo == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					num = ((index == parts.Length - 2) ? 2 : 5);
					break;
				}
			}
		}

		public static Type RTGetFieldOrPropType(this MemberInfo member)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (member as PropertyInfo).PropertyType;
				case 3:
					return (member as FieldInfo).FieldType;
				default:
					num = ((!(member is FieldInfo)) ? 2 : 3);
					break;
				case 2:
					if (member is PropertyInfo)
					{
						num = 1;
						break;
					}
					return null;
				}
			}
		}

		public static string[] GetMemberPaths(Type type, Predicate<Type> shouldInclude, Predicate<Type> shouldContinue, string currentPath = "", Dictionary<string, HashSet<Type>> recursionCheck = null)
		{
			int num = 12;
			int num2 = default;
			List<string> list = default;
			PropertyInfo propertyInfo = default;
			FieldInfo fieldInfo = default;
			FieldInfo[] fields = default;
			PropertyInfo[] properties = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0310;
				default:
					list = new List<string>();
					if (recursionCheck == null)
					{
						recursionCheck = new Dictionary<string, HashSet<Type>>();
					}
					num = 2;
					break;
				case 9:
					if (shouldInclude(propertyInfo.PropertyType))
					{
						num = 3;
						break;
					}
					goto IL_0088;
				case 5:
					if (propertyInfo.CanRead)
					{
						num = 4;
						break;
					}
					goto IL_02dd;
				case 1:
					return list.ToArray();
				case 10:
					if (propertyInfo.CanWrite)
					{
						num = 9;
						break;
					}
					goto IL_0088;
				case 18:
					num = ((!((HashSet<Type>)(recursionCheck[currentPath])).Contains((Type)(type))) ? 15 : 1);
					break;
				case 8:
					list.AddRange(ReflectionTools.GetMemberPaths((Type)(propertyInfo.PropertyType), (Predicate<Type>)(shouldInclude), (Predicate<Type>)(shouldContinue), (string)(currentPath + propertyInfo.Name + "."), (Dictionary<string, HashSet<Type>>)(recursionCheck)));
					goto IL_02dd;
				case 3:
					list.Add(currentPath + propertyInfo.Name);
					goto IL_02dd;
				case 20:
					if (shouldContinue(fieldInfo.FieldType))
					{
						num = 11;
						break;
					}
					goto IL_02ad;
				case 13:
					num = ((num2 < fields.Length) ? 19 : 6);
					break;
				case 16:
					fields = type.GetFields((BindingFlags)(20));
					num2 = 0;
					goto IL_0310;
				case 21:
					list.Add(currentPath + fieldInfo.Name);
					goto IL_02ad;
				case 15:
					((HashSet<Type>)(recursionCheck[currentPath])).Add((Type)(type));
					properties = type.GetProperties((BindingFlags)(20));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0200;
				case 7:
					num = ((num2 >= properties.Length) ? 16 : 22);
					break;
				case 11:
					list.AddRange(ReflectionTools.GetMemberPaths((Type)(fieldInfo.FieldType), (Predicate<Type>)(shouldInclude), (Predicate<Type>)(shouldContinue), (string)(currentPath + fieldInfo.Name + "."), (Dictionary<string, HashSet<Type>>)(recursionCheck)));
					goto IL_02ad;
				case 14:
					recursionCheck[currentPath] = new HashSet<Type>();
					goto IL_0127;
				case 2:
					if (!recursionCheck.ContainsKey(currentPath))
					{
						num = 14;
						break;
					}
					goto IL_0127;
				case 19:
					fieldInfo = fields[num2];
					num = (shouldInclude(fieldInfo.FieldType) ? 21 : 20);
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0200;
				case 4:
					if (shouldContinue(propertyInfo.PropertyType))
					{
						num = 8;
						break;
					}
					goto IL_02dd;
				case 22:
					propertyInfo = properties[num2];
					if (propertyInfo.CanRead)
					{
						num = 10;
						break;
					}
					goto IL_0088;
				case 6:
					{
						return list.ToArray();
					}
					IL_0088:
					num = 5;
					break;
					IL_0127:
					num = 18;
					break;
					IL_0200:
					num = 7;
					break;
					IL_0310:
					num = 13;
					break;
					IL_02dd:
					num = 0;
					break;
					IL_02ad:
					num = 17;
					break;
				}
			}
		}
	}
}
