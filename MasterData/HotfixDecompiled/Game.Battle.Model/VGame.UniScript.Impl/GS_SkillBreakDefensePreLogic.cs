namespace VGame.UniScript.Impl
{
	[Name("破防起手前置逻辑", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("注意：\"被切人防御\"出口已被屏蔽（策划需求），无论敌方队伍是否有多个成员、随机结果如何，均只会走\"开始连招\"出口。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillBreakDefensePreLogic : AGlobalScriptBase, IMemoryPackable<GS_SkillBreakDefensePreLogic>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillBreakDefensePreLogicFormatter : MemoryPackFormatter<GS_SkillBreakDefensePreLogic>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillBreakDefensePreLogic value)
			{
				GS_SkillBreakDefensePreLogic.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillBreakDefensePreLogic value)
			{
				GS_SkillBreakDefensePreLogic.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput outStartCombo;

		[NonSerialized]
		public FlowOutput outCutDefense;

		static GS_SkillBreakDefensePreLogic()
		{
			GS_SkillBreakDefensePreLogic.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2159_default;
			__obf_state_2159_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2159_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillBreakDefensePreLogic[]>())
				{
					goto __obf_state_2159_1;
				}
				goto IL_0096;
			__obf_state_2159_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2159_4;
				}
				return;
			__obf_state_2159_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillBreakDefensePreLogic>())
				{
					goto __obf_state_2159_3;
				}
				goto IL_005e;
			__obf_state_2159_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillBreakDefensePreLogic[]>)(new ArrayFormatter<GS_SkillBreakDefensePreLogic>()));
				goto IL_0096;
			__obf_state_2159_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillBreakDefensePreLogic>)(new GS_SkillBreakDefensePreLogicFormatter()));
					goto IL_005e;
				}
			IL_005e:
				goto __obf_state_2159_0;
			IL_0096:
				goto __obf_state_2159_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillBreakDefensePreLogic? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillBreakDefensePreLogic? value)
		{
			int num = 18;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					value._name = text;
					goto IL_0277;
				case 47:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_07f8;
				case 16:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					value._tag = text2;
					goto IL_02f2;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_01b8;
				case 1:
					value.nodeIndex = num2;
					return;
				case 6:
					value._ID = iD;
					goto IL_043f;
				case 31:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_07f8;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 46;
					}
					else
					{
						num = 48;
					}
					break;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 35;
						break;
					}
					goto IL_01b8;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 44;
						break;
					}
					goto IL_01b8;
				case 28:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_04da;
				case 10:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_08aa;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_01b8;
				case 25:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_06e5;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_01b8;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_01b8;
				case 14:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0487;
				case 37:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 49:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_07c8;
				case 36:
					value._grouptag = grouptag;
					goto IL_08aa;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_01b8;
				case 20:
					if (value == null)
					{
						goto IL_016b;
					}
					goto IL_0316;
				case 38:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0803;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_01b8;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillBreakDefensePreLogic)), ((b2)), ((b)));
					return;
				case 54:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_03c6;
				case 24:
					value._grouptag = grouptag;
					goto IL_07c8;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_01b8;
				case 8:
					value._tag = text2;
					goto IL_0740;
				case 15:
					num = ((value == null) ? 33 : 19);
					break;
				case 19:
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
					goto IL_0316;
				case 5:
					value._UID = uID;
					goto IL_03c6;
				case 2:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0277;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_0487;
				case 13:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0228;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_06e5;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_01b8;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_01b8;
				case 48:
					value = null;
					return;
				case 11:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_02f2;
				case 22:
					value.nodeIndex = num2;
					return;
				case 46:
					b2 = (byte)num3;
					num = ((b != b2) ? 45 : 15);
					break;
				case 45:
					num = ((b <= b2) ? 12 : 0);
					break;
				case 26:
					value._UID = uID;
					goto IL_0228;
				case 27:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_043f;
				case 29:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0740;
				case 12:
					num = ((value == null) ? 31 : 47);
					break;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_01b8;
				case 41:
					value._name = text;
					goto IL_0803;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_016b;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_01b8;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_01b8;
				case 55:
					value = new GS_SkillBreakDefensePreLogic();
					num = (MemoryPackSerializer.release ? 13 : 54);
					break;
				case 23:
					value._ID = iD;
					goto IL_04da;
				case 42:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value._inputPortValues = inputPortValues;
						value.nodeIndex = num2;
						return;
					}
					IL_0487:
					num = 16;
					break;
					IL_043f:
					num = 25;
					break;
					IL_06e5:
					num = 37;
					break;
					IL_08aa:
					num = 11;
					break;
					IL_04da:
					num = 14;
					break;
					IL_0228:
					num = 2;
					break;
					IL_02f2:
					num = 28;
					break;
					IL_0740:
					num = 27;
					break;
					IL_03c6:
					num = 38;
					break;
					IL_0277:
					num = 10;
					break;
					IL_07f8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 51 : 9);
						break;
					}
					goto IL_01b8;
					IL_0803:
					num = 49;
					break;
					IL_0316:
					num = 42;
					break;
					IL_016b:
					num = 55;
					break;
					IL_01b8:
					num = 20;
					break;
					IL_07c8:
					num = 29;
					break;
				}
			}
		}
	}
}
