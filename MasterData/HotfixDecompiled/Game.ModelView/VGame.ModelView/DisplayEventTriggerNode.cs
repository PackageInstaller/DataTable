namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("Display监听事件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("99e7cd", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplayEventTriggerNode : TriggerNode, IMemoryPackable<DisplayEventTriggerNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplayEventTriggerNodeFormatter : MemoryPackFormatter<DisplayEventTriggerNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayEventTriggerNode value)
			{
				DisplayEventTriggerNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplayEventTriggerNode value)
			{
				DisplayEventTriggerNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("监听事件列表", 0)]
		[fsSerializeAs("listenEvents")]
		[MemoryPackOrder(0)]
		public List<DisplayEventType> listenEvents = new List<DisplayEventType>();

		[NonSerialized]
		public FlowOutput[] eventOutputs;

		[NonSerialized]
		public ValueOutput<int[]> slotIndicesOutput;

		public EventDispatcherComponent eventDispatcherComp;

		public DisplayEvent displayEvent;

		public Flow cachedFlow;

		static DisplayEventTriggerNode()
		{
			DisplayEventTriggerNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_956_default;
			__obf_state_956_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<DisplayEventType>>)(new ListFormatter<DisplayEventType>()));
				goto IL_00a8;
			__obf_state_956_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayEventTriggerNode>)(new DisplayEventTriggerNodeFormatter()));
				goto IL_0063;
			__obf_state_956_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayEventType>)(new UnmanagedFormatter<DisplayEventType>()));
				return;
			__obf_state_956_2:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayEventTriggerNode[]>())
				{
					goto __obf_state_956_5;
				}
				goto IL_0120;
			__obf_state_956_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<DisplayEventType>>())
				{
					goto __obf_state_956_3;
				}
				goto IL_00a8;
			__obf_state_956_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayEventTriggerNode>())
				{
					goto __obf_state_956_4;
				}
				goto IL_0063;
			__obf_state_956_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_956_0;
				}
				goto IL_0039;
			__obf_state_956_9:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayEventType>())
				{
					goto __obf_state_956_1;
				}
				return;
			__obf_state_956_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayEventTriggerNode[]>)(new ArrayFormatter<DisplayEventTriggerNode>()));
				goto IL_0120;
			__obf_state_956_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_956_6;
			IL_0063:
				goto __obf_state_956_2;
			IL_00a8:
				goto __obf_state_956_9;
			IL_0120:
				goto __obf_state_956_7;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayEventTriggerNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.listenEvents);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplayEventTriggerNode? value)
		{
			int num = 40;
			byte b = default;
			List<DisplayEventType> list = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					value._grouptag = grouptag;
					goto IL_0477;
				case 42:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_09a8;
				case 56:
					value.listenEvents = list;
					goto IL_018e;
				case 17:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_06db;
				case 30:
					value._tag = text2;
					goto IL_09a8;
				case 51:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0477;
				case 28:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0123;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_061d;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_061d;
				case 5:
					value._UID = uID;
					goto IL_0697;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 58;
						break;
					}
					goto IL_061d;
				case 59:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_061d;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplayEventTriggerNode)), ((b2)), ((b)));
					return;
				case 3:
					value.nodeIndex = num3;
					return;
				case 33:
					if (8 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<DisplayEventType>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_02ac;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.listenEvents = list;
					value.nodeIndex = num3;
					return;
				case 36:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_092d;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_061d;
				case 13:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0182;
				case 10:
					value._name = text;
					goto IL_0352;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_061d;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_061d;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<DisplayEventType>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 48;
						break;
					}
					goto IL_061d;
				case 18:
					value._tag = text2;
					goto IL_0182;
				case 46:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0846;
				case 24:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.listenEvents;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<DisplayEventType>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_08f2;
				case 7:
					if (value == null)
					{
						goto IL_02ac;
					}
					goto IL_08f2;
				case 8:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.listenEvents;
					num3 = value.nodeIndex;
					goto IL_07e0;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0697;
				case 54:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_099c;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_061d;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_0123;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_061d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 16;
					}
					else
					{
						num = 0;
					}
					break;
				case 29:
					num = ((value == null) ? 31 : 24);
					break;
				case 26:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0352;
				case 4:
					value._ID = iD;
					goto IL_099c;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_061d;
				case 19:
					value.listenEvents = list;
					goto IL_01e7;
				case 45:
					num = ((b <= b2) ? 47 : 37);
					break;
				case 47:
					num = ((value == null) ? 43 : 8);
					break;
				case 0:
					value = null;
					return;
				case 50:
					value = new DisplayEventTriggerNode();
					num = ((!MemoryPackSerializer.release) ? 2 : 27);
					break;
				case 15:
					value._ID = iD;
					goto IL_0846;
				case 61:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0751;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_061d;
				case 21:
					if (8 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 41:
					value._UID = uID;
					goto IL_0513;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 53;
						break;
					}
					goto IL_061d;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_06db;
				case 23:
					value._grouptag = grouptag;
					goto IL_092d;
				case 6:
					value._name = text;
					goto IL_0751;
				case 44:
					value.nodeIndex = num3;
					return;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_061d;
				case 60:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_061d;
				case 43:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					num3 = 0;
					goto IL_07e0;
				case 22:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					goto IL_01e7;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<DisplayEventType>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 20;
						break;
					}
					goto IL_061d;
				case 16:
					b2 = (byte)num2;
					num = ((b != b2) ? 45 : 29);
					break;
				case 57:
					if (7 <= b)
					{
						num = 56;
						break;
					}
					goto IL_018e;
				case 27:
					{
						if ((1) <= b)
						{
							num = 41;
							break;
						}
						goto IL_0513;
					}
					IL_09a8:
					num = 54;
					break;
					IL_0352:
					num = 36;
					break;
					IL_0513:
					num = 61;
					break;
					IL_0182:
					num = 46;
					break;
					IL_0751:
					num = 51;
					break;
					IL_092d:
					num = 42;
					break;
					IL_02ac:
					num = 50;
					break;
					IL_01e7:
					num = 33;
					break;
					IL_06db:
					num = 22;
					break;
					IL_018e:
					num = 21;
					break;
					IL_0697:
					num = 26;
					break;
					IL_099c:
					num = 28;
					break;
					IL_07e0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 34 : 9);
						break;
					}
					goto IL_061d;
					IL_061d:
					num = 7;
					break;
					IL_0477:
					num = 13;
					break;
					IL_08f2:
					num = 39;
					break;
					IL_0123:
					num = 57;
					break;
					IL_0846:
					num = 17;
					break;
				}
			}
		}
	}
}
