namespace Game.Base.UniScript
{
	public class EventMap
	{
		private static Dictionary<string, Type> s_eventDict;

		private static List<Type> s_eventTypeList;

		private static Dictionary<Type, string> s_eventNameDict;

		public unsafe static List<Type> GetEventTypes()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0085;
			IL_0085:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					EventMap.Build((IEnumerable<Type>)(((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes().Values), out *(Dictionary<string, Type>*)((UIntPtr)Unsafe.AsPointer(ref s_eventDict)), out *(List<Type>*)((UIntPtr)Unsafe.AsPointer(ref s_eventTypeList)));
					goto IL_0090;
				case 2:
					{
						if (s_eventDict == null)
						{
							goto IL_001c;
						}
						goto IL_0090;
					}
					IL_0090:
					return s_eventTypeList;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((859871129 ^ 0x235A6E7F));
			goto IL_0085;
		}

		public static Type GetEventType(string eventName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0072;
			IL_0072:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					EventMap.GetEventTypes();
					if (!s_eventDict.TryGetValue(eventName, out var value))
					{
						return null;
					}
					return value;
				}
				case 1:
					if (eventName != null)
					{
						goto IL_0044;
					}
					return null;
				}
				break;
				IL_0044:
				num = 0;
			}
			TraceRt.E0((251078147));
			goto IL_0072;
		}

		public static string GetEventName(Type type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00ad;
			IL_00ad:
			num = 8;
			goto IL_000b;
			IL_000b:
			Dictionary<Type, string> dictionary = default;
			Type type2 = default;
			object obj = default;
			Dictionary<Type, string> dictionary4 = default;
			while (true)
			{
				Dictionary<Type, string> dictionary2;
				Type type3;
				object obj2;
				Dictionary<Type, string> dictionary3;
				switch (num)
				{
				case 7:
					dictionary2 = dictionary;
					type3 = type2;
					obj2 = obj;
					TraceRt.WS((73631866));
					goto IL_0145;
				case 4:
					dictionary3 = dictionary4;
					TraceRt.WO((dictionary3), (480648893));
					goto IL_012a;
				case 2:
					num = ((!s_eventNameDict.ContainsKey(type)) ? 1 : 9);
					continue;
				case 3:
					dictionary3 = new Dictionary<Type, string>();
					if (TraceRt.On)
					{
						dictionary4 = dictionary3;
						num = 4;
						continue;
					}
					goto IL_012a;
				case 6:
					s_eventNameDict = dictionary4;
					goto IL_00f3;
				case 9:
					return s_eventNameDict[type];
				case 8:
					if (s_eventNameDict == null)
					{
						num = 3;
						continue;
					}
					goto IL_00f3;
				case 1:
					dictionary2 = s_eventNameDict;
					type3 = type;
					obj2 = type.Name;
					if (TraceRt.On)
					{
						obj = obj2;
						type2 = type3;
						dictionary = dictionary2;
						num = 7;
						continue;
					}
					goto IL_0145;
				case 5:
					{
						dictionary.Add(type2, (string)obj);
						return s_eventNameDict[type];
					}
					IL_0145:
					obj = obj2;
					type2 = type3;
					dictionary = dictionary2;
					num = 5;
					continue;
					IL_00f3:
					num = 2;
					continue;
					IL_012a:
					dictionary4 = dictionary3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((258711616));
			goto IL_00ad;
		}

		private static void Build(IEnumerable<Type> types, out Dictionary<string, Type> dict, out List<Type> list)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				dict = new Dictionary<string, Type>();
				using (IEnumerator<Type> enumerator = types.GetEnumerator())
				{
					Type current = default;
					Type type = default;
					object obj = default;
					Dictionary<string, Type> dictionary = default;
					while (true)
					{
						IL_00f8:
						num = 4;
						while (true)
						{
							object obj2;
							object obj3;
							Type type2;
							switch (num)
							{
							case 6:
								if (typeof(IScriptEventArg).IsAssignableFrom(current))
								{
									num = 7;
									continue;
								}
								break;
							case 7:
								obj2 = dict;
								obj3 = current.Name;
								type2 = current;
								if (TraceRt.On)
								{
									type = type2;
									obj = obj3;
									dictionary = (Dictionary<string, Type>)obj2;
									num = 2;
									continue;
								}
								goto IL_015f;
							case 0:
								dictionary.Add((string)obj, type);
								break;
							default:
								current = enumerator.Current;
								if (!(current == null))
								{
									num = 5;
									continue;
								}
								break;
							case 5:
								if (!current.IsInterface)
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								obj2 = dictionary;
								obj3 = obj;
								type2 = type;
								TraceRt.WS((ExprUtility.Multiply((1666135961), (-1468325674))));
								goto IL_015f;
							case 3:
								if (!current.IsAbstract)
								{
									num = 6;
									continue;
								}
								break;
							case 4:
								{
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_005c;
								}
								IL_015f:
								type = type2;
								obj = obj3;
								dictionary = (Dictionary<string, Type>)obj2;
								num = 0;
								continue;
							}
							goto IL_00f8;
							continue;
							end_IL_005c:
							break;
						}
						break;
					}
				}
				switch (0)
				{
				}
				list = ((IEnumerable<Type>)(dict.Values)).ToList();
				return;
			}
			}
			TraceRt.E0((184322784));
			goto IL_0029;
		}
	}
}
