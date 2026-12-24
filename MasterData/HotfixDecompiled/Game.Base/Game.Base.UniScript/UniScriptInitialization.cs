namespace Game.Base.UniScript
{
	public class UniScriptInitialization
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Type, bool> <>9__3_1;

			public static Func<(int, List<Type>), int> <>9__3_2;

			public static Func<(int, List<Type>), IEnumerable<Type>> <>9__3_3;

			internal bool <CollectBasic>b__3_1(Type t)
			{
				return t != null;
			}

			internal int <CollectBasic>b__3_2((int, List<Type>) a)
			{
				return a.Item1;
			}

			internal IEnumerable<Type> <CollectBasic>b__3_3((int, List<Type>) a)
			{
				return a.Item2;
			}
		}

		public static void InitializeFSM(int[] tagListInt, string[] tagListString)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((307891465));
			}
		}

		public static void Initialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				UniScriptInitialization.CollectBasic();
				MemoryPackUnityFormatterProviderInitializer.RegisterInitialFormatters();
				MemoryPackInitializer.RegisterInitialFormatters();
				UniScriptInitialization.RegisterVariableTypes();
				return;
			}
			TraceRt.E0((441622500));
			goto IL_003a;
		}

		public unsafe static List<Type> CollectBasic()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0060;
			IL_0060:
			num = 2;
			goto IL_0009;
			IL_0009:
			List<Type> list = default;
			List<Type> list2 = default;
			List<Type> list3 = default;
			List<Type> list4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return UniScriptInitializationData.Basic;
				case 2:
					num = ((UniScriptInitializationData.Basic != null) ? 1 : 3);
					continue;
				case 3:
					UniScriptInitializationData.Basic = (List<Type>)(UniScriptInitialization.CollectBasic(out *(List<Type>*)((UIntPtr)(&list)), out *(List<Type>*)((UIntPtr)(&list2)), out *(List<Type>*)((UIntPtr)(&list3)), out *(List<Type>*)((UIntPtr)(&list4))));
					return UniScriptInitializationData.Basic;
				}
				break;
			}
			TraceRt.E0((91098472));
			goto IL_0060;
		}

		public static List<Type> CollectBasic(out List<Type> basic, out List<Type> basicExtraForList, out List<Type> basicExtra, out List<Type> basicEnum)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 2;
			goto IL_0009;
			IL_0009:
			List<(int, List<Type>)> list8 = default;
			List<(int, List<Type>)> list9 = default;
			List<(int, List<Type>)> list10 = default;
			List<(int, List<Type>)> list11 = default;
			List<Type> list3 = default;
			Assembly[] array = default;
			int num2 = default;
			List<Type> list = default;
			Type[] array2 = default;
			List<Type> list6 = default;
			Type[] array4 = default;
			Func<Type, bool> func = default;
			IEnumerable<Type> enumerable = default;
			List<Type> list4 = default;
			FieldInfo[] fields = default;
			BiDirectionalDictionary<ushort, Type> biDirectionalDictionary2 = default;
			Type type2 = default;
			List<(ushort, Type)> list12 = default;
			Type type = default;
			Dictionary<Type, List<(ushort, Type)>> dictionary2 = default;
			BiDirectionalDictionary<ushort, Type> biDirectionalDictionary = default;
			UnionTypeAttribute customAttribute = default;
			FieldInfo fieldInfo = default;
			Type current = default;
			KeyValuePair<ushort, Type> current2 = default;
			(ushort, Type) tuple = default;
			List<(ushort, Type)> list14 = default;
			KeyValuePair<Type, List<(ushort, Type)>> current3 = default;
			BiDirectionalDictionary<ushort, Type> biDirectionalDictionary5 = default;
			BiDirectionalDictionary<ushort, Type> biDirectionalDictionary7 = default;
			Type type5 = default;
			Dictionary<Type, BiDirectionalDictionary<ushort, Type>> dictionary5 = default;
			UniTypeCollectAttribute customAttribute2 = default;
			FieldInfo fieldInfo2 = default;
			(int, List<Type>) tuple2 = default;
			List<(int, List<Type>)> list16 = default;
			List<Type> list17 = default;
			List<(int, List<Type>)> list23 = default;
			(int, List<Type>) tuple7 = default;
			List<(int, List<Type>)> list19 = default;
			(int, List<Type>) tuple4 = default;
			List<(int, List<Type>)> list18 = default;
			(int, List<Type>) tuple3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					list8 = new List<(int, List<Type>)>();
					list9 = new List<(int, List<Type>)>();
					list10 = new List<(int, List<Type>)>();
					list11 = new List<(int, List<Type>)>();
					Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
					list3 = new List<Type>(1024);
					array = assemblies;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_023b;
				}
				case 0:
					{
						Assembly assembly = array[num2];
						try
						{
							num = 1;
							while (true)
							{
								List<Type> list2;
								Type[] array3;
								switch (num)
								{
								case 0:
									list2 = list;
									array3 = array2;
									TraceRt.WS((248284580));
									goto IL_0114;
								default:
									list2 = list3;
									array3 = assembly.GetTypes();
									if (TraceRt.On)
									{
										array2 = array3;
										list = list2;
										num = 0;
										continue;
									}
									goto IL_0114;
								case 2:
									{
										list.AddRange(array2);
										break;
									}
									IL_0114:
									array2 = array3;
									list = list2;
									num = 2;
									continue;
								}
								break;
							}
						}
						catch (ReflectionTypeLoadException ex)
						{
							num = 3;
							while (true)
							{
								List<Type> list7;
								Type[] array5;
								Func<Type, bool> func2;
								List<Type> list5;
								IEnumerable<Type> enumerable2;
								switch (num)
								{
								case 1:
									list7 = list6;
									array5 = array4;
									func2 = (<>c.<>9__3_1 = (Type t) => t != null);
									goto IL_01e2;
								default:
								{
									ReflectionTypeLoadException ex2 = ex;
									list7 = list3;
									array5 = ex2.Types;
									func2 = <>c.<>9__3_1;
									if (func2 == null)
									{
										func = func2;
										array4 = array5;
										list6 = list7;
										num = 1;
										continue;
									}
									goto IL_01e2;
								}
								case 2:
									list5 = list6;
									enumerable2 = ((IEnumerable<Type>)(array4)).Where((Func<Type, bool>)(func));
									if (TraceRt.On)
									{
										enumerable = enumerable2;
										list4 = list5;
										num = 0;
										continue;
									}
									goto IL_0204;
								case 0:
									list5 = list4;
									enumerable2 = enumerable;
									TraceRt.WS((67310616));
									goto IL_0204;
								case 4:
									{
										list4.AddRange(enumerable);
										break;
									}
									IL_0204:
									enumerable = enumerable2;
									list4 = list5;
									num = 4;
									continue;
									IL_01e2:
									func = func2;
									array4 = array5;
									list6 = list7;
									num = 2;
									continue;
								}
								break;
							}
						}
						num = 0;
						goto IL_0226;
					}
					IL_0251:
					num2 += 1;
					goto IL_023b;
					IL_023b:
					num = 1;
					goto IL_0226;
					IL_0226:
					while (true)
					{
						switch (num)
						{
						case 1:
							if (num2 >= array.Length)
							{
								goto IL_026c;
							}
							goto end_IL_0226;
						case 2:
						{
							Dictionary<Type, List<(ushort, Type)>> dictionary = new Dictionary<Type, List<(ushort, Type)>>();
							List<Type>.Enumerator enumerator = list3.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										IL_058a:
										switch (num)
										{
										default:
											num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
											break;
										case 0:
											if (enumerator.MoveNext())
											{
												num = 0;
												goto IL_0291;
											}
											goto end_IL_059f;
										case 2:
											{
												if (num2 < fields.Length)
												{
													num = 6;
													goto IL_0291;
												}
												goto end_IL_058a;
											}
											IL_0291:
											while (true)
											{
												BiDirectionalDictionary<ushort, Type> biDirectionalDictionary3;
												Dictionary<Type, List<(ushort, Type)>> dictionary3;
												Type type3;
												List<(ushort, Type)> list13;
												object obj;
												switch (num)
												{
												case 3:
													biDirectionalDictionary3 = biDirectionalDictionary2;
													dictionary3 = dictionary;
													type3 = type2;
													list13 = new List<(ushort, Type)>();
													if (TraceRt.On)
													{
														list12 = list13;
														type = type3;
														dictionary2 = dictionary3;
														biDirectionalDictionary = biDirectionalDictionary3;
														num = 2;
														continue;
													}
													goto IL_03b3;
												case 2:
													biDirectionalDictionary3 = biDirectionalDictionary;
													dictionary3 = dictionary2;
													type3 = type;
													list13 = list12;
													TraceRt.WS((454330494));
													goto IL_03b3;
												case 6:
													goto IL_0329;
												case 4:
													type2 = ((UnionTypeAttribute)(customAttribute)).UnionType;
													obj = fieldInfo.GetValue(null) as BiDirectionalDictionary<ushort, Type>;
													if (!dictionary.ContainsKey(type2))
													{
														biDirectionalDictionary2 = (BiDirectionalDictionary<ushort, Type>)obj;
														num = 3;
														continue;
													}
													goto IL_03c7;
												case 5:
													obj = biDirectionalDictionary;
													dictionary2.Add(type, list12);
													goto IL_03c7;
												case 1:
													goto IL_03d5;
													IL_03b3:
													list12 = list13;
													type = type3;
													dictionary2 = dictionary3;
													biDirectionalDictionary = biDirectionalDictionary3;
													num = 5;
													continue;
													IL_03c7:
													biDirectionalDictionary2 = (BiDirectionalDictionary<ushort, Type>)obj;
													num = 1;
													continue;
												}
												break;
												IL_03d5:
												BiDirectionalDictionary<ushort, Type> biDirectionalDictionary4 = biDirectionalDictionary2;
												bool flag = current.IsDefined(typeof(ViewScriptAttribute), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
												using (IEnumerator<KeyValuePair<ushort, Type>> enumerator2 = biDirectionalDictionary4.GetEnumerator())
												{
													while (true)
													{
														IL_0506:
														num = 3;
														while (true)
														{
															List<(ushort, Type)> list15;
															(ushort, Type) valueTuple;
															switch (num)
															{
															default:
																current2 = enumerator2.Current;
																list15 = dictionary[type2];
																valueTuple = (current2.Key, current2.Value);
																if (TraceRt.On)
																{
																	tuple = valueTuple;
																	list14 = list15;
																	num = 0;
																	continue;
																}
																goto IL_0561;
															case 4:
																list14.Add(tuple);
																if (flag)
																{
																	num = 2;
																	continue;
																}
																break;
															case 0:
																list15 = list14;
																valueTuple = tuple;
																TraceRt.WS((469974135));
																goto IL_0561;
															case 3:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_0411;
																}
																num = 1;
																continue;
															case 6:
																TypeIdResolver.RegisterPresentationTask((Type)(current2.Value), ((current2.Key)));
																break;
															case 2:
																TypeIdResolver.AddViewType((Type)(current2.Value));
																if (type2 == typeof(SimpleTask))
																{
																	num = 5;
																	continue;
																}
																break;
															case 5:
																{
																	if (current2.Value.IsDefined(typeof(ViewScriptAttribute), (byte)(1) != 0))
																	{
																		num = 6;
																		continue;
																	}
																	break;
																}
																IL_0561:
																tuple = valueTuple;
																list14 = list15;
																num = 4;
																continue;
															}
															goto IL_0506;
															continue;
															end_IL_0411:
															break;
														}
														break;
													}
												}
												goto IL_05f0;
												IL_0329:
												fieldInfo = fields[num2];
												customAttribute = fieldInfo.GetCustomAttribute<UnionTypeAttribute>();
												if (customAttribute != null)
												{
													num = 4;
													continue;
												}
												goto IL_05f0;
												IL_05f0:
												num = 1;
												goto IL_058a;
											}
											current = enumerator.Current;
											fields = current.GetFields((BindingFlags)56);
											num2 = 0;
											break;
										}
										num = 2;
										continue;
										end_IL_058a:
										break;
									}
									continue;
									end_IL_059f:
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
							switch (0)
							{
							default:
							{
								MethodInfo method = typeof(MemoryPackFormatterProvider).GetMethod("Register", (BindingFlags)(24));
								Dictionary<Type, List<(ushort, Type)>>.Enumerator enumerator3 = dictionary.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0796:
										num = 1;
										while (true)
										{
											Dictionary<Type, BiDirectionalDictionary<ushort, Type>> dictionary4;
											Type type4;
											BiDirectionalDictionary<ushort, Type> biDirectionalDictionary6;
											switch (num)
											{
											default:
												dictionary4 = TypeIdResolver.UnionDictByType;
												type4 = current3.Key;
												biDirectionalDictionary6 = biDirectionalDictionary5;
												if (TraceRt.On)
												{
													biDirectionalDictionary7 = biDirectionalDictionary6;
													type5 = type4;
													dictionary5 = dictionary4;
													num = 0;
													continue;
												}
												goto IL_08d0;
											case 2:
												dictionary5.TryAdd(type5, biDirectionalDictionary7);
												if (method != null)
												{
													num = 4;
													continue;
												}
												break;
											case 0:
												dictionary4 = dictionary5;
												type4 = type5;
												biDirectionalDictionary6 = biDirectionalDictionary7;
												TraceRt.WS((500055642));
												goto IL_08d0;
											case 4:
											{
												Type key = current3.Key;
												Type typeFromHandle = typeof(DynamicUnionFormatter<>);
												Type[] array6 = new Type[1];
												array6[ExprUtility.Multiply((-1691519837), (0))] = key;
												Type type6 = typeFromHandle.MakeGenericType(array6);
												object[] array7 = new object[1];
												array7[ExprUtility.Multiply((-1691519837), (0))] = current3.Value.ToArray();
												object obj2 = Activator.CreateInstance(type6, array7);
												Type[] array8 = new Type[ExprUtility.Xor((-2097817526), (-2097817525))];
												array8[ExprUtility.Multiply((-1691519837), (0))] = key;
												MethodInfo methodInfo = method.MakeGenericMethod(array8);
												object[] array9 = new object[1];
												array9[0] = obj2;
												methodInfo.Invoke(null, array9);
												break;
											}
											case 1:
												{
													if (!enumerator3.MoveNext())
													{
														goto end_IL_0744;
													}
													switch (0)
													{
													}
													current3 = enumerator3.Current;
													biDirectionalDictionary5 = new BiDirectionalDictionary<ushort, Type>();
													List<(ushort, Type)>.Enumerator enumerator4 = current3.Value.GetEnumerator();
													try
													{
														while (true)
														{
															IL_06d4:
															num = 1;
															while (true)
															{
																switch (num)
																{
																case 1:
																	if (enumerator4.MoveNext())
																	{
																		num = 0;
																		continue;
																	}
																	goto end_IL_06b8;
																}
																(ushort, Type) current4 = enumerator4.Current;
																((BiDirectionalDictionary<ushort, Type>)(biDirectionalDictionary5)).Add(((current4.Item1)), (Type)(current4.Item2));
																goto IL_06d4;
																continue;
																end_IL_06b8:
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
															((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													num = 3;
													continue;
												}
												IL_08d0:
												biDirectionalDictionary7 = biDirectionalDictionary6;
												type5 = type4;
												dictionary5 = dictionary4;
												num = 2;
												continue;
											}
											goto IL_0796;
											continue;
											end_IL_0744:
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
										((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								switch (0)
								{
								default:
									enumerator = list3.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0c21:
											num = 4;
											while (true)
											{
												List<(int, List<Type>)> list21;
												(int, List<Type>) tuple6;
												object obj3;
												List<(int, List<Type>)> list22;
												(int, List<Type>) valueTuple2;
												List<(int, List<Type>)> list20;
												(int, List<Type>) tuple5;
												List<(int, List<Type>)> list24;
												(int, List<Type>) valueTuple3;
												switch (num)
												{
												default:
													fields = enumerator.Current.GetFields((BindingFlags)56);
													num2 = 0;
													goto IL_0b59;
												case 1:
													list21 = list10;
													tuple6 = (customAttribute2.order, fieldInfo2.GetValue(null) as List<Type>);
													if (TraceRt.On)
													{
														tuple2 = tuple6;
														list16 = list21;
														num = 11;
														continue;
													}
													goto IL_0c97;
												case 17:
													obj3 = fieldInfo2.GetValue(null) as List<Type>;
													if (TraceRt.On)
													{
														list17 = (List<Type>)obj3;
														num = 16;
														continue;
													}
													break;
												case 3:
													list23.Add(tuple7);
													goto IL_0bb5;
												case 4:
													if (!enumerator.MoveNext())
													{
														goto end_IL_0941;
													}
													num = 12;
													continue;
												case 15:
													list22 = list11;
													valueTuple2 = (customAttribute2.order, fieldInfo2.GetValue(null) as List<Type>);
													if (TraceRt.On)
													{
														tuple7 = valueTuple2;
														list23 = list22;
														num = 5;
														continue;
													}
													goto IL_0cb7;
												case 9:
													list20 = list19;
													tuple5 = tuple4;
													TraceRt.WS((32062042));
													goto IL_0c57;
												case 13:
													fieldInfo2 = fields[num2];
													customAttribute2 = fieldInfo2.GetCustomAttribute<UniTypeCollectAttribute>();
													if (customAttribute2 != null)
													{
														num = 18;
														continue;
													}
													goto IL_0bb5;
												case 8:
													num2 = ExprUtility.Add((num2), (1));
													goto IL_0b59;
												case 0:
													list24 = list18;
													valueTuple3 = tuple3;
													TraceRt.WS((73756459));
													goto IL_0c77;
												case 6:
													list24 = list9;
													valueTuple3 = (customAttribute2.order, fieldInfo2.GetValue(null) as List<Type>);
													if (TraceRt.On)
													{
														tuple3 = valueTuple3;
														list18 = list24;
														num = 0;
														continue;
													}
													goto IL_0c77;
												case 18:
													switch (customAttribute2.type)
													{
													case UniCollectType.Basic:
														num = 7;
														continue;
													case UniCollectType.Blackboard:
														num = 17;
														continue;
													case UniCollectType.BasicExtraForList:
														num = 6;
														continue;
													case UniCollectType.Enum:
														num = 15;
														continue;
													case UniCollectType.BasicExtra:
														num = 1;
														continue;
													}
													goto IL_0bb5;
												case 5:
													list22 = list23;
													valueTuple2 = tuple7;
													TraceRt.WS((14227812));
													goto IL_0cb7;
												case 10:
													UniScriptInitializationData.s_blackboardTypes = list17;
													goto IL_0bb5;
												case 11:
													list21 = list16;
													tuple6 = tuple2;
													TraceRt.WS((112975133));
													goto IL_0c97;
												case 7:
													list20 = list8;
													tuple5 = (customAttribute2.order, fieldInfo2.GetValue(null) as List<Type>);
													if (TraceRt.On)
													{
														tuple4 = tuple5;
														list19 = list20;
														num = 9;
														continue;
													}
													goto IL_0c57;
												case 14:
													list19.Add(tuple4);
													goto IL_0bb5;
												case 19:
													list18.Add(tuple3);
													goto IL_0bb5;
												case 2:
													goto IL_0be5;
												case 16:
													obj3 = list17;
													TraceRt.WO((obj3), (22723643));
													break;
												case 20:
													{
														list16.Add(tuple2);
														goto IL_0bb5;
													}
													IL_0c77:
													tuple3 = valueTuple3;
													list18 = list24;
													num = 19;
													continue;
													IL_0c57:
													tuple4 = tuple5;
													list19 = list20;
													num = 14;
													continue;
													IL_0b59:
													num = 2;
													continue;
													IL_0cb7:
													tuple7 = valueTuple2;
													list23 = list22;
													num = 3;
													continue;
													IL_0c97:
													tuple2 = tuple6;
													list16 = list21;
													num = 20;
													continue;
													IL_0bb5:
													num = 8;
													continue;
												}
												list17 = (List<Type>)obj3;
												num = 10;
												continue;
												IL_0be5:
												if (num2 < fields.Length)
												{
													num = 13;
													continue;
												}
												goto IL_0c21;
												continue;
												end_IL_0941:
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
									switch (0)
									{
									default:
										basic = ProcessCollection((List<(int, List<Type>)>)(list8));
										basicExtraForList = ProcessCollection((List<(int, List<Type>)>)(list9));
										basicExtra = ProcessCollection((List<(int, List<Type>)>)(list10));
										basicEnum = ProcessCollection((List<(int, List<Type>)>)(list11));
										UniScriptInitializationData.Basic = (List<Type>)(((IEnumerable<Type>)(((IEnumerable<Type>)(((IEnumerable<Type>)(((IEnumerable<Type>)(basic)).Concat((IEnumerable<Type>)(basicExtraForList)))).Concat((IEnumerable<Type>)(basicExtra)))).Concat((IEnumerable<Type>)(basicEnum)))).ToList());
										return UniScriptInitializationData.Basic;
									}
								}
							}
							}
						}
						}
						goto IL_0251;
						IL_026c:
						num = 2;
						continue;
						end_IL_0226:
						break;
					}
					goto IL_00a2;
				}
				break;
				IL_00a2:
				num = 0;
			}
			TraceRt.E0((437003914));
			goto IL_001e;
		}

		public static void AddArrayAndListTypes(List<Type> combined, IEnumerable<Type> types)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				using IEnumerator<Type> enumerator = types.GetEnumerator();
				List<Type> list = default;
				Type type = default;
				Type current = default;
				List<Type> list3 = default;
				Type type3 = default;
				while (true)
				{
					num = 3;
					while (true)
					{
						List<Type> list4;
						Type type4;
						List<Type> list2;
						Type type2;
						switch (num)
						{
						case 0:
							list4 = list;
							type4 = type;
							TraceRt.WS((14970256));
							goto IL_014d;
						case 3:
							if (enumerator.MoveNext())
							{
								num = 4;
								continue;
							}
							return;
						default:
							current = enumerator.Current;
							list4 = combined;
							type4 = current.MakeArrayType();
							if (TraceRt.On)
							{
								type = type4;
								list = list4;
								num = 0;
								continue;
							}
							goto IL_014d;
						case 2:
							list2 = list3;
							type2 = type3;
							TraceRt.WS((ExprUtility.Xor((-1812864034), (-1858008437))));
							break;
						case 1:
							goto end_IL_0061;
						case 5:
							{
								list.Add(type);
								list2 = combined;
								Type typeFromHandle = typeof(List<>);
								Type[] array = new Type[1];
								array[0] = current;
								type2 = typeFromHandle.MakeGenericType(array);
								if (TraceRt.On)
								{
									type3 = type2;
									list3 = list2;
									num = 2;
									continue;
								}
								break;
							}
							IL_014d:
							type = type4;
							list = list4;
							num = 5;
							continue;
						}
						type3 = type2;
						list3 = list2;
						num = 1;
						continue;
						end_IL_0061:
						break;
					}
					list3.Add(type3);
				}
			}
			}
			TraceRt.E0((ExprUtility.Add((1382794528), (-1078896953))));
			goto IL_0021;
		}

		private static void RegisterVariableTypes()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<Type>.Enumerator enumerator = UniScriptInitialization.CollectBasic().GetEnumerator();
				try
				{
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						VariableFactory.Register((Type)(enumerator.Current));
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
			}
			TraceRt.E0((438888906));
			goto IL_0040;
		}
	}
}
