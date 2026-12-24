namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("%", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Modulo", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPModulo : PureFunctionNode<FP, FP, FP>, IMemoryPackable<FPModulo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPModuloFormatter : MemoryPackFormatter<FPModulo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPModulo value)
			{
				FPModulo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPModulo value)
			{
				FPModulo.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPModulo?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(FP value, FP mod)
		{
			return (value) % (mod);
		}

		static FPModulo()
		{
			FPModulo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPModulo[]>)(new ArrayFormatter<FPModulo>()));
					return;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<FPModulo[]>())
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<FPModulo>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPModulo>)(new FPModuloFormatter()));
					break;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPModulo? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPModulo? value)
		{
			int num = 3;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPModulo)), ((b2)), ((b)));
					return;
				case 4:
					num = ((b > b2) ? 2 : 1);
					break;
				case 5:
					b2 = (byte)num2;
					num = ((b == b2) ? 0 : 4);
					break;
				case 10:
					value = new FPModulo();
					_ = MemoryPackSerializer.release;
					return;
				case 0:
					if (value == null)
					{
						goto IL_005c;
					}
					return;
				case 9:
					if (value == null)
					{
						goto IL_005c;
					}
					return;
				case 7:
					num3 = 0;
					goto IL_0142;
				case 6:
					num3 = 0;
					goto IL_0142;
				case 8:
					value = null;
					return;
				case 1:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 9;
					break;
				default:
					{
						if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num = ((!MemoryPackSerializer.release) ? 6 : 7);
						}
						else
						{
							num = 8;
						}
						break;
					}
					IL_005c:
					num = 10;
					break;
					IL_0142:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}
	}
}
