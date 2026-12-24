namespace VGame.UniScript.Impl
{
	[Name("设置策略卡结算方式", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("设置Owner所在队伍的策略卡结算方式(TacticType)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SetTacticCalcType : ATargetScriptBase, IMemoryPackable<TS_SetTacticCalcType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SetTacticCalcTypeFormatter : MemoryPackFormatter<TS_SetTacticCalcType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetTacticCalcType value)
			{
				TS_SetTacticCalcType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SetTacticCalcType value)
			{
				TS_SetTacticCalcType.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<eTeamTacticType> type;

		[NonSerialized]
		public FlowOutput output;

		static TS_SetTacticCalcType()
		{
			TS_SetTacticCalcType.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2250_default;
			__obf_state_2250_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2250_2;
				}
				return;
			__obf_state_2250_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetTacticCalcType>())
				{
					goto __obf_state_2250_5;
				}
				goto IL_0055;
			__obf_state_2250_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetTacticCalcType[]>)(new ArrayFormatter<TS_SetTacticCalcType>()));
				goto IL_007f;
			__obf_state_2250_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2250_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetTacticCalcType[]>())
				{
					goto __obf_state_2250_0;
				}
				goto IL_007f;
			__obf_state_2250_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetTacticCalcType>)(new TS_SetTacticCalcTypeFormatter()));
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_2250_3;
			IL_007f:
				goto __obf_state_2250_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetTacticCalcType? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SetTacticCalcType? value)
		{
			int num = 43;
			byte b = default;
			int iD = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string grouptag = default;
			string text2 = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 55:
					num = ((value != null) ? 19 : 39);
					break;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_055a;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_055a;
				case 8:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 1:
					value.nodeIndex = num2;
					return;
				case 17:
					value._grouptag = grouptag;
					goto IL_06d4;
				case 52:
					value = null;
					return;
				case 25:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_06c8;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_055a;
				case 54:
					value._UID = uID;
					goto IL_06c8;
				case 19:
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
					goto IL_0566;
				case 0:
					value._ID = iD;
					goto IL_078b;
				case 24:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0219;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_055a;
				case 7:
					if (value == null)
					{
						goto IL_01aa;
					}
					goto IL_0566;
				case 46:
					value._tag = text2;
					goto IL_018d;
				case 51:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 26:
					value.nodeIndex = num2;
					return;
				case 44:
					num = ((value != null) ? 50 : 41);
					break;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 42;
						break;
					}
					goto IL_055a;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_01aa;
				case 6:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0369;
				case 14:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_04de;
				case 2:
					num = ((b <= b2) ? 44 : 9);
					break;
				case 33:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 11:
					value._tag = text2;
					goto IL_0369;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_055a;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 53;
						break;
					}
					goto IL_055a;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_055a;
				case 30:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_01e9;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 23;
					}
					else
					{
						num = 52;
					}
					break;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_050e;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_055a;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_055a;
				case 3:
					value = new TS_SetTacticCalcType();
					num = (MemoryPackSerializer.release ? 25 : 30);
					break;
				case 50:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0866;
				case 5:
					value._name = text;
					goto IL_031c;
				case 36:
					value._grouptag = grouptag;
					goto IL_0219;
				case 29:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_06d4;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_055a;
				case 38:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_031c;
				case 34:
					value._ID = iD;
					goto IL_087d;
				case 13:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_078b;
				case 23:
					b2 = (byte)num3;
					num = ((b != b2) ? 2 : 55);
					break;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SetTacticCalcType)), ((b2)), ((b)));
					return;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_055a;
				case 4:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_050e;
				case 20:
					value._name = text;
					goto IL_04de;
				case 41:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0866;
				case 21:
					value._UID = uID;
					goto IL_01e9;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_055a;
				case 16:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0634;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_055a;
				case 47:
					if (4 <= b)
					{
						num = 46;
						break;
					}
					goto IL_018d;
				case 10:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_087d;
				case 40:
					{
						value._inputPortValues = inputPortValues;
						goto IL_0634;
					}
					IL_04de:
					num = 29;
					break;
					IL_06d4:
					num = 6;
					break;
					IL_0369:
					num = 13;
					break;
					IL_0634:
					num = 33;
					break;
					IL_087d:
					num = 4;
					break;
					IL_031c:
					num = 24;
					break;
					IL_0866:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 45 : 15);
						break;
					}
					goto IL_055a;
					IL_018d:
					num = 10;
					break;
					IL_01aa:
					num = 3;
					break;
					IL_050e:
					num = 8;
					break;
					IL_0219:
					num = 47;
					break;
					IL_0566:
					num = 51;
					break;
					IL_078b:
					num = 16;
					break;
					IL_01e9:
					num = 38;
					break;
					IL_055a:
					num = 7;
					break;
					IL_06c8:
					num = 14;
					break;
				}
			}
		}
	}
}
