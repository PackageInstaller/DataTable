namespace VGame.UniScript.Impl
{
	[Name("TimeScale", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_TimeScale : SimpleTask, IMemoryPackable<AT_TimeScale>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_TimeScaleFormatter : MemoryPackFormatter<AT_TimeScale>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_TimeScale value)
			{
				AT_TimeScale.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_TimeScale value)
			{
				AT_TimeScale.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("st")]
		[MemoryPackOrder(2)]
		public List<FP> serializeTimeScale;

		[fsSerializeAs("no")]
		[MemoryPackOrder(3)]
		public bool disableOverride;

		[fsSerializeAs("p")]
		[MemoryPackOrder(4)]
		public int priority;

		static AT_TimeScale()
		{
			AT_TimeScale.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2312_default;
			__obf_state_2312_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_TimeScale>)(new AT_TimeScaleFormatter()));
				goto IL_009a;
			__obf_state_2312_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<FP>>())
				{
					goto __obf_state_2312_2;
				}
				return;
			__obf_state_2312_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_TimeScale[]>())
				{
					goto __obf_state_2312_5;
				}
				goto IL_005b;
			__obf_state_2312_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_TimeScale>())
				{
					goto __obf_state_2312_0;
				}
				goto IL_009a;
			__obf_state_2312_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_TimeScale[]>)(new ArrayFormatter<AT_TimeScale>()));
				goto IL_005b;
			__obf_state_2312_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<FP>>)(new ListFormatter<FP>()));
					return;
				}
			IL_009a:
				goto __obf_state_2312_3;
			IL_005b:
				goto __obf_state_2312_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_TimeScale? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteValue(in value.serializeTimeScale);
			writer.WriteUnmanaged(in value.disableOverride, in value.priority);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_TimeScale? value)
		{
			int num = 11;
			byte b = default;
			bool isUserDisabled = default;
			List<FP> list = default;
			bool flag = default;
			int num3 = default;
			byte b2 = default;
			int num2 = default;
			AT_TimeScale aT_TimeScale = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 21:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_04f2;
				case 39:
					isUserDisabled = (byte)(0) != 0;
					list = null;
					flag = (byte)(0) != 0;
					num3 = 0;
					goto IL_03dc;
				case 33:
					value = null;
					goto IL_0496;
				case 24:
					num4 = 4;
					goto IL_067e;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_04ce;
				case 9:
					value._isUserDisabled = isUserDisabled;
					value.serializeTimeScale = list;
					value.disableOverride = flag;
					value.priority = num3;
					goto IL_0496;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_0672;
				case 36:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_04da;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<FP>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out flag, out num3);
					goto IL_0201;
				case 8:
					return;
				case 27:
					num4 = 4;
					goto IL_067e;
				case 0:
					isUserDisabled = value._isUserDisabled;
					list = value.serializeTimeScale;
					flag = value.disableOverride;
					num3 = value.priority;
					goto IL_03dc;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_0672;
				case 2:
					value.priority = num3;
					goto IL_0496;
				case 5:
					isUserDisabled = value._isUserDisabled;
					list = value.serializeTimeScale;
					flag = value.disableOverride;
					num3 = value.priority;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0545;
				case 3:
					b2 = (byte)num2;
					num = ((b != b2) ? 40 : 4);
					break;
				case 38:
					value.disableOverride = flag;
					goto IL_04f2;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0672;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 4;
					goto IL_0672;
				case 31:
					num = ((value != null) ? 0 : 39);
					break;
				case 34:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0496;
				case 35:
					value._isUserDisabled = isUserDisabled;
					goto IL_0565;
				case 28:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0496;
				case 12:
					value.disableOverride = flag;
					goto IL_0124;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 25;
						break;
					}
					goto IL_04ce;
				case 18:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0124;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_TimeScale)), ((b2)), ((b)));
					goto IL_0496;
				case 40:
					num = ((b <= b2) ? 31 : 37);
					break;
				case 23:
					if (value == null)
					{
						goto IL_0201;
					}
					goto IL_0545;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0672;
				case 22:
				{
					AT_TimeScale? obj = value;
					if (obj == null)
					{
						aT_TimeScale = obj;
						num = 8;
					}
					else
					{
						aT_TimeScale = obj;
						num = 26;
					}
					break;
				}
				case 41:
					value = new AT_TimeScale();
					num = ((!MemoryPackSerializer.release) ? 6 : 10);
					break;
				case 29:
					value.serializeTimeScale = list;
					goto IL_0173;
				case 4:
					num = ((value != null) ? 5 : 13);
					break;
				case 32:
					value.priority = num3;
					goto IL_0496;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0672;
				case 17:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0173;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0672;
				case 6:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0565;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_0672;
				case 16:
					value.serializeTimeScale = list;
					goto IL_04da;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 24 : 27);
					}
					else
					{
						num = 33;
					}
					break;
				case 26:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_TimeScale)).OnAfterDeserialize();
						return;
					}
					IL_03dc:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 30 : 19);
						break;
					}
					goto IL_0672;
					IL_0545:
					num = 9;
					break;
					IL_0672:
					num = 23;
					break;
					IL_0173:
					num = 18;
					break;
					IL_0201:
					num = 41;
					break;
					IL_04da:
					num = 21;
					break;
					IL_04f2:
					num = 34;
					break;
					IL_0124:
					num = 28;
					break;
					IL_04ce:
					num = 36;
					break;
					IL_0565:
					num = 17;
					break;
					IL_067e:
					num2 = num4;
					num = 3;
					break;
					IL_0496:
					num = 22;
					break;
				}
			}
		}
	}
}
