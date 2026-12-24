namespace VGame.UniScript.Impl
{
	[Name("向傀儡输入按键", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_InputPuppetKey : SimpleTask, IMemoryPackable<AT_InputPuppetKey>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_InputPuppetKeyFormatter : MemoryPackFormatter<AT_InputPuppetKey>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InputPuppetKey value)
			{
				AT_InputPuppetKey.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_InputPuppetKey value)
			{
				AT_InputPuppetKey.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public string key = "Def";

		[fsSerializeAs("vk")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public EInputKey vKey;

		static AT_InputPuppetKey()
		{
			AT_InputPuppetKey.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2280_default;
			__obf_state_2280_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
				{
					goto __obf_state_2280_5;
				}
				return;
			__obf_state_2280_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InputPuppetKey[]>)(new ArrayFormatter<AT_InputPuppetKey>()));
				goto IL_0066;
			__obf_state_2280_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_InputPuppetKey[]>())
				{
					goto __obf_state_2280_4;
				}
				goto IL_0066;
			__obf_state_2280_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_InputPuppetKey>())
				{
					goto __obf_state_2280_0;
				}
				goto IL_003f;
			__obf_state_2280_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InputPuppetKey>)(new AT_InputPuppetKeyFormatter()));
				goto IL_003f;
			__obf_state_2280_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
					return;
				}
			IL_0066:
				goto __obf_state_2280_1;
			IL_003f:
				goto __obf_state_2280_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InputPuppetKey? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.key);
			writer.WriteUnmanaged(in value.vKey);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_InputPuppetKey? value)
		{
			int num = 8;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			EInputKey eInputKey = default;
			int num2 = default;
			AT_InputPuppetKey aT_InputPuppetKey = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					num = ((b <= b2) ? 9 : 1);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 29;
						break;
					}
					goto IL_0227;
				case 31:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					eInputKey = value.vKey;
					goto IL_0421;
				case 9:
					num = ((value == null) ? 30 : 31);
					break;
				case 27:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0155;
				case 10:
					num = ((value == null) ? 34 : 4);
					break;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0227;
				case 26:
					b2 = (byte)num2;
					num = ((b != b2) ? 22 : 10);
					break;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_024c;
				case 0:
					value.key = text;
					goto IL_016d;
				case 29:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0227;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_024c;
				case 32:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0161;
				case 12:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_049d;
				case 3:
					value.vKey = eInputKey;
					goto IL_0161;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_InputPuppetKey)), ((b2)), ((b)));
					goto IL_0161;
				case 7:
				{
					AT_InputPuppetKey? obj = value;
					if (obj == null)
					{
						aT_InputPuppetKey = obj;
						num = 21;
					}
					else
					{
						aT_InputPuppetKey = obj;
						num = 20;
					}
					break;
				}
				case 24:
					value = null;
					goto IL_0161;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_049d;
				case 30:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = null;
					eInputKey = (EInputKey)(0);
					goto IL_0421;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					if (b != 3)
					{
					}
					goto IL_0227;
				case 13:
					value.key = text;
					goto IL_0155;
				case 23:
					if (value != null)
					{
						goto IL_021b;
					}
					goto IL_0258;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_0227;
				case 2:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_016d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 24;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 26;
					break;
				case 28:
					value._isUserDisabled = isUserDisabled;
					value.key = text;
					value.vKey = eInputKey;
					goto IL_0161;
				case 25:
					value.vKey = eInputKey;
					goto IL_0161;
				case 4:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					eInputKey = value.vKey;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					goto IL_021b;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					_ = 3;
					goto IL_0227;
				case 5:
					value = new AT_InputPuppetKey();
					num = ((!MemoryPackSerializer.release) ? 12 : 18);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					goto IL_0258;
				case 16:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0161;
				case 21:
					return;
				case 20:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_InputPuppetKey)).OnAfterDeserialize();
						return;
					}
					IL_016d:
					num = 16;
					break;
					IL_0155:
					num = 32;
					break;
					IL_024c:
					num = 2;
					break;
					IL_0227:
					num = 23;
					break;
					IL_021b:
					num = 28;
					break;
					IL_0258:
					num = 5;
					break;
					IL_0421:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 6);
						break;
					}
					goto IL_0227;
					IL_049d:
					num = 27;
					break;
					IL_0161:
					num = 7;
					break;
				}
			}
		}
	}
}
