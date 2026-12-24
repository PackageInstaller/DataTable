namespace Game.Base.UniScript.CanvasCore
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ bPerform")]
	[MemoryPackable(GenerateType.Object)]
	public class Check_bPerform : ConditionTask, IMemoryPackable<Check_bPerform>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class Check_bPerformFormatter : MemoryPackFormatter<Check_bPerform>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Check_bPerform value)
			{
				Check_bPerform.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Check_bPerform value)
			{
				Check_bPerform.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Check_bPerform?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("value")]
		[MemoryPackOrder(0)]
		public bool value;

		protected override string info => "bPerform";

		static Check_bPerform()
		{
			Check_bPerform.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_224_default;
			__obf_state_224_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Check_bPerform[]>())
				{
					goto __obf_state_224_3;
				}
				return;
			__obf_state_224_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Check_bPerform>())
				{
					goto __obf_state_224_1;
				}
				goto IL_005b;
			__obf_state_224_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Check_bPerform>)(new Check_bPerformFormatter()));
				goto IL_005b;
			__obf_state_224_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Check_bPerform[]>)(new ArrayFormatter<Check_bPerform>()));
					return;
				}
			IL_005b:
				goto __obf_state_224_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Check_bPerform? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Check_bPerform? value)
		{
			int num = 8;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			byte b2 = default;
			bool invert = default;
			bool flag = default;
			Check_bPerform check_bPerform = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					num = ((value != null) ? 13 : 10);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 16;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 2;
					break;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_04e6;
				case 2:
					b2 = (byte)num2;
					num = ((b == b2) ? 20 : 33);
					break;
				case 17:
					if (value != null)
					{
						goto IL_0100;
					}
					goto IL_0384;
				case 13:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.value;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_0100;
				case 31:
					num = ((value != null) ? 34 : 24);
					break;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_0493;
				case 4:
					return;
				case 3:
					value.Invert = invert;
					goto IL_04f2;
				case 0:
					value.value = flag;
					goto IL_04fe;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 3;
					goto IL_04e6;
				case 23:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_0446;
				case 12:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0493;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_04e6;
				case 6:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_050a;
				case 1:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_04fe;
				case 5:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_04fe;
				case 27:
				{
					Check_bPerform? obj = value;
					if (obj == null)
					{
						check_bPerform = obj;
						num = 4;
					}
					else
					{
						check_bPerform = obj;
						num = 18;
					}
					break;
				}
				case 21:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.value = flag;
					goto IL_04fe;
				case 34:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.value;
					goto IL_0256;
				case 33:
					num = ((b > b2) ? 30 : 31);
					break;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Check_bPerform)), ((b2)), ((b)));
					goto IL_04fe;
				case 16:
					value = null;
					goto IL_04fe;
				case 22:
					value.Invert = invert;
					goto IL_050a;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_04e6;
				case 24:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0256;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 3)
					{
					}
					goto IL_04e6;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_04e6;
				case 26:
					value = new Check_bPerform();
					num = ((!MemoryPackSerializer.release) ? 12 : 23);
					break;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_0446;
				case 29:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_04f2;
				case 32:
					value.value = flag;
					goto IL_04fe;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_0384;
				case 18:
					{
						((Task)(check_bPerform)).OnAfterDeserialize();
						return;
					}
					IL_0446:
					num = 6;
					break;
					IL_04fe:
					num = 27;
					break;
					IL_04f2:
					num = 5;
					break;
					IL_0256:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 7);
						break;
					}
					goto IL_04e6;
					IL_0493:
					num = 29;
					break;
					IL_0100:
					num = 21;
					break;
					IL_0384:
					num = 26;
					break;
					IL_050a:
					num = 1;
					break;
					IL_04e6:
					num = 17;
					break;
				}
			}
		}
	}
}
