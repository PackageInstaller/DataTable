namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("打开手机UI节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class OpenPhoneUINode : OpenUINode, IResCollector, IMemoryPackable<OpenPhoneUINode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class OpenPhoneUINodeFormatter : MemoryPackFormatter<OpenPhoneUINode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OpenPhoneUINode value)
			{
				OpenPhoneUINode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OpenPhoneUINode value)
			{
				OpenPhoneUINode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("sender")]
		[Game.Base.UniScript.CanvasCore.Design.Name("发送人", 0)]
		[HideInInspector]
		[MemoryPackOrder(10)]
		public int senderID;

		[fsSerializeAs("openCallPhone")]
		[Game.Base.UniScript.CanvasCore.Design.Name("[已废弃]是否打开手机通话", 0)]
		[MemoryPackOrder(11)]
		[HideInInspector]
		public bool openCallPhone;

		[fsSerializeAs("openPhoneMode")]
		[Game.Base.UniScript.CanvasCore.Design.Name("打开手机模式", 0)]
		[MemoryPackOrder(14)]
		public EOpenPhoneMode openPhoneMode;

		[fsSerializeAs("playScanOpenAnim")]
		[Game.Base.UniScript.CanvasCore.Design.Name("是否播放识物开屏动画", 0)]
		[MemoryPackOrder(15)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("openPhoneMode", 2)]
		public bool playScanOpenAnim = (byte)(1) != 0;

		[fsSerializeAs("enterCallDuring")]
		[Game.Base.UniScript.CanvasCore.Design.Name("--直接进入接听后界面", 0)]
		[MemoryPackOrder(12)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("openPhoneMode", 1)]
		public bool enterCallDuring;

		[fsSerializeAs("showSkip")]
		[Game.Base.UniScript.CanvasCore.Design.Name("是否显示跳过按钮", 0)]
		[MemoryPackOrder(13)]
		public bool showSkip = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/PhonePanel.prefab";

		public override bool blockOnPrepare => (byte)(1) != 0;

		public void GatherResources(List<string> lstRes)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!lstRes.Contains("VGameUI/Phone/Prefabs/PhonePanel.prefab"))
					{
						break;
					}
					return;
				case 0:
					lstRes.Add("VGameUI/Phone/Prefabs/PhonePanel.prefab");
					return;
				}
				num = 0;
			}
		}

		static OpenPhoneUINode()
		{
			OpenPhoneUINode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_973_default;
			__obf_state_973_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EOpenPhoneMode>)(new UnmanagedFormatter<EOpenPhoneMode>()));
				return;
			__obf_state_973_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0082;
			__obf_state_973_2:
				if (!MemoryPackFormatterProvider.IsRegistered<OpenPhoneUINode[]>())
				{
					goto __obf_state_973_6;
				}
				goto IL_0098;
			__obf_state_973_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_973_5;
				}
				goto IL_0082;
			__obf_state_973_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OpenPhoneUINode>)(new OpenPhoneUINodeFormatter()));
				goto IL_00ee;
			__obf_state_973_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_973_1;
				}
				goto IL_008d;
			__obf_state_973_9:
				if (!MemoryPackFormatterProvider.IsRegistered<EOpenPhoneMode>())
				{
					goto __obf_state_973_3;
				}
				return;
			__obf_state_973_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OpenPhoneUINode[]>)(new ArrayFormatter<OpenPhoneUINode>()));
				goto IL_0098;
			__obf_state_973_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OpenPhoneUINode>())
				{
					goto __obf_state_973_8;
				}
				goto IL_00ee;
			__obf_state_973_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
					goto IL_008d;
				}
			IL_0098:
				goto __obf_state_973_0;
			IL_008d:
				goto __obf_state_973_9;
			IL_00ee:
				goto __obf_state_973_2;
			IL_0082:
				goto __obf_state_973_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OpenPhoneUINode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 17 : 17);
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
			writer.WriteUnmanaged(in value.senderID, in value.openCallPhone, in value.enterCallDuring, in value.showSkip, in value.openPhoneMode, in value.playScanOpenAnim, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OpenPhoneUINode? value)
		{
			int num = 112;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag5 = default;
			bool flag4 = default;
			List<string> list = default;
			int num3 = default;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
			EOpenPhoneMode eOpenPhoneMode = default;
			bool flag6 = default;
			int num2 = default;
			string uID = default;
			string text3 = default;
			string grouptag = default;
			string text2 = default;
			string text = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0f80;
				case 92:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.panelName;
					flag5 = value.reOpend;
					flag4 = value.waitOpen;
					list = value.panelParam;
					num3 = value.senderID;
					flag = value.openCallPhone;
					flag2 = value.enterCallDuring;
					flag3 = value.showSkip;
					eOpenPhoneMode = value.openPhoneMode;
					flag6 = value.playScanOpenAnim;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EOpenPhoneMode>(out *(EOpenPhoneMode*)((UIntPtr)(&eOpenPhoneMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_10eb;
				case 89:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0d38;
				case 34:
					value.reOpend = flag5;
					goto IL_04a0;
				case 58:
					value.senderID = num3;
					goto IL_0ba5;
				case 10:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_11a7;
				case 48:
					value._name = text3;
					goto IL_0b35;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 77;
						break;
					}
					goto IL_0cb3;
				case 96:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 71;
						break;
					}
					goto IL_0e12;
				case 50:
					value.enterCallDuring = flag2;
					goto IL_09ed;
				case 111:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0cb3;
				case 95:
					num = ((value == null) ? 86 : 92);
					break;
				case 103:
					if (8 <= b)
					{
						num = 34;
						break;
					}
					goto IL_04a0;
				case 109:
					if (16 <= b)
					{
						num = 41;
						break;
					}
					goto IL_080f;
				case 1:
					if ((12) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0c5c;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_0cb3;
				case 29:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0cb3;
				case 99:
					value._ID = iD;
					goto IL_0a07;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 114;
						break;
					}
					goto IL_0cb3;
				case 53:
					value._UID = uID;
					value._name = text3;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.panelName = text;
					value.reOpend = flag5;
					value.waitOpen = flag4;
					value.panelParam = list;
					value.senderID = num3;
					value.openCallPhone = flag;
					value.enterCallDuring = flag2;
					value.showSkip = flag3;
					value.openPhoneMode = eOpenPhoneMode;
					value.playScanOpenAnim = flag6;
					value.nodeIndex = num2;
					return;
				case 62:
					if (9 <= b)
					{
						num = 54;
						break;
					}
					goto IL_06f6;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 11)
					{
						num = 68;
						break;
					}
					goto IL_0cb3;
				case 113:
					num = ((b <= b2) ? 22 : 31);
					break;
				case 64:
					if (13 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0ed9;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 94;
						break;
					}
					goto IL_0cb3;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(OpenPhoneUINode)), ((b2)), ((b)));
					return;
				case 105:
					value.openCallPhone = flag;
					goto IL_0d8c;
				case 56:
					if (7 <= b)
					{
						num = 104;
						break;
					}
					goto IL_07c0;
				case 98:
					if (17 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 86:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag5)), out *(bool*)((UIntPtr)(&flag4)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, bool, bool, EOpenPhoneMode, bool, int>(out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)), out *(EOpenPhoneMode*)((UIntPtr)(&eOpenPhoneMode)), out *(bool*)((UIntPtr)(&flag6)), out *(int*)((UIntPtr)(&num2)));
					goto IL_04c5;
				case 81:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0f34;
				case 42:
					value.senderID = num3;
					goto IL_132a;
				case 52:
					value.openPhoneMode = eOpenPhoneMode;
					goto IL_0b8c;
				case 5:
					if (6 <= b)
					{
						num = 115;
						break;
					}
					goto IL_0fc4;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 13)
					{
						num = 110;
						break;
					}
					goto IL_0cb3;
				case 102:
					value = null;
					return;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 17;
					goto IL_0cb3;
				case 16:
					value.panelParam = list;
					goto IL_0f34;
				case 23:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.panelName;
					flag5 = value.reOpend;
					flag4 = value.waitOpen;
					list = value.panelParam;
					num3 = value.senderID;
					flag = value.openCallPhone;
					flag2 = value.enterCallDuring;
					flag3 = value.showSkip;
					eOpenPhoneMode = value.openPhoneMode;
					flag6 = value.playScanOpenAnim;
					num2 = value.nodeIndex;
					goto IL_1151;
				case 39:
					if (5 <= b)
					{
						num = 99;
						break;
					}
					goto IL_0a07;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 8)
					{
						num = 78;
						break;
					}
					goto IL_0cb3;
				case 114:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 69;
						break;
					}
					goto IL_0cb3;
				case 82:
					value.waitOpen = flag4;
					goto IL_0891;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 9)
					{
						num = 8;
						break;
					}
					goto IL_0cb3;
				case 21:
					if (16 <= b)
					{
						num = 47;
						break;
					}
					goto IL_1185;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = ((!MemoryPackSerializer.release) ? 17 : 17);
						num = 45;
					}
					else
					{
						num = 102;
					}
					break;
				case 57:
					if (11 <= b)
					{
						num = 42;
						break;
					}
					goto IL_132a;
				case 75:
					if (17 <= b)
					{
						num = 101;
						break;
					}
					return;
				case 38:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_052c;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 9)
					{
						num = 63;
						break;
					}
					goto IL_0cb3;
				case 47:
					value.playScanOpenAnim = flag6;
					goto IL_1185;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 20;
						break;
					}
					goto IL_0cb3;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_11a7;
				case 6:
					value.showSkip = flag3;
					goto IL_0994;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EOpenPhoneMode>(out *(EOpenPhoneMode*)((UIntPtr)(&eOpenPhoneMode)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 65;
						break;
					}
					goto IL_0cb3;
				case 4:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_1052;
				case 80:
					uID = null;
					text3 = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					text = null;
					flag5 = (byte)(0) != 0;
					flag4 = (byte)(0) != 0;
					list = null;
					num3 = 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					eOpenPhoneMode = (EOpenPhoneMode)ExprUtility.Multiply((-1691519837), (0));
					flag6 = (byte)(0) != 0;
					num2 = 0;
					goto IL_1151;
				case 12:
					if (11 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0ba5;
				case 45:
					b2 = (byte)num4;
					num = ((b == b2) ? 95 : 113);
					break;
				case 46:
					value.reOpend = flag5;
					goto IL_0d10;
				case 24:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 111;
						break;
					}
					goto IL_0cb3;
				case 97:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0b8c;
				case 15:
					value._UID = uID;
					goto IL_12c7;
				case 2:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0b35;
				case 43:
					if (value == null)
					{
						goto IL_04c5;
					}
					goto IL_10eb;
				case 101:
					value.nodeIndex = num2;
					return;
				case 44:
					if (14 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0994;
				case 79:
					if (9 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0891;
				case 25:
					value._name = text3;
					goto IL_0d38;
				case 41:
					value.playScanOpenAnim = flag6;
					goto IL_080f;
				case 73:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0538;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 100;
						break;
					}
					goto IL_0cb3;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 85;
						break;
					}
					goto IL_0cb3;
				case 93:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 105;
						break;
					}
					goto IL_0d8c;
				case 32:
					if (13 <= b)
					{
						num = 50;
						break;
					}
					goto IL_09ed;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 17;
						break;
					}
					goto IL_0cb3;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 14)
					{
						num = 33;
						break;
					}
					goto IL_0cb3;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 16)
					{
						num = 26;
						break;
					}
					goto IL_0cb3;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 10)
					{
						num = 67;
						break;
					}
					goto IL_0cb3;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 17)
					{
					}
					goto IL_0cb3;
				case 19:
					value._grouptag = grouptag;
					goto IL_052c;
				case 37:
					value._tag = text2;
					goto IL_13de;
				case 55:
					value.panelParam = list;
					goto IL_0da5;
				case 88:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_0cb3;
				case 107:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 83;
						break;
					}
					goto IL_04dd;
				case 70:
					if (8 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0d10;
				case 60:
					value = new OpenPhoneUINode();
					num = (MemoryPackSerializer.release ? 49 : 96);
					break;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 29;
						break;
					}
					goto IL_0cb3;
				case 72:
					value.enterCallDuring = flag2;
					goto IL_0ed9;
				case 7:
					value.nodeIndex = num2;
					return;
				case 91:
					if (4 <= b)
					{
						num = 90;
						break;
					}
					goto IL_121e;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 87;
						break;
					}
					goto IL_0cb3;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 16)
					{
						num = 74;
						break;
					}
					goto IL_0cb3;
				case 49:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_12c7;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 8)
					{
						num = 40;
						break;
					}
					goto IL_0cb3;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EOpenPhoneMode>(out *(EOpenPhoneMode*)((UIntPtr)(&eOpenPhoneMode)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 61;
						break;
					}
					goto IL_0cb3;
				case 28:
					value._grouptag = grouptag;
					goto IL_1052;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 13)
					{
						num = 27;
						break;
					}
					goto IL_0cb3;
				case 59:
					value._ID = iD;
					goto IL_0f80;
				case 54:
					value.waitOpen = flag4;
					goto IL_06f6;
				case 104:
					value.panelName = text;
					goto IL_07c0;
				case 83:
					value.showSkip = flag3;
					goto IL_04dd;
				case 84:
					value.panelName = text;
					goto IL_110d;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 76;
						break;
					}
					goto IL_0cb3;
				case 35:
					value.openPhoneMode = eOpenPhoneMode;
					goto IL_0538;
				case 22:
					num = ((value == null) ? 80 : 23);
					break;
				case 90:
					value._tag = text2;
					goto IL_121e;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 106;
						break;
					}
					goto IL_0cb3;
				case 71:
					value._UID = uID;
					goto IL_0e12;
				case 0:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_13de;
				case 115:
					value._inputPortValues = inputPortValues;
					goto IL_0fc4;
				case 108:
					if (7 <= b)
					{
						num = 84;
						break;
					}
					goto IL_110d;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_0cb3;
				case 3:
					if (10 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0da5;
				case 85:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 66;
						break;
					}
					goto IL_0cb3;
				case 36:
					{
						value.openCallPhone = flag;
						goto IL_0c5c;
					}
					IL_09ed:
					num = 107;
					break;
					IL_0fc4:
					num = 56;
					break;
					IL_0b8c:
					num = 109;
					break;
					IL_110d:
					num = 70;
					break;
					IL_132a:
					num = 93;
					break;
					IL_0f34:
					num = 57;
					break;
					IL_04c5:
					num = 60;
					break;
					IL_121e:
					num = 11;
					break;
					IL_0e12:
					num = 89;
					break;
					IL_07c0:
					num = 103;
					break;
					IL_04dd:
					num = 97;
					break;
					IL_0da5:
					num = 12;
					break;
					IL_13de:
					num = 39;
					break;
					IL_0d8c:
					num = 32;
					break;
					IL_10eb:
					num = 53;
					break;
					IL_0ed9:
					num = 44;
					break;
					IL_0cb3:
					num = 43;
					break;
					IL_0538:
					num = 21;
					break;
					IL_0b35:
					num = 38;
					break;
					IL_12c7:
					num = 2;
					break;
					IL_0d10:
					num = 79;
					break;
					IL_06f6:
					num = 81;
					break;
					IL_1052:
					num = 91;
					break;
					IL_0994:
					num = 73;
					break;
					IL_0a07:
					num = 5;
					break;
					IL_11a7:
					num = 108;
					break;
					IL_052c:
					num = 0;
					break;
					IL_0ba5:
					num = 1;
					break;
					IL_0c5c:
					num = 64;
					break;
					IL_080f:
					num = 75;
					break;
					IL_1185:
					num = 98;
					break;
					IL_0891:
					num = 3;
					break;
					IL_04a0:
					num = 62;
					break;
					IL_1151:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 88 : 13);
						break;
					}
					goto IL_0cb3;
					IL_0f80:
					num = 10;
					break;
					IL_0d38:
					num = 4;
					break;
				}
			}
		}
	}
}
