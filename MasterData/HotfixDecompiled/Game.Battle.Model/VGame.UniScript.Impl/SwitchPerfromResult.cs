namespace VGame.UniScript.Impl
{
	[Name("Switch Perfrom Result", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Perfrom Result", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchPerfromResult : FlowControlNode, IMemoryPackable<SwitchPerfromResult>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchPerfromResultFormatter : MemoryPackFormatter<SwitchPerfromResult>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchPerfromResult value)
			{
				SwitchPerfromResult.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchPerfromResult value)
			{
				SwitchPerfromResult.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Unit> owner;

		static SwitchPerfromResult()
		{
			SwitchPerfromResult.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2200_default;
			__obf_state_2200_4:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchPerfromResult[]>())
				{
					goto __obf_state_2200_3;
				}
				goto IL_0085;
			__obf_state_2200_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2200_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2200_2;
				}
				return;
			__obf_state_2200_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchPerfromResult[]>)(new ArrayFormatter<SwitchPerfromResult>()));
				goto IL_0085;
			__obf_state_2200_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchPerfromResult>)(new SwitchPerfromResultFormatter()));
				goto IL_00b4;
			__obf_state_2200_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchPerfromResult>())
					{
						goto __obf_state_2200_1;
					}
					goto IL_00b4;
				}
			IL_00b4:
				goto __obf_state_2200_4;
			IL_0085:
				goto __obf_state_2200_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchPerfromResult? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchPerfromResult? value)
		{
			int num = 45;
			byte b2 = default;
			int iD = default;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					value._tag = text2;
					goto IL_0132;
				case 36:
					if (7 <= b2)
					{
						num = 12;
						break;
					}
					return;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 28;
						break;
					}
					goto IL_033b;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 19;
						break;
					}
					goto IL_033b;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 42;
						break;
					}
					goto IL_033b;
				case 14:
					value._ID = iD;
					goto IL_0546;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 53;
						break;
					}
					goto IL_033b;
				case 44:
					num = ((b2 > b) ? 0 : 35);
					break;
				case 12:
					value.nodeIndex = num2;
					return;
				case 55:
					value.nodeIndex = num2;
					return;
				case 49:
					if (2 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_0252;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 38;
						break;
					}
					goto IL_033b;
				case 33:
					if (2 <= b2)
					{
						num = 6;
						break;
					}
					goto IL_07ad;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchPerfromResult)), ((b)), ((b2)));
					return;
				case 17:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0395;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 16;
						break;
					}
					goto IL_033b;
				case 3:
					value._UID = uID;
					goto IL_08e4;
				case 48:
					if (5 <= b2)
					{
						num = 29;
						break;
					}
					goto IL_0805;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_08d8;
				case 31:
					if (5 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0546;
				case 5:
					if (4 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0208;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 10;
						break;
					}
					goto IL_033b;
				case 22:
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
					goto IL_0731;
				case 4:
					if ((1) <= b2)
					{
						num = 21;
						break;
					}
					goto IL_0617;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 34;
						break;
					}
					goto IL_033b;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != 7)
					{
					}
					goto IL_033b;
				case 29:
					value._ID = iD;
					goto IL_0805;
				case 37:
					if (7 <= b2)
					{
						num = 55;
						break;
					}
					return;
				case 35:
					num = ((value != null) ? 17 : 7);
					break;
				case 2:
					if ((1) <= b2)
					{
						num = 3;
						break;
					}
					goto IL_08e4;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_033b;
				case 11:
					if (6 <= b2)
					{
						num = 41;
						break;
					}
					goto IL_08d8;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 47;
						break;
					}
					goto IL_033b;
				case 15:
					if (3 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_08fc;
				case 25:
					if (6 <= b2)
					{
						num = 46;
						break;
					}
					goto IL_05c8;
				case 32:
					value = null;
					return;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 54;
						break;
					}
					goto IL_033b;
				case 21:
					value._UID = uID;
					goto IL_0617;
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0395;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 51;
						break;
					}
					goto IL_033b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 32;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 43;
					break;
				case 40:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 39;
						break;
					}
					goto IL_0132;
				case 9:
					num = ((value == null) ? 18 : 22);
					break;
				case 6:
					value._name = text;
					goto IL_07ad;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 30;
						break;
					}
					goto IL_033b;
				case 13:
					value._grouptag = grouptag;
					goto IL_08fc;
				case 27:
					if (3 <= b2)
					{
						num = 52;
						break;
					}
					goto IL_010a;
				case 20:
					value = new SwitchPerfromResult();
					num = ((!MemoryPackSerializer.release) ? 2 : 4);
					break;
				case 43:
					b = (byte)num3;
					num = ((b2 != b) ? 44 : 9);
					break;
				case 23:
					value._tag = text2;
					goto IL_0208;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0923;
				case 1:
					if (value != null)
					{
						goto IL_0731;
					}
					goto IL_0923;
				case 26:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_05c8;
				case 24:
					value._name = text;
					goto IL_0252;
				case 52:
					{
						value._grouptag = grouptag;
						goto IL_010a;
					}
					IL_0923:
					num = 20;
					break;
					IL_08d8:
					num = 36;
					break;
					IL_010a:
					num = 40;
					break;
					IL_0805:
					num = 25;
					break;
					IL_08e4:
					num = 49;
					break;
					IL_033b:
					num = 1;
					break;
					IL_0546:
					num = 11;
					break;
					IL_0395:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 8 : 50);
						break;
					}
					goto IL_033b;
					IL_05c8:
					num = 37;
					break;
					IL_08fc:
					num = 5;
					break;
					IL_07ad:
					num = 27;
					break;
					IL_0132:
					num = 31;
					break;
					IL_0252:
					num = 15;
					break;
					IL_0617:
					num = 33;
					break;
					IL_0731:
					num = 26;
					break;
					IL_0208:
					num = 48;
					break;
				}
			}
		}
	}
}
