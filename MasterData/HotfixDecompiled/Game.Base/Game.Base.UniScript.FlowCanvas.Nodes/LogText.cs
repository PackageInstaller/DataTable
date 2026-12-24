namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Log text in the console", "")]
	[MemoryPackable(GenerateType.Object)]
	public class LogText : CallableActionNode<string>, IMemoryPackable<LogText>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class LogTextFormatter : MemoryPackFormatter<LogText>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LogText value)
			{
				LogText.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LogText value)
			{
				LogText.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(LogText?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override void Invoke(string text)
		{
		}

		static LogText()
		{
			LogText.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_180_default;
			__obf_state_180_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LogText[]>)(new ArrayFormatter<LogText>()));
				return;
			__obf_state_180_default:
				if (!MemoryPackFormatterProvider.IsRegistered<LogText>())
				{
					goto __obf_state_180_0;
				}
				goto IL_001e;
			__obf_state_180_2:
				if (!MemoryPackFormatterProvider.IsRegistered<LogText[]>())
				{
					goto __obf_state_180_1;
				}
				return;
			__obf_state_180_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LogText>)(new LogTextFormatter()));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_180_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LogText? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)(0));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LogText? value)
		{
			int num = 1;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0145;
				case 8:
					value = null;
					return;
				case 9:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 10;
					break;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(LogText)), ((b2)), ((b)));
					return;
				case 10:
					if (value == null)
					{
						goto IL_0121;
					}
					return;
				case 7:
					num = ((b <= b2) ? 9 : 6);
					break;
				case 0:
					num3 = 0;
					goto IL_0145;
				case 2:
					b2 = (byte)num2;
					num = ((b != b2) ? 7 : 3);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 0 : 4);
					}
					else
					{
						num = 8;
					}
					break;
				case 3:
					if (value == null)
					{
						goto IL_0121;
					}
					return;
				case 5:
					{
						value = new LogText();
						_ = MemoryPackSerializer.release;
						return;
					}
					IL_0121:
					num = 5;
					break;
					IL_0145:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}
	}
}
