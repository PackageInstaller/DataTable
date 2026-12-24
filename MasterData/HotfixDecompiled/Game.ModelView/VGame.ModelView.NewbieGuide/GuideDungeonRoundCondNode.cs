namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("副本回合数条件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideDungeonRoundCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideDungeonRoundCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideDungeonRoundCondNodeFormatter : MemoryPackFormatter<GuideDungeonRoundCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideDungeonRoundCondNode value)
			{
				GuideDungeonRoundCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideDungeonRoundCondNode value)
			{
				GuideDungeonRoundCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("回合数列表(任一命中)", 0)]
		[fsSerializeAs("Rounds")]
		[MemoryPackOrder(1)]
		public List<int> Rounds = new List<int>();

		static GuideDungeonRoundCondNode()
		{
			GuideDungeonRoundCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1220_default;
			__obf_state_1220_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_1220_4;
				}
				return;
			__obf_state_1220_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideDungeonRoundCondNode[]>)(new ArrayFormatter<GuideDungeonRoundCondNode>()));
				goto IL_0047;
			__obf_state_1220_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1220_5;
				}
				goto IL_0092;
			__obf_state_1220_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideDungeonRoundCondNode>())
				{
					goto __obf_state_1220_0;
				}
				goto IL_009d;
			__obf_state_1220_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideDungeonRoundCondNode[]>())
				{
					goto __obf_state_1220_2;
				}
				goto IL_0047;
			__obf_state_1220_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0092;
			__obf_state_1220_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_1220_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideDungeonRoundCondNode>)(new GuideDungeonRoundCondNodeFormatter()));
					goto IL_009d;
				}
			IL_0047:
				goto __obf_state_1220_6;
			IL_009d:
				goto __obf_state_1220_3;
			IL_0092:
				goto __obf_state_1220_7;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideDungeonRoundCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.Rounds);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideDungeonRoundCondNode? value)
		{
			int num = 3;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			List<int> rounds = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			int iD = default;
			int num2 = default;
			string text2 = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					value._grouptag = grouptag;
					goto IL_02a0;
				case 39:
					if (value == null)
					{
						goto IL_01e5;
					}
					goto IL_0479;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_04c8;
				case 46:
					value.Rounds = rounds;
					goto IL_0969;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_04c8;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 52;
						break;
					}
					goto IL_04e0;
				case 50:
					value._name = text;
					goto IL_02c4;
				case 2:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_01fe;
				case 34:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_02c4;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						break;
					}
					goto IL_04c8;
				case 44:
					if (6 <= b)
					{
						num = 56;
						break;
					}
					goto IL_07fb;
				case 56:
					value._inputPortValues = inputPortValues;
					goto IL_07fb;
				case 24:
					num = ((value == null) ? 38 : 33);
					break;
				case 10:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					rounds = value.Rounds;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&rounds)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0479;
				case 40:
					num = ((value == null) ? 1 : 10);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 9;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 13;
					break;
				case 43:
					value._name = text;
					goto IL_03e8;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_04c8;
				case 26:
					if (8 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 19:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0969;
				case 22:
					value._ID = iD;
					goto IL_01fe;
				case 59:
					num = ((b <= b2) ? 24 : 53);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_04c8;
				case 35:
					if (8 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 8:
					value._grouptag = grouptag;
					goto IL_090a;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideDungeonRoundCondNode)), ((b2)), ((b)));
					return;
				case 18:
					value.nodeIndex = num2;
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_04c8;
				case 16:
					if ((1) <= b)
					{
						num = 60;
						break;
					}
					goto IL_0a49;
				case 47:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_03e8;
				case 11:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_08b6;
				case 13:
					b2 = (byte)num3;
					num = ((b != b2) ? 59 : 40);
					break;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 48;
						break;
					}
					goto IL_04c8;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_0426;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_04c8;
				case 12:
					value = new GuideDungeonRoundCondNode();
					num = ((!MemoryPackSerializer.release) ? 16 : 14);
					break;
				case 30:
					value.nodeIndex = num2;
					return;
				case 60:
					value._UID = uID;
					goto IL_0a49;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					rounds = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_01e5;
				case 57:
					value._tag = text2;
					goto IL_04ec;
				case 37:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_090a;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_04c8;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&rounds)));
					if (b != 7)
					{
						num = 49;
						break;
					}
					goto IL_04c8;
				case 5:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0223;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 58;
						break;
					}
					goto IL_04c8;
				case 4:
					if (7 <= b)
					{
						num = 61;
						break;
					}
					goto IL_07ad;
				case 52:
					value._UID = uID;
					goto IL_04e0;
				case 45:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_02a0;
				case 38:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					rounds = null;
					num2 = 0;
					goto IL_084c;
				case 33:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					rounds = value.Rounds;
					num2 = value.nodeIndex;
					goto IL_084c;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_04c8;
				case 61:
					value.Rounds = rounds;
					goto IL_07ad;
				case 54:
					value._tag = text2;
					goto IL_0223;
				case 36:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0426;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&rounds)));
					if (b != 7)
					{
						num = 27;
						break;
					}
					goto IL_04c8;
				case 7:
					value._ID = iD;
					goto IL_08b6;
				case 41:
					if (4 <= b)
					{
						num = 57;
						break;
					}
					goto IL_04ec;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_04c8;
				case 21:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_04c8;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_04c8;
				case 0:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Rounds = rounds;
					value.nodeIndex = num2;
					return;
				case 9:
					{
						value = null;
						return;
					}
					IL_0479:
					num = 0;
					break;
					IL_01fe:
					num = 36;
					break;
					IL_03e8:
					num = 45;
					break;
					IL_084c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 31);
						break;
					}
					goto IL_04c8;
					IL_02c4:
					num = 37;
					break;
					IL_04e0:
					num = 47;
					break;
					IL_07ad:
					num = 26;
					break;
					IL_01e5:
					num = 12;
					break;
					IL_0223:
					num = 11;
					break;
					IL_04ec:
					num = 2;
					break;
					IL_0426:
					num = 4;
					break;
					IL_0969:
					num = 35;
					break;
					IL_08b6:
					num = 44;
					break;
					IL_02a0:
					num = 41;
					break;
					IL_07fb:
					num = 19;
					break;
					IL_0a49:
					num = 34;
					break;
					IL_090a:
					num = 5;
					break;
					IL_04c8:
					num = 39;
					break;
				}
			}
		}
	}
}
