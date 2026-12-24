namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Convert")]
	[Game.Base.UniScript.CanvasCore.Design.Description("将 FP(定点数) 转换为 int(截断)", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPToInt : PureFunctionNode<int, FP>, IMemoryPackable<FPToInt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPToIntFormatter : MemoryPackFormatter<FPToInt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPToInt value)
			{
				FPToInt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPToInt value)
			{
				FPToInt.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPToInt?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public unsafe override int Invoke(FP value)
		{
			return ((FP*)((nint)(&value)))->AsInt();
		}

		static FPToInt()
		{
			FPToInt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPToInt[]>)(new ArrayFormatter<FPToInt>()));
					return;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<FPToInt[]>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<FPToInt>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPToInt>)(new FPToIntFormatter()));
					break;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPToInt? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPToInt? value)
		{
			int num = 9;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					value = null;
					return;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0154;
				case 2:
					num2 = 0;
					goto IL_0154;
				case 1:
					if (value == null)
					{
						goto IL_013e;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 5 : 2);
					}
					else
					{
						num = 3;
					}
					break;
				case 7:
					num = ((b2 <= b) ? 4 : 0);
					break;
				case 8:
					value = new FPToInt();
					_ = MemoryPackSerializer.release;
					return;
				case 6:
					b = (byte)num3;
					num = ((b2 != b) ? 7 : 10);
					break;
				case 4:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 1;
					break;
				case 10:
					if (value == null)
					{
						goto IL_013e;
					}
					return;
				case 0:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPToInt)), ((b)), ((b2)));
						return;
					}
					IL_0154:
					num3 = num2;
					num = 6;
					break;
					IL_013e:
					num = 8;
					break;
				}
			}
		}
	}
}
