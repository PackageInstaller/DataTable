namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Round value to closest of interval ( round(value / interval) * interval )", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPSnap : PureFunctionNode<int, FP, int>, IMemoryPackable<FPSnap>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPSnapFormatter : MemoryPackFormatter<FPSnap>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPSnap value)
			{
				FPSnap.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPSnap value)
			{
				FPSnap.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPSnap?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override int Invoke(FP value, int interval)
		{
			return ExprUtility.Multiply(((int)(long)(TSMath.Round(((value) / ((FP)(interval)))))), (interval));
		}

		static FPSnap()
		{
			FPSnap.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_136_default;
			__obf_state_136_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPSnap[]>)(new ArrayFormatter<FPSnap>()));
				return;
			__obf_state_136_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FPSnap>())
				{
					goto __obf_state_136_2;
				}
				goto IL_005e;
			__obf_state_136_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPSnap>)(new FPSnapFormatter()));
				goto IL_005e;
			__obf_state_136_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FPSnap[]>())
					{
						goto __obf_state_136_3;
					}
					return;
				}
			IL_005e:
				goto __obf_state_136_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPSnap? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPSnap? value)
		{
			int num = 9;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 5:
					num3 = 0;
					goto IL_013f;
				case 10:
					num3 = 0;
					goto IL_013f;
				case 4:
					value = new FPSnap();
					_ = MemoryPackSerializer.release;
					return;
				case 8:
					num = ((b <= b2) ? 1 : 6);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 5);
					}
					else
					{
						num = 2;
					}
					break;
				case 7:
					if (value == null)
					{
						goto IL_0134;
					}
					return;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPSnap)), ((b2)), ((b)));
					return;
				case 0:
					b2 = (byte)num2;
					num = ((b == b2) ? 3 : 8);
					break;
				case 2:
					value = null;
					return;
				case 1:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 3:
					{
						if (value == null)
						{
							goto IL_0134;
						}
						return;
					}
					IL_013f:
					num2 = num3;
					num = 0;
					break;
					IL_0134:
					num = 4;
					break;
				}
			}
		}
	}
}
