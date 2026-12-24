namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public struct NumericData : IMemoryPackable<NumericData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class NumericDataFormatter : MemoryPackFormatter<NumericData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NumericData value)
			{
				NumericData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref NumericData value)
			{
				NumericData.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("Type")]
		public cfg.Board.EChessNumericType Type;

		[MemoryPackOrder(1)]
		[fsSerializeAs("Value")]
		public FP Value;

		static NumericData()
		{
			NumericData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2477_default;
			__obf_state_2477_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.EChessNumericType>)(new UnmanagedFormatter<cfg.Board.EChessNumericType>()));
				return;
			__obf_state_2477_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.EChessNumericType>())
				{
					goto __obf_state_2477_0;
				}
				return;
			__obf_state_2477_default:
				if (!MemoryPackFormatterProvider.IsRegistered<NumericData>())
				{
					goto __obf_state_2477_4;
				}
				goto IL_005e;
			__obf_state_2477_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<NumericData[]>)(new ArrayFormatter<NumericData>()));
				goto IL_0048;
			__obf_state_2477_3:
				if (!MemoryPackFormatterProvider.IsRegistered<NumericData[]>())
				{
					goto __obf_state_2477_5;
				}
				goto IL_0048;
			__obf_state_2477_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<NumericData>)(new NumericDataFormatter()));
					goto IL_005e;
				}
			IL_0048:
				goto __obf_state_2477_2;
			IL_005e:
				goto __obf_state_2477_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NumericData value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref NumericData value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<NumericData>(out value);
		}
	}
}
