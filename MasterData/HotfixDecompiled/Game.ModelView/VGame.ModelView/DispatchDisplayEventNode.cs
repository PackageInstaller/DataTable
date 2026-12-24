namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("派发Display事件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("99e7cd", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DispatchDisplayEventNode : TriggerNode, IMemoryPackable<DispatchDisplayEventNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DispatchDisplayEventNodeFormatter : MemoryPackFormatter<DispatchDisplayEventNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DispatchDisplayEventNode value)
			{
				DispatchDisplayEventNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DispatchDisplayEventNode value)
			{
				DispatchDisplayEventNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("事件类型", 0)]
		[fsSerializeAs("eventType")]
		[MemoryPackOrder(0)]
		public DisplayEventType eventType = (DisplayEventType)8;

		[Game.Base.UniScript.CanvasCore.Design.Name("槽位", 0)]
		[fsSerializeAs("slotIndices")]
		[MemoryPackOrder(1)]
		public List<int> slotIndices = new List<int>();

		static DispatchDisplayEventNode()
		{
			DispatchDisplayEventNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_948_default;
			__obf_state_948_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayEventType>)(new UnmanagedFormatter<DisplayEventType>()));
				goto IL_00fd;
			__obf_state_948_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DispatchDisplayEventNode>())
				{
					goto __obf_state_948_5;
				}
				goto IL_0113;
			__obf_state_948_9:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_948_8;
				}
				goto IL_0108;
			__obf_state_948_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_948_0;
				}
				return;
			__obf_state_948_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_948_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DispatchDisplayEventNode>)(new DispatchDisplayEventNodeFormatter()));
				goto IL_0113;
			__obf_state_948_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0108;
			__obf_state_948_7:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayEventType>())
				{
					goto __obf_state_948_6;
				}
				goto IL_00fd;
			__obf_state_948_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DispatchDisplayEventNode[]>)(new ArrayFormatter<DispatchDisplayEventNode>()));
				goto IL_00ba;
			__obf_state_948_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DispatchDisplayEventNode[]>())
					{
						goto __obf_state_948_3;
					}
					goto IL_00ba;
				}
			IL_00ba:
				goto __obf_state_948_9;
			IL_00fd:
				goto __obf_state_948_2;
			IL_0113:
				goto __obf_state_948_4;
			IL_0108:
				goto __obf_state_948_7;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DispatchDisplayEventNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.eventType);
			writer.WriteValue(in value.slotIndices);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DispatchDisplayEventNode? value)
		{
			int num = 38;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			DisplayEventType displayEventType = default;
			List<int> list = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 63:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					goto IL_056a;
				case 5:
					if (7 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0459;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_066e;
				case 65:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_09fc;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_066e;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_066e;
				case 9:
					value._tag = text2;
					goto IL_029f;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_066e;
				case 33:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					goto IL_05b9;
				case 23:
					num = ((b > b2) ? 61 : 41);
					break;
				case 56:
					if (9 <= b)
					{
						num = 47;
						break;
					}
					return;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
					}
					goto IL_066e;
				case 67:
					num = ((value == null) ? 20 : 13);
					break;
				case 49:
					b2 = (byte)num2;
					num = ((b != b2) ? 23 : 67);
					break;
				case 29:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0576;
				case 57:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_066e;
				case 51:
					value.eventType = displayEventType;
					goto IL_0459;
				case 45:
					value._grouptag = grouptag;
					goto IL_0692;
				case 17:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					displayEventType = (DisplayEventType)ExprUtility.Multiply((-1691519837), (0));
					list = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0b6c;
				case 66:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 57;
						break;
					}
					goto IL_066e;
				case 58:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_029f;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_066e;
				case 59:
					value.eventType = displayEventType;
					goto IL_09fc;
				case 3:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0194;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_066e;
				case 12:
					value._ID = iD;
					goto IL_096d;
				case 14:
					value.slotIndices = list;
					goto IL_056a;
				case 2:
					value._UID = uID;
					goto IL_0194;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_069e;
				case 7:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					displayEventType = value.eventType;
					list = value.slotIndices;
					num3 = value.nodeIndex;
					goto IL_0b6c;
				case 18:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0844;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_066e;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 66;
						break;
					}
					goto IL_066e;
				case 53:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0692;
				case 40:
					if (2 <= b)
					{
						num = 62;
						break;
					}
					goto IL_082d;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_0576;
				case 61:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DispatchDisplayEventNode)), ((b2)), ((b)));
					return;
				case 6:
					value._grouptag = grouptag;
					goto IL_026f;
				case 43:
					value = new DispatchDisplayEventNode();
					num = (MemoryPackSerializer.release ? 3 : 25);
					break;
				case 52:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_026f;
				case 50:
					value._UID = uID;
					goto IL_0648;
				case 47:
					value.nodeIndex = num3;
					return;
				case 26:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0722;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<DisplayEventType>(out *(DisplayEventType*)((UIntPtr)(&displayEventType)));
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_066e;
				case 35:
					value = null;
					return;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 9;
					goto IL_066e;
				case 8:
					if (value == null)
					{
						goto IL_014f;
					}
					goto IL_0246;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_066e;
				case 13:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					displayEventType = value.eventType;
					list = value.slotIndices;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<DisplayEventType>(out *(DisplayEventType*)((UIntPtr)(&displayEventType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0246;
				case 39:
					value._tag = text2;
					goto IL_0844;
				case 41:
					num = ((value == null) ? 17 : 7);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<DisplayEventType>(out *(DisplayEventType*)((UIntPtr)(&displayEventType)));
					if (b != 7)
					{
						num = 0;
						break;
					}
					goto IL_066e;
				case 1:
					value._ID = iD;
					goto IL_0441;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<DisplayEventType>(out *(DisplayEventType*)((UIntPtr)(&displayEventType)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_014f;
				case 11:
					value.nodeIndex = num3;
					return;
				case 32:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.eventType = displayEventType;
					value.slotIndices = list;
					value.nodeIndex = num3;
					return;
				case 62:
					value._name = text;
					goto IL_082d;
				case 28:
					value._name = text;
					goto IL_0722;
				case 25:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0648;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 30;
						break;
					}
					goto IL_066e;
				case 36:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_069e;
				case 64:
					if (9 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 21;
						break;
					}
					goto IL_066e;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 31;
						break;
					}
					goto IL_066e;
				case 54:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0441;
				case 15:
					value.slotIndices = list;
					goto IL_05b9;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 35;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 9 : 9);
					num = 49;
					break;
				case 27:
					{
						if (5 <= b)
						{
							num = 12;
							break;
						}
						goto IL_096d;
					}
					IL_0b6c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 46 : 16);
						break;
					}
					goto IL_066e;
					IL_05b9:
					num = 64;
					break;
					IL_066e:
					num = 8;
					break;
					IL_0692:
					num = 18;
					break;
					IL_0441:
					num = 36;
					break;
					IL_029f:
					num = 27;
					break;
					IL_0576:
					num = 5;
					break;
					IL_0246:
					num = 32;
					break;
					IL_014f:
					num = 43;
					break;
					IL_0722:
					num = 53;
					break;
					IL_0648:
					num = 40;
					break;
					IL_056a:
					num = 56;
					break;
					IL_026f:
					num = 58;
					break;
					IL_082d:
					num = 52;
					break;
					IL_0459:
					num = 33;
					break;
					IL_0844:
					num = 54;
					break;
					IL_069e:
					num = 65;
					break;
					IL_096d:
					num = 29;
					break;
					IL_09fc:
					num = 63;
					break;
					IL_0194:
					num = 26;
					break;
				}
			}
		}
	}
}
