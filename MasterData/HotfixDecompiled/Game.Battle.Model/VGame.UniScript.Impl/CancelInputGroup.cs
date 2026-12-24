namespace VGame.UniScript.Impl
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public struct CancelInputGroup : IMemoryPackable<CancelInputGroup>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CancelInputGroupFormatter : MemoryPackFormatter<CancelInputGroup>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CancelInputGroup value)
			{
				CancelInputGroup.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CancelInputGroup value)
			{
				CancelInputGroup.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("t")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		public FP time;

		[fsSerializeAs("kl")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		public List<CancelInput> keyList;

		static CancelInputGroup()
		{
			CancelInputGroup.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2331_default;
			__obf_state_2331_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CancelInputGroup[]>())
				{
					goto __obf_state_2331_0;
				}
				goto IL_0052;
			__obf_state_2331_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CancelInputGroup>())
				{
					goto __obf_state_2331_5;
				}
				goto IL_0026;
			__obf_state_2331_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CancelInputGroup>)(new CancelInputGroupFormatter()));
				goto IL_0026;
			__obf_state_2331_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CancelInput>>())
				{
					goto __obf_state_2331_2;
				}
				return;
			__obf_state_2331_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CancelInput>>)(new ListFormatter<CancelInput>()));
				return;
			__obf_state_2331_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CancelInputGroup[]>)(new ArrayFormatter<CancelInputGroup>()));
					goto IL_0052;
				}
			IL_0052:
				goto __obf_state_2331_1;
			IL_0026:
				goto __obf_state_2331_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CancelInputGroup value) where TBufferWriter : class, IBufferWriter<byte>
		{
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.time);
			ListFormatter.SerializePackable(ref writer, value.keyList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CancelInputGroup value)
		{
			int num = 11;
			FP fP = default;
			List<CancelInput> list = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					fP = default;
					list = null;
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 6);
						break;
					}
					goto IL_01b5;
				case 9:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_010b;
				case 16:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 1:
					value.keyList = list;
					return;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CancelInputGroup)), ((b2)), ((b)));
					return;
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_00a0;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 8;
					}
					else
					{
						num = 12;
					}
					break;
				case 7:
					num = ((b <= b2) ? 19 : 13);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					list = ListFormatter.DeserializePackable<CancelInput>(ref reader);
					goto IL_01b5;
				case 10:
					value.time = fP;
					goto IL_00a0;
				case 8:
					b2 = (byte)num2;
					num = ((b == b2) ? 2 : 7);
					break;
				case 3:
					value.time = fP;
					goto IL_010b;
				case 12:
					value = default;
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						break;
					}
					goto IL_01b5;
				case 5:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 2)
					{
					}
					goto IL_01b5;
				case 14:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					ListFormatter.DeserializePackable(ref reader, ref list);
					_ = 2;
					goto IL_01b5;
				case 15:
					value.keyList = list;
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_01b5;
				case 17:
					{
						value = default;
						num = (MemoryPackSerializer.release ? 4 : 9);
						break;
					}
					IL_01b5:
					num = 17;
					break;
					IL_010b:
					num = 14;
					break;
					IL_00a0:
					num = 16;
					break;
				}
			}
		}
	}
}
