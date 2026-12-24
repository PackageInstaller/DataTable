namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机识物节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class PhoneScanObjectNode : TriggerNode, IMemoryPackable<PhoneScanObjectNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class PhoneScanObjectNodeFormatter : MemoryPackFormatter<PhoneScanObjectNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PhoneScanObjectNode value)
			{
				PhoneScanObjectNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PhoneScanObjectNode value)
			{
				PhoneScanObjectNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("MoveLeftMax")]
		[Game.Base.UniScript.CanvasCore.Design.Name("左移最大范围", 0)]
		[MemoryPackOrder(0)]
		public int leftMax = 1000;

		[fsSerializeAs("MoveRightMax")]
		[Game.Base.UniScript.CanvasCore.Design.Name("右移最大范围", 0)]
		[MemoryPackOrder(1)]
		public int rightMax = 1000;

		[fsSerializeAs("ScanObjectList")]
		[Game.Base.UniScript.CanvasCore.Design.Name("识物物体列表", 0)]
		[MemoryPackOrder(2)]
		public List<ScanObjectInfo> scanObjectList = new List<ScanObjectInfo>();

		[fsSerializeAs("ScanTextureName")]
		[Game.Base.UniScript.CanvasCore.Design.Name("识物界面展示图(大图表名,留空=黑屏)", 0)]
		[MemoryPackOrder(3)]
		public string scanTextureName;

		[NonSerialized]
		public List<FlowOutput> scanObjectFlows = new List<FlowOutput>();

		public EventDispatcherComponent eventDispatcherComp;

		public Flow cachedFlow;

		public override bool blockOnPrepare => (byte)(1) != 0;

		static PhoneScanObjectNode()
		{
			PhoneScanObjectNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_988_default;
			__obf_state_988_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0084;
			__obf_state_988_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PhoneScanObjectNode>())
				{
					goto __obf_state_988_4;
				}
				goto IL_00a0;
			__obf_state_988_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_988_0;
				}
				goto IL_0084;
			__obf_state_988_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PhoneScanObjectNode[]>)(new ArrayFormatter<PhoneScanObjectNode>()));
				goto IL_00ab;
			__obf_state_988_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ScanObjectInfo>>)(new ListFormatter<ScanObjectInfo>()));
				return;
			__obf_state_988_3:
				if (!MemoryPackFormatterProvider.IsRegistered<PhoneScanObjectNode[]>())
				{
					goto __obf_state_988_5;
				}
				goto IL_00ab;
			__obf_state_988_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ScanObjectInfo>>())
				{
					goto __obf_state_988_6;
				}
				return;
			__obf_state_988_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<PhoneScanObjectNode>)(new PhoneScanObjectNodeFormatter()));
					goto IL_00a0;
				}
			IL_0084:
				goto __obf_state_988_7;
			IL_00a0:
				goto __obf_state_988_3;
			IL_00ab:
				goto __obf_state_988_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PhoneScanObjectNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : ExprUtility.Multiply((-1698596379), (-1555418321)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.leftMax, in value.rightMax);
			ListFormatter.SerializePackable(ref writer, value.scanObjectList);
			writer.WriteString(value.scanTextureName);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PhoneScanObjectNode? value)
		{
			int num = 15;
			byte b = default;
			List<ScanObjectInfo> list = default;
			int num4 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string text3 = default;
			byte b2 = default;
			int num6 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 23:
					if (10 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0dcf;
				case 22:
					ListFormatter.DeserializePackable(ref reader, ref *(List<ScanObjectInfo>?*)((UIntPtr)(&list)));
					if (b != 9)
					{
						num = 63;
						break;
					}
					goto IL_0d17;
				case 54:
					value._UID = uID;
					goto IL_046a;
				case 17:
					if (11 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 1:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0427;
				case 73:
					value.scanTextureName = text3;
					goto IL_0dcf;
				case 52:
					value.nodeIndex = num4;
					return;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					num2 = 0;
					list = null;
					text3 = null;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0b51;
				case 5:
					value._ID = iD;
					goto IL_0831;
				case 36:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.leftMax;
					num2 = value.rightMax;
					list = value.scanObjectList;
					text3 = value.scanTextureName;
					num4 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<ScanObjectInfo>?*)((UIntPtr)(&list)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_0a36;
				case 47:
					if (10 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0de7;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 62;
						break;
					}
					goto IL_0d17;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_0d17;
				case 27:
					value.scanObjectList = list;
					goto IL_0a2a;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 77;
						break;
					}
					goto IL_0d17;
				case 63:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 10)
					{
						num = 48;
						break;
					}
					goto IL_0d17;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 68 : 65);
					}
					else
					{
						num = 67;
					}
					break;
				case 33:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0831;
				case 53:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_041b;
				case 68:
					num5 = 11;
					goto IL_0dfd;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 32;
						break;
					}
					goto IL_0d17;
				case 81:
					value.scanTextureName = text3;
					goto IL_0de7;
				case 76:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.leftMax;
					num2 = value.rightMax;
					list = value.scanObjectList;
					text3 = value.scanTextureName;
					num4 = value.nodeIndex;
					goto IL_0b51;
				case 12:
					value._name = text;
					goto IL_0427;
				case 65:
					num5 = 11;
					goto IL_0dfd;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
						num = 10;
						break;
					}
					goto IL_0d17;
				case 61:
					if (11 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 19:
					value._tag = text2;
					goto IL_041b;
				case 78:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_06c1;
				case 80:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0779;
				case 58:
					b2 = (byte)num6;
					num = ((b == b2) ? 16 : 31);
					break;
				case 35:
					value.leftMax = num3;
					goto IL_04c4;
				case 75:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0d17;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
					}
					goto IL_0d17;
				case 64:
					value.scanObjectList = list;
					goto IL_01bf;
				case 9:
					value.rightMax = num2;
					goto IL_0a12;
				case 3:
					value._ID = iD;
					goto IL_072d;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 60;
						break;
					}
					goto IL_0d17;
				case 50:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0bf6;
				case 16:
					num = ((value == null) ? 43 : 36);
					break;
				case 18:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 59;
						break;
					}
					goto IL_0d17;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0d17;
				case 70:
					value.rightMax = num2;
					goto IL_0c27;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0d17;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2)));
					list = ListFormatter.DeserializePackable<ScanObjectInfo>(ref reader);
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_076d;
				case 21:
					if (value == null)
					{
						goto IL_076d;
					}
					goto IL_0a36;
				case 25:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_07c5;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					_ = 11;
					goto IL_0d17;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.leftMax = num3;
					value.rightMax = num2;
					value.scanObjectList = list;
					value.scanTextureName = text3;
					value.nodeIndex = num4;
					return;
				case 49:
					if (9 <= b)
					{
						num = 64;
						break;
					}
					goto IL_01bf;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_0d17;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
						num = 0;
						break;
					}
					goto IL_0d17;
				case 46:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0641;
				case 62:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0d17;
				case 45:
					value._name = text;
					goto IL_0bf6;
				case 67:
					value = null;
					return;
				case 51:
					value._tag = text2;
					goto IL_0641;
				case 66:
					if (8 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0c27;
				case 4:
					value._grouptag = grouptag;
					goto IL_06c1;
				case 7:
					value.nodeIndex = num4;
					return;
				case 41:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_015b;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_07c5;
				case 10:
					ListFormatter.DeserializePackable(ref reader, ref *(List<ScanObjectInfo>?*)((UIntPtr)(&list)));
					if (b != 9)
					{
						num = 18;
						break;
					}
					goto IL_0d17;
				case 55:
					value.leftMax = num3;
					goto IL_0189;
				case 44:
					num = ((value != null) ? 76 : 20);
					break;
				case 71:
					if (8 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0a12;
				case 13:
					value._grouptag = grouptag;
					goto IL_0779;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 57;
						break;
					}
					goto IL_0d17;
				case 56:
					if (7 <= b)
					{
						num = 35;
						break;
					}
					goto IL_04c4;
				case 6:
					value = new PhoneScanObjectNode();
					num = (MemoryPackSerializer.release ? 72 : 41);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
						num = 22;
						break;
					}
					goto IL_0d17;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
						num = 26;
						break;
					}
					goto IL_0d17;
				case 14:
					value._UID = uID;
					goto IL_015b;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_060d;
				case 69:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 75;
						break;
					}
					goto IL_0d17;
				case 79:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PhoneScanObjectNode)), ((b2)), ((b)));
					return;
				case 2:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0189;
				case 24:
					if (9 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0a2a;
				case 39:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_060d;
				case 74:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_072d;
				case 72:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_046a;
				case 31:
					{
						num = ((b <= b2) ? 44 : 79);
						break;
					}
					IL_0831:
					num = 25;
					break;
					IL_060d:
					num = 56;
					break;
					IL_0b51:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 37 : 69);
						break;
					}
					goto IL_0d17;
					IL_0dfd:
					num6 = num5;
					num = 58;
					break;
					IL_046a:
					num = 50;
					break;
					IL_041b:
					num = 33;
					break;
					IL_0189:
					num = 66;
					break;
					IL_0dcf:
					num = 61;
					break;
					IL_015b:
					num = 1;
					break;
					IL_0641:
					num = 74;
					break;
					IL_0d17:
					num = 21;
					break;
					IL_0427:
					num = 80;
					break;
					IL_07c5:
					num = 2;
					break;
					IL_076d:
					num = 6;
					break;
					IL_0c27:
					num = 24;
					break;
					IL_0a2a:
					num = 47;
					break;
					IL_0bf6:
					num = 78;
					break;
					IL_072d:
					num = 39;
					break;
					IL_0a12:
					num = 49;
					break;
					IL_01bf:
					num = 23;
					break;
					IL_04c4:
					num = 71;
					break;
					IL_0de7:
					num = 17;
					break;
					IL_0a36:
					num = 8;
					break;
					IL_0779:
					num = 46;
					break;
					IL_06c1:
					num = 53;
					break;
				}
			}
		}
	}
}
