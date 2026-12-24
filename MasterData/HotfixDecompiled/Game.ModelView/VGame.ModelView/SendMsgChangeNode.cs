namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/变更信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SendMsgChangeNode : TriggerNode, IMemoryPackable<SendMsgChangeNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SendMsgChangeNodeFormatter : MemoryPackFormatter<SendMsgChangeNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendMsgChangeNode value)
			{
				SendMsgChangeNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SendMsgChangeNode value)
			{
				SendMsgChangeNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("changeMsgId")]
		[Game.Base.UniScript.CanvasCore.Design.Name("目标信息节点ID", 0)]
		[MemoryPackOrder(112)]
		public string changeMsgId = string.Empty;

		[fsSerializeAs("changeTextId")]
		[Game.Base.UniScript.CanvasCore.Design.Name("变更后的TextID", 0)]
		[MemoryPackOrder(113)]
		public int changeTextId;

		[fsSerializeAs("delay")]
		[Game.Base.UniScript.CanvasCore.Design.Name("等待x秒后改变信息", 0)]
		[MemoryPackOrder(114)]
		public int delay;

		[fsSerializeAs("waitSeeChange")]
		[Game.Base.UniScript.CanvasCore.Design.Name("等待玩家看到变更后继续", 0)]
		[MemoryPackOrder(115)]
		public bool waitSeeChange;

		[fsSerializeAs("maxWaitSeconds")]
		[Game.Base.UniScript.CanvasCore.Design.Name("最大等待秒数（0=不限）", 0)]
		[MemoryPackOrder(116)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("waitSeeChange", 1)]
		public int maxWaitSeconds = 10;

		[NonSerialized]
		[MemoryPackIgnore]
		public Action<Evt_MsgChangeSeen> _onMsgChangeSeenHandler;

		[NonSerialized]
		[MemoryPackIgnore]
		public Flow cachedFlow;

		public override bool blockOnPrepare => (byte)(1) != 0;

		static SendMsgChangeNode()
		{
			SendMsgChangeNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_979_default;
			__obf_state_979_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_979_0;
				}
				return;
			__obf_state_979_5:
				if (!MemoryPackFormatterProvider.IsRegistered<SendMsgChangeNode[]>())
				{
					goto __obf_state_979_1;
				}
				goto IL_0082;
			__obf_state_979_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_979_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendMsgChangeNode[]>)(new ArrayFormatter<SendMsgChangeNode>()));
				goto IL_0082;
			__obf_state_979_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendMsgChangeNode>)(new SendMsgChangeNodeFormatter()));
				goto IL_0058;
			__obf_state_979_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SendMsgChangeNode>())
					{
						goto __obf_state_979_3;
					}
					goto IL_0058;
				}
			IL_0082:
				goto __obf_state_979_2;
			IL_0058:
				goto __obf_state_979_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendMsgChangeNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2121671537), (-2121671549)) : (12));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
			writer.WriteString(value.changeMsgId);
			writer.WriteUnmanaged(in value.changeTextId, in value.delay, in value.waitSeeChange, in value.maxWaitSeconds);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SendMsgChangeNode? value)
		{
			int num = 50;
			byte b2 = default;
			int num7 = default;
			byte b = default;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			int iD = default;
			int num5 = default;
			string uID = default;
			string text3 = default;
			string grouptag = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 65:
					num6 = 12;
					goto IL_0f2d;
				case 45:
					b2 = (byte)num7;
					num = ((b != b2) ? 29 : 66);
					break;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 9)
					{
						num = 56;
						break;
					}
					goto IL_09fe;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 82;
						break;
					}
					goto IL_09fe;
				case 80:
					value.maxWaitSeconds = num2;
					return;
				case 4:
					if (9 <= b)
					{
						num = 7;
						break;
					}
					goto IL_01fa;
				case 59:
					value._UID = uID;
					goto IL_0223;
				case 55:
					value.changeMsgId = text;
					goto IL_07dc;
				case 7:
					value.changeTextId = num4;
					goto IL_01fa;
				case 15:
					if (6 <= b)
					{
						num = 86;
						break;
					}
					goto IL_0392;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 44;
						break;
					}
					goto IL_09fe;
				case 78:
					if (8 <= b)
					{
						num = 51;
						break;
					}
					goto IL_051e;
				case 67:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0692;
				case 61:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_09fe;
				case 86:
					value._inputPortValues = inputPortValues;
					goto IL_0392;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_09fe;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 11)
					{
						num = 17;
						break;
					}
					goto IL_09fe;
				case 36:
					value._ID = iD;
					goto IL_01ee;
				case 63:
					if (9 <= b)
					{
						num = 34;
						break;
					}
					goto IL_061f;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 9)
					{
						num = 60;
						break;
					}
					goto IL_09fe;
				case 0:
					if (11 <= b)
					{
						num = 77;
						break;
					}
					goto IL_0c14;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 70;
						break;
					}
					goto IL_09fe;
				case 53:
					num6 = 12;
					goto IL_0f2d;
				case 33:
					value = null;
					return;
				case 58:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0ec5;
				case 34:
					value.changeTextId = num4;
					goto IL_061f;
				case 69:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_09fe;
				case 21:
					value = new SendMsgChangeNode();
					num = ((!MemoryPackSerializer.release) ? 22 : 74);
					break;
				case 84:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 69;
						break;
					}
					goto IL_09fe;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 11)
					{
						num = 81;
						break;
					}
					goto IL_09fe;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_09fe;
				case 77:
					value.waitSeeChange = flag;
					goto IL_0c14;
				case 27:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0d06;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SendMsgChangeNode)), ((b2)), ((b)));
					return;
				case 68:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0edd;
				case 71:
					value.delay = num3;
					goto IL_0e66;
				case 54:
					if (8 <= b)
					{
						num = 55;
						break;
					}
					goto IL_07dc;
				case 38:
					if (3 <= b)
					{
						num = 57;
						break;
					}
					goto IL_07d0;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_09fe;
				case 83:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0844;
				case 62:
					if (11 <= b)
					{
						num = 1;
						break;
					}
					goto IL_05ab;
				case 13:
					value.nodeIndex = num5;
					goto IL_0d12;
				case 32:
					num = ((value == null) ? 2 : 30);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 53 : 65);
					}
					else
					{
						num = 33;
					}
					break;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, bool, int>(out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0649;
				case 74:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0ca6;
				case 12:
					value.nodeIndex = num5;
					goto IL_05b7;
				case 3:
					value.delay = num3;
					goto IL_023b;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_09fe;
				case 72:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0d12;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 7)
					{
						num = 26;
						break;
					}
					goto IL_09fe;
				case 25:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num5 = value.nodeIndex;
					text = value.changeMsgId;
					num4 = value.changeTextId;
					num3 = value.delay;
					flag = value.waitSeeChange;
					num2 = value.maxWaitSeconds;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_03e9;
				case 48:
					if (10 <= b)
					{
						num = 3;
						break;
					}
					goto IL_023b;
				case 5:
					if (value != null)
					{
						goto IL_03e9;
					}
					goto IL_0649;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 7)
					{
						num = 85;
						break;
					}
					goto IL_09fe;
				case 39:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_01b9;
				case 76:
					if ((12) <= b)
					{
						num = 80;
						break;
					}
					return;
				case 57:
					value._grouptag = grouptag;
					goto IL_07d0;
				case 43:
					value._tag = text2;
					goto IL_0ec5;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_09fe;
				case 2:
					uID = null;
					text3 = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num5 = 0;
					text = null;
					num4 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_0d36;
				case 16:
					value._ID = iD;
					goto IL_01b9;
				case 18:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_09fe;
				case 85:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 75;
						break;
					}
					goto IL_09fe;
				case 64:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 11;
						break;
					}
					return;
				case 87:
					value._UID = uID;
					value._name = text3;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num5;
					value.changeMsgId = text;
					value.changeTextId = num4;
					value.delay = num3;
					value.waitSeeChange = flag;
					value.maxWaitSeconds = num2;
					return;
				case 10:
					value._name = text3;
					goto IL_0d06;
				case 14:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0eb9;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 12;
					goto IL_09fe;
				case 11:
					value.maxWaitSeconds = num2;
					return;
				case 28:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 71;
						break;
					}
					goto IL_0e66;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 73;
						break;
					}
					goto IL_09fe;
				case 6:
					value._UID = uID;
					goto IL_0ca6;
				case 1:
					value.waitSeeChange = flag;
					goto IL_05ab;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_09fe;
				case 30:
					uID = value._UID;
					text3 = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num5 = value.nodeIndex;
					text = value.changeMsgId;
					num4 = value.changeTextId;
					num3 = value.delay;
					flag = value.waitSeeChange;
					num2 = value.maxWaitSeconds;
					goto IL_0d36;
				case 66:
					num = ((value == null) ? 9 : 25);
					break;
				case 52:
					value._name = text3;
					goto IL_0eb9;
				case 35:
					value._tag = text2;
					goto IL_0692;
				case 29:
					num = ((b <= b2) ? 32 : 24);
					break;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 79;
						break;
					}
					goto IL_09fe;
				case 19:
					value._grouptag = grouptag;
					goto IL_0edd;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_0844;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (12))
					{
					}
					goto IL_09fe;
				case 31:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_01ee;
				case 22:
					if ((1) <= b)
					{
						num = 59;
						break;
					}
					goto IL_0223;
				case 51:
					value.changeMsgId = text;
					goto IL_051e;
				case 20:
					{
						if (7 <= b)
						{
							num = 12;
							break;
						}
						goto IL_05b7;
					}
					IL_09fe:
					num = 5;
					break;
					IL_0392:
					num = 72;
					break;
					IL_07dc:
					num = 63;
					break;
					IL_0ec5:
					num = 31;
					break;
					IL_0eb9:
					num = 68;
					break;
					IL_0d36:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 47 : 84);
						break;
					}
					goto IL_09fe;
					IL_0223:
					num = 27;
					break;
					IL_0c14:
					num = 76;
					break;
					IL_01b9:
					num = 83;
					break;
					IL_03e9:
					num = 87;
					break;
					IL_061f:
					num = 28;
					break;
					IL_01ee:
					num = 15;
					break;
					IL_023b:
					num = 0;
					break;
					IL_05b7:
					num = 78;
					break;
					IL_0ca6:
					num = 14;
					break;
					IL_0649:
					num = 21;
					break;
					IL_01fa:
					num = 48;
					break;
					IL_0d12:
					num = 54;
					break;
					IL_05ab:
					num = 64;
					break;
					IL_0844:
					num = 20;
					break;
					IL_0692:
					num = 39;
					break;
					IL_07d0:
					num = 58;
					break;
					IL_0e66:
					num = 62;
					break;
					IL_051e:
					num = 4;
					break;
					IL_0edd:
					num = 67;
					break;
					IL_0d06:
					num = 38;
					break;
					IL_0f2d:
					num7 = num6;
					num = 45;
					break;
				}
			}
		}
	}
}
