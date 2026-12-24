namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("Pad/开打新闻", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class OpenPadNewsNode : TriggerNode, IMemoryPackable<OpenPadNewsNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class OpenPadNewsNodeFormatter : MemoryPackFormatter<OpenPadNewsNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OpenPadNewsNode value)
			{
				OpenPadNewsNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OpenPadNewsNode value)
			{
				OpenPadNewsNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("NewsGroupId")]
		[Game.Base.UniScript.CanvasCore.Design.Name("新闻组ID", 0)]
		[MemoryPackOrder(0)]
		public int NewsGroupId;

		[fsSerializeAs("LastMvp")]
		[Game.Base.UniScript.CanvasCore.Design.Name("上一场MVP角色ID（测试用）", 0)]
		[HideInInspector]
		[MemoryPackOrder(1)]
		public int LastMvp;

		[fsSerializeAs("NextEnemy")]
		[Game.Base.UniScript.CanvasCore.Design.Name("下一场对手ID（测试用）", 0)]
		[HideInInspector]
		[MemoryPackOrder(2)]
		public int NextEnemy;

		public Flow cachedFlow;

		public string PadPanel = "PadPanel";

		public Action<Evt_HideNewsGroup> _onNextMsgHandler;

		public EventDispatcherComponent eventDispatcherComp;

		public override bool blockOnPrepare => (byte)(1) != 0;

		static OpenPadNewsNode()
		{
			OpenPadNewsNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_972_default;
			__obf_state_972_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OpenPadNewsNode[]>)(new ArrayFormatter<OpenPadNewsNode>()));
				goto IL_0055;
			__obf_state_972_3:
				if (!MemoryPackFormatterProvider.IsRegistered<OpenPadNewsNode[]>())
				{
					goto __obf_state_972_2;
				}
				goto IL_0055;
			__obf_state_972_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OpenPadNewsNode>())
				{
					goto __obf_state_972_5;
				}
				goto IL_004d;
			__obf_state_972_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_972_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_972_0;
				}
				return;
			__obf_state_972_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<OpenPadNewsNode>)(new OpenPadNewsNodeFormatter()));
					goto IL_004d;
				}
			IL_0055:
				goto __obf_state_972_4;
			IL_004d:
				goto __obf_state_972_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OpenPadNewsNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.NewsGroupId, in value.LastMvp, in value.NextEnemy, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OpenPadNewsNode? value)
		{
			int num = 43;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int newsGroupId = default;
			int lastMvp = default;
			int nextEnemy = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 34:
					value = null;
					return;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, int>(out *(int*)((UIntPtr)(&newsGroupId)), out *(int*)((UIntPtr)(&lastMvp)), out *(int*)((UIntPtr)(&nextEnemy)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0757;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_01f4;
				case 33:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					goto IL_022d;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 63;
						break;
					}
					goto IL_01f4;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nextEnemy)));
					if (b != 9)
					{
						num = 35;
						break;
					}
					goto IL_01f4;
				case 19:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					newsGroupId = value.NewsGroupId;
					lastMvp = value.LastMvp;
					nextEnemy = value.NextEnemy;
					num2 = value.nodeIndex;
					goto IL_0336;
				case 31:
					b2 = (byte)num3;
					num = ((b != b2) ? 0 : 54);
					break;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&newsGroupId)));
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_01f4;
				case 71:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_01f4;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_01f4;
				case 70:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					newsGroupId = 0;
					lastMvp = ExprUtility.Multiply((-1691519837), (0));
					nextEnemy = 0;
					num2 = 0;
					goto IL_0336;
				case 21:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0c0a;
				case 8:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_02af;
				case 73:
					if (9 <= b)
					{
						num = 40;
						break;
					}
					goto IL_02bb;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 10;
					goto IL_01f4;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_02af;
				case 27:
					value.NextEnemy = nextEnemy;
					goto IL_0803;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_01f4;
				case 17:
					if (9 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0803;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 66;
						break;
					}
					goto IL_01f4;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nextEnemy)));
					if (b != 9)
					{
						num = 44;
						break;
					}
					goto IL_01f4;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&lastMvp)));
					if (b != 8)
					{
						num = 47;
						break;
					}
					goto IL_01f4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 37 : 2);
					}
					else
					{
						num = 34;
					}
					break;
				case 2:
					num4 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0cbc;
				case 6:
					if (value != null)
					{
						goto IL_06ae;
					}
					goto IL_0757;
				case 48:
					value._grouptag = grouptag;
					goto IL_0c0a;
				case 29:
					value._UID = uID;
					goto IL_015f;
				case 59:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_01f4;
				case 45:
					value._ID = iD;
					goto IL_02d3;
				case 55:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(OpenPadNewsNode)), ((b2)), ((b)));
					return;
				case 39:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0c2c;
				case 54:
					num = ((value == null) ? 23 : 24);
					break;
				case 4:
					value.LastMvp = lastMvp;
					goto IL_022d;
				case 26:
					value._tag = text;
					goto IL_0779;
				case 74:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_015f;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_01f4;
				case 36:
					value._UID = uID;
					goto IL_079d;
				case 3:
					if (10 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 1:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0791;
				case 18:
					if (10 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 65:
					value.NewsGroupId = newsGroupId;
					goto IL_09f2;
				case 46:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02d3;
				case 38:
					if (5 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0c93;
				case 30:
					if (6 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0495;
				case 51:
					value.nodeIndex = num2;
					return;
				case 24:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					newsGroupId = value.NewsGroupId;
					lastMvp = value.LastMvp;
					nextEnemy = value.NextEnemy;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&newsGroupId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&lastMvp)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nextEnemy)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_06ae;
				case 72:
					if (8 <= b)
					{
						num = 49;
						break;
					}
					goto IL_058d;
				case 67:
					if (2 <= b)
					{
						num = 62;
						break;
					}
					goto IL_080f;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_01f4;
				case 28:
					value._tag = text;
					goto IL_0791;
				case 37:
					num4 = 10;
					goto IL_0cbc;
				case 69:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_079d;
				case 61:
					value.NewsGroupId = newsGroupId;
					goto IL_0547;
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0779;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_01f4;
				case 10:
					value._grouptag = grouptag;
					goto IL_0660;
				case 62:
					value._name = text2;
					goto IL_080f;
				case 11:
					if (7 <= b)
					{
						num = 65;
						break;
					}
					goto IL_09f2;
				case 50:
					if (7 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0547;
				case 13:
					value.nodeIndex = num2;
					return;
				case 40:
					value.NextEnemy = nextEnemy;
					goto IL_02bb;
				case 56:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 64;
						break;
					}
					goto IL_01f4;
				case 25:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0660;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&lastMvp)));
					if (b != 8)
					{
						num = 15;
						break;
					}
					goto IL_01f4;
				case 64:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 71;
						break;
					}
					goto IL_01f4;
				case 58:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.NewsGroupId = newsGroupId;
					value.LastMvp = lastMvp;
					value.NextEnemy = nextEnemy;
					value.nodeIndex = num2;
					return;
				case 60:
					num = ((value != null) ? 19 : 70);
					break;
				case 49:
					value.LastMvp = lastMvp;
					goto IL_058d;
				case 75:
					value = new OpenPadNewsNode();
					num = ((!MemoryPackSerializer.release) ? 74 : 69);
					break;
				case 42:
					value._name = text2;
					goto IL_0c2c;
				case 57:
					value._ID = iD;
					goto IL_0c93;
				case 0:
					num = ((b > b2) ? 55 : 60);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&newsGroupId)));
					if (b != 7)
					{
						num = 22;
						break;
					}
					goto IL_01f4;
				case 68:
					value._inputPortValues = inputPortValues;
					goto IL_0495;
				case 9:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						if (b != 5)
						{
							num = 53;
							break;
						}
						goto IL_01f4;
					}
					IL_0757:
					num = 75;
					break;
					IL_0336:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 52 : 56);
						break;
					}
					goto IL_01f4;
					IL_022d:
					num = 17;
					break;
					IL_0660:
					num = 1;
					break;
					IL_0547:
					num = 72;
					break;
					IL_0803:
					num = 3;
					break;
					IL_080f:
					num = 21;
					break;
					IL_058d:
					num = 73;
					break;
					IL_0495:
					num = 11;
					break;
					IL_02bb:
					num = 18;
					break;
					IL_0c93:
					num = 30;
					break;
					IL_09f2:
					num = 33;
					break;
					IL_02af:
					num = 50;
					break;
					IL_0791:
					num = 38;
					break;
					IL_079d:
					num = 39;
					break;
					IL_0c0a:
					num = 14;
					break;
					IL_0779:
					num = 46;
					break;
					IL_01f4:
					num = 6;
					break;
					IL_0c2c:
					num = 25;
					break;
					IL_02d3:
					num = 8;
					break;
					IL_015f:
					num = 67;
					break;
					IL_06ae:
					num = 58;
					break;
					IL_0cbc:
					num3 = num4;
					num = 31;
					break;
				}
			}
		}
	}
}
