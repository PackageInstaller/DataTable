namespace Game.Base.UniScript.CanvasCore
{
	public static class TypeConverter
	{
		public delegate Func<object, object> CustomConverter(Type fromType, Type toType);

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<object, object> <>9__4_0;

			public static Func<object, object> <>9__4_1;

			public static Func<object, object> <>9__4_3;

			public static Func<object, object> <>9__4_4;

			public static Func<object, object> <>9__4_5;

			public static Func<object, object> <>9__4_6;

			public static Func<object, object> <>9__4_7;

			public static Func<object, object> <>9__4_8;

			public static Func<object, object> <>9__4_9;

			public static Func<object, object> <>9__4_10;

			internal object <Get>b__4_0(object value)
			{
				return value;
			}

			internal object <Get>b__4_1(object value)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0050;
				IL_0050:
				num = 2;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 2:
						if (value != null)
						{
							goto IL_0058;
						}
						return "NULL";
					case 0:
						return value.ToString();
					}
					break;
					IL_0058:
					num = 0;
				}
				TraceRt.E0((294688616));
				goto IL_0050;
			}

			internal unsafe object <Get>b__4_3(object value)
			{
				TSQuaternion tSQuaternion = (TSQuaternion)value;
				return ((TSQuaternion*)((nint)(&tSQuaternion)))->eulerAngles;
			}

			internal object <Get>b__4_4(object value)
			{
				return TSQuaternion.Euler(((TSVector)value));
			}

			internal unsafe object <Get>b__4_5(object value)
			{
				TSVector2 tSVector = (TSVector2)value;
				return ((TSVector2*)((nint)(&tSVector)))->ToTSVector();
			}

			internal unsafe object <Get>b__4_6(object value)
			{
				TSVector tSVector = (TSVector)value;
				return ((TSVector*)((nint)(&tSVector)))->ToTSVector2();
			}

			internal unsafe object <Get>b__4_7(object value)
			{
				FP fP = (FP)value;
				return ((FP*)((nint)(&fP)))->AsInt();
			}

			internal object <Get>b__4_8(object value)
			{
				return (float)((FP)value);
			}

			internal object <Get>b__4_9(object value)
			{
				return (FP)((int)value);
			}

			internal object <Get>b__4_10(object value)
			{
				return (FP)((float)value);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public Type toType;

			internal object <Get>b__2(object value)
			{
				try
				{
					return 0 switch
					{
						_ => Convert.ChangeType(value, toType), 
					};
				}
				catch
				{
					int num = 0;
					object result = default;
					while (true)
					{
						object obj2;
						switch (num)
						{
						case 1:
							obj2 = Activator.CreateInstance(toType);
							goto IL_007c;
						default:
							if (((Type)(toType)).RTIsAbstract())
							{
								obj2 = null;
								goto IL_007c;
							}
							num = 1;
							break;
						case 2:
							{
								return result;
							}
							IL_007c:
							result = obj2;
							num = 2;
							break;
						}
					}
				}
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

		public unsafe static Func<object, object> Get(Type fromType, Type toType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 43;
				goto IL_000b;
			}
			goto IL_0247;
			IL_0247:
			num = 3;
			goto IL_000b;
			IL_000b:
			Func<object, object> result7 = default;
			Func<object, object> result5 = default;
			<>c__DisplayClass4_0 obj = default;
			Func<object, object> result = default;
			Func<object, object> result6 = default;
			Func<object, object> result10 = default;
			Func<object, object> result8 = default;
			Func<object, object> result2 = default;
			Func<object, object> result3 = default;
			Func<object, object> result9 = default;
			Func<object, object> result4 = default;
			while (true)
			{
				Func<object, object> func7;
				Func<object, object> func;
				Func<object, object> func10;
				Func<object, object> func2;
				Func<object, object> func6;
				Func<object, object> func4;
				Func<object, object> func9;
				Func<object, object> func11;
				Func<object, object> func5;
				Func<object, object> func3;
				switch (num)
				{
				case 51:
					func7 = <>c.<>9__4_9;
					if (func7 == null)
					{
						result7 = func7;
						num = 26;
						continue;
					}
					goto IL_07bd;
				case 4:
					if (fromType == typeof(FP))
					{
						num = 10;
						continue;
					}
					goto IL_0662;
				case 29:
					if (fromType == typeof(TSVector2))
					{
						num = 48;
						continue;
					}
					goto IL_023c;
				case 12:
					func = <>c.<>9__4_4;
					if (func == null)
					{
						result5 = func;
						num = 9;
						continue;
					}
					goto IL_073b;
				case 0:
					return obj.<Get>b__2;
				case 8:
					func10 = <>c.<>9__4_6;
					if (func10 == null)
					{
						result = func10;
						num = 36;
						continue;
					}
					goto IL_076f;
				case 24:
					func2 = <>c.<>9__4_8;
					if (func2 == null)
					{
						result6 = func2;
						num = 25;
						continue;
					}
					goto IL_07a3;
				case 27:
				{
					Func<object, object> func8 = TypeConverter.m_customConverter(fromType, obj.toType);
					if (func8 != null)
					{
						return func8;
					}
					goto IL_00fe;
				}
				case 1:
					func6 = <>c.<>9__4_1;
					if (func6 == null)
					{
						result10 = func6;
						num = 15;
						continue;
					}
					goto IL_0707;
				case 39:
					if (((Type)(typeof(IConvertible))).RTIsAssignableFrom((Type)(obj.toType)))
					{
						num = 53;
						continue;
					}
					goto IL_031f;
				case 22:
					func4 = (<>c.<>9__4_5 = (object value) =>
					{
						TSVector2 tSVector = (TSVector2)value;
						return ((TSVector2*)((nint)(&tSVector)))->ToTSVector();
					});
					goto IL_0755;
				case 50:
					if (obj.toType == typeof(int))
					{
						num = 19;
						continue;
					}
					goto IL_0311;
				case 45:
					return result;
				case 32:
					func4 = <>c.<>9__4_5;
					if (func4 == null)
					{
						result8 = func4;
						num = 22;
						continue;
					}
					goto IL_0755;
				case 35:
					func9 = (<>c.<>9__4_10 = (object value) => (FP)((float)value));
					goto IL_07d7;
				case 34:
					return result5;
				case 48:
					if (obj.toType == typeof(TSVector))
					{
						num = 32;
						continue;
					}
					goto IL_023c;
				case 26:
					func7 = (<>c.<>9__4_9 = (object value) => (FP)((int)value));
					goto IL_07bd;
				case 15:
					func6 = (<>c.<>9__4_1 = (object value) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 1;
							goto IL_0008;
						}
						goto IL_0050;
						IL_0050:
						num2 = 2;
						goto IL_0008;
						IL_0008:
						while (true)
						{
							switch (num2)
							{
							case 2:
								if (value != null)
								{
									goto IL_0058;
								}
								return "NULL";
							case 0:
								return value.ToString();
							}
							break;
							IL_0058:
							num2 = 0;
						}
						TraceRt.E0((294688616));
						goto IL_0050;
					});
					goto IL_0707;
				case 16:
					num = ((!((Type)(obj.toType)).RTIsAssignableFrom((Type)(fromType))) ? 28 : 46);
					continue;
				case 19:
					func11 = <>c.<>9__4_7;
					if (func11 == null)
					{
						result2 = func11;
						num = 49;
						continue;
					}
					goto IL_0789;
				case 7:
					return result10;
				case 49:
					func11 = (<>c.<>9__4_7 = (object value) =>
					{
						FP fP = (FP)value;
						return ((FP*)((nint)(&fP)))->AsInt();
					});
					goto IL_0789;
				case 3:
					obj = new <>c__DisplayClass4_0();
					obj.toType = toType;
					if (TypeConverter.m_customConverter != null)
					{
						num = 27;
						continue;
					}
					goto IL_00fe;
				case 17:
					if (obj.toType == typeof(TSQuaternion))
					{
						num = 12;
						continue;
					}
					goto IL_04d6;
				case 42:
					func5 = (<>c.<>9__4_0 = (object value) => value);
					goto IL_06ee;
				case 5:
					if (fromType == typeof(float))
					{
						num = 20;
						continue;
					}
					goto IL_07e4;
				case 2:
					if (fromType == typeof(FP))
					{
						num = 50;
						continue;
					}
					goto IL_0311;
				case 36:
					func10 = (<>c.<>9__4_6 = (object value) =>
					{
						TSVector tSVector = (TSVector)value;
						return ((TSVector*)((nint)(&tSVector)))->ToTSVector2();
					});
					goto IL_076f;
				case 23:
					if (fromType == typeof(TSQuaternion))
					{
						num = 13;
						continue;
					}
					goto IL_01c5;
				case 30:
					func9 = <>c.<>9__4_10;
					if (func9 == null)
					{
						result3 = func9;
						num = 35;
						continue;
					}
					goto IL_07d7;
				case 9:
					func = (<>c.<>9__4_4 = (object value) => TSQuaternion.Euler(((TSVector)value)));
					goto IL_073b;
				case 52:
					if (fromType == typeof(int))
					{
						num = 14;
						continue;
					}
					goto IL_049d;
				case 21:
					if (fromType == typeof(TSVector))
					{
						num = 6;
						continue;
					}
					goto IL_05a6;
				case 6:
					if (obj.toType == typeof(TSVector2))
					{
						num = 8;
						continue;
					}
					goto IL_05a6;
				case 44:
					return result9;
				case 28:
					num = ((obj.toType == typeof(string)) ? 1 : 39);
					continue;
				case 37:
					func3 = <>c.<>9__4_3;
					if (func3 == null)
					{
						result9 = func3;
						num = 40;
						continue;
					}
					goto IL_0721;
				case 46:
					func5 = <>c.<>9__4_0;
					if (func5 == null)
					{
						result4 = func5;
						num = 42;
						continue;
					}
					goto IL_06ee;
				case 14:
					if (obj.toType == typeof(FP))
					{
						num = 51;
						continue;
					}
					goto IL_049d;
				case 11:
					return result8;
				case 13:
					if (obj.toType == typeof(TSVector))
					{
						num = 37;
						continue;
					}
					goto IL_01c5;
				case 31:
					return result7;
				case 40:
					func3 = (<>c.<>9__4_3 = (object value) =>
					{
						TSQuaternion tSQuaternion = (TSQuaternion)value;
						return ((TSQuaternion*)((nint)(&tSQuaternion)))->eulerAngles;
					});
					goto IL_0721;
				case 25:
					func2 = (<>c.<>9__4_8 = (object value) => (float)((FP)value));
					goto IL_07a3;
				case 10:
					if (obj.toType == typeof(float))
					{
						num = 24;
						continue;
					}
					goto IL_0662;
				case 47:
					return result6;
				case 20:
					if (obj.toType == typeof(FP))
					{
						num = 30;
						continue;
					}
					goto IL_07e4;
				case 53:
					if (((Type)(typeof(IConvertible))).RTIsAssignableFrom((Type)(fromType)))
					{
						num = 0;
						continue;
					}
					goto IL_031f;
				case 33:
					return result4;
				case 18:
					return result3;
				case 38:
					return result2;
				case 41:
					{
						if (fromType == typeof(TSVector))
						{
							num = 17;
							continue;
						}
						goto IL_04d6;
					}
					IL_073b:
					result5 = func;
					num = 34;
					continue;
					IL_0311:
					num = 4;
					continue;
					IL_0755:
					result8 = func4;
					num = 11;
					continue;
					IL_0721:
					result9 = func3;
					num = 44;
					continue;
					IL_031f:
					num = 23;
					continue;
					IL_0707:
					result10 = func6;
					num = 7;
					continue;
					IL_05a6:
					num = 2;
					continue;
					IL_049d:
					num = 5;
					continue;
					IL_023c:
					num = 21;
					continue;
					IL_00fe:
					num = 16;
					continue;
					IL_01c5:
					num = 41;
					continue;
					IL_07e4:
					return null;
					IL_06ee:
					result4 = func5;
					num = 33;
					continue;
					IL_07a3:
					result6 = func2;
					num = 47;
					continue;
					IL_04d6:
					num = 29;
					continue;
					IL_07bd:
					result7 = func7;
					num = 31;
					continue;
					IL_0789:
					result2 = func11;
					num = 38;
					continue;
					IL_076f:
					result = func10;
					num = 45;
					continue;
					IL_07d7:
					result3 = func9;
					num = 18;
					continue;
					IL_0662:
					num = 52;
					continue;
				}
				break;
			}
			TraceRt.E0((344995342));
			goto IL_0247;
		}

		public static bool CanConvert(Type fromType, Type toType)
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
				return Game.Base.UniScript.CanvasCore.TypeConverter.Get((Type)(fromType), (Type)(toType)) != null;
			}
			TraceRt.E0((390056217));
			goto IL_002f;
		}
	}
}
