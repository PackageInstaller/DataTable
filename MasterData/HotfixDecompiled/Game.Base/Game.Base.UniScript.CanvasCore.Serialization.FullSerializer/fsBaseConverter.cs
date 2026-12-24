namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public abstract class fsBaseConverter
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<fsDataType, string> <>9__6_0;

			internal string <FailExpectedType>b__6_0(fsDataType t)
			{
				return t.ToString();
			}
		}

		public fsSerializer Serializer;

		public virtual object CreateInstance(fsData data, Type storageType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					throw new InvalidOperationException(ZString.Concat((string)("Please override CreateInstance for "), (string)(GetType().FullName), (string)("; the object graph for "), (Type)(storageType), (string)(" can contain potentially contain cycles, so separated instance creation "), (string)("is needed")));
				}
				if (((fsBaseConverter)(this)).RequestCycleSupport((Type)(storageType)))
				{
					num = 1;
					continue;
				}
				return storageType;
			}
		}

		public virtual bool RequestCycleSupport(Type storageType)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((storageType == typeof(string)) ? 1 : 0);
					break;
				case 0:
					num = ((!storageType.IsClass) ? 4 : 2);
					break;
				case 4:
					return storageType.IsInterface;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				}
			}
		}

		public virtual bool RequestInheritanceSupport(Type storageType)
		{
			return (storageType.IsSealed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		public abstract fsResult TrySerialize(object instance, out fsData serialized, Type storageType);

		public abstract fsResult TryDeserialize(fsData data, ref object instance, Type storageType);

		protected fsResult FailExpectedType(fsData data, params fsDataType[] types)
		{
			int num = 0;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			fsDataType[] array = default;
			Func<fsDataType, string> func = default;
			while (true)
			{
				object obj4;
				object obj5;
				object obj6;
				fsDataType[] array2;
				Func<fsDataType, string> func2;
				switch (num)
				{
				case 1:
					obj4 = obj;
					obj5 = obj2;
					obj6 = obj3;
					array2 = array;
					func2 = (<>c.<>9__6_0 = (fsDataType t) => t.ToString());
					goto IL_0071;
				default:
					obj4 = GetType().Name;
					obj5 = " expected one of ";
					obj6 = ", ";
					array2 = types;
					func2 = <>c.<>9__6_0;
					if (func2 == null)
					{
						func = func2;
						array = array2;
						obj3 = obj6;
						obj2 = obj5;
						obj = obj4;
						num = 1;
						break;
					}
					goto IL_0071;
				case 2:
					{
						return fsResult.Fail((string)(ZString.Concat((string)(obj), (string)(obj2), (string)(ZString.Join((string)(obj3), (((IEnumerable<string>)(((IEnumerable<fsDataType>)(array)).Select((Func<fsDataType, string>)(func)))).ToArray()))), (string)(" but got "), (fsDataType)((int)((fsData)(data)).Type), (string)(" in "), (fsData)(data))));
					}
					IL_0071:
					func = func2;
					array = array2;
					obj3 = obj6;
					obj2 = obj5;
					obj = obj4;
					num = 2;
					break;
				}
			}
		}

		protected fsResult CheckType(fsData data, fsDataType type)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return fsResult.Fail((string)(ZString.Concat((string)(GetType().Name), (string)(" expected "), (fsDataType)((int)type), (string)(" but got "), (fsDataType)((int)((fsData)(data)).Type), (string)(" in "), (fsData)(data))));
				}
				if (((fsData)(data)).Type != type)
				{
					num = 0;
					continue;
				}
				return fsResult.Success;
			}
		}

		protected unsafe fsResult CheckKey(fsData data, string key, out fsData subitem)
		{
			return ((fsBaseConverter)(this)).CheckKey((Dictionary<string, fsData>)(((fsData)(data)).AsDictionary), (string)(key), out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref subitem)));
		}

		protected fsResult CheckKey(Dictionary<string, fsData> data, string key, out fsData subitem)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!data.TryGetValue(key, out subitem))
					{
						break;
					}
					return fsResult.Success;
				case 0:
					return fsResult.Fail((string)(ZString.Concat((string)(GetType().Name), (string)(" requires a <"), (string)(key), (string)("> key in the data "), (Dictionary<string, fsData>)(data))));
				}
				num = 0;
			}
		}

		protected fsResult SerializeMember<T>(Dictionary<string, fsData> data, Type overrideConverterType, string name, T value)
		{
			return SerializeMember(data, overrideConverterType, name, name, value);
		}

		protected unsafe fsResult SerializeMember<T>(Dictionary<string, fsData> data, Type overrideConverterType, string name, string fieldName, T value)
		{
			fsData fsData2 = default;
			fsResult result = ((fsSerializer)(Serializer)).TrySerialize((Type)(typeof(T)), (value), out *(fsData*)((UIntPtr)(&fsData2)), (Type)(overrideConverterType));
			fsData2.FieldName = fieldName;
			fsData2.FieldType = ((overrideConverterType != null) ? overrideConverterType : typeof(T));
			if (((fsResult*)((nint)(&result)))->Succeeded)
			{
				data[name] = fsData2;
			}
			return result;
		}

		protected unsafe fsResult DeserializeMember<T>(Dictionary<string, fsData> data, Type overrideConverterType, string name, out T value)
		{
			if (!data.TryGetValue(name, out var value2))
			{
				value = default;
				return fsResult.Fail((string)(ZString.Concat((string)("Unable to find member \""), (string)(name), (string)("\""))));
			}
			object obj = null;
			fsResult result = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(value2), (Type)(typeof(T)), ref *(object*)((UIntPtr)(&obj)), (Type)(overrideConverterType));
			value = (T)obj;
			return result;
		}
	}
}
