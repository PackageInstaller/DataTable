namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("打开通用UI节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class OpenUINode : TriggerNode, IMemoryPackable<OpenUINode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class OpenUINodeFormatter : MemoryPackFormatter<OpenUINode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OpenUINode value)
			{
				OpenUINode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OpenUINode value)
			{
				OpenUINode.Deserialize(ref reader, ref value);
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("panelName")]
		[Game.Base.UniScript.CanvasCore.Design.Name("UI面板名", 0)]
		[MemoryPackOrder(0)]
		public string panelName;

		[fsSerializeAs("reOpend")]
		[Game.Base.UniScript.CanvasCore.Design.Name("是否重新打开", 0)]
		[MemoryPackOrder(1)]
		public bool reOpend = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("waitOpen")]
		[Game.Base.UniScript.CanvasCore.Design.Name("等待打开完毕", 0)]
		[MemoryPackOrder(2)]
		public bool waitOpen;

		[fsSerializeAs("panelParam")]
		[Game.Base.UniScript.CanvasCore.Design.Name("UI参数", 0)]
		[MemoryPackOrder(3)]
		public List<string> panelParam = new List<string>();

		protected bool drawPanelSelector = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		static OpenUINode()
		{
			OpenUINode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_974_default;
			__obf_state_974_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_974_3;
				}
				return;
			__obf_state_974_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0068;
			__obf_state_974_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OpenUINode>)(new OpenUINodeFormatter()));
				goto IL_009a;
			__obf_state_974_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_974_6;
				}
				goto IL_0068;
			__obf_state_974_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OpenUINode>())
				{
					goto __obf_state_974_0;
				}
				goto IL_009a;
			__obf_state_974_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OpenUINode[]>)(new ArrayFormatter<OpenUINode>()));
				goto IL_003f;
			__obf_state_974_7:
				if (!MemoryPackFormatterProvider.IsRegistered<OpenUINode[]>())
				{
					goto __obf_state_974_4;
				}
				goto IL_003f;
			__obf_state_974_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
					return;
				}
			IL_003f:
				goto __obf_state_974_1;
			IL_0068:
				goto __obf_state_974_5;
			IL_009a:
				goto __obf_state_974_7;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OpenUINode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Multiply((-1698596379), (-1555418321)) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.panelName);
			writer.WriteUnmanaged(in value.reOpend, in value.waitOpen);
			writer.WriteValue(in value.panelParam);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OpenUINode? value)
		{
			int num = 78;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			bool flag2 = default;
			List<string> list = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string text3 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 8:
					value.panelName = text3;
					goto IL_07b2;
				case 21:
					value._UID = uID;
					goto IL_03de;
				case 34:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.panelName = text3;
					value.reOpend = flag;
					value.waitOpen = flag2;
					value.panelParam = list;
					value.nodeIndex = num2;
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 10)
					{
						num = 16;
						break;
					}
					goto IL_09db;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 11;
					goto IL_09db;
				case 67:
					value._ID = iD;
					goto IL_09b7;
				case 70:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					text3 = null;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					list = null;
					num2 = 0;
					goto IL_0873;
				case 64:
					value.reOpend = flag;
					goto IL_0181;
				case 75:
					if (3 <= b)
					{
						num = 76;
						break;
					}
					goto IL_069d;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_09db;
				case 22:
					value.waitOpen = flag2;
					goto IL_04f4;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 11)
					{
					}
					goto IL_09db;
				case 57:
					b2 = (byte)num4;
					num = ((b != b2) ? 28 : 3);
					break;
				case 0:
					if (5 <= b)
					{
						num = 67;
						break;
					}
					goto IL_09b7;
				case 29:
					value = new OpenUINode();
					num = ((!MemoryPackSerializer.release) ? 23 : 72);
					break;
				case 46:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 41;
						break;
					}
					goto IL_09db;
				case 12:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0303;
				case 81:
					value._name = text;
					goto IL_06e4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 42 : 37);
					}
					else
					{
						num = 79;
					}
					break;
				case 69:
					value._inputPortValues = inputPortValues;
					goto IL_0dd5;
				case 65:
					value.reOpend = flag;
					goto IL_05a8;
				case 42:
					num3 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0e15;
				case 73:
					value.nodeIndex = num2;
					return;
				case 61:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_06cc;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_09db;
				case 59:
					value.panelName = text3;
					goto IL_0dfd;
				case 37:
					num3 = 11;
					goto IL_0e15;
				case 20:
					if (6 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0dd5;
				case 74:
					value.panelParam = list;
					goto IL_018d;
				case 9:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 63;
						break;
					}
					goto IL_065b;
				case 54:
					if (8 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0181;
				case 66:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 1;
						break;
					}
					goto IL_09db;
				case 32:
					value._tag = text2;
					goto IL_0d27;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 35;
						break;
					}
					goto IL_09db;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(OpenUINode)), ((b2)), ((b)));
					return;
				case 52:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					goto IL_07b2;
				case 40:
					value._grouptag = grouptag;
					goto IL_0303;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 56;
						break;
					}
					goto IL_09db;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 62;
						break;
					}
					goto IL_09db;
				case 71:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0d27;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 48;
						break;
					}
					goto IL_09db;
				case 27:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0d0f;
				case 3:
					num = ((value == null) ? 38 : 45);
					break;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
						num = 43;
						break;
					}
					goto IL_09db;
				case 28:
					num = ((b <= b2) ? 39 : 14);
					break;
				case 72:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_064f;
				case 63:
					value.panelParam = list;
					goto IL_065b;
				case 47:
					value.waitOpen = flag2;
					goto IL_03d2;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_09db;
				case 49:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0712;
				case 33:
					value._tag = text2;
					goto IL_0a10;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_09db;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 60;
						break;
					}
					goto IL_09db;
				case 50:
					if (9 <= b)
					{
						num = 47;
						break;
					}
					goto IL_03d2;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
						num = 7;
						break;
					}
					goto IL_09db;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_09db;
				case 13:
					if (10 <= b)
					{
						num = 74;
						break;
					}
					goto IL_018d;
				case 6:
					value._ID = iD;
					goto IL_06cc;
				case 18:
					value._name = text;
					goto IL_0712;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 77;
						break;
					}
					goto IL_09db;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_09db;
				case 79:
					value = null;
					return;
				case 39:
					num = ((value != null) ? 58 : 70);
					break;
				case 55:
					value.nodeIndex = num2;
					return;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_0d0f;
				case 80:
					if (11 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 5:
					value._UID = uID;
					goto IL_064f;
				case 45:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.panelName;
					flag = value.reOpend;
					flag2 = value.waitOpen;
					list = value.panelParam;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_043a;
				case 25:
					if (2 <= b)
					{
						num = 81;
						break;
					}
					goto IL_06e4;
				case 30:
					if (9 <= b)
					{
						num = 22;
						break;
					}
					goto IL_04f4;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_051d;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_09db;
				case 68:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0dfd;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 66;
						break;
					}
					goto IL_09db;
				case 58:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.panelName;
					flag = value.reOpend;
					flag2 = value.waitOpen;
					list = value.panelParam;
					num2 = value.nodeIndex;
					goto IL_0873;
				case 19:
					if (value != null)
					{
						goto IL_043a;
					}
					goto IL_051d;
				case 76:
					value._grouptag = grouptag;
					goto IL_069d;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_09db;
				case 36:
					if (8 <= b)
					{
						num = 65;
						break;
					}
					goto IL_05a8;
				case 17:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0a10;
				case 23:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_03de;
				case 2:
					{
						if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
						{
							num = 73;
							break;
						}
						return;
					}
					IL_0dfd:
					num = 54;
					break;
					IL_069d:
					num = 71;
					break;
					IL_06cc:
					num = 20;
					break;
					IL_051d:
					num = 29;
					break;
					IL_0e15:
					num4 = num3;
					num = 57;
					break;
					IL_043a:
					num = 34;
					break;
					IL_05a8:
					num = 50;
					break;
					IL_0dd5:
					num = 52;
					break;
					IL_0181:
					num = 30;
					break;
					IL_0873:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 53 : 51);
						break;
					}
					goto IL_09db;
					IL_06e4:
					num = 12;
					break;
					IL_0a10:
					num = 0;
					break;
					IL_03de:
					num = 49;
					break;
					IL_0712:
					num = 75;
					break;
					IL_0303:
					num = 17;
					break;
					IL_03d2:
					num = 9;
					break;
					IL_064f:
					num = 25;
					break;
					IL_09b7:
					num = 27;
					break;
					IL_0d0f:
					num = 68;
					break;
					IL_07b2:
					num = 36;
					break;
					IL_04f4:
					num = 13;
					break;
					IL_0d27:
					num = 61;
					break;
					IL_09db:
					num = 19;
					break;
					IL_065b:
					num = 2;
					break;
					IL_018d:
					num = 80;
					break;
				}
			}
		}
	}
}
