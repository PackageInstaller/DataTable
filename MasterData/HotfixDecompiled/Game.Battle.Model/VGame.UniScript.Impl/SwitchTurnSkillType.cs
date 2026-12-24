namespace VGame.UniScript.Impl
{
	[Name("Switch Turn Skill Type", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Turn Skill Type", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchTurnSkillType : FlowControlNode, IMemoryPackable<SwitchTurnSkillType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchTurnSkillTypeFormatter : MemoryPackFormatter<SwitchTurnSkillType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchTurnSkillType value)
			{
				SwitchTurnSkillType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchTurnSkillType value)
			{
				SwitchTurnSkillType.Deserialize(ref reader, ref value);
			}
		}

		static SwitchTurnSkillType()
		{
			SwitchTurnSkillType.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2208_default;
			__obf_state_2208_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchTurnSkillType[]>)(new ArrayFormatter<SwitchTurnSkillType>()));
				goto IL_00a6;
			__obf_state_2208_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2208_5:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchTurnSkillType[]>())
				{
					goto __obf_state_2208_4;
				}
				goto IL_00a6;
			__obf_state_2208_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchTurnSkillType>())
				{
					goto __obf_state_2208_3;
				}
				goto IL_0037;
			__obf_state_2208_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchTurnSkillType>)(new SwitchTurnSkillTypeFormatter()));
				goto IL_0037;
			__obf_state_2208_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2208_1;
					}
					return;
				}
			IL_0037:
				goto __obf_state_2208_5;
			IL_00a6:
				goto __obf_state_2208_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchTurnSkillType? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchTurnSkillType? value)
		{
			int num = 27;
			byte b = default;
			string uID = default;
			string grouptag = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string text2 = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_08ac;
				case 30:
					value._UID = uID;
					goto IL_0686;
				case 36:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_04e0;
				case 41:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0809;
				case 45:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_0686;
				case 24:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_08ac;
				case 9:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_019f;
				case 53:
					value.nodeIndex = num2;
					return;
				case 46:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_064f;
				case 15:
					value.nodeIndex = num2;
					return;
				case 33:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_08ac;
				case 42:
					num = ((value != null) ? 3 : 46);
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_08ac;
				case 50:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_04d4;
				case 52:
					value._grouptag = grouptag;
					goto IL_0809;
				case 3:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_064f;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_08ac;
				case 39:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_08ac;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03ee;
				case 26:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0862;
				case 6:
					value = null;
					return;
				case 10:
					value._inputPortValues = inputPortValues;
					goto IL_0384;
				case 29:
					b2 = (byte)num3;
					num = ((b == b2) ? 25 : 2);
					break;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_0856;
				case 34:
					value._ID = iD;
					goto IL_04e0;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 40;
						break;
					}
					goto IL_08ac;
				case 25:
					num = ((value == null) ? 35 : 9);
					break;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_08ac;
				case 37:
					if (6 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0384;
				case 43:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0771;
				case 14:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0815;
				case 21:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0360;
				case 0:
					if (value != null)
					{
						goto IL_019f;
					}
					goto IL_03ee;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 18;
						break;
					}
					goto IL_08ac;
				case 1:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0596;
				case 19:
					value._name = text2;
					goto IL_0771;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_08ac;
				case 12:
					value._name = text2;
					goto IL_0360;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_08ac;
				case 20:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_05ba;
				case 8:
					value = new SwitchTurnSkillType();
					num = ((!MemoryPackSerializer.release) ? 26 : 45);
					break;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_08ac;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 6;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 29;
					break;
				case 2:
					num = ((b > b2) ? 31 : 42);
					break;
				case 17:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0856;
				case 55:
					value._ID = iD;
					goto IL_05ba;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchTurnSkillType)), ((b2)), ((b)));
					return;
				case 44:
					value._UID = uID;
					goto IL_0862;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_08ac;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 51;
						break;
					}
					goto IL_08ac;
				case 4:
					value._grouptag = grouptag;
					goto IL_0815;
				case 23:
					value._tag = text;
					goto IL_0596;
				case 5:
					{
						value._tag = text;
						goto IL_04d4;
					}
					IL_04e0:
					num = 37;
					break;
					IL_04d4:
					num = 36;
					break;
					IL_05ba:
					num = 17;
					break;
					IL_0686:
					num = 21;
					break;
					IL_0596:
					num = 20;
					break;
					IL_0360:
					num = 41;
					break;
					IL_0815:
					num = 1;
					break;
					IL_0771:
					num = 14;
					break;
					IL_064f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 32);
						break;
					}
					goto IL_08ac;
					IL_0809:
					num = 50;
					break;
					IL_08ac:
					num = 0;
					break;
					IL_0856:
					num = 24;
					break;
					IL_0384:
					num = 33;
					break;
					IL_019f:
					num = 39;
					break;
					IL_0862:
					num = 43;
					break;
					IL_03ee:
					num = 8;
					break;
				}
			}
		}
	}
}
