namespace VGame.UniScript.Impl
{
	[Name("打印日志", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按logType(Log/Warning/Error)输出一条日志msg。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_Log : AGlobalScriptBase, IMemoryPackable<GS_Log>, IMemoryPackFormatterRegister
	{
		public enum GSLogType
		{
			Log,
			Warning,
			Error
		}

		[Preserve]
		private sealed class GS_LogFormatter : MemoryPackFormatter<GS_Log>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_Log value)
			{
				GS_Log.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_Log value)
			{
				GS_Log.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<GSLogType> logType;

		public ValueInput<string> msg;

		[NonSerialized]
		public FlowOutput output;

		static GS_Log()
		{
			GS_Log.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2115_default;
			__obf_state_2115_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_Log[]>())
				{
					goto __obf_state_2115_0;
				}
				goto IL_0063;
			__obf_state_2115_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_Log>())
				{
					goto __obf_state_2115_5;
				}
				goto IL_0081;
			__obf_state_2115_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_Log>)(new GS_LogFormatter()));
				goto IL_0081;
			__obf_state_2115_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2115_4;
				}
				return;
			__obf_state_2115_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2115_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_Log[]>)(new ArrayFormatter<GS_Log>()));
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_2115_2;
			IL_0081:
				goto __obf_state_2115_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_Log? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_Log? value)
		{
			int num = 45;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text2 = default;
			string text = default;
			int num2 = default;
			string grouptag = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					value._tag = text;
					goto IL_05ae;
				case 26:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_063a;
				case 18:
					value._name = text2;
					goto IL_0131;
				case 32:
					if (value != null)
					{
						goto IL_0468;
					}
					goto IL_0596;
				case 8:
					value._UID = uID;
					goto IL_07dd;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_0119;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_0119;
				case 20:
					value._name = text2;
					goto IL_04ab;
				case 2:
					value._UID = uID;
					goto IL_031d;
				case 10:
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
					goto IL_0468;
				case 38:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_031d;
				case 29:
					num = ((b > b2) ? 11 : 52);
					break;
				case 48:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 14:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02ad;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0596;
				case 54:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0393;
				case 30:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_0119;
				case 52:
					num = ((value == null) ? 14 : 9);
					break;
				case 17:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0810;
				case 22:
					value._ID = iD;
					goto IL_0810;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 15;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 36;
					break;
				case 7:
					value.nodeIndex = num2;
					return;
				case 43:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_07dd;
				case 49:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 28:
					value._tag = text;
					goto IL_07e9;
				case 34:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_04ab;
				case 1:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0131;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0119;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0119;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_0119;
				case 36:
					b2 = (byte)num3;
					num = ((b != b2) ? 29 : 53);
					break;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0119;
				case 47:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0297;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_0119;
				case 3:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 4:
					value._grouptag = grouptag;
					goto IL_08f2;
				case 50:
					value._grouptag = grouptag;
					goto IL_089d;
				case 19:
					value._inputPortValues = inputPortValues;
					goto IL_0297;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_0119;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0119;
				case 5:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_07e9;
				case 37:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_05ae;
				case 31:
					value.nodeIndex = num2;
					return;
				case 16:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_089d;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0119;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_0119;
				case 9:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_02ad;
				case 15:
					value = null;
					return;
				case 41:
					value = new GS_Log();
					num = ((!MemoryPackSerializer.release) ? 38 : 43);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0119;
				case 6:
					value._ID = iD;
					goto IL_0393;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_Log)), ((b2)), ((b)));
					return;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0119;
				case 53:
					num = ((value == null) ? 44 : 10);
					break;
				case 33:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_08f2;
				case 21:
					{
						value._inputPortValues = inputPortValues;
						goto IL_063a;
					}
					IL_0810:
					num = 47;
					break;
					IL_0119:
					num = 32;
					break;
					IL_07dd:
					num = 34;
					break;
					IL_0393:
					num = 26;
					break;
					IL_02ad:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 25 : 40);
						break;
					}
					goto IL_0119;
					IL_0468:
					num = 49;
					break;
					IL_089d:
					num = 5;
					break;
					IL_08f2:
					num = 37;
					break;
					IL_0596:
					num = 41;
					break;
					IL_0297:
					num = 3;
					break;
					IL_0131:
					num = 33;
					break;
					IL_05ae:
					num = 54;
					break;
					IL_07e9:
					num = 17;
					break;
					IL_031d:
					num = 1;
					break;
					IL_063a:
					num = 48;
					break;
					IL_04ab:
					num = 16;
					break;
				}
			}
		}
	}
}
