namespace Game.Base.UniScript.CanvasCore
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ bAttacker")]
	[MemoryPackable(GenerateType.Object)]
	public class Check_bAttacker : ConditionTask, IMemoryPackable<Check_bAttacker>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class Check_bAttackerFormatter : MemoryPackFormatter<Check_bAttacker>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Check_bAttacker value)
			{
				Check_bAttacker.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Check_bAttacker value)
			{
				Check_bAttacker.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Check_bAttacker?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("value")]
		[MemoryPackOrder(0)]
		public bool value;

		protected override string info => "bAttacker";

		static Check_bAttacker()
		{
			Check_bAttacker.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<Check_bAttacker[]>())
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Check_bAttacker[]>)(new ArrayFormatter<Check_bAttacker>()));
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Check_bAttacker>)(new Check_bAttackerFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<Check_bAttacker>())
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Check_bAttacker? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Check_bAttacker? value)
		{
			int num = 5;
			bool invert = default;
			byte b = default;
			bool isUserDisabled = default;
			bool flag = default;
			byte b2 = default;
			int num2 = default;
			Check_bAttacker check_bAttacker = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					value.Invert = invert;
					goto IL_0170;
				case 33:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0170;
				case 11:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.value = flag;
					goto IL_0493;
				case 34:
					num = ((value != null) ? 32 : 26);
					break;
				case 2:
					b2 = (byte)num2;
					num = ((b != b2) ? 31 : 12);
					break;
				case 22:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0333;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_034b;
				case 29:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_03b1;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_034b;
				case 30:
					value.value = flag;
					goto IL_0493;
				case 32:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.value;
					goto IL_03e3;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Check_bAttacker)), ((b2)), ((b)));
					goto IL_0493;
				case 13:
					value.Invert = invert;
					goto IL_0333;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_03b1;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0303;
				case 17:
					value.value = flag;
					goto IL_0493;
				case 26:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					goto IL_03e3;
				case 4:
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 2;
					}
					else
					{
						num = 15;
					}
					break;
				case 12:
					num = ((value == null) ? 9 : 18);
					break;
				case 15:
					value = null;
					goto IL_0493;
				case 25:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0303;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 3)
					{
					}
					goto IL_034b;
				case 27:
				{
					Check_bAttacker? obj = value;
					if (obj == null)
					{
						check_bAttacker = obj;
						num = 4;
					}
					else
					{
						check_bAttacker = obj;
						num = 0;
					}
					break;
				}
				case 20:
					value = new Check_bAttacker();
					num = ((!MemoryPackSerializer.release) ? 25 : 29);
					break;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_0363;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 3;
					goto IL_034b;
				case 10:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0493;
				case 24:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0493;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_034b;
				case 7:
					if (value != null)
					{
						goto IL_017c;
					}
					goto IL_0363;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_034b;
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.value;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_017c;
				case 31:
					num = ((b <= b2) ? 34 : 8);
					break;
				case 0:
					{
						((Task)(check_bAttacker)).OnAfterDeserialize();
						return;
					}
					IL_03e3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 1);
						break;
					}
					goto IL_034b;
					IL_017c:
					num = 11;
					break;
					IL_0493:
					num = 27;
					break;
					IL_0363:
					num = 20;
					break;
					IL_0170:
					num = 24;
					break;
					IL_03b1:
					num = 33;
					break;
					IL_034b:
					num = 7;
					break;
					IL_0333:
					num = 10;
					break;
					IL_0303:
					num = 22;
					break;
				}
			}
		}
	}
}
