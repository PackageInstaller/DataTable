namespace VGame.UniScript.Impl
{
	[Name("按协助类型修改成员数值", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ModifyAssistTypeMemberNumeric : AGlobalScriptBase, IMemoryPackable<GS_ModifyAssistTypeMemberNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ModifyAssistTypeMemberNumericFormatter : MemoryPackFormatter<GS_ModifyAssistTypeMemberNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyAssistTypeMemberNumeric value)
			{
				GS_ModifyAssistTypeMemberNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ModifyAssistTypeMemberNumeric value)
			{
				GS_ModifyAssistTypeMemberNumeric.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.Style.EStyleChangeType> assistType;

		public ValueInput<cfg.numeric.ENumericId> numericId;

		public ValueInput<cfg.numeric.ENumericPart> numericPart;

		public ValueInput<FP> value;

		public ValueInput<bool> isMinus;

		[NonSerialized]
		public FlowOutput output;

		[NonSerialized]
		public Dictionary<Entity, ModifierHandle> modifiers;

		static GS_ModifyAssistTypeMemberNumeric()
		{
			GS_ModifyAssistTypeMemberNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2119_default;
			__obf_state_2119_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2119_0;
				}
				return;
			__obf_state_2119_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyAssistTypeMemberNumeric[]>())
				{
					goto __obf_state_2119_1;
				}
				goto IL_006b;
			__obf_state_2119_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyAssistTypeMemberNumeric>())
				{
					goto __obf_state_2119_5;
				}
				goto IL_0063;
			__obf_state_2119_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyAssistTypeMemberNumeric[]>)(new ArrayFormatter<GS_ModifyAssistTypeMemberNumeric>()));
				goto IL_006b;
			__obf_state_2119_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyAssistTypeMemberNumeric>)(new GS_ModifyAssistTypeMemberNumericFormatter()));
				goto IL_0063;
			__obf_state_2119_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_006b:
				goto __obf_state_2119_4;
			IL_0063:
				goto __obf_state_2119_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyAssistTypeMemberNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ModifyAssistTypeMemberNumeric? value)
		{
			int num = 31;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0134;
				case 7:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0824;
				case 24:
					value._ID = iD;
					goto IL_0824;
				case 33:
					value._name = text;
					goto IL_02d5;
				case 12:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_07a0;
				case 42:
					value._ID = iD;
					goto IL_01bd;
				case 1:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_038d;
				case 23:
					value._grouptag = grouptag;
					goto IL_0167;
				case 18:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0167;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_0134;
				case 2:
					b2 = (byte)num3;
					num = ((b != b2) ? 6 : 47);
					break;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0134;
				case 17:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_089d;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_0134;
				case 21:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0684;
				case 40:
					value = null;
					return;
				case 52:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_05e8;
				case 5:
					value.nodeIndex = num2;
					return;
				case 6:
					num = ((b <= b2) ? 41 : 37);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_0134;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ModifyAssistTypeMemberNumeric)), ((b2)), ((b)));
					return;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_023f;
				case 41:
					num = ((value == null) ? 26 : 15);
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_0134;
				case 32:
					value._UID = uID;
					goto IL_03b1;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0134;
				case 4:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_075f;
				case 39:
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
					goto IL_00f3;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_0134;
				case 11:
					value._name = text;
					goto IL_07a0;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_089d;
				case 51:
					value._UID = uID;
					goto IL_0705;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0134;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0221;
				case 10:
					value._grouptag = grouptag;
					goto IL_038d;
				case 53:
					value.nodeIndex = num2;
					return;
				case 19:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_02d5;
				case 27:
					if ((1) <= b)
					{
						num = 51;
						break;
					}
					goto IL_0705;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 40;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 2;
					break;
				case 46:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_03b1;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0134;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_0134;
				case 35:
					value._tag = text2;
					goto IL_05e8;
				case 20:
					value._tag = text2;
					goto IL_0684;
				case 36:
					if (value != null)
					{
						goto IL_00f3;
					}
					goto IL_0221;
				case 8:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_01bd;
				case 3:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 28:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_075f;
				case 38:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0134;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_0134;
				case 0:
					value = new GS_ModifyAssistTypeMemberNumeric();
					num = ((!MemoryPackSerializer.release) ? 46 : 27);
					break;
				case 47:
					num = ((value == null) ? 44 : 39);
					break;
				case 26:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_023f;
				case 45:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 25;
							break;
						}
						goto IL_0134;
					}
					IL_038d:
					num = 21;
					break;
					IL_01bd:
					num = 4;
					break;
					IL_05e8:
					num = 8;
					break;
					IL_0684:
					num = 7;
					break;
					IL_089d:
					num = 28;
					break;
					IL_07a0:
					num = 18;
					break;
					IL_0221:
					num = 0;
					break;
					IL_02d5:
					num = 1;
					break;
					IL_0705:
					num = 19;
					break;
					IL_00f3:
					num = 38;
					break;
					IL_075f:
					num = 3;
					break;
					IL_03b1:
					num = 12;
					break;
					IL_0134:
					num = 36;
					break;
					IL_023f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 55 : 45);
						break;
					}
					goto IL_0134;
					IL_0167:
					num = 52;
					break;
					IL_0824:
					num = 17;
					break;
				}
			}
		}
	}
}
