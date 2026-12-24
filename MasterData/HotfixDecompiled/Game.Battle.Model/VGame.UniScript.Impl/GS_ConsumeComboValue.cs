namespace VGame.UniScript.Impl
{
	[Name("消耗连携值（耗蓝）", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("从consumeTarget身上扣掉consumeValue点连携值(Mana)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ConsumeComboValue : AGlobalScriptBase, IMemoryPackable<GS_ConsumeComboValue>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ConsumeComboValueFormatter : MemoryPackFormatter<GS_ConsumeComboValue>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ConsumeComboValue value)
			{
				GS_ConsumeComboValue.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ConsumeComboValue value)
			{
				GS_ConsumeComboValue.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<IUniAgent> consumeTarget;

		[NonSerialized]
		public ValueInput<FP> consumeValue;

		[NonSerialized]
		public FlowOutput output;

		static GS_ConsumeComboValue()
		{
			GS_ConsumeComboValue.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2087_default;
			__obf_state_2087_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ConsumeComboValue[]>)(new ArrayFormatter<GS_ConsumeComboValue>()));
				goto IL_004d;
			__obf_state_2087_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ConsumeComboValue[]>())
				{
					goto __obf_state_2087_2;
				}
				goto IL_004d;
			__obf_state_2087_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2087_0;
				}
				return;
			__obf_state_2087_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ConsumeComboValue>())
				{
					goto __obf_state_2087_3;
				}
				goto IL_0045;
			__obf_state_2087_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ConsumeComboValue>)(new GS_ConsumeComboValueFormatter()));
				goto IL_0045;
			__obf_state_2087_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_004d:
				goto __obf_state_2087_1;
			IL_0045:
				goto __obf_state_2087_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ConsumeComboValue? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ConsumeComboValue? value)
		{
			int num = 3;
			int num2 = default;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 22:
					value.nodeIndex = num2;
					return;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0728;
				case 7:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a6;
				case 33:
					b2 = (byte)num3;
					num = ((b == b2) ? 53 : 42);
					break;
				case 52:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_024f;
				case 21:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_02a6;
				case 39:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0227;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0728;
				case 35:
					value._name = text2;
					goto IL_024f;
				case 41:
					value._name = text2;
					goto IL_0710;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ConsumeComboValue)), ((b2)), ((b)));
					return;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_0728;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0728;
				case 44:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_036a;
				case 20:
					value._ID = iD;
					goto IL_0320;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_00f3;
				case 49:
					value.nodeIndex = num2;
					return;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_04cb;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0728;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0728;
				case 55:
					value._ID = iD;
					goto IL_07e3;
				case 51:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_00f3;
				case 43:
					num = ((value == null) ? 7 : 21);
					break;
				case 23:
					value._UID = uID;
					goto IL_04cb;
				case 4:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 11:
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
					goto IL_0166;
				case 46:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0320;
				case 10:
					value = new GS_ConsumeComboValue();
					num = ((!MemoryPackSerializer.release) ? 2 : 27);
					break;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_036a;
				case 34:
					if (value != null)
					{
						goto IL_0166;
					}
					goto IL_07cb;
				case 53:
					num = ((value == null) ? 5 : 11);
					break;
				case 48:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0634;
				case 50:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_0728;
				case 31:
					value = null;
					return;
				case 8:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0710;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0728;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_07cb;
				case 17:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_06dd;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0728;
				case 37:
					value._tag = text;
					goto IL_0227;
				case 19:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 45:
					value._grouptag = grouptag;
					goto IL_0634;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 31;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 33;
					break;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_0728;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_015a;
				case 9:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_07e3;
				case 16:
					value._tag = text;
					goto IL_08af;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0728;
				case 36:
					value._UID = uID;
					goto IL_015a;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_0728;
				case 1:
					value._grouptag = grouptag;
					goto IL_06dd;
				case 42:
					num = ((b > b2) ? 6 : 43);
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0728;
				case 47:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_08af;
				case 29:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							num = 40;
							break;
						}
						goto IL_0728;
					}
					IL_07e3:
					num = 44;
					break;
					IL_024f:
					num = 48;
					break;
					IL_08af:
					num = 46;
					break;
					IL_04cb:
					num = 8;
					break;
					IL_015a:
					num = 52;
					break;
					IL_00f3:
					num = 50;
					break;
					IL_0320:
					num = 51;
					break;
					IL_036a:
					num = 19;
					break;
					IL_06dd:
					num = 47;
					break;
					IL_0728:
					num = 34;
					break;
					IL_0710:
					num = 17;
					break;
					IL_0634:
					num = 39;
					break;
					IL_07cb:
					num = 10;
					break;
					IL_02a6:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 29 : 15);
						break;
					}
					goto IL_0728;
					IL_0166:
					num = 4;
					break;
					IL_0227:
					num = 9;
					break;
				}
			}
		}
	}
}
