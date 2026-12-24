namespace VGame.Battle.Model
{
	[Name("棋盘构筑事件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Board/Event")]
	[GraphType(EGraphType.Board)]
	[MemoryPackable(GenerateType.Object)]
	public class TG_BoardBuildEvt : EventNode, IMemoryPackable<TG_BoardBuildEvt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_BoardBuildEvtFormatter : MemoryPackFormatter<TG_BoardBuildEvt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_BoardBuildEvt value)
			{
				TG_BoardBuildEvt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_BoardBuildEvt value)
			{
				TG_BoardBuildEvt.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput exec;

		static TG_BoardBuildEvt()
		{
			TG_BoardBuildEvt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2452_default;
			__obf_state_2452_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2452_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_BoardBuildEvt>())
				{
					goto __obf_state_2452_0;
				}
				goto IL_003f;
			__obf_state_2452_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2452_5;
				}
				return;
			__obf_state_2452_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_BoardBuildEvt[]>())
				{
					goto __obf_state_2452_1;
				}
				goto IL_0055;
			__obf_state_2452_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_BoardBuildEvt>)(new TG_BoardBuildEvtFormatter()));
				goto IL_003f;
			__obf_state_2452_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_BoardBuildEvt[]>)(new ArrayFormatter<TG_BoardBuildEvt>()));
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_2452_3;
			IL_003f:
				goto __obf_state_2452_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_BoardBuildEvt? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_BoardBuildEvt? value)
		{
			int num = 31;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					value = null;
					return;
				case 11:
					value._grouptag = grouptag;
					goto IL_0707;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_0164;
				case 54:
					b2 = (byte)num3;
					num = ((b != b2) ? 25 : 26);
					break;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_0164;
				case 36:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0302;
				case 7:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0713;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_0164;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0164;
				case 33:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0205;
				case 20:
					value = new TG_BoardBuildEvt();
					num = (MemoryPackSerializer.release ? 36 : 28);
					break;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_0164;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 54;
					}
					else
					{
						num = 40;
					}
					break;
				case 24:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 22:
					num = ((value != null) ? 15 : 21);
					break;
				case 50:
					value._ID = iD;
					goto IL_076e;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_0164;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_0164;
				case 9:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0551;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_032b;
				case 37:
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
					goto IL_0933;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0164;
				case 53:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_00f3;
				case 5:
					value._UID = uID;
					goto IL_0539;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0164;
				case 2:
					if (value == null)
					{
						goto IL_0195;
					}
					goto IL_0933;
				case 16:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0233;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0195;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 41;
						break;
					}
					goto IL_0164;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0164;
				case 21:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_032b;
				case 39:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0128;
				case 27:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0707;
				case 28:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0539;
				case 3:
					value.nodeIndex = num2;
					return;
				case 23:
					value._grouptag = grouptag;
					goto IL_0713;
				case 26:
					num = ((value != null) ? 37 : 14);
					break;
				case 10:
					value._ID = iD;
					goto IL_02e0;
				case 44:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_02e0;
				case 19:
					value.nodeIndex = num2;
					return;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_0164;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_BoardBuildEvt)), ((b2)), ((b)));
					return;
				case 38:
					value._UID = uID;
					goto IL_0302;
				case 51:
					value._name = text;
					goto IL_00f3;
				case 17:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0170;
				case 25:
					num = ((b <= b2) ? 22 : 32);
					break;
				case 34:
					value._name = text;
					goto IL_0128;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 47:
					value._tag = text2;
					goto IL_0551;
				case 52:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_076e;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_0233;
				case 49:
					value._tag = text2;
					goto IL_0205;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_0170;
				case 48:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_0164;
				case 13:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
						if (b != 6)
						{
							num = 43;
							break;
						}
						goto IL_0164;
					}
					IL_076e:
					num = 16;
					break;
					IL_0170:
					num = 48;
					break;
					IL_0707:
					num = 33;
					break;
					IL_02e0:
					num = 17;
					break;
					IL_0128:
					num = 7;
					break;
					IL_0713:
					num = 9;
					break;
					IL_0233:
					num = 24;
					break;
					IL_0195:
					num = 20;
					break;
					IL_0302:
					num = 39;
					break;
					IL_0539:
					num = 53;
					break;
					IL_00f3:
					num = 27;
					break;
					IL_0933:
					num = 8;
					break;
					IL_032b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 55 : 35);
						break;
					}
					goto IL_0164;
					IL_0164:
					num = 2;
					break;
					IL_0551:
					num = 44;
					break;
					IL_0205:
					num = 52;
					break;
				}
			}
		}
	}
}
