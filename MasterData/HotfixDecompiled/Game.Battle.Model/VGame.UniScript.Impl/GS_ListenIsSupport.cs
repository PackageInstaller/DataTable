namespace VGame.UniScript.Impl
{
	[Name("监听是否援助", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听连携攻击(Support)事件维护IsSupport标记：援助开始时置true，攻击结束或下回合开始时置false；In输入按当前IsSupport走True/False，值变化时触发UpdateValue。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ListenIsSupport : AGlobalScriptBase, IMemoryPackable<GS_ListenIsSupport>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ListenIsSupportFormatter : MemoryPackFormatter<GS_ListenIsSupport>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ListenIsSupport value)
			{
				GS_ListenIsSupport.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ListenIsSupport value)
			{
				GS_ListenIsSupport.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<ETriggerTarget> eventTarget;

		[NonSerialized]
		public FlowOutput outTrue;

		[NonSerialized]
		public FlowOutput outFalse;

		[NonSerialized]
		public FlowOutput updateValue;

		public bool isSupport;

		public bool atkEndActive;

		static GS_ListenIsSupport()
		{
			GS_ListenIsSupport.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2113_default;
			__obf_state_2113_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ListenIsSupport>)(new GS_ListenIsSupportFormatter()));
				goto IL_0074;
			__obf_state_2113_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2113_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ListenIsSupport[]>())
				{
					goto __obf_state_2113_1;
				}
				goto IL_007c;
			__obf_state_2113_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2113_0;
				}
				return;
			__obf_state_2113_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ListenIsSupport>())
				{
					goto __obf_state_2113_5;
				}
				goto IL_0074;
			__obf_state_2113_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ListenIsSupport[]>)(new ArrayFormatter<GS_ListenIsSupport>()));
					goto IL_007c;
				}
			IL_0074:
				goto __obf_state_2113_3;
			IL_007c:
				goto __obf_state_2113_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ListenIsSupport? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ListenIsSupport? value)
		{
			int num = 2;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					value._UID = uID;
					goto IL_0715;
				case 36:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_02bc;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_041e;
				case 9:
					num = ((value != null) ? 40 : 46);
					break;
				case 1:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03ea;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_03f6;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_03f6;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_04de;
				case 45:
					if (value != null)
					{
						goto IL_012f;
					}
					goto IL_04de;
				case 7:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_03f6;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 52;
						break;
					}
					goto IL_03f6;
				case 16:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_08cc;
				case 43:
					num = ((value != null) ? 30 : 55);
					break;
				case 11:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0165;
				case 26:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 30:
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
					goto IL_012f;
				case 15:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_055a;
				case 48:
					num = ((b > b2) ? 14 : 9);
					break;
				case 46:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0502;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_03f6;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_03f6;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_03f6;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_03f6;
				case 49:
					value._grouptag = grouptag;
					goto IL_08cc;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_03f6;
				case 8:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 22:
					value = new GS_ListenIsSupport();
					num = ((!MemoryPackSerializer.release) ? 53 : 0);
					break;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ListenIsSupport)), ((b2)), ((b)));
					return;
				case 19:
					value.nodeIndex = num2;
					return;
				case 44:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_07e7;
				case 3:
					value._tag = text2;
					goto IL_02bc;
				case 10:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_041e;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_03f6;
				case 24:
					b2 = (byte)num3;
					num = ((b == b2) ? 43 : 48);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 37;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 24;
					break;
				case 29:
					value._grouptag = grouptag;
					goto IL_055a;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_03ea;
				case 32:
					value.nodeIndex = num2;
					return;
				case 53:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_04f6;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_03f6;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 17;
						break;
					}
					goto IL_03f6;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_03f6;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_03f6;
				case 27:
					value._ID = iD;
					goto IL_0682;
				case 40:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0502;
				case 33:
					value._name = text;
					goto IL_07db;
				case 13:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0682;
				case 23:
					value._tag = text2;
					goto IL_07e7;
				case 51:
					value._name = text;
					goto IL_0165;
				case 34:
					value._UID = uID;
					goto IL_04f6;
				case 0:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0715;
				case 35:
					value._ID = iD;
					goto IL_05be;
				case 31:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_07db;
				case 20:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_05be;
				case 37:
					{
						value = null;
						return;
					}
					IL_05be:
					num = 1;
					break;
					IL_02bc:
					num = 13;
					break;
					IL_07db:
					num = 15;
					break;
					IL_0682:
					num = 10;
					break;
					IL_03ea:
					num = 36;
					break;
					IL_055a:
					num = 54;
					break;
					IL_04f6:
					num = 31;
					break;
					IL_0165:
					num = 16;
					break;
					IL_0715:
					num = 11;
					break;
					IL_08cc:
					num = 44;
					break;
					IL_07e7:
					num = 20;
					break;
					IL_041e:
					num = 8;
					break;
					IL_012f:
					num = 26;
					break;
					IL_04de:
					num = 22;
					break;
					IL_0502:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 50 : 4);
						break;
					}
					goto IL_03f6;
					IL_03f6:
					num = 45;
					break;
				}
			}
		}
	}
}
