namespace VGame.UniScript.Impl
{
	[Name("获取角色优势属性", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/数值")]
	[Game.Base.UniScript.CanvasCore.Design.Description("从破/防/专/闪四项实际值中，取Owner数值最大的那一项，输出其属性类型和数值。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetUnitAdvantageNumeric : ATargetScriptBase, IMemoryPackable<TS_GetUnitAdvantageNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetUnitAdvantageNumericFormatter : MemoryPackFormatter<TS_GetUnitAdvantageNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetUnitAdvantageNumeric value)
			{
				TS_GetUnitAdvantageNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetUnitAdvantageNumeric value)
			{
				TS_GetUnitAdvantageNumeric.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetUnitAdvantageNumeric()
		{
			TS_GetUnitAdvantageNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2241_default;
			__obf_state_2241_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetUnitAdvantageNumeric>())
				{
					goto __obf_state_2241_3;
				}
				goto IL_0026;
			__obf_state_2241_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetUnitAdvantageNumeric[]>())
				{
					goto __obf_state_2241_1;
				}
				goto IL_00a3;
			__obf_state_2241_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetUnitAdvantageNumeric>)(new TS_GetUnitAdvantageNumericFormatter()));
				goto IL_0026;
			__obf_state_2241_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetUnitAdvantageNumeric[]>)(new ArrayFormatter<TS_GetUnitAdvantageNumeric>()));
				goto IL_00a3;
			__obf_state_2241_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2241_2;
				}
				return;
			__obf_state_2241_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0026:
				goto __obf_state_2241_5;
			IL_00a3:
				goto __obf_state_2241_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetUnitAdvantageNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetUnitAdvantageNumeric? value)
		{
			int num = 5;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 55:
					num = ((value != null) ? 22 : 37);
					break;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 1;
						break;
					}
					goto IL_0156;
				case 45:
					if ((1) <= b2)
					{
						num = 7;
						break;
					}
					goto IL_07b6;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b2 != 7)
					{
					}
					goto IL_0156;
				case 25:
					value.nodeIndex = num3;
					return;
				case 9:
					if (2 <= b2)
					{
						num = 2;
						break;
					}
					goto IL_0310;
				case 8:
					value = null;
					return;
				case 34:
					if (2 <= b2)
					{
						num = 10;
						break;
					}
					goto IL_04a8;
				case 28:
					value = new TS_GetUnitAdvantageNumeric();
					num = ((!MemoryPackSerializer.release) ? 45 : 30);
					break;
				case 13:
					value._grouptag = grouptag;
					goto IL_0430;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 53;
						break;
					}
					goto IL_0156;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 8;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 27;
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 32;
						break;
					}
					goto IL_0156;
				case 41:
					if (5 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_0365;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 3;
						break;
					}
					goto IL_0156;
				case 48:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetUnitAdvantageNumeric)), ((b)), ((b2)));
					return;
				case 36:
					if (6 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_069f;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_0156;
				case 18:
					if (3 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_0430;
				case 33:
					if (5 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_028b;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 51;
						break;
					}
					goto IL_0156;
				case 26:
					value._ID = iD;
					goto IL_028b;
				case 47:
					if (4 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_0402;
				case 44:
					if (6 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_03f6;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 52;
						break;
					}
					goto IL_0156;
				case 2:
					value._name = text;
					goto IL_0310;
				case 29:
					num = ((value != null) ? 35 : 11);
					break;
				case 43:
					if (7 <= b2)
					{
						num = 17;
						break;
					}
					return;
				case 24:
					value._tag = text2;
					goto IL_019e;
				case 7:
					value._UID = uID;
					goto IL_07b6;
				case 49:
					value._ID = iD;
					goto IL_0365;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 54;
						break;
					}
					goto IL_0156;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_069f;
				case 4:
					if (3 <= b2)
					{
						num = 19;
						break;
					}
					goto IL_03c5;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_05c4;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 6;
						break;
					}
					goto IL_0156;
				case 0:
					if (4 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_019e;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_03f6;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_0156;
				case 19:
					value._grouptag = grouptag;
					goto IL_03c5;
				case 46:
					num = ((b2 <= b) ? 29 : 48);
					break;
				case 12:
					value._tag = text2;
					goto IL_0402;
				case 20:
					if (7 <= b2)
					{
						num = 25;
						break;
					}
					return;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0156;
				case 22:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_054f;
				case 42:
					value._UID = uID;
					goto IL_0936;
				case 16:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 21;
						break;
					}
					goto IL_0156;
				case 40:
					if (value == null)
					{
						goto IL_041a;
					}
					goto IL_054f;
				case 10:
					value._name = text;
					goto IL_04a8;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_041a;
				case 11:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_05c4;
				case 30:
					if ((1) <= b2)
					{
						num = 42;
						break;
					}
					goto IL_0936;
				case 17:
					value.nodeIndex = num3;
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 31;
						break;
					}
					goto IL_0156;
				case 27:
					{
						b = (byte)num2;
						num = ((b2 == b) ? 55 : 46);
						break;
					}
					IL_07b6:
					num = 9;
					break;
					IL_041a:
					num = 28;
					break;
					IL_069f:
					num = 20;
					break;
					IL_0936:
					num = 34;
					break;
					IL_054f:
					num = 16;
					break;
					IL_04a8:
					num = 4;
					break;
					IL_0365:
					num = 36;
					break;
					IL_05c4:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 23 : 15);
						break;
					}
					goto IL_0156;
					IL_03c5:
					num = 0;
					break;
					IL_019e:
					num = 41;
					break;
					IL_0310:
					num = 18;
					break;
					IL_03f6:
					num = 43;
					break;
					IL_0402:
					num = 33;
					break;
					IL_0430:
					num = 47;
					break;
					IL_028b:
					num = 44;
					break;
					IL_0156:
					num = 40;
					break;
				}
			}
		}
	}
}
