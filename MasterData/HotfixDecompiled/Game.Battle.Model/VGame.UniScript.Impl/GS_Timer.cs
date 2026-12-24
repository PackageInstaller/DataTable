namespace VGame.UniScript.Impl
{
	[Name("定时器", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("每帧累加时间，达到Time秒后触发Trigger出口；Loop=true会循环重来，Loop=false只触发一次；Stop停止并清零，Reset重新开始。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_Timer : AGlobalScriptBase, IMemoryPackable<GS_Timer>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_TimerFormatter : MemoryPackFormatter<GS_Timer>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_Timer value)
			{
				GS_Timer.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_Timer value)
			{
				GS_Timer.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		[fsHideInInspector]
		public bool Active;

		[NonSerialized]
		[fsHideInInspector]
		public FP TimeCounter = (FP)(0);

		public ValueInput<FP> Time;

		public ValueInput<bool> Loop;

		public FlowOutput Trigger;

		public FP TotalTime = (FP)(0);

		static GS_Timer()
		{
			GS_Timer.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2177_default;
			__obf_state_2177_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_Timer>())
				{
					goto __obf_state_2177_3;
				}
				goto IL_003c;
			__obf_state_2177_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2177_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_Timer[]>())
				{
					goto __obf_state_2177_1;
				}
				goto IL_0026;
			__obf_state_2177_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_Timer>)(new GS_TimerFormatter()));
				goto IL_003c;
			__obf_state_2177_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_Timer[]>)(new ArrayFormatter<GS_Timer>()));
				goto IL_0026;
			__obf_state_2177_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2177_2;
					}
					return;
				}
			IL_003c:
				goto __obf_state_2177_4;
			IL_0026:
				goto __obf_state_2177_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_Timer? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_Timer? value)
		{
			int num = 40;
			byte b = default;
			int num3 = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_036a;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_036a;
				case 55:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_038e;
				case 34:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_04e9;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_036a;
				case 13:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0907;
				case 10:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0611;
				case 2:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 50:
					value.nodeIndex = num3;
					return;
				case 19:
					value._name = text2;
					goto IL_038e;
				case 30:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_040b;
				case 18:
					value.nodeIndex = num3;
					return;
				case 47:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_036a;
				case 52:
					value._tag = text;
					goto IL_0590;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_033b;
				case 16:
					value = new GS_Timer();
					num = ((!MemoryPackSerializer.release) ? 4 : 13);
					break;
				case 26:
					num = ((b <= b2) ? 0 : 54);
					break;
				case 5:
					value = null;
					return;
				case 11:
					value._name = text2;
					goto IL_01d7;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_036a;
				case 14:
					value._tag = text;
					goto IL_01ef;
				case 24:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_01ef;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_036a;
				case 39:
					if (value == null)
					{
						goto IL_017b;
					}
					goto IL_040b;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_036a;
				case 36:
					b2 = (byte)num2;
					num = ((b == b2) ? 42 : 26);
					break;
				case 9:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_03c1;
				case 38:
					value._grouptag = grouptag;
					goto IL_0806;
				case 32:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_055c;
				case 51:
					value._grouptag = grouptag;
					goto IL_03c1;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_036a;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_036a;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_036a;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_036a;
				case 43:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0590;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_036a;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0674;
				case 42:
					num = ((value == null) ? 31 : 30);
					break;
				case 8:
					value._ID = iD;
					goto IL_04e9;
				case 49:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_055c;
				case 20:
					value._UID = uID;
					goto IL_0907;
				case 4:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0650;
				case 44:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0674;
				case 0:
					num = ((value == null) ? 49 : 32);
					break;
				case 1:
					value._UID = uID;
					goto IL_0650;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_036a;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_036a;
				case 7:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_033b;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_017b;
				case 6:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0806;
				case 28:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 54:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_Timer)), ((b2)), ((b)));
					return;
				case 37:
					value._ID = iD;
					goto IL_0611;
				case 48:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_01d7;
				default:
					{
						if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
						{
							num2 = (MemoryPackSerializer.release ? 7 : 7);
							num = 36;
						}
						else
						{
							num = 5;
						}
						break;
					}
					IL_01d7:
					num = 9;
					break;
					IL_0907:
					num = 48;
					break;
					IL_036a:
					num = 39;
					break;
					IL_033b:
					num = 2;
					break;
					IL_0650:
					num = 55;
					break;
					IL_0590:
					num = 34;
					break;
					IL_0674:
					num = 47;
					break;
					IL_04e9:
					num = 44;
					break;
					IL_055c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 27 : 3);
						break;
					}
					goto IL_036a;
					IL_040b:
					num = 28;
					break;
					IL_0806:
					num = 24;
					break;
					IL_03c1:
					num = 43;
					break;
					IL_038e:
					num = 6;
					break;
					IL_017b:
					num = 16;
					break;
					IL_0611:
					num = 7;
					break;
					IL_01ef:
					num = 10;
					break;
				}
			}
		}
	}
}
