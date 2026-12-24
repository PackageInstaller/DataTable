namespace VGame.UniScript.Impl
{
	[Name("随机强制消除角色专属Token", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("从Owner当前风格持有数量大于0的专属Token类型中随机选择一种，强制消除指定数量(持有不足则清零)。没有任何持有时不消除。与档位无关，不触发Token消耗、返还或前置修改逻辑，保留当前档位。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_RandomClearCharacterToken : ATargetScriptBase, IMemoryPackable<TS_RandomClearCharacterToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_RandomClearCharacterTokenFormatter : MemoryPackFormatter<TS_RandomClearCharacterToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_RandomClearCharacterToken value)
			{
				TS_RandomClearCharacterToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_RandomClearCharacterToken value)
			{
				TS_RandomClearCharacterToken.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<int> clearNum;

		[NonSerialized]
		public cfg.token.ETokenType selectedType;

		[NonSerialized]
		public int clearedCount;

		[NonSerialized]
		public FlowOutput output;

		static TS_RandomClearCharacterToken()
		{
			TS_RandomClearCharacterToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2247_default;
			__obf_state_2247_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_RandomClearCharacterToken[]>)(new ArrayFormatter<TS_RandomClearCharacterToken>()));
				goto IL_00ae;
			__obf_state_2247_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_RandomClearCharacterToken[]>())
				{
					goto __obf_state_2247_3;
				}
				goto IL_00ae;
			__obf_state_2247_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2247_1;
				}
				return;
			__obf_state_2247_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_RandomClearCharacterToken>())
				{
					goto __obf_state_2247_2;
				}
				goto IL_003f;
			__obf_state_2247_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_RandomClearCharacterToken>)(new TS_RandomClearCharacterTokenFormatter()));
				goto IL_003f;
			__obf_state_2247_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00ae:
				goto __obf_state_2247_4;
			IL_003f:
				goto __obf_state_2247_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_RandomClearCharacterToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_RandomClearCharacterToken? value)
		{
			int num = 12;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					value._name = text;
					goto IL_044b;
				case 39:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0841;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0736;
				case 30:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_02e8;
				case 3:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_017b;
				case 34:
					value._UID = uID;
					goto IL_016f;
				case 15:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0415;
				case 42:
					value._grouptag = grouptag;
					goto IL_0228;
				case 11:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_044b;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_02e8;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_RandomClearCharacterToken)), ((b2)), ((b)));
					return;
				case 5:
					value._ID = iD;
					goto IL_0841;
				case 51:
					num = ((b > b2) ? 41 : 17);
					break;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_02e8;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_02e8;
				case 46:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 10:
					if (value != null)
					{
						goto IL_0163;
					}
					goto IL_0736;
				case 4:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0122;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_05c2;
				case 7:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_05c2;
				case 22:
					value.nodeIndex = num3;
					return;
				case 17:
					num = ((value != null) ? 21 : 20);
					break;
				case 25:
					num = ((value != null) ? 36 : 45);
					break;
				case 26:
					value._tag = text2;
					goto IL_0908;
				case 27:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_02e8;
				case 19:
					value._name = text;
					goto IL_07b1;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_02e8;
				case 32:
					value._grouptag = grouptag;
					goto IL_017b;
				case 6:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0908;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_02e8;
				case 36:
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
					goto IL_0163;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 30;
						break;
					}
					goto IL_02e8;
				case 50:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0228;
				case 52:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_04ab;
				case 9:
					value._UID = uID;
					goto IL_0492;
				case 2:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_02e8;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_02e8;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_02e8;
				case 21:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_00ff;
				case 28:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_016f;
				case 44:
					value = null;
					return;
				case 38:
					value._ID = iD;
					goto IL_0415;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_02e8;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_0122;
				case 35:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_07b1;
				case 40:
					b2 = (byte)num2;
					num = ((b == b2) ? 25 : 51);
					break;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_02e8;
				case 55:
					value = new TS_RandomClearCharacterToken();
					num = ((!MemoryPackSerializer.release) ? 23 : 28);
					break;
				case 53:
					value.nodeIndex = num3;
					return;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = 0;
					goto IL_00ff;
				case 13:
					value._tag = text2;
					goto IL_04ab;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 44;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 40;
					break;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_02e8;
				case 23:
					{
						if ((1) <= b)
						{
							num = 9;
							break;
						}
						goto IL_0492;
					}
					IL_05c2:
					num = 46;
					break;
					IL_0841:
					num = 4;
					break;
					IL_0122:
					num = 27;
					break;
					IL_0163:
					num = 2;
					break;
					IL_017b:
					num = 6;
					break;
					IL_00ff:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 47);
						break;
					}
					goto IL_02e8;
					IL_02e8:
					num = 10;
					break;
					IL_0492:
					num = 35;
					break;
					IL_04ab:
					num = 15;
					break;
					IL_0736:
					num = 55;
					break;
					IL_07b1:
					num = 3;
					break;
					IL_0228:
					num = 52;
					break;
					IL_0908:
					num = 39;
					break;
					IL_044b:
					num = 50;
					break;
					IL_0415:
					num = 7;
					break;
					IL_016f:
					num = 11;
					break;
				}
			}
		}
	}
}
