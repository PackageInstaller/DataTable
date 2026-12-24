namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	public abstract class ExtractorNode : SimplexNode
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Type, bool> <>9__1_0;

			internal bool <GetExtractorType>b__1_0(Type t)
			{
				return (t.IsGenericTypeDefinition ? 1 : 0) == 0;
			}
		}

		private static Dictionary<Type, Type> _extractors;

		public static Type GetExtractorType(Type type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0031;
			IL_0031:
			num = 4;
			goto IL_000c;
			IL_000c:
			Dictionary<Type, Type> dictionary3 = default;
			Type[] array = default;
			Func<Type, bool> func = default;
			Type type5 = default;
			Type type3 = default;
			Dictionary<Type, Type> dictionary2 = default;
			while (true)
			{
				Dictionary<Type, Type> dictionary4;
				Type[] array2;
				Func<Type, bool> func2;
				switch (num)
				{
				case 4:
					if (_extractors == null)
					{
						num = 1;
						continue;
					}
					goto IL_0235;
				case 1:
					dictionary4 = new Dictionary<Type, Type>();
					if (TraceRt.On)
					{
						dictionary3 = dictionary4;
						num = 5;
						continue;
					}
					goto IL_00ee;
				case 5:
					dictionary4 = dictionary3;
					TraceRt.WO((dictionary4), (259333415));
					goto IL_00ee;
				case 3:
					array2 = array;
					func2 = (<>c.<>9__1_0 = (Type t) => (t.IsGenericTypeDefinition ? 1 : 0) == 0);
					goto IL_010c;
				case 2:
					_extractors = dictionary3;
					array2 = ReflectionTools.GetImplementationsOf((Type)(typeof(ExtractorNode)));
					func2 = <>c.<>9__1_0;
					if (func2 == null)
					{
						func = func2;
						array = array2;
						num = 3;
						continue;
					}
					goto IL_010c;
				case 0:
					{
						using (IEnumerator<Type> enumerator = ((IEnumerable<Type>)(array)).Where((Func<Type, bool>)(func)).GetEnumerator())
						{
							while (true)
							{
								IL_0162:
								num = 2;
								while (true)
								{
									Dictionary<Type, Type> dictionary;
									Type type2;
									Type type4;
									switch (num)
									{
									case 0:
										goto IL_0155;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_013c;
										}
										num = 1;
										continue;
									default:
									{
										Type current = enumerator.Current;
										Type parameterType = ((Type)(current)).RTGetMethod((string)("Invoke")).GetParameters()[ExprUtility.Multiply((-1691519837), (0))].ParameterType;
										dictionary = _extractors;
										type2 = parameterType;
										type4 = current;
										if (TraceRt.On)
										{
											type5 = type4;
											type3 = type2;
											dictionary2 = dictionary;
											num = 3;
											continue;
										}
										break;
									}
									case 3:
										dictionary = dictionary2;
										type2 = type3;
										type4 = type5;
										TraceRt.WS((400011735));
										break;
									}
									type5 = type4;
									type3 = type2;
									dictionary2 = dictionary;
									num = 0;
									continue;
									IL_0155:
									dictionary2[type3] = type5;
									goto IL_0162;
									continue;
									end_IL_013c:
									break;
								}
								break;
							}
						}
						goto IL_0235;
					}
					IL_010c:
					func = func2;
					array = array2;
					num = 0;
					continue;
					IL_0235:
					switch (0)
					{
					default:
					{
						Type value = null;
						_extractors.TryGetValue(type, out value);
						return value;
					}
					}
					IL_00ee:
					dictionary3 = dictionary4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((207387049));
			goto IL_0031;
		}
	}
}
