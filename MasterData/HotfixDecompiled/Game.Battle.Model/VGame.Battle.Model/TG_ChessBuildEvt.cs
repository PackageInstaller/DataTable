namespace VGame.Battle.Model
{
	[Name("棋子构筑事件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Chess/Event")]
	[GraphType(EGraphType.Chess)]
	[MemoryPackable(GenerateType.Object)]
	public class TG_ChessBuildEvt : EventNode, IMemoryPackable<TG_ChessBuildEvt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_ChessBuildEvtFormatter : MemoryPackFormatter<TG_ChessBuildEvt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_ChessBuildEvt value)
			{
				TG_ChessBuildEvt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_ChessBuildEvt value)
			{
				TG_ChessBuildEvt.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput exec;

		static TG_ChessBuildEvt()
		{
			TG_ChessBuildEvt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2453_default;
			__obf_state_2453_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_ChessBuildEvt[]>)(new ArrayFormatter<TG_ChessBuildEvt>()));
				goto IL_003f;
			__obf_state_2453_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2453_4;
				}
				return;
			__obf_state_2453_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_ChessBuildEvt>())
				{
					goto __obf_state_2453_5;
				}
				goto IL_005d;
			__obf_state_2453_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_ChessBuildEvt[]>())
				{
					goto __obf_state_2453_0;
				}
				goto IL_003f;
			__obf_state_2453_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_ChessBuildEvt>)(new TG_ChessBuildEvtFormatter()));
				goto IL_005d;
			__obf_state_2453_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_003f:
				goto __obf_state_2453_2;
			IL_005d:
				goto __obf_state_2453_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_ChessBuildEvt? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_ChessBuildEvt? value)
		{
			int num = 18;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0450;
				case 20:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_068d;
				case 30:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0736;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_03f7;
				case 3:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 4:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0767;
				case 48:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_07b5;
				case 26:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_06f8;
				case 21:
					value._UID = uID;
					goto IL_0945;
				case 37:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0945;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_03f7;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_03f7;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 41;
						break;
					}
					goto IL_03f7;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_03f7;
				case 5:
					value._grouptag = grouptag;
					goto IL_0699;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_03f7;
				case 0:
					value._grouptag = grouptag;
					goto IL_03d5;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_03f7;
				case 55:
					value._name = text;
					goto IL_07c1;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_03f7;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_08b8;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_ChessBuildEvt)), ((b2)), ((b)));
					return;
				case 54:
					num = ((value != null) ? 4 : 6);
					break;
				case 47:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_04f4;
				case 53:
					value._name = text;
					goto IL_07b5;
				case 29:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_07c1;
				case 34:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03d5;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_03f7;
				case 36:
					num = ((value == null) ? 27 : 26);
					break;
				case 13:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0699;
				case 38:
					value.nodeIndex = num2;
					return;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_03f7;
				case 11:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0639;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_03f7;
				case 12:
					value._tag = text2;
					goto IL_068d;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_03f7;
				case 46:
					value.nodeIndex = num2;
					return;
				case 22:
					value = new TG_ChessBuildEvt();
					num = ((!MemoryPackSerializer.release) ? 37 : 33);
					break;
				case 1:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_08b8;
				case 8:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 40:
					value = null;
					return;
				case 35:
					value._ID = iD;
					goto IL_04f4;
				case 44:
					num = ((b > b2) ? 31 : 54);
					break;
				case 2:
					value._ID = iD;
					goto IL_067d;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_03f7;
				case 14:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 39:
					value._UID = uID;
					goto IL_0450;
				case 28:
					value._tag = text2;
					goto IL_0639;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 45;
					}
					else
					{
						num = 40;
					}
					break;
				case 45:
					b2 = (byte)num3;
					num = ((b == b2) ? 36 : 44);
					break;
				case 6:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0767;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_03f7;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_0736;
				case 16:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_067d;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03e1;
				case 50:
					{
						if (value == null)
						{
							goto IL_03e1;
						}
						goto IL_06f8;
					}
					IL_03e1:
					num = 22;
					break;
					IL_07c1:
					num = 34;
					break;
					IL_03d5:
					num = 11;
					break;
					IL_0699:
					num = 20;
					break;
					IL_0450:
					num = 29;
					break;
					IL_067d:
					num = 30;
					break;
					IL_068d:
					num = 47;
					break;
					IL_03f7:
					num = 50;
					break;
					IL_0639:
					num = 16;
					break;
					IL_0945:
					num = 48;
					break;
					IL_06f8:
					num = 3;
					break;
					IL_07b5:
					num = 13;
					break;
					IL_04f4:
					num = 1;
					break;
					IL_0767:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 43);
						break;
					}
					goto IL_03f7;
					IL_08b8:
					num = 14;
					break;
					IL_0736:
					num = 8;
					break;
				}
			}
		}
	}
}
