namespace VGame.UniScript.Impl
{
	[Name("设置一次性换人补正", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetForceChange : SimpleTask, IMemoryPackable<AT_SetForceChange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetForceChangeFormatter : MemoryPackFormatter<AT_SetForceChange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetForceChange value)
			{
				AT_SetForceChange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetForceChange value)
			{
				AT_SetForceChange.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("changeCorrection")]
		[MemoryPackOrder(0)]
		public FP changeCorrection;

		static AT_SetForceChange()
		{
			AT_SetForceChange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2297_default;
			__obf_state_2297_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetForceChange[]>())
				{
					goto __obf_state_2297_1;
				}
				return;
			__obf_state_2297_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetForceChange>())
				{
					goto __obf_state_2297_2;
				}
				goto IL_002c;
			__obf_state_2297_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetForceChange[]>)(new ArrayFormatter<AT_SetForceChange>()));
				return;
			__obf_state_2297_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetForceChange>)(new AT_SetForceChangeFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_2297_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetForceChange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.changeCorrection);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetForceChange? value)
		{
			int num = 24;
			FP fP = default;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			int num2 = default;
			AT_SetForceChange aT_SetForceChange = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
					}
					goto IL_01bf;
				case 7:
					value = new AT_SetForceChange();
					num = ((!MemoryPackSerializer.release) ? 5 : 4);
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					_ = 2;
					goto IL_01bf;
				case 8:
					value.changeCorrection = fP;
					goto IL_0353;
				case 11:
					num = ((value != null) ? 16 : 27);
					break;
				case 15:
					num = ((b <= b2) ? 11 : 10);
					break;
				case 23:
					num = ((value == null) ? 21 : 1);
					break;
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_0322;
				case 6:
					b2 = (byte)num2;
					num = ((b != b2) ? 15 : 23);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 6;
					}
					else
					{
						num = 18;
					}
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_01bf;
				case 16:
					isUserDisabled = value._isUserDisabled;
					fP = value.changeCorrection;
					goto IL_01ee;
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.changeCorrection = fP;
					goto IL_0353;
				case 14:
				{
					AT_SetForceChange? obj = value;
					if (obj == null)
					{
						aT_SetForceChange = obj;
						num = 0;
					}
					else
					{
						aT_SetForceChange = obj;
						num = 12;
					}
					break;
				}
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, FP>(out isUserDisabled, out fP);
					goto IL_029c;
				case 18:
					value = null;
					goto IL_0353;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_019a;
				case 0:
					return;
				case 27:
					isUserDisabled = (byte)(0) != 0;
					fP = default;
					goto IL_01ee;
				case 3:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0353;
				case 25:
					value.changeCorrection = fP;
					goto IL_0353;
				case 13:
					if (value != null)
					{
						goto IL_0182;
					}
					goto IL_029c;
				case 4:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0322;
				case 2:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0353;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetForceChange)), ((b2)), ((b)));
					goto IL_0353;
				case 5:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_019a;
				case 1:
					isUserDisabled = value._isUserDisabled;
					fP = value.changeCorrection;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_0182;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_01bf;
				case 12:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetForceChange)).OnAfterDeserialize();
						return;
					}
					IL_0182:
					num = 19;
					break;
					IL_019a:
					num = 2;
					break;
					IL_029c:
					num = 7;
					break;
					IL_01bf:
					num = 13;
					break;
					IL_01ee:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 17 : 9);
						break;
					}
					goto IL_01bf;
					IL_0322:
					num = 3;
					break;
					IL_0353:
					num = 14;
					break;
				}
			}
		}
	}
}
