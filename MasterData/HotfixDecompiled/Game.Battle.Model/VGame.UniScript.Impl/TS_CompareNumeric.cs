namespace VGame.UniScript.Impl
{
	[Name("比较数值", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/数值")]
	[Game.Base.UniScript.CanvasCore.Design.Description("比较我方与敌方的指定数值。按队伍：拿双方队伍上的该数值比。按角色：分别取我方和敌方指定号位角色的该数值比。号位从1开始，默认1。支持 > < == >= <= != 六种比较。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_CompareNumeric : ATargetScriptBase, IMemoryPackable<TS_CompareNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_CompareNumericFormatter : MemoryPackFormatter<TS_CompareNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_CompareNumeric value)
			{
				TS_CompareNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_CompareNumeric value)
			{
				TS_CompareNumeric.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.numeric.ENumericId> numericId;

		[Name("比较角色(不勾则比较队伍)", 0)]
		[fsSerializeAs("byChar")]
		[MemoryPackOrder(0)]
		[GatherPortsCallback]
		public bool byCharacter;

		public ValueInput<int> selfIdx;

		public ValueInput<int> enemyIdx;

		public ValueInput<ETSNumericCompareOp> compareOp;

		[NonSerialized]
		public ValueOutput<bool> result;

		[NonSerialized]
		public FlowOutput outTrue;

		[NonSerialized]
		public FlowOutput outFalse;

		static TS_CompareNumeric()
		{
			TS_CompareNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2216_default;
			__obf_state_2216_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_CompareNumeric>)(new TS_CompareNumericFormatter()));
				goto IL_00a6;
			__obf_state_2216_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_CompareNumeric>())
				{
					goto __obf_state_2216_3;
				}
				goto IL_00a6;
			__obf_state_2216_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2216_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_CompareNumeric[]>())
				{
					goto __obf_state_2216_4;
				}
				goto IL_009b;
			__obf_state_2216_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_CompareNumeric[]>)(new ArrayFormatter<TS_CompareNumeric>()));
				goto IL_009b;
			__obf_state_2216_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2216_0;
					}
					return;
				}
			IL_00a6:
				goto __obf_state_2216_1;
			IL_009b:
				goto __obf_state_2216_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_CompareNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.byCharacter, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_CompareNumeric? value)
		{
			int num = 50;
			bool flag = default;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					value.byCharacter = flag;
					goto IL_0550;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 31;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 24;
					break;
				case 55:
					value._grouptag = grouptag;
					goto IL_04f5;
				case 32:
					if (value != null)
					{
						goto IL_0142;
					}
					goto IL_033c;
				case 38:
					num = ((b > b2) ? 16 : 22);
					break;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0360;
				case 56:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_0213;
				case 19:
					value._grouptag = grouptag;
					goto IL_09ff;
				case 6:
					value = new TS_CompareNumeric();
					num = (MemoryPackSerializer.release ? 34 : 49);
					break;
				case 20:
					value.byCharacter = flag;
					goto IL_07db;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0213;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_0213;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 40;
						break;
					}
					goto IL_0213;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_0213;
				case 9:
					value._ID = iD;
					goto IL_0498;
				case 39:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					flag = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0137;
				case 12:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0498;
				case 22:
					num = ((value == null) ? 39 : 52);
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 61;
						break;
					}
					goto IL_0213;
				case 25:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_06b5;
				case 7:
					value._name = text;
					goto IL_06b5;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0213;
				case 31:
					value = null;
					return;
				case 4:
					if (8 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 45:
					value.nodeIndex = num2;
					return;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 15;
						break;
					}
					goto IL_0213;
				case 11:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_04f5;
				case 3:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0188;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_0213;
				case 33:
					value._name = text;
					goto IL_0592;
				case 21:
					value._ID = iD;
					goto IL_050d;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0213;
				case 48:
					value._UID = uID;
					goto IL_09e7;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 56;
						break;
					}
					goto IL_0213;
				case 10:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0360;
				case 46:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.byCharacter = flag;
					value.nodeIndex = num2;
					return;
				case 1:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					goto IL_07db;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_0213;
				case 43:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 58;
						break;
					}
					goto IL_0501;
				case 34:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_03a0;
				case 16:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_CompareNumeric)), ((b2)), ((b)));
					return;
				case 8:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 0:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_050d;
				case 14:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_09ff;
				case 49:
					if ((1) <= b)
					{
						num = 48;
						break;
					}
					goto IL_09e7;
				case 24:
					b2 = (byte)num3;
					num = ((b == b2) ? 30 : 38);
					break;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out flag, out num2);
					goto IL_033c;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_0213;
				case 35:
					value._tag = text2;
					goto IL_0188;
				case 30:
					num = ((value != null) ? 60 : 2);
					break;
				case 23:
					value._UID = uID;
					goto IL_03a0;
				case 59:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0808;
				case 58:
					value._tag = text2;
					goto IL_0501;
				case 41:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0592;
				case 57:
					value.nodeIndex = num2;
					return;
				case 26:
					if (7 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0550;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_0213;
				case 44:
					value._inputPortValues = inputPortValues;
					goto IL_0808;
				case 60:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.byCharacter;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0142;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 42;
						break;
					}
					goto IL_0213;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0213;
				case 52:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						flag = value.byCharacter;
						num2 = value.nodeIndex;
						goto IL_0137;
					}
					IL_0213:
					num = 32;
					break;
					IL_0808:
					num = 1;
					break;
					IL_0137:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 36 : 28);
						break;
					}
					goto IL_0213;
					IL_0360:
					num = 26;
					break;
					IL_0498:
					num = 59;
					break;
					IL_0550:
					num = 8;
					break;
					IL_03a0:
					num = 41;
					break;
					IL_0501:
					num = 0;
					break;
					IL_0142:
					num = 46;
					break;
					IL_033c:
					num = 6;
					break;
					IL_09e7:
					num = 25;
					break;
					IL_050d:
					num = 10;
					break;
					IL_0592:
					num = 14;
					break;
					IL_07db:
					num = 4;
					break;
					IL_0188:
					num = 12;
					break;
					IL_04f5:
					num = 43;
					break;
					IL_09ff:
					num = 3;
					break;
					IL_06b5:
					num = 11;
					break;
				}
			}
		}
	}
}
