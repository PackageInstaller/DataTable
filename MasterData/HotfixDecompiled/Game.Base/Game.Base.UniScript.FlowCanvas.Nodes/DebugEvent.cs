namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Use to debug send a Flow Signal in PlayMode Only", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Other")]
	[MemoryPackable(GenerateType.Object)]
	public class DebugEvent : EventNode, IMemoryPackable<DebugEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DebugEventFormatter : MemoryPackFormatter<DebugEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DebugEvent value)
			{
				DebugEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DebugEvent value)
			{
				DebugEvent.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(DebugEvent?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected override void RegisterPorts()
		{
		}

		static DebugEvent()
		{
			DebugEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 5;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<DebugEvent>())
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DebugEvent[]>)(new ArrayFormatter<DebugEvent>()));
					goto IL_007c;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<DebugEvent[]>())
					{
						num = 4;
						continue;
					}
					goto IL_007c;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<DebugEvent>)(new DebugEventFormatter()));
						break;
					}
					IL_007c:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DebugEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DebugEvent? value)
		{
			int num = 25;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value._grouptag = grouptag;
					goto IL_05e1;
				case 26:
					value = null;
					return;
				case 0:
					if (value != null)
					{
						goto IL_01a5;
					}
					goto IL_0379;
				case 38:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 51:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(DebugEvent)), ((b2)), ((b)));
					return;
				case 46:
					value = new DebugEvent();
					num = (MemoryPackSerializer.release ? 31 : 12);
					break;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0536;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0536;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0536;
				case 21:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_0536;
				case 52:
					value._name = text;
					goto IL_0407;
				case 54:
					value._tag = text2;
					goto IL_0361;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
					}
					goto IL_0536;
				case 24:
					num = ((b > b2) ? 51 : 22);
					break;
				case 37:
					value._ID = iD;
					goto IL_06f6;
				case 22:
					num = ((value != null) ? 32 : 43);
					break;
				case 34:
					value.nodeIndex = num3;
					return;
				case 40:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_0536;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0536;
				case 18:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_03ba;
				case 33:
					value._UID = uID;
					goto IL_08c1;
				case 8:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0218;
				case 35:
					value._grouptag = grouptag;
					goto IL_0218;
				case 7:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_068b;
				case 3:
					value._UID = uID;
					goto IL_081a;
				case 10:
					b2 = (byte)num2;
					num = ((b == b2) ? 29 : 24);
					break;
				case 41:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0536;
				case 36:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 47:
					value._ID = iD;
					goto IL_068b;
				case 50:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0536;
				case 55:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0407;
				case 32:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_02a4;
				case 2:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_05e1;
				case 49:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 43:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a4;
				case 27:
					value._inputPortValues = inputPortValues;
					goto IL_03a1;
				case 13:
					value.nodeIndex = num3;
					return;
				case 30:
					value._tag = text2;
					goto IL_03ba;
				case 15:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						break;
					}
					goto IL_0536;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_0536;
				case 5:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_06f6;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 7;
					goto IL_0536;
				case 31:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_081a;
				case 20:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0536;
				case 23:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0361;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_01a5;
				case 42:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0379;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 10;
					}
					else
					{
						num = 26;
					}
					break;
				case 53:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_092a;
				case 28:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_03c6;
				case 29:
					num = ((value != null) ? 16 : 42);
					break;
				case 12:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_08c1;
				case 19:
					if (6 <= b)
					{
						num = 27;
						break;
					}
					goto IL_03a1;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_092a;
				case 39:
					value._name = text;
					goto IL_03c6;
				case 11:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						if (b != 5)
						{
							num = 48;
							break;
						}
						goto IL_0536;
					}
					IL_08c1:
					num = 55;
					break;
					IL_0379:
					num = 46;
					break;
					IL_03ba:
					num = 5;
					break;
					IL_03c6:
					num = 8;
					break;
					IL_0536:
					num = 0;
					break;
					IL_092a:
					num = 38;
					break;
					IL_06f6:
					num = 53;
					break;
					IL_03a1:
					num = 49;
					break;
					IL_02a4:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 41);
						break;
					}
					goto IL_0536;
					IL_0361:
					num = 7;
					break;
					IL_0407:
					num = 2;
					break;
					IL_05e1:
					num = 18;
					break;
					IL_081a:
					num = 28;
					break;
					IL_01a5:
					num = 36;
					break;
					IL_068b:
					num = 19;
					break;
					IL_0218:
					num = 23;
					break;
				}
			}
		}
	}
}
