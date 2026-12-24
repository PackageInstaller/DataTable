namespace GameDevWare.Dynamic.Expressions
{
	internal static class NameUtils
	{
		public struct TypeNestingEnumerator(Type type) : IEnumerator<Type>, IEnumerator, IDisposable, IEnumerable<Type>, IEnumerable
		{
			private readonly Type type = type;

			private Type current = null;

			public Type Current => current;

			object IEnumerator.Current => current;

			public bool MoveNext()
			{
				if (current == null)
				{
					Reset();
					return true;
				}
				if (current == type)
				{
					return false;
				}
				Type declaringType = type;
				while (declaringType != null && GetDeclaringType(declaringType) != current)
				{
					declaringType = GetDeclaringType(declaringType);
				}
				current = declaringType;
				return declaringType != null;
			}

			public void Reset()
			{
				current = type;
				while (GetDeclaringType(current) != null)
				{
					current = GetDeclaringType(current);
				}
			}

			public TypeNestingEnumerator GetEnumerator()
			{
				return this;
			}

			IEnumerator<Type> IEnumerable<Type>.GetEnumerator()
			{
				return this;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return this;
			}

			public void Dispose()
			{
			}
		}

		private static readonly string[] EmptyNames = new string[0];

		public static string[] GetTypeNames(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			string name = type.Name;
			if (string.IsNullOrEmpty(name))
			{
				return EmptyNames;
			}
			if (!(type == typeof(Array)))
			{
				if (!type.IsGenericType)
				{
					if (!(type == typeof(byte)))
					{
						if (!(type == typeof(sbyte)))
						{
							if (!(type == typeof(short)))
							{
								if (!(type == typeof(ushort)))
								{
									if (!(type == typeof(int)))
									{
										if (!(type == typeof(uint)))
										{
											if (!(type == typeof(long)))
											{
												if (!(type == typeof(ulong)))
												{
													if (!(type == typeof(float)))
													{
														if (!(type == typeof(double)))
														{
															if (!(type == typeof(decimal)))
															{
																if (!(type == typeof(char)))
																{
																	if (!(type == typeof(string)))
																	{
																		if (!(type == typeof(object)))
																		{
																			return new string[1] { WriteName(type).ToString() };
																		}
																		return new string[2]
																		{
																			"object",
																			WriteName(type).ToString()
																		};
																	}
																	return new string[2]
																	{
																		"string",
																		WriteName(type).ToString()
																	};
																}
																return new string[2]
																{
																	"char",
																	WriteName(type).ToString()
																};
															}
															return new string[2]
															{
																"decimal",
																WriteName(type).ToString()
															};
														}
														return new string[2]
														{
															"double",
															WriteName(type).ToString()
														};
													}
													return new string[2]
													{
														"float",
														WriteName(type).ToString()
													};
												}
												return new string[2]
												{
													"ulong",
													WriteName(type).ToString()
												};
											}
											return new string[2]
											{
												"long",
												WriteName(type).ToString()
											};
										}
										return new string[2]
										{
											"uint",
											WriteName(type).ToString()
										};
									}
									return new string[2]
									{
										"int",
										WriteName(type).ToString()
									};
								}
								return new string[2]
								{
									"ushort",
									WriteName(type).ToString()
								};
							}
							return new string[2]
							{
								"short",
								WriteName(type).ToString()
							};
						}
						return new string[2]
						{
							"sbyte",
							WriteName(type).ToString()
						};
					}
					return new string[2]
					{
						"byte",
						WriteName(type).ToString()
					};
				}
				return new string[2]
				{
					WriteName(type).ToString(),
					RemoveGenericSuffix(WriteName(type)).ToString()
				};
			}
			return new string[2]
			{
				name,
				name + "`1"
			};
		}

		public static string[] GetTypeFullNames(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			string fullName = type.FullName;
			if (string.IsNullOrEmpty(fullName))
			{
				return EmptyNames;
			}
			if (!(type == typeof(Array)))
			{
				if (!type.IsGenericType)
				{
					return new string[1] { WriteFullName(type).ToString() };
				}
				return new string[2]
				{
					WriteFullName(type).ToString(),
					RemoveGenericSuffix(WriteFullName(type)).ToString()
				};
			}
			return new string[2]
			{
				fullName,
				fullName + "`1"
			};
		}

		public static StringBuilder WriteFullName(Type type, StringBuilder builder = null, bool writeGenericArguments = false)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (builder == null)
			{
				builder = new StringBuilder();
			}
			Type[] array = ((type.IsGenericType & writeGenericArguments) ? type.GetGenericArguments() : Type.EmptyTypes);
			int num = 0;
			foreach (Type item in new TypeNestingEnumerator(type))
			{
				if (!string.IsNullOrEmpty(item.Namespace) && !item.IsNested)
				{
					builder.Append(type.Namespace);
					builder.Append('.');
				}
				int num2 = ((item.IsGenericType & writeGenericArguments) ? (item.GetGenericArguments().Length - num) : 0);
				WriteNameInternal(item, new ArraySegment<Type>(array, num, num2), builder);
				if (item != type)
				{
					builder.Append('.');
				}
				num += num2;
			}
			return builder;
		}

		public static StringBuilder WriteName(Type type, StringBuilder builder = null, bool writeGenericArguments = false)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (builder == null)
			{
				builder = new StringBuilder();
			}
			Type[] array = ((type.IsGenericType & writeGenericArguments) ? type.GetGenericArguments() : Type.EmptyTypes);
			int num = 0;
			foreach (Type item in new TypeNestingEnumerator(type))
			{
				int num2 = ((item.IsGenericType & writeGenericArguments) ? item.GetGenericArguments().Length : 0);
				WriteNameInternal(item, new ArraySegment<Type>(array, num, num2), builder);
				if (item != type)
				{
					builder.Append('.');
				}
				num += num2;
			}
			return builder;
		}

		public static string RemoveGenericSuffix(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			int num = name.IndexOf('`');
			int num2 = 0;
			if (num < 0)
			{
				return name;
			}
			StringBuilder stringBuilder = new StringBuilder(name.Length);
			while (num >= 0)
			{
				stringBuilder.Append(name, num2, num - num2);
				for (num++; num < name.Length && char.IsDigit(name[num]); num++)
				{
				}
				num2 = num;
				num = name.IndexOf('`', num2);
			}
			return stringBuilder.ToString();
		}

		public static StringBuilder RemoveGenericSuffix(StringBuilder builder)
		{
			return RemoveGenericSuffix(builder, 0, builder.Length);
		}

		public static StringBuilder RemoveGenericSuffix(StringBuilder builder, int startIndex, int count)
		{
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			if (startIndex < 0 || startIndex > builder.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			if (count < 0 || startIndex + count > builder.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count == 0 || startIndex == builder.Length)
			{
				return builder;
			}
			int num = startIndex + count;
			int num2 = builder.IndexOf('`', startIndex, count);
			int num3 = num2;
			while (num2 >= 0)
			{
				for (num2++; num2 < num && char.IsDigit(builder[num2]); num2++)
				{
				}
				int num4 = num2 - num3;
				builder.Remove(num3, num4);
				num -= num4;
				num2 = builder.IndexOf('`', num3, num - num3);
				num3 = num2;
			}
			return builder;
		}

		private static int IndexOf(this StringBuilder builder, char character, int startIndex, int count)
		{
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			if (startIndex < 0 || startIndex > builder.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			if (count < 0 || startIndex + count > builder.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count == 0 || startIndex == builder.Length)
			{
				return -1;
			}
			int i = startIndex;
			for (int num = startIndex + count; i < num; i++)
			{
				if (builder[i] == character)
				{
					return i;
				}
			}
			return -1;
		}

		private static Type GetDeclaringType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return type.DeclaringType;
		}

		private static void WriteNameInternal(Type type, ArraySegment<Type> genericArguments, StringBuilder builder)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			builder.Append(type.Name);
			if (genericArguments.Count <= 0)
			{
				return;
			}
			builder.Append("<");
			for (int i = genericArguments.Offset; i < genericArguments.Offset + genericArguments.Count; i++)
			{
				if (!genericArguments.Array[i].IsGenericParameter)
				{
					WriteFullName(genericArguments.Array[i], builder, writeGenericArguments: true);
				}
				builder.Append(',');
			}
			builder.Length--;
			builder.Append(">");
		}
	}
}
