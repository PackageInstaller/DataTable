namespace VGame.UniScript.Impl
{
	[Name("获取Token数值", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取指定Token类型下某个字段的数值，可通过isEnemy切换取己方或敌方对应对象上的值。", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetTokenValue : ATargetScriptBase, IMemoryPackable<TS_GetTokenValue>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetTokenValueFormatter : MemoryPackFormatter<TS_GetTokenValue>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetTokenValue value)
			{
				TS_GetTokenValue.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetTokenValue value)
			{
				TS_GetTokenValue.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("nid")]
		[MemoryPackOrder(0)]
		public cfg.token.ETokenType tokenType;

		[fsSerializeAs("tkp")]
		[MemoryPackOrder(1)]
		public cfg.token.ETokenPartType tokenPart;

		[fsSerializeAs("ie")]
		[MemoryPackOrder(2)]
		public bool isEnemy;

		public override string name
		{
			get
			{
				int num = 3;
				object obj4 = default;
				object obj = default;
				object obj2 = default;
				while (true)
				{
					object obj3;
					string text;
					switch (num)
					{
					case 0:
						obj3 = obj4;
						text = "敌方";
						goto IL_0057;
					case 1:
						obj3 = obj4;
						text = "己方";
						goto IL_0057;
					case 2:
						{
							return ZString.Concat((string)(obj), (string)(obj2), (string)("."), (string)(((cfg.token.ETokenType)((int)tokenType)).ToLabelString()), (string)("."), (string)(((cfg.token.ETokenPartType)((int)tokenPart)).ToLabelString()));
						}
						IL_0057:
						obj2 = text;
						obj = obj3;
						num = 2;
						continue;
					}
					if (!isEnemy)
					{
						obj4 = "Token:";
						num = 1;
					}
					else
					{
						obj4 = "Token:";
						num = 0;
					}
				}
			}
		}

		static TS_GetTokenValue()
		{
			TS_GetTokenValue.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2240_default;
			__obf_state_2240_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetTokenValue>)(new TS_GetTokenValueFormatter()));
				goto IL_00c1;
			__obf_state_2240_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.token.ETokenPartType>)(new UnmanagedFormatter<cfg.token.ETokenPartType>()));
				return;
			__obf_state_2240_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.token.ETokenPartType>())
				{
					goto __obf_state_2240_2;
				}
				return;
			__obf_state_2240_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.token.ETokenType>())
				{
					goto __obf_state_2240_6;
				}
				goto IL_00da;
			__obf_state_2240_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetTokenValue>())
				{
					goto __obf_state_2240_9;
				}
				goto IL_00c1;
			__obf_state_2240_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2240_8;
				}
				goto IL_008c;
			__obf_state_2240_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetTokenValue[]>())
				{
					goto __obf_state_2240_7;
				}
				goto IL_0073;
			__obf_state_2240_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_008c;
			__obf_state_2240_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetTokenValue[]>)(new ArrayFormatter<TS_GetTokenValue>()));
				goto IL_0073;
			__obf_state_2240_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.token.ETokenType>)(new UnmanagedFormatter<cfg.token.ETokenType>()));
					goto IL_00da;
				}
			IL_0073:
				goto __obf_state_2240_5;
			IL_00c1:
				goto __obf_state_2240_4;
			IL_008c:
				goto __obf_state_2240_1;
			IL_00da:
				goto __obf_state_2240_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetTokenValue? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : ExprUtility.Add((-201418147), (201418157)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.tokenType, in value.tokenPart, in value.isEnemy, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetTokenValue? value)
		{
			int num = 74;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			bool flag = default;
			int iD = default;
			cfg.token.ETokenType eTokenType = default;
			cfg.token.ETokenPartType eTokenPartType = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 62;
						break;
					}
					goto IL_09de;
				case 53:
					value.isEnemy = flag;
					goto IL_04cf;
				case 12:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.tokenType = eTokenType;
					value.tokenPart = eTokenPartType;
					value.isEnemy = flag;
					value.nodeIndex = num2;
					return;
				case 38:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_056a;
				case 41:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_08d2;
				case 56:
					if (9 <= b)
					{
						num = 53;
						break;
					}
					goto IL_04cf;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_049f;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					ExprUtility.Add((-201418147), (201418157));
					goto IL_09de;
				case 0:
					value._ID = iD;
					goto IL_02b2;
				case 29:
					num = ((value == null) ? 3 : 44);
					break;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenPartType>(out eTokenPartType);
					if (b != 8)
					{
						num = 23;
						break;
					}
					goto IL_09de;
				case 27:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eTokenType = value.tokenType;
					eTokenPartType = value.tokenPart;
					flag = value.isEnemy;
					num2 = value.nodeIndex;
					goto IL_09f7;
				case 44:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eTokenType = value.tokenType;
					eTokenPartType = value.tokenPart;
					flag = value.isEnemy;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenPartType>(out eTokenPartType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0b37;
				case 34:
					num = ((b > b2) ? 20 : 55);
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 10)
					{
					}
					goto IL_09de;
				case 69:
					num4 = 10;
					goto IL_0cc8;
				case 39:
					value._UID = uID;
					goto IL_08d2;
				case 63:
					value.nodeIndex = num2;
					return;
				case 60:
					value.nodeIndex = num2;
					return;
				case 48:
					value.tokenPart = eTokenPartType;
					goto IL_0c44;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_09de;
				case 55:
					num = ((value != null) ? 27 : 68);
					break;
				case 2:
					value._tag = text2;
					goto IL_056a;
				case 49:
					value._grouptag = grouptag;
					goto IL_0a65;
				case 64:
					value = null;
					return;
				case 6:
					if (2 <= b)
					{
						num = 58;
						break;
					}
					goto IL_094b;
				case 42:
					if (5 <= b)
					{
						num = 65;
						break;
					}
					goto IL_01de;
				case 51:
					num4 = 10;
					goto IL_0cc8;
				case 11:
					if (9 <= b)
					{
						num = 43;
						break;
					}
					goto IL_07d7;
				case 46:
					value._UID = uID;
					goto IL_0907;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 57;
						break;
					}
					goto IL_09de;
				case 66:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_09d2;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 7)
					{
						num = 70;
						break;
					}
					goto IL_09de;
				case 58:
					value._name = text;
					goto IL_094b;
				case 1:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0a65;
				case 13:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_02b2;
				case 28:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					goto IL_04e9;
				case 31:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0486;
				case 37:
					value._tag = text2;
					goto IL_0486;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_09de;
				case 61:
					if (10 <= b)
					{
						num = 63;
						break;
					}
					return;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_09de;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_09de;
				case 14:
					value._grouptag = grouptag;
					goto IL_0401;
				case 43:
					value.isEnemy = flag;
					goto IL_07d7;
				case 35:
					if (10 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 67:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_09de;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 75;
						break;
					}
					goto IL_09de;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 7)
					{
						num = 72;
						break;
					}
					goto IL_09de;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_09de;
				case 73:
					value.tokenType = eTokenType;
					goto IL_07bf;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenPartType>(out eTokenPartType);
					if (b != 8)
					{
						num = 21;
						break;
					}
					goto IL_09de;
				case 19:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_049f;
				case 25:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_054e;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType, cfg.token.ETokenPartType, bool, int>(out eTokenType, out eTokenPartType, out flag, out num2);
					goto IL_0b1f;
				case 4:
					value._name = text;
					goto IL_054e;
				case 65:
					value._ID = iD;
					goto IL_01de;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 9)
					{
						num = 7;
						break;
					}
					goto IL_09de;
				case 50:
					value.tokenPart = eTokenPartType;
					goto IL_0745;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetTokenValue)), ((b2)), ((b)));
					return;
				case 18:
					value.tokenType = eTokenType;
					goto IL_04e9;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 9)
					{
						num = 47;
						break;
					}
					goto IL_09de;
				case 10:
					if (value == null)
					{
						goto IL_0b1f;
					}
					goto IL_0b37;
				case 26:
					b2 = (byte)num3;
					num = ((b != b2) ? 34 : 29);
					break;
				case 54:
					value = new TS_GetTokenValue();
					num = (MemoryPackSerializer.release ? 41 : 17);
					break;
				case 17:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0907;
				case 59:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0745;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_09de;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_09de;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_09d2;
				case 68:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					eTokenType = (cfg.token.ETokenType)ExprUtility.Multiply((-1691519837), (0));
					eTokenPartType = (cfg.token.ETokenPartType)(0);
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_09f7;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 51 : 69);
					}
					else
					{
						num = 64;
					}
					break;
				case 33:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0c44;
				case 75:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_09de;
				case 16:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0401;
				case 71:
					{
						if (7 <= b)
						{
							num = 73;
							break;
						}
						goto IL_07bf;
					}
					IL_01de:
					num = 19;
					break;
					IL_094b:
					num = 16;
					break;
					IL_0a65:
					num = 38;
					break;
					IL_049f:
					num = 28;
					break;
					IL_04cf:
					num = 35;
					break;
					IL_0c44:
					num = 11;
					break;
					IL_0745:
					num = 56;
					break;
					IL_0b1f:
					num = 54;
					break;
					IL_054e:
					num = 1;
					break;
					IL_0cc8:
					num3 = num4;
					num = 26;
					break;
					IL_07bf:
					num = 33;
					break;
					IL_0b37:
					num = 12;
					break;
					IL_0401:
					num = 31;
					break;
					IL_09f7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 67);
						break;
					}
					goto IL_09de;
					IL_08d2:
					num = 25;
					break;
					IL_09de:
					num = 10;
					break;
					IL_0486:
					num = 42;
					break;
					IL_04e9:
					num = 59;
					break;
					IL_056a:
					num = 13;
					break;
					IL_09d2:
					num = 71;
					break;
					IL_0907:
					num = 6;
					break;
					IL_02b2:
					num = 66;
					break;
					IL_07d7:
					num = 61;
					break;
				}
			}
		}
	}
}
