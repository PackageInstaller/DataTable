namespace VGame.UniScript.Impl
{
	[Name("获取数值Part", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取指定数值(Numeric)的某个Part分量。可通过isTeam/isEnemy切换取Owner本人、Owner队伍或敌方对应对象上的值。", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetNumericPart : ATargetScriptBase, IMemoryPackable<TS_GetNumericPart>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetNumericPartFormatter : MemoryPackFormatter<TS_GetNumericPart>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetNumericPart value)
			{
				TS_GetNumericPart.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetNumericPart value)
			{
				TS_GetNumericPart.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("nid")]
		[MemoryPackOrder(0)]
		public cfg.numeric.ENumericId numericId;

		[fsSerializeAs("p")]
		[MemoryPackOrder(1)]
		public cfg.numeric.ENumericPart part;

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
				int num = 4;
				object obj5 = default;
				object obj4 = default;
				object obj = default;
				object obj2 = default;
				while (true)
				{
					object obj3;
					string text;
					switch (num)
					{
					case 1:
					{
						object obj6 = obj5;
						if (!isTeam)
						{
							obj4 = obj6;
							num = 2;
						}
						else
						{
							obj4 = obj6;
							num = 3;
						}
						break;
					}
					case 2:
						obj3 = obj4;
						text = "";
						goto IL_0078;
					default:
						obj5 = ((!isEnemy) ? "我方" : "敌方");
						num = 1;
						break;
					case 3:
						obj3 = obj4;
						text = ".队伍";
						goto IL_0078;
					case 0:
						{
							return ZString.Concat((string)(obj), (string)(obj2), (string)("."), (string)(((cfg.numeric.ENumericId)((int)numericId)).ToLabelString()), (string)(((cfg.numeric.ENumericPart)((int)part)).ToLabelString()));
						}
						IL_0078:
						obj2 = text;
						obj = obj3;
						num = 0;
						break;
					}
				}
			}
		}

		static TS_GetNumericPart()
		{
			TS_GetNumericPart.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2230_default;
			__obf_state_2230_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericPart>)(new UnmanagedFormatter<cfg.numeric.ENumericPart>()));
				return;
			__obf_state_2230_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericPart>())
				{
					goto __obf_state_2230_7;
				}
				return;
			__obf_state_2230_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetNumericPart>())
				{
					goto __obf_state_2230_4;
				}
				goto IL_00be;
			__obf_state_2230_8:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetNumericPart[]>())
				{
					goto __obf_state_2230_0;
				}
				goto IL_0073;
			__obf_state_2230_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2230_1;
				}
				goto IL_003e;
			__obf_state_2230_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericId>())
				{
					goto __obf_state_2230_9;
				}
				goto IL_007b;
			__obf_state_2230_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetNumericPart[]>)(new ArrayFormatter<TS_GetNumericPart>()));
				goto IL_0073;
			__obf_state_2230_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericId>)(new UnmanagedFormatter<cfg.numeric.ENumericId>()));
				goto IL_007b;
			__obf_state_2230_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetNumericPart>)(new TS_GetNumericPartFormatter()));
				goto IL_00be;
			__obf_state_2230_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_003e;
				}
			IL_007b:
				goto __obf_state_2230_3;
			IL_00be:
				goto __obf_state_2230_8;
			IL_003e:
				goto __obf_state_2230_5;
			IL_0073:
				goto __obf_state_2230_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetNumericPart? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Multiply((-1698596379), (-1555418321)) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.numericId, in value.part, in value.isEnemy, in value.isTeam, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetNumericPart? value)
		{
			int num = 53;
			byte b = default;
			cfg.numeric.ENumericId eNumericId = default;
			bool flag = default;
			byte b2 = default;
			int num4 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			cfg.numeric.ENumericPart eNumericPart = default;
			bool flag2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 61:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 63;
						break;
					}
					goto IL_082d;
				case 20:
					value = new TS_GetNumericPart();
					num = ((!MemoryPackSerializer.release) ? 33 : 61);
					break;
				case 4:
					if (2 <= b)
					{
						num = 81;
						break;
					}
					goto IL_02e3;
				case 1:
					value.numericId = eNumericId;
					goto IL_0b5a;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 68;
						break;
					}
					goto IL_022f;
				case 28:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_015b;
				case 13:
					if (8 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03d3;
				case 52:
					value.isTeam = flag;
					goto IL_0a4b;
				case 63:
					value._UID = uID;
					goto IL_082d;
				case 34:
					value._tag = text2;
					goto IL_0c73;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					if (b != 7)
					{
						num = 74;
						break;
					}
					goto IL_022f;
				case 17:
					value._name = text;
					goto IL_0444;
				case 66:
					value._tag = text2;
					goto IL_0c7f;
				case 26:
					b2 = (byte)num4;
					num = ((b != b2) ? 49 : 79);
					break;
				case 75:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0b5a;
				case 81:
					value._name = text;
					goto IL_02e3;
				case 11:
					if (value != null)
					{
						goto IL_0341;
					}
					goto IL_05e5;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eNumericId = value.numericId;
					eNumericPart = value.part;
					flag2 = value.isEnemy;
					flag = value.isTeam;
					num2 = value.nodeIndex;
					goto IL_0651;
				case 60:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId, cfg.numeric.ENumericPart, bool, bool, int>(out eNumericId, out eNumericPart, out flag2, out flag, out num2);
					goto IL_05e5;
				case 59:
					value._ID = iD;
					goto IL_06c7;
				case 30:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eNumericId = value.numericId;
					eNumericPart = value.part;
					flag2 = value.isEnemy;
					flag = value.isTeam;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericPart>(out eNumericPart);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0341;
				case 33:
					if ((1) <= b)
					{
						num = 78;
						break;
					}
					goto IL_0cb9;
				case 21:
					value.nodeIndex = num2;
					return;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_022f;
				case 27:
					value._ID = iD;
					goto IL_015b;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_022f;
				case 8:
					value.part = eNumericPart;
					goto IL_019c;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 9)
					{
						num = 5;
						break;
					}
					goto IL_022f;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericPart>(out eNumericPart);
					if (b != 8)
					{
						num = 67;
						break;
					}
					goto IL_022f;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_09b4;
				case 69:
					num3 = 11;
					goto IL_0df3;
				case 71:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0ae6;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 77;
						break;
					}
					goto IL_022f;
				case 0:
					if (10 <= b)
					{
						num = 80;
						break;
					}
					goto IL_0809;
				case 50:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_09b4;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 76;
						break;
					}
					goto IL_022f;
				case 16:
					value.isEnemy = flag2;
					goto IL_0c8b;
				case 49:
					num = ((b <= b2) ? 72 : 35);
					break;
				case 57:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 73;
						break;
					}
					goto IL_022f;
				case 79:
					num = ((value != null) ? 30 : 60);
					break;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_0ae6;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_022f;
				case 36:
					if (10 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0a4b;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_022f;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 10)
					{
						num = 64;
						break;
					}
					goto IL_022f;
				case 18:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.numericId = eNumericId;
					value.part = eNumericPart;
					value.isEnemy = flag2;
					value.isTeam = flag;
					value.nodeIndex = num2;
					return;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 11;
					goto IL_022f;
				case 72:
					num = ((value != null) ? 37 : 22);
					break;
				case 41:
					num3 = 11;
					goto IL_0df3;
				case 38:
					value.part = eNumericPart;
					goto IL_03d3;
				case 46:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 9;
						break;
					}
					return;
				case 56:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					goto IL_019c;
				case 6:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_06c7;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_022f;
				case 62:
					value.numericId = eNumericId;
					goto IL_0ca1;
				case 12:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 66;
						break;
					}
					goto IL_0c7f;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 9)
					{
						num = 7;
						break;
					}
					goto IL_022f;
				case 45:
					if (9 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0c8b;
				case 22:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					eNumericId = (cfg.numeric.ENumericId)(0);
					eNumericPart = (cfg.numeric.ENumericPart)(0);
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_0651;
				case 40:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 21;
						break;
					}
					return;
				case 58:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_022f;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericPart>(out eNumericPart);
					if (b != 8)
					{
						num = 31;
						break;
					}
					goto IL_022f;
				case 25:
					if (7 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0ca1;
				case 80:
					value.isTeam = flag;
					goto IL_0809;
				case 10:
					value._grouptag = grouptag;
					goto IL_01fe;
				case 65:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0c73;
				case 9:
					value.nodeIndex = num2;
					return;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
					}
					goto IL_022f;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetNumericPart)), ((b2)), ((b)));
					return;
				case 15:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_01fe;
				case 78:
					value._UID = uID;
					goto IL_0cb9;
				case 47:
					value.isEnemy = flag2;
					goto IL_0daf;
				case 76:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_022f;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 57;
						break;
					}
					goto IL_022f;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 10)
					{
						num = 70;
						break;
					}
					goto IL_022f;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 69 : 41);
					}
					else
					{
						num = 51;
					}
					break;
				case 42:
					value._grouptag = grouptag;
					goto IL_02b2;
				case 51:
					value = null;
					return;
				case 39:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_02b2;
				case 48:
					if (9 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0daf;
				case 3:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0444;
				case 73:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 55;
							break;
						}
						goto IL_022f;
					}
					IL_019c:
					num = 45;
					break;
					IL_02b2:
					num = 12;
					break;
					IL_015b:
					num = 50;
					break;
					IL_0cb9:
					num = 3;
					break;
					IL_0daf:
					num = 36;
					break;
					IL_06c7:
					num = 71;
					break;
					IL_01fe:
					num = 65;
					break;
					IL_0651:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 19);
						break;
					}
					goto IL_022f;
					IL_022f:
					num = 11;
					break;
					IL_0ca1:
					num = 56;
					break;
					IL_0341:
					num = 18;
					break;
					IL_05e5:
					num = 20;
					break;
					IL_0b5a:
					num = 13;
					break;
					IL_0c7f:
					num = 6;
					break;
					IL_0444:
					num = 39;
					break;
					IL_082d:
					num = 4;
					break;
					IL_0c8b:
					num = 0;
					break;
					IL_0c73:
					num = 28;
					break;
					IL_0809:
					num = 40;
					break;
					IL_0a4b:
					num = 46;
					break;
					IL_0ae6:
					num = 75;
					break;
					IL_0df3:
					num4 = num3;
					num = 26;
					break;
					IL_09b4:
					num = 25;
					break;
					IL_02e3:
					num = 15;
					break;
					IL_03d3:
					num = 48;
					break;
				}
			}
		}
	}
}
