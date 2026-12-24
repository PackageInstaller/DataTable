namespace VGame.Battle.Model.UniScript
{
	public class UniScriptRuntimeInit
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<object, object> <>9__1_0;

			internal object <OnUniScriptConvert>b__1_0(object o)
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
					return UniScriptRuntimeInit.WrapUnit((o));
				}
				TraceRt.E0((70843552));
				goto IL_0029;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public ValueHandler<object> func;

			internal object <OnFlowCanvasConvert>b__0()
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
					return UniScriptRuntimeInit.WrapUnit((func()));
				}
				TraceRt.E0((142411229));
				goto IL_003a;
			}
		}

		public static void RegisterTypeConverter()
		{
			Game.Base.UniScript.CanvasCore.TypeConverter.customConverter += (Game.Base.UniScript.CanvasCore.TypeConverter.CustomConverter)(new Game.Base.UniScript.CanvasCore.TypeConverter.CustomConverter(OnUniScriptConvert));
			Game.Base.UniScript.FlowCanvas.TypeConverter.customConverter += (Game.Base.UniScript.FlowCanvas.TypeConverter.CustomConverter)(new Game.Base.UniScript.FlowCanvas.TypeConverter.CustomConverter(OnFlowCanvasConvert));
		}

		private static Func<object, object> OnUniScriptConvert(System.Type fromType, System.Type toType)
		{
			int num = 0;
			Func<object, object> result = default;
			while (true)
			{
				Func<object, object> func;
				switch (num)
				{
				case 2:
					if (toType == typeof(IActor))
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					func = (<>c.<>9__1_0 = (object o) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 1;
							goto IL_0008;
						}
						goto IL_0029;
						IL_0029:
						num2 = 0;
						goto IL_0008;
						IL_0008:
						switch (num2)
						{
						case 0:
							return UniScriptRuntimeInit.WrapUnit((o));
						}
						TraceRt.E0((70843552));
						goto IL_0029;
					});
					goto IL_0097;
				case 4:
					return result;
				default:
					if (fromType == typeof(Unit))
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					{
						func = <>c.<>9__1_0;
						if (func == null)
						{
							result = func;
							num = 1;
							continue;
						}
						goto IL_0097;
					}
					IL_0097:
					result = func;
					num = 4;
					continue;
				}
				break;
			}
			return null;
		}

		private static ValueHandler<object> OnFlowCanvasConvert(System.Type sourceType, System.Type targetType, ValueHandler<object> func)
		{
			int num = 0;
			<>c__DisplayClass2_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass2_0();
					obj.func = func;
					if (sourceType == typeof(Unit))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					if (targetType == typeof(IActor))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					return obj.<OnFlowCanvasConvert>b__0;
				}
				break;
			}
			return null;
		}

		private static IActor WrapUnit(object unit)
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
			{
				SerializableUnit serializableUnit = new SerializableUnit();
				((SerializableUnit)(serializableUnit)).Unit = (Unit)((Unit)unit);
				return serializableUnit;
			}
			}
			TraceRt.E0((185025653));
			goto IL_002f;
		}
	}
}
