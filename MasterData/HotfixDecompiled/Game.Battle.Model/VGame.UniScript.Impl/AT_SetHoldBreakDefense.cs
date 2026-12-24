namespace VGame.UniScript.Impl
{
	[Name("设置是否阻断破防_死亡", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetHoldBreakDefense : SimpleTask, IMemoryPackable<AT_SetHoldBreakDefense>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetHoldBreakDefenseFormatter : MemoryPackFormatter<AT_SetHoldBreakDefense>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetHoldBreakDefense value)
			{
				AT_SetHoldBreakDefense.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetHoldBreakDefense value)
			{
				AT_SetHoldBreakDefense.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[MemoryPackOrder(0)]
		public bool bValue;

		[fsSerializeAs("s")]
		[MemoryPackOrder(1)]
		public bool bSettlement;

		[fsSerializeAs("be")]
		[MemoryPackOrder(2)]
		public bool bEnemy;

		static AT_SetHoldBreakDefense()
		{
			AT_SetHoldBreakDefense.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2299_default;
			__obf_state_2299_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetHoldBreakDefense>)(new AT_SetHoldBreakDefenseFormatter()));
				goto IL_0074;
			__obf_state_2299_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetHoldBreakDefense[]>)(new ArrayFormatter<AT_SetHoldBreakDefense>()));
				return;
			__obf_state_2299_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetHoldBreakDefense>())
				{
					goto __obf_state_2299_3;
				}
				goto IL_0074;
			__obf_state_2299_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetHoldBreakDefense[]>())
					{
						goto __obf_state_2299_1;
					}
					return;
				}
			IL_0074:
				goto __obf_state_2299_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetHoldBreakDefense? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bValue, in value.bSettlement, in value.bEnemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetHoldBreakDefense? value)
		{
			int num = 30;
			byte b = default;
			bool isUserDisabled = default;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
			byte b2 = default;
			int num3 = default;
			AT_SetHoldBreakDefense aT_SetHoldBreakDefense = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0209;
				case 33:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0276;
				case 11:
					isUserDisabled = value._isUserDisabled;
					flag = value.bValue;
					flag2 = value.bSettlement;
					flag3 = value.bEnemy;
					goto IL_03c6;
				case 37:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_02d9;
				case 38:
					value = new AT_SetHoldBreakDefense();
					num = (MemoryPackSerializer.release ? 15 : 40);
					break;
				case 40:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_015f;
				case 14:
					value.bEnemy = flag3;
					goto IL_0276;
				case 27:
					value = null;
					goto IL_0276;
				case 16:
					value.bSettlement = flag2;
					goto IL_01ee;
				case 3:
					b2 = (byte)num3;
					num = ((b == b2) ? 4 : 22);
					break;
				case 2:
					value.bEnemy = flag3;
					goto IL_0276;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					_ = 4;
					goto IL_035e;
				case 41:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0276;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 35;
						break;
					}
					goto IL_035e;
				case 34:
					value.bValue = flag;
					goto IL_064b;
				case 22:
					num = ((b > b2) ? 42 : 26);
					break;
				case 29:
					value.bValue = flag;
					goto IL_02d9;
				case 36:
					value.bSettlement = flag2;
					goto IL_02a1;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_035e;
				case 8:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_02a1;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_0209;
				case 39:
				{
					AT_SetHoldBreakDefense? obj = value;
					if (obj == null)
					{
						aT_SetHoldBreakDefense = obj;
						num = 7;
					}
					else
					{
						aT_SetHoldBreakDefense = obj;
						num = 31;
					}
					break;
				}
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_035e;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetHoldBreakDefense)), ((b2)), ((b)));
					goto IL_0276;
				case 21:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_01ee;
				case 13:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_03c6;
				case 7:
					return;
				case 19:
					num2 = 4;
					goto IL_069a;
				case 23:
					value._isUserDisabled = isUserDisabled;
					value.bValue = flag;
					value.bSettlement = flag2;
					value.bEnemy = flag3;
					goto IL_0276;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_035e;
				case 32:
					if (value != null)
					{
						goto IL_02fe;
					}
					goto IL_0352;
				case 4:
					num = ((value != null) ? 5 : 17);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, bool>(out isUserDisabled, out flag, out flag2, out flag3);
					goto IL_0352;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_035e;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_035e;
				case 26:
					num = ((value == null) ? 13 : 11);
					break;
				case 5:
					isUserDisabled = value._isUserDisabled;
					flag = value.bValue;
					flag2 = value.bSettlement;
					flag3 = value.bEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					goto IL_02fe;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 12 : 19);
					}
					else
					{
						num = 27;
					}
					break;
				case 28:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_064b;
				case 12:
					num2 = 4;
					goto IL_069a;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_015f;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_035e;
				case 31:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetHoldBreakDefense)).OnAfterDeserialize();
						return;
					}
					IL_02d9:
					num = 21;
					break;
					IL_03c6:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 0);
						break;
					}
					goto IL_035e;
					IL_0209:
					num = 37;
					break;
					IL_01ee:
					num = 41;
					break;
					IL_02fe:
					num = 23;
					break;
					IL_0352:
					num = 38;
					break;
					IL_069a:
					num3 = num2;
					num = 3;
					break;
					IL_0276:
					num = 39;
					break;
					IL_015f:
					num = 28;
					break;
					IL_035e:
					num = 32;
					break;
					IL_02a1:
					num = 33;
					break;
					IL_064b:
					num = 8;
					break;
				}
			}
		}
	}
}
