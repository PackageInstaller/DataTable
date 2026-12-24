namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Dictionaries")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class ClearDictionary : CallableFunctionNode<IDictionary, IDictionary>, IMemoryPackable<ClearDictionary>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ClearDictionaryFormatter : MemoryPackFormatter<ClearDictionary>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ClearDictionary value)
			{
				ClearDictionary.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ClearDictionary value)
			{
				ClearDictionary.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ClearDictionary?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override IDictionary Invoke(IDictionary dict)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			IDictionary dictionary = default;
			while (true)
			{
				IDictionary dictionary2;
				switch (num)
				{
				case 2:
					dictionary2 = dictionary;
					TraceRt.WS((1166935741 ^ 0x5138B2D7));
					goto IL_007c;
				case 3:
					dictionary2 = dict;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_007c;
				case 1:
					{
						dictionary.Clear();
						return dict;
					}
					IL_007c:
					dictionary = dictionary2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((262864732));
			goto IL_0020;
		}

		static ClearDictionary()
		{
			ClearDictionary.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_114_default;
			__obf_state_114_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ClearDictionary>())
				{
					goto __obf_state_114_0;
				}
				goto IL_0045;
			__obf_state_114_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ClearDictionary[]>)(new ArrayFormatter<ClearDictionary>()));
				return;
			__obf_state_114_2:
				if (!MemoryPackFormatterProvider.IsRegistered<ClearDictionary[]>())
				{
					goto __obf_state_114_1;
				}
				return;
			__obf_state_114_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ClearDictionary>)(new ClearDictionaryFormatter()));
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_114_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ClearDictionary? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ClearDictionary? value)
		{
			int num = 5;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num2 = 0;
					goto IL_013f;
				case 7:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 0 : 6);
					}
					else
					{
						num = 7;
					}
					break;
				case 8:
					value = new ClearDictionary();
					_ = MemoryPackSerializer.release;
					return;
				case 2:
					if (value == null)
					{
						goto IL_0129;
					}
					return;
				case 4:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 2;
					break;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ClearDictionary)), ((b2)), ((b)));
					return;
				case 10:
					b2 = (byte)num3;
					num = ((b == b2) ? 9 : 3);
					break;
				case 3:
					num = ((b > b2) ? 1 : 4);
					break;
				case 6:
					num2 = 0;
					goto IL_013f;
				case 9:
					{
						if (value == null)
						{
							goto IL_0129;
						}
						return;
					}
					IL_0129:
					num = 8;
					break;
					IL_013f:
					num3 = num2;
					num = 10;
					break;
				}
			}
		}
	}
}
