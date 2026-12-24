namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("Display相机", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("b40000", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplayCameraNode : CutsceneNodeBase, IMemoryPackable<DisplayCameraNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplayCameraNodeFormatter : MemoryPackFormatter<DisplayCameraNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayCameraNode value)
			{
				DisplayCameraNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplayCameraNode value)
			{
				DisplayCameraNode.Deserialize(ref reader, ref value);
			}
		}

		public const string CutscenePrefabPath = "Display/DisplayCamera.prefab";

		[Game.Base.UniScript.CanvasCore.Design.Name("对应角色槽位", 0)]
		[fsSerializeAs("slotIndices")]
		[MemoryPackOrder(1)]
		public List<int> slotIndices = new List<int>();

		[Game.Base.UniScript.CanvasCore.Design.Name("摄像机槽位", 0)]
		[fsSerializeAs("cameraSlotIndex")]
		[MemoryPackOrder(2)]
		public int cameraSlotIndex;

		[Game.Base.UniScript.CanvasCore.Design.Name("播放模式", 0)]
		[fsSerializeAs("wrapMode")]
		[MemoryPackOrder(3)]
		public Cutscene.WrapMode wrapMode;

		public override bool blockOnPrepare => (byte)(1) != 0;

		static DisplayCameraNode()
		{
			DisplayCameraNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_952_default;
			__obf_state_952_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_952_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayCameraNode>)(new DisplayCameraNodeFormatter()));
				goto IL_0113;
			__obf_state_952_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Cutscene.WrapMode>)(new UnmanagedFormatter<Cutscene.WrapMode>()));
				goto IL_015f;
			__obf_state_952_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayCameraNode[]>)(new ArrayFormatter<DisplayCameraNode>()));
				goto IL_016a;
			__obf_state_952_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_952_0;
				}
				return;
			__obf_state_952_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_952_7;
				}
				goto IL_0108;
			__obf_state_952_8:
				if (!MemoryPackFormatterProvider.IsRegistered<Cutscene.WrapMode>())
				{
					goto __obf_state_952_6;
				}
				goto IL_015f;
			__obf_state_952_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayCameraNode>())
				{
					goto __obf_state_952_4;
				}
				goto IL_0113;
			__obf_state_952_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0108;
			__obf_state_952_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_952_10;
				}
				goto IL_00fd;
			__obf_state_952_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_00fd;
			__obf_state_952_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DisplayCameraNode[]>())
					{
						goto __obf_state_952_5;
					}
					goto IL_016a;
				}
			IL_016a:
				goto __obf_state_952_2;
			IL_00fd:
				goto __obf_state_952_8;
			IL_015f:
				goto __obf_state_952_1;
			IL_0113:
				goto __obf_state_952_3;
			IL_0108:
				goto __obf_state_952_9;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayCameraNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (14) : (14));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.res);
			writer.WriteValue(in value.slotIndices);
			writer.WriteUnmanaged(in value.cameraSlotIndex, in value.wrapMode, in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplayCameraNode? value)
		{
			int num = 68;
			byte b = default;
			int num2 = default;
			List<string> hideGoList = default;
			byte b2 = default;
			int num5 = default;
			int iD = default;
			int num3 = default;
			List<int> list = default;
			Dictionary<string, object> inputPortValues = default;
			Cutscene.WrapMode wrapMode = default;
			int graphIndex = default;
			List<string> showGoList = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string text3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 22:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0329;
				case 15:
					if (9 <= b)
					{
						num = 90;
						break;
					}
					goto IL_0c89;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 11)
					{
						num = 54;
						break;
					}
					goto IL_1111;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 13)
					{
						num = 93;
						break;
					}
					goto IL_1111;
				case 25:
					b2 = (byte)num5;
					num = ((b == b2) ? 45 : 3);
					break;
				case 46:
					value = new DisplayCameraNode();
					num = (MemoryPackSerializer.release ? 64 : 40);
					break;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_1111;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 78;
						break;
					}
					goto IL_1111;
				case 96:
					value.cameraSlotIndex = num3;
					goto IL_10c6;
				case 52:
					value.HideGoList = hideGoList;
					goto IL_025e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 66 : 80);
					}
					else
					{
						num = 65;
					}
					break;
				case 1:
					value.nodeIndex = num2;
					goto IL_021e;
				case 33:
					value.slotIndices = list;
					goto IL_0f52;
				case 75:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					list = value.slotIndices;
					num3 = value.cameraSlotIndex;
					wrapMode = value.wrapMode;
					num2 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_0ad8;
				case 58:
					value._UID = uID;
					goto IL_0292;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
						num = 4;
						break;
					}
					goto IL_1111;
				case 55:
					if (value == null)
					{
						goto IL_0507;
					}
					goto IL_0744;
				case 91:
					if (11 <= b)
					{
						num = 1;
						break;
					}
					goto IL_021e;
				case 45:
					num = ((value != null) ? 20 : 14);
					break;
				case 29:
					value.GraphIndex = graphIndex;
					goto IL_0329;
				case 10:
					num = ((value != null) ? 75 : 47);
					break;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_0b50;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
						num = 67;
						break;
					}
					goto IL_1111;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Cutscene.WrapMode>(out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)));
					if (b != 10)
					{
						num = 44;
						break;
					}
					goto IL_1111;
				case 42:
					value._grouptag = grouptag;
					goto IL_031d;
				case 90:
					value.cameraSlotIndex = num3;
					goto IL_0c89;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Cutscene.WrapMode>(out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)));
					if (b != 10)
					{
						num = 51;
						break;
					}
					goto IL_1111;
				case 48:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplayCameraNode)), ((b2)), ((b)));
					return;
				case 99:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 82;
						break;
					}
					goto IL_1111;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					ExprUtility.Add((1343776737), (-1343776723));
					goto IL_1111;
				case 49:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 5;
						break;
					}
					goto IL_1111;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_1111;
				case 87:
					value.wrapMode = wrapMode;
					goto IL_0ec4;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_1111;
				case 24:
					value._grouptag = grouptag;
					goto IL_0738;
				case 23:
					if (9 <= b)
					{
						num = 96;
						break;
					}
					goto IL_10c6;
				case 11:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 74;
						break;
					}
					return;
				case 6:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_1111;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 99;
						break;
					}
					goto IL_1111;
				case 83:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0656;
				case 72:
					value._ID = iD;
					goto IL_06ea;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 81;
						break;
					}
					goto IL_1111;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0abd;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_1111;
				case 0:
					if (11 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0575;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_1111;
				case 89:
					value.HideGoList = hideGoList;
					goto IL_02d4;
				case 80:
					num4 = 14;
					goto IL_1187;
				case 62:
					value._tag = text2;
					goto IL_0fc8;
				case 69:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text3;
					value.slotIndices = list;
					value.cameraSlotIndex = num3;
					value.wrapMode = wrapMode;
					value.nodeIndex = num2;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 27:
					if (14 <= b)
					{
						num = 61;
						break;
					}
					return;
				case 97:
					if (8 <= b)
					{
						num = 76;
						break;
					}
					goto IL_05de;
				case 9:
					if (6 <= b)
					{
						num = 88;
						break;
					}
					goto IL_105a;
				case 47:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					text3 = null;
					list = null;
					num3 = 0;
					wrapMode = (Cutscene.WrapMode)ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					graphIndex = 0;
					hideGoList = null;
					showGoList = null;
					goto IL_0ad8;
				case 30:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 63;
						break;
					}
					goto IL_05f6;
				case 26:
					value.wrapMode = wrapMode;
					goto IL_040b;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != (12))
					{
						num = 35;
						break;
					}
					goto IL_1111;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_1111;
				case 61:
					value.ShowGoList = showGoList;
					return;
				case 94:
					value.res = text3;
					goto IL_0f5e;
				case 31:
					value.res = text3;
					goto IL_0656;
				case 28:
					if (5 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0ff6;
				case 3:
					num = ((b <= b2) ? 10 : 48);
					break;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_1111;
				case 77:
					if (5 <= b)
					{
						num = 72;
						break;
					}
					goto IL_06ea;
				case 76:
					value.slotIndices = list;
					goto IL_05de;
				case 71:
					if (7 <= b)
					{
						num = 94;
						break;
					}
					goto IL_0f5e;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != (12))
					{
						num = 34;
						break;
					}
					goto IL_1111;
				case 53:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 70;
						break;
					}
					goto IL_076c;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 11)
					{
						num = 86;
						break;
					}
					goto IL_1111;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, Cutscene.WrapMode, int, int>(out *(int*)((UIntPtr)(&num3)), out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_0507;
				case 20:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					list = value.slotIndices;
					num3 = value.cameraSlotIndex;
					wrapMode = value.wrapMode;
					num2 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Cutscene.WrapMode>(out *(Cutscene.WrapMode*)((UIntPtr)(&wrapMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_0744;
				case 13:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0b50;
				case 95:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 87;
						break;
					}
					goto IL_0ec4;
				case 66:
					num4 = ExprUtility.Add((1343776737), (-1343776723));
					goto IL_1187;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 98;
						break;
					}
					goto IL_1111;
				case 64:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 58;
						break;
					}
					goto IL_0292;
				case 21:
					value._UID = uID;
					goto IL_0abd;
				case 19:
					if (2 <= b)
					{
						num = 92;
						break;
					}
					goto IL_10f7;
				case 65:
					value = null;
					return;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 16;
						break;
					}
					goto IL_1111;
				case 84:
					if (8 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0f52;
				case 82:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 56;
						break;
					}
					goto IL_1111;
				case 59:
					if (4 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0fc8;
				case 92:
					value._name = text;
					goto IL_10f7;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 13)
					{
						num = 37;
						break;
					}
					goto IL_1111;
				case 79:
					if (10 <= b)
					{
						num = 26;
						break;
					}
					goto IL_040b;
				case 2:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0662;
				case 88:
					value._inputPortValues = inputPortValues;
					goto IL_105a;
				case 70:
					value._tag = text2;
					goto IL_076c;
				case 73:
					value._ID = iD;
					goto IL_0ff6;
				case 39:
					if (13 <= b)
					{
						num = 89;
						break;
					}
					goto IL_02d4;
				case 43:
					if (13 <= b)
					{
						num = 52;
						break;
					}
					goto IL_025e;
				case 85:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0738;
				case 12:
					value._name = text;
					goto IL_0662;
				case 18:
					value.nodeIndex = num2;
					goto IL_0575;
				case 60:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_031d;
				case 63:
					value.GraphIndex = graphIndex;
					goto IL_05f6;
				case 74:
					value.ShowGoList = showGoList;
					return;
				case 93:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
						if (b != ExprUtility.Add((1343776737), (-1343776723)))
						{
						}
						goto IL_1111;
					}
					IL_0329:
					num = 39;
					break;
					IL_0662:
					num = 60;
					break;
					IL_031d:
					num = 59;
					break;
					IL_10f7:
					num = 85;
					break;
					IL_025e:
					num = 11;
					break;
					IL_0b50:
					num = 71;
					break;
					IL_076c:
					num = 28;
					break;
					IL_10c6:
					num = 79;
					break;
					IL_0c89:
					num = 95;
					break;
					IL_0ff6:
					num = 9;
					break;
					IL_0f5e:
					num = 84;
					break;
					IL_0744:
					num = 69;
					break;
					IL_040b:
					num = 91;
					break;
					IL_0507:
					num = 46;
					break;
					IL_05f6:
					num = 43;
					break;
					IL_105a:
					num = 83;
					break;
					IL_05de:
					num = 15;
					break;
					IL_0fc8:
					num = 77;
					break;
					IL_1187:
					num5 = num4;
					num = 25;
					break;
					IL_02d4:
					num = 27;
					break;
					IL_0292:
					num = 19;
					break;
					IL_0575:
					num = 30;
					break;
					IL_0ad8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 36 : 7);
						break;
					}
					goto IL_1111;
					IL_0abd:
					num = 2;
					break;
					IL_06ea:
					num = 13;
					break;
					IL_1111:
					num = 55;
					break;
					IL_0656:
					num = 97;
					break;
					IL_0f52:
					num = 23;
					break;
					IL_021e:
					num = 22;
					break;
					IL_0738:
					num = 53;
					break;
					IL_0ec4:
					num = 0;
					break;
				}
			}
		}
	}
}
