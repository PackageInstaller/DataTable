namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("%", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Modulo", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerModulo : PureFunctionNode<int, int, int>, IMemoryPackable<IntegerModulo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerModuloFormatter : MemoryPackFormatter<IntegerModulo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerModulo value)
			{
				IntegerModulo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerModulo value)
			{
				IntegerModulo.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerModulo?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override int Invoke(int value, int mod)
		{
			return value % mod;
		}

		static IntegerModulo()
		{
			IntegerModulo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerModulo[]>)(new ArrayFormatter<IntegerModulo>()));
					return;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<IntegerModulo[]>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<IntegerModulo>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerModulo>)(new IntegerModuloFormatter()));
					break;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerModulo? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerModulo? value)
		{
			int num = 8;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
					num = ((b2 > b) ? 7 : 10);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 2);
					}
					else
					{
						num = 4;
					}
					break;
				case 2:
					num3 = 0;
					goto IL_0139;
				case 10:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 9;
					break;
				case 9:
					if (value == null)
					{
						goto IL_00a3;
					}
					return;
				case 0:
					num3 = 0;
					goto IL_0139;
				case 3:
					if (value == null)
					{
						goto IL_00a3;
					}
					return;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerModulo)), ((b)), ((b2)));
					return;
				case 4:
					value = null;
					return;
				case 5:
					value = new IntegerModulo();
					_ = MemoryPackSerializer.release;
					return;
				case 1:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 6 : 3);
						break;
					}
					IL_0139:
					num2 = num3;
					num = 1;
					break;
					IL_00a3:
					num = 5;
					break;
				}
			}
		}
	}
}
