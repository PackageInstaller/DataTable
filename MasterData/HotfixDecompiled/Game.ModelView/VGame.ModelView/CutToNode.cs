namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("转场节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CutToNode : TriggerNode, ICutToNodeBase, IMemoryPackable<CutToNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CutToNodeFormatter : MemoryPackFormatter<CutToNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CutToNode value)
			{
				CutToNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CutToNode value)
			{
				CutToNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("type")]
		[MemoryPackOrder(0)]
		[HideInInspector]
		public CutToNodeType cutToType;

		[fsSerializeAs("duration")]
		[MemoryPackOrder(1)]
		[HideInInspector]
		public float fadeDuration = 1908845755;

		[fsSerializeAs("closeImmediately")]
		[Game.Base.UniScript.CanvasCore.Design.Name("先关闭再进入下个节点", 0)]
		[MemoryPackOrder(2)]
		public bool closeImmediately;

		[fsSerializeAs("openHackVolumn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("启用hack效果", 0)]
		[MemoryPackOrder(3)]
		public bool openHackEffect;

		public GameObject sceneObj;

		[NonSerialized]
		public ValueOutput valueOutput;

		[NonSerialized]
		public ValueInput<string> lastPanelName;

		[NonSerialized]
		public ValueInput<string> nextPanelName;

		public int index;

		public EventDispatcherComponent eventDispatcherComp;

		public Cutscene cutscene;

		public int curVolumnId;

		static CutToNode()
		{
			CutToNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_927_default;
			__obf_state_927_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CutToNode[]>)(new ArrayFormatter<CutToNode>()));
				goto IL_0060;
			__obf_state_927_5:
				if (!MemoryPackFormatterProvider.IsRegistered<CutToNodeType>())
				{
					goto __obf_state_927_7;
				}
				return;
			__obf_state_927_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CutToNode>())
				{
					goto __obf_state_927_2;
				}
				goto IL_0092;
			__obf_state_927_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00f4;
			__obf_state_927_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CutToNode>)(new CutToNodeFormatter()));
				goto IL_0092;
			__obf_state_927_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CutToNode[]>())
				{
					goto __obf_state_927_3;
				}
				goto IL_0060;
			__obf_state_927_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_927_0;
				}
				goto IL_00f4;
			__obf_state_927_7:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CutToNodeType>)(new UnmanagedFormatter<CutToNodeType>()));
					return;
				}
			IL_0060:
				goto __obf_state_927_6;
			IL_00f4:
				goto __obf_state_927_5;
			IL_0092:
				goto __obf_state_927_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CutToNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.cutToType, in value.fadeDuration, in value.closeImmediately, in value.openHackEffect, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CutToNode? value)
		{
			int num = 73;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			CutToNodeType cutToNodeType = default;
			int iD = default;
			string uID = default;
			string grouptag = default;
			float num2 = default;
			bool flag = default;
			bool flag2 = default;
			int num3 = default;
			string text = default;
			string text2 = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_0b54;
				case 30:
					value._grouptag = grouptag;
					goto IL_0bb8;
				case 7:
					if (2 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0a7c;
				case 36:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_048f;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 69;
						break;
					}
					goto IL_0aca;
				case 8:
					value.cutToType = cutToNodeType;
					goto IL_0742;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0aca;
				case 13:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_06a4;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 53;
						break;
					}
					goto IL_0aca;
				case 9:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cutToNodeType = value.cutToType;
					num2 = value.fadeDuration;
					flag = value.closeImmediately;
					flag2 = value.openHackEffect;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CutToNodeType>(out *(CutToNodeType*)((UIntPtr)(&cutToNodeType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0578;
				case 66:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0742;
				case 4:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0b54;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_0aca;
				case 42:
					if (9 <= b)
					{
						num = 61;
						break;
					}
					goto IL_024f;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 63;
						break;
					}
					goto IL_0aca;
				case 21:
					value._grouptag = grouptag;
					goto IL_0954;
				case 2:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					cutToNodeType = (CutToNodeType)(0);
					num2 = 1913848805;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0593;
				case 49:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 27;
						break;
					}
					return;
				case 5:
					value.openHackEffect = flag2;
					goto IL_0c28;
				case 81:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CutToNodeType, float, bool, bool, int>(out *(CutToNodeType*)((UIntPtr)(&cutToNodeType)), out *(float*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_03a4;
				case 52:
					num5 = 11;
					goto IL_0dde;
				case 40:
					b2 = (byte)num4;
					num = ((b != b2) ? 6 : 44);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 9)
					{
						num = 65;
						break;
					}
					goto IL_0aca;
				case 72:
					if (4 <= b)
					{
						num = 74;
						break;
					}
					goto IL_05dc;
				case 50:
					value._name = text;
					goto IL_093c;
				case 38:
					value._UID = uID;
					goto IL_048f;
				case 79:
					num = ((value == null) ? 2 : 18);
					break;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 11;
					goto IL_0aca;
				case 56:
					if (11 <= b)
					{
						num = 64;
						break;
					}
					return;
				case 10:
					if (8 <= b)
					{
						num = 78;
						break;
					}
					goto IL_08a3;
				case 47:
					value._ID = iD;
					goto IL_0365;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
					}
					goto IL_0aca;
				case 44:
					num = ((value != null) ? 9 : 81);
					break;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CutToNodeType>(out *(CutToNodeType*)((UIntPtr)(&cutToNodeType)));
					if (b != 7)
					{
						num = 55;
						break;
					}
					goto IL_0aca;
				case 34:
					if (6 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0a70;
				case 31:
					if (10 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0c28;
				case 27:
					value.nodeIndex = num3;
					return;
				case 68:
					value.cutToType = cutToNodeType;
					goto IL_0243;
				case 71:
					value._name = text;
					goto IL_0a7c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 52 : 11);
					}
					else
					{
						num = 75;
					}
					break;
				case 60:
					value._UID = uID;
					goto IL_096c;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_0aca;
				case 29:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0365;
				case 22:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					goto IL_03b0;
				case 51:
					if ((1) <= b)
					{
						num = 60;
						break;
					}
					goto IL_096c;
				case 6:
					num = ((b <= b2) ? 79 : 57);
					break;
				case 25:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0bf9;
				case 74:
					value._tag = text2;
					goto IL_05dc;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 80;
						break;
					}
					goto IL_0aca;
				case 37:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 77;
						break;
					}
					goto IL_07c8;
				case 35:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0954;
				case 70:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_093c;
				case 11:
					num5 = 11;
					goto IL_0dde;
				case 43:
					if (7 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0243;
				case 64:
					value.nodeIndex = num3;
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CutToNodeType>(out *(CutToNodeType*)((UIntPtr)(&cutToNodeType)));
					if (b != 7)
					{
						num = 0;
						break;
					}
					goto IL_0aca;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 10)
					{
						num = 46;
						break;
					}
					goto IL_0aca;
				case 77:
					value.openHackEffect = flag2;
					goto IL_07c8;
				case 78:
					value.fadeDuration = num2;
					goto IL_08a3;
				case 61:
					value.closeImmediately = flag;
					goto IL_024f;
				case 39:
					value._tag = text2;
					goto IL_06a4;
				case 54:
					value.fadeDuration = num2;
					goto IL_03b0;
				case 23:
					value._ID = iD;
					goto IL_0bd0;
				case 76:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0aca;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 8)
					{
						num = 20;
						break;
					}
					goto IL_0aca;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 10)
					{
						num = 32;
						break;
					}
					goto IL_0aca;
				case 75:
					value = null;
					return;
				case 19:
					if (value == null)
					{
						goto IL_03a4;
					}
					goto IL_0578;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 9)
					{
						num = 58;
						break;
					}
					goto IL_0aca;
				case 80:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0aca;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_0aca;
				case 41:
					value = new CutToNode();
					num = ((!MemoryPackSerializer.release) ? 51 : 36);
					break;
				case 59:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0bd0;
				case 57:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CutToNode)), ((b2)), ((b)));
					return;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0aca;
				case 62:
					value._inputPortValues = inputPortValues;
					goto IL_0a70;
				case 67:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0bb8;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0aca;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 8)
					{
						num = 15;
						break;
					}
					goto IL_0aca;
				case 18:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cutToNodeType = value.cutToType;
					num2 = value.fadeDuration;
					flag = value.closeImmediately;
					flag2 = value.openHackEffect;
					num3 = value.nodeIndex;
					goto IL_0593;
				case 12:
					value.closeImmediately = flag;
					goto IL_0bf9;
				case 33:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value._inputPortValues = inputPortValues;
						value.cutToType = cutToNodeType;
						value.fadeDuration = num2;
						value.closeImmediately = flag;
						value.openHackEffect = flag2;
						value.nodeIndex = num3;
						return;
					}
					IL_093c:
					num = 67;
					break;
					IL_0a7c:
					num = 35;
					break;
					IL_05dc:
					num = 29;
					break;
					IL_06a4:
					num = 59;
					break;
					IL_0dde:
					num4 = num5;
					num = 40;
					break;
					IL_03a4:
					num = 41;
					break;
					IL_0bd0:
					num = 4;
					break;
					IL_0c28:
					num = 49;
					break;
					IL_0593:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 76);
						break;
					}
					goto IL_0aca;
					IL_07c8:
					num = 56;
					break;
					IL_0742:
					num = 22;
					break;
					IL_0bf9:
					num = 37;
					break;
					IL_0bb8:
					num = 72;
					break;
					IL_0954:
					num = 13;
					break;
					IL_03b0:
					num = 42;
					break;
					IL_0aca:
					num = 19;
					break;
					IL_096c:
					num = 70;
					break;
					IL_024f:
					num = 31;
					break;
					IL_0243:
					num = 10;
					break;
					IL_048f:
					num = 7;
					break;
					IL_0a70:
					num = 66;
					break;
					IL_0365:
					num = 34;
					break;
					IL_0578:
					num = 33;
					break;
					IL_08a3:
					num = 25;
					break;
					IL_0b54:
					num = 43;
					break;
				}
			}
		}
	}
}
