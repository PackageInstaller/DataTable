namespace VGame.UniScript.Impl
{
	[Name("Switch Team Idx", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Team Idx", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchTeamIdx : FlowControlNode, IMemoryPackable<SwitchTeamIdx>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchTeamIdxFormatter : MemoryPackFormatter<SwitchTeamIdx>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchTeamIdx value)
			{
				SwitchTeamIdx.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchTeamIdx value)
			{
				SwitchTeamIdx.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Unit> owner;

		static SwitchTeamIdx()
		{
			SwitchTeamIdx.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2206_default;
			__obf_state_2206_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchTeamIdx>())
				{
					goto __obf_state_2206_3;
				}
				goto IL_004d;
			__obf_state_2206_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchTeamIdx>)(new SwitchTeamIdxFormatter()));
				goto IL_004d;
			__obf_state_2206_5:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchTeamIdx[]>())
				{
					goto __obf_state_2206_1;
				}
				goto IL_0055;
			__obf_state_2206_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchTeamIdx[]>)(new ArrayFormatter<SwitchTeamIdx>()));
				goto IL_0055;
			__obf_state_2206_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2206_0;
				}
				return;
			__obf_state_2206_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_004d:
				goto __obf_state_2206_5;
			IL_0055:
				goto __obf_state_2206_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchTeamIdx? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchTeamIdx? value)
		{
			int num = 54;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					value._tag = text;
					goto IL_07c0;
				case 49:
					value._inputPortValues = inputPortValues;
					goto IL_0907;
				case 24:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_01a0;
				case 5:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04f3;
				case 32:
					value._name = text2;
					goto IL_0630;
				case 18:
					if (value == null)
					{
						goto IL_02c5;
					}
					goto IL_05ae;
				case 46:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_04f3;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0833;
				case 45:
					value._ID = iD;
					goto IL_08f0;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0833;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_02c5;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_0833;
				case 17:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_03a2;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 35;
						break;
					}
					goto IL_0833;
				case 55:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_0833;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0833;
				case 38:
					value._UID = uID;
					goto IL_03be;
				case 19:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_07c0;
				case 2:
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
					goto IL_05ae;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 37;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 22;
					break;
				case 37:
					value = null;
					return;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 40;
						break;
					}
					goto IL_0833;
				case 26:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 27:
					num = ((value == null) ? 11 : 2);
					break;
				case 13:
					value._name = text2;
					goto IL_01a0;
				case 8:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_08b4;
				case 33:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 16:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_08e4;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0833;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0833;
				case 36:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_017c;
				case 20:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0857;
				case 52:
					value._tag = text;
					goto IL_03a2;
				case 39:
					value._grouptag = grouptag;
					goto IL_0857;
				case 21:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0907;
				case 22:
					b2 = (byte)num3;
					num = ((b == b2) ? 27 : 12);
					break;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0833;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_0833;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_0833;
				case 7:
					value._UID = uID;
					goto IL_017c;
				case 12:
					num = ((b > b2) ? 47 : 1);
					break;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_0833;
				case 34:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_03be;
				case 44:
					value.nodeIndex = num2;
					return;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchTeamIdx)), ((b2)), ((b)));
					return;
				case 1:
					num = ((value != null) ? 5 : 46);
					break;
				case 3:
					value._ID = iD;
					goto IL_08b4;
				case 51:
					value._grouptag = grouptag;
					goto IL_029d;
				case 6:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_029d;
				case 10:
					value = new SwitchTeamIdx();
					num = (MemoryPackSerializer.release ? 34 : 36);
					break;
				case 30:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0630;
				case 41:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_08f0;
				case 25:
					value.nodeIndex = num2;
					return;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_08e4;
				case 43:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 50;
							break;
						}
						goto IL_0833;
					}
					IL_04f3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 29);
						break;
					}
					goto IL_0833;
					IL_03be:
					num = 24;
					break;
					IL_029d:
					num = 17;
					break;
					IL_0907:
					num = 33;
					break;
					IL_0833:
					num = 18;
					break;
					IL_03a2:
					num = 8;
					break;
					IL_0857:
					num = 19;
					break;
					IL_017c:
					num = 30;
					break;
					IL_07c0:
					num = 41;
					break;
					IL_08e4:
					num = 55;
					break;
					IL_08f0:
					num = 21;
					break;
					IL_08b4:
					num = 16;
					break;
					IL_01a0:
					num = 6;
					break;
					IL_05ae:
					num = 26;
					break;
					IL_02c5:
					num = 10;
					break;
					IL_0630:
					num = 20;
					break;
				}
			}
		}
	}
}
