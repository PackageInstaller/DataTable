namespace Game.Base.UniScript.FlowCanvas
{
	[SpoofAOT]
	public static class TypeConverter
	{
		public delegate ValueHandler<object> CustomConverter(Type sourceType, Type targetType, ValueHandler<object> func);

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public object obj;

			internal object <QuickConvert>b__0()
			{
				return obj;
			}
		}

		[CompilerGenerated]
		private static CustomConverter m_customConverter;

		public static event CustomConverter customConverter
		{
			[CompilerGenerated]
			add
			{
				CustomConverter customConverter = TypeConverter.m_customConverter;
				while (true)
				{
					switch (0)
					{
					}
					CustomConverter customConverter2 = customConverter;
					CustomConverter value2 = (CustomConverter)Delegate.Combine(customConverter2, value);
					customConverter = Interlocked.CompareExchange(ref TypeConverter.m_customConverter, value2, customConverter2);
					if ((object)customConverter == customConverter2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				CustomConverter customConverter = TypeConverter.m_customConverter;
				while (true)
				{
					switch (0)
					{
					}
					CustomConverter customConverter2 = customConverter;
					CustomConverter value2 = (CustomConverter)Delegate.Remove(customConverter2, value);
					customConverter = Interlocked.CompareExchange(ref TypeConverter.m_customConverter, value2, customConverter2);
					if ((object)customConverter == customConverter2)
					{
						return;
					}
				}
			}
		}

		public unsafe static ValueHandler<T> GetConverterFuncFromTo<T>(Type sourceType, Type targetType, ValueHandler<object> func)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((384704659));
			}
			if (TypeConverter.m_customConverter != null)
			{
				ValueHandler<object> converter = TypeConverter.m_customConverter(sourceType, targetType, func);
				if (converter != null)
				{
					return () =>
					{
						if (TraceRt.On)
						{
							TraceRt.E0((45612823));
						}
						return (T)converter();
					};
				}
			}
			if (sourceType.IsEnum || targetType.IsEnum)
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((503001546));
					}
					object obj2 = func();
					if (obj2 is float num)
					{
						return (T)(object)(int)num;
					}
					return (sourceType.IsEnum && targetType == typeof(float)) ? ((T)(object)(float)(int)obj2) : ((T)obj2);
				};
			}
			if (((Type)(targetType)).RTIsAssignableFrom((Type)(sourceType)))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((450421964));
					}
					return (T)func();
				};
			}
			if (((Type)(typeof(IConvertible))).RTIsAssignableFrom((Type)(targetType)) && ((Type)(typeof(IConvertible))).RTIsAssignableFrom((Type)(sourceType)))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((36292011));
					}
					return (T)Convert.ChangeType(func(), targetType);
				};
			}
			if (targetType == typeof(string))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((9251954));
					}
					try
					{
						return (T)(object)func().ToString();
					}
					catch
					{
						return default;
					}
				};
			}
			if (targetType == typeof(Type))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((ExprUtility.Xor((-1475322868), (-1307567873))));
					}
					try
					{
						return (T)(object)func().GetType();
					}
					catch
					{
						return default;
					}
				};
			}
			if (targetType == typeof(TSVector) && ((Type)(typeof(IConvertible))).RTIsAssignableFrom((Type)(sourceType)))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((473204297));
					}
					FP fP = (FP)Convert.ChangeType(func(), typeof(FP));
					return (T)(object)new TSVector(fP, fP, fP);
				};
			}
			if (((Type)(targetType)).RTIsSubclassOf((Type)(sourceType)))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((343342427));
					}
					return (T)func();
				};
			}
			if (sourceType == typeof(FP) && targetType == typeof(int))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((406238127));
					}
					try
					{
						FP fP = (FP)func();
						return (T)(object)((FP*)((nint)(&fP)))->AsInt();
					}
					catch
					{
						return default;
					}
				};
			}
			UnaryExpression exp = default;
			if (ReflectionTools.TryConvert((Type)(sourceType), (Type)(targetType), out *(UnaryExpression*)((UIntPtr)Unsafe.AsPointer(ref exp))))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((509079173));
					}
					try
					{
						return (T)func();
					}
					catch
					{
						return (T)((UnaryExpression)(exp)).Method.Invoke(null, ReflectionTools.SingleTempArgsArray((func())));
					}
				};
			}
			if (sourceType == typeof(TSQuaternion) && targetType == typeof(TSVector))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((ExprUtility.Add((172953237), (-141513235))));
					}
					try
					{
						TSQuaternion tSQuaternion = (TSQuaternion)func();
						return (T)(object)((TSQuaternion*)((nint)(&tSQuaternion)))->eulerAngles;
					}
					catch (Exception)
					{
						return default;
					}
				};
			}
			if (sourceType == typeof(TSVector) && targetType == typeof(TSQuaternion))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((71451624));
					}
					try
					{
						return (T)(object)TSQuaternion.Euler(((TSVector)func()));
					}
					catch (Exception)
					{
						return default;
					}
				};
			}
			if (((Type)(typeof(IEnumerable))).RTIsAssignableFrom((Type)(sourceType)) && ((Type)(typeof(IEnumerable))).RTIsAssignableFrom((Type)(targetType)))
			{
				try
				{
					Type type = (((Type)(sourceType)).RTIsArray() ? sourceType.GetElementType() : ((IEnumerable<Type>)(((Type)(sourceType)).RTGetGenericArguments())).Single());
					Type type2 = (((Type)(targetType)).RTIsArray() ? targetType.GetElementType() : ((IEnumerable<Type>)(((Type)(targetType)).RTGetGenericArguments())).Single());
					if (((Type)(type2)).RTIsAssignableFrom((Type)(type)))
					{
						Type typeFromHandle = typeof(List<>);
						Type[] array = new Type[1];
						array[0] = type2;
						Type listType = ((Type)(typeFromHandle)).RTMakeGenericType((array));
						return () =>
						{
							if (TraceRt.On)
							{
								TraceRt.E0((ExprUtility.Multiply((1643644593), (-2058628601))));
							}
							IList list = (IList)Activator.CreateInstance(listType);
							foreach (object item in (IEnumerable)func())
							{
								if (TraceRt.On)
								{
									TraceRt.WS((70216077));
								}
								list.Add(item);
							}
							return (T)list;
						};
					}
				}
				catch
				{
					return null;
				}
			}
			if (sourceType == typeof(FP) && targetType == typeof(float))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((176957935));
					}
					try
					{
						return (T)(object)(FP)func();
					}
					catch
					{
						return default;
					}
				};
			}
			if (sourceType == typeof(int) && targetType == typeof(FP))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((32579150));
					}
					try
					{
						return (T)(object)(int)func();
					}
					catch
					{
						return default;
					}
				};
			}
			if (sourceType == typeof(float) && targetType == typeof(FP))
			{
				return () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((379355368));
					}
					try
					{
						return (T)(object)(float)func();
					}
					catch
					{
						return default;
					}
				};
			}
			return null;
		}

		public static bool HasConvertion(Type sourceType, Type targetType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00b7;
			IL_00b7:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (sourceType == typeof(Flow))
					{
						num = 7;
						continue;
					}
					goto IL_004c;
				case 6:
					return (byte)(0) != 0;
				case 3:
					if (sourceType.Name == targetType.Name)
					{
						num = 0;
						continue;
					}
					goto IL_0030;
				case 4:
					return (byte)(1) != 0;
				case 7:
					if (sourceType != targetType)
					{
						num = 6;
						continue;
					}
					goto IL_004c;
				case 0:
					if (sourceType.Namespace == targetType.Namespace)
					{
						num = 4;
						continue;
					}
					goto IL_0030;
				case 2:
					{
						return Game.Base.UniScript.FlowCanvas.TypeConverter.GetConverterFuncFromTo<object>((Type)(sourceType), (Type)(targetType), (ValueHandler<object>)(null)) != null;
					}
					IL_004c:
					num = 2;
					continue;
					IL_0030:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((442400038));
			goto IL_00b7;
		}

		public static T QuickConvert<T>(object obj)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((1661238801), (-1346290547))));
			}
			return (T)Game.Base.UniScript.FlowCanvas.TypeConverter.QuickConvert((obj), (Type)(typeof(T)));
		}

		public static object QuickConvert(object obj, Type type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0086;
			IL_0086:
			num = 1;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass7_0 obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					obj2 = new <>c__DisplayClass7_0();
					obj2.obj = obj;
					if (obj2.obj != null)
					{
						num = 3;
						continue;
					}
					goto IL_0020;
				case 3:
					if (!(type == null))
					{
						num = 0;
						continue;
					}
					goto IL_0020;
				case 0:
					{
						return Game.Base.UniScript.FlowCanvas.TypeConverter.GetConverterFuncFromTo<object>((Type)(obj2.obj.GetType()), (Type)(type), (ValueHandler<object>)(new ValueHandler<object>(obj2.<QuickConvert>b__0)))();
					}
					IL_0020:
					return null;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-443621459), (-8159937))));
			goto IL_0086;
		}
	}
}
