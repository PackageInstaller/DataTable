namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Unit")]
	[Name("=", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Unit Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class UnitEqual : PureFunctionNode<bool, Unit, Unit>, IMemoryPackable<UnitEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class UnitEqualFormatter : MemoryPackFormatter<UnitEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UnitEqual value)
			{
				UnitEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref UnitEqual value)
			{
				UnitEqual.Deserialize(ref reader, ref value);
			}
		}

		public override bool Invoke(Unit a, Unit b)
		{
			return a == b;
		}

		static UnitEqual()
		{
			UnitEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2185_default;
			__obf_state_2185_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UnitEqual>)(new UnitEqualFormatter()));
				goto IL_0074;
			__obf_state_2185_default:
				if (!MemoryPackFormatterProvider.IsRegistered<UnitEqual>())
				{
					goto __obf_state_2185_3;
				}
				goto IL_0074;
			__obf_state_2185_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UnitEqual[]>)(new ArrayFormatter<UnitEqual>()));
				return;
			__obf_state_2185_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<UnitEqual[]>())
					{
						goto __obf_state_2185_2;
					}
					return;
				}
			IL_0074:
				goto __obf_state_2185_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UnitEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref UnitEqual? value)
		{
			int num = 10;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(UnitEqual)), ((b)), ((b2)));
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = (MemoryPackSerializer.release ? 7 : 2);
					}
					else
					{
						num = 9;
					}
					break;
				case 6:
					num = ((b2 <= b) ? 0 : 8);
					break;
				case 4:
					if (value == null)
					{
						goto IL_0116;
					}
					return;
				case 0:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 4;
					break;
				case 2:
					num3 = 0;
					goto IL_013f;
				case 9:
					value = null;
					return;
				case 7:
					num3 = 0;
					goto IL_013f;
				case 1:
					if (value == null)
					{
						goto IL_0116;
					}
					return;
				case 3:
					value = new UnitEqual();
					_ = MemoryPackSerializer.release;
					return;
				case 5:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 6 : 1);
						break;
					}
					IL_0116:
					num = 3;
					break;
					IL_013f:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}
	}
}
