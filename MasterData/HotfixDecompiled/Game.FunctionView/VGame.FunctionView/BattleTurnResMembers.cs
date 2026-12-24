namespace VGame.FunctionView
{
	internal static class BattleTurnResMembers
	{
		internal struct Member
		{
			public readonly FieldInfo Field;

			public readonly PropertyInfo Property;

			public readonly EResourceMappingType MappingType;

			public readonly int DataType;

			public Member(FieldInfo field, ResourceMappingAttribute attribute)
			{
				Field = field;
				Property = null;
				MappingType = attribute.mappingType;
				DataType = attribute.dataType;
			}

			public Member(PropertyInfo property, ResourceMappingAttribute attribute)
			{
				Field = null;
				Property = property;
				MappingType = attribute.mappingType;
				DataType = attribute.dataType;
			}

			public object Get(object target)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return Field.GetValue(target);
					case 1:
						return Property.GetValue(target);
					}
					num = ((!(Field != null)) ? 1 : 2);
				}
			}
		}

		private static readonly Dictionary<System.Type, Member[]> ByType = new Dictionary<System.Type, Member[]>();

		private static readonly Member[] Empty = Array.Empty<Member>();

		private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		public static Member[] Of(System.Type type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (ByType.TryGetValue(type, out var array))
					{
						return array;
					}
					break;
				}
				case 1:
				{
					Member[] array = BattleTurnResMembers.Build((System.Type)(type));
					ByType.Add(type, array);
					return array;
				}
				}
				num = 1;
			}
		}

		private unsafe static Member[] Build(System.Type type)
		{
			switch (0)
			{
			default:
			{
				FieldInfo[] fields = type.GetFields((BindingFlags)ExprUtility.Add((582985239), (-582985187)));
				PropertyInfo[] properties = type.GetProperties((BindingFlags)(52));
				List<Member> list = default;
				VGame.Core.Pool.PooledObject<List<Member>> pooledObject = VGame.Core.Pool.ListPool<BattleTurnResMembers.Member>.Get(out *(List<BattleTurnResMembers.Member>*)((UIntPtr)(&list)));
				try
				{
					int num = 4;
					int num3 = default;
					ResourceMappingAttribute resourceMappingAttribute2 = default;
					ResourceMappingAttribute resourceMappingAttribute = default;
					PropertyInfo propertyInfo = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 6:
							num3 += 1;
							goto IL_0267;
						case 11:
							if (!BattleTurnResMembers.Ignored((ResourceMappingAttribute)(resourceMappingAttribute2)))
							{
								num = 13;
								break;
							}
							goto IL_0234;
						case 10:
							num = ((list.Count == 0) ? 16 : 0);
							break;
						case 14:
							resourceMappingAttribute = BattleTurnResMembers.AttributeOf((MemberInfo)(propertyInfo));
							if (resourceMappingAttribute != null)
							{
								num = 2;
								break;
							}
							goto IL_01d1;
						case 7:
							resourceMappingAttribute2 = BattleTurnResMembers.AttributeOf((MemberInfo)(fields[num2]));
							if (resourceMappingAttribute2 != null)
							{
								num = 11;
								break;
							}
							goto IL_0234;
						case 12:
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_018b;
						default:
							num2 = 0;
							goto IL_018b;
						case 2:
							if (!BattleTurnResMembers.Ignored((ResourceMappingAttribute)(resourceMappingAttribute)))
							{
								num = 9;
								break;
							}
							goto IL_01d1;
						case 15:
							num = ((num3 >= properties.Length) ? 10 : 5);
							break;
						case 5:
							propertyInfo = properties[num3];
							if (propertyInfo.CanRead)
							{
								num = 1;
								break;
							}
							goto IL_01d1;
						case 3:
							num3 = 0;
							goto IL_0267;
						case 8:
							num = ((num2 < fields.Length) ? 7 : 3);
							break;
						case 16:
							return Empty;
						case 13:
							list.Add(new Member(fields[num2], resourceMappingAttribute2));
							goto IL_0234;
						case 1:
							if (propertyInfo.GetIndexParameters().Length == 0)
							{
								num = 14;
								break;
							}
							goto IL_01d1;
						case 9:
							list.Add(new Member(propertyInfo, resourceMappingAttribute));
							goto IL_01d1;
						case 0:
							{
								return list.ToArray();
							}
							IL_0267:
							num = 15;
							break;
							IL_01d1:
							num = 6;
							break;
							IL_0234:
							num = 12;
							break;
							IL_018b:
							num = 8;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static bool Ignored(ResourceMappingAttribute attribute)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return attribute.mappingType == (EResourceMappingType)3;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((attribute.mappingType != EResourceMappingType.Json) ? 0 : 1);
			}
		}

		private static ResourceMappingAttribute AttributeOf(MemberInfo member)
		{
			object[] customAttributes = default;
						goto __obf_state_315_default;
			__obf_state_315_0:
				if (customAttributes.Length != 0)
				{
					goto __obf_state_315_1;
				}
				goto IL_001a;
			__obf_state_315_default:
				customAttributes = member.GetCustomAttributes(typeof(ResourceMappingAttribute), (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
				if (customAttributes != null)
				{
					goto __obf_state_315_0;
				}
				goto IL_001a;
			__obf_state_315_1:
				{
					return customAttributes[0] as ResourceMappingAttribute;
				}
			IL_001a:
				return null;


		}
	}
}
