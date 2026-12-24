namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Round value to closest of interval ( round(value / interval) * interval )", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerSnap : PureFunctionNode<int, int, int>, IMemoryPackable<IntegerSnap>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerSnapFormatter : MemoryPackFormatter<IntegerSnap>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerSnap value)
			{
				IntegerSnap.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerSnap value)
			{
				IntegerSnap.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerSnap?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override int Invoke(int value, int interval)
		{
			return ExprUtility.Multiply(((int)(long)(TSMath.Round(((FP)(ExprUtility.Divide((value), (interval))))))), (interval));
		}

		static IntegerSnap()
		{
			IntegerSnap.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_148_default;
			__obf_state_148_1:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerSnap[]>())
				{
					goto __obf_state_148_3;
				}
				return;
			__obf_state_148_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerSnap>)(new IntegerSnapFormatter()));
				goto IL_0026;
			__obf_state_148_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerSnap[]>)(new ArrayFormatter<IntegerSnap>()));
				return;
			__obf_state_148_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<IntegerSnap>())
					{
						goto __obf_state_148_2;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_148_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerSnap? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerSnap? value)
		{
			int num = 4;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 9:
					value = null;
					return;
				case 0:
					num = ((b2 > b) ? 2 : 6);
					break;
				case 6:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 1;
					break;
				case 7:
					num3 = 0;
					goto IL_013c;
				case 1:
					if (value == null)
					{
						goto IL_0041;
					}
					return;
				case 8:
					num3 = 0;
					goto IL_013c;
				case 3:
					if (value == null)
					{
						goto IL_0041;
					}
					return;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerSnap)), ((b)), ((b2)));
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 7);
					}
					else
					{
						num = 9;
					}
					break;
				case 10:
					value = new IntegerSnap();
					_ = MemoryPackSerializer.release;
					return;
				case 5:
					{
						b = (byte)num2;
						num = ((b2 == b) ? 3 : 0);
						break;
					}
					IL_0041:
					num = 10;
					break;
					IL_013c:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}
	}
}
