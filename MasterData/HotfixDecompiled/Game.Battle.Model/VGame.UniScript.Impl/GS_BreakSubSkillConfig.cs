namespace VGame.UniScript.Impl
{
	[Name("Break子技能配置", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("把子技能配置(subskillConfig)拆开，输出换人防御列表、闪避列表以及三段参数(Param0/1/2)里的攻击类型、方向、打击速度、冻结帧、摩擦力等各字段。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_BreakSubSkillConfig : AGlobalScriptBase, IMemoryPackable<GS_BreakSubSkillConfig>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_BreakSubSkillConfigFormatter : MemoryPackFormatter<GS_BreakSubSkillConfig>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BreakSubSkillConfig value)
			{
				GS_BreakSubSkillConfig.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_BreakSubSkillConfig value)
			{
				GS_BreakSubSkillConfig.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<CSubSkill> subskillConfig;

		static GS_BreakSubSkillConfig()
		{
			GS_BreakSubSkillConfig.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2075_default;
			__obf_state_2075_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2075_0;
				}
				return;
			__obf_state_2075_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_BreakSubSkillConfig[]>())
				{
					goto __obf_state_2075_2;
				}
				goto IL_0047;
			__obf_state_2075_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BreakSubSkillConfig[]>)(new ArrayFormatter<GS_BreakSubSkillConfig>()));
				goto IL_0047;
			__obf_state_2075_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_BreakSubSkillConfig>())
				{
					goto __obf_state_2075_5;
				}
				goto IL_0037;
			__obf_state_2075_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BreakSubSkillConfig>)(new GS_BreakSubSkillConfigFormatter()));
				goto IL_0037;
			__obf_state_2075_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0047:
				goto __obf_state_2075_1;
			IL_0037:
				goto __obf_state_2075_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BreakSubSkillConfig? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_BreakSubSkillConfig? value)
		{
			int num = 0;
			byte b = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0678;
				case 43:
					num = ((value == null) ? 9 : 49);
					break;
				case 17:
					value.nodeIndex = num2;
					return;
				case 55:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0884;
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_0175;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_0175;
				case 27:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_016d;
				case 48:
					value = null;
					return;
				case 46:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0615;
				case 49:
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
					goto IL_02e4;
				case 13:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0822;
				case 23:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_06ea;
				case 32:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_08c5;
				case 29:
					value = new GS_BreakSubSkillConfig();
					num = (MemoryPackSerializer.release ? 13 : 20);
					break;
				case 39:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 38:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_03b1;
				case 22:
					value._ID = iD;
					goto IL_03b1;
				case 20:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_053e;
				case 2:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_022c;
				case 31:
					b2 = (byte)num3;
					num = ((b != b2) ? 25 : 43);
					break;
				case 25:
					num = ((b <= b2) ? 15 : 24);
					break;
				case 7:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0516;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0175;
				case 3:
					value.nodeIndex = num2;
					return;
				case 45:
					value._grouptag = grouptag;
					goto IL_0678;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0175;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_BreakSubSkillConfig)), ((b2)), ((b)));
					return;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0175;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_0175;
				case 26:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0452;
				case 16:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0684;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 31;
					}
					else
					{
						num = 48;
					}
					break;
				case 47:
					value._grouptag = grouptag;
					goto IL_0884;
				case 21:
					value._ID = iD;
					goto IL_0516;
				case 5:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0175;
				case 37:
					value._UID = uID;
					goto IL_0822;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0684;
				case 18:
					value._tag = text2;
					goto IL_0452;
				case 6:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_07cb;
				case 34:
					if (value != null)
					{
						goto IL_02e4;
					}
					goto IL_06ea;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0175;
				case 35:
					value._name = text;
					goto IL_022c;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0175;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0175;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_08c5;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_0175;
				case 40:
					value._name = text;
					goto IL_07cb;
				case 54:
					value._UID = uID;
					goto IL_053e;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0175;
				case 30:
					value._tag = text2;
					goto IL_0615;
				case 15:
					num = ((value != null) ? 4 : 27);
					break;
				case 33:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_0175;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_0175;
				case 4:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						num2 = value.nodeIndex;
						goto IL_016d;
					}
					IL_0884:
					num = 46;
					break;
					IL_03b1:
					num = 16;
					break;
					IL_07cb:
					num = 55;
					break;
					IL_08c5:
					num = 39;
					break;
					IL_06ea:
					num = 29;
					break;
					IL_0684:
					num = 23;
					break;
					IL_0175:
					num = 34;
					break;
					IL_0452:
					num = 38;
					break;
					IL_0822:
					num = 2;
					break;
					IL_02e4:
					num = 5;
					break;
					IL_0516:
					num = 32;
					break;
					IL_0615:
					num = 7;
					break;
					IL_016d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 42 : 36);
						break;
					}
					goto IL_0175;
					IL_022c:
					num = 12;
					break;
					IL_0678:
					num = 26;
					break;
					IL_053e:
					num = 6;
					break;
				}
			}
		}
	}
}
