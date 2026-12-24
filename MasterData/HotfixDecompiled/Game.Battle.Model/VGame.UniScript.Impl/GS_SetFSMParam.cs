namespace VGame.UniScript.Impl
{
	[Name("设置fsm的参数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("按VariableDic配置，把每个参数写入unit的FSM变量表（面板可点\"刷新\"重新收集参数端口）。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SetFSMParam : AGlobalScriptBase, IMemoryPackable<GS_SetFSMParam>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SetFSMParamFormatter : MemoryPackFormatter<GS_SetFSMParam>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetFSMParam value)
			{
				GS_SetFSMParam.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SetFSMParam value)
			{
				GS_SetFSMParam.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("VariableDic")]
		[MemoryPackOrder(0)]
		public Dictionary<string, GS_TryUseSkill.STypeValue> VariableDic = new Dictionary<string, GS_TryUseSkill.STypeValue>();

		public ValueInput<Unit> unit;

		[NonSerialized]
		public FlowOutput output;

		static GS_SetFSMParam()
		{
			GS_SetFSMParam.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2152_default;
			__obf_state_2152_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, GS_TryUseSkill.STypeValue>>)(new DictionaryFormatter<string, GS_TryUseSkill.STypeValue>()));
				return;
			__obf_state_2152_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SetFSMParam>())
				{
					goto __obf_state_2152_6;
				}
				goto IL_00e7;
			__obf_state_2152_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, GS_TryUseSkill.STypeValue>>())
				{
					goto __obf_state_2152_3;
				}
				return;
			__obf_state_2152_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetFSMParam[]>)(new ArrayFormatter<GS_SetFSMParam>()));
				goto IL_008e;
			__obf_state_2152_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00f2;
			__obf_state_2152_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetFSMParam>)(new GS_SetFSMParamFormatter()));
				goto IL_00e7;
			__obf_state_2152_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SetFSMParam[]>())
				{
					goto __obf_state_2152_7;
				}
				goto IL_008e;
			__obf_state_2152_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2152_0;
					}
					goto IL_00f2;
				}
			IL_00f2:
				goto __obf_state_2152_4;
			IL_008e:
				goto __obf_state_2152_2;
			IL_00e7:
				goto __obf_state_2152_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetFSMParam? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.VariableDic);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SetFSMParam? value)
		{
			int num = 13;
			int num3 = default;
			byte b = default;
			Dictionary<string, GS_TryUseSkill.STypeValue> variableDic = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string grouptag = default;
			string text2 = default;
			int iD = default;
			string text = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					value.nodeIndex = num3;
					return;
				case 48:
					num = ((value == null) ? 60 : 19);
					break;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0495;
				case 12:
					value.VariableDic = variableDic;
					goto IL_06e2;
				case 46:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_03ac;
				case 17:
					value._tag = text2;
					goto IL_0234;
				case 35:
					value._grouptag = grouptag;
					goto IL_0527;
				case 52:
					value.VariableDic = variableDic;
					goto IL_092e;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_0495;
				case 45:
					if (6 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0163;
				case 7:
					value = new GS_SetFSMParam();
					num = (MemoryPackSerializer.release ? 39 : 33);
					break;
				case 56:
					value._inputPortValues = inputPortValues;
					goto IL_0163;
				case 38:
					if (value == null)
					{
						goto IL_019a;
					}
					goto IL_07c4;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_0495;
				case 16:
					value = null;
					return;
				case 30:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_06e2;
				case 25:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0240;
				case 0:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_093a;
				case 19:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					variableDic = value.VariableDic;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref variableDic);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_07c4;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_0495;
				case 5:
					value._tag = text2;
					goto IL_0922;
				case 42:
					value._name = text;
					goto IL_097b;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0495;
				case 4:
					num = ((b > b2) ? 57 : 22);
					break;
				case 15:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0527;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_0495;
				case 57:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SetFSMParam)), ((b2)), ((b)));
					return;
				case 58:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					variableDic = value.VariableDic;
					num3 = value.nodeIndex;
					goto IL_050c;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_093a;
				case 59:
					b2 = (byte)num2;
					num = ((b == b2) ? 48 : 4);
					break;
				case 9:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_02a9;
				case 22:
					num = ((value == null) ? 18 : 58);
					break;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref variableDic);
					if (b != 7)
					{
						num = 20;
						break;
					}
					goto IL_0495;
				case 36:
					value._ID = iD;
					goto IL_0240;
				case 61:
					value.nodeIndex = num3;
					return;
				case 47:
					value._UID = uID;
					goto IL_078f;
				case 39:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_078f;
				case 10:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.VariableDic = variableDic;
					value.nodeIndex = num3;
					return;
				case 18:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					variableDic = null;
					num3 = 0;
					goto IL_050c;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0495;
				case 2:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_03d5;
				case 60:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					variableDic = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, GS_TryUseSkill.STypeValue>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_019a;
				case 27:
					if (8 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 34:
					value._UID = uID;
					goto IL_0a15;
				case 50:
					value._ID = iD;
					goto IL_02a9;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_0495;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0495;
				case 31:
					value._name = text;
					goto IL_03ac;
				case 8:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0922;
				case 33:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0a15;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_0495;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref variableDic);
					if (b != 7)
					{
						num = 3;
						break;
					}
					goto IL_0495;
				case 37:
					if (8 <= b)
					{
						num = 61;
						break;
					}
					return;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_0495;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_0495;
				case 21:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0234;
				case 49:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_097b;
				case 44:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_092e;
				case 26:
					value._grouptag = grouptag;
					goto IL_03d5;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_0495;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 40;
						break;
					}
					goto IL_0495;
				default:
					{
						if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
						{
							num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
							num = 59;
						}
						else
						{
							num = 16;
						}
						break;
					}
					IL_097b:
					num = 15;
					break;
					IL_0922:
					num = 25;
					break;
					IL_0234:
					num = 9;
					break;
					IL_093a:
					num = 44;
					break;
					IL_0240:
					num = 45;
					break;
					IL_03ac:
					num = 2;
					break;
					IL_0a15:
					num = 49;
					break;
					IL_07c4:
					num = 10;
					break;
					IL_03d5:
					num = 8;
					break;
					IL_019a:
					num = 7;
					break;
					IL_078f:
					num = 46;
					break;
					IL_06e2:
					num = 37;
					break;
					IL_02a9:
					num = 0;
					break;
					IL_0163:
					num = 30;
					break;
					IL_050c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 32 : 1);
						break;
					}
					goto IL_0495;
					IL_0495:
					num = 38;
					break;
					IL_092e:
					num = 27;
					break;
					IL_0527:
					num = 21;
					break;
				}
			}
		}
	}
}
