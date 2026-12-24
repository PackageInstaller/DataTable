namespace VGame.UniScript.Impl
{
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetAnchorLineMaxDis : SimpleTask, IMemoryPackable<AT_SetAnchorLineMaxDis>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetAnchorLineMaxDisFormatter : MemoryPackFormatter<AT_SetAnchorLineMaxDis>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetAnchorLineMaxDis value)
			{
				AT_SetAnchorLineMaxDis.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetAnchorLineMaxDis value)
			{
				AT_SetAnchorLineMaxDis.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("md")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public FP dis;

		static AT_SetAnchorLineMaxDis()
		{
			AT_SetAnchorLineMaxDis.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2292_default;
			__obf_state_2292_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetAnchorLineMaxDis>())
				{
					goto __obf_state_2292_0;
				}
				goto IL_004d;
			__obf_state_2292_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetAnchorLineMaxDis[]>)(new ArrayFormatter<AT_SetAnchorLineMaxDis>()));
				return;
			__obf_state_2292_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetAnchorLineMaxDis>)(new AT_SetAnchorLineMaxDisFormatter()));
				goto IL_004d;
			__obf_state_2292_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetAnchorLineMaxDis[]>())
					{
						goto __obf_state_2292_1;
					}
					return;
				}
			IL_004d:
				goto __obf_state_2292_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetAnchorLineMaxDis? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.dis);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetAnchorLineMaxDis? value)
		{
			int num = 20;
			bool isUserDisabled = default;
			FP fP = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			AT_SetAnchorLineMaxDis aT_SetAnchorLineMaxDis = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					value._isUserDisabled = isUserDisabled;
					value.dis = fP;
					goto IL_03b9;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
					}
					goto IL_0194;
				case 13:
					isUserDisabled = value._isUserDisabled;
					fP = value.dis;
					goto IL_03dd;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetAnchorLineMaxDis)), ((b2)), ((b)));
					goto IL_03b9;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_0194;
				case 4:
					isUserDisabled = value._isUserDisabled;
					fP = value.dis;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_028d;
				case 17:
					value.dis = fP;
					goto IL_03b9;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_016f;
				case 6:
					if (value != null)
					{
						goto IL_028d;
					}
					goto IL_02d8;
				case 10:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_03b9;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0194;
				case 27:
					num = ((value == null) ? 15 : 4);
					break;
				case 26:
					b2 = (byte)num2;
					num = ((b == b2) ? 27 : 19);
					break;
				case 3:
					isUserDisabled = (byte)(0) != 0;
					fP = default;
					goto IL_03dd;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					_ = 2;
					goto IL_0194;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_016f;
				case 19:
					num = ((b > b2) ? 25 : 24);
					break;
				case 14:
					value = new AT_SetAnchorLineMaxDis();
					num = ((!MemoryPackSerializer.release) ? 21 : 28);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 23;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 26;
					break;
				case 2:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_03b9;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, FP>(out isUserDisabled, out fP);
					goto IL_02d8;
				case 23:
					value = null;
					goto IL_03b9;
				case 16:
					value.dis = fP;
					goto IL_03b9;
				case 12:
					return;
				case 28:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0407;
				case 9:
				{
					AT_SetAnchorLineMaxDis? obj = value;
					if (obj == null)
					{
						aT_SetAnchorLineMaxDis = obj;
						num = 12;
					}
					else
					{
						aT_SetAnchorLineMaxDis = obj;
						num = 7;
					}
					break;
				}
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_0407;
				case 24:
					num = ((value != null) ? 13 : 3);
					break;
				case 7:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetAnchorLineMaxDis)).OnAfterDeserialize();
						return;
					}
					IL_03dd:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 11);
						break;
					}
					goto IL_0194;
					IL_0194:
					num = 6;
					break;
					IL_0407:
					num = 10;
					break;
					IL_03b9:
					num = 9;
					break;
					IL_016f:
					num = 2;
					break;
					IL_02d8:
					num = 14;
					break;
					IL_028d:
					num = 5;
					break;
				}
			}
		}
	}
}
