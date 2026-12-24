namespace VGame.UniScript.Impl
{
	[Name("读Numeric", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/数值")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取指定数值(Numeric)的最终值。可通过isTeam/isEnemy切换取Owner本人、Owner队伍或敌方对应对象上的值。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetNumeric : ATargetScriptBase, IMemoryPackable<TS_GetNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetNumericFormatter : MemoryPackFormatter<TS_GetNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetNumeric value)
			{
				TS_GetNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetNumeric value)
			{
				TS_GetNumeric.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.numeric.ENumericId> numeric;

		public ValueInput<bool> isTeam;

		public ValueInput<bool> isEnemy;

		static TS_GetNumeric()
		{
			TS_GetNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2229_default;
			__obf_state_2229_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2229_5;
				}
				return;
			__obf_state_2229_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetNumeric[]>)(new ArrayFormatter<TS_GetNumeric>()));
				goto IL_0069;
			__obf_state_2229_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2229_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetNumeric>)(new TS_GetNumericFormatter()));
				goto IL_0059;
			__obf_state_2229_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetNumeric>())
				{
					goto __obf_state_2229_4;
				}
				goto IL_0059;
			__obf_state_2229_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetNumeric[]>())
					{
						goto __obf_state_2229_1;
					}
					goto IL_0069;
				}
			IL_0069:
				goto __obf_state_2229_2;
			IL_0059:
				goto __obf_state_2229_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetNumeric? value)
		{
			int num = 40;
			int num2 = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			byte b = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != 7)
					{
					}
					goto IL_07e6;
				case 49:
					value._UID = uID;
					goto IL_01e7;
				case 31:
					if (5 <= b2)
					{
						num = 39;
						break;
					}
					goto IL_0271;
				case 34:
					if (2 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_05c8;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 7;
						break;
					}
					goto IL_07e6;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 12;
						break;
					}
					goto IL_07e6;
				case 4:
					value = new TS_GetNumeric();
					num = (MemoryPackSerializer.release ? 1 : 15);
					break;
				case 52:
					value._name = text;
					goto IL_06aa;
				case 53:
					value.nodeIndex = num2;
					return;
				case 41:
					if (7 <= b2)
					{
						num = 36;
						break;
					}
					return;
				case 44:
					if (4 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_03b7;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 25;
						break;
					}
					goto IL_07e6;
				case 51:
					value._ID = iD;
					goto IL_0549;
				case 18:
					value._tag = text2;
					goto IL_07f2;
				case 8:
					if (3 <= b2)
					{
						num = 45;
						break;
					}
					goto IL_04a6;
				case 6:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 21:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0637;
				case 1:
					if ((1) <= b2)
					{
						num = 17;
						break;
					}
					goto IL_05d4;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_0171;
				case 15:
					if ((1) <= b2)
					{
						num = 49;
						break;
					}
					goto IL_01e7;
				case 19:
					num = ((value == null) ? 21 : 20);
					break;
				case 39:
					value._ID = iD;
					goto IL_0271;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_07e6;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 9;
						break;
					}
					goto IL_07e6;
				case 2:
					b = (byte)num3;
					num = ((b2 != b) ? 38 : 29);
					break;
				case 45:
					value._grouptag = grouptag;
					goto IL_04a6;
				case 27:
					if (7 <= b2)
					{
						num = 53;
						break;
					}
					return;
				case 10:
					if (3 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_059b;
				case 46:
					value = null;
					return;
				case 35:
					if (5 <= b2)
					{
						num = 51;
						break;
					}
					goto IL_0549;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 43;
						break;
					}
					goto IL_07e6;
				case 22:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 18;
						break;
					}
					goto IL_07f2;
				case 38:
					num = ((b2 > b) ? 30 : 19);
					break;
				case 23:
					value._name = text;
					goto IL_05c8;
				case 29:
					num = ((value != null) ? 32 : 16);
					break;
				case 42:
					if (value != null)
					{
						goto IL_0165;
					}
					goto IL_03da;
				case 17:
					value._UID = uID;
					goto IL_05d4;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 46;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 2;
					break;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 5;
						break;
					}
					goto IL_07e6;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 3;
						break;
					}
					goto IL_07e6;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 28;
						break;
					}
					goto IL_07e6;
				case 11:
					if (6 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_0171;
				case 36:
					value.nodeIndex = num2;
					return;
				case 54:
					if (2 <= b2)
					{
						num = 52;
						break;
					}
					goto IL_06aa;
				case 0:
					if (6 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_011d;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 48;
						break;
					}
					goto IL_07e6;
				case 20:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0637;
				case 37:
					value._grouptag = grouptag;
					goto IL_059b;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03da;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 47;
						break;
					}
					goto IL_07e6;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 13;
						break;
					}
					goto IL_07e6;
				case 33:
					value._tag = text2;
					goto IL_03b7;
				case 32:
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
					goto IL_0165;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 26;
						break;
					}
					goto IL_07e6;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetNumeric)), ((b)), ((b2)));
					return;
				case 50:
					{
						value._inputPortValues = inputPortValues;
						goto IL_011d;
					}
					IL_0171:
					num = 27;
					break;
					IL_05d4:
					num = 34;
					break;
					IL_011d:
					num = 41;
					break;
					IL_0637:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 55 : 14);
						break;
					}
					goto IL_07e6;
					IL_01e7:
					num = 54;
					break;
					IL_07f2:
					num = 35;
					break;
					IL_04a6:
					num = 44;
					break;
					IL_0165:
					num = 6;
					break;
					IL_03da:
					num = 4;
					break;
					IL_0549:
					num = 11;
					break;
					IL_05c8:
					num = 10;
					break;
					IL_03b7:
					num = 31;
					break;
					IL_059b:
					num = 22;
					break;
					IL_06aa:
					num = 8;
					break;
					IL_07e6:
					num = 42;
					break;
					IL_0271:
					num = 0;
					break;
				}
			}
		}
	}
}
