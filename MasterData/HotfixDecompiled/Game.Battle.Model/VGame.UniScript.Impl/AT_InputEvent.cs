namespace VGame.UniScript.Impl
{
	[Name("输入事件", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_InputEvent : SimpleTask, IMemoryPackable<AT_InputEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_InputEventFormatter : MemoryPackFormatter<AT_InputEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InputEvent value)
			{
				AT_InputEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_InputEvent value)
			{
				AT_InputEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("e")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public string eventStr;

		static AT_InputEvent()
		{
			AT_InputEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_InputEvent[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InputEvent[]>)(new ArrayFormatter<AT_InputEvent>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_InputEvent>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InputEvent>)(new AT_InputEventFormatter()));
					break;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InputEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_InputEvent? value)
		{
			int num = 6;
			bool isUserDisabled = default;
			byte b = default;
			AT_InputEvent aT_InputEvent = default;
			byte b2 = default;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					goto IL_02d8;
				case 5:
					value = new AT_InputEvent();
					num = ((!MemoryPackSerializer.release) ? 12 : 11);
					break;
				case 24:
					value._isUserDisabled = isUserDisabled;
					value.eventStr = text;
					goto IL_010b;
				case 4:
					num = ((value == null) ? 25 : 26);
					break;
				case 28:
					return;
				case 18:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_010b;
				case 8:
					value.eventStr = text;
					goto IL_010b;
				case 14:
				{
					AT_InputEvent? obj = value;
					if (obj == null)
					{
						aT_InputEvent = obj;
						num = 28;
					}
					else
					{
						aT_InputEvent = obj;
						num = 3;
					}
					break;
				}
				case 1:
					num = ((b <= b2) ? 2 : 20);
					break;
				case 27:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_010b;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0318;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_00f5;
				case 10:
					b2 = (byte)num2;
					num = ((b == b2) ? 4 : 1);
					break;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_InputEvent)), ((b2)), ((b)));
					goto IL_010b;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 2;
					goto IL_00f5;
				case 23:
					isUserDisabled = value._isUserDisabled;
					text = value.eventStr;
					goto IL_02d8;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
					}
					goto IL_00f5;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_0117;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 10;
					}
					else
					{
						num = 21;
					}
					break;
				case 15:
					if (value != null)
					{
						goto IL_01a5;
					}
					goto IL_0318;
				case 21:
					value = null;
					goto IL_010b;
				case 22:
					value.eventStr = text;
					goto IL_010b;
				case 11:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0117;
				case 2:
					num = ((value == null) ? 7 : 23);
					break;
				case 26:
					isUserDisabled = value._isUserDisabled;
					text = value.eventStr;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_01a5;
				case 13:
					value._isUserDisabled = isUserDisabled;
					goto IL_009a;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_00f5;
				case 12:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_009a;
				case 3:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_InputEvent)).OnAfterDeserialize();
						return;
					}
					IL_0318:
					num = 5;
					break;
					IL_009a:
					num = 18;
					break;
					IL_00f5:
					num = 15;
					break;
					IL_01a5:
					num = 24;
					break;
					IL_010b:
					num = 14;
					break;
					IL_0117:
					num = 27;
					break;
					IL_02d8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 19 : 16);
						break;
					}
					goto IL_00f5;
				}
			}
		}
	}
}
