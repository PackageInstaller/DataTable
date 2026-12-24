namespace VGame.UniScript.Impl
{
	[Name("Switch Change Skill ID", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Change Skill ID", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchChangeSkillID : FlowControlNode, IMemoryPackable<SwitchChangeSkillID>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchChangeSkillIDFormatter : MemoryPackFormatter<SwitchChangeSkillID>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchChangeSkillID value)
			{
				SwitchChangeSkillID.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchChangeSkillID value)
			{
				SwitchChangeSkillID.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("comparisonOutputs")]
		[MemoryPackOrder(0)]
		[Name("Cases", 0)]
		public List<int> comparisonOutputs = new List<int>();

		static SwitchChangeSkillID()
		{
			SwitchChangeSkillID.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2194_default;
			__obf_state_2194_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00a3;
			__obf_state_2194_6:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchChangeSkillID[]>())
				{
					goto __obf_state_2194_2;
				}
				goto IL_0071;
			__obf_state_2194_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2194_0;
				}
				goto IL_00a3;
			__obf_state_2194_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchChangeSkillID>)(new SwitchChangeSkillIDFormatter()));
				goto IL_00e9;
			__obf_state_2194_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2194_3;
				}
				return;
			__obf_state_2194_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2194_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchChangeSkillID[]>)(new ArrayFormatter<SwitchChangeSkillID>()));
				goto IL_0071;
			__obf_state_2194_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchChangeSkillID>())
					{
						goto __obf_state_2194_7;
					}
					goto IL_00e9;
				}
			IL_00a3:
				goto __obf_state_2194_1;
			IL_0071:
				goto __obf_state_2194_4;
			IL_00e9:
				goto __obf_state_2194_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchChangeSkillID? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.comparisonOutputs);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchChangeSkillID? value)
		{
			int num = 56;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			List<int> list = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_051e;
				case 3:
					b2 = (byte)num3;
					num = ((b == b2) ? 19 : 28);
					break;
				case 59:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_051e;
				case 27:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0592;
				case 6:
					value.comparisonOutputs = list;
					goto IL_05e6;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_051e;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_051e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 3;
					}
					else
					{
						num = 9;
					}
					break;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_039c;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_051e;
				case 14:
					value._ID = iD;
					goto IL_05f2;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_099b;
				case 45:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					return;
				case 7:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_099b;
				case 61:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 59;
						break;
					}
					goto IL_051e;
				case 58:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0a3a;
				case 19:
					num = ((value != null) ? 50 : 42);
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_051e;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_051e;
				case 55:
					value._UID = uID;
					goto IL_08ad;
				case 32:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0542;
				case 50:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0915;
				case 26:
					value._name = text2;
					goto IL_0180;
				case 23:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					num2 = 0;
					goto IL_014b;
				case 41:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 49;
						break;
					}
					goto IL_051e;
				case 54:
					value.nodeIndex = num2;
					return;
				case 38:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchChangeSkillID)), ((b2)), ((b)));
					return;
				case 21:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_05f2;
				case 18:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					goto IL_05e6;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_051e;
				case 60:
					value._UID = uID;
					goto IL_02e8;
				case 37:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					goto IL_014b;
				case 25:
					num = ((value != null) ? 37 : 23);
					break;
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0227;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_051e;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 33;
						break;
					}
					goto IL_051e;
				case 30:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 53;
						break;
					}
					goto IL_051e;
				case 17:
					value.comparisonOutputs = list;
					goto IL_0617;
				case 47:
					value._name = text2;
					goto IL_0542;
				case 4:
					value._grouptag = grouptag;
					goto IL_0623;
				case 57:
					value = new SwitchChangeSkillID();
					num = (MemoryPackSerializer.release ? 40 : 5);
					break;
				case 40:
					if ((1) <= b)
					{
						num = 55;
						break;
					}
					goto IL_08ad;
				case 28:
					num = ((b > b2) ? 38 : 25);
					break;
				case 48:
					value.nodeIndex = num2;
					return;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_051e;
				case 0:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0623;
				case 39:
					value._tag = text;
					goto IL_039c;
				case 22:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0180;
				case 5:
					if ((1) <= b)
					{
						num = 60;
						break;
					}
					goto IL_02e8;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_0592;
				case 20:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_03b4;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_051e;
				case 12:
					value._grouptag = grouptag;
					goto IL_03b4;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_051e;
				case 10:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0617;
				case 29:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.comparisonOutputs = list;
					value.nodeIndex = num2;
					return;
				case 51:
					value._tag = text;
					goto IL_0a3a;
				case 24:
					value._ID = iD;
					goto IL_08c9;
				case 16:
					if (value == null)
					{
						goto IL_0227;
					}
					goto IL_0915;
				case 9:
					value = null;
					return;
				case 11:
					{
						if (5 <= b)
						{
							num = 24;
							break;
						}
						goto IL_08c9;
					}
					IL_08c9:
					num = 7;
					break;
					IL_05e6:
					num = 45;
					break;
					IL_03b4:
					num = 58;
					break;
					IL_0592:
					num = 18;
					break;
					IL_0a3a:
					num = 21;
					break;
					IL_0623:
					num = 1;
					break;
					IL_0617:
					num = 41;
					break;
					IL_051e:
					num = 16;
					break;
					IL_0227:
					num = 57;
					break;
					IL_02e8:
					num = 32;
					break;
					IL_099b:
					num = 10;
					break;
					IL_05f2:
					num = 27;
					break;
					IL_014b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 61 : 15);
						break;
					}
					goto IL_051e;
					IL_039c:
					num = 11;
					break;
					IL_0180:
					num = 20;
					break;
					IL_0915:
					num = 29;
					break;
					IL_0542:
					num = 0;
					break;
					IL_08ad:
					num = 22;
					break;
				}
			}
		}
	}
}
