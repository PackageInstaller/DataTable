namespace VGame.UniScript.Impl
{
	[Name("暂停对象", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class AT_PauseUnit : SimpleTask, IMemoryPackable<AT_PauseUnit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_PauseUnitFormatter : MemoryPackFormatter<AT_PauseUnit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PauseUnit value)
			{
				AT_PauseUnit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PauseUnit value)
			{
				AT_PauseUnit.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("pause")]
		[MemoryPackOrder(0)]
		public bool pause;

		[fsSerializeAs("pauseSelf")]
		[MemoryPackOrder(1)]
		public bool pauseOpponent;

		static AT_PauseUnit()
		{
			AT_PauseUnit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2287_default;
			__obf_state_2287_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PauseUnit[]>)(new ArrayFormatter<AT_PauseUnit>()));
				return;
			__obf_state_2287_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PauseUnit>)(new AT_PauseUnitFormatter()));
				goto IL_006c;
			__obf_state_2287_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PauseUnit[]>())
				{
					goto __obf_state_2287_1;
				}
				return;
			__obf_state_2287_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_PauseUnit>())
					{
						goto __obf_state_2287_3;
					}
					goto IL_006c;
				}
			IL_006c:
				goto __obf_state_2287_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PauseUnit? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.pause, in value.pauseOpponent);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PauseUnit? value)
		{
			int num = 30;
			bool isUserDisabled = default;
			byte b = default;
			bool flag = default;
			bool flag2 = default;
			byte b2 = default;
			AT_PauseUnit aT_PauseUnit = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_04ca;
				case 6:
					return;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_02e4;
				case 26:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0463;
				case 24:
					value = null;
					goto IL_0395;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_04ca;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_04ca;
				case 10:
					value.pause = flag;
					goto IL_035c;
				case 4:
					isUserDisabled = value._isUserDisabled;
					flag = value.pause;
					flag2 = value.pauseOpponent;
					goto IL_03c3;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PauseUnit)), ((b2)), ((b)));
					goto IL_0395;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 3)
					{
					}
					goto IL_04ca;
				case 0:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0395;
				case 22:
					isUserDisabled = value._isUserDisabled;
					flag = value.pause;
					flag2 = value.pauseOpponent;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_02fc;
				case 29:
					value = new AT_PauseUnit();
					num = ((!MemoryPackSerializer.release) ? 26 : 23);
					break;
				case 3:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					goto IL_03c3;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					_ = 3;
					goto IL_04ca;
				case 31:
					value.pauseOpponent = flag2;
					goto IL_0395;
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.pause = flag;
					value.pauseOpponent = flag2;
					goto IL_0395;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_0463;
				case 28:
					num = ((b <= b2) ? 15 : 27);
					break;
				case 13:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_035c;
				case 7:
					if (value != null)
					{
						goto IL_02fc;
					}
					goto IL_03ec;
				case 1:
					value.pauseOpponent = flag2;
					goto IL_0395;
				case 34:
				{
					AT_PauseUnit? obj = value;
					if (obj == null)
					{
						aT_PauseUnit = obj;
						num = 6;
					}
					else
					{
						aT_PauseUnit = obj;
						num = 9;
					}
					break;
				}
				case 18:
					b2 = (byte)num2;
					num = ((b == b2) ? 12 : 28);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_04ca;
				case 2:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_020e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 18;
					}
					else
					{
						num = 24;
					}
					break;
				case 12:
					num = ((value != null) ? 22 : 14);
					break;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_02e4;
				case 11:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0395;
				case 15:
					num = ((value == null) ? 3 : 4);
					break;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out isUserDisabled, out flag, out flag2);
					goto IL_03ec;
				case 33:
					value.pause = flag;
					goto IL_020e;
				case 9:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PauseUnit)).OnAfterDeserialize();
						return;
					}
					IL_0395:
					num = 34;
					break;
					IL_02fc:
					num = 19;
					break;
					IL_03c3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 25 : 17);
						break;
					}
					goto IL_04ca;
					IL_04ca:
					num = 7;
					break;
					IL_020e:
					num = 0;
					break;
					IL_0463:
					num = 2;
					break;
					IL_035c:
					num = 11;
					break;
					IL_03ec:
					num = 29;
					break;
					IL_02e4:
					num = 13;
					break;
				}
			}
		}
	}
}
