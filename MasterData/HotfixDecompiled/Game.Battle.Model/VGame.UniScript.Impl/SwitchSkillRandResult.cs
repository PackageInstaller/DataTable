namespace VGame.UniScript.Impl
{
	[Name("Switch Skill Random Result", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Skill Random Result", "")]
	[HasRefreshButton]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchSkillRandResult : FlowControlNode, IMemoryPackable<SwitchSkillRandResult>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchSkillRandResultFormatter : MemoryPackFormatter<SwitchSkillRandResult>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchSkillRandResult value)
			{
				SwitchSkillRandResult.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchSkillRandResult value)
			{
				SwitchSkillRandResult.Deserialize(ref reader, ref value);
			}
		}

		public bool result;

		static SwitchSkillRandResult()
		{
			SwitchSkillRandResult.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2203_default;
			__obf_state_2203_4:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchSkillRandResult[]>())
				{
					goto __obf_state_2203_1;
				}
				goto IL_0063;
			__obf_state_2203_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchSkillRandResult>())
				{
					goto __obf_state_2203_0;
				}
				goto IL_0026;
			__obf_state_2203_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2203_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2203_5;
				}
				return;
			__obf_state_2203_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchSkillRandResult[]>)(new ArrayFormatter<SwitchSkillRandResult>()));
				goto IL_0063;
			__obf_state_2203_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchSkillRandResult>)(new SwitchSkillRandResultFormatter()));
					goto IL_0026;
				}
			IL_0063:
				goto __obf_state_2203_3;
			IL_0026:
				goto __obf_state_2203_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchSkillRandResult? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchSkillRandResult? value)
		{
			int num = 9;
			byte b = default;
			int iD = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 55:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0123;
				case 40:
					value._name = text2;
					goto IL_00f3;
				case 45:
					value._UID = uID;
					goto IL_0153;
				case 22:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_03e0;
				case 7:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_07c6;
				case 21:
					value = null;
					return;
				case 54:
					value._ID = iD;
					goto IL_078b;
				case 25:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0722;
				case 3:
					num = ((value == null) ? 27 : 10);
					break;
				case 34:
					b2 = (byte)num3;
					num = ((b == b2) ? 17 : 31);
					break;
				case 4:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 27:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0184;
				case 38:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0765;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_0765;
				case 47:
					value._ID = iD;
					goto IL_0474;
				case 10:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0184;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchSkillRandResult)), ((b2)), ((b)));
					return;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_0123;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 34;
					}
					else
					{
						num = 21;
					}
					break;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_07c6;
				case 13:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_078b;
				case 32:
					value._UID = uID;
					goto IL_03e0;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_0765;
				case 31:
					num = ((b <= b2) ? 3 : 26);
					break;
				case 0:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_00f3;
				case 30:
					value._grouptag = grouptag;
					goto IL_0348;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_0765;
				case 16:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0200;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_0765;
				case 28:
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
					goto IL_08e9;
				case 52:
					if (value == null)
					{
						goto IL_0363;
					}
					goto IL_08e9;
				case 5:
					value._name = text2;
					goto IL_0200;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_0765;
				case 19:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_090f;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0765;
				case 51:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0765;
				case 42:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0474;
				case 29:
					value._tag = text;
					goto IL_0117;
				case 46:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0117;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_0765;
				case 17:
					num = ((value == null) ? 14 : 28);
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0765;
				case 6:
					value._grouptag = grouptag;
					goto IL_090f;
				case 15:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0348;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_0765;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0765;
				case 53:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_0153;
				case 50:
					value = new SwitchSkillRandResult();
					num = ((!MemoryPackSerializer.release) ? 22 : 53);
					break;
				case 49:
					value.nodeIndex = num2;
					return;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0765;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_0765;
				case 36:
					value.nodeIndex = num2;
					return;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0363;
				case 35:
					{
						value._tag = text;
						goto IL_0722;
					}
					IL_0722:
					num = 42;
					break;
					IL_0474:
					num = 55;
					break;
					IL_0117:
					num = 13;
					break;
					IL_0184:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 39 : 8);
						break;
					}
					goto IL_0765;
					IL_07c6:
					num = 38;
					break;
					IL_090f:
					num = 25;
					break;
					IL_0123:
					num = 51;
					break;
					IL_0363:
					num = 50;
					break;
					IL_08e9:
					num = 4;
					break;
					IL_0765:
					num = 52;
					break;
					IL_0200:
					num = 19;
					break;
					IL_0348:
					num = 46;
					break;
					IL_03e0:
					num = 0;
					break;
					IL_0153:
					num = 16;
					break;
					IL_00f3:
					num = 15;
					break;
					IL_078b:
					num = 7;
					break;
				}
			}
		}
	}
}
