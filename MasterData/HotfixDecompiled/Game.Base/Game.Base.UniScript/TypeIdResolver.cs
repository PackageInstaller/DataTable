namespace Game.Base.UniScript
{
	public class TypeIdResolver
	{
		public static Dictionary<Type, BiDirectionalDictionary<ushort, Type>> UnionDictByType = new Dictionary<Type, BiDirectionalDictionary<ushort, Type>>();

		private static readonly HashSet<Type> viewTypes = new HashSet<Type>();

		private static readonly Dictionary<Type, int> presentationTasks = new Dictionary<Type, int>();

		public static void RegisterPresentationTask(Type type, ushort id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0074;
			IL_0074:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			Type type2 = default;
			Dictionary<Type, int> dictionary = default;
			while (true)
			{
				Dictionary<Type, int> dictionary2;
				Type type3;
				int num3;
				switch (num)
				{
				case 2:
					dictionary2 = presentationTasks;
					type3 = type;
					num3 = id;
					if (TraceRt.On)
					{
						num2 = num3;
						type2 = type3;
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_0087;
				case 3:
					dictionary2 = dictionary;
					type3 = type2;
					num3 = num2;
					TraceRt.WS((253736120));
					goto IL_0087;
				case 0:
					{
						dictionary[type2] = num2;
						return;
					}
					IL_0087:
					num2 = num3;
					type2 = type3;
					dictionary = dictionary2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((13067627), (id));
			goto IL_0074;
		}

		public static int PresentationTaskId(Type type)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				}
				if (!presentationTasks.TryGetValue(type, out var value))
				{
					num = 0;
					continue;
				}
				return value;
			}
		}

		public static void AddViewType(Type type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			Type type2 = default;
			HashSet<Type> hashSet = default;
			while (true)
			{
				HashSet<Type> hashSet2;
				Type type3;
				switch (num)
				{
				case 1:
					hashSet2 = viewTypes;
					type3 = type;
					if (TraceRt.On)
					{
						type2 = type3;
						hashSet = hashSet2;
						num = 2;
						continue;
					}
					goto IL_0083;
				case 2:
					hashSet2 = hashSet;
					type3 = type2;
					TraceRt.WS((0x5CB1380E ^ 1568546859));
					goto IL_0083;
				case 3:
					{
						((HashSet<Type>)(hashSet)).Add((Type)(type2));
						return;
					}
					IL_0083:
					type2 = type3;
					hashSet = hashSet2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((20551237));
			goto IL_0039;
		}

		public static bool IsViewType(Type type)
		{
			return ((HashSet<Type>)(viewTypes)).Contains((Type)(type));
		}

		public unsafe static Type GetTypeById(Type unionType, ushort id)
		{
			int num = 1;
			BiDirectionalDictionary<ushort, Type> value = default;
			Type result = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!UnionDictByType.TryGetValue(unionType, out value))
					{
						return null;
					}
					break;
				case 0:
					if (!((BiDirectionalDictionary<ushort, Type>)(value)).TryGetByKey(((id)), out *(Type*)((UIntPtr)(&result))))
					{
						return null;
					}
					return result;
				}
				num = 0;
			}
		}

		public unsafe static ushort GetIdByType(Type unionType, Type type)
		{
			BiDirectionalDictionary<ushort, Type> value = default;
			ushort result = default;
						goto __obf_state_2_default;
			__obf_state_2_2:
				unionType = unionType.BaseType;
				goto IL_008b;
			__obf_state_2_0:
				if (UnionDictByType.TryGetValue(unionType, out value))
				{
					goto IL_0080;
				}
				goto __obf_state_2_2;
			__obf_state_2_default:
				value = null;
				goto IL_008b;
			__obf_state_2_4:
				if (!((BiDirectionalDictionary<ushort, Type>)(value)).TryGetByValue((Type)(type), out *(ushort*)((UIntPtr)(&result))))
				{
					return (ushort)65535;
				}
				return result;
			__obf_state_2_1:
				if (!(unionType == null))
				{
					goto __obf_state_2_4;
				}
				return (ushort)65535;
			__obf_state_2_5:
				{
					if (unionType != null)
					{
						goto __obf_state_2_0;
					}
					goto IL_0080;
				}
			IL_0080:
				goto __obf_state_2_1;
			IL_008b:
				goto __obf_state_2_5;


		}

		public static bool IsReady()
		{
			return UnionDictByType.Count > 0;
		}
	}
}
