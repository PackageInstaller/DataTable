namespace VGame.UniScript.Impl
{
	[Name("判断当前回合策略卡类型", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断Owner所在队伍当前回合的策略卡类型是否等于指定类型。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_CheckAgainstTag : ATargetScriptBase, IMemoryPackable<TS_CheckAgainstTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_CheckAgainstTagFormatter : MemoryPackFormatter<TS_CheckAgainstTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_CheckAgainstTag value)
			{
				TS_CheckAgainstTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_CheckAgainstTag value)
			{
				TS_CheckAgainstTag.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.passive.EAgainstTag> againstTag;

		[NonSerialized]
		public ValueOutput<bool> result;

		static TS_CheckAgainstTag()
		{
			TS_CheckAgainstTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2213_default;
			__obf_state_2213_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_CheckAgainstTag[]>())
				{
					goto __obf_state_2213_4;
				}
				goto IL_0065;
			__obf_state_2213_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2213_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_CheckAgainstTag[]>)(new ArrayFormatter<TS_CheckAgainstTag>()));
				goto IL_0065;
			__obf_state_2213_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_CheckAgainstTag>())
				{
					goto __obf_state_2213_0;
				}
				goto IL_0026;
			__obf_state_2213_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2213_5;
				}
				return;
			__obf_state_2213_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_CheckAgainstTag>)(new TS_CheckAgainstTagFormatter()));
					goto IL_0026;
				}
			IL_0065:
				goto __obf_state_2213_2;
			IL_0026:
				goto __obf_state_2213_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_CheckAgainstTag? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_CheckAgainstTag? value)
		{
			int num = 42;
			byte b = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_04b0;
				case 15:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0193;
				case 36:
					num = ((value == null) ? 39 : 12);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 34;
					}
					else
					{
						num = 20;
					}
					break;
				case 53:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0709;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_CheckAgainstTag)), ((b2)), ((b)));
					return;
				case 19:
					value.nodeIndex = num2;
					return;
				case 28:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_08c3;
				case 55:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0733;
				case 45:
					value._inputPortValues = inputPortValues;
					goto IL_0733;
				case 10:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_04f3;
				case 25:
					num = ((b > b2) ? 47 : 36);
					break;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_04b0;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_04b0;
				case 16:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_01c8;
				case 26:
					value._UID = uID;
					goto IL_0920;
				case 9:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_00f3;
				case 29:
					value._grouptag = grouptag;
					goto IL_04f3;
				case 6:
					value._grouptag = grouptag;
					goto IL_0709;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_04b0;
				case 24:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 54:
					value._tag = text;
					goto IL_01c8;
				case 22:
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
					goto IL_074b;
				case 35:
					value._name = text2;
					goto IL_0619;
				case 34:
					b2 = (byte)num3;
					num = ((b != b2) ? 25 : 52);
					break;
				case 38:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0619;
				case 11:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0920;
				case 12:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0915;
				case 20:
					value = null;
					return;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_04b0;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_04b0;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_04b0;
				case 17:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_05aa;
				case 51:
					value._ID = iD;
					goto IL_08c3;
				case 43:
					if (value == null)
					{
						goto IL_05c2;
					}
					goto IL_074b;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_04b0;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_05aa;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_04b0;
				case 7:
					value.nodeIndex = num2;
					return;
				case 44:
					value._tag = text;
					goto IL_025f;
				case 41:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0386;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_04b0;
				case 8:
					value._name = text2;
					goto IL_00f3;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05c2;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_04b0;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_04b0;
				case 52:
					num = ((value == null) ? 40 : 22);
					break;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_025f;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_04b0;
				case 39:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0915;
				case 33:
					value._UID = uID;
					goto IL_0193;
				case 31:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 32;
						break;
					}
					goto IL_04b0;
				case 0:
					value._ID = iD;
					goto IL_0386;
				case 48:
					{
						value = new TS_CheckAgainstTag();
						num = (MemoryPackSerializer.release ? 11 : 15);
						break;
					}
					IL_00f3:
					num = 53;
					break;
					IL_0920:
					num = 9;
					break;
					IL_0709:
					num = 16;
					break;
					IL_01c8:
					num = 28;
					break;
					IL_0386:
					num = 55;
					break;
					IL_025f:
					num = 41;
					break;
					IL_04b0:
					num = 43;
					break;
					IL_05c2:
					num = 48;
					break;
					IL_05aa:
					num = 27;
					break;
					IL_04f3:
					num = 1;
					break;
					IL_0915:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 21);
						break;
					}
					goto IL_04b0;
					IL_0193:
					num = 38;
					break;
					IL_0733:
					num = 31;
					break;
					IL_08c3:
					num = 17;
					break;
					IL_0619:
					num = 10;
					break;
					IL_074b:
					num = 24;
					break;
				}
			}
		}
	}
}
