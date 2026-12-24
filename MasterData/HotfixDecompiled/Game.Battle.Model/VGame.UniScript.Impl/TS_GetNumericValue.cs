namespace VGame.UniScript.Impl
{
	[Name("获取变量数值", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取指定数值(Numeric)的最终值或当前百分比。可通过isTeam/isEnemy切换取Owner本人、Owner队伍或敌方对应对象上的值。", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetNumericValue : ATargetScriptBase, IMemoryPackable<TS_GetNumericValue>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetNumericValueFormatter : MemoryPackFormatter<TS_GetNumericValue>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetNumericValue value)
			{
				TS_GetNumericValue.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetNumericValue value)
			{
				TS_GetNumericValue.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("nid")]
		[MemoryPackOrder(0)]
		public cfg.numeric.ENumericId numericId;

		[fsSerializeAs("ip")]
		[MemoryPackOrder(1)]
		public bool isPercent;

		[fsSerializeAs("ie")]
		[MemoryPackOrder(2)]
		public bool isEnemy;

		[fsSerializeAs("it")]
		[MemoryPackOrder(3)]
		public bool isTeam;

		public override string name
		{
			get
			{
				int num = 0;
				object obj13 = default;
				object obj12 = default;
				object obj11 = default;
				object obj18 = default;
				object obj6 = default;
				object obj8 = default;
				object obj10 = default;
				object obj = default;
				object obj2 = default;
				object obj3 = default;
				object obj4 = default;
				while (true)
				{
					object obj14;
					object obj15;
					object obj16;
					string text2;
					object obj5;
					string text;
					switch (num)
					{
					case 1:
						obj14 = obj13;
						obj15 = obj12;
						obj16 = obj11;
						text2 = "";
						goto IL_00f2;
					case 6:
						obj14 = obj13;
						obj15 = obj12;
						obj16 = obj11;
						text2 = "百分比";
						goto IL_00f2;
					case 4:
					{
						object obj17 = obj18;
						if (!isTeam)
						{
							obj6 = obj17;
							num = 2;
						}
						else
						{
							obj6 = obj17;
							num = 3;
						}
						break;
					}
					default:
						obj18 = (isEnemy ? "敌方" : "我方");
						num = 4;
						break;
					case 2:
						obj5 = obj6;
						text = "";
						goto IL_00c2;
					case 5:
					{
						object obj7 = obj8;
						object obj9 = obj10;
						if (!isPercent)
						{
							obj11 = ".";
							obj12 = obj9;
							obj13 = obj7;
							num = 1;
						}
						else
						{
							obj11 = ".";
							obj12 = obj9;
							obj13 = obj7;
							num = 6;
						}
						break;
					}
					case 3:
						obj5 = obj6;
						text = ".队伍";
						goto IL_00c2;
					case 7:
						{
							return ZString.Concat((string)(obj), (string)(obj2), (string)(obj3), (string)(obj4), (string)(((cfg.numeric.ENumericId)((int)numericId)).ToLabelString()));
						}
						IL_00c2:
						obj10 = text;
						obj8 = obj5;
						num = 5;
						break;
						IL_00f2:
						obj4 = text2;
						obj3 = obj16;
						obj2 = obj15;
						obj = obj14;
						num = 7;
						break;
					}
				}
			}
		}

		static TS_GetNumericValue()
		{
			TS_GetNumericValue.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2231_default;
			__obf_state_2231_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericId>)(new UnmanagedFormatter<cfg.numeric.ENumericId>()));
				return;
			__obf_state_2231_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetNumericValue[]>)(new ArrayFormatter<TS_GetNumericValue>()));
				goto IL_00fa;
			__obf_state_2231_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2231_2;
				}
				goto IL_00de;
			__obf_state_2231_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00de;
			__obf_state_2231_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetNumericValue>())
				{
					goto __obf_state_2231_6;
				}
				goto IL_002e;
			__obf_state_2231_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetNumericValue>)(new TS_GetNumericValueFormatter()));
				goto IL_002e;
			__obf_state_2231_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetNumericValue[]>())
				{
					goto __obf_state_2231_7;
				}
				goto IL_00fa;
			__obf_state_2231_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericId>())
					{
						goto __obf_state_2231_3;
					}
					return;
				}
			IL_00de:
				goto __obf_state_2231_1;
			IL_00fa:
				goto __obf_state_2231_4;
			IL_002e:
				goto __obf_state_2231_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetNumericValue? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.numericId, in value.isPercent, in value.isEnemy, in value.isTeam, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetNumericValue? value)
		{
			int num = 78;
			int iD = default;
			byte b = default;
			bool flag3 = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag2 = default;
			bool flag = default;
			cfg.numeric.ENumericId eNumericId = default;
			byte b2 = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 64;
						break;
					}
					goto IL_0767;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_0767;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 8)
					{
						num = 59;
						break;
					}
					goto IL_0767;
				case 73:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					goto IL_060c;
				case 70:
					if (11 <= b)
					{
						num = 68;
						break;
					}
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 8)
					{
						num = 38;
						break;
					}
					goto IL_0767;
				case 8:
					value._name = text;
					goto IL_0d23;
				case 33:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0a36;
				case 62:
					if (8 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0c80;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_0767;
				case 81:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_0767;
				case 76:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_09a7;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_0767;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 10)
					{
						num = 60;
						break;
					}
					goto IL_0767;
				case 36:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0671;
				case 6:
					num4 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0df3;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0767;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 53 : 6);
					}
					else
					{
						num = 80;
					}
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 9)
					{
						num = 15;
						break;
					}
					goto IL_0767;
				case 25:
					num = ((value == null) ? 77 : 58);
					break;
				case 53:
					num4 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0df3;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_0767;
				case 56:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0695;
				case 28:
					b2 = (byte)num2;
					num = ((b != b2) ? 45 : 25);
					break;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 10)
					{
						num = 19;
						break;
					}
					goto IL_0767;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 81;
						break;
					}
					goto IL_0767;
				case 3:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_03a2;
				case 79:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_0767;
				case 34:
					if (value == null)
					{
						goto IL_04b2;
					}
					goto IL_0d9c;
				case 17:
					if (5 <= b)
					{
						num = 75;
						break;
					}
					goto IL_0773;
				case 71:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					eNumericId = (cfg.numeric.ENumericId)(0);
					flag3 = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = 0;
					goto IL_0ddc;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_02d1;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 11)
					{
					}
					goto IL_0767;
				case 63:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_03d1;
				case 57:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0318;
				case 0:
					value._grouptag = grouptag;
					goto IL_0318;
				case 77:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId, bool, bool, bool, int>(out eNumericId, out flag3, out flag, out flag2, out num3);
					goto IL_04b2;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					if (b != 7)
					{
						num = 21;
						break;
					}
					goto IL_0767;
				case 37:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 40;
						break;
					}
					return;
				case 52:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0633;
				case 23:
					value._UID = uID;
					goto IL_08e8;
				case 5:
					value._tag = text2;
					goto IL_03a2;
				case 50:
					value.isPercent = flag3;
					goto IL_0633;
				case 65:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.numericId = eNumericId;
					value.isPercent = flag3;
					value.isEnemy = flag;
					value.isTeam = flag2;
					value.nodeIndex = num3;
					return;
				case 18:
					value.isPercent = flag3;
					goto IL_0c80;
				case 67:
					if (9 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0a25;
				case 48:
					value._ID = iD;
					goto IL_0671;
				case 7:
					value.isTeam = flag2;
					goto IL_0184;
				case 72:
					value._name = text;
					goto IL_0202;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 11;
					goto IL_0767;
				case 35:
					num = ((value == null) ? 71 : 14);
					break;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_0767;
				case 41:
					value = new TS_GetNumericValue();
					num = (MemoryPackSerializer.release ? 10 : 63);
					break;
				case 24:
					if (10 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05bb;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_0767;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetNumericValue)), ((b2)), ((b)));
					return;
				case 20:
					value.numericId = eNumericId;
					goto IL_0a36;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 79;
						break;
					}
					goto IL_0767;
				case 75:
					value._ID = iD;
					goto IL_0773;
				case 47:
					value._tag = text2;
					goto IL_09a7;
				case 9:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0d23;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0767;
				case 58:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eNumericId = value.numericId;
					flag3 = value.isPercent;
					flag = value.isEnemy;
					flag2 = value.isTeam;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0d9c;
				case 29:
					value._grouptag = grouptag;
					goto IL_0d17;
				case 80:
					value = null;
					return;
				case 1:
					value.numericId = eNumericId;
					goto IL_0695;
				case 14:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eNumericId = value.numericId;
					flag3 = value.isPercent;
					flag = value.isEnemy;
					flag2 = value.isTeam;
					num3 = value.nodeIndex;
					goto IL_0ddc;
				case 10:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_08e8;
				case 46:
					if (2 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0202;
				case 61:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_02d1;
				case 68:
					value.nodeIndex = num3;
					return;
				case 69:
					if (9 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0627;
				case 66:
					value.isEnemy = flag;
					goto IL_0627;
				case 22:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0d17;
				case 43:
					value._inputPortValues = inputPortValues;
					goto IL_060c;
				case 45:
					num = ((b > b2) ? 2 : 35);
					break;
				case 44:
					value._UID = uID;
					goto IL_03d1;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 9)
					{
						num = 74;
						break;
					}
					goto IL_0767;
				case 40:
					value.nodeIndex = num3;
					return;
				case 42:
					if (10 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0184;
				case 12:
					value.isTeam = flag2;
					goto IL_05bb;
				case 51:
					{
						value.isEnemy = flag;
						goto IL_0a25;
					}
					IL_0695:
					num = 52;
					break;
					IL_0627:
					num = 42;
					break;
					IL_0767:
					num = 34;
					break;
					IL_0d17:
					num = 3;
					break;
					IL_060c:
					num = 33;
					break;
					IL_0c80:
					num = 69;
					break;
					IL_05bb:
					num = 70;
					break;
					IL_0a36:
					num = 62;
					break;
					IL_0202:
					num = 22;
					break;
					IL_0184:
					num = 37;
					break;
					IL_0a25:
					num = 24;
					break;
					IL_08e8:
					num = 9;
					break;
					IL_0d23:
					num = 57;
					break;
					IL_0633:
					num = 67;
					break;
					IL_0df3:
					num2 = num4;
					num = 28;
					break;
					IL_0318:
					num = 76;
					break;
					IL_03d1:
					num = 46;
					break;
					IL_02d1:
					num = 56;
					break;
					IL_0ddc:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 39);
						break;
					}
					goto IL_0767;
					IL_0671:
					num = 73;
					break;
					IL_0773:
					num = 61;
					break;
					IL_0d9c:
					num = 65;
					break;
					IL_04b2:
					num = 41;
					break;
					IL_03a2:
					num = 36;
					break;
					IL_09a7:
					num = 17;
					break;
				}
			}
		}
	}
}
