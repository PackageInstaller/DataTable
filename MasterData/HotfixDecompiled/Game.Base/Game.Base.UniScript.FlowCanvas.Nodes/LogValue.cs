namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Log input value on the console", "")]
	[MemoryPackable(GenerateType.Object)]
	public class LogValue : CallableActionNode<object>, IMemoryPackable<LogValue>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class LogValueFormatter : MemoryPackFormatter<LogValue>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LogValue value)
			{
				LogValue.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LogValue value)
			{
				LogValue.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(LogValue?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override void Invoke(object obj)
		{
		}

		static LogValue()
		{
			LogValue.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_179_default;
			__obf_state_179_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LogValue>)(new LogValueFormatter()));
				goto IL_0045;
			__obf_state_179_default:
				if (!MemoryPackFormatterProvider.IsRegistered<LogValue>())
				{
					goto __obf_state_179_0;
				}
				goto IL_0045;
			__obf_state_179_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LogValue[]>)(new ArrayFormatter<LogValue>()));
				return;
			__obf_state_179_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<LogValue[]>())
					{
						goto __obf_state_179_1;
					}
					return;
				}
			IL_0045:
				goto __obf_state_179_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LogValue? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)ExprUtility.Multiply((-1691519837), (0)));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LogValue? value)
		{
			int num = 2;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 9:
					b = (byte)num2;
					num = ((b2 == b) ? 4 : 1);
					break;
				case 7:
					value = new LogValue();
					_ = MemoryPackSerializer.release;
					return;
				case 10:
					if (value == null)
					{
						goto IL_0138;
					}
					return;
				case 3:
					num3 = 0;
					goto IL_014e;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 3);
					}
					else
					{
						num = 5;
					}
					break;
				case 4:
					if (value == null)
					{
						goto IL_0138;
					}
					return;
				case 8:
					num3 = 0;
					goto IL_014e;
				case 1:
					num = ((b2 > b) ? 0 : 6);
					break;
				case 6:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 10;
					break;
				case 5:
					value = null;
					return;
				case 0:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(LogValue)), ((b)), ((b2)));
						return;
					}
					IL_014e:
					num2 = num3;
					num = 9;
					break;
					IL_0138:
					num = 7;
					break;
				}
			}
		}
	}
}
