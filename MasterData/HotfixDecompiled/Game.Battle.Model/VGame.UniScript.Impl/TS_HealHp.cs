namespace VGame.UniScript.Impl
{
	[Name("回复队伍血量", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner队伍回血。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_HealHp : ATargetScriptBase, IMemoryPackable<TS_HealHp>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_HealHpFormatter : MemoryPackFormatter<TS_HealHp>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_HealHp value)
			{
				TS_HealHp.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_HealHp value)
			{
				TS_HealHp.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.numeric.EValueAddType> addType;

		public ValueInput<FP> value;

		[NonSerialized]
		public FlowOutput output;

		static TS_HealHp()
		{
			TS_HealHp.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2244_default;
			__obf_state_2244_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_HealHp[]>())
				{
					goto __obf_state_2244_1;
				}
				goto IL_008d;
			__obf_state_2244_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2244_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_HealHp>)(new TS_HealHpFormatter()));
				goto IL_003c;
			__obf_state_2244_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2244_0;
				}
				return;
			__obf_state_2244_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_HealHp[]>)(new ArrayFormatter<TS_HealHp>()));
				goto IL_008d;
			__obf_state_2244_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_HealHp>())
					{
						goto __obf_state_2244_4;
					}
					goto IL_003c;
				}
			IL_008d:
				goto __obf_state_2244_3;
			IL_003c:
				goto __obf_state_2244_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_HealHp? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_HealHp? value)
		{
			int num = 29;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					if (value != null)
					{
						goto IL_0153;
					}
					goto IL_06a5;
				case 12:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_07bb;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_06b1;
				case 6:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0864;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_06b1;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_06b1;
				case 19:
					value._grouptag = grouptag;
					goto IL_0864;
				case 41:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0570;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_06b1;
				case 7:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 47:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_06b1;
				case 3:
					num = ((b <= b2) ? 49 : 36);
					break;
				case 5:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_038e;
				case 25:
					value = null;
					return;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_06a5;
				case 35:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0588;
				case 17:
					value._UID = uID;
					goto IL_0438;
				case 38:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0637;
				case 52:
					value._grouptag = grouptag;
					goto IL_0358;
				case 34:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0358;
				case 31:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05b0;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 25;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 20;
					break;
				case 20:
					b2 = (byte)num3;
					num = ((b != b2) ? 3 : 15);
					break;
				case 28:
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
					goto IL_0153;
				case 24:
					value._name = text2;
					goto IL_0588;
				case 11:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0420;
				case 15:
					num = ((value == null) ? 39 : 28);
					break;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_0450;
				case 1:
					value.nodeIndex = num2;
					return;
				case 45:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_070b;
				case 49:
					num = ((value != null) ? 51 : 31);
					break;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_06b1;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_0637;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_06b1;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_06b1;
				case 14:
					value._name = text2;
					goto IL_0420;
				case 32:
					value._ID = iD;
					goto IL_07bb;
				case 27:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0450;
				case 21:
					value = new TS_HealHp();
					num = (MemoryPackSerializer.release ? 5 : 44);
					break;
				case 30:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_00fc;
				case 44:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0438;
				case 51:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_05b0;
				case 42:
					value._UID = uID;
					goto IL_038e;
				case 53:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 36:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_HealHp)), ((b2)), ((b)));
					return;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_06b1;
				case 23:
					value.nodeIndex = num2;
					return;
				case 0:
					value._tag = text;
					goto IL_0570;
				case 26:
					value._tag = text;
					goto IL_00fc;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_06b1;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_06b1;
				case 55:
					value._ID = iD;
					goto IL_070b;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_06b1;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_06b1;
				case 33:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 48;
							break;
						}
						goto IL_06b1;
					}
					IL_0358:
					num = 30;
					break;
					IL_0637:
					num = 7;
					break;
					IL_0438:
					num = 35;
					break;
					IL_07bb:
					num = 38;
					break;
					IL_00fc:
					num = 12;
					break;
					IL_0588:
					num = 34;
					break;
					IL_038e:
					num = 11;
					break;
					IL_070b:
					num = 27;
					break;
					IL_0450:
					num = 53;
					break;
					IL_0864:
					num = 41;
					break;
					IL_0420:
					num = 6;
					break;
					IL_0153:
					num = 47;
					break;
					IL_06b1:
					num = 40;
					break;
					IL_05b0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 50);
						break;
					}
					goto IL_06b1;
					IL_0570:
					num = 45;
					break;
					IL_06a5:
					num = 21;
					break;
				}
			}
		}
	}
}
