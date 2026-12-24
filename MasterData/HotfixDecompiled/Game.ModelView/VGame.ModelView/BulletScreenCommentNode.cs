namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("弹幕节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("58789d", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class BulletScreenCommentNode : AGlobalScriptBase, IMemoryPackable<BulletScreenCommentNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class BulletScreenCommentNodeFormatter : MemoryPackFormatter<BulletScreenCommentNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BulletScreenCommentNode value)
			{
				BulletScreenCommentNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BulletScreenCommentNode value)
			{
				BulletScreenCommentNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowInput input;

		[NonSerialized]
		public FlowOutput output;

		[fsSerializeAs("BulletID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("弹幕ID", 0)]
		[MemoryPackOrder(1)]
		public int BulletID;

		[fsSerializeAs("Open")]
		[Game.Base.UniScript.CanvasCore.Design.Name("开关", 0)]
		[MemoryPackOrder(2)]
		public bool Open = (byte)(1) != 0;

		[fsSerializeAs("TopOffsetY")]
		[Game.Base.UniScript.CanvasCore.Design.Name("顶部弹幕Y偏移", 0)]
		[MemoryPackOrder(3)]
		public int TopOffsetY;

		[fsSerializeAs("ShowBottom")]
		[Game.Base.UniScript.CanvasCore.Design.Name("显示输入弹幕", 0)]
		[MemoryPackOrder(4)]
		public bool ShowBottom;

		[fsSerializeAs("ShowGiftBtn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("显示礼物按钮", 0)]
		[MemoryPackOrder(5)]
		public bool ShowGiftBtn;

		static BulletScreenCommentNode()
		{
			BulletScreenCommentNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_888_default;
			__obf_state_888_5:
				if (!MemoryPackFormatterProvider.IsRegistered<BulletScreenCommentNode[]>())
				{
					goto __obf_state_888_4;
				}
				goto IL_0093;
			__obf_state_888_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BulletScreenCommentNode[]>)(new ArrayFormatter<BulletScreenCommentNode>()));
				goto IL_0093;
			__obf_state_888_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_888_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_888_1;
				}
				return;
			__obf_state_888_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BulletScreenCommentNode>)(new BulletScreenCommentNodeFormatter()));
				goto IL_00b4;
			__obf_state_888_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<BulletScreenCommentNode>())
					{
						goto __obf_state_888_2;
					}
					goto IL_00b4;
				}
			IL_00b4:
				goto __obf_state_888_5;
			IL_0093:
				goto __obf_state_888_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BulletScreenCommentNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (12) : ExprUtility.Xor((-2121671537), (-2121671549)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.BulletID, in value.Open, in value.TopOffsetY, in value.ShowBottom, in value.ShowGiftBtn, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BulletScreenCommentNode? value)
		{
			int num = 57;
			bool showBottom = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			int num4 = default;
			int bulletID = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool open = default;
			int topOffsetY = default;
			bool showGiftBtn = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showBottom)));
					if (b != 10)
					{
						num = 48;
						break;
					}
					goto IL_0e32;
				case 19:
					num = ((value == null) ? 60 : 13);
					break;
				case 41:
					value.nodeIndex = num2;
					return;
				case 54:
					b2 = (byte)num4;
					num = ((b != b2) ? 6 : 19);
					break;
				case 49:
					if (8 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0870;
				case 34:
					num3 = 12;
					goto IL_0f2a;
				case 16:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(BulletScreenCommentNode)), ((b2)), ((b)));
					return;
				case 69:
					value.BulletID = bulletID;
					goto IL_09d9;
				case 3:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.BulletID = bulletID;
					value.Open = open;
					value.TopOffsetY = topOffsetY;
					value.ShowBottom = showBottom;
					value.ShowGiftBtn = showGiftBtn;
					value.nodeIndex = num2;
					return;
				case 36:
					value.ShowGiftBtn = showGiftBtn;
					goto IL_0a43;
				case 87:
					value._UID = uID;
					goto IL_0ba4;
				case 64:
					value.ShowBottom = showBottom;
					goto IL_0a6e;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_0e32;
				case 55:
					value.Open = open;
					goto IL_0870;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0e32;
				case 86:
					value.TopOffsetY = topOffsetY;
					goto IL_05ba;
				case 35:
					value._name = text;
					goto IL_0674;
				case 10:
					value._grouptag = grouptag;
					goto IL_0925;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_0506;
				case 63:
					value.Open = open;
					goto IL_0800;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&bulletID)));
					if (b != 7)
					{
						num = 12;
						break;
					}
					goto IL_0e32;
				case 39:
					value._inputPortValues = inputPortValues;
					goto IL_0408;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 62;
						break;
					}
					goto IL_0e32;
				case 43:
					value._ID = iD;
					goto IL_047e;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_0e32;
				case 23:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					goto IL_047e;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0e32;
				case 6:
					num = ((b <= b2) ? 73 : 16);
					break;
				case 68:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0925;
				case 80:
					if ((1) <= b)
					{
						num = 82;
						break;
					}
					goto IL_0e67;
				case 29:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0674;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&open)));
					if (b != 8)
					{
						num = 53;
						break;
					}
					goto IL_0e32;
				case 65:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					bulletID = value.BulletID;
					open = value.Open;
					topOffsetY = value.TopOffsetY;
					showBottom = value.ShowBottom;
					showGiftBtn = value.ShowGiftBtn;
					num2 = value.nodeIndex;
					goto IL_01db;
				case 9:
					value._grouptag = grouptag;
					goto IL_0b28;
				case 2:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					bulletID = 0;
					open = (byte)(0) != 0;
					topOffsetY = 0;
					showBottom = (byte)(0) != 0;
					showGiftBtn = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01db;
				case 18:
					if (7 <= b)
					{
						num = 85;
						break;
					}
					goto IL_048a;
				case 33:
					value._tag = text2;
					goto IL_0f12;
				case 0:
					if (7 <= b)
					{
						num = 69;
						break;
					}
					goto IL_09d9;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_0e32;
				case 51:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0b28;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&topOffsetY)));
					if (b != 9)
					{
						num = 11;
						break;
					}
					goto IL_0e32;
				case 47:
					value._ID = iD;
					goto IL_068c;
				case 38:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 70;
						break;
					}
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showBottom)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 56;
						break;
					}
					goto IL_0e32;
				case 75:
					if (8 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0800;
				case 32:
					if (10 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0a6e;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_0e32;
				case 73:
					num = ((value == null) ? 2 : 65);
					break;
				case 77:
					value._name = text;
					goto IL_01cf;
				case 14:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0408;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_0e32;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showGiftBtn)));
					if (b != 11)
					{
						num = 67;
						break;
					}
					goto IL_0e32;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&open)));
					if (b != 8)
					{
						num = 45;
						break;
					}
					goto IL_0e32;
				case 82:
					value._UID = uID;
					goto IL_0e67;
				case 74:
					if (2 <= b)
					{
						num = 77;
						break;
					}
					goto IL_01cf;
				case 66:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 31;
						break;
					}
					goto IL_0e32;
				case 85:
					value.BulletID = bulletID;
					goto IL_048a;
				case 84:
					value.TopOffsetY = topOffsetY;
					goto IL_0f1e;
				case 70:
					value.nodeIndex = num2;
					return;
				case 83:
					value = null;
					return;
				case 17:
					if (9 <= b)
					{
						num = 86;
						break;
					}
					goto IL_05ba;
				case 1:
					if (10 <= b)
					{
						num = 76;
						break;
					}
					goto IL_0a0b;
				case 24:
					value._tag = text2;
					goto IL_03d9;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_0e32;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_0e32;
				case 27:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_03d9;
				case 81:
					value = new BulletScreenCommentNode();
					num = ((!MemoryPackSerializer.release) ? 79 : 80);
					break;
				case 76:
					value.ShowBottom = showBottom;
					goto IL_0a0b;
				case 72:
					num3 = 12;
					goto IL_0f2a;
				case 58:
					if (11 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0a43;
				case 21:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0f12;
				case 40:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 41;
						break;
					}
					return;
				case 59:
					value.ShowGiftBtn = showGiftBtn;
					goto IL_06b4;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showGiftBtn)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 71;
						break;
					}
					goto IL_0e32;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 72 : 34);
					}
					else
					{
						num = 83;
					}
					break;
				case 60:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int, bool, bool, int>(out *(int*)((UIntPtr)(&bulletID)), out *(bool*)((UIntPtr)(&open)), out *(int*)((UIntPtr)(&topOffsetY)), out *(bool*)((UIntPtr)(&showBottom)), out *(bool*)((UIntPtr)(&showGiftBtn)), out *(int*)((UIntPtr)(&num2)));
					goto IL_06ec;
				case 78:
					if (11 <= b)
					{
						num = 59;
						break;
					}
					goto IL_06b4;
				case 50:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_068c;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (12))
					{
					}
					goto IL_0e32;
				case 13:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					bulletID = value.BulletID;
					open = value.Open;
					topOffsetY = value.TopOffsetY;
					showBottom = value.ShowBottom;
					showGiftBtn = value.ShowGiftBtn;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&bulletID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&open)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&topOffsetY)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showBottom)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showGiftBtn)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0975;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_0e32;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&bulletID)));
					if (b != 7)
					{
						num = 26;
						break;
					}
					goto IL_0e32;
				case 37:
					if (value == null)
					{
						goto IL_06ec;
					}
					goto IL_0975;
				case 79:
					if ((1) <= b)
					{
						num = 87;
						break;
					}
					goto IL_0ba4;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&topOffsetY)));
					if (b != 9)
					{
						num = 22;
						break;
					}
					goto IL_0e32;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0e32;
				case 61:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0506;
				case 42:
					{
						if (9 <= b)
						{
							num = 84;
							break;
						}
						goto IL_0f1e;
					}
					IL_09d9:
					num = 75;
					break;
					IL_0e67:
					num = 29;
					break;
					IL_0975:
					num = 3;
					break;
					IL_06ec:
					num = 81;
					break;
					IL_0f2a:
					num4 = num3;
					num = 54;
					break;
					IL_06b4:
					num = 40;
					break;
					IL_0870:
					num = 17;
					break;
					IL_047e:
					num = 14;
					break;
					IL_0408:
					num = 18;
					break;
					IL_03d9:
					num = 23;
					break;
					IL_0a0b:
					num = 58;
					break;
					IL_0f1e:
					num = 32;
					break;
					IL_0800:
					num = 42;
					break;
					IL_0506:
					num = 0;
					break;
					IL_0925:
					num = 27;
					break;
					IL_01cf:
					num = 51;
					break;
					IL_0674:
					num = 68;
					break;
					IL_05ba:
					num = 1;
					break;
					IL_0e32:
					num = 37;
					break;
					IL_068c:
					num = 61;
					break;
					IL_0a6e:
					num = 78;
					break;
					IL_0f12:
					num = 50;
					break;
					IL_048a:
					num = 49;
					break;
					IL_0b28:
					num = 21;
					break;
					IL_01db:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 66 : 46);
						break;
					}
					goto IL_0e32;
					IL_0ba4:
					num = 74;
					break;
					IL_0a43:
					num = 38;
					break;
				}
			}
		}
	}
}
