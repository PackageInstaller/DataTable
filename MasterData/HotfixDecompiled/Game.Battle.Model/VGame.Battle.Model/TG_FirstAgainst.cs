namespace VGame.Battle.Model
{
	[Name("监听关联的每个大回合首次僵持结果", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	[HasRefreshButton]
	public class TG_FirstAgainst : EventNode, IMemoryPackable<TG_FirstAgainst>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_FirstAgainstFormatter : MemoryPackFormatter<TG_FirstAgainst>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_FirstAgainst value)
			{
				TG_FirstAgainst.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_FirstAgainst value)
			{
				TG_FirstAgainst.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("as")]
		[MemoryPackOrder(0)]
		public bool asStartNode = (byte)(1) != 0;

		[NonSerialized]
		public FlowOutput Success;

		[NonSerialized]
		public new FlowOutput Fail;

		[NonSerialized]
		public cfg.passive.EAgainstTag tacticType;

		[NonSerialized]
		public bool bReg;

		static TG_FirstAgainst()
		{
			TG_FirstAgainst.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2456_default;
			__obf_state_2456_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_FirstAgainst>())
				{
					goto __obf_state_2456_0;
				}
				goto IL_0063;
			__obf_state_2456_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2456_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2456_5;
				}
				return;
			__obf_state_2456_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_FirstAgainst[]>)(new ArrayFormatter<TG_FirstAgainst>()));
				goto IL_007c;
			__obf_state_2456_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_FirstAgainst>)(new TG_FirstAgainstFormatter()));
				goto IL_0063;
			__obf_state_2456_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TG_FirstAgainst[]>())
					{
						goto __obf_state_2456_2;
					}
					goto IL_007c;
				}
			IL_007c:
				goto __obf_state_2456_4;
			IL_0063:
				goto __obf_state_2456_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_FirstAgainst? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.asStartNode, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_FirstAgainst? value)
		{
			int num = 27;
			bool flag = default;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					value.asStartNode = flag;
					goto IL_0890;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_02d6;
				case 26:
					num = ((value != null) ? 52 : 1);
					break;
				case 43:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0461;
				case 37:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_05c3;
				case 55:
					if (value != null)
					{
						goto IL_0544;
					}
					goto IL_062b;
				case 52:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.asStartNode;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0544;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_02d6;
				case 14:
					value._tag = text2;
					goto IL_055c;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_02d6;
				case 12:
					value._name = text;
					goto IL_0455;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_02d6;
				case 22:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0890;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 39;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 58;
					break;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 49;
						break;
					}
					goto IL_02d6;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_02d6;
				case 15:
					value._grouptag = grouptag;
					goto IL_06bf;
				case 46:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.asStartNode = flag;
					value.nodeIndex = num2;
					return;
				case 57:
					value.nodeIndex = num2;
					return;
				case 50:
					if (8 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 32:
					value._UID = uID;
					goto IL_0a34;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0574;
				case 18:
					value.nodeIndex = num2;
					return;
				case 58:
					b2 = (byte)num3;
					num = ((b != b2) ? 17 : 26);
					break;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_02d6;
				case 34:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0455;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_FirstAgainst)), ((b2)), ((b)));
					return;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 60;
						break;
					}
					goto IL_02d6;
				case 48:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_024d;
				case 4:
					value._ID = iD;
					goto IL_07ab;
				case 33:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_07ab;
				case 28:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_09d3;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out flag, out num2);
					goto IL_062b;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 20;
						break;
					}
					goto IL_02d6;
				case 59:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0347;
				case 16:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_06bf;
				case 25:
					value.asStartNode = flag;
					goto IL_024d;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_02d6;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_02d6;
				case 7:
					value._UID = uID;
					goto IL_014e;
				case 21:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 61;
						break;
					}
					goto IL_02d6;
				case 0:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_055c;
				case 54:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0a34;
				case 13:
					value._name = text;
					goto IL_0347;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 9;
						break;
					}
					goto IL_02d6;
				case 11:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_014e;
				case 45:
					value._tag = text2;
					goto IL_05b7;
				case 35:
					value = new TG_FirstAgainst();
					num = ((!MemoryPackSerializer.release) ? 11 : 54);
					break;
				case 2:
					value._grouptag = grouptag;
					goto IL_05c3;
				case 40:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0574;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_02d6;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_02d6;
				case 44:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.asStartNode;
					num2 = value.nodeIndex;
					goto IL_0951;
				case 42:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_05b7;
				case 17:
					num = ((b > b2) ? 30 : 56);
					break;
				case 39:
					value = null;
					return;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_0461;
				case 51:
					value._ID = iD;
					goto IL_09d3;
				case 56:
					num = ((value != null) ? 44 : 24);
					break;
				case 24:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_0951;
				case 5:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
						if (b != 6)
						{
							num = 31;
							break;
						}
						goto IL_02d6;
					}
					IL_0574:
					num = 22;
					break;
					IL_0a34:
					num = 59;
					break;
					IL_0544:
					num = 46;
					break;
					IL_0951:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 53);
						break;
					}
					goto IL_02d6;
					IL_06bf:
					num = 42;
					break;
					IL_062b:
					num = 35;
					break;
					IL_05b7:
					num = 33;
					break;
					IL_0890:
					num = 21;
					break;
					IL_05c3:
					num = 0;
					break;
					IL_014e:
					num = 34;
					break;
					IL_0461:
					num = 48;
					break;
					IL_0347:
					num = 37;
					break;
					IL_0455:
					num = 16;
					break;
					IL_09d3:
					num = 40;
					break;
					IL_02d6:
					num = 55;
					break;
					IL_07ab:
					num = 43;
					break;
					IL_024d:
					num = 50;
					break;
					IL_055c:
					num = 28;
					break;
				}
			}
		}
	}
}
