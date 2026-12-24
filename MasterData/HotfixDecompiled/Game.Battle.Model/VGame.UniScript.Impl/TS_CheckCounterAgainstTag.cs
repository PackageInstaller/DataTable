namespace VGame.UniScript.Impl
{
	[Name("判断是否克制对方策略卡类型", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断Owner队伍当前回合的策略卡是否克制对方队伍当前回合的策略卡。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_CheckCounterAgainstTag : ATargetScriptBase, IMemoryPackable<TS_CheckCounterAgainstTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_CheckCounterAgainstTagFormatter : MemoryPackFormatter<TS_CheckCounterAgainstTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_CheckCounterAgainstTag value)
			{
				TS_CheckCounterAgainstTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_CheckCounterAgainstTag value)
			{
				TS_CheckCounterAgainstTag.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput outTrue;

		[NonSerialized]
		public FlowOutput outFalse;

		static TS_CheckCounterAgainstTag()
		{
			TS_CheckCounterAgainstTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2214_default;
			__obf_state_2214_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_CheckCounterAgainstTag[]>())
				{
					goto __obf_state_2214_5;
				}
				goto IL_005a;
			__obf_state_2214_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_CheckCounterAgainstTag>())
				{
					goto __obf_state_2214_2;
				}
				goto IL_007b;
			__obf_state_2214_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_CheckCounterAgainstTag>)(new TS_CheckCounterAgainstTagFormatter()));
				goto IL_007b;
			__obf_state_2214_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2214_4;
				}
				return;
			__obf_state_2214_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2214_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_CheckCounterAgainstTag[]>)(new ArrayFormatter<TS_CheckCounterAgainstTag>()));
					goto IL_005a;
				}
			IL_005a:
				goto __obf_state_2214_0;
			IL_007b:
				goto __obf_state_2214_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_CheckCounterAgainstTag? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_CheckCounterAgainstTag? value)
		{
			int num = 39;
			byte b = default;
			string grouptag = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_090f;
				case 19:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03f6;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_CheckCounterAgainstTag)), ((b2)), ((b)));
					return;
				case 12:
					value = null;
					return;
				case 9:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_01ef;
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_090f;
				case 8:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 49:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0751;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 12;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 35;
					break;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0635;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_0353;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_090f;
				case 23:
					value._ID = iD;
					goto IL_0745;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_090f;
				case 51:
					num = ((b <= b2) ? 44 : 30);
					break;
				case 52:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_081e;
				case 45:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_090f;
				case 43:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0635;
				case 27:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 32:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_060d;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_090f;
				case 3:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0533;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_090f;
				case 46:
					value._name = text2;
					goto IL_05b5;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_090f;
				case 21:
					value._UID = uID;
					goto IL_075c;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_090f;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_090f;
				case 20:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_075c;
				case 50:
					value.nodeIndex = num2;
					return;
				case 18:
					value.nodeIndex = num2;
					return;
				case 47:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_03ea;
				case 38:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0784;
				case 1:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0745;
				case 15:
					if (value != null)
					{
						goto IL_03f6;
					}
					goto IL_07f6;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_090f;
				case 54:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0751;
				case 53:
					value._tag = text;
					goto IL_03ea;
				case 29:
					value._tag = text;
					goto IL_060d;
				case 28:
					value._grouptag = grouptag;
					goto IL_081e;
				case 55:
					value._grouptag = grouptag;
					goto IL_0533;
				case 16:
					value._UID = uID;
					goto IL_01ef;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_090f;
				case 35:
					b2 = (byte)num3;
					num = ((b != b2) ? 51 : 2);
					break;
				case 25:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_05b5;
				case 13:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_035f;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_07f6;
				case 0:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0353;
				case 41:
					value = new TS_CheckCounterAgainstTag();
					num = ((!MemoryPackSerializer.release) ? 20 : 9);
					break;
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_090f;
				case 37:
					value._name = text2;
					goto IL_0784;
				case 10:
					value._ID = iD;
					goto IL_035f;
				case 2:
					num = ((value == null) ? 26 : 19);
					break;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 40;
						break;
					}
					goto IL_090f;
				case 44:
					{
						num = ((value == null) ? 54 : 49);
						break;
					}
					IL_0751:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 42 : 17);
						break;
					}
					goto IL_090f;
					IL_081e:
					num = 32;
					break;
					IL_035f:
					num = 0;
					break;
					IL_0745:
					num = 43;
					break;
					IL_07f6:
					num = 41;
					break;
					IL_03f6:
					num = 45;
					break;
					IL_0784:
					num = 3;
					break;
					IL_0353:
					num = 27;
					break;
					IL_03ea:
					num = 1;
					break;
					IL_0635:
					num = 8;
					break;
					IL_075c:
					num = 25;
					break;
					IL_05b5:
					num = 52;
					break;
					IL_090f:
					num = 15;
					break;
					IL_0533:
					num = 47;
					break;
					IL_01ef:
					num = 38;
					break;
					IL_060d:
					num = 13;
					break;
				}
			}
		}
	}
}
