namespace VGame.UniScript.Impl
{
	[Name("恢复法力值", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_DefaultRecoerMana : SimpleTask, IMemoryPackable<AT_DefaultRecoerMana>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_DefaultRecoerManaFormatter : MemoryPackFormatter<AT_DefaultRecoerMana>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DefaultRecoerMana value)
			{
				AT_DefaultRecoerMana.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_DefaultRecoerMana value)
			{
				AT_DefaultRecoerMana.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bo")]
		[MemoryPackOrder(0)]
		public bool bOverride;

		[fsSerializeAs("on")]
		[MemoryPackOrder(0)]
		public FP overrideNum = (FP)(0);

		static AT_DefaultRecoerMana()
		{
			AT_DefaultRecoerMana.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2269_default;
			__obf_state_2269_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_DefaultRecoerMana>())
				{
					goto __obf_state_2269_1;
				}
				goto IL_0026;
			__obf_state_2269_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DefaultRecoerMana>)(new AT_DefaultRecoerManaFormatter()));
				goto IL_0026;
			__obf_state_2269_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_DefaultRecoerMana[]>())
				{
					goto __obf_state_2269_3;
				}
				return;
			__obf_state_2269_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DefaultRecoerMana[]>)(new ArrayFormatter<AT_DefaultRecoerMana>()));
					return;
				}
			IL_0026:
				goto __obf_state_2269_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DefaultRecoerMana? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bOverride, in value.overrideNum);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_DefaultRecoerMana? value)
		{
			int num = 0;
			FP fP = default;
			bool isUserDisabled = default;
			byte b = default;
			bool flag = default;
			byte b2 = default;
			AT_DefaultRecoerMana aT_DefaultRecoerMana = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					return;
				case 5:
					value.overrideNum = fP;
					goto IL_02c0;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					_ = 3;
					goto IL_02b4;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_02b4;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0376;
				case 6:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_02d8;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_02b4;
				case 10:
					value.bOverride = flag;
					goto IL_02d8;
				case 2:
					value.bOverride = flag;
					goto IL_0117;
				case 25:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_01b7;
				case 15:
					value._isUserDisabled = isUserDisabled;
					goto IL_01b7;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_DefaultRecoerMana)), ((b2)), ((b)));
					goto IL_02c0;
				case 20:
					value.overrideNum = fP;
					goto IL_02c0;
				case 8:
					isUserDisabled = value._isUserDisabled;
					flag = value.bOverride;
					fP = value.overrideNum;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_0394;
				case 16:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_02c0;
				case 12:
					if (value == null)
					{
						goto IL_0187;
					}
					goto IL_0394;
				case 3:
				{
					AT_DefaultRecoerMana? obj = value;
					if (obj == null)
					{
						aT_DefaultRecoerMana = obj;
						num = 29;
					}
					else
					{
						aT_DefaultRecoerMana = obj;
						num = 17;
					}
					break;
				}
				case 33:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_02c0;
				case 31:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0117;
				case 14:
					value = new AT_DefaultRecoerMana();
					num = ((!MemoryPackSerializer.release) ? 26 : 25);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 9;
					}
					else
					{
						num = 18;
					}
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 3)
					{
					}
					goto IL_02b4;
				case 28:
					num = ((value == null) ? 22 : 8);
					break;
				case 27:
					value._isUserDisabled = isUserDisabled;
					value.bOverride = flag;
					value.overrideNum = fP;
					goto IL_02c0;
				case 4:
					num = ((b <= b2) ? 7 : 32);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_02b4;
				case 9:
					b2 = (byte)num2;
					num = ((b == b2) ? 28 : 4);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_02b4;
				case 7:
					num = ((value != null) ? 1 : 13);
					break;
				case 13:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					fP = default;
					goto IL_01a0;
				case 26:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0376;
				case 18:
					value = null;
					goto IL_02c0;
				case 1:
					isUserDisabled = value._isUserDisabled;
					flag = value.bOverride;
					fP = value.overrideNum;
					goto IL_01a0;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, FP>(out isUserDisabled, out flag, out fP);
					goto IL_0187;
				case 17:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_DefaultRecoerMana)).OnAfterDeserialize();
						return;
					}
					IL_0376:
					num = 31;
					break;
					IL_01a0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 30);
						break;
					}
					goto IL_02b4;
					IL_0187:
					num = 14;
					break;
					IL_02c0:
					num = 3;
					break;
					IL_0394:
					num = 27;
					break;
					IL_01b7:
					num = 6;
					break;
					IL_0117:
					num = 16;
					break;
					IL_02b4:
					num = 12;
					break;
					IL_02d8:
					num = 33;
					break;
				}
			}
		}
	}
}
