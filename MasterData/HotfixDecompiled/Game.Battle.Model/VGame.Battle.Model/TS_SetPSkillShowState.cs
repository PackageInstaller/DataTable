namespace VGame.Battle.Model
{
	[Name("设置被动技能弹出状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[GraphType(EGraphType.PassiveSkill)]
	[Game.Base.UniScript.CanvasCore.Design.Description("设置当前buff所属被动技能的弹出状态。0=默认弹出；>0 按 NumericSkillId+State 查 TBPSkillShowTips", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SetPSkillShowState : ATargetScriptBase, IMemoryPackable<TS_SetPSkillShowState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SetPSkillShowStateFormatter : MemoryPackFormatter<TS_SetPSkillShowState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetPSkillShowState value)
			{
				TS_SetPSkillShowState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SetPSkillShowState value)
			{
				TS_SetPSkillShowState.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> state;

		public FlowOutput output;

		static TS_SetPSkillShowState()
		{
			TS_SetPSkillShowState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2430_default;
			__obf_state_2430_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetPSkillShowState>)(new TS_SetPSkillShowStateFormatter()));
				goto IL_0066;
			__obf_state_2430_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2430_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2430_0;
				}
				return;
			__obf_state_2430_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetPSkillShowState>())
				{
					goto __obf_state_2430_5;
				}
				goto IL_0066;
			__obf_state_2430_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetPSkillShowState[]>())
				{
					goto __obf_state_2430_1;
				}
				goto IL_009d;
			__obf_state_2430_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetPSkillShowState[]>)(new ArrayFormatter<TS_SetPSkillShowState>()));
					goto IL_009d;
				}
			IL_009d:
				goto __obf_state_2430_3;
			IL_0066:
				goto __obf_state_2430_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetPSkillShowState? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SetPSkillShowState? value)
		{
			int num = 13;
			byte b = default;
			int iD = default;
			byte b2 = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_017d;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_017d;
				case 20:
					value._name = text;
					goto IL_0226;
				case 53:
					value._tag = text2;
					goto IL_07b4;
				case 29:
					b2 = (byte)num2;
					num = ((b == b2) ? 38 : 8);
					break;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0413;
				case 9:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0407;
				case 18:
					value._grouptag = grouptag;
					goto IL_087f;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_024a;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_017d;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_036d;
				case 35:
					value._name = text;
					goto IL_04df;
				case 1:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0856;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_017d;
				case 22:
					value = new TS_SetPSkillShowState();
					num = ((!MemoryPackSerializer.release) ? 1 : 42);
					break;
				case 50:
					value._grouptag = grouptag;
					goto IL_0195;
				case 26:
					value._ID = iD;
					goto IL_0407;
				case 2:
					if (value != null)
					{
						goto IL_0340;
					}
					goto IL_0413;
				case 45:
					value._ID = iD;
					goto IL_021a;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_017d;
				case 28:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0195;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_017d;
				case 40:
					value._tag = text2;
					goto IL_02c4;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_017d;
				case 25:
					value.nodeIndex = num3;
					return;
				case 10:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_024a;
				case 23:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_017d;
				case 44:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_039f;
				case 12:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_04df;
				case 31:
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
					goto IL_0340;
				case 42:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_04a4;
				case 47:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_036d;
				case 38:
					num = ((value != null) ? 31 : 21);
					break;
				case 33:
					value._UID = uID;
					goto IL_04a4;
				case 54:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_021a;
				case 17:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_02c4;
				case 27:
					value._UID = uID;
					goto IL_0856;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_017d;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_017d;
				case 19:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 30:
					value = null;
					return;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_017d;
				case 52:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_039f;
				case 49:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_07b4;
				case 11:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 46:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0226;
				case 8:
					num = ((b <= b2) ? 16 : 55);
					break;
				case 3:
					value.nodeIndex = num3;
					return;
				case 55:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SetPSkillShowState)), ((b2)), ((b)));
					return;
				case 34:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 37:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_087f;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 30;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 29;
					break;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_017d;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_017d;
				case 16:
					num = ((value == null) ? 44 : 52);
					break;
				case 7:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 5;
							break;
						}
						goto IL_017d;
					}
					IL_017d:
					num = 2;
					break;
					IL_021a:
					num = 10;
					break;
					IL_0340:
					num = 19;
					break;
					IL_0195:
					num = 49;
					break;
					IL_07b4:
					num = 9;
					break;
					IL_0856:
					num = 46;
					break;
					IL_04df:
					num = 37;
					break;
					IL_036d:
					num = 34;
					break;
					IL_0226:
					num = 28;
					break;
					IL_024a:
					num = 11;
					break;
					IL_04a4:
					num = 12;
					break;
					IL_087f:
					num = 17;
					break;
					IL_039f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 0);
						break;
					}
					goto IL_017d;
					IL_0407:
					num = 47;
					break;
					IL_0413:
					num = 22;
					break;
					IL_02c4:
					num = 54;
					break;
				}
			}
		}
	}
}
