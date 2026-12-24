namespace Game.Base.UniScript.Handler
{
	public static class HandlerHelper
	{
		public static Dictionary<Type, AHandler> handlers = new Dictionary<Type, AHandler>();

		private static bool s_fallbackLoaded = (byte)(0) != 0;

		public static AHandler GetHandler(this IHasHandler self)
		{
			return ((EntityDispatcherComponent)(EntityDispatcherComponent.Instance)).GetHandler((Type)(self.GetType()));
		}

		public unsafe static bool TryGetHandler(this IHasHandler self, out AHandler handler)
		{
			return ((EntityDispatcherComponent)(EntityDispatcherComponent.Instance)).TryGetHandler((Type)(self.GetType()), out *(AHandler*)((UIntPtr)Unsafe.AsPointer(ref handler)));
		}

		public unsafe static bool TryGetHandler<T>(Type baseType, out T handler) where T : AHandler
		{
			if (TraceRt.On)
			{
				TraceRt.E0((511986589));
			}
			handler = null;
			if (EntityDispatcherComponent.Instance != null)
			{
				return EntityDispatcherComponent.Instance.TryGetHandler(baseType, out handler);
			}
			if (handlers.TryGetValue(baseType, out var value))
			{
				handler = value as T;
				return handler != null;
			}
			AHandler aHandler = default;
			if (FlowNodeHandlerRegistry.TryCreateHandler((Type)(baseType), out *(AHandler*)((UIntPtr)(&aHandler))))
			{
				Dictionary<Type, AHandler> dictionary = handlers;
				AHandler value2 = aHandler;
				if (TraceRt.On)
				{
					TraceRt.WS((ExprUtility.Multiply((-1539060215), (-1178523689))));
				}
				dictionary[baseType] = value2;
				handler = aHandler as T;
				return handler != null;
			}
			if (!s_fallbackLoaded)
			{
				int num = ExprUtility.Xor((-2097817526), (-2097817525));
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (351489964));
				}
				s_fallbackLoaded = (byte)num != 0;
				HandlerHelper.LoadFallbackHandlers();
			}
			if (handlers.TryGetValue(baseType, out var value3))
			{
				handler = value3 as T;
				return handler != null;
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public unsafe static T GetHandler<T>(Type baseType) where T : AHandler
		{
			if (TraceRt.On)
			{
				TraceRt.E0((512269995));
			}
			if (EntityDispatcherComponent.Instance != null)
			{
				return EntityDispatcherComponent.Instance.GetHandler<T>(baseType);
			}
			if (handlers.TryGetValue(baseType, out var value))
			{
				return value as T;
			}
			AHandler aHandler = default;
			if (FlowNodeHandlerRegistry.TryCreateHandler((Type)(baseType), out *(AHandler*)((UIntPtr)(&aHandler))))
			{
				Dictionary<Type, AHandler> dictionary = handlers;
				AHandler value2 = aHandler;
				if (TraceRt.On)
				{
					TraceRt.WS((271082055));
				}
				dictionary[baseType] = value2;
				return aHandler as T;
			}
			if (!s_fallbackLoaded)
			{
				int num = 1;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (37903104));
				}
				s_fallbackLoaded = (byte)num != 0;
				HandlerHelper.LoadFallbackHandlers();
			}
			handlers.TryGetValue(baseType, out var value3);
			return value3 as T;
		}

		private static void LoadFallbackHandlers()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003d;
			IL_003d:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				Assembly assembly = typeof(EntityDispatcherComponent).Assembly;
				string text = typeof(EntityDispatcherComponent).Namespace;
				using IEnumerator<Type> enumerator = ((IEnumerable<Type>)((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((Type)(typeof(HandlerAttribute)))).GetEnumerator();
				string text2 = default;
				Type type3 = default;
				Type current = default;
				Dictionary<Type, AHandler> dictionary = default;
				Type type = default;
				AHandler aHandler2 = default;
				string name = default;
				Type[] genericArguments = default;
				Type baseType = default;
				AHandler aHandler = default;
				Type[] genericArguments2 = default;
				while (true)
				{
					num = 4;
					while (true)
					{
						Dictionary<Type, AHandler> dictionary2;
						Type type2;
						AHandler aHandler3;
						switch (num)
						{
						case 14:
							Log.Error((string)(ZString.Format((string)("{0} not found"), (string)(text2))));
							break;
						case 11:
							type3 = null;
							num = ((!current.IsGenericType) ? 7 : 16);
							continue;
						case 6:
							if (!handlers.ContainsKey(type3))
							{
								num = 21;
								continue;
							}
							break;
						case 10:
							dictionary2 = dictionary;
							type2 = type;
							aHandler3 = aHandler2;
							TraceRt.WS((179842920));
							goto IL_0480;
						case 3:
							Log.Error((string)(ZString.Format((string)("AHandler not found: {0}"), (string)(name))));
							break;
						case 17:
							type3 = genericArguments[0];
							goto IL_00fb;
						case 8:
							if (type3 == null)
							{
								num = 15;
								continue;
							}
							goto IL_00fb;
						default:
							current = enumerator.Current;
							if (!current.IsAbstract)
							{
								num = 0;
								continue;
							}
							break;
						case 16:
							genericArguments = current.GetGenericArguments();
							if (genericArguments.Length <= (1))
							{
								num = 17;
								continue;
							}
							break;
						case 4:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						case 18:
							if (baseType.IsGenericType)
							{
								num = 9;
								continue;
							}
							goto IL_01ad;
						case 15:
							num = ((!name.EndsWith("Handler", (StringComparison)(4))) ? 19 : 20);
							continue;
						case 13:
							dictionary.Add(type, aHandler2);
							break;
						case 0:
							name = current.Name;
							if (!current.ContainsGenericParameters)
							{
								num = 11;
								continue;
							}
							break;
						case 19:
							Log.Error((string)(ZString.Format((string)("{0} not ends with Handler"), (string)(name))));
							break;
						case 12:
							dictionary2 = handlers;
							type2 = type3;
							aHandler3 = aHandler;
							if (TraceRt.On)
							{
								aHandler2 = aHandler3;
								type = type2;
								dictionary = dictionary2;
								num = 10;
								continue;
							}
							goto IL_0480;
						case 9:
							genericArguments2 = baseType.GetGenericArguments();
							if (genericArguments2.Length != 0)
							{
								num = 5;
								continue;
							}
							goto IL_01ad;
						case 5:
							type3 = genericArguments2[ExprUtility.Multiply((-1691519837), (0))];
							goto IL_01ad;
						case 2:
							text2 = ZString.Concat((string)("VGame."), (string)(name.Substring(0, ExprUtility.Subtract((name.Length), (7)))));
							type3 = assembly.GetType(text2);
							if (type3 == null)
							{
								num = 14;
								continue;
							}
							goto IL_00fb;
						case 7:
							baseType = current.BaseType;
							if (baseType != null)
							{
								num = 18;
								continue;
							}
							goto IL_01ad;
						case 20:
							text2 = ZString.Concat((string)(text), (string)("."), (string)(name.Substring(0, ExprUtility.Subtract((name.Length), (7)))));
							type3 = assembly.GetType(text2);
							if (type3 == null)
							{
								num = 2;
								continue;
							}
							goto IL_00fb;
						case 21:
							{
								aHandler = Activator.CreateInstance(current) as AHandler;
								num = ((aHandler == null) ? 3 : 12);
								continue;
							}
							IL_0480:
							aHandler2 = aHandler3;
							type = type2;
							dictionary = dictionary2;
							num = 13;
							continue;
							IL_00fb:
							num = 6;
							continue;
							IL_01ad:
							num = 8;
							continue;
						}
						break;
					}
				}
			}
			}
			TraceRt.E0((229705542));
			goto IL_003d;
		}
	}
}
