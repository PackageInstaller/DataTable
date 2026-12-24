namespace Game.Base.UniScript.Handler
{
	[ComponentOf(typeof(Scene))]
	public class EntityDispatcherComponent : Entity, IAwake, IDestroy, ILoad
	{
		[StaticField]
		public static EntityDispatcherComponent Instance;

		public Dictionary<Type, AHandler> Handlers = new Dictionary<Type, AHandler>();

		public static bool EnableFallbackReflection = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public T GetHandler<T>(Type entityType) where T : AHandler
		{
			Handlers.TryGetValue(entityType, out var value);
			if (!(value is T result))
			{
				throw new Exception(ZString.Format((string)("{0} handler not found!"), (Type)(entityType)));
			}
			return result;
		}

		public AHandler GetHandler(Type entityType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Handlers.TryGetValue(entityType, out var value);
					if (value == null)
					{
						break;
					}
					return value;
				}
				case 0:
					throw new Exception(ZString.Format((string)("{0} handler not found!"), (Type)(entityType)));
				}
				num = 0;
			}
		}

		public bool TryGetHandler(Type entityType, out AHandler handler)
		{
			return Handlers.TryGetValue(entityType, out handler);
		}

		public bool TryGetHandler<T>(Type entityType, out T handler) where T : AHandler
		{
			bool result = Handlers.TryGetValue(entityType, out var value);
			handler = value as T;
			return result;
		}

		public static void LoadHandlers(IEnumerable<Type> types, Dictionary<Type, AHandler> handlers)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001a;
			IL_001a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				Dictionary<Type, Func<AHandler>>.Enumerator enumerator = FlowNodeHandlerRegistry.GetAllFactories().GetEnumerator();
				try
				{
					KeyValuePair<Type, Func<AHandler>> current = default;
					AHandler aHandler3 = default;
					AHandler aHandler = default;
					Type type = default;
					Dictionary<Type, AHandler> dictionary = default;
					while (true)
					{
						IL_00f8:
						num = 1;
						while (true)
						{
							Dictionary<Type, AHandler> dictionary2;
							Type type2;
							AHandler aHandler2;
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0060;
								}
								num = 2;
								continue;
							default:
								current = enumerator.Current;
								aHandler3 = current.Value();
								if (aHandler3 != null)
								{
									num = 3;
									continue;
								}
								break;
							case 3:
								dictionary2 = handlers;
								type2 = current.Key;
								aHandler2 = aHandler3;
								if (TraceRt.On)
								{
									aHandler = aHandler2;
									type = type2;
									dictionary = dictionary2;
									num = 0;
									continue;
								}
								goto IL_0116;
							case 0:
								dictionary2 = dictionary;
								type2 = type;
								aHandler2 = aHandler;
								TraceRt.WS((205392231));
								goto IL_0116;
							case 4:
								{
									dictionary[type] = aHandler;
									break;
								}
								IL_0116:
								aHandler = aHandler2;
								type = type2;
								dictionary = dictionary2;
								num = 4;
								continue;
							}
							goto IL_00f8;
							continue;
							end_IL_0060:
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
				if (EnableFallbackReflection)
				{
					switch (0)
					{
					}
					using IEnumerator<Type> enumerator2 = types.GetEnumerator();
					Type type3 = default;
					Type baseType = default;
					Type current2 = default;
					Dictionary<Type, AHandler> dictionary4 = default;
					Type type5 = default;
					AHandler aHandler6 = default;
					AHandler aHandler4 = default;
					while (true)
					{
						IL_02bf:
						num = 3;
						while (true)
						{
							Dictionary<Type, AHandler> dictionary3;
							Type type4;
							AHandler aHandler5;
							switch (num)
							{
							case 3:
								if (!enumerator2.MoveNext())
								{
									goto end_IL_0190;
								}
								num = 4;
								continue;
							case 7:
								type3 = baseType.GetGenericArguments()[ExprUtility.Multiply((-1691519837), (0))];
								if (!handlers.ContainsKey(type3))
								{
									num = 10;
									continue;
								}
								break;
							case 10:
								if (current2.Assembly.GetName().Name.IndexOf("Editor", (StringComparison)5) < 0)
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								dictionary3 = dictionary4;
								type4 = type5;
								aHandler5 = aHandler6;
								TraceRt.WS((165556727));
								goto IL_0375;
							case 6:
								if (!current2.ContainsGenericParameters)
								{
									num = 9;
									continue;
								}
								break;
							case 8:
								Log.Error((string)(ZString.Format((string)("AHandler not found: {0}"), (string)(current2.Name))));
								break;
							default:
								current2 = enumerator2.Current;
								if (!current2.IsAbstract)
								{
									num = 6;
									continue;
								}
								break;
							case 0:
								dictionary4.Add(type5, aHandler6);
								break;
							case 9:
								baseType = current2.BaseType;
								if (!(baseType == null))
								{
									num = 7;
									continue;
								}
								break;
							case 5:
								dictionary3 = handlers;
								type4 = type3;
								aHandler5 = aHandler4;
								if (TraceRt.On)
								{
									aHandler6 = aHandler5;
									type5 = type4;
									dictionary4 = dictionary3;
									num = 1;
									continue;
								}
								goto IL_0375;
							case 2:
								{
									Log.Warning((string)(ZString.Format((string)("Handler 没有被生成器收集到 Gen.cs : {0}"), (string)(current2.Name))));
									aHandler4 = Activator.CreateInstance(current2) as AHandler;
									num = ((aHandler4 == null) ? 8 : 5);
									continue;
								}
								IL_0375:
								aHandler6 = aHandler5;
								type5 = type4;
								dictionary4 = dictionary3;
								num = 0;
								continue;
							}
							goto IL_02bf;
							continue;
							end_IL_0190:
							break;
						}
						break;
					}
				}
				switch (0)
				{
				}
				Log.Info((string)(ZString.Format((string)("LoadHandlers : Get Handler Cnt: {0}"), (handlers.Count))));
				return;
			}
			}
			TraceRt.E0((375246328));
			goto IL_001a;
		}
	}
}
