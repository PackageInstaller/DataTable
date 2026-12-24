namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class StoryVariable : IMemoryPackable<StoryVariable>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class StoryVariableFormatter : MemoryPackFormatter<StoryVariable>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryVariable value)
			{
				StoryVariable.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StoryVariable value)
			{
				StoryVariable.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("VariableType")]
		[MemoryPackOrder(0)]
		public EVariableType VariableType;

		[fsSerializeAs("Value")]
		[MemoryPackOrder(1)]
		public int Value;

		static StoryVariable()
		{
			StoryVariable.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2450_default;
			__obf_state_2450_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryVariable>())
				{
					goto __obf_state_2450_2;
				}
				goto IL_0044;
			__obf_state_2450_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryVariable[]>)(new ArrayFormatter<StoryVariable>()));
				goto IL_003c;
			__obf_state_2450_1:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.EVariableType>())
				{
					goto __obf_state_2450_5;
				}
				return;
			__obf_state_2450_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryVariable>)(new StoryVariableFormatter()));
				goto IL_0044;
			__obf_state_2450_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.EVariableType>)(new UnmanagedFormatter<EVariableType>()));
				return;
			__obf_state_2450_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<StoryVariable[]>())
					{
						goto __obf_state_2450_4;
					}
					goto IL_003c;
				}
			IL_0044:
				goto __obf_state_2450_0;
			IL_003c:
				goto __obf_state_2450_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryVariable? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.VariableType, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StoryVariable? value)
		{
			int num = 8;
			int value2 = default;
			byte b = default;
			EVariableType variableType = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (value != null)
					{
						goto IL_008d;
					}
					goto IL_0188;
				case 24:
					value = null;
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 2)
					{
					}
					goto IL_0346;
				case 9:
					variableType = (EVariableType)(0);
					value2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d7;
				case 21:
					variableType = value.VariableType;
					value2 = value.Value;
					goto IL_01d7;
				case 3:
					if (2 <= b)
					{
						num = 10;
						continue;
					}
					return;
				case 0:
					value = new StoryVariable();
					num = ((!MemoryPackSerializer.release) ? 15 : 11);
					continue;
				case 17:
					value.VariableType = variableType;
					goto IL_01a9;
				case 22:
					num = ((b <= b2) ? 2 : 25);
					continue;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 2;
					goto IL_0346;
				case 15:
					if ((1) <= b)
					{
						num = 14;
						continue;
					}
					goto IL_033a;
				case 18:
					num = ((value == null) ? 20 : 16);
					continue;
				case 12:
					value.Value = value2;
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VGame.Battle.Model.EVariableType>(out variableType);
					if (b != (1))
					{
						num = 4;
						continue;
					}
					goto IL_0346;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StoryVariable)), ((b2)), ((b)));
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VGame.Battle.Model.EVariableType, int>(out variableType, out value2);
					goto IL_0188;
				case 7:
					value.VariableType = variableType;
					value.Value = value2;
					return;
				case 11:
					if ((1) <= b)
					{
						num = 17;
						continue;
					}
					goto IL_01a9;
				case 19:
					b2 = (byte)num2;
					num = ((b == b2) ? 18 : 22);
					continue;
				case 2:
					num = ((value != null) ? 21 : 9);
					continue;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VGame.Battle.Model.EVariableType>(out variableType);
					if (b != (1))
					{
						num = 6;
						continue;
					}
					goto IL_0346;
				case 16:
					variableType = value.VariableType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VGame.Battle.Model.EVariableType>(out variableType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_008d;
				case 23:
					if (2 <= b)
					{
						num = 12;
						continue;
					}
					return;
				case 10:
					value.Value = value2;
					return;
				case 14:
					{
						value.VariableType = variableType;
						goto IL_033a;
					}
					IL_033a:
					num = 23;
					continue;
					IL_0188:
					num = 0;
					continue;
					IL_008d:
					num = 7;
					continue;
					IL_01a9:
					num = 3;
					continue;
					IL_0346:
					num = 1;
					continue;
					IL_01d7:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 5);
						continue;
					}
					goto IL_0346;
				}
				if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
				{
					num = 24;
					continue;
				}
				num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
				num = 19;
			}
		}
	}
}
