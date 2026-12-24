namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("设置优势倾斜", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_AdvantageDutch : SimpleTask, IMemoryPackable<AT_AdvantageDutch>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_AdvantageDutchFormatter : MemoryPackFormatter<AT_AdvantageDutch>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AdvantageDutch value)
			{
				AT_AdvantageDutch.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_AdvantageDutch value)
			{
				AT_AdvantageDutch.Deserialize(ref reader, ref value);
			}
		}

		static AT_AdvantageDutch()
		{
			AT_AdvantageDutch.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_713_default;
			__obf_state_713_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_AdvantageDutch[]>)(new ArrayFormatter<AT_AdvantageDutch>()));
				return;
			__obf_state_713_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_AdvantageDutch[]>())
				{
					goto __obf_state_713_1;
				}
				return;
			__obf_state_713_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_AdvantageDutch>())
				{
					goto __obf_state_713_2;
				}
				goto IL_0045;
			__obf_state_713_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_AdvantageDutch>)(new AT_AdvantageDutchFormatter()));
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_713_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AdvantageDutch? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : ExprUtility.Xor((-2097817526), (-2097817525)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_AdvantageDutch? value)
		{
			int num = 16;
			bool isUserDisabled = default;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			AT_AdvantageDutch aT_AdvantageDutch = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 20:
					isUserDisabled = (byte)(0) != 0;
					goto IL_0259;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0300;
				case 17:
					b2 = (byte)num3;
					num = ((b != b2) ? 12 : 9);
					break;
				case 12:
					num = ((b <= b2) ? 0 : 2);
					break;
				case 1:
				{
					AT_AdvantageDutch? obj = value;
					if (obj == null)
					{
						aT_AdvantageDutch = obj;
						num = 21;
					}
					else
					{
						aT_AdvantageDutch = obj;
						num = 3;
					}
					break;
				}
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					_ = 1;
					goto IL_0075;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_AdvantageDutch)), ((b2)), ((b)));
					goto IL_02b2;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 24);
					}
					else
					{
						num = 6;
					}
					break;
				case 21:
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
					}
					goto IL_0075;
				case 9:
					num = ((value == null) ? 19 : 13);
					break;
				case 7:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_02b2;
				case 22:
					isUserDisabled = value._isUserDisabled;
					goto IL_0259;
				case 13:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0205;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_02b2;
				case 0:
					num = ((value == null) ? 20 : 22);
					break;
				case 10:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_02b2;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_02b2;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_02b2;
				case 6:
					value = null;
					goto IL_02b2;
				case 11:
					if (value != null)
					{
						goto IL_0205;
					}
					goto IL_0300;
				case 18:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0327;
				case 5:
					value = new AT_AdvantageDutch();
					num = ((!MemoryPackSerializer.release) ? 7 : 10);
					break;
				case 24:
					num2 = 1;
					goto IL_0327;
				case 3:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_AdvantageDutch)).OnAfterDeserialize();
						return;
					}
					IL_0259:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 14);
						break;
					}
					goto IL_0075;
					IL_0327:
					num3 = num2;
					num = 17;
					break;
					IL_02b2:
					num = 1;
					break;
					IL_0205:
					num = 23;
					break;
					IL_0075:
					num = 11;
					break;
					IL_0300:
					num = 5;
					break;
				}
			}
		}
	}
}
