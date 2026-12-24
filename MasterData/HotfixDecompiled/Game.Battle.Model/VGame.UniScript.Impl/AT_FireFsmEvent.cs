namespace VGame.UniScript.Impl
{
	[Name("发送状态机事件", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_FireFsmEvent : SimpleTask, IMemoryPackable<AT_FireFsmEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_FireFsmEventFormatter : MemoryPackFormatter<AT_FireFsmEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FireFsmEvent value)
			{
				AT_FireFsmEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_FireFsmEvent value)
			{
				AT_FireFsmEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("evt")]
		[MemoryPackOrder(0)]
		public string eventName;

		[fsSerializeAs("isee")]
		[MemoryPackOrder(1)]
		public bool isEnemyEvent;

		static AT_FireFsmEvent()
		{
			AT_FireFsmEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2273_default;
			__obf_state_2273_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_FireFsmEvent>())
				{
					goto __obf_state_2273_1;
				}
				goto IL_005b;
			__obf_state_2273_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_FireFsmEvent[]>())
				{
					goto __obf_state_2273_3;
				}
				return;
			__obf_state_2273_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FireFsmEvent[]>)(new ArrayFormatter<AT_FireFsmEvent>()));
				return;
			__obf_state_2273_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FireFsmEvent>)(new AT_FireFsmEventFormatter()));
					goto IL_005b;
				}
			IL_005b:
				goto __obf_state_2273_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FireFsmEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.eventName);
			writer.WriteUnmanaged(in value.isEnemyEvent);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_FireFsmEvent? value)
		{
			int num = 32;
			byte b = default;
			byte b2 = default;
			bool flag = default;
			bool isUserDisabled = default;
			string text = default;
			int num2 = default;
			AT_FireFsmEvent aT_FireFsmEvent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0483;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_FireFsmEvent)), ((b2)), ((b)));
					goto IL_0483;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
					}
					goto IL_0139;
				case 18:
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_03da;
				case 31:
					value.isEnemyEvent = flag;
					goto IL_0483;
				case 3:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0139;
				case 21:
					if (value == null)
					{
						goto IL_03da;
					}
					goto IL_041c;
				case 34:
					isUserDisabled = value._isUserDisabled;
					text = value.eventName;
					flag = value.isEnemyEvent;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_041c;
				case 33:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_04cd;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_0139;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_04e1;
				case 30:
					value = null;
					goto IL_0483;
				case 17:
					isUserDisabled = value._isUserDisabled;
					text = value.eventName;
					flag = value.isEnemyEvent;
					goto IL_04cd;
				case 8:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_04e1;
				case 9:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0410;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 30;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 23;
					break;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_0139;
				case 12:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_04ed;
				case 7:
					value.eventName = text;
					goto IL_0399;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_0139;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 3;
					goto IL_0139;
				case 23:
					b2 = (byte)num2;
					num = ((b != b2) ? 2 : 25);
					break;
				case 11:
					value.eventName = text;
					goto IL_0410;
				case 4:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0483;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.eventName = text;
					value.isEnemyEvent = flag;
					goto IL_0483;
				case 20:
				{
					AT_FireFsmEvent? obj = value;
					if (obj == null)
					{
						aT_FireFsmEvent = obj;
						num = 18;
					}
					else
					{
						aT_FireFsmEvent = obj;
						num = 22;
					}
					break;
				}
				case 28:
					num = ((value == null) ? 33 : 17);
					break;
				case 16:
					value = new AT_FireFsmEvent();
					num = (MemoryPackSerializer.release ? 8 : 12);
					break;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_04ed;
				case 14:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0399;
				case 25:
					num = ((value == null) ? 13 : 34);
					break;
				case 2:
					num = ((b > b2) ? 24 : 28);
					break;
				case 10:
					value.isEnemyEvent = flag;
					goto IL_0483;
				case 22:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_FireFsmEvent)).OnAfterDeserialize();
						return;
					}
					IL_0410:
					num = 4;
					break;
					IL_03da:
					num = 16;
					break;
					IL_04e1:
					num = 14;
					break;
					IL_04cd:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 29);
						break;
					}
					goto IL_0139;
					IL_0139:
					num = 21;
					break;
					IL_0399:
					num = 5;
					break;
					IL_04ed:
					num = 9;
					break;
					IL_041c:
					num = 0;
					break;
					IL_0483:
					num = 20;
					break;
				}
			}
		}
	}
}
