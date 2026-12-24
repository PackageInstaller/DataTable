namespace VGame.UniScript.Impl
{
	[Name("Switch Token Type", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Token Type", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchTokenType : FlowControlNode, IMemoryPackable<SwitchTokenType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchTokenTypeFormatter : MemoryPackFormatter<SwitchTokenType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchTokenType value)
			{
				SwitchTokenType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchTokenType value)
			{
				SwitchTokenType.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("comparisonOutputs")]
		[MemoryPackOrder(0)]
		[Name("Cases", 0)]
		public List<cfg.token.ETokenType> comparisonOutputs = new List<cfg.token.ETokenType>();

		static SwitchTokenType()
		{
			SwitchTokenType.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2207_default;
			__obf_state_2207_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2207_3;
				}
				goto IL_00f3;
			__obf_state_2207_1:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchTokenType[]>())
				{
					goto __obf_state_2207_5;
				}
				goto IL_00fe;
			__obf_state_2207_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.token.ETokenType>>())
				{
					goto __obf_state_2207_6;
				}
				goto IL_00dd;
			__obf_state_2207_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchTokenType>())
				{
					goto __obf_state_2207_8;
				}
				goto IL_009f;
			__obf_state_2207_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchTokenType>)(new SwitchTokenTypeFormatter()));
				goto IL_009f;
			__obf_state_2207_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.token.ETokenType>>)(new ListFormatter<cfg.token.ETokenType>()));
				goto IL_00dd;
			__obf_state_2207_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00f3;
			__obf_state_2207_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchTokenType[]>)(new ArrayFormatter<SwitchTokenType>()));
				goto IL_00fe;
			__obf_state_2207_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.token.ETokenType>)(new UnmanagedFormatter<cfg.token.ETokenType>()));
				return;
			__obf_state_2207_9:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.token.ETokenType>())
					{
						goto __obf_state_2207_0;
					}
					return;
				}
			IL_00f3:
				goto __obf_state_2207_7;
			IL_00fe:
				goto __obf_state_2207_4;
			IL_009f:
				goto __obf_state_2207_1;
			IL_00dd:
				goto __obf_state_2207_9;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchTokenType? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.comparisonOutputs);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchTokenType? value)
		{
			int num = 39;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<cfg.token.ETokenType> list = default;
			int num2 = default;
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
				case 32:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 60;
						break;
					}
					goto IL_06c8;
				case 59:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 25:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					list = null;
					num2 = 0;
					goto IL_066a;
				case 13:
					num = ((value != null) ? 40 : 30);
					break;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_09ea;
				case 22:
					value = new SwitchTokenType();
					num = ((!MemoryPackSerializer.release) ? 57 : 52);
					break;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_078d;
				case 4:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0136;
				case 46:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0833;
				case 28:
					if (3 <= b)
					{
						num = 58;
						break;
					}
					goto IL_09d2;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_09ea;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.token.ETokenType>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_019f;
				case 6:
					value.comparisonOutputs = list;
					goto IL_0675;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 61;
						break;
					}
					goto IL_09ea;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_09ea;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 19;
						break;
					}
					goto IL_09ea;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 51;
						break;
					}
					goto IL_09ea;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_06d4;
				case 10:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_06d4;
				case 17:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					goto IL_03a6;
				case 57:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0224;
				case 21:
					value._ID = iD;
					goto IL_088a;
				case 45:
					value._UID = uID;
					goto IL_051b;
				case 55:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					goto IL_066a;
				case 52:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_051b;
				case 27:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_078d;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_09ea;
				case 9:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_088a;
				case 18:
					num = ((value == null) ? 25 : 55);
					break;
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchTokenType)), ((b2)), ((b)));
					return;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_09ea;
				case 1:
					if (value == null)
					{
						goto IL_019f;
					}
					goto IL_09de;
				case 11:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_05f3;
				case 60:
					value._tag = text;
					goto IL_06c8;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_09ea;
				case 42:
					value.comparisonOutputs = list;
					goto IL_03a6;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_09ea;
				case 47:
					value._tag = text;
					goto IL_05f3;
				case 38:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0675;
				case 36:
					value._grouptag = grouptag;
					goto IL_0136;
				case 0:
					value._UID = uID;
					goto IL_0224;
				case 53:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.comparisonOutputs = list;
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 54;
					}
					else
					{
						num = 43;
					}
					break;
				case 50:
					value._ID = iD;
					goto IL_0833;
				case 33:
					value._name = text2;
					goto IL_0527;
				case 56:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0527;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_09ea;
				case 58:
					value._grouptag = grouptag;
					goto IL_09d2;
				case 41:
					num = ((b <= b2) ? 18 : 44);
					break;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_09ea;
				case 37:
					value._name = text2;
					goto IL_038e;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_09ea;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_09ea;
				case 16:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					return;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_09ea;
				case 8:
					value.nodeIndex = num2;
					return;
				case 43:
					value = null;
					return;
				case 40:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_09de;
				case 54:
					b2 = (byte)num3;
					num = ((b != b2) ? 41 : 13);
					break;
				case 31:
					value.nodeIndex = num2;
					return;
				case 2:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_09ea;
				case 23:
					{
						if (2 <= b)
						{
							num = 37;
							break;
						}
						goto IL_038e;
					}
					IL_06d4:
					num = 38;
					break;
					IL_066a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 20);
						break;
					}
					goto IL_09ea;
					IL_038e:
					num = 4;
					break;
					IL_06c8:
					num = 9;
					break;
					IL_0527:
					num = 28;
					break;
					IL_0675:
					num = 59;
					break;
					IL_019f:
					num = 22;
					break;
					IL_09d2:
					num = 32;
					break;
					IL_05f3:
					num = 46;
					break;
					IL_09de:
					num = 53;
					break;
					IL_09ea:
					num = 1;
					break;
					IL_0833:
					num = 10;
					break;
					IL_0136:
					num = 11;
					break;
					IL_051b:
					num = 23;
					break;
					IL_088a:
					num = 27;
					break;
					IL_0224:
					num = 56;
					break;
					IL_078d:
					num = 17;
					break;
					IL_03a6:
					num = 16;
					break;
				}
			}
		}
	}
}
