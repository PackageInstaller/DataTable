namespace VGame.UniScript.Impl
{
	[Name("Switch Unit Style", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("根据施术者当前风格ID(StyleID)分支", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchUnitStyle : FlowControlNode, IMemoryPackable<SwitchUnitStyle>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchUnitStyleFormatter : MemoryPackFormatter<SwitchUnitStyle>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchUnitStyle value)
			{
				SwitchUnitStyle.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchUnitStyle value)
			{
				SwitchUnitStyle.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("comparisonOutputs")]
		[MemoryPackOrder(0)]
		[Name("Cases", 0)]
		public List<int> comparisonOutputs = new List<int>();

		static SwitchUnitStyle()
		{
			SwitchUnitStyle.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2209_default;
			__obf_state_2209_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2209_3;
				}
				return;
			__obf_state_2209_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0064;
			__obf_state_2209_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchUnitStyle>)(new SwitchUnitStyleFormatter()));
				goto IL_008b;
			__obf_state_2209_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchUnitStyle[]>)(new ArrayFormatter<SwitchUnitStyle>()));
				goto IL_00ba;
			__obf_state_2209_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2209_1;
				}
				goto IL_0064;
			__obf_state_2209_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchUnitStyle>())
				{
					goto __obf_state_2209_0;
				}
				goto IL_008b;
			__obf_state_2209_7:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchUnitStyle[]>())
				{
					goto __obf_state_2209_6;
				}
				goto IL_00ba;
			__obf_state_2209_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
					return;
				}
			IL_0064:
				goto __obf_state_2209_5;
			IL_00ba:
				goto __obf_state_2209_4;
			IL_008b:
				goto __obf_state_2209_7;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchUnitStyle? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchUnitStyle? value)
		{
			int num = 44;
			byte b = default;
			List<int> list = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 60:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0a41;
				case 49:
					value.comparisonOutputs = list;
					goto IL_02b5;
				case 0:
					value._tag = text2;
					goto IL_0a41;
				case 21:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_02b5;
				case 31:
					value._ID = iD;
					goto IL_0275;
				case 34:
					if (3 <= b)
					{
						num = 58;
						break;
					}
					goto IL_087f;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_0a35;
				case 28:
					value.nodeIndex = num3;
					return;
				case 33:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_09ca;
				case 51:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a4;
				case 35:
					if (value != null)
					{
						goto IL_039a;
					}
					goto IL_097f;
				case 46:
					if (8 <= b)
					{
						num = 56;
						break;
					}
					return;
				case 53:
					value = null;
					return;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0a35;
				case 32:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0505;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 26;
						break;
					}
					goto IL_0a35;
				case 38:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_02c1;
				case 3:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0749;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_0a35;
				case 42:
					num = ((b > b2) ? 47 : 6);
					break;
				case 54:
					if (8 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 13:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0161;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_0a35;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_0a35;
				case 16:
					value._UID = uID;
					goto IL_04be;
				case 7:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0a35;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_0a35;
				case 11:
					value.comparisonOutputs = list;
					goto IL_0505;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_0401;
				case 40:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_039a;
				case 50:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_04be;
				case 45:
					value = new SwitchUnitStyle();
					num = (MemoryPackSerializer.release ? 36 : 50);
					break;
				case 52:
					value._tag = text2;
					goto IL_08fe;
				case 55:
					value._name = text;
					goto IL_0749;
				case 39:
					value._grouptag = grouptag;
					goto IL_02c1;
				case 2:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_01fe;
				case 41:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_08fe;
				case 12:
					value._name = text;
					goto IL_0161;
				case 61:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0a35;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_0a35;
				case 36:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_03cd;
				case 56:
					value.nodeIndex = num3;
					return;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_01fe;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_0a35;
				case 22:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0401;
				case 15:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.comparisonOutputs = list;
					value.nodeIndex = num3;
					return;
				case 4:
					num = ((value != null) ? 40 : 30);
					break;
				case 24:
					value._UID = uID;
					goto IL_03cd;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 57;
						break;
					}
					goto IL_0a35;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_097f;
				case 10:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num3 = value.nodeIndex;
					goto IL_01a4;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 18;
						break;
					}
					goto IL_0a35;
				case 58:
					value._grouptag = grouptag;
					goto IL_087f;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_0a35;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchUnitStyle)), ((b2)), ((b)));
					return;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0a35;
				case 27:
					b2 = (byte)num2;
					num = ((b != b2) ? 42 : 4);
					break;
				case 8:
					value._ID = iD;
					goto IL_09ca;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_0a35;
				case 59:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0275;
				case 6:
					num = ((value == null) ? 51 : 10);
					break;
				default:
					{
						if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
						{
							num = 53;
							break;
						}
						num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 27;
						break;
					}
					IL_02b5:
					num = 54;
					break;
					IL_0a35:
					num = 35;
					break;
					IL_0749:
					num = 34;
					break;
					IL_02c1:
					num = 60;
					break;
					IL_087f:
					num = 41;
					break;
					IL_0505:
					num = 46;
					break;
					IL_03cd:
					num = 3;
					break;
					IL_0275:
					num = 22;
					break;
					IL_039a:
					num = 15;
					break;
					IL_01fe:
					num = 21;
					break;
					IL_08fe:
					num = 33;
					break;
					IL_097f:
					num = 45;
					break;
					IL_01a4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 48 : 5);
						break;
					}
					goto IL_0a35;
					IL_0401:
					num = 32;
					break;
					IL_0a41:
					num = 59;
					break;
					IL_04be:
					num = 13;
					break;
					IL_0161:
					num = 38;
					break;
					IL_09ca:
					num = 2;
					break;
				}
			}
		}
	}
}
