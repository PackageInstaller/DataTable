namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("战斗结算表演开始", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_BattleSettlePerformanceStart : SimpleTask, IMemoryPackable<AT_BattleSettlePerformanceStart>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_BattleSettlePerformanceStartFormatter : MemoryPackFormatter<AT_BattleSettlePerformanceStart>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSettlePerformanceStart value)
			{
				AT_BattleSettlePerformanceStart.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_BattleSettlePerformanceStart value)
			{
				AT_BattleSettlePerformanceStart.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bBrutal")]
		[MemoryPackOrder(0)]
		public bool bBrutal;

		static AT_BattleSettlePerformanceStart()
		{
			AT_BattleSettlePerformanceStart.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_714_default;
			__obf_state_714_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSettlePerformanceStart>())
				{
					goto __obf_state_714_2;
				}
				goto IL_0045;
			__obf_state_714_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSettlePerformanceStart>)(new AT_BattleSettlePerformanceStartFormatter()));
				goto IL_0045;
			__obf_state_714_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSettlePerformanceStart[]>())
				{
					goto __obf_state_714_1;
				}
				return;
			__obf_state_714_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSettlePerformanceStart[]>)(new ArrayFormatter<AT_BattleSettlePerformanceStart>()));
					return;
				}
			IL_0045:
				goto __obf_state_714_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSettlePerformanceStart? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bBrutal);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_BattleSettlePerformanceStart? value)
		{
			int num = 25;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			AT_BattleSettlePerformanceStart aT_BattleSettlePerformanceStart = default;
			byte b2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 23;
					}
					else
					{
						num = 21;
					}
					break;
				case 12:
					return;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_0358;
				case 2:
					num = ((value == null) ? 0 : 7);
					break;
				case 19:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0358;
				case 13:
				{
					AT_BattleSettlePerformanceStart? obj = value;
					if (obj == null)
					{
						aT_BattleSettlePerformanceStart = obj;
						num = 12;
					}
					else
					{
						aT_BattleSettlePerformanceStart = obj;
						num = 28;
					}
					break;
				}
				case 23:
					b2 = (byte)num2;
					num = ((b == b2) ? 2 : 10);
					break;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_039e;
				case 11:
					value.bBrutal = flag;
					goto IL_018f;
				case 16:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_01a5;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
					}
					goto IL_00a8;
				case 4:
					isUserDisabled = value._isUserDisabled;
					flag = value.bBrutal;
					goto IL_01a5;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_00a8;
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.bBrutal = flag;
					goto IL_018f;
				case 8:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_018f;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_00a8;
				case 27:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_018f;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_BattleSettlePerformanceStart)), ((b2)), ((b)));
					goto IL_018f;
				case 24:
					value.bBrutal = flag;
					goto IL_018f;
				case 5:
					num = ((value == null) ? 16 : 4);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_00d9;
				case 10:
					num = ((b > b2) ? 1 : 5);
					break;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_039e;
				case 22:
					value = new AT_BattleSettlePerformanceStart();
					num = ((!MemoryPackSerializer.release) ? 15 : 19);
					break;
				case 21:
					value = null;
					goto IL_018f;
				case 18:
					if (value == null)
					{
						goto IL_00d9;
					}
					goto IL_0276;
				case 7:
					isUserDisabled = value._isUserDisabled;
					flag = value.bBrutal;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_0276;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 2;
					goto IL_00a8;
				case 28:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_BattleSettlePerformanceStart)).OnAfterDeserialize();
						return;
					}
					IL_0276:
					num = 3;
					break;
					IL_00a8:
					num = 18;
					break;
					IL_018f:
					num = 13;
					break;
					IL_00d9:
					num = 22;
					break;
					IL_039e:
					num = 27;
					break;
					IL_01a5:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 14);
						break;
					}
					goto IL_00a8;
					IL_0358:
					num = 8;
					break;
				}
			}
		}
	}
}
