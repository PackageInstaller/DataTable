namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Calls one output based on it's probability to be selected, in comparison to all other outputs. The probability of each output is respectively set by the same name float input.\nFor example, if all input values are the same (eg '1'), then all outputs have the same chance to be called.", "")]
	[ContextDefinedInputs(new System.Type[]
	{
		typeof(Flow),
		typeof(float)
	})]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchProbabilityCustom : FlowControlNode, IMemoryPackable<SwitchProbabilityCustom>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchProbabilityCustomFormatter : MemoryPackFormatter<SwitchProbabilityCustom>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchProbabilityCustom value)
			{
				SwitchProbabilityCustom.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchProbabilityCustom value)
			{
				SwitchProbabilityCustom.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<FP> probabilityValue;

		public List<FlowOutput> probabilityOuts;

		static SwitchProbabilityCustom()
		{
			SwitchProbabilityCustom.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2202_default;
			__obf_state_2202_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchProbabilityCustom[]>)(new ArrayFormatter<SwitchProbabilityCustom>()));
				goto IL_009b;
			__obf_state_2202_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2202_1;
				}
				return;
			__obf_state_2202_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2202_5:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchProbabilityCustom[]>())
				{
					goto __obf_state_2202_2;
				}
				goto IL_009b;
			__obf_state_2202_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchProbabilityCustom>)(new SwitchProbabilityCustomFormatter()));
				goto IL_0074;
			__obf_state_2202_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchProbabilityCustom>())
					{
						goto __obf_state_2202_3;
					}
					goto IL_0074;
				}
			IL_009b:
				goto __obf_state_2202_4;
			IL_0074:
				goto __obf_state_2202_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchProbabilityCustom? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchProbabilityCustom? value)
		{
			int num = 20;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			string text2 = default;
			string text = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string grouptag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					goto IL_093c;
				case 53:
					value.nodeIndex = num3;
					return;
				case 7:
					value.nodeIndex = num3;
					return;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_032b;
				case 1:
					num = ((b > b2) ? 37 : 22);
					break;
				case 13:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 22:
					num = ((value != null) ? 12 : 10);
					break;
				case 29:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_053f;
				case 16:
					value._tag = text;
					goto IL_056f;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_02a0;
				case 52:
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
					goto IL_0557;
				case 49:
					value._ID = iD;
					goto IL_05b0;
				case 39:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 44:
					value._name = text2;
					goto IL_053f;
				case 40:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_01be;
				case 50:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_05b0;
				case 43:
					value._ID = iD;
					goto IL_093c;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_06cd;
				case 51:
					value._name = text2;
					goto IL_0731;
				case 35:
					num = ((value != null) ? 52 : 41);
					break;
				case 25:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_010f;
				case 55:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0731;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_0754;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_032b;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_032b;
				case 0:
					value._UID = uID;
					goto IL_01be;
				case 12:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_073d;
				case 54:
					value._grouptag = grouptag;
					goto IL_0129;
				case 42:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_056f;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_032b;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_032b;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_032b;
				case 9:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0129;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_032b;
				case 4:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0930;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 32;
					}
					else
					{
						num = 48;
					}
					break;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_0313;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_032b;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_032b;
				case 46:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 48:
					value = null;
					return;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchProbabilityCustom)), ((b2)), ((b)));
					return;
				case 21:
					value._tag = text;
					goto IL_0930;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_032b;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_032b;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_032b;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_032b;
				case 28:
					value._UID = uID;
					goto IL_02a0;
				case 10:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_073d;
				case 33:
					value._grouptag = grouptag;
					goto IL_010f;
				case 36:
					if (value != null)
					{
						goto IL_0557;
					}
					goto IL_06cd;
				case 32:
					b2 = (byte)num2;
					num = ((b != b2) ? 1 : 35);
					break;
				case 14:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0754;
				case 30:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0313;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_032b;
				case 17:
					{
						value = new SwitchProbabilityCustom();
						num = (MemoryPackSerializer.release ? 40 : 23);
						break;
					}
					IL_032b:
					num = 36;
					break;
					IL_0731:
					num = 9;
					break;
					IL_06cd:
					num = 17;
					break;
					IL_01be:
					num = 29;
					break;
					IL_0313:
					num = 39;
					break;
					IL_05b0:
					num = 30;
					break;
					IL_0930:
					num = 2;
					break;
					IL_0557:
					num = 46;
					break;
					IL_02a0:
					num = 55;
					break;
					IL_0129:
					num = 4;
					break;
					IL_073d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 34 : 18);
						break;
					}
					goto IL_032b;
					IL_056f:
					num = 50;
					break;
					IL_053f:
					num = 25;
					break;
					IL_0754:
					num = 13;
					break;
					IL_093c:
					num = 14;
					break;
					IL_010f:
					num = 42;
					break;
				}
			}
		}
	}
}
