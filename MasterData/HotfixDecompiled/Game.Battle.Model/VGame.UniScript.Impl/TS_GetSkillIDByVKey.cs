namespace VGame.UniScript.Impl
{
	[Name("从VKey取技能ID", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("根据指定的VKey，从Owner配置的VKeySkill表中查出对应的技能ID。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetSkillIDByVKey : ATargetScriptBase, IMemoryPackable<TS_GetSkillIDByVKey>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetSkillIDByVKeyFormatter : MemoryPackFormatter<TS_GetSkillIDByVKey>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetSkillIDByVKey value)
			{
				TS_GetSkillIDByVKey.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetSkillIDByVKey value)
			{
				TS_GetSkillIDByVKey.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ik")]
		[MemoryPackOrder(0)]
		public EInputKey inputKey;

		static TS_GetSkillIDByVKey()
		{
			TS_GetSkillIDByVKey.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2238_default;
			__obf_state_2238_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetSkillIDByVKey>())
				{
					goto __obf_state_2238_1;
				}
				goto IL_0076;
			__obf_state_2238_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetSkillIDByVKey[]>)(new ArrayFormatter<TS_GetSkillIDByVKey>()));
				goto IL_0086;
			__obf_state_2238_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2238_2;
				}
				goto IL_0047;
			__obf_state_2238_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0047;
			__obf_state_2238_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetSkillIDByVKey>)(new TS_GetSkillIDByVKeyFormatter()));
				goto IL_0076;
			__obf_state_2238_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetSkillIDByVKey[]>())
				{
					goto __obf_state_2238_7;
				}
				goto IL_0086;
			__obf_state_2238_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
				return;
			__obf_state_2238_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
					{
						goto __obf_state_2238_3;
					}
					return;
				}
			IL_0086:
				goto __obf_state_2238_0;
			IL_0076:
				goto __obf_state_2238_5;
			IL_0047:
				goto __obf_state_2238_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetSkillIDByVKey? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.inputKey, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetSkillIDByVKey? value)
		{
			int num = 38;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			EInputKey eInputKey = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_03a7;
				case 52:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.inputKey = eInputKey;
					value.nodeIndex = num2;
					return;
				case 59:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetSkillIDByVKey)), ((b2)), ((b)));
					return;
				case 2:
					value._ID = iD;
					goto IL_0369;
				case 14:
					value._UID = uID;
					goto IL_0910;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_03a7;
				case 35:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_02c1;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_03a7;
				case 29:
					value._name = text;
					goto IL_0375;
				case 30:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0940;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_03a7;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_03a7;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_03a7;
				case 50:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 34:
					value._ID = iD;
					goto IL_0134;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_03a7;
				case 47:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eInputKey = value.inputKey;
					num2 = value.nodeIndex;
					goto IL_05af;
				case 6:
					value._grouptag = grouptag;
					goto IL_076a;
				case 55:
					if (8 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_03a7;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_03a7;
				case 32:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0256;
				case 58:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_094c;
				case 45:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_05f0;
				case 53:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					goto IL_089f;
				case 7:
					value = new TS_GetSkillIDByVKey();
					num = (MemoryPackSerializer.release ? 39 : 35);
					break;
				case 15:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_076a;
				case 10:
					value.nodeIndex = num2;
					return;
				case 26:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					eInputKey = (EInputKey)(0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05af;
				case 28:
					if (value == null)
					{
						goto IL_0140;
					}
					goto IL_0422;
				case 43:
					value._UID = uID;
					goto IL_02c1;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_05f0;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_03a7;
				case 61:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0375;
				case 57:
					value.nodeIndex = num2;
					return;
				case 16:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_05c6;
				case 31:
					num = ((b <= b2) ? 11 : 59);
					break;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_03a7;
				case 46:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0369;
				case 4:
					value._grouptag = grouptag;
					goto IL_05c6;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey, int>(out eInputKey, out num2);
					goto IL_0140;
				case 21:
					value.inputKey = eInputKey;
					goto IL_089f;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_03a7;
				case 41:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_026e;
				case 37:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_03b3;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_03a7;
				case 54:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0134;
				case 12:
					value._tag = text2;
					goto IL_0940;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					if (b != 7)
					{
						num = 23;
						break;
					}
					goto IL_03a7;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_03a7;
				case 3:
					value._name = text;
					goto IL_026e;
				case 20:
					value = null;
					return;
				case 42:
					value.inputKey = eInputKey;
					goto IL_0256;
				case 11:
					num = ((value != null) ? 47 : 26);
					break;
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0910;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_03a7;
				case 22:
					num = ((value != null) ? 56 : 19);
					break;
				case 5:
					b2 = (byte)num3;
					num = ((b != b2) ? 31 : 22);
					break;
				case 13:
					value._tag = text2;
					goto IL_094c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 5;
					}
					else
					{
						num = 20;
					}
					break;
				case 56:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eInputKey = value.inputKey;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0422;
				case 51:
					{
						value._inputPortValues = inputPortValues;
						goto IL_03b3;
					}
					IL_0256:
					num = 50;
					break;
					IL_076a:
					num = 30;
					break;
					IL_05af:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 49 : 27);
						break;
					}
					goto IL_03a7;
					IL_02c1:
					num = 41;
					break;
					IL_03a7:
					num = 28;
					break;
					IL_03b3:
					num = 32;
					break;
					IL_026e:
					num = 15;
					break;
					IL_0134:
					num = 45;
					break;
					IL_0910:
					num = 61;
					break;
					IL_05c6:
					num = 58;
					break;
					IL_0422:
					num = 52;
					break;
					IL_0140:
					num = 7;
					break;
					IL_0369:
					num = 37;
					break;
					IL_0940:
					num = 54;
					break;
					IL_089f:
					num = 55;
					break;
					IL_05f0:
					num = 53;
					break;
					IL_0375:
					num = 16;
					break;
					IL_094c:
					num = 46;
					break;
				}
			}
		}
	}
}
