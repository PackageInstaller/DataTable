namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("根据传入的角色播放cutscene节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class PlayCutsceneByCharacterNode : CutsceneNodeBase, IMemoryPackable<PlayCutsceneByCharacterNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class PlayCutsceneByCharacterNodeFormatter : MemoryPackFormatter<PlayCutsceneByCharacterNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PlayCutsceneByCharacterNode value)
			{
				PlayCutsceneByCharacterNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PlayCutsceneByCharacterNode value)
			{
				PlayCutsceneByCharacterNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<int> characterInput;

		private int selectedDialogueIndex = -1;

		private List<string> cutsceneList = new List<string>();

		public new Cutscene cutscene { get; set; }

		public new GameObject cutscenePrefab { get; set; }

		public override bool blockOnPrepare => (byte)(1) != 0;

		static PlayCutsceneByCharacterNode()
		{
			PlayCutsceneByCharacterNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_991_default;
			__obf_state_991_7:
				if (!MemoryPackFormatterProvider.IsRegistered<PlayCutsceneByCharacterNode[]>())
				{
					goto __obf_state_991_4;
				}
				goto IL_007c;
			__obf_state_991_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PlayCutsceneByCharacterNode>)(new PlayCutsceneByCharacterNodeFormatter()));
				goto IL_00ae;
			__obf_state_991_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_991_0;
				}
				goto IL_00b9;
			__obf_state_991_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_991_3;
				}
				return;
			__obf_state_991_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PlayCutsceneByCharacterNode>())
				{
					goto __obf_state_991_5;
				}
				goto IL_00ae;
			__obf_state_991_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00b9;
			__obf_state_991_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_991_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<PlayCutsceneByCharacterNode[]>)(new ArrayFormatter<PlayCutsceneByCharacterNode>()));
					goto IL_007c;
				}
			IL_00ae:
				goto __obf_state_991_7;
			IL_007c:
				goto __obf_state_991_2;
			IL_00b9:
				goto __obf_state_991_6;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PlayCutsceneByCharacterNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PlayCutsceneByCharacterNode? value)
		{
			int num = 55;
			int iD = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			List<string> hideGoList = default;
			List<string> showGoList = default;
			Dictionary<string, object> inputPortValues = default;
			int graphIndex = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text3 = default;
			string text = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_0b2c;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 71;
						break;
					}
					goto IL_0b2c;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
						num = 52;
						break;
					}
					goto IL_0b2c;
				case 77:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 18;
						break;
					}
					goto IL_0b2c;
				case 56:
					num = ((b <= b2) ? 23 : 11);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 50 : 6);
					}
					else
					{
						num = 64;
					}
					break;
				case 33:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 67;
						break;
					}
					goto IL_0ddb;
				case 9:
					value._UID = uID;
					goto IL_09b2;
				case 44:
					value.HideGoList = hideGoList;
					goto IL_0339;
				case 16:
					if (4 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0216;
				case 10:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_0b2c;
				case 22:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0976;
				case 58:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0365;
				case 64:
					value = null;
					return;
				case 61:
					if (9 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0da8;
				case 26:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0d56;
				case 69:
					if (11 <= b)
					{
						num = 59;
						break;
					}
					return;
				case 46:
					value.nodeIndex = num2;
					goto IL_02d5;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					_ = 11;
					goto IL_0b2c;
				case 7:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_04ba;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
					}
					goto IL_0b2c;
				case 76:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_03e7;
				case 68:
					if (10 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0339;
				case 74:
					value._grouptag = grouptag;
					goto IL_0db4;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_0387;
				case 3:
					value._ID = iD;
					goto IL_075b;
				case 53:
					if (8 <= b)
					{
						num = 65;
						break;
					}
					goto IL_096a;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0b2c;
				case 67:
					value.HideGoList = hideGoList;
					goto IL_0ddb;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_028c;
				case 62:
					uID = null;
					text2 = null;
					grouptag = null;
					text3 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					text = null;
					num2 = 0;
					graphIndex = 0;
					hideGoList = null;
					showGoList = null;
					goto IL_08a1;
				case 60:
					if (8 <= b)
					{
						num = 46;
						break;
					}
					goto IL_02d5;
				case 45:
					if (value != null)
					{
						goto IL_0178;
					}
					goto IL_0387;
				case 65:
					value.nodeIndex = num2;
					goto IL_096a;
				case 4:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.res;
					num2 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_0178;
				case 20:
					value._name = text2;
					goto IL_04ba;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
						num = 80;
						break;
					}
					goto IL_0b2c;
				case 39:
					value._grouptag = grouptag;
					goto IL_0365;
				case 2:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.res;
					num2 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_08a1;
				case 28:
					value.res = text;
					goto IL_01c9;
				case 71:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 32;
						break;
					}
					goto IL_0b2c;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0b2c;
				case 72:
					b2 = (byte)num4;
					num = ((b == b2) ? 66 : 56);
					break;
				case 23:
					num = ((value == null) ? 62 : 2);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 77;
						break;
					}
					goto IL_0b2c;
				case 70:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0b2c;
				case 1:
					if (3 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0db4;
				case 12:
					value = new PlayCutsceneByCharacterNode();
					num = (MemoryPackSerializer.release ? 76 : 25);
					break;
				case 79:
					value.GraphIndex = graphIndex;
					goto IL_0da8;
				case 6:
					num3 = 11;
					goto IL_0de7;
				case 57:
					if (11 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 40:
					value._name = text2;
					goto IL_05c6;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 70;
						break;
					}
					goto IL_0b2c;
				case 50:
					num3 = 11;
					goto IL_0de7;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_0976;
				case 34:
					if (9 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0c1b;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_0b2c;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 10)
					{
						num = 36;
						break;
					}
					goto IL_0b2c;
				case 49:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0bb7;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PlayCutsceneByCharacterNode)), ((b2)), ((b)));
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0b2c;
				case 81:
					value.GraphIndex = graphIndex;
					goto IL_0c1b;
				case 66:
					num = ((value != null) ? 4 : 43);
					break;
				case 48:
					value.ShowGoList = showGoList;
					return;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 10)
					{
						num = 13;
						break;
					}
					goto IL_0b2c;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 9)
					{
						num = 42;
						break;
					}
					goto IL_0b2c;
				case 27:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					goto IL_01c9;
				case 73:
					value._tag = text3;
					goto IL_0216;
				case 25:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_09b2;
				case 47:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_05c6;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 35;
						break;
					}
					goto IL_0b2c;
				case 14:
					value._tag = text3;
					goto IL_0d56;
				case 78:
					if (5 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0393;
				case 41:
					value._UID = uID;
					goto IL_03e7;
				case 54:
					value.res = text;
					goto IL_0bb7;
				case 0:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text3;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text;
					value.nodeIndex = num2;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 29:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_075b;
				case 63:
					value._ID = iD;
					goto IL_0393;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 15;
						break;
					}
					goto IL_0b2c;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 9)
					{
						num = 75;
						break;
					}
					goto IL_0b2c;
				case 17:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_028c;
				case 59:
					{
						value.ShowGoList = showGoList;
						return;
					}
					IL_0387:
					num = 12;
					break;
					IL_0db4:
					num = 16;
					break;
					IL_09b2:
					num = 47;
					break;
					IL_0393:
					num = 22;
					break;
					IL_03e7:
					num = 7;
					break;
					IL_04ba:
					num = 1;
					break;
					IL_02d5:
					num = 61;
					break;
					IL_0bb7:
					num = 60;
					break;
					IL_0ddb:
					num = 57;
					break;
					IL_0c1b:
					num = 33;
					break;
					IL_05c6:
					num = 58;
					break;
					IL_0d56:
					num = 29;
					break;
					IL_0de7:
					num4 = num3;
					num = 72;
					break;
					IL_0da8:
					num = 68;
					break;
					IL_0365:
					num = 26;
					break;
					IL_0b2c:
					num = 45;
					break;
					IL_0976:
					num = 49;
					break;
					IL_01c9:
					num = 53;
					break;
					IL_0178:
					num = 0;
					break;
					IL_08a1:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 37 : 30);
						break;
					}
					goto IL_0b2c;
					IL_0216:
					num = 78;
					break;
					IL_028c:
					num = 27;
					break;
					IL_0339:
					num = 69;
					break;
					IL_096a:
					num = 34;
					break;
					IL_075b:
					num = 17;
					break;
				}
			}
		}
	}
}
