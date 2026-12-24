namespace VGame.UniScript.Impl
{
	[Name("Switch State Tag", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch State Tag", "")]
	[HasRefreshButton]
	[Color("bf7fff", "eed9a7")]
	[ContextDefinedInputs(new System.Type[] { typeof(Flow) })]
	[ContextDefinedOutputs(new System.Type[] { typeof(Flow) })]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchStateTag : ATargetScriptBase, IMemoryPackable<SwitchStateTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchStateTagFormatter : MemoryPackFormatter<SwitchStateTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchStateTag value)
			{
				SwitchStateTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchStateTag value)
			{
				SwitchStateTag.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("comparisonOutputs")]
		[MemoryPackOrder(0)]
		[Name("Cases", 0)]
		public List<cfg.battle_point_event.EStateTag> comparisonOutputs = new List<cfg.battle_point_event.EStateTag>();

		static SwitchStateTag()
		{
			SwitchStateTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2205_default;
			__obf_state_2205_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchStateTag>)(new SwitchStateTagFormatter()));
				goto IL_0086;
			__obf_state_2205_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchStateTag>())
				{
					goto __obf_state_2205_3;
				}
				goto IL_0086;
			__obf_state_2205_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchStateTag[]>())
				{
					goto __obf_state_2205_8;
				}
				goto IL_00d4;
			__obf_state_2205_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0047;
			__obf_state_2205_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.battle_point_event.EStateTag>>())
				{
					goto __obf_state_2205_6;
				}
				goto IL_00f0;
			__obf_state_2205_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2205_5;
				}
				goto IL_0047;
			__obf_state_2205_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.battle_point_event.EStateTag>)(new UnmanagedFormatter<cfg.battle_point_event.EStateTag>()));
				return;
			__obf_state_2205_9:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.battle_point_event.EStateTag>())
				{
					goto __obf_state_2205_0;
				}
				return;
			__obf_state_2205_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.battle_point_event.EStateTag>>)(new ListFormatter<cfg.battle_point_event.EStateTag>()));
				goto IL_00f0;
			__obf_state_2205_8:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchStateTag[]>)(new ArrayFormatter<SwitchStateTag>()));
					goto IL_00d4;
				}
			IL_00d4:
				goto __obf_state_2205_4;
			IL_0086:
				goto __obf_state_2205_2;
			IL_00f0:
				goto __obf_state_2205_9;
			IL_0047:
				goto __obf_state_2205_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchStateTag? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchStateTag? value)
		{
			int num = 3;
			int iD = default;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			List<cfg.battle_point_event.EStateTag> list = default;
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
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_04e5;
				case 2:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0a20;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_04e5;
				case 14:
					num = ((value == null) ? 60 : 9);
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_04e5;
				case 52:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_02d1;
				case 27:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0680;
				case 43:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_01de;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_04e5;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_04e5;
				case 47:
					value._ID = iD;
					goto IL_0382;
				case 30:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.comparisonOutputs = list;
					value.nodeIndex = num2;
					return;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_04e5;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_02d1;
				case 45:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0128;
				case 61:
					value = new SwitchStateTag();
					num = (MemoryPackSerializer.release ? 27 : 43);
					break;
				case 28:
					num = ((value != null) ? 46 : 11);
					break;
				case 20:
					value.comparisonOutputs = list;
					goto IL_03be;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_0128;
				case 11:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					list = null;
					num2 = 0;
					goto IL_0907;
				case 46:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					goto IL_0907;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_04e5;
				case 15:
					if (5 <= b)
					{
						num = 56;
						break;
					}
					goto IL_03b2;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_04e5;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_04e5;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_04e5;
				case 50:
					value = null;
					return;
				case 8:
					value._grouptag = grouptag;
					goto IL_06fe;
				case 59:
					num = ((b > b2) ? 53 : 28);
					break;
				case 25:
					if (value != null)
					{
						goto IL_047d;
					}
					goto IL_0862;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 37;
						break;
					}
					goto IL_04e5;
				case 1:
					value.comparisonOutputs = list;
					goto IL_04f1;
				case 19:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0382;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 50;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 18;
					break;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_04e5;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_04e5;
				case 44:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_04fd;
				case 33:
					value._name = text;
					goto IL_0a20;
				case 38:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 57;
						break;
					}
					goto IL_03ca;
				case 41:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0326;
				case 49:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 32:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0590;
				case 42:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_04f1;
				case 5:
					value._UID = uID;
					goto IL_01de;
				case 9:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_047d;
				case 0:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					goto IL_03be;
				case 54:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_06fe;
				case 16:
					value.nodeIndex = num2;
					return;
				case 58:
					if (8 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 10:
					value.nodeIndex = num2;
					return;
				case 18:
					b2 = (byte)num3;
					num = ((b != b2) ? 59 : 14);
					break;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_04e5;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchStateTag)), ((b2)), ((b)));
					return;
				case 57:
					value._tag = text2;
					goto IL_03ca;
				case 56:
					value._ID = iD;
					goto IL_03b2;
				case 7:
					value._UID = uID;
					goto IL_0680;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_04e5;
				case 35:
					value._tag = text2;
					goto IL_0590;
				case 21:
					value._grouptag = grouptag;
					goto IL_0326;
				case 48:
					value._name = text;
					goto IL_04fd;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 23;
						break;
					}
					goto IL_04e5;
				case 60:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
						list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.battle_point_event.EStateTag>>();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						goto IL_0862;
					}
					IL_0907:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 39 : 31);
						break;
					}
					goto IL_04e5;
					IL_0680:
					num = 2;
					break;
					IL_03be:
					num = 58;
					break;
					IL_0590:
					num = 15;
					break;
					IL_0326:
					num = 32;
					break;
					IL_03ca:
					num = 19;
					break;
					IL_02d1:
					num = 0;
					break;
					IL_04fd:
					num = 54;
					break;
					IL_0128:
					num = 42;
					break;
					IL_04e5:
					num = 25;
					break;
					IL_04f1:
					num = 49;
					break;
					IL_047d:
					num = 30;
					break;
					IL_0862:
					num = 61;
					break;
					IL_0382:
					num = 52;
					break;
					IL_06fe:
					num = 38;
					break;
					IL_0a20:
					num = 41;
					break;
					IL_03b2:
					num = 45;
					break;
					IL_01de:
					num = 44;
					break;
				}
			}
		}
	}
}
