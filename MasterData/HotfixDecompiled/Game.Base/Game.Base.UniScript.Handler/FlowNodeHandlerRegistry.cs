namespace Game.Base.UniScript.Handler
{
	public static class FlowNodeHandlerRegistry
	{
		private static Dictionary<Type, Func<AHandler>> s_handlerFactories;

		private static bool s_initialized;

		private unsafe static void EnsureInitialized()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_006a;
			IL_006a:
			num = 10;
			goto IL_000c;
			IL_000c:
			Type type4 = default;
			Type[] types = default;
			int num2 = default;
			Dictionary<Type, Func<AHandler>> dictionary = default;
			int num3 = default;
			HashSet<Type> hashSet = default;
			Type type3 = default;
			HashSet<Type> hashSet3 = default;
			int num5 = default;
			Assembly[] assemblies = default;
			Type type = default;
			IFlowNodeHandlerRegistrar flowNodeHandlerRegistrar = default;
			while (true)
			{
				int num4;
				Dictionary<Type, Func<AHandler>> dictionary2;
				HashSet<Type> hashSet2;
				Type type2;
				switch (num)
				{
				case 1:
					type4 = types[num2];
					if (type4.IsDefined(typeof(FlowNodeHandlerRegistrarAttribute), (byte)(0) != 0))
					{
						num = 16;
						continue;
					}
					goto IL_02d2;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_028b;
				case 6:
					s_handlerFactories = dictionary;
					num = ((Singleton<EventSystem>.Instance != null) ? 18 : 17);
					continue;
				case 15:
					num4 = 1;
					if (TraceRt.On)
					{
						num3 = num4;
						num = 12;
						continue;
					}
					goto IL_02ec;
				case 9:
					s_initialized = (byte)num3 != 0;
					dictionary2 = new Dictionary<Type, Func<AHandler>>(512);
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 0;
						continue;
					}
					goto IL_0308;
				case 18:
					hashSet = ((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((Type)(typeof(FlowNodeHandlerRegistrarAttribute)));
					goto IL_019e;
				case 16:
					hashSet2 = hashSet;
					type2 = type4;
					if (TraceRt.On)
					{
						type3 = type2;
						hashSet3 = hashSet2;
						num = 5;
						continue;
					}
					goto IL_0326;
				case 11:
					((HashSet<Type>)(hashSet3)).Add((Type)(type3));
					goto IL_02d2;
				case 0:
					dictionary2 = dictionary;
					TraceRt.WO((dictionary2), (354635299));
					goto IL_0308;
				case 14:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f2;
				case 12:
					num4 = TraceRt.WI((num3), (314169157));
					goto IL_02ec;
				case 10:
					if (s_initialized)
					{
						return;
					}
					num = 15;
					continue;
				case 5:
					hashSet2 = hashSet3;
					type2 = type3;
					TraceRt.WS((473750817));
					goto IL_0326;
				case 2:
					if (num5 < assemblies.Length)
					{
						num = 7;
						continue;
					}
					goto IL_019e;
				case 7:
					types = assemblies[num5].GetTypes();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_028b;
				case 17:
					hashSet = new HashSet<Type>();
					assemblies = AppDomain.CurrentDomain.GetAssemblies();
					num5 = 0;
					goto IL_00f2;
				case 8:
					num = ((num2 >= types.Length) ? 14 : 1);
					continue;
				case 13:
					{
						HashSet<Type>.Enumerator enumerator = hashSet.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 6:
									{
										IFlowNodeHandlerRegistrar obj = Activator.CreateInstance(type) as IFlowNodeHandlerRegistrar;
										if (obj == null)
										{
											flowNodeHandlerRegistrar = obj;
											num = 0;
										}
										else
										{
											flowNodeHandlerRegistrar = obj;
											num = 1;
										}
										continue;
									}
									case 0:
										break;
									default:
										type = ((HashSet<Type>.Enumerator*)((nint)(&enumerator)))->Current;
										if (!type.IsAbstract)
										{
											num = 4;
											continue;
										}
										break;
									case 1:
										((IFlowNodeHandlerRegistrar)(flowNodeHandlerRegistrar)).Register();
										break;
									case 4:
										if (!type.IsInterface)
										{
											num = 5;
											continue;
										}
										break;
									case 5:
										if (typeof(IFlowNodeHandlerRegistrar).IsAssignableFrom(type))
										{
											num = 6;
											continue;
										}
										break;
									case 3:
										if (((HashSet<Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 2;
											continue;
										}
										return;
									}
									break;
								}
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
					}
					IL_028b:
					num = 8;
					continue;
					IL_02ec:
					num3 = num4;
					num = 9;
					continue;
					IL_00f2:
					num = 2;
					continue;
					IL_02d2:
					num = 3;
					continue;
					IL_0326:
					type3 = type2;
					hashSet3 = hashSet2;
					num = 11;
					continue;
					IL_019e:
					num = 13;
					continue;
					IL_0308:
					dictionary = dictionary2;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((401859072));
			goto IL_006a;
		}

		public static void Register(Type scriptType, Func<AHandler> factory)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0065;
			IL_0065:
			num = 3;
			goto IL_0008;
			IL_0008:
			Dictionary<Type, Func<AHandler>> dictionary = default;
			Type type = default;
			Func<AHandler> func = default;
			while (true)
			{
				Dictionary<Type, Func<AHandler>> dictionary2;
				Type type2;
				Func<AHandler> func2;
				switch (num)
				{
				case 2:
					dictionary2 = dictionary;
					type2 = type;
					func2 = func;
					TraceRt.WS((ExprUtility.Multiply((-184711463), (1863612054))));
					goto IL_0096;
				case 3:
					FlowNodeHandlerRegistry.EnsureInitialized();
					dictionary2 = s_handlerFactories;
					type2 = scriptType;
					func2 = factory;
					if (TraceRt.On)
					{
						func = func2;
						type = type2;
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_0096;
				case 1:
					{
						dictionary[type] = func;
						return;
					}
					IL_0096:
					func = func2;
					type = type2;
					dictionary = dictionary2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((91418801));
			goto IL_0065;
		}

		public static bool TryCreateHandler(Type scriptType, out AHandler handler)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 3;
			goto IL_0008;
			IL_0008:
			Func<AHandler> value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					handler = value();
					return handler != null;
				case 3:
					FlowNodeHandlerRegistry.EnsureInitialized();
					num = ((!s_handlerFactories.TryGetValue(scriptType, out value)) ? 1 : 2);
					continue;
				case 1:
					handler = null;
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((50753845));
			goto IL_0029;
		}

		public static bool Contains(Type scriptType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				FlowNodeHandlerRegistry.EnsureInitialized();
				return s_handlerFactories.ContainsKey(scriptType);
			}
			TraceRt.E0((ExprUtility.Add((159649521), (204302477))));
			goto IL_0038;
		}

		public static Dictionary<Type, Func<AHandler>> GetAllFactories()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				FlowNodeHandlerRegistry.EnsureInitialized();
				return s_handlerFactories;
			}
			TraceRt.E0((178080023));
			goto IL_002f;
		}
	}
}
