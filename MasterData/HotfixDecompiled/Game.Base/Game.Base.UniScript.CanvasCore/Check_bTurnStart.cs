namespace Game.Base.UniScript.CanvasCore
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ bTurnStart")]
	[MemoryPackable(GenerateType.Object)]
	public class Check_bTurnStart : ConditionTask, IMemoryPackable<Check_bTurnStart>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class Check_bTurnStartFormatter : MemoryPackFormatter<Check_bTurnStart>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Check_bTurnStart value)
			{
				Check_bTurnStart.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Check_bTurnStart value)
			{
				Check_bTurnStart.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Check_bTurnStart?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected override string info => "bTurnStart";

		static Check_bTurnStart()
		{
			Check_bTurnStart.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_225_default;
			__obf_state_225_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Check_bTurnStart[]>())
				{
					goto __obf_state_225_3;
				}
				return;
			__obf_state_225_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Check_bTurnStart>())
				{
					goto __obf_state_225_2;
				}
				goto IL_0053;
			__obf_state_225_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Check_bTurnStart>)(new Check_bTurnStartFormatter()));
				goto IL_0053;
			__obf_state_225_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Check_bTurnStart[]>)(new ArrayFormatter<Check_bTurnStart>()));
					return;
				}
			IL_0053:
				goto __obf_state_225_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Check_bTurnStart? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Check_bTurnStart? value)
		{
			int num = 5;
			bool isUserDisabled = default;
			byte b = default;
			bool invert = default;
			byte b2 = default;
			int num2 = default;
			Check_bTurnStart check_bTurnStart = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					value = null;
					goto IL_0288;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_009e;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_0365;
				case 25:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0365;
				case 4:
					value.Invert = invert;
					goto IL_0288;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_01f8;
				case 6:
					num = ((value != null) ? 17 : 0);
					break;
				case 15:
					value.Invert = invert;
					goto IL_0288;
				case 20:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0288;
				case 19:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0288;
				case 10:
					value = new Check_bTurnStart();
					num = (MemoryPackSerializer.release ? 25 : 18);
					break;
				case 18:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_009e;
				case 22:
					if (value == null)
					{
						goto IL_0371;
					}
					goto IL_03f5;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_01f8;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_01f8;
				case 16:
					return;
				case 27:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0288;
				case 23:
					num = ((b > b2) ? 26 : 6);
					break;
				case 17:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_0093;
				case 9:
					num = ((value != null) ? 11 : 2);
					break;
				case 11:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_03f5;
				case 0:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_0093;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
					}
					goto IL_01f8;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 8;
					}
					else
					{
						num = 14;
					}
					break;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Check_bTurnStart)), ((b2)), ((b)));
					goto IL_0288;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_0371;
				case 8:
					b2 = (byte)num2;
					num = ((b != b2) ? 23 : 9);
					break;
				case 12:
				{
					Check_bTurnStart? obj = value;
					if (obj == null)
					{
						check_bTurnStart = obj;
						num = 16;
					}
					else
					{
						check_bTurnStart = obj;
						num = 28;
					}
					break;
				}
				case 28:
					{
						((Task)(check_bTurnStart)).OnAfterDeserialize();
						return;
					}
					IL_0371:
					num = 10;
					break;
					IL_0288:
					num = 12;
					break;
					IL_0365:
					num = 20;
					break;
					IL_0093:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 24);
						break;
					}
					goto IL_01f8;
					IL_009e:
					num = 19;
					break;
					IL_01f8:
					num = 22;
					break;
					IL_03f5:
					num = 27;
					break;
				}
			}
		}
	}
}
