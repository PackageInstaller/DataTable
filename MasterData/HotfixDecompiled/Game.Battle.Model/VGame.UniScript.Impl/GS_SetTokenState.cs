namespace VGame.UniScript.Impl
{
	[Name("切换Token状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("切换Owner身上指定类型Token的State，用于替换该Token的加成配置。\nstate=0 表示恢复默认。同一Type在同一角色身上只会保留一个State。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SetTokenState : AGlobalScriptBase, IMemoryPackable<GS_SetTokenState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SetTokenStateFormatter : MemoryPackFormatter<GS_SetTokenState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetTokenState value)
			{
				GS_SetTokenState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SetTokenState value)
			{
				GS_SetTokenState.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.token.ETokenType> type;

		[NonSerialized]
		public ValueInput<Unit> owner;

		[NonSerialized]
		public ValueInput<int> state;

		[NonSerialized]
		public FlowOutput output;

		static GS_SetTokenState()
		{
			GS_SetTokenState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2154_default;
			__obf_state_2154_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2154_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetTokenState[]>)(new ArrayFormatter<GS_SetTokenState>()));
				goto IL_0047;
			__obf_state_2154_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetTokenState>)(new GS_SetTokenStateFormatter()));
				goto IL_002e;
			__obf_state_2154_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SetTokenState>())
				{
					goto __obf_state_2154_5;
				}
				goto IL_002e;
			__obf_state_2154_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2154_2;
				}
				return;
			__obf_state_2154_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_SetTokenState[]>())
					{
						goto __obf_state_2154_1;
					}
					goto IL_0047;
				}
			IL_0047:
				goto __obf_state_2154_3;
			IL_002e:
				goto __obf_state_2154_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetTokenState? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SetTokenState? value)
		{
			int num = 48;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					value.nodeIndex = num3;
					return;
				case 19:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_058d;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_04d6;
				case 8:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_04c0;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0397;
				case 12:
					num = ((value == null) ? 19 : 33);
					break;
				case 45:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_033d;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_0753;
				case 34:
					value._grouptag = grouptag;
					goto IL_092a;
				case 53:
					value._tag = text2;
					goto IL_0264;
				case 36:
					value._UID = uID;
					goto IL_0206;
				case 14:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0753;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_04d6;
				case 23:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_092a;
				case 0:
					if (value == null)
					{
						goto IL_0397;
					}
					goto IL_0483;
				case 26:
					value = new GS_SetTokenState();
					num = (MemoryPackSerializer.release ? 54 : 45);
					break;
				case 46:
					value._tag = text2;
					goto IL_088d;
				case 37:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_04d6;
				case 2:
					num = ((value == null) ? 38 : 11);
					break;
				case 6:
					value._grouptag = grouptag;
					goto IL_05f2;
				case 40:
					value._UID = uID;
					goto IL_033d;
				case 52:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 41:
					value._ID = iD;
					goto IL_04c0;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_04d6;
				case 21:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_00f3;
				case 35:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0264;
				case 4:
					value._name = text;
					goto IL_04e2;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_04d6;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_04d6;
				case 51:
					num = ((b > b2) ? 10 : 12);
					break;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_083a;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_04d6;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 47;
						break;
					}
					goto IL_04d6;
				case 54:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0206;
				case 7:
					value._name = text;
					goto IL_00f3;
				case 5:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_083a;
				case 33:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_058d;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_04d6;
				case 20:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_04d6;
				case 28:
					value._ID = iD;
					goto IL_0164;
				case 9:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_05f2;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_04d6;
				case 29:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_04e2;
				case 30:
					value.nodeIndex = num3;
					return;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_04d6;
				case 13:
					b2 = (byte)num2;
					num = ((b == b2) ? 2 : 51);
					break;
				case 11:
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
					goto IL_0483;
				case 32:
					value = null;
					return;
				case 24:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0164;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_04d6;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 32;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 13;
					break;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SetTokenState)), ((b2)), ((b)));
					return;
				case 44:
					if (4 <= b)
					{
						num = 46;
						break;
					}
					goto IL_088d;
				case 27:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							num = 25;
							break;
						}
						goto IL_04d6;
					}
					IL_058d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 27 : 18);
						break;
					}
					goto IL_04d6;
					IL_0397:
					num = 26;
					break;
					IL_088d:
					num = 24;
					break;
					IL_0483:
					num = 52;
					break;
					IL_04c0:
					num = 5;
					break;
					IL_0164:
					num = 14;
					break;
					IL_0206:
					num = 29;
					break;
					IL_0264:
					num = 8;
					break;
					IL_083a:
					num = 20;
					break;
					IL_092a:
					num = 44;
					break;
					IL_0753:
					num = 37;
					break;
					IL_04e2:
					num = 23;
					break;
					IL_04d6:
					num = 0;
					break;
					IL_00f3:
					num = 9;
					break;
					IL_033d:
					num = 21;
					break;
					IL_05f2:
					num = 35;
					break;
				}
			}
		}
	}
}
