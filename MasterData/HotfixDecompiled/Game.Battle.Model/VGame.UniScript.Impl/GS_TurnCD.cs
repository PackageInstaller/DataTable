namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Name("回合冷却", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("按新出手次数计冷却：In触发时若冷却已到(累计≥turnCD)则走Trigger并清零，否则走TriggerNoCD；hasStartCD=true开始就进入冷却状态，false则第一次直接可触发；Reset入口重置冷却并走OnReset。", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class GS_TurnCD : AGlobalScriptBase, IMemoryPackable<GS_TurnCD>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_TurnCDFormatter : MemoryPackFormatter<GS_TurnCD>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TurnCD value)
			{
				GS_TurnCD.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_TurnCD value)
			{
				GS_TurnCD.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> turnCD;

		public ValueInput<bool> hasStartCD;

		[NonSerialized]
		public int turnCnt;

		[NonSerialized]
		public FlowInput In;

		[NonSerialized]
		public new FlowInput Reset;

		[NonSerialized]
		public FlowOutput Trigger;

		[NonSerialized]
		public FlowOutput TriggerNoCD;

		[NonSerialized]
		public new FlowOutput OnReset;

		static GS_TurnCD()
		{
			GS_TurnCD.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2181_default;
			__obf_state_2181_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2181_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2181_2;
				}
				return;
			__obf_state_2181_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TurnCD[]>)(new ArrayFormatter<GS_TurnCD>()));
				goto IL_0047;
			__obf_state_2181_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_TurnCD>)(new GS_TurnCDFormatter()));
				goto IL_0076;
			__obf_state_2181_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_TurnCD>())
				{
					goto __obf_state_2181_0;
				}
				goto IL_0076;
			__obf_state_2181_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_TurnCD[]>())
					{
						goto __obf_state_2181_5;
					}
					goto IL_0047;
				}
			IL_0076:
				goto __obf_state_2181_1;
			IL_0047:
				goto __obf_state_2181_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_TurnCD? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_TurnCD? value)
		{
			int num = 38;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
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
				case 53:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 34:
					value.nodeIndex = num2;
					return;
				case 10:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_05e4;
				case 45:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_TurnCD)), ((b2)), ((b)));
					return;
				case 52:
					num = ((b > b2) ? 45 : 12);
					break;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 52 : 35);
					break;
				case 41:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_03b1;
				case 24:
					value._name = text;
					goto IL_0674;
				case 9:
					value._ID = iD;
					goto IL_01ae;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_068c;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_068c;
				case 37:
					if (value != null)
					{
						goto IL_0196;
					}
					goto IL_08fa;
				case 50:
					if (6 <= b)
					{
						num = 25;
						break;
					}
					goto IL_070e;
				case 55:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_06e4;
				case 17:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_06d8;
				case 3:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0578;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_068c;
				case 27:
					value._grouptag = grouptag;
					goto IL_01ba;
				case 18:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_04d3;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0478;
				case 23:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_01ba;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_068c;
				case 1:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_01ae;
				case 29:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_06e4;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_068c;
				case 22:
					value._tag = text2;
					goto IL_05e4;
				case 12:
					num = ((value == null) ? 29 : 55);
					break;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_068c;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_068c;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08fa;
				case 54:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0421;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_068c;
				case 47:
					value = new GS_TurnCD();
					num = ((!MemoryPackSerializer.release) ? 18 : 13);
					break;
				case 11:
					value._tag = text2;
					goto IL_06d8;
				case 6:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 43:
					value._UID = uID;
					goto IL_04d3;
				case 5:
					value.nodeIndex = num2;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 46;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 15;
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_068c;
				case 46:
					value = null;
					return;
				case 39:
					value._UID = uID;
					goto IL_0478;
				case 8:
					value._ID = iD;
					goto IL_0421;
				case 21:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_068c;
				case 35:
					num = ((value == null) ? 19 : 36);
					break;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_068c;
				case 7:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0674;
				case 25:
					value._inputPortValues = inputPortValues;
					goto IL_070e;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_068c;
				case 20:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_08a1;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_068c;
				case 36:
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
					goto IL_0196;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_068c;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_08a1;
				case 2:
					value._name = text;
					goto IL_03b1;
				case 32:
					{
						value._grouptag = grouptag;
						goto IL_0578;
					}
					IL_01ba:
					num = 10;
					break;
					IL_08a1:
					num = 21;
					break;
					IL_0578:
					num = 17;
					break;
					IL_03b1:
					num = 23;
					break;
					IL_06d8:
					num = 54;
					break;
					IL_06e4:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 33 : 28);
						break;
					}
					goto IL_068c;
					IL_070e:
					num = 6;
					break;
					IL_0196:
					num = 53;
					break;
					IL_08fa:
					num = 47;
					break;
					IL_0421:
					num = 50;
					break;
					IL_05e4:
					num = 1;
					break;
					IL_068c:
					num = 37;
					break;
					IL_01ae:
					num = 20;
					break;
					IL_0478:
					num = 7;
					break;
					IL_0674:
					num = 3;
					break;
					IL_04d3:
					num = 41;
					break;
				}
			}
		}
	}
}
