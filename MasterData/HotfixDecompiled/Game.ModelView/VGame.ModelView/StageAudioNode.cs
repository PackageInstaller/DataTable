namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("舞台音频", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame/Stage")]
	[Color("2b5d34", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class StageAudioNode : TriggerNode, IMemoryPackable<StageAudioNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class StageAudioNodeFormatter : MemoryPackFormatter<StageAudioNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StageAudioNode value)
			{
				StageAudioNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StageAudioNode value)
			{
				StageAudioNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("演员Key", 0)]
		[fsSerializeAs("actorKey")]
		[MemoryPackOrder(0)]
		public string actorKey = string.Empty;

		[Game.Base.UniScript.CanvasCore.Design.Name("状态名列表", 0)]
		[fsSerializeAs("states")]
		[MemoryPackOrder(1)]
		public List<string> states = new List<string>();

		[Game.Base.UniScript.CanvasCore.Design.Name("开始监听时若已在状态内则触发", 0)]
		[fsSerializeAs("fireOnStart")]
		[MemoryPackOrder(2)]
		public bool fireOnStart = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[NonSerialized]
		public StageAudioPlayer AudioPlayer;

		[NonSerialized]
		public int BoundStoryID;

		[NonSerialized]
		public Action<string> ReloadedHandler;

		[NonSerialized]
		public Action DisposeHandler;

		static StageAudioNode()
		{
			StageAudioNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1007_default;
			__obf_state_1007_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00b4;
			__obf_state_1007_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_1007_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StageAudioNode>())
				{
					goto __obf_state_1007_4;
				}
				goto IL_00e6;
			__obf_state_1007_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StageAudioNode[]>)(new ArrayFormatter<StageAudioNode>()));
				goto IL_00bf;
			__obf_state_1007_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StageAudioNode>)(new StageAudioNodeFormatter()));
				goto IL_00e6;
			__obf_state_1007_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1007_5;
				}
				goto IL_00b4;
			__obf_state_1007_2:
				if (!MemoryPackFormatterProvider.IsRegistered<StageAudioNode[]>())
				{
					goto __obf_state_1007_6;
				}
				goto IL_00bf;
			__obf_state_1007_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
					{
						goto __obf_state_1007_0;
					}
					return;
				}
			IL_00e6:
				goto __obf_state_1007_2;
			IL_00bf:
				goto __obf_state_1007_7;
			IL_00b4:
				goto __obf_state_1007_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StageAudioNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.actorKey);
			writer.WriteValue(in value.states);
			writer.WriteUnmanaged(in value.fireOnStart, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StageAudioNode? value)
		{
			int num = 47;
			int iD = default;
			byte b = default;
			List<string> list = default;
			Dictionary<string, object> inputPortValues = default;
			int num4 = default;
			bool flag = default;
			byte b2 = default;
			int num2 = default;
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
				case 9:
					value._ID = iD;
					goto IL_0731;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0210;
				case 22:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_051e;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0210;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 19;
						break;
					}
					goto IL_0210;
				case 46:
					if (6 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0890;
				case 27:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0a78;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_0210;
				case 6:
					if (9 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0598;
				case 71:
					num = ((value != null) ? 61 : 68);
					break;
				case 43:
					if (value != null)
					{
						goto IL_021c;
					}
					goto IL_08eb;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0210;
				case 59:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0210;
				case 73:
					value._inputPortValues = inputPortValues;
					goto IL_0890;
				case 63:
					value.nodeIndex = num4;
					return;
				case 2:
					value.actorKey = text3;
					goto IL_06c8;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 18 : 60);
					}
					else
					{
						num = 65;
					}
					break;
				case 58:
					value.fireOnStart = flag;
					goto IL_03ac;
				case 41:
					if (10 <= b)
					{
						num = 67;
						break;
					}
					return;
				case 39:
					if (10 <= b)
					{
						num = 63;
						break;
					}
					return;
				case 52:
					value._name = text;
					goto IL_034f;
				case 16:
					if (3 <= b)
					{
						num = 64;
						break;
					}
					goto IL_029a;
				case 17:
					value.fireOnStart = flag;
					goto IL_0598;
				case 60:
					num3 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0cb5;
				case 23:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 20;
						break;
					}
					goto IL_0210;
				case 34:
					value._UID = uID;
					goto IL_04a6;
				case 44:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0463;
				case 5:
					num = ((b <= b2) ? 71 : 29);
					break;
				case 18:
					num3 = 10;
					goto IL_0cb5;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_051e;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 57;
						break;
					}
					goto IL_0210;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0210;
				case 65:
					value = null;
					return;
				case 50:
					value._tag = text2;
					goto IL_0366;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_0210;
				case 30:
					value.states = list;
					goto IL_0c52;
				case 42:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_06c8;
				case 67:
					value.nodeIndex = num4;
					return;
				case 66:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 59;
						break;
					}
					goto IL_0210;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_0210;
				case 48:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					goto IL_03ac;
				case 31:
					value._UID = uID;
					goto IL_0a01;
				case 62:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.actorKey = text3;
					value.states = list;
					value.fireOnStart = flag;
					value.nodeIndex = num4;
					return;
				case 21:
					if (7 <= b)
					{
						num = 74;
						break;
					}
					goto IL_069f;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_0210;
				case 3:
					if (8 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0394;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0210;
				case 64:
					value._grouptag = grouptag;
					goto IL_029a;
				case 33:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0388;
				case 68:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					text3 = null;
					list = null;
					flag = (byte)(0) != 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07e3;
				case 51:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0731;
				case 32:
					value._tag = text2;
					goto IL_0388;
				case 35:
					if (8 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0c52;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 9)
					{
						num = 49;
						break;
					}
					goto IL_0210;
				case 36:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_04a6;
				case 4:
					value._grouptag = grouptag;
					goto IL_0a78;
				case 1:
					value.states = list;
					goto IL_0394;
				case 37:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_034f;
				case 56:
					b2 = (byte)num2;
					num = ((b != b2) ? 5 : 70);
					break;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num4)));
					goto IL_08eb;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					ExprUtility.Add((-201418147), (201418157));
					goto IL_0210;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_0210;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StageAudioNode)), ((b2)), ((b)));
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 40;
						break;
					}
					goto IL_0210;
				case 57:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 0;
						break;
					}
					goto IL_0210;
				case 12:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0aae;
				case 53:
					value._ID = iD;
					goto IL_0aae;
				case 72:
					value = new StageAudioNode();
					num = (MemoryPackSerializer.release ? 36 : 55);
					break;
				case 74:
					value.actorKey = text3;
					goto IL_069f;
				case 61:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.actorKey;
					list = value.states;
					flag = value.fireOnStart;
					num4 = value.nodeIndex;
					goto IL_07e3;
				case 75:
					if (4 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0366;
				case 69:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.actorKey;
					list = value.states;
					flag = value.fireOnStart;
					num4 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_021c;
				case 11:
					value._name = text;
					goto IL_0463;
				case 70:
					num = ((value == null) ? 28 : 69);
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 9)
					{
						num = 15;
						break;
					}
					goto IL_0210;
				case 55:
					{
						if ((1) <= b)
						{
							num = 31;
							break;
						}
						goto IL_0a01;
					}
					IL_0cb5:
					num2 = num3;
					num = 56;
					break;
					IL_029a:
					num = 33;
					break;
					IL_034f:
					num = 27;
					break;
					IL_0aae:
					num = 46;
					break;
					IL_051e:
					num = 42;
					break;
					IL_03ac:
					num = 41;
					break;
					IL_0a78:
					num = 75;
					break;
					IL_0890:
					num = 21;
					break;
					IL_07e3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 66);
						break;
					}
					goto IL_0210;
					IL_06c8:
					num = 3;
					break;
					IL_0388:
					num = 51;
					break;
					IL_0394:
					num = 48;
					break;
					IL_0731:
					num = 22;
					break;
					IL_069f:
					num = 35;
					break;
					IL_0a01:
					num = 44;
					break;
					IL_021c:
					num = 62;
					break;
					IL_08eb:
					num = 72;
					break;
					IL_0c52:
					num = 6;
					break;
					IL_0366:
					num = 12;
					break;
					IL_0210:
					num = 43;
					break;
					IL_0598:
					num = 39;
					break;
					IL_0463:
					num = 16;
					break;
					IL_04a6:
					num = 37;
					break;
				}
			}
		}
	}
}
