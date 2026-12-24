namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("宿舍交互", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplayDormNode : TriggerNode, IMemoryPackable<DisplayDormNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplayDormNodeFormatter : MemoryPackFormatter<DisplayDormNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayDormNode value)
			{
				DisplayDormNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplayDormNode value)
			{
				DisplayDormNode.Deserialize(ref reader, ref value);
			}
		}

		public const int CameraSlotLive = 0;

		public const int CameraSlotAShow = 1;

		public const int CameraSlotALobbyShow = 2;

		public const int CameraSlotAVisitShow = 3;

		public const int CameraSlotBShow = 4;

		public const int CameraSlotEmpty = 5;

		[NonSerialized]
		public FlowOutput liveOutput;

		[NonSerialized]
		public FlowOutput aShowOutput;

		[NonSerialized]
		public FlowOutput aLobbyShowOutput;

		[NonSerialized]
		public FlowOutput aVisitOutput;

		[NonSerialized]
		public FlowOutput bShowOutput;

		[NonSerialized]
		public FlowOutput emptyOutput;

		[NonSerialized]
		[MemoryPackIgnore]
		public Dictionary<int, GameObject> acquiredCharacters = new Dictionary<int, GameObject>();

		static DisplayDormNode()
		{
			DisplayDormNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_954_default;
			__obf_state_954_3:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayDormNode[]>())
				{
					goto __obf_state_954_5;
				}
				goto IL_0062;
			__obf_state_954_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_954_1;
				}
				return;
			__obf_state_954_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayDormNode>())
				{
					goto __obf_state_954_4;
				}
				goto IL_0026;
			__obf_state_954_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayDormNode[]>)(new ArrayFormatter<DisplayDormNode>()));
				goto IL_0062;
			__obf_state_954_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_954_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayDormNode>)(new DisplayDormNodeFormatter()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_954_3;
			IL_0062:
				goto __obf_state_954_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayDormNode? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplayDormNode? value)
		{
			int num = 26;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_04fa;
				case 40:
					value._grouptag = grouptag;
					goto IL_027a;
				case 44:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0662;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_03bc;
				case 37:
					value._tag = text2;
					goto IL_036f;
				case 45:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 41:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_03bc;
				case 27:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_036f;
				case 6:
					value._grouptag = grouptag;
					goto IL_0110;
				case 29:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0110;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_03bc;
				case 14:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_03bc;
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_0810;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_03bc;
				case 13:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_07c9;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_03bc;
				case 34:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_027a;
				case 7:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_03bc;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_03bc;
				case 38:
					value._name = text;
					goto IL_04fa;
				case 35:
					value = null;
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_03bc;
				case 33:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplayDormNode)), ((b2)), ((b)));
					return;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_03bc;
				case 42:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_05b4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 4;
					}
					else
					{
						num = 35;
					}
					break;
				case 43:
					value = new DisplayDormNode();
					num = (MemoryPackSerializer.release ? 25 : 55);
					break;
				case 50:
					value._UID = uID;
					goto IL_0738;
				case 32:
					num = ((value == null) ? 21 : 42);
					break;
				case 11:
					num = ((b > b2) ? 33 : 32);
					break;
				case 52:
					value.nodeIndex = num2;
					return;
				case 21:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05b4;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_03bc;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_03bc;
				case 53:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0810;
				case 20:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0770;
				case 39:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0558;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_03bc;
				case 4:
					b2 = (byte)num3;
					num = ((b != b2) ? 11 : 12);
					break;
				case 23:
					value._UID = uID;
					goto IL_0646;
				case 12:
					num = ((value == null) ? 15 : 54);
					break;
				case 48:
					value._tag = text2;
					goto IL_08c1;
				case 55:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0646;
				case 3:
					value._name = text;
					goto IL_0558;
				case 24:
					value.nodeIndex = num2;
					return;
				case 19:
					if (value == null)
					{
						goto IL_0214;
					}
					goto IL_0314;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_03bc;
				case 51:
					value._ID = iD;
					goto IL_0770;
				case 10:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_08c1;
				case 49:
					value._inputPortValues = inputPortValues;
					goto IL_07c9;
				case 54:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0314;
				case 2:
					value._ID = iD;
					goto IL_0662;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0214;
				case 25:
					{
						if ((1) <= b)
						{
							num = 50;
							break;
						}
						goto IL_0738;
					}
					IL_0314:
					num = 41;
					break;
					IL_0214:
					num = 43;
					break;
					IL_08c1:
					num = 20;
					break;
					IL_027a:
					num = 10;
					break;
					IL_0646:
					num = 28;
					break;
					IL_036f:
					num = 44;
					break;
					IL_07c9:
					num = 14;
					break;
					IL_0558:
					num = 29;
					break;
					IL_0770:
					num = 13;
					break;
					IL_0810:
					num = 45;
					break;
					IL_03bc:
					num = 19;
					break;
					IL_0738:
					num = 39;
					break;
					IL_04fa:
					num = 34;
					break;
					IL_0110:
					num = 27;
					break;
					IL_05b4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 36 : 30);
						break;
					}
					goto IL_03bc;
					IL_0662:
					num = 53;
					break;
				}
			}
		}
	}
}
