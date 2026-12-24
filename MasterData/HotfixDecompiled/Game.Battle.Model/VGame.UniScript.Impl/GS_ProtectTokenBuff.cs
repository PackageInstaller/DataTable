namespace VGame.UniScript.Impl
{
	[Name("保护Token数值效果", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("将Owner身上指定类型Token标记为「受保护」，处于受保护状态时无法被屏蔽Token节点屏蔽（若当前正被屏蔽会立刻恢复）。\n勾选「角色专属Token」后忽略Type，改为保护Owner当前Style在TBCharacterStyle.StyleToken里配置的所有Token。\nprotect=true 加保护，protect=false 取消保护。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ProtectTokenBuff : AGlobalScriptBase, IMemoryPackable<GS_ProtectTokenBuff>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ProtectTokenBuffFormatter : MemoryPackFormatter<GS_ProtectTokenBuff>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ProtectTokenBuff value)
			{
				GS_ProtectTokenBuff.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ProtectTokenBuff value)
			{
				GS_ProtectTokenBuff.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.token.ETokenType> type;

		[NonSerialized]
		public ValueInput<Unit> owner;

		[NonSerialized]
		public ValueInput<bool> protect;

		[NonSerialized]
		public ValueInput<bool> useStyleToken;

		[NonSerialized]
		public FlowOutput output;

		static GS_ProtectTokenBuff()
		{
			GS_ProtectTokenBuff.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2136_default;
			__obf_state_2136_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ProtectTokenBuff[]>())
				{
					goto __obf_state_2136_3;
				}
				goto IL_00ab;
			__obf_state_2136_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ProtectTokenBuff>)(new GS_ProtectTokenBuffFormatter()));
				goto IL_003c;
			__obf_state_2136_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ProtectTokenBuff>())
				{
					goto __obf_state_2136_1;
				}
				goto IL_003c;
			__obf_state_2136_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ProtectTokenBuff[]>)(new ArrayFormatter<GS_ProtectTokenBuff>()));
				goto IL_00ab;
			__obf_state_2136_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2136_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2136_4;
					}
					return;
				}
			IL_00ab:
				goto __obf_state_2136_0;
			IL_003c:
				goto __obf_state_2136_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ProtectTokenBuff? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ProtectTokenBuff? value)
		{
			int num = 32;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					num = ((b <= b2) ? 49 : 25);
					break;
				case 27:
					value._tag = text2;
					goto IL_013b;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 14:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0917;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_02a7;
				case 0:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 7:
					if (value != null)
					{
						goto IL_0822;
					}
					goto IL_08ac;
				case 17:
					value._grouptag = grouptag;
					goto IL_05ef;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_02a7;
				case 42:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0479;
				case 22:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_03d4;
				case 26:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0746;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_02a7;
				case 28:
					value._tag = text2;
					goto IL_0720;
				case 4:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0449;
				case 29:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0503;
				case 55:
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
					goto IL_0822;
				case 24:
					value.nodeIndex = num2;
					return;
				case 53:
					value.nodeIndex = num2;
					return;
				case 47:
					value._ID = iD;
					goto IL_0503;
				case 54:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 36:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_04d4;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_0917;
				case 10:
					value._name = text;
					goto IL_0746;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 41;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 33;
					break;
				case 41:
					value = null;
					return;
				case 20:
					value._UID = uID;
					goto IL_0479;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_02a7;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_02a7;
				case 40:
					value._name = text;
					goto IL_07cc;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_02a7;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ProtectTokenBuff)), ((b2)), ((b)));
					return;
				case 43:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_03ac;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_02a7;
				case 12:
					num = ((value == null) ? 51 : 55);
					break;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_02a7;
				case 35:
					value._grouptag = grouptag;
					goto IL_0650;
				case 18:
					value = new GS_ProtectTokenBuff();
					num = ((!MemoryPackSerializer.release) ? 42 : 43);
					break;
				case 49:
					num = ((value == null) ? 22 : 3);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02a7;
				case 9:
					value._ID = iD;
					goto IL_04d4;
				case 16:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_07cc;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08ac;
				case 34:
					value._UID = uID;
					goto IL_03ac;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02a7;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_02a7;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_02a7;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_02a7;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_0449;
				case 3:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_03d4;
				case 13:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0650;
				case 45:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_013b;
				case 21:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_05ef;
				case 33:
					b2 = (byte)num3;
					num = ((b == b2) ? 12 : 30);
					break;
				case 6:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0720;
				case 19:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 23;
							break;
						}
						goto IL_02a7;
					}
					IL_0503:
					num = 4;
					break;
					IL_0449:
					num = 0;
					break;
					IL_0720:
					num = 29;
					break;
					IL_013b:
					num = 36;
					break;
					IL_0746:
					num = 13;
					break;
					IL_0650:
					num = 6;
					break;
					IL_03d4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 50 : 44);
						break;
					}
					goto IL_02a7;
					IL_02a7:
					num = 7;
					break;
					IL_03ac:
					num = 26;
					break;
					IL_07cc:
					num = 21;
					break;
					IL_0917:
					num = 54;
					break;
					IL_0479:
					num = 16;
					break;
					IL_05ef:
					num = 45;
					break;
					IL_0822:
					num = 39;
					break;
					IL_04d4:
					num = 14;
					break;
					IL_08ac:
					num = 18;
					break;
				}
			}
		}
	}
}
