namespace VGame.UniScript.Impl
{
	[Name("无效化Token数值效果", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("控制Owner身上指定类型Token的数值效果是否生效（面板加成/减益均清零）。\n勾选「角色专属Token」后忽略Type，改为无效化Owner当前Style在TBCharacterStyle.StyleToken里配置的所有Token。\nsuppress=true 无效化，suppress=false 恢复。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SuppressTokenBuff : AGlobalScriptBase, IMemoryPackable<GS_SuppressTokenBuff>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SuppressTokenBuffFormatter : MemoryPackFormatter<GS_SuppressTokenBuff>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SuppressTokenBuff value)
			{
				GS_SuppressTokenBuff.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SuppressTokenBuff value)
			{
				GS_SuppressTokenBuff.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.token.ETokenType> type;

		[NonSerialized]
		public ValueInput<Unit> owner;

		[NonSerialized]
		public ValueInput<bool> suppress;

		[NonSerialized]
		public ValueInput<bool> useStyleToken;

		[NonSerialized]
		public FlowOutput output;

		static GS_SuppressTokenBuff()
		{
			GS_SuppressTokenBuff.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2170_default;
			__obf_state_2170_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2170_2;
				}
				return;
			__obf_state_2170_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SuppressTokenBuff>())
				{
					goto __obf_state_2170_4;
				}
				goto IL_0074;
			__obf_state_2170_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2170_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SuppressTokenBuff[]>())
				{
					goto __obf_state_2170_1;
				}
				goto IL_006c;
			__obf_state_2170_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SuppressTokenBuff>)(new GS_SuppressTokenBuffFormatter()));
				goto IL_0074;
			__obf_state_2170_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SuppressTokenBuff[]>)(new ArrayFormatter<GS_SuppressTokenBuff>()));
					goto IL_006c;
				}
			IL_0074:
				goto __obf_state_2170_0;
			IL_006c:
				goto __obf_state_2170_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SuppressTokenBuff? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SuppressTokenBuff? value)
		{
			int num = 12;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					value = new GS_SuppressTokenBuff();
					num = (MemoryPackSerializer.release ? 10 : 4);
					break;
				case 35:
					value._UID = uID;
					goto IL_0841;
				case 20:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_084d;
				case 8:
					value._grouptag = grouptag;
					goto IL_024c;
				case 46:
					if (value != null)
					{
						goto IL_0202;
					}
					goto IL_0304;
				case 48:
					num = ((b <= b2) ? 40 : 21);
					break;
				case 42:
					value._tag = text2;
					goto IL_02f8;
				case 36:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_024c;
				case 11:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_02f8;
				case 30:
					value = null;
					return;
				case 51:
					value.nodeIndex = num2;
					return;
				case 17:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0121;
				case 33:
					value._grouptag = grouptag;
					goto IL_079c;
				case 5:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0490;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_019c;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_019c;
				case 43:
					value._UID = uID;
					goto IL_046c;
				case 19:
					value.nodeIndex = num2;
					return;
				case 14:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_02e0;
				case 37:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0367;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_019c;
				case 34:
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
					goto IL_0202;
				case 29:
					value._ID = iD;
					goto IL_0643;
				case 31:
					b2 = (byte)num3;
					num = ((b != b2) ? 48 : 3);
					break;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_019c;
				case 23:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_06b2;
				case 3:
					num = ((value != null) ? 34 : 53);
					break;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_019c;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_019c;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SuppressTokenBuff)), ((b2)), ((b)));
					return;
				case 41:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_052b;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0304;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_019c;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_019c;
				case 32:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_019c;
				case 4:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0841;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 31;
					}
					else
					{
						num = 30;
					}
					break;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_0121;
				case 38:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0643;
				case 16:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 27:
					value._ID = iD;
					goto IL_0367;
				case 1:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0490;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_046c;
				case 39:
					value._name = text;
					goto IL_02e0;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_019c;
				case 15:
					if (7 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_019c;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_084d;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_019c;
				case 40:
					num = ((value != null) ? 5 : 1);
					break;
				case 50:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_079c;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_019c;
				case 49:
					value._tag = text2;
					goto IL_052b;
				case 7:
					value._name = text;
					goto IL_06b2;
				case 54:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 45;
							break;
						}
						goto IL_019c;
					}
					IL_02e0:
					num = 50;
					break;
					IL_046c:
					num = 14;
					break;
					IL_0202:
					num = 16;
					break;
					IL_0490:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 28);
						break;
					}
					goto IL_019c;
					IL_0304:
					num = 6;
					break;
					IL_019c:
					num = 46;
					break;
					IL_024c:
					num = 41;
					break;
					IL_079c:
					num = 11;
					break;
					IL_0121:
					num = 15;
					break;
					IL_052b:
					num = 38;
					break;
					IL_084d:
					num = 32;
					break;
					IL_06b2:
					num = 36;
					break;
					IL_02f8:
					num = 37;
					break;
					IL_0643:
					num = 17;
					break;
					IL_0841:
					num = 23;
					break;
					IL_0367:
					num = 20;
					break;
				}
			}
		}
	}
}
