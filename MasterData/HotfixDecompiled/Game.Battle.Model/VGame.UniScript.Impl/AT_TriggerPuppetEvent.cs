namespace VGame.UniScript.Impl
{
	[Name("触发傀儡事件", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_TriggerPuppetEvent : SimpleTask, IMemoryPackable<AT_TriggerPuppetEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_TriggerPuppetEventFormatter : MemoryPackFormatter<AT_TriggerPuppetEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_TriggerPuppetEvent value)
			{
				AT_TriggerPuppetEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_TriggerPuppetEvent value)
			{
				AT_TriggerPuppetEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("es")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public string eventStr;

		static AT_TriggerPuppetEvent()
		{
			AT_TriggerPuppetEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2313_default;
			__obf_state_2313_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_TriggerPuppetEvent>())
				{
					goto __obf_state_2313_1;
				}
				goto IL_0064;
			__obf_state_2313_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_TriggerPuppetEvent[]>)(new ArrayFormatter<AT_TriggerPuppetEvent>()));
				return;
			__obf_state_2313_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_TriggerPuppetEvent[]>())
				{
					goto __obf_state_2313_3;
				}
				return;
			__obf_state_2313_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_TriggerPuppetEvent>)(new AT_TriggerPuppetEventFormatter()));
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_2313_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_TriggerPuppetEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.eventStr);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_TriggerPuppetEvent? value)
		{
			int num = 2;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			AT_TriggerPuppetEvent aT_TriggerPuppetEvent = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					goto IL_01aa;
				case 10:
					value.eventStr = text;
					goto IL_028a;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 25;
						break;
					}
					goto IL_0408;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
					}
					goto IL_02a7;
				case 9:
					b = (byte)num2;
					num = ((b2 == b) ? 6 : 7);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 21;
						break;
					}
					goto IL_02a7;
				case 11:
					value.eventStr = text;
					goto IL_028a;
				case 0:
					if (2 <= b2)
					{
						num = 10;
						break;
					}
					goto IL_028a;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_0408;
				case 7:
					num = ((b2 > b) ? 24 : 4);
					break;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_0176;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 23;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 9;
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 20;
						break;
					}
					goto IL_02a7;
				case 19:
					if ((1) <= b2)
					{
						num = 1;
						break;
					}
					goto IL_0176;
				case 28:
					if (2 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_028a;
				case 6:
					num = ((value == null) ? 16 : 22);
					break;
				case 23:
					value = null;
					goto IL_028a;
				case 14:
				{
					AT_TriggerPuppetEvent? obj = value;
					if (obj == null)
					{
						aT_TriggerPuppetEvent = obj;
						num = 5;
					}
					else
					{
						aT_TriggerPuppetEvent = obj;
						num = 13;
					}
					break;
				}
				case 4:
					num = ((value != null) ? 12 : 17);
					break;
				case 8:
					if (value == null)
					{
						goto IL_00b2;
					}
					goto IL_02b3;
				case 15:
					value._isUserDisabled = isUserDisabled;
					value.eventStr = text;
					goto IL_028a;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 2;
					goto IL_02a7;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_TriggerPuppetEvent)), ((b)), ((b2)));
					goto IL_028a;
				case 12:
					isUserDisabled = value._isUserDisabled;
					text = value.eventStr;
					goto IL_01aa;
				case 3:
					value = new AT_TriggerPuppetEvent();
					num = ((!MemoryPackSerializer.release) ? 19 : 18);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_00b2;
				case 22:
					isUserDisabled = value._isUserDisabled;
					text = value.eventStr;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_02b3;
				case 5:
					return;
				case 13:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_TriggerPuppetEvent)).OnAfterDeserialize();
						return;
					}
					IL_0176:
					num = 28;
					break;
					IL_02b3:
					num = 15;
					break;
					IL_00b2:
					num = 3;
					break;
					IL_02a7:
					num = 8;
					break;
					IL_0408:
					num = 0;
					break;
					IL_028a:
					num = 14;
					break;
					IL_01aa:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 27 : 26);
						break;
					}
					goto IL_02a7;
				}
			}
		}
	}
}
