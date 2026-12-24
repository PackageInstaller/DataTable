namespace VGame.UniScript.Impl
{
	[Name("设置Y坐标", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetPositionY : SimpleTask, IMemoryPackable<AT_SetPositionY>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetPositionYFormatter : MemoryPackFormatter<AT_SetPositionY>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPositionY value)
			{
				AT_SetPositionY.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetPositionY value)
			{
				AT_SetPositionY.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("y")]
		[MemoryPackOrder(0)]
		public FP y;

		static AT_SetPositionY()
		{
			AT_SetPositionY.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2302_default;
			__obf_state_2302_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPositionY>())
				{
					goto __obf_state_2302_1;
				}
				goto IL_004d;
			__obf_state_2302_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPositionY>)(new AT_SetPositionYFormatter()));
				goto IL_004d;
			__obf_state_2302_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPositionY[]>)(new ArrayFormatter<AT_SetPositionY>()));
				return;
			__obf_state_2302_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPositionY[]>())
					{
						goto __obf_state_2302_3;
					}
					return;
				}
			IL_004d:
				goto __obf_state_2302_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPositionY? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.y);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetPositionY? value)
		{
			int num = 1;
			byte b = default;
			bool isUserDisabled = default;
			FP fP = default;
			byte b2 = default;
			int num2 = default;
			AT_SetPositionY aT_SetPositionY = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_03e9;
				case 13:
					isUserDisabled = (byte)(0) != 0;
					fP = default;
					goto IL_0268;
				case 0:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_010a;
				case 27:
					b2 = (byte)num2;
					num = ((b != b2) ? 24 : 9);
					break;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_024c;
				case 10:
					value = new AT_SetPositionY();
					num = ((!MemoryPackSerializer.release) ? 15 : 22);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_01eb;
				case 14:
				{
					AT_SetPositionY? obj = value;
					if (obj == null)
					{
						aT_SetPositionY = obj;
						num = 17;
					}
					else
					{
						aT_SetPositionY = obj;
						num = 4;
					}
					break;
				}
				case 19:
					if (value != null)
					{
						goto IL_01c4;
					}
					goto IL_028b;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetPositionY)), ((b2)), ((b)));
					goto IL_010a;
				case 5:
					isUserDisabled = value._isUserDisabled;
					fP = value.y;
					goto IL_0268;
				case 17:
					return;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_024c;
				case 23:
					num = ((value == null) ? 13 : 5);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 27;
					}
					else
					{
						num = 8;
					}
					break;
				case 2:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_010a;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, FP>(out isUserDisabled, out fP);
					goto IL_028b;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
					}
					goto IL_01eb;
				case 18:
					value.y = fP;
					goto IL_010a;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					_ = 2;
					goto IL_01eb;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_01eb;
				case 8:
					value = null;
					goto IL_010a;
				case 24:
					num = ((b > b2) ? 7 : 23);
					break;
				case 6:
					value.y = fP;
					goto IL_010a;
				case 16:
					isUserDisabled = value._isUserDisabled;
					fP = value.y;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_01c4;
				case 25:
					value._isUserDisabled = isUserDisabled;
					value.y = fP;
					goto IL_010a;
				case 9:
					num = ((value != null) ? 16 : 28);
					break;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_03e9;
				case 4:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetPositionY)).OnAfterDeserialize();
						return;
					}
					IL_03e9:
					num = 0;
					break;
					IL_010a:
					num = 14;
					break;
					IL_0268:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 21);
						break;
					}
					goto IL_01eb;
					IL_024c:
					num = 2;
					break;
					IL_01eb:
					num = 19;
					break;
					IL_01c4:
					num = 25;
					break;
					IL_028b:
					num = 10;
					break;
				}
			}
		}
	}
}
