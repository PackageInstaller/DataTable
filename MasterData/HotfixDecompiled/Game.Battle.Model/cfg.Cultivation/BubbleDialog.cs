namespace cfg.Cultivation
{
	[MemoryPackable(GenerateType.Object)]
	internal class BubbleDialog : IMemoryPackable<BubbleDialog>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BubbleDialogFormatter : MemoryPackFormatter<BubbleDialog>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BubbleDialog value)
			{
				BubbleDialog.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BubbleDialog value)
			{
				BubbleDialog.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackConstructor]
		public BubbleDialog()
		{
		}

		static BubbleDialog()
		{
			BubbleDialog.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1843_default;
			__obf_state_1843_3:
				if (!MemoryPackFormatterProvider.IsRegistered<BubbleDialog[]>())
				{
					goto __obf_state_1843_0;
				}
				return;
			__obf_state_1843_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BubbleDialog>)(new BubbleDialogFormatter()));
				goto IL_0045;
			__obf_state_1843_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BubbleDialog[]>)(new ArrayFormatter<BubbleDialog>()));
				return;
			__obf_state_1843_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<BubbleDialog>())
					{
						goto __obf_state_1843_2;
					}
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_1843_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BubbleDialog? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BubbleDialog? value)
		{
			int num = 1;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 0;
					break;
				case 7:
					num = ((b2 <= b) ? 2 : 8);
					break;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(BubbleDialog)), ((b)), ((b2)));
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = (MemoryPackSerializer.release ? 4 : 6);
					}
					else
					{
						num = 3;
					}
					break;
				case 0:
					if (value == null)
					{
						goto IL_0113;
					}
					return;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0151;
				case 3:
					value = null;
					return;
				case 10:
					if (value == null)
					{
						goto IL_0113;
					}
					return;
				case 5:
					value = new BubbleDialog();
					_ = MemoryPackSerializer.release;
					return;
				case 9:
					b = (byte)num3;
					num = ((b2 != b) ? 7 : 10);
					break;
				case 6:
					{
						num2 = 0;
						goto IL_0151;
					}
					IL_0151:
					num3 = num2;
					num = 9;
					break;
					IL_0113:
					num = 5;
					break;
				}
			}
		}
	}
}
