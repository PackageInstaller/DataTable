namespace VGame.UniScript.Impl
{
	[Name("角色策略技能弹出", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("弹出当前buff所属技能的技能Tips，closeTime秒后收起。End在收起后触发。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ShowStrategySkillTips : AsyncNode, IMemoryPackable<GS_ShowStrategySkillTips>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ShowStrategySkillTipsFormatter : MemoryPackFormatter<GS_ShowStrategySkillTips>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ShowStrategySkillTips value)
			{
				GS_ShowStrategySkillTips.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ShowStrategySkillTips value)
			{
				GS_ShowStrategySkillTips.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<FP> closeTime;

		static GS_ShowStrategySkillTips()
		{
			GS_ShowStrategySkillTips.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2156_default;
			__obf_state_2156_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ShowStrategySkillTips[]>)(new ArrayFormatter<GS_ShowStrategySkillTips>()));
				goto IL_00ae;
			__obf_state_2156_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2156_0;
				}
				return;
			__obf_state_2156_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ShowStrategySkillTips[]>())
				{
					goto __obf_state_2156_3;
				}
				goto IL_00ae;
			__obf_state_2156_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ShowStrategySkillTips>())
				{
					goto __obf_state_2156_1;
				}
				goto IL_0026;
			__obf_state_2156_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2156_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ShowStrategySkillTips>)(new GS_ShowStrategySkillTipsFormatter()));
					goto IL_0026;
				}
			IL_00ae:
				goto __obf_state_2156_2;
			IL_0026:
				goto __obf_state_2156_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ShowStrategySkillTips? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ShowStrategySkillTips? value)
		{
			int num = 19;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_00f3;
				case 25:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_01a8;
				case 2:
					value._name = text;
					goto IL_0767;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_079a;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_079a;
				case 13:
					value._UID = uID;
					goto IL_01a8;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_0858;
				case 37:
					value = new GS_ShowStrategySkillTips();
					num = ((!MemoryPackSerializer.release) ? 15 : 25);
					break;
				case 9:
					b2 = (byte)num3;
					num = ((b == b2) ? 47 : 8);
					break;
				case 18:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0286;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 9;
					}
					else
					{
						num = 32;
					}
					break;
				case 0:
					value._name = text;
					goto IL_0225;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 21;
						break;
					}
					goto IL_079a;
				case 5:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0858;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_079a;
				case 52:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 24:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_029d;
				case 38:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0291;
				case 47:
					num = ((value != null) ? 43 : 11);
					break;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_079a;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_079a;
				case 1:
					value.nodeIndex = num2;
					return;
				case 41:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0767;
				case 44:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_074d;
				case 15:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0731;
				case 4:
					num = ((value == null) ? 18 : 30);
					break;
				case 32:
					value = null;
					return;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_079a;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_079a;
				case 34:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0372;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_042a;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_079a;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_079a;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_079a;
				case 6:
					value._grouptag = grouptag;
					goto IL_0372;
				case 10:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 22:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_03d5;
				case 30:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0286;
				case 29:
					value._ID = iD;
					goto IL_074d;
				case 54:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_06a5;
				case 28:
					value.nodeIndex = num2;
					return;
				case 12:
					value._tag = text2;
					goto IL_03d5;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_06a5;
				case 49:
					if (value == null)
					{
						goto IL_042a;
					}
					goto IL_06d6;
				case 39:
					value._UID = uID;
					goto IL_0731;
				case 17:
					value._grouptag = grouptag;
					goto IL_00f3;
				case 51:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ShowStrategySkillTips)), ((b2)), ((b)));
					return;
				case 53:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0225;
				case 48:
					value._tag = text2;
					goto IL_029d;
				case 20:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_079a;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_079a;
				case 8:
					num = ((b <= b2) ? 4 : 51);
					break;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_079a;
				case 35:
					value._ID = iD;
					goto IL_0291;
				case 43:
					{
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
						goto IL_06d6;
					}
					IL_029d:
					num = 44;
					break;
					IL_06d6:
					num = 52;
					break;
					IL_00f3:
					num = 22;
					break;
					IL_06a5:
					num = 10;
					break;
					IL_03d5:
					num = 38;
					break;
					IL_01a8:
					num = 53;
					break;
					IL_0225:
					num = 36;
					break;
					IL_042a:
					num = 37;
					break;
					IL_0372:
					num = 24;
					break;
					IL_0858:
					num = 20;
					break;
					IL_0731:
					num = 41;
					break;
					IL_074d:
					num = 5;
					break;
					IL_0286:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 55);
						break;
					}
					goto IL_079a;
					IL_079a:
					num = 49;
					break;
					IL_0767:
					num = 34;
					break;
					IL_0291:
					num = 54;
					break;
				}
			}
		}
	}
}
