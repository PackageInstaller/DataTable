namespace VGame.UniScript.Impl
{
	[Name("Switch Move Type", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Move Type", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchMoveType : FlowControlNode, IMemoryPackable<SwitchMoveType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchMoveTypeFormatter : MemoryPackFormatter<SwitchMoveType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchMoveType value)
			{
				SwitchMoveType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchMoveType value)
			{
				SwitchMoveType.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("comparisonOutputs")]
		[MemoryPackOrder(0)]
		[Name("Cases", 0)]
		public List<cfg.skill.EMoveType> comparisonOutputs = new List<cfg.skill.EMoveType>();

		static SwitchMoveType()
		{
			SwitchMoveType.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2198_default;
			__obf_state_2198_0:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchMoveType[]>())
				{
					goto __obf_state_2198_8;
				}
				goto IL_0036;
			__obf_state_2198_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.skill.EMoveType>>)(new ListFormatter<cfg.skill.EMoveType>()));
				goto IL_00bc;
			__obf_state_2198_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00d5;
			__obf_state_2198_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchMoveType>())
				{
					goto __obf_state_2198_4;
				}
				goto IL_0092;
			__obf_state_2198_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.skill.EMoveType>>())
				{
					goto __obf_state_2198_1;
				}
				goto IL_00bc;
			__obf_state_2198_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EMoveType>)(new UnmanagedFormatter<cfg.skill.EMoveType>()));
				return;
			__obf_state_2198_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2198_2;
				}
				goto IL_00d5;
			__obf_state_2198_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EMoveType>())
				{
					goto __obf_state_2198_7;
				}
				return;
			__obf_state_2198_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchMoveType[]>)(new ArrayFormatter<SwitchMoveType>()));
				goto IL_0036;
			__obf_state_2198_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchMoveType>)(new SwitchMoveTypeFormatter()));
					goto IL_0092;
				}
			IL_00bc:
				goto __obf_state_2198_5;
			IL_0036:
				goto __obf_state_2198_6;
			IL_0092:
				goto __obf_state_2198_0;
			IL_00d5:
				goto __obf_state_2198_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchMoveType? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchMoveType? value)
		{
			int num = 48;
			byte b = default;
			List<cfg.skill.EMoveType> list = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_07e1;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_05e3;
				case 13:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0683;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_05e3;
				case 11:
					value = null;
					return;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_05e3;
				case 4:
					value.comparisonOutputs = list;
					goto IL_026f;
				case 56:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					list = null;
					num2 = 0;
					goto IL_068f;
				case 50:
					num = ((b <= b2) ? 28 : 9);
					break;
				case 14:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 20:
					value.nodeIndex = num2;
					return;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_05e3;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_05e3;
				case 5:
					value._ID = iD;
					goto IL_0683;
				case 41:
					value.nodeIndex = num2;
					return;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_05e3;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_05e3;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_05e3;
				case 57:
					value._inputPortValues = inputPortValues;
					goto IL_09fd;
				case 27:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.comparisonOutputs;
					num2 = value.nodeIndex;
					goto IL_068f;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_05e3;
				case 55:
					value._tag = text;
					goto IL_06ee;
				case 37:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0651;
				case 1:
					value._name = text2;
					goto IL_03bf;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 49;
					}
					else
					{
						num = 11;
					}
					break;
				case 42:
					value.comparisonOutputs = list;
					goto IL_0352;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_05e3;
				case 53:
					value._UID = uID;
					goto IL_0426;
				case 39:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0192;
				case 28:
					num = ((value != null) ? 27 : 56);
					break;
				case 18:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.comparisonOutputs = list;
					value.nodeIndex = num2;
					return;
				case 23:
					num = ((value != null) ? 22 : 54);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_05e3;
				case 60:
					if (value != null)
					{
						goto IL_0823;
					}
					goto IL_0a4a;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_05e3;
				case 35:
					value._grouptag = grouptag;
					goto IL_0651;
				case 33:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_03bf;
				case 17:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0607;
				case 7:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0426;
				case 6:
					value._grouptag = grouptag;
					goto IL_054a;
				case 21:
					if (6 <= b)
					{
						num = 57;
						break;
					}
					goto IL_09fd;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchMoveType)), ((b2)), ((b)));
					return;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.skill.EMoveType>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0a4a;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_0607;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 52;
						break;
					}
					goto IL_05e3;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_05e3;
				case 36:
					value._tag = text;
					goto IL_0192;
				case 22:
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
					goto IL_0823;
				case 0:
					value._ID = iD;
					goto IL_07e1;
				case 2:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0352;
				case 31:
					if (4 <= b)
					{
						num = 55;
						break;
					}
					goto IL_06ee;
				case 61:
					value = new SwitchMoveType();
					num = ((!MemoryPackSerializer.release) ? 7 : 44);
					break;
				case 49:
					b2 = (byte)num3;
					num = ((b != b2) ? 50 : 23);
					break;
				case 45:
					value._UID = uID;
					goto IL_0293;
				case 44:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_0293;
				case 46:
					value._name = text2;
					goto IL_06fa;
				case 34:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_06fa;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 16;
						break;
					}
					goto IL_05e3;
				case 38:
					if (8 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_05e3;
				case 59:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					goto IL_026f;
				case 43:
					{
						if (3 <= b)
						{
							num = 6;
							break;
						}
						goto IL_054a;
					}
					IL_0651:
					num = 31;
					break;
					IL_06ee:
					num = 13;
					break;
					IL_06fa:
					num = 37;
					break;
					IL_0293:
					num = 33;
					break;
					IL_09fd:
					num = 59;
					break;
					IL_026f:
					num = 38;
					break;
					IL_054a:
					num = 39;
					break;
					IL_0607:
					num = 2;
					break;
					IL_07e1:
					num = 21;
					break;
					IL_0823:
					num = 18;
					break;
					IL_0a4a:
					num = 61;
					break;
					IL_0192:
					num = 3;
					break;
					IL_0426:
					num = 34;
					break;
					IL_05e3:
					num = 60;
					break;
					IL_0352:
					num = 14;
					break;
					IL_0683:
					num = 17;
					break;
					IL_068f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 47 : 8);
						break;
					}
					goto IL_05e3;
					IL_03bf:
					num = 43;
					break;
				}
			}
		}
	}
}
